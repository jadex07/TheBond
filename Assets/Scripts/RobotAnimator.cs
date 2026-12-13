using UnityEngine;

// Kemiksiz, kodla animasyon: PSD parçalarını eklem noktalarından döndürür / oynatır.
// Durumlar: bekleme (nefes + anten salınımı), yürüme (kol sallama + adım), havada (kollar açık),
// zorlanma (kapı tutarken: öne eğilir, çöker, kollar öne kalkar, titrer).
[RequireComponent(typeof(Rigidbody2D))]
public class RobotAnimator : MonoBehaviour
{
    public float stepSpeed = 9f;      // adım temposu
    public float armSwing = 7f;       // derece
    public float stepLift = 0.08f;    // ayak kaldırma (birim, ölçeksiz)
    public float stride = 0.12f;      // ayağın ileri-geri gidişi (birim, ölçeksiz)
    public float bob = 0.04f;         // gövde sallanması
    public float smooth = 12f;
    public bool wheels;               // ayaklar tekerlek: adım yok, bacaklar dik, öne eğilip kayar
    public float wheelLean = 8f;      // kayarken öne eğilme (derece)
    public float sitLegAngle = 70f;   // omuzda otururken bacakların öne açısı (derece)
    [HideInInspector] public bool sitting;   // ShoulderRide açar/kapar
    [Header("Zorlanma (kapı tutma)")]
    public float strainLean = 7f;     // kalçadan öne eğilme (derece)
    public float strainCrouch = 0f;   // gövdenin aşağı inmesi (birim); büyük değer kalçayı bacaktan ayırır
    public float strainShake = 1f;    // titreme şiddeti (derece)
    public float frontArmMaxStretch = 1.6f;   // pençeli kol tutma noktasına yetişmek için en çok bu kadar uzar
    [HideInInspector] public bool straining;   // LiftDoor açar/kapar
    [System.NonSerialized] public Vector3? gripF, gripB;   // zorlanırken ellerin tutacağı noktalar (dünya)

    public float Phase => phase;           // adım fazı (Footsteps)
    public bool Air { get; private set; }  // ayağın altı boş

    Rigidbody2D rb;
    readonly RaycastHit2D[] hits = new RaycastHit2D[4];
    Transform upper, head, armF, armB, antF, antB, footF, footB, legF, legB;
    float legHF, legHB, phase, lift, airArm, strain, sit;
    Vector3 hip;   // eğilme ekseni: bacakların üst ucu
    // Kol uzarken el parçaları (pençe+parmak, panel+kablo) birbirinden ayrılmadan tek parça kayar: ölçek, konum, elin bağlandığı nokta.
    readonly System.Collections.Generic.Dictionary<Transform, (Vector3 s, Vector3 p, Vector3 a)> hands = new();
    Vector3 reachF, reachB;   // omuzdan parmak ucuna (dinlenirken)

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Eklem noktaları: (0,0) parçanın sol alt köşesi, (1,1) sağ üst köşesi.
        armF = Pivot("Arm Front", 0.71f, 0.96f, "Claw Hand", "Claw Fingers");
        armB = Pivot("Arm Back", 0.30f, 0.94f, "Hack Panel", "Hack Cable", "Torch");
        antF = Pivot("Antenna Front", 0.7f, 0.03f, "Antenna Front Blue");
        antB = Pivot("Antenna Back", 0.5f, 0.03f, "Antenna Back Blue");
        // Kafayla dönenler: antenler (büyük), saç ve fiyonk (kız). Olmayan atlanır.
        head = Pivot("Head", 0.5f, 0.05f, antF?.name, antB?.name, "Hair", "Hair Bangs", "Bow", "Bow Blue");
        legF = Pivot("Leg Front", 0.5f, 1f);
        legB = Pivot("Leg Back", 0.5f, 1f);
        footF = Pivot("Foot Front + Knee", 0.5f, 0f);
        footB = Pivot("Foot Back + Knee", 0.5f, 0f);
        legHF = transform.Find(legF.name + "/Leg Front").GetComponent<SpriteRenderer>().bounds.size.y / transform.lossyScale.y;
        legHB = transform.Find(legB.name + "/Leg Back").GetComponent<SpriteRenderer>().bounds.size.y / transform.lossyScale.y;
        // Koldaki çıkartmalar kolla birlikte döner ve uzar.
        foreach (var n in new[] { "Katman 21", "Katman 23", "Seçilenden" })
            transform.Find(n)?.SetParent(armF.Find("Arm Front"), true);

        // Gövde ve üstü tek grupta sallanır.
        upper = new GameObject("Upper").transform;
        upper.SetParent(transform, false);
        foreach (var n in new[] { "Body", "Neck", head.name, armF.name, armB.name })
            transform.Find(n).SetParent(upper, true);
        reachF = Tip(armF); reachB = Tip(armB);
        hip = (legF.localPosition + legB.localPosition) / 2;
        foreach (var arm in new[] { armF, armB })
        {
            Transform anchor = null;   // ilk el parçası (Claw Hand / Hack Panel)
            foreach (Transform c in arm)
                if (arm.name != c.name + " Pivot") { anchor ??= c; hands[c] = (c.localScale, c.localPosition, anchor.localPosition); }
        }
    }

    // Parçanın eklem noktasına boş bir ebeveyn koyar; döndürme/ölçekleme o noktadan olur.
    Transform Pivot(string part, float ax, float ay, params string[] followers)
    {
        var t = transform.Find(part);
        if (!t) return null;   // bu robotta yok (kızda anten ve ayak yok)
        var b = t.GetComponent<SpriteRenderer>().bounds;
        var p = new GameObject(part + " Pivot").transform;
        p.SetParent(t.parent, false);
        p.position = new Vector3(Mathf.Lerp(b.min.x, b.max.x, ax), Mathf.Lerp(b.min.y, b.max.y, ay), t.position.z);
        t.SetParent(p, true);
        foreach (var f in followers) if (f != null) transform.Find(f)?.SetParent(p, true);   // yoksa (eski çizim) atla
        return p;
    }

    void Update()
    {
        float dt = Time.deltaTime, k = 1 - Mathf.Exp(-smooth * dt);
        bool moving = Mathf.Abs(rb.linearVelocityX) > 0.1f;
        // Ayağın altında bir şey yoksa havada (hıza bakmak zıplamanın tepesinde yanılıyordu).
        bool air = !sitting && rb.Cast(Vector2.down, hits, 0.05f) == 0;   // otururken fizik kapalı, havada sayılmaz
        Air = air;

        if (moving && !air) phase += dt * stepSpeed;
        float s = wheels ? 0 : Mathf.Sin(phase);   // tekerlekte adım salınımı yok

        lift = Mathf.Lerp(lift, moving && !air ? 1 : 0, k);
        airArm = Mathf.Lerp(airArm, air ? 1 : 0, k);
        strain = Mathf.Lerp(strain, straining ? 1 : 0, k * 0.5f);
        sit = Mathf.Lerp(sit, sitting ? 1 : 0, k);
        float shake = Mathf.Sin(Time.time * 45f) * strain * strainShake;   // zorlanma titremesi


        // Ayaklar yarım faz arayla oval çizer: öne giderken kalkar, geriye giderken yere basar.
        Step(footF, legF, legHF, phase, lift, airArm);
        Step(footB, legB, legHB, phase + Mathf.PI, lift, airArm);

        // Gövde: beklerken nefes alır, yürürken her adımda iner kalkar.
        float calm = 1 - strain;   // zorlanırken bekleme animasyonu durur
        float idle = Mathf.Sin(Time.time * 2f) * bob * 0.5f * (1 - lift) * calm;
        float glideLean = wheels ? wheelLean * lift : 0;
        var lean = Quaternion.Euler(0, 0, -strainLean * strain - glideLean + shake);   // kalçanın etrafında öne eğilir
        upper.localRotation = lean;
        upper.localPosition = hip - lean * hip + Vector3.up * (idle - Mathf.Abs(s) * bob * lift - strainCrouch * strain);

        // Kollar: yürürken karşılıklı sallanır, havada iki yana açılır, zorlanırken tutma noktasına uzanır.
        float swing = s * armSwing * lift, trail = (wheels ? -2 * glideLean : 0) + 20 * sit;   // kayarken kollar geride, otururken önde
        Arm(armF, reachF, gripF, swing + trail + 35 * airArm, shake, frontArmMaxStretch);
        Arm(armB, reachB, gripB, -swing + trail - 30 * airArm, shake, 1.15f);
        head.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 1.3f) * 2f * calm - 4f * lift);

        // Antenler hep hafif salınır, hareket edince daha çok.
        float amp = Mathf.Lerp(4f, 12f, Mathf.Max(lift, airArm)) * calm;
        if (antF) antF.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 4f) * amp);
        if (antB) antB.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 4f + 1f) * amp);
    }

    // Kolu omuzdan tutma noktasına çevirir; yetişmiyorsa / taşıyorsa boyunu biraz ayarlar.
    void Arm(Transform arm, Vector3 reach, Vector3? grip, float angle, float shake, float maxLen)
    {
        float len = 1;
        if (grip.HasValue)
        {
            Vector3 to = arm.parent.InverseTransformPoint(grip.Value) - arm.localPosition;
            angle = Mathf.LerpAngle(angle, Vector2.SignedAngle(reach, to), strain);
            len = Mathf.Lerp(1, Mathf.Clamp(to.magnitude / reach.magnitude, 0.85f, maxLen), strain);
        }
        arm.localRotation = Quaternion.Euler(0, 0, angle + shake * 3);
        arm.localScale = new Vector3(1, len, 1);
        foreach (Transform c in arm)   // kol uzar, el (pençe / panel) aynı boyda kalır
            if (hands.TryGetValue(c, out var h))
            {
                c.localScale = new Vector3(h.s.x, h.s.y / len, h.s.z);
                c.localPosition = new Vector3(h.p.x, (h.p.y - h.a.y) / len + h.a.y, h.p.z);
            }
    }

    // Kolun en alt ucu (parmaklar), omuza göre, kolun ebeveyni cinsinden.
    static Vector3 Tip(Transform arm)
    {
        var rs = arm.GetComponentsInChildren<SpriteRenderer>();
        var b = rs[0].bounds;
        foreach (var r in rs) if (!r.name.Contains("Cable")) b.Encapsulate(r.bounds);   // sarkan kablo el değil
        return arm.parent.InverseTransformVector(new Vector3(b.center.x, b.min.y) - arm.position);
    }

    // Ayağı oynatır; bacak yayını üstten ayağa doğru döndürüp boyunu ayarlar.
    void Step(Transform foot, Transform leg, float legH, float p, float walk, float air)
    {
        float dx = Mathf.Sin(p) * stride * walk;
        float dy = Mathf.Max(0, Mathf.Cos(p)) * stepLift * walk + 0.06f * air;
        if (!foot)   // ayaksız bacak: kalçadan sallanır (tekerlekte dik), otururken öne uzanır
        {
            float a = (wheels ? 0 : -Mathf.Sin(p) * 25f * walk) + 10f * air;
            leg.localRotation = Quaternion.Euler(0, 0, Mathf.Lerp(a, sitLegAngle, sit));
            return;
        }
        foot.localPosition = Base(foot) + new Vector3(dx, dy, 0);
        leg.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(dx, legH - dy) * Mathf.Rad2Deg);
        leg.localScale = new Vector3(1, Mathf.Sqrt(dx * dx + (legH - dy) * (legH - dy)) / legH, 1);
    }

    // Ayakların ilk (yerdeki) konumu.
    readonly System.Collections.Generic.Dictionary<Transform, Vector3> bases = new();
    Vector3 Base(Transform t)
    {
        if (!bases.TryGetValue(t, out var v)) bases[t] = v = t.localPosition;
        return v;
    }
}

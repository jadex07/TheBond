using UnityEngine;

// Kemiksiz, kodla animasyon: PSD parçalarını eklem noktalarından döndürür / oynatır.
// Durumlar: bekleme (nefes + anten salınımı), yürüme (kol sallama + adım), havada (kollar açık).
[RequireComponent(typeof(Rigidbody2D))]
public class RobotAnimator : MonoBehaviour
{
    public float stepSpeed = 9f;      // adım temposu
    public float armSwing = 7f;       // derece
    public float stepLift = 0.08f;    // ayak kaldırma (birim, ölçeksiz)
    public float stride = 0.12f;      // ayağın ileri-geri gidişi (birim, ölçeksiz)
    public float bob = 0.04f;         // gövde sallanması
    public float smooth = 12f;

    Rigidbody2D rb;
    readonly RaycastHit2D[] hits = new RaycastHit2D[4];
    Transform upper, head, armF, armB, antF, antB, footF, footB, legF, legB;
    float legHF, legHB, phase, lift, airArm;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Eklem noktaları: (0,0) parçanın sol alt köşesi, (1,1) sağ üst köşesi.
        armF = Pivot("Arm Front", 0.71f, 0.96f, "Claw Hand", "Claw Fingers");
        armB = Pivot("Arm Back", 0.30f, 0.94f, "Hack Panel", "Hack Cable");
        antF = Pivot("Antenna Front", 0.7f, 0.03f);
        antB = Pivot("Antenna Back", 0.5f, 0.03f);
        head = Pivot("Head", 0.5f, 0.05f, antF.name, antB.name);
        legF = Pivot("Leg Front", 0.5f, 1f);
        legB = Pivot("Leg Back", 0.5f, 1f);
        footF = Pivot("Foot Front + Knee", 0.5f, 0f);
        footB = Pivot("Foot Back + Knee", 0.5f, 0f);
        legHF = transform.Find(legF.name + "/Leg Front").GetComponent<SpriteRenderer>().bounds.size.y / transform.lossyScale.y;
        legHB = transform.Find(legB.name + "/Leg Back").GetComponent<SpriteRenderer>().bounds.size.y / transform.lossyScale.y;

        // Gövde ve üstü tek grupta sallanır.
        upper = new GameObject("Upper").transform;
        upper.SetParent(transform, false);
        foreach (var n in new[] { "Body", "Neck", head.name, armF.name, armB.name })
            transform.Find(n).SetParent(upper, true);
    }

    // Parçanın eklem noktasına boş bir ebeveyn koyar; döndürme/ölçekleme o noktadan olur.
    Transform Pivot(string part, float ax, float ay, params string[] followers)
    {
        var t = transform.Find(part);
        var b = t.GetComponent<SpriteRenderer>().bounds;
        var p = new GameObject(part + " Pivot").transform;
        p.SetParent(t.parent, false);
        p.position = new Vector3(Mathf.Lerp(b.min.x, b.max.x, ax), Mathf.Lerp(b.min.y, b.max.y, ay), t.position.z);
        t.SetParent(p, true);
        foreach (var f in followers) transform.Find(f).SetParent(p, true);
        return p;
    }

    void Update()
    {
        float dt = Time.deltaTime, k = 1 - Mathf.Exp(-smooth * dt);
        bool moving = Mathf.Abs(rb.linearVelocityX) > 0.1f;
        // Ayağın altında bir şey yoksa havada (hıza bakmak zıplamanın tepesinde yanılıyordu).
        bool air = rb.Cast(Vector2.down, hits, 0.05f) == 0;

        if (moving && !air) phase += dt * stepSpeed;
        float s = Mathf.Sin(phase);

        lift = Mathf.Lerp(lift, moving && !air ? 1 : 0, k);
        airArm = Mathf.Lerp(airArm, air ? 1 : 0, k);

        // Kollar: yürürken karşılıklı sallanır, havada iki yana açılır.
        float swing = s * armSwing * lift;
        armF.localRotation = Quaternion.Euler(0, 0, swing + 35 * airArm);
        armB.localRotation = Quaternion.Euler(0, 0, -swing - 30 * airArm);

        // Ayaklar yarım faz arayla oval çizer: öne giderken kalkar, geriye giderken yere basar.
        Step(footF, legF, legHF, phase, lift, airArm);
        Step(footB, legB, legHB, phase + Mathf.PI, lift, airArm);

        // Gövde: beklerken nefes alır, yürürken her adımda iner kalkar.
        float idle = Mathf.Sin(Time.time * 2f) * bob * 0.5f * (1 - lift);
        upper.localPosition = Vector3.up * (idle - Mathf.Abs(s) * bob * lift);
        head.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 1.3f) * 2f - 4f * lift);

        // Antenler hep hafif salınır, hareket edince daha çok.
        float amp = Mathf.Lerp(4f, 12f, Mathf.Max(lift, airArm));
        antF.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 4f) * amp);
        antB.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(Time.time * 4f + 1f) * amp);
    }

    // Ayağı oynatır; bacak yayını üstten ayağa doğru döndürüp boyunu ayarlar.
    void Step(Transform foot, Transform leg, float legH, float p, float walk, float air)
    {
        float dx = Mathf.Sin(p) * stride * walk;
        float dy = Mathf.Max(0, Mathf.Cos(p)) * stepLift * walk + 0.06f * air;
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

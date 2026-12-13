using UnityEngine;
using UnityEngine.Rendering.Universal;

// Bağ ışığı: iki robot yaklaştıkça büyük robotun antenleri maviden pembeye döner ve uçları pembe parlar,
// kızın kurdelesi (top halinde de, ventte de) mavi parlar. Parlaklık mesafe arttıkça azalır. Büyük robotun üstünde durur; RobotSkin'den sonra çalışır.
[DefaultExecutionOrder(101)]
public class BondGlow : MonoBehaviour
{
    public Transform partner;                 // kız
    public float near = 1.5f, far = 12f;       // near ve altı: tam parlak, far ve üstü: sönük
    public float fadeTime = 0.3f;
    public float antennaLight = 2.5f, bowLight = 1.5f;
    public Color pink = new(1f, 0.1f, 0.75f), blue = new(0f, 0.85f, 1f);   // neon

    public float Amount { get; private set; }   // 0..1, ileride ses vb. için

    SpriteRenderer[] pinkAnt, blueAnt; Light2D[] lights; AudioSource hum;

    void Start()
    {
        string[] names = { "Antenna Front", "Antenna Back" };
        pinkAnt = System.Array.ConvertAll(names, n => Find(transform, n));
        blueAnt = System.Array.ConvertAll(names, n => Find(transform, n + " Blue"));
        lights = new Light2D[4];
        for (int i = 0; i < 2; i++)   // anten uçları sol üstte
        {
            var b = blueAnt[i].bounds;
            lights[i] = Glow(blueAnt[i].transform, new Vector3(b.min.x + b.size.x * 0.2f, b.max.y - 0.05f), pink);
        }
        bows = new[] { Find(partner, "Bow Blue"), Find(partner, "Ball Bow") };   // ayakta / top halinde
        pinkBow = Find(partner, "Bow");
        for (int i = 0; i < 2; i++) lights[2 + i] = Glow(bows[i].transform, bows[i].bounds.center, blue);
        myCol = GetComponent<Collider2D>(); partnerCol = partner.GetComponent<Collider2D>(); Amount = met ? 1 : 0;
        cores = System.Array.FindAll(FindObjectsByType<Light2D>(), l => l.name == "Core Glow");
    }

    SpriteRenderer[] bows; SpriteRenderer pinkBow; Collider2D myCol, partnerCol;
    public bool met;   // 2. bölümden sonra açık başlar: renkler zaten değişmiş
    Light2D[] cores;   // sahnedeki "Core Glow" ışıkları: gövde gizlenince (top halinde) söner

    static SpriteRenderer Find(Transform root, string name) =>
        System.Array.Find(root.GetComponentsInChildren<SpriteRenderer>(true), r => r.name == name);

    static Light2D Glow(Transform parent, Vector3 at, Color c)
    {
        var l = new GameObject("Bond Glow").AddComponent<Light2D>();
        l.lightType = Light2D.LightType.Point;
        l.transform.SetParent(parent, false);
        l.transform.position = at;
        l.color = c;
        float k = Mathf.Abs(parent.lossyScale.y);   // robot büyütülünce ışık da büyür
        l.pointLightOuterRadius = 0.8f * k;
        l.pointLightInnerRadius = 0.05f * k;
        l.intensity = 0;
        return l;
    }

    void LateUpdate()
    {
        float d = CellPod.Locked || Kidnap.Active ? 0 : Mathf.InverseLerp(far, near, Vector2.Distance(transform.position, partner.position));
        if (!met && !CellPod.Locked) { var t = myCol.Distance(partnerCol); met = t.isValid && t.distance < 0.05f; }   // hitboxlar ilk değdiğinde renkler değişir ve öyle kalır
        Amount = Mathf.MoveTowards(Amount, met ? 1 : 0, Time.deltaTime / fadeTime);
        float beat = 0.85f + 0.15f * Mathf.Sin(Time.time * 4f);
        if (!hum) hum = Sfx.Loop(gameObject, "bond_hum_loop", 0);
        hum.volume = d * d * 0.1f;   // yakınlaştıkça bağ uğuldar
        for (int i = 0; i < 2; i++)
        {
            // Pembe çizim mavinin üstünde belirir (öfkede mavi yok: RobotSkin'e dokunma).
            if (!blueAnt[i].enabled) { var r = pinkAnt[i].color; r.a = 1; pinkAnt[i].color = r; lights[i].intensity = 0; continue; }
            pinkAnt[i].enabled = Amount > 0.01f;
            var c = pinkAnt[i].color; c.a = Amount; pinkAnt[i].color = c;
            lights[i].color = Color.Lerp(blue, pink, Amount);   // önce kendi rengi mavi, karşılaşınca pembe
            lights[i].intensity = CellPod.Locked ? 0 : beat * antennaLight;
        }
        foreach (var c in cores)   // hücredeki büyük robotun gövde ışığı kapalı hücreden sızmasın
            c.enabled = c.transform.parent.GetComponent<SpriteRenderer>().enabled && !(CellPod.Locked && c.transform.IsChildOf(transform));
        if (pinkBow) { var pc = pinkBow.color; pc.a = 1 - Amount; pinkBow.color = pc; }   // pembe kurdele (mavinin üstünde) yaklaştıkça solar
        for (int i = 0; i < 2; i++)   // kurdele hep parlar: önce pembe, karşılaşınca mavi; görünmeyen kurdelenin ışığı yanmaz
        {
            lights[2 + i].color = Color.Lerp(pink, blue, Amount);
            lights[2 + i].intensity = bows[i].enabled ? beat * bowLight : 0;
        }
    }
}

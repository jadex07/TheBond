using UnityEngine;

// Üç ışıklı kapı: kapının üstünde üç ışık. Her koşul kendi ışığını yakar (UnityEvent'ten On(0..2)),
// geri alınırsa söner (Off). Hepsi yanınca kapı açılır, biri sönerse kapanır.
// Örn. CableGame.onSolved → On(0), plaka onPress → On(1) / onRelease → Off(1), HackGame.onSolved → On(2).
[RequireComponent(typeof(Door))]
public class LightGate : MonoBehaviour
{
    public Color[] colors = { new(1f, 0.35f, 0.6f), new(1f, 0.6f, 0.1f), new(0.3f, 0.6f, 1f) };   // pembe, turuncu, mavi
    public Color offColor = new(0.2f, 0.2f, 0.2f);
    public float size = 0.3f, gap = 0.35f, above = 0.4f;   // birim: ışık çapı, aralık, kapı üstünden yükseklik

    public SpriteRenderer[] lamps;          // varsa: çizili yanık ışıklar (sırası colors ile aynı), yanınca görünür
    public Transform leftHalf, rightHalf;   // varsa: açılınca iki yana kayan kanatlar
    public float slide = 1f;

    SpriteRenderer[] lights; bool[] lit; Door door; float t; Vector3 l0, r0;

    void Start()
    {
        door = GetComponent<Door>();
        if (leftHalf) { l0 = leftHalf.localPosition; r0 = rightHalf.localPosition; }
        if (lamps != null && lamps.Length > 0)
        {
            lit = new bool[lamps.Length]; lights = lamps;
            foreach (var l in lamps) l.enabled = false;
            return;
        }
        var top = GetComponent<SpriteRenderer>().bounds;
        var dot = Dot();
        lights = new SpriteRenderer[colors.Length]; lit = new bool[colors.Length];
        for (int i = 0; i < lights.Length; i++)
        {
            // kapıya bağlı değil: kapı yukarı kayarken ışıklar yerinde kalır
            var g = new GameObject("Isik" + i);
            g.transform.SetParent(transform.parent, false);
            g.transform.position = new Vector3(top.center.x + (i - (lights.Length - 1) / 2f) * gap, top.max.y + above, transform.position.z);
            g.transform.localScale = Vector3.one * size;
            lights[i] = g.AddComponent<SpriteRenderer>();
            lights[i].sprite = dot; lights[i].color = offColor;
            lights[i].sortingOrder = 150;   // kapı üstü blokların önünde
            if (Bubble.Set && Bubble.Set.unlit) lights[i].sharedMaterial = Bubble.Set.unlit;   // karanlıkta da parlar
        }
    }

    public void On(int i) => Set(i, true);
    public void Off(int i) => Set(i, false);

    void Set(int i, bool on)
    {
        if (lit[i] == on) return;
        lit[i] = on;
        if (lamps != null && lamps.Length > 0) lights[i].enabled = on; else lights[i].color = on ? colors[i] : offColor;
        Sfx.Play(on ? "hack_beep" : "hack_error", 0.5f);
        if (System.Array.TrueForAll(lit, x => x)) door.Open(); else door.Close();
    }

    void Update()
    {
        if (!leftHalf) return;
        t = Mathf.MoveTowards(t, System.Array.TrueForAll(lit, x => x) ? 1 : 0, Time.deltaTime / 0.6f);
        float d = Mathf.SmoothStep(0, 1, t) * slide;
        leftHalf.localPosition = l0 + Vector3.left * d; rightHalf.localPosition = r0 + Vector3.right * d;
    }

    static Sprite Dot()   // 1 birim çaplı yumuşak kenarlı daire
    {
        const int n = 64;
        var t = new Texture2D(n, n);
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f)) / (n / 2f);
                t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01((1 - d) * 8)));
            }
        t.Apply();
        return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), n);
    }
}

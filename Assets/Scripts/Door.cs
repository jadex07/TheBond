using UnityEngine;

// Open() ile açılır, Close() ile kapanır (ör. basınç plakası): normal kapı kendi boyu kadar yukarı kayar,
// lazer kapı anında geçilir olur ve söner.
public class Door : MonoBehaviour
{
    public bool laser;
    public float humVol = 0.1f, humDist = 3.5f;    // lazer uğultusu: şiddet, duyulduğu en uzak mesafe (kameraya, birim)
    public float openTime = 0.6f;
    public float travel;   // 0: kendi boyu kadar yukarı; eksi: o kadar aşağı (ör. çukuru dolduran asansör platformu)

    AudioSource hum;   // lazer uğultusu, açıkken söner
    float t, rise; bool open; Vector3 closed; SpriteRenderer sr; Collider2D col;

    void Awake()
    {
        closed = transform.position;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        rise = travel != 0 ? travel : sr.bounds.size.y;
        if (laser) hum = Sfx.Loop(gameObject, "laser_hum_loop", 0);
    }

    public void Open() { if (!open && !laser) Sfx.Play("door_open", 0.7f); open = true; if (laser) col.enabled = false; }
    public void Close() { if (open && !laser) Sfx.Play("door_close", 0.7f); open = false; if (laser) col.enabled = true; }

    void Update()
    {
        float goal = open ? 1 : 0;
        if (hum)   // yaklaştıkça açılır, açıkken söner
            hum.volume = (1 - t) * humVol * Mathf.Clamp01(1 - Vector2.Distance(Camera.main.transform.position, transform.position) / humDist);
        if (t == goal) return;
        t = Mathf.MoveTowards(t, goal, Time.deltaTime / openTime);
        if (laser) { var c = sr.color; c.a = 1 - t; sr.color = c; }
        else transform.position = closed + Vector3.up * rise * Mathf.SmoothStep(0, 1, t);
    }
}

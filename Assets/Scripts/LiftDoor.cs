using UnityEngine;

// Ağır kapı: güçlü robot önünde E ile kaldırır ve tutar (tutarken yürüyemez), tekrar E ile bırakır.
// Aynı objede once kapalı bir Interactable olur, onUse → Toggle. Altında biri varken düşmez.
public class LiftDoor : MonoBehaviour
{
    public RobotController lifter;
    public float lift = 0.7f, speed = 2f;   // 0.7: sadece top halindeki kız sığar
    public float standOff = 1.0f;            // tutarken robot merkezinin kapı kenarına uzaklığı (kol boyu)
    public float frontHandIn = 0.6f;         // pençenin kapı kenarından içeri (kapının altına) uzanması
    public float backHandLow = 0.45f;        // arka elin kapı alt kenarından ne kadar aşağıda tuttuğu

    AudioSource loop;
    bool held; float y0; Collider2D col; RobotAnimator anim;

    void Start() { y0 = transform.position.y; col = GetComponent<Collider2D>(); anim = lifter.GetComponent<RobotAnimator>(); }

    public void Toggle()
    {
        held = !held; lifter.busy = held;
        if (anim) anim.straining = held;
        // Kaldırırken: önce giriş sesi, sonra tutulduğu sürece döngü; bırakınca kapanma sesi.
        if (!loop) { loop = Sfx.Loop(gameObject, "lift_door_loop", 0.6f); loop.Stop(); }
        if (held) { Sfx.Play("lift_door_start", 0.7f); loop.PlayDelayed(0.4f); }
        else { loop.Stop(); Sfx.Play("door_close", 0.7f); }
        if (!held) return;
        // Kapıya dönüp yanaşır.
        float side = Mathf.Sign(lifter.transform.position.x - transform.position.x);
        var s = lifter.transform.localScale;
        s.x = -Mathf.Abs(s.x) * side;
        lifter.transform.localScale = s;
        var rb = lifter.GetComponent<Rigidbody2D>();
        rb.position = new Vector2(Edge(side) + side * standOff, rb.position.y);
    }

    float Edge(float side) => side > 0 ? col.bounds.max.x : col.bounds.min.x;

    void Update()
    {
        if (!held && Blocked()) return;
        var p = transform.position;
        float shake = held ? Mathf.Sin(Time.time * 45f) * 0.01f : 0;   // tutulurken hafif titrer
        p.y = Mathf.MoveTowards(p.y, y0 + (held ? lift + shake : 0), speed * (held ? 1 : 3) * Time.deltaTime);
        transform.position = p;

        // Eller kapının alt kenarında: biri köşede, diğeri biraz daha altında.
        if (anim && held)
        {
            float side = Mathf.Sign(lifter.transform.position.x - transform.position.x), y = col.bounds.min.y;
            anim.gripF = new Vector3(Edge(side) - side * frontHandIn, y);
            anim.gripB = new Vector3(Edge(side) - side * 0.15f, y - backHandLow);
        }
    }

    // Kapının kapalı hali ile şimdiki alt kenarı arasında bir robot/kutu var mı?
    bool Blocked()
    {
        var b = col.bounds;
        float lo = y0 - b.extents.y, hi = b.min.y;
        if (hi - lo < 0.01f) return false;
        foreach (var c in Physics2D.OverlapBoxAll(new Vector2(b.center.x, (lo + hi) / 2), new Vector2(b.size.x, hi - lo), 0))
            if (c.attachedRigidbody && c.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic) return true;
        return false;
    }
}

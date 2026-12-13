using UnityEngine;

// Kırılgan zemin. Kız (1) rahat geçer. Büyük robot (10) basınca çatlar, inince arkasında çöker.
// Kız büyüğün omzundayken basarlarsa (toplam ağırlık) hemen, üstündeyken kırılır.
// Doğru çözüm: önce kız geçer, sonra büyük. Checkpoint.ResetAll() zemini onarır.
[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public class FragileFloor : MonoBehaviour
{
    public float crackMass = 5f;     // bu ağırlıkta çatlar (büyük robot)
    public float breakMass = 10.5f;  // bu ağırlıkta hemen kırılır (büyük + omzundaki kız)
    public Sprite cracked, broken;   // isteğe bağlı; yoksa renk değişir / gizlenir

    Collider2D col; SpriteRenderer sr; Sprite whole; Color color; bool crackedNow;
    readonly System.Collections.Generic.HashSet<Rigidbody2D> on = new();

    void Awake() { col = GetComponent<Collider2D>(); sr = GetComponent<SpriteRenderer>(); whole = sr.sprite; color = sr.color; }

    void FixedUpdate()
    {
        if (!col.enabled) return;
        var b = col.bounds;
        on.Clear();
        foreach (var c in Physics2D.OverlapBoxAll(new Vector2(b.center.x, b.max.y + 0.05f), new Vector2(b.size.x, 0.1f), 0))
            if (c.attachedRigidbody && c.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic) on.Add(c.attachedRigidbody);
        float mass = 0;
        foreach (var rb in on) mass += rb.mass;
        foreach (var r in FindObjectsByType<ShoulderRide>())   // omuzdaki kız fizikte yok: taşıyıcı üstteyse ağırlığı eklenir
            if (r.Riding && on.Contains(r.carrier)) mass += r.GetComponent<Rigidbody2D>().mass;

        if (mass >= breakMass) Break();
        else if (mass >= crackMass) Crack();
        else if (crackedNow) Break();   // büyük indi: arkasında çöker
    }

    void Crack()
    {
        if (crackedNow) return;
        crackedNow = true;
        Sfx.Play("floor_crack", 0.8f);
        if (cracked) sr.sprite = cracked; else sr.color = Color.Lerp(color, new Color(1f, 0.55f, 0.2f), 0.6f);
    }

    void Break()
    {
        if (!col.enabled) return;   // zaten çöktü
        Sfx.Play("floor_collapse", 0.9f);
        col.enabled = false;
        if (broken) sr.sprite = broken; else sr.enabled = false;
        Checkpoint.Hint();
    }

    public void Restore()
    {
        col.enabled = sr.enabled = true;
        crackedNow = false;
        sr.sprite = whole; sr.color = color;
    }
}

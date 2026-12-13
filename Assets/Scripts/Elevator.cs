using UnityEngine;

// Asansör: sahnedeki yeri üst kat. Activate() (ör. panel çözülünce) ile çalışır ve drop kadar aşağı iner;
// üstüne biri binince yukarı çıkar, boşalınca geri iner. Kinematik gövde, binenleri fizikle taşır.
[RequireComponent(typeof(Rigidbody2D))]
public class Elevator : MonoBehaviour
{
    public float drop = 3f, speed = 2f;
    public bool powered;
    public bool startDown;   // sahnedeki yeri alt kat: güç gelince binen olursa drop kadar yukarı çıkar

    Rigidbody2D rb; Collider2D col; Vector2 top;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        col = GetComponent<Collider2D>();
        top = rb.position + (startDown ? Vector2.up * drop : Vector2.zero);
    }

    public void Activate() => powered = true;

    void FixedUpdate()
    {
        if (!powered) return;
        var b = col.bounds;
        bool rider = false;
        foreach (var c in Physics2D.OverlapBoxAll(new Vector2(b.center.x, b.max.y + 0.05f), new Vector2(b.size.x * 0.9f, 0.1f), 0))
            if (c.attachedRigidbody && c.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic) rider = true;
        var goal = rider ? top : top + Vector2.down * drop;
        rb.MovePosition(Vector2.MoveTowards(rb.position, goal, speed * Time.fixedDeltaTime));
    }
}

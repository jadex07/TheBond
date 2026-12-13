using UnityEngine;
using UnityEngine.Events;

// Basınç plakası: üstündeki ağırlık minMass'e ulaşınca onPress (ör. Door.Open), kalkınca onRelease (Door.Close).
// Büyük robot (10) ve ağır kutu basar; kız (1) tek başına basamaz.
public class PressurePlate : MonoBehaviour
{
    public float minMass = 5f;
    public float sink = 0.1f;   // basılınca ne kadar iner (birim): yer seviyesine kadar, zemine gömülmesin
    public UnityEvent onPress = new UnityEvent(), onRelease = new UnityEvent();

    bool down; Vector3 up; SpriteRenderer sr; Color color;

    void Start() { up = transform.position; sr = GetComponent<SpriteRenderer>(); color = sr.color; }

    void FixedUpdate()
    {
        var b = sr.bounds;
        float mass = 0;
        foreach (var c in Physics2D.OverlapBoxAll(new Vector2(b.center.x, b.max.y + 0.05f), new Vector2(b.size.x, 0.1f), 0))
            if (c.attachedRigidbody && c.attachedRigidbody.bodyType == RigidbodyType2D.Dynamic) mass += c.attachedRigidbody.mass;
        bool now = mass >= minMass;
        if (now == down) return;
        down = now;
        transform.position = up + Vector3.down * (down ? sink : 0);
        sr.color = down ? new Color(0.3f, 0.9f, 0.4f) : color;
        Sfx.Play("pressure_plate", 0.6f, down ? 1 : 1.2f);
        (down ? onPress : onRelease).Invoke();
    }
}

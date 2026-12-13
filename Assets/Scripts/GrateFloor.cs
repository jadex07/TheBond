using UnityEngine;

// Izgara zemin: büyük robot yürür. Kız iki uçtaki görünmez duvara takılır, üstüne çıkamaz;
// omuzdan ızgaranın üstüne inerse aradan düşer.
public class GrateFloor : MonoBehaviour
{
    void Start()
    {
        var b = GetComponent<Collider2D>().bounds;
        foreach (float x in new[] { b.min.x, b.max.x })
        {
            var w = new GameObject("Kiz Engeli").AddComponent<BoxCollider2D>();
            w.transform.position = new Vector3(x, b.max.y + 2, 0);
            w.size = new Vector2(0.1f, 4);
            foreach (var rb in FindObjectsByType<Rigidbody2D>())
                if (!rb.GetComponent<BallForm>())
                    foreach (var c in rb.GetComponents<Collider2D>()) Physics2D.IgnoreCollision(w, c);
        }
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (c.rigidbody && c.rigidbody.GetComponent<BallForm>())
            Physics2D.IgnoreCollision(c.otherCollider, c.collider);
    }
}

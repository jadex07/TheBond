using UnityEngine;

// Open() ile açılır, Close() ile kapanır (ör. basınç plakası): normal kapı kendi boyu kadar yukarı kayar,
// lazer kapı anında geçilir olur ve söner.
public class Door : MonoBehaviour
{
    public bool laser;
    public float openTime = 0.6f;

    float t, rise; bool open; Vector3 closed; SpriteRenderer sr; Collider2D col;

    void Awake()
    {
        closed = transform.position;
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        rise = sr.bounds.size.y;
    }

    public void Open() { open = true; if (laser) col.enabled = false; }
    public void Close() { open = false; if (laser) col.enabled = true; }

    void Update()
    {
        float goal = open ? 1 : 0;
        if (t == goal) return;
        t = Mathf.MoveTowards(t, goal, Time.deltaTime / openTime);
        if (laser) { var c = sr.color; c.a = 1 - t; sr.color = c; }
        else transform.position = closed + Vector3.up * rise * Mathf.SmoothStep(0, 1, t);
    }
}

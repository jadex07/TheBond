using UnityEngine;

// Open() ile açılır: normal kapı kendi boyu kadar yukarı kayar, lazer kapı anında geçilir olur ve söner.
public class Door : MonoBehaviour
{
    public bool laser;
    public float openTime = 0.6f;

    float t = -1, rise; Vector3 closed; SpriteRenderer sr;

    public void Open()
    {
        if (t >= 0) return;
        t = 0;
        closed = transform.position;
        sr = GetComponent<SpriteRenderer>();
        rise = sr.bounds.size.y;
        if (laser) GetComponent<Collider2D>().enabled = false;
    }

    void Update()
    {
        if (t < 0 || t >= 1) return;
        t = Mathf.Min(1, t + Time.deltaTime / openTime);
        if (laser) { var c = sr.color; c.a = 1 - t; sr.color = c; }
        else transform.position = closed + Vector3.up * rise * Mathf.SmoothStep(0, 1, t);
    }
}

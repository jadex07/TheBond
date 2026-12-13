using UnityEngine;
using UnityEngine.Events;

// Kırılabilir sandık/duvar/kapı/kafes. Hit() bir vuruş (Interactable.onUse'dan, once kapalı).
// smash açıksa öfkeli büyük robot yaklaşırken/çarpınca kendiliğinden vurur. Her vuruşta ekran sarsılır, obje kararır; bitince onBreak.
public class Breakable : MonoBehaviour
{
    public int hits = 1;
    public bool smash;
    public UnityEvent onBreak = new UnityEvent();

    int max;
    Collider2D col, bigCol;
    RobotSkin big;
    float smashCd;

    void Start()
    {
        max = hits;
        col = GetComponent<Collider2D>();
    }

    void Update()
    {
        if (!smash || !Kidnap.Active || hits <= 0 || Time.time < smashCd || !col) return;
        var b = BigRobot();
        if (!b || !bigCol) return;
        var d = col.Distance(bigCol);
        if (d.isValid && d.distance < 0.6f) { smashCd = Time.time + 0.25f; Hit(); }
    }

    RobotSkin BigRobot()
    {
        if (big) return big;
        // Sahnede RobotSkin'i olup BallForm'u olmayan büyük robotu bul (kızda BallForm vardır).
        foreach (var s in FindObjectsByType<RobotSkin>())
            if (!s.GetComponent<BallForm>()) { big = s; bigCol = s.GetComponent<Collider2D>(); break; }
        return big;
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (smash && Kidnap.Active && c.rigidbody && c.rigidbody.GetComponent<RobotSkin>()) Hit();
    }

    public void Hit()
    {
        if (hits <= 0) return;
        var b = BigRobot();
        if (b) ClawPunch.Play(b.transform);
        hits--;
        CameraFollow.shake = 0.15f + 0.1f * (max - hits);
        Sfx.Play("land_heavy", 0.8f, Random.Range(0.9f, 1.1f));
        Sfx.Play(hits > 0 ? "metal_clank" : "floor_collapse", 0.7f);
        var sr = GetComponent<SpriteRenderer>();
        if (hits > 0) { sr.color = Color.Lerp(Color.white, new Color(0.45f, 0.3f, 0.3f), 1 - (float)hits / max); return; }
        onBreak.Invoke();
        gameObject.SetActive(false);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

// A/D veya oklarla yürür, Space ile zıplar. Sadece aktif robotta açık olur (RobotSwitcher yönetir).
[RequireComponent(typeof(Rigidbody2D))]
public class RobotController : MonoBehaviour
{
    public float speed = 4f;
    public float jumpSpeed = 8f;
    public float rollSpeed = 7f, rollAccel = 20f, rollBrake = 3f;   // top hali
    public float glide = 0f;   // >0: tekerlekli, hız bu ivmeyle birikir ve bırakınca yarısıyla durur (kayar); 0: anında
    [HideInInspector] public bool rolling;                           // BallForm açar/kapar
    [HideInInspector] public bool busy;                              // kapı tutarken yürüyemez (LiftDoor)

    Rigidbody2D rb;
    readonly RaycastHit2D[] hits = new RaycastHit2D[4];

    void Awake() => rb = GetComponent<Rigidbody2D>();

    // Pasif olan robot kaymasın.
    void OnDisable() { if (rb) rb.linearVelocityX = 0; }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;
        if (busy) { rb.linearVelocityX = 0; return; }

        float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0)
                - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0);
        // Top: hız yavaşça birikir, bırakınca biraz daha yuvarlanır; yokuşu yerçekimi halleder.
        if (rolling)
            rb.linearVelocityX = Mathf.MoveTowards(rb.linearVelocityX, x * rollSpeed,
                                                   (x != 0 ? rollAccel : rollBrake) * Time.deltaTime);
        else if (glide > 0)
            rb.linearVelocityX = Mathf.MoveTowards(rb.linearVelocityX, x * speed,
                                                   (x != 0 ? glide : glide * 0.5f) * Time.deltaTime);
        else
            rb.linearVelocityX = x * speed;

        if (x != 0)
        {
            var s = transform.localScale;
            s.x = Mathf.Abs(s.x) * x;
            transform.localScale = s;
        }

        // Ayağının altında bir şey varsa (zemin ya da diğer robotun kafası) zıplayabilir.
        if (!rolling && k.spaceKey.wasPressedThisFrame && Grounded())
            rb.linearVelocityY = jumpSpeed;
    }

    // İçinden geçilen (çarpışması kapalı) diğer robot zemin sayılmaz.
    public bool Grounded()
    {
        var me = GetComponent<Collider2D>();
        int n = rb.Cast(Vector2.down, hits, 0.05f);
        for (int i = 0; i < n; i++)
            if (!Physics2D.GetIgnoreCollision(me, hits[i].collider)) return true;
        return false;
    }
}

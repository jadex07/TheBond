using UnityEngine;
using UnityEngine.InputSystem;

// A/D veya oklarla yürür, Space ile zıplar. Sadece aktif robotta açık olur (RobotSwitcher yönetir).
[RequireComponent(typeof(Rigidbody2D))]
public class RobotController : MonoBehaviour
{
    public float speed = 4f;
    public float jumpSpeed = 8f;
    public float rollSpeed = 7f, rollAccel = 20f, rollBrake = 3f;   // top hali
    [HideInInspector] public bool rolling;                           // BallForm açar/kapar

    Rigidbody2D rb;
    readonly RaycastHit2D[] hits = new RaycastHit2D[4];

    void Awake() => rb = GetComponent<Rigidbody2D>();

    // Pasif olan robot kaymasın.
    void OnDisable() { if (rb) rb.linearVelocityX = 0; }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;

        float x = (k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0)
                - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0);
        // Top: hız yavaşça birikir, bırakınca biraz daha yuvarlanır; yokuşu yerçekimi halleder.
        if (rolling)
            rb.linearVelocityX = Mathf.MoveTowards(rb.linearVelocityX, x * rollSpeed,
                                                   (x != 0 ? rollAccel : rollBrake) * Time.deltaTime);
        else
            rb.linearVelocityX = x * speed;

        if (x != 0)
        {
            var s = transform.localScale;
            s.x = Mathf.Abs(s.x) * x;
            transform.localScale = s;
        }

        // Ayağının altında bir şey varsa (zemin ya da diğer robotun kafası) zıplayabilir.
        if (!rolling && k.spaceKey.wasPressedThisFrame && rb.Cast(Vector2.down, hits, 0.05f) > 0)
            rb.linearVelocityY = jumpSpeed;
    }
}

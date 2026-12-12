using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

// Sadece küçük robotta: büyük robotun kafasına inince omzuna oturur, o nereye giderse onunla gider.
// Oturuyorken kontrol ondaysa Space ile omuzdan zıplar (büyük robotun boyundan, yüksek ventlere yetişir).
[RequireComponent(typeof(RobotController))]
public class ShoulderRide : MonoBehaviour
{
    public Rigidbody2D carrier;   // büyük robot
    public Transform seat;        // büyük robotta omuz noktası (onun çocuğu, onunla döner)

    public bool Riding { get; private set; }

    RobotController ctrl; Rigidbody2D rb; SortingGroup group; float cooldown, climb = 1; Vector3 from;

    void Awake()
    {
        ctrl = GetComponent<RobotController>(); rb = GetComponent<Rigidbody2D>();
        group = gameObject.AddComponent<SortingGroup>();   // tüm parçaları tek katman olarak öne/arkaya alır
        group.sortingOrder = 100;
    }

    void Update()
    {
        cooldown -= Time.deltaTime;
        climb = Mathf.MoveTowards(climb, 1, Time.deltaTime / 0.3f);
        var k = Keyboard.current;
        if (!Riding)
        {
            // Yukarıdan inip kafasına değdiyse oturur (top halindeyken değil).
            if (cooldown <= 0 && !ctrl.rolling && rb.linearVelocityY <= 0.1f && rb.IsTouching(carrier.GetComponent<Collider2D>())
                && rb.position.y > seat.position.y - 0.3f)
                Set(true);
            // Yanındayken W/↑ ile omzuna tırmanır.
            else if (ctrl.enabled && !ctrl.rolling && k != null && (k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame)
                && Mathf.Abs(rb.position.x - carrier.position.x) < 1f && Mathf.Abs(rb.position.y - carrier.position.y) < 0.5f)
            {
                from = transform.position; climb = 0;
                Set(true);
            }
            return;
        }
        if (ctrl.enabled && k != null && k.spaceKey.wasPressedThisFrame)
        {
            Set(false);
            rb.linearVelocity = new Vector2(0, ctrl.jumpSpeed);
            cooldown = 0.4f;
        }
    }

    // Büyük robot fizikle yer değiştirdikten sonra omuz noktasına yapışır.
    void LateUpdate()
    {
        if (!Riding) return;
        // Tırmanırken yerden omza kısa bir yay çizer.
        transform.position = climb < 1 ? Vector3.Lerp(from, seat.position, climb) + Vector3.up * Mathf.Sin(climb * Mathf.PI) * 0.6f
                                       : seat.position;
        var s = transform.localScale;
        s.x = Mathf.Abs(s.x) * Mathf.Sign(carrier.transform.localScale.x);
        transform.localScale = s;
    }

    void Set(bool on)
    {
        Riding = ctrl.busy = on;
        rb.simulated = !on;                 // oturuyorken çarpışmaz, düşmez
        group.sortingOrder = on ? 0 : 100;  // otururken büyük robotun arkasında: bacakları kafasının ardında kalır
        if (on) rb.linearVelocity = Vector2.zero;
        else rb.position = new Vector2(seat.position.x, carrier.GetComponent<Collider2D>().bounds.max.y);   // kafasının tepesinden zıplar
    }
}

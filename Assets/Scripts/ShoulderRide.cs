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
    public Vector2 sitOffset = new(0, -0.65f);   // otururken ayak noktasının koltuğa göre yeri (x: büyüğün baktığı yöne)

    public bool Riding { get; private set; }

    RobotController ctrl; Rigidbody2D rb; RobotAnimator anim; SortingGroup group; float cooldown, climb = 1; Vector3 from;

    void Awake()
    {
        ctrl = GetComponent<RobotController>(); rb = GetComponent<Rigidbody2D>(); anim = GetComponent<RobotAnimator>();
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
            if (ctrl.enabled && Mathf.Abs(rb.position.x - carrier.position.x) < 1f && Mathf.Abs(rb.position.y - carrier.position.y) < 0.5f)
                Bubble.Once("W", this, 4, Bubble.Set.ride, Bubble.Set.w);   // ilk yan yana gelişte bir kez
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
        float face = Mathf.Sign(carrier.transform.localScale.x);
        var sit = seat.position + new Vector3(sitOffset.x * face, sitOffset.y);
        transform.position = climb < 1 ? Vector3.Lerp(from, sit, climb) + Vector3.up * Mathf.Sin(climb * Mathf.PI) * 0.6f : sit;
        var s = transform.localScale;
        s.x = Mathf.Abs(s.x) * face;
        transform.localScale = s;
    }

    public void Dismount() { if (Riding) Set(false); }   // kontrol noktasına dönerken

    void Set(bool on)
    {
        Riding = ctrl.busy = on;
        if (on) Sfx.Play("metal_clank", 0.4f, 1.3f);
        if (anim) anim.sitting = on;        // bacaklar öne: oturma pozu
        rb.simulated = !on;                 // oturuyorken çarpışmaz, düşmez
        group.sortingOrder = on ? 0 : 100;  // otururken büyük robotun arkasında: bacakları kafasının ardında kalır
        if (on) rb.linearVelocity = Vector2.zero;
        else rb.position = new Vector2(seat.position.x, carrier.GetComponent<Collider2D>().bounds.max.y);   // kafasının tepesinden zıplar
    }
}

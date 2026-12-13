using UnityEngine;
using UnityEngine.InputSystem;

// Sadece küçük robotta: S/↓ ile kollar, bacaklar kafanın arkasına toplanır, kafa top olup yuvarlanır.
// S/↓ ya da W/↑ ile kalkar (başının üstünde yer varsa).
[RequireComponent(typeof(RobotController))]
public class BallForm : MonoBehaviour
{
    public Transform bow;            // varsa: dönmez, topun tepesinde durur
    public Transform ball;           // varsa: ayrı top çizimi ("Ball Head" döner, "Ball Bow" dik durur); kafa son anda buna döner
    public float foldTime = 0.35f;

    public bool IsBall { get; private set; }
    public bool Folding => IsBall || fold > 0;   // top ya da dönüşüm sürüyor

    RobotController ctrl; RobotAnimator anim; Rigidbody2D rb;
    CapsuleCollider2D body; CircleCollider2D round;
    Transform spin;                  // kafa, merkezinden döner
    Transform ballSpin; SpriteRenderer headR;
    SpriteRenderer[] parts;
    Vector3[] restPos;
    Quaternion[] restRot;
    float[] side;
    bool[] onHead;
    int[] restOrder;
    Vector3 spinRest, bowRest, torso;
    float radius, angle, fold, wobble;

    void Awake()
    {
        ctrl = GetComponent<RobotController>();
        anim = GetComponent<RobotAnimator>();
        rb = GetComponent<Rigidbody2D>();
        body = GetComponent<CapsuleCollider2D>();
    }

    // RobotAnimator eklemleri Awake'te kurduğu için burada, ondan sonra hazırlanır.
    void Start()
    {
        var all = GetComponentsInChildren<SpriteRenderer>(true);
        var head = System.Array.Find(all, r => r.name == "Head");
        headR = head;
        radius = head.bounds.extents.x;
        if (ball)
        {
            // Top çizimi: kafası merkezinden döner, yarıçap çizimin yüksekliğinden (yandan taşan saçlar sayılmaz).
            ball.gameObject.SetActive(true);   // editörde kapalı durur; kapalıyken boyutu sıfır okunur
            var bh = ball.Find("Ball Head").GetComponent<SpriteRenderer>();
            ballSpin = new GameObject("Ball Spin").transform;
            ballSpin.SetParent(ball, false);
            ballSpin.position = bh.bounds.center;
            bh.transform.SetParent(ballSpin, true);
            radius = bh.bounds.extents.y;
            ball.gameObject.SetActive(false);
        }

        // Kafayı merkezinden döndürmek için araya boş bir obje.
        spin = new GameObject("Head Spin").transform;
        spin.SetParent(head.transform.parent, false);
        spin.position = head.bounds.center;
        head.transform.SetParent(spin, true);
        spinRest = spin.localPosition;
        if (bow) bowRest = bow.localPosition;

        parts = System.Array.FindAll(all, r => r != head && (!bow || !r.transform.IsChildOf(bow)) && (!ball || !r.transform.IsChildOf(ball)));
        restPos = System.Array.ConvertAll(parts, r => r.transform.localPosition);
        restRot = System.Array.ConvertAll(parts, r => r.transform.localRotation);
        restOrder = System.Array.ConvertAll(parts, r => r.sortingOrder);
        // Kafanın ineceği yer (gövdenin ortası) ve her parçanın hangi taraftan katlanacağı.
        torso = transform.InverseTransformPoint(System.Array.Find(all, r => r.name == "Body").bounds.center);
        float hx = transform.InverseTransformPoint(spin.position).x;
        side = System.Array.ConvertAll(parts, r => Mathf.Sign(transform.InverseTransformPoint(r.bounds.center).x - hx));
        // Kafanın üstündekiler (anten, saç) kafa inerken onunla birlikte iner.
        onHead = System.Array.ConvertAll(parts, r => r.bounds.min.y > spin.position.y);

        // Kafa boyunda, sürtünmesiz daire (yokuşta kendiliğinden hızlansın).
        float r = radius / Mathf.Abs(transform.lossyScale.y);
        round = gameObject.AddComponent<CircleCollider2D>();
        round.radius = r;
        round.offset = new Vector2(0, r);
        round.sharedMaterial = new PhysicsMaterial2D("Ball") { friction = 0 };
        round.enabled = false;
    }

    void Update()
    {
        var k = Keyboard.current;
        if (ctrl.enabled && !ctrl.busy && k != null)   // omuzda otururken top olmaz
        {
            bool down = k.sKey.wasPressedThisFrame || k.downArrowKey.wasPressedThisFrame;
            bool up = k.wKey.wasPressedThisFrame || k.upArrowKey.wasPressedThisFrame;
            if (!IsBall && down) Set(true);
            else if (IsBall && (down || up))
            {
                if (Free()) Set(false);
                else wobble = 0.3f;   // kalkacak yer yok: kafa sallanır
            }
        }
        if (!IsBall && fold == 0) return;

        float dt = Time.deltaTime;
        fold = Mathf.MoveTowards(fold, IsBall ? 1 : 0, dt / foldTime);
        // Üç aşama: kafa gövdeye iner → parçalar 90° dönüp kafanın arkasına girer → hepsi yere oturur.
        float a = Ease(fold / 0.35f), b = Ease((fold - 0.35f) / 0.5f), d = Ease((fold - 0.85f) / 0.15f);
        Vector3 c = transform.TransformPoint(0, radius / Mathf.Abs(transform.lossyScale.y), 0);   // topun merkezi
        Vector3 h0 = spin.parent.TransformPoint(spinRest), ha = Vector3.Lerp(h0, transform.TransformPoint(torso), a);
        Vector3 h = Vector3.Lerp(ha, c, d);

        for (int i = 0; i < parts.Length; i++)
        {
            var t = parts[i].transform;
            Vector3 from = t.parent.TransformPoint(restPos[i]) + (onHead[i] ? ha - h0 : Vector3.zero);
            t.position = Vector3.Lerp(from, h, b);
            t.localRotation = restRot[i] * Quaternion.Euler(0, 0, side[i] * 90 * b);
            parts[i].enabled = b < 0.95f;   // kafanın arkasına girdiği an gizlenir (taşan uçlar görünmesin)
            parts[i].sortingOrder = restOrder[i] - (fold > 0 ? 50 : 0);
        }

        // Kafa yerdeyken kaymadan yuvarlanıyormuş gibi döner (robot sola bakıyorsa görsel aynalı).
        spin.position = h;
        if (IsBall) angle -= rb.linearVelocityX * dt / radius * Mathf.Rad2Deg * Mathf.Sign(transform.localScale.x);
        wobble = Mathf.Max(0, wobble - dt);
        spin.localRotation = Quaternion.Euler(0, 0, Mathf.DeltaAngle(0, angle) * d + Mathf.Sin(wobble * 60) * wobble * 40);
        if (bow) bow.position = Vector3.Lerp(bow.parent.TransformPoint(bowRest), h + Vector3.up * radius, b);
        if (ball)
        {
            bool show = d > 0.5f;   // yere oturmanın ortasında kafa top çizimine döner
            ball.gameObject.SetActive(show);
            headR.enabled = !show;
            ball.position += h - ballSpin.position;
            ballSpin.localRotation = spin.localRotation;
        }

        if (fold == 0) { angle = 0; if (anim) anim.enabled = true; }   // tamamen açıldı
    }

    static float Ease(float x) => Mathf.SmoothStep(0, 1, Mathf.Clamp01(x));

    void Set(bool on)
    {
        IsBall = ctrl.rolling = on;
        Sfx.Play("ball_transform", 0.6f, on ? 1 : 0.8f);
        body.enabled = !on;
        round.enabled = on;
        if (on && anim) anim.enabled = false;
    }

    // Dik halin kapsülü şu an bir şeye çarpar mı?
    bool Free()
    {
        if (Vent.Inside == this) return false;   // ventte kalkılmaz
        var s = transform.lossyScale;
        Vector2 size = Vector2.Scale(body.size, new Vector2(Mathf.Abs(s.x), s.y));
        Vector2 center = transform.TransformPoint(body.offset) + Vector3.up * 0.05f;
        foreach (var h in Physics2D.OverlapBoxAll(center, new Vector2(size.x * 0.9f, size.y - 0.1f), 0, Physics2D.GetLayerCollisionMask(gameObject.layer)))
            if (!h.isTrigger && h.attachedRigidbody != rb) return false;
        return true;
    }
}

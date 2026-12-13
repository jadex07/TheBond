using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

// Vent ağzı. Top halindeki küçük robot ağızdayken E: vente girer / çıkar (giriş ve çıkış aynı bileşen).
// Ventte "InVent" katmanına geçer: sadece "VentWall" boru duvarlarıyla çarpışır, dünyadan geçer.
// Ventteyken (kamera ondayken) dünya kararır, yalnız etrafı aydınlanır.
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class Vent : MonoBehaviour
{
    public float reach = 0.5f;
    public bool canEnter = true, canExit = true;   // tek yönlü vent: girişte canExit, çıkışta canEnter kapalı

    public static BallForm Inside;   // ventteki robot, yoksa null
    static BallForm ball; static RobotController ctrl; static Light2D world, glow; static BondGlow bond;
    static float bright; static int frame; static Color sky;

    void Start()
    {
        if (ball) return;
        ball = FindAnyObjectByType<BallForm>();
        ctrl = ball.GetComponent<RobotController>();
        foreach (var l in FindObjectsByType<Light2D>())
            if (l.lightType == Light2D.LightType.Global) world = l;
        bright = world.intensity;
        sky = Camera.main.backgroundColor;   // ışıktan etkilenmez, elle karartılır
        bond = FindAnyObjectByType<BondGlow>();
        glow = new GameObject("Vent Glow").AddComponent<Light2D>();   // kurdelenin ışığı: büyük robota yakınken güçlenir
        glow.lightType = Light2D.LightType.Point;
        glow.color = new Color(0.2f, 0.75f, 1f);
        glow.intensity = 0;
    }

    Bubble prompt;

    void Update()
    {
        if (ctrl.enabled && ball.IsBall && Keyboard.current.eKey.wasPressedThisFrame
            && Vector2.Distance(ball.transform.position, transform.position) < reach && (Inside ? canExit : canEnter))
        {
            Inside = Inside ? null : ball;
            ball.gameObject.layer = LayerMask.NameToLayer(Inside ? "InVent" : "Default");
        }

        // balonlar: topken E (gir/çık), ilk vente ilk gelişte bir kez S (top ol)
        float dist = Vector2.Distance(ball.transform.position, transform.position);
        bool usable = ctrl.enabled && dist < reach && (Inside ? canExit : canEnter);
        if (usable && ball.IsBall && !prompt) prompt = Bubble.Make(ball, Bubble.Set.e);
        if (prompt) prompt.gameObject.SetActive(usable && ball.IsBall);
        if (ctrl.enabled && !ball.IsBall && !Inside && canEnter && dist < reach + 1) Bubble.Once("S", ball, 4, Bubble.Set.s, Bubble.Set.down);

        if (frame == Time.frameCount) return;   // karartma her karede bir kez
        frame = Time.frameCount;
        bool dark = Inside && ctrl.enabled || DarkZone.Active;
        float s = Time.deltaTime / 0.5f;
        world.intensity = Mathf.MoveTowards(world.intensity, dark ? (DarkZone.Active ? 0 : 0.05f) : bright, s * bright);
        Camera.main.backgroundColor = Color.Lerp(new Color(0, 0, 0, sky.a), sky, world.intensity / bright);
        float b = bond ? bond.Amount : 1;   // uzakta da sönmez, en az 0.6: oyuncu yolunu görsün
        if (!Inside && bond)   // karanlık bölgede kız büyüğe yaklaştıkça (omzunda en çok) bağ ışığı büyür
            b = Mathf.InverseLerp(bond.far, bond.near, Vector2.Distance(bond.transform.position, ball.transform.position));
        glow.intensity = Mathf.MoveTowards(glow.intensity, dark ? Mathf.Lerp(0.6f, 2f, b) : 0, s);
        glow.pointLightOuterRadius = Inside ? Mathf.Lerp(1f, 2f, b) : Mathf.Lerp(1.5f, 5f, b);
        glow.transform.position = ball.GetComponent<Rigidbody2D>().worldCenterOfMass;
    }
}

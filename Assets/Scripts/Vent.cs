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

    public static BallForm Inside;   // ventteki robot, yoksa null
    static BallForm ball; static RobotController ctrl; static Light2D world, glow;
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
        glow = new GameObject("Vent Glow").AddComponent<Light2D>();   // ileride fiyonkun ışığı
        glow.lightType = Light2D.LightType.Point;
        glow.pointLightOuterRadius = 1.5f;
        glow.intensity = 0;
    }

    void Update()
    {
        if (ctrl.enabled && ball.IsBall && Keyboard.current.eKey.wasPressedThisFrame
            && Vector2.Distance(ball.transform.position, transform.position) < reach)
        {
            Inside = Inside ? null : ball;
            ball.gameObject.layer = LayerMask.NameToLayer(Inside ? "InVent" : "Default");
        }

        if (frame == Time.frameCount) return;   // karartma her karede bir kez
        frame = Time.frameCount;
        bool dark = Inside && ctrl.enabled;
        float s = Time.deltaTime / 0.5f;
        world.intensity = Mathf.MoveTowards(world.intensity, dark ? 0.05f : bright, s * bright);
        Camera.main.backgroundColor = Color.Lerp(new Color(0, 0, 0, sky.a), sky, world.intensity / bright);
        glow.intensity = Mathf.MoveTowards(glow.intensity, dark ? 1 : 0, s);
        glow.transform.position = ball.GetComponent<Rigidbody2D>().worldCenterOfMass;
    }
}

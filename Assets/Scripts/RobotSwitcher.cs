using UnityEngine;
using UnityEngine.InputSystem;

// Tab ile robotlar arasında geçiş yapar; kamerayı aktif robota bağlar.
// Robotlar yan yanayken birbirinin içinden geçer, biri öbürünün kafasındaysa çarpışır.
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class RobotSwitcher : MonoBehaviour
{
    public RobotController[] robots;
    public CameraFollow cam;

    public static bool Lock;   // 3. bölüm: kız kaçırılınca Tab kapanır
    int active;

    // Hücre kapalıyken oyun kızla başlar.
    void Start() { Select(CellPod.Locked ? System.Array.FindIndex(robots, r => r.GetComponent<BallForm>()) : 0); Sfx.Loop(gameObject, "lab_ambience_loop", 0.25f); }

    void Update()
    {
        if (!CellPod.Locked && !Lock && Time.timeSinceLevelLoad > 1) Bubble.Once("Tab", robots[active], 4, Bubble.Set.tab);   // Tab ilk açılınca bir kez
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame && !CellPod.Locked && !Lock)
        { Select((active + 1) % robots.Length); Sfx.Play("switch_robot", 0.5f); }
#if UNITY_EDITOR
        // Test kısayolu: F1 aktif robotu diğerinin yanına ışınlar (build'e girmez).
        if (Keyboard.current != null && Keyboard.current.f1Key.wasPressedThisFrame)
            robots[active].GetComponent<Rigidbody2D>().position = robots[(active + 1) % robots.Length].transform.position;
#endif
    }

    void FixedUpdate()
    {
        for (int i = 0; i < robots.Length; i++)
            for (int j = i + 1; j < robots.Length; j++)
            {
                var a = robots[i].GetComponents<Collider2D>(); var b = robots[j].GetComponents<Collider2D>();
                Bounds ba = Box(a), bb = Box(b);
                bool stacked = ba.min.y > bb.max.y - 0.1f || bb.min.y > ba.max.y - 0.1f;
                foreach (var ca in a) foreach (var cb in b) Physics2D.IgnoreCollision(ca, cb, !stacked);
            }
    }

    static Bounds Box(Collider2D[] cs)
    {
        foreach (var c in cs) if (c.enabled) return c.bounds;
        return cs[0].bounds;
    }

    public void Select(int i)
    {
        active = i;
        for (int j = 0; j < robots.Length; j++) robots[j].enabled = j == i;
        cam.target = robots[i].transform;
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

// Tab ile robotlar arasında geçiş yapar; kamerayı aktif robota bağlar.
// Robotlar yan yanayken birbirinin içinden geçer, biri öbürünün kafasındaysa çarpışır.
public class RobotSwitcher : MonoBehaviour
{
    public RobotController[] robots;
    public CameraFollow cam;

    int active;

    void Start() => Select(0);

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            Select((active + 1) % robots.Length);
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

    void Select(int i)
    {
        active = i;
        for (int j = 0; j < robots.Length; j++) robots[j].enabled = j == i;
        cam.target = robots[i].transform;
    }
}

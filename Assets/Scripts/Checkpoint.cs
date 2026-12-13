using UnityEngine;
using UnityEngine.InputSystem;

// Kontrol noktası (trigger). Bir robot girince burası geçerli nokta olur.
// killZone açıksa (çukurun dibi) robot girince ikisi de son noktaya döner.
// R her zaman son noktaya döndürür; kırılgan zeminler onarılır.
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class Checkpoint : MonoBehaviour
{
    public Transform bigSpawn, smallSpawn;   // boşsa kendi konumu (küçük 1 birim sağında)
    public bool killZone;
    public bool start;   // bölüm başı: R ilk buraya döndürür

    static Checkpoint current; static float hint;

    public static void Hint() => hint = 4f;

    void OnTriggerEnter2D(Collider2D c)
    {
        if (!c.attachedRigidbody || !c.attachedRigidbody.GetComponent<RobotController>()) return;
        if (killZone) ResetAll(); else current = this;
    }

    static int frame;

    void Start() { if (!killZone && (!current || start)) current = this; }   // işaretli (yoksa ilk) nokta başlangıç olur

    void Update()
    {
        if (frame == Time.frameCount) return;   // tuşu karede bir kez dinle
        frame = Time.frameCount;
        hint -= Time.deltaTime;
        var k = Keyboard.current;
        if (k != null && k.rKey.wasPressedThisFrame) ResetAll();
    }

    public void MakeCurrent() => current = this;

    public static void ResetAll()
    {
        if (!current) return;
        Sfx.Play("retry", 0.6f);
        if (Vent.Inside) { Vent.Inside.gameObject.layer = LayerMask.NameToLayer("Default"); Vent.Inside = null; }
        foreach (var rc in FindObjectsByType<RobotController>())
        {
            var ride = rc.GetComponent<ShoulderRide>();
            if (ride && Kidnap.Active) continue;   // kafesteki kız yerinde kalır
            if (ride) ride.Dismount();
            var t = ride ? current.smallSpawn : current.bigSpawn;
            var p = t ? t.position : current.transform.position + (ride ? Vector3.right : Vector3.zero);
            var rb = rc.GetComponent<Rigidbody2D>();
            rb.position = p; rc.transform.position = p;
            rb.linearVelocity = Vector2.zero;
        }
        foreach (var f in FindObjectsByType<FragileFloor>()) f.Restore();
        hint = 0;
    }

    void OnGUI()
    {
        if (current != this || hint <= 0) return;
        var s = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(Screen.height * 0.035f), alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(0, Screen.height * 0.08f, Screen.width, Screen.height * 0.06f), "R: yeniden dene", s);
    }
}

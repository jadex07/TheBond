using System.Collections;
using UnityEngine;

// 3. bölüm: robotlardan biri alana girince tavandan pençe iner, kızı kapıp kafese götürür.
// Büyük robot öfkelenir (kırmızı, hızlı), Tab ve bağ ışığı kapanır. Kafes kırılınca Rescue() her şeyi geri açar.
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class Kidnap : MonoBehaviour
{
    public RobotController girl, big;
    public Transform claw, cage;   // pençe sprite'ı (tavanda bekler), kafesin içi
    public float rageSpeed = 6.5f;
    public UnityEngine.Events.UnityEvent onGrab = new();   // ör. LevelHint.Show

    public static bool Active;
    bool done; float normal; AudioSource alarm;

    void OnTriggerEnter2D(Collider2D c)
    {
        if (done || !c.attachedRigidbody || !c.attachedRigidbody.GetComponent<RobotController>()) return;
        done = true;
        StartCoroutine(Grab());
    }

    IEnumerator Grab()
    {
        Active = true; RobotSwitcher.Lock = true;
        var sw = FindAnyObjectByType<RobotSwitcher>();
        sw.Select(System.Array.IndexOf(sw.robots, big));
        girl.GetComponent<ShoulderRide>().Dismount();
        var rb = girl.GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.zero; rb.simulated = false;
        big.busy = true;
        Sfx.Play("alarm_loop", 0.6f);
        Vector3 top = new(girl.transform.position.x, claw.position.y), grip = girl.transform.position + Vector3.up * 2.6f;
        claw.position = top;
        yield return Move(top, grip, 0.6f, false);
        Sfx.Play("metal_clank", 0.8f);
        yield return Move(grip, top + Vector3.up * 6, 1f, true);
        rb.position = cage.position; girl.transform.position = cage.position;
        claw.gameObject.SetActive(false);
        var skin = big.GetComponent<RobotSkin>(); if (skin) skin.raging = true;
        normal = big.speed; big.speed = rageSpeed; big.busy = false;
        CameraFollow.shake = 0.3f;
        alarm = Sfx.Loop(gameObject, "alarm_loop", 0.15f);
        onGrab.Invoke();
    }

    IEnumerator Move(Vector3 a, Vector3 b, float time, bool carry)
    {
        for (float t = 0; t < 1; t += Time.deltaTime / time)
        {
            claw.position = Vector3.Lerp(a, b, Mathf.SmoothStep(0, 1, t));
            if (carry) girl.transform.position = claw.position - Vector3.up * 2.6f;
            yield return null;
        }
    }

    public void Rescue()   // kafes kırılınca (Breakable.onBreak)
    {
        if (!Active) return;
        Active = false; RobotSwitcher.Lock = false;
        girl.GetComponent<Rigidbody2D>().simulated = true;
        var skin = big.GetComponent<RobotSkin>(); if (skin) skin.raging = false;
        big.speed = normal;
        if (alarm) Destroy(alarm);
        Sfx.Play("circuit_complete", 0.7f);
    }

    void OnDestroy() { Active = false; RobotSwitcher.Lock = false; }
}

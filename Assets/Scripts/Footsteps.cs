using UnityEngine;

// Adım sesi: RobotAnimator'ın adım fazından, ayak yere bastığı an rastgele bir adım çalar (öfkede hızlı set).
// Tekerlekli robotta adım yerine hızla açılan motor döngüsü. Yüksekten inince iniş sesi.
[RequireComponent(typeof(RobotAnimator))]
public class Footsteps : MonoBehaviour
{
    public string step = "big_step_", rageStep = "big_rage_step_";   // sonuna 1..adet eklenir
    public int steps = 5, rageSteps = 10;
    public float volume = 0.6f;
    public string landSound = "land_heavy";   // boş: iniş sesi yok
    public float landVolume = 0.8f, landSpeed = 4f;   // en az bu hızla düşüp inince

    RobotAnimator anim; RobotSkin skin; Rigidbody2D rb; AudioSource wheel;
    int last; bool air; float fall;

    void Start()
    {
        anim = GetComponent<RobotAnimator>(); skin = GetComponent<RobotSkin>(); rb = GetComponent<Rigidbody2D>();
        if (anim.wheels) wheel = Sfx.Loop(gameObject, "wheel_servo_loop", 0);
        last = Count();
    }

    // Ayak cos(faz) sıfırdan geçerken yere basar; iki ayak yarım faz arayla → her π'de bir adım.
    int Count() => Mathf.FloorToInt((anim.Phase - Mathf.PI / 2) / Mathf.PI);

    void Update()
    {
        int n = Count();
        if (n != last && !anim.wheels)
        {
            bool rage = skin && skin.raging;
            Sfx.Play(rage ? rageStep + Random.Range(1, rageSteps + 1) : step + Random.Range(1, steps + 1), volume);
        }
        last = n;

        if (wheel)   // top halinde ve omuzda motor susar
            wheel.volume = anim.enabled && !anim.sitting && !anim.Air ? Mathf.Clamp01(Mathf.Abs(rb.linearVelocityX) / 4f) * volume : 0;

        if (air && !anim.Air && fall < -landSpeed && landSound != "") Sfx.Play(landSound, landVolume);
        air = anim.Air; fall = rb.linearVelocityY;
    }
}

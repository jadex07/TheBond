using UnityEngine;
using UnityEngine.Events;

// Duvar kolu. Aynı objedeki Interactable'ın onUse'una Toggle bağlanır (E ile çekilir).
// arm (kol çizimi, gövdenin çocuğu; pivotu kökünde) upAngle ile downAngle arasında döner.
// Interactable.once açıksa tek seferlik, kapalıysa tekrar tekrar açılıp kapanır.
public class Lever : MonoBehaviour
{
    public Transform arm;
    public float upAngle = 45f, downAngle = -45f, time = 0.2f;
    public bool down;
    public UnityEvent onDown = new UnityEvent(), onUp = new UnityEvent();   // ör. Door.Open / Door.Close

    float t;

    void Start() { t = down ? 1 : 0; Apply(); }

    public void Toggle()
    {
        Sfx.Play("lever", 0.7f);
        down = !down;
        (down ? onDown : onUp).Invoke();
    }

    void Update()
    {
        float target = down ? 1 : 0;
        if (t == target) return;
        t = Mathf.MoveTowards(t, target, Time.deltaTime / time);
        Apply();
    }

    public GameObject upArt, downArt;   // varsa: dönmek yerine sapın iki çizimi (yukarı / aşağı) değişir

    void Apply()
    {
        if (arm) arm.localRotation = Quaternion.Euler(0, 0, Mathf.LerpAngle(upAngle, downAngle, t));
        if (upArt) { upArt.SetActive(t < 0.5f); downArt.SetActive(t >= 0.5f); }
    }
}

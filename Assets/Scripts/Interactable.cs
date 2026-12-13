using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// Terminal, kaynak paneli vb. Doğru robot yakındayken üstünde "E" çıkar; E'ye basınca onUse çalışır
// (once açıksa tek sefer, kapalıysa her basışta; ör. kaldırmalı kapı).
public class Interactable : MonoBehaviour
{
    public RobotController user;     // bunu kullanabilen robot
    public float reach = 0.4f;       // robotun gövdesi ile objenin kenarı arası
    public bool once = true;
    public bool needGround;          // zıplarken havada kullanılamaz (ör. kutuya çıkıp yetişilen panel)
    public Color usedColor = new Color(0.3f, 0.9f, 0.4f);
    public UnityEvent onUse = new UnityEvent();       // Inspector'dan bağlanır (ör. Door.Open)

    Bubble prompt; BallForm ball; bool used;

    void Start()
    {
        ball = user.GetComponent<BallForm>();
        prompt = Bubble.Make(user, Bubble.Set.e);   // işi yapacak robotun üstünde E balonu
        prompt.gameObject.SetActive(false);
    }

    void Update()
    {
        var b = GetComponent<SpriteRenderer>().bounds;
        var near = b; near.Expand(reach * 2);   // robotun gövdesi objenin kenarına reach kadar yakın mı
        bool can = !used && user.enabled && !(ball && ball.IsBall && Vent.Inside != ball)   // ventte top halinde de kullanılır
                   && near.Intersects(user.GetComponent<Collider2D>().bounds)
                   && (!needGround || user.Grounded());
        prompt.gameObject.SetActive(can);
        if (!can || !Keyboard.current.eKey.wasPressedThisFrame) return;
        if (once) Finish();
        onUse.Invoke();
    }

    void OnDisable() { if (prompt) prompt.gameObject.SetActive(false); }   // kırılan kapı vb.

    // Bir daha kullanılamaz yapar (mini oyun çözülünce de çağrılır).
    public void Finish()
    {
        used = true;
        prompt.gameObject.SetActive(false);
        GetComponent<SpriteRenderer>().color = usedColor;
    }
}

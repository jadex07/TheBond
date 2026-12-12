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
    public Color usedColor = new Color(0.3f, 0.9f, 0.4f);
    public UnityEvent onUse = new UnityEvent();       // Inspector'dan bağlanır (ör. Door.Open)

    TextMesh prompt; BallForm ball; bool used;

    void Start()
    {
        ball = user.GetComponent<BallForm>();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        prompt = new GameObject("E Prompt").AddComponent<TextMesh>();
        prompt.font = font;
        prompt.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        prompt.GetComponent<MeshRenderer>().sortingOrder = 100;
        prompt.text = "E";
        prompt.fontSize = 48;
        prompt.characterSize = 0.09f;
        prompt.color = new Color(1f, 0.85f, 0.2f);
        prompt.anchor = TextAnchor.LowerCenter;
    }

    void Update()
    {
        var b = GetComponent<SpriteRenderer>().bounds;
        var near = b; near.Expand(reach * 2);   // robotun gövdesi objenin kenarına reach kadar yakın mı
        bool can = !used && user.enabled && !(ball && ball.IsBall)
                   && near.Intersects(user.GetComponent<Collider2D>().bounds);
        prompt.gameObject.SetActive(can);
        prompt.transform.position = new Vector3(b.center.x, b.max.y + 0.1f, 0);
        if (!can || !Keyboard.current.eKey.wasPressedThisFrame) return;
        if (once) Finish();
        onUse.Invoke();
    }

    // Bir daha kullanılamaz yapar (mini oyun çözülünce de çağrılır).
    public void Finish()
    {
        used = true;
        prompt.gameObject.SetActive(false);
        GetComponent<SpriteRenderer>().color = usedColor;
    }
}

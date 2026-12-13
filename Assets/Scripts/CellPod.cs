using UnityEngine;

// Başlangıç hücresi: kapalıyken robotun önünde çizilir ve yan duvarlarıyla onu içeride tutar.
// Open() (ör. kaynak kilidi çözülünce) açık çizime geçer, robotun arkasına alınır, duvarlar kalkar.
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class CellPod : MonoBehaviour
{
    public Sprite openSprite;
    public int openOrder = -5;
    public static CellPod Locked;   // kapalı hücre varken Tab çalışmaz, bağ ışığı yanmaz
    void Awake() { if (GetComponent<SpriteRenderer>().sprite != openSprite) Locked = this; }

    public void Open()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr.sprite == openSprite) return;
        sr.sprite = openSprite; sr.sortingOrder = openOrder; Locked = null;
        foreach (var c in GetComponents<Collider2D>()) c.enabled = false;
        Sfx.Play("door_open", 0.7f);
    }
}

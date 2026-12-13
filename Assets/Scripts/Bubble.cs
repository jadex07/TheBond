using System.Collections.Generic;
using UnityEngine;

// Robotun başının üstünde düşünce balonu; içinde tuş/emote çizimleri yan yana.
// Make: kalıcı (Interactable kendisi açıp kapatır). Once: anahtar başına oyunda bir kez, birkaç saniye.
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class Bubble : MonoBehaviour
{
    public static Emotes Set => set ? set : set = Resources.Load<Emotes>("Emotes");
    static Emotes set;
    static readonly HashSet<string> shown = new();

    Collider2D target;

    public static Bubble Make(Component over, params Sprite[] content)
    {
        var sr = Sprite(new GameObject("Balon").transform, Set.bubble, 200);
        var b = sr.gameObject.AddComponent<Bubble>();
        b.target = over.GetComponent<Collider2D>();
        b.transform.localScale = Vector3.one * 0.15f;
        if (Set.lines) Sprite(b.transform, Set.lines, 199).transform.localPosition = new Vector3(-0.28f, 2.19f, 0);   // PSD'deki yeri
        // balonun gövdesi (kuyruk hariç) merkezin ~1.2 birim üstünde, ~8x6 birim
        float h = 3.6f, gap = 0.4f, x = 0;
        var parts = new List<SpriteRenderer>();
        foreach (var c in content)
        {
            var p = Sprite(b.transform, c, 201);
            float k = h / c.bounds.size.y;
            p.transform.localScale = Vector3.one * k;
            parts.Add(p); x += c.bounds.size.x * k + gap;
        }
        x -= gap;
        float fit = Mathf.Min(1, 7f / x), cx = -x * fit / 2;
        foreach (var p in parts)
        {
            p.transform.localScale *= fit;
            float w = p.sprite.bounds.size.x * p.transform.localScale.x;
            p.transform.localPosition = new Vector3(cx + w / 2 - p.sprite.bounds.center.x * p.transform.localScale.x, 1.2f - p.sprite.bounds.center.y * p.transform.localScale.y, 0);
            cx += w + gap * fit;
        }
        return b;
    }

    public static void Once(string key, Component over, float time, params Sprite[] content)
    {
        if (!shown.Add(key)) return;
        Destroy(Make(over, content).gameObject, time);
    }

    static SpriteRenderer Sprite(Transform parent, Sprite s, int order)
    {
        var r = new GameObject(s.name).AddComponent<SpriteRenderer>();
        r.transform.SetParent(parent, false);
        r.sprite = s; r.sortingOrder = order;
        if (Set.unlit) r.sharedMaterial = Set.unlit;
        return r;
    }

    void LateUpdate()
    {
        if (!target) { Destroy(gameObject); return; }
        var t = target.bounds;
        transform.position = new Vector3(target.transform.position.x + 0.7f, t.max.y + 0.8f, 0);
    }
}

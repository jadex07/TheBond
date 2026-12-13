using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Kaynakla kesilebilen ızgara: Interactable.onUse -> Cut() ile kıvılcım/kaynak sesi çalar,
// 1 sn beyaz-turuncu yanıp söner, ardından tüm Collider2D ve SpriteRenderer'ı kapatıp onCut tetikler.
public class WeldGrate : MonoBehaviour
{
    public UnityEvent onCut = new UnityEvent();

    bool cut;

    public void Cut()
    {
        if (cut) return;
        cut = true;
        Sfx.Play("sparks", 0.8f);
        Sfx.Play("weld_loop", 0.5f);
        StartCoroutine(CutRoutine());
    }

    IEnumerator CutRoutine()
    {
        var sr = GetComponent<SpriteRenderer>();
        var hot = new Color(1f, 0.5f, 0.1f);
        for (float t = 0; t < 1f; t += Time.deltaTime)
        {
            sr.color = Color.Lerp(Color.white, hot, Mathf.PingPong(t * 8f, 1f));
            yield return null;
        }
        foreach (var c in GetComponents<Collider2D>()) c.enabled = false;
        sr.enabled = false;
        onCut.Invoke();
    }
}

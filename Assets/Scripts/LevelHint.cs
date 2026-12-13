// Sahne başında ve UnityEvent tetiklemesinde ekranın alt-orta kısmında soluklaşan ipucu gösterir.
using UnityEngine;

public class LevelHint : MonoBehaviour
{
    public string[] lines;
    public float showTime = 5f;
    public float fade = 1f;

    float t;
    GUIStyle style;

    void Start() { if (lines == null || lines.Length == 0) enabled = false; }

    public void Show(string text)
    {
        lines = string.IsNullOrEmpty(text) ? null : new[] { text };
        t = 0f;
        enabled = lines != null;
    }

    void Update()
    {
        if ((t += Time.deltaTime) >= showTime + Mathf.Max(fade, 0f)) enabled = false;
    }

    void OnGUI()
    {
        if (lines == null || lines.Length == 0) return;
        style ??= new GUIStyle { alignment = TextAnchor.UpperCenter, wordWrap = true, normal = { textColor = Color.white } };
        style.fontSize = Mathf.RoundToInt(Screen.height * 0.03f);
        float a = t < showTime ? 1f : Mathf.Clamp01(1f - (t - showTime) / Mathf.Max(fade, 0.0001f));
        string s = string.Join("\n", lines);
        var prev = GUI.color;
        var r = new Rect(Screen.width * 0.05f, Screen.height * 0.8f, Screen.width * 0.9f, Screen.height * 0.2f);
        GUI.color = new Color(0f, 0f, 0f, a * 0.7f);
        GUI.Label(new Rect(r.x + 2f, r.y + 2f, r.width, r.height), s, style);
        GUI.color = new Color(1f, 1f, 1f, a);
        GUI.Label(r, s, style);
        GUI.color = prev;
    }
}

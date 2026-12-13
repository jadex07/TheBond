using System.Collections.Generic;
using UnityEngine;

// Kablo/kaynak: parçalara tıklayınca 90° döner. Akım soldaki girişten sağdaki çıkışa ulaşınca çözülür.
// Her açılışta yeni bir devre üretilir. Fareyle oynanır.
public class CableGame : Minigame
{
    public int size = 4;
    public float time = 20f;   // biterse yeni devre üretilir

    const float Cell = 72, Gap = 4;
    static readonly Vector2Int[] Dir = { new(-1, 0), new(0, 1), new(1, 0), new(0, -1) };   // K, D, G, B (bit 1,2,4,8)

    int[,] m;                 // her hücrenin açık kenarları (bit maskesi)
    int inRow, outRow;
    HashSet<Vector2Int> power = new HashSet<Vector2Int>();
    float solvedAt = -1, left, timeoutAt = -9;
    GUIStyle textStyle;

    static int Rot(int k) => ((k << 1) | (k >> 3)) & 15;   // saat yönünde 90°

    readonly Dictionary<string, Texture2D> tex = new Dictionary<string, Texture2D>();
    Texture2D Tex(string n) => tex.TryGetValue(n, out var t) && t ? t : tex[n] = Resources.Load<Texture2D>("Pipes/" + n);

    const float Stem = Cell * 0.39f;   // çizimdeki boru gövdesinin kalınlığı
    Texture2D glow;

    // Düz borunun orta kısmı: giriş/çıkış ağzı.
    void Stub(Rect r, bool full)
    {
        GUI.DrawTextureWithTexCoords(r, Tex(full ? "straight_full" : "straight_empty"), new Rect(0.25f, 0.29f, 0.5f, 0.42f));
        if (full) Shine(r);
    }

    // Enerjili parçanın üstünde nabız gibi atan sarı parıltı.
    void Shine(Rect r)
    {
        if (!glow)
        {
            glow = new Texture2D(64, 64);
            for (int y = 0; y < 64; y++)
                for (int x = 0; x < 64; x++)
                {
                    float a = Mathf.Clamp01(1 - Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f)) / 32);
                    glow.SetPixel(x, y, new Color(1, 1, 1, a * a));
                }
            glow.Apply();
        }
        GUI.color = new Color(1f, 0.85f, 0.2f, 0.35f + 0.15f * Mathf.Sin(Time.unscaledTime * 5));
        GUI.DrawTexture(new Rect(r.x - 10, r.y - 10, r.width + 20, r.height + 20), glow);
        GUI.color = Color.white;
    }

    protected override void Build()
    {
        m = new int[size, size];
        inRow = Random.Range(0, size);
        var path = new List<Vector2Int>();
        while (!Walk(new Vector2Int(inRow, 0), path) || path.Count < size + 2) path.Clear();
        outRow = path[^1].x;

        m[inRow, 0] |= 8; m[outRow, size - 1] |= 2;
        for (int i = 1; i < path.Count; i++)
            for (int d = 0; d < 4; d++)
                if (path[i - 1] + Dir[d] == path[i]) { m[path[i - 1].x, path[i - 1].y] |= 1 << d; m[path[i].x, path[i].y] |= 1 << ((d + 2) % 4); }

        for (int r = 0; r < size; r++)   // yol dışı hücreler: düz ya da köşe parça
            for (int c = 0; c < size; c++)
                if (m[r, c] == 0) m[r, c] = Random.value < 0.5f ? 5 : 3;

        do
            for (int r = 0; r < size; r++)
                for (int c = 0; c < size; c++)
                    for (int k = Random.Range(0, 4); k > 0; k--) m[r, c] = Rot(m[r, c]);
        while (Flow());
        solvedAt = -1; left = time;
    }

    // Rastgele, kendini kesmeyen yol: sağ sütuna varınca biter.
    bool Walk(Vector2Int p, List<Vector2Int> path)
    {
        path.Add(p);
        if (p.y == size - 1) return true;
        var order = new List<int> { 0, 1, 2, 3 };
        for (int i = 0; i < 4; i++) { int j = Random.Range(i, 4); (order[i], order[j]) = (order[j], order[i]); }
        foreach (int d in order)
        {
            var n = p + Dir[d];
            if (n.x < 0 || n.y < 0 || n.x >= size || n.y >= size || path.Contains(n)) continue;
            if (Walk(n, path)) return true;
        }
        path.RemoveAt(path.Count - 1);
        return false;
    }

    // Akımı girişten yayar; çıkışa ulaştıysa true.
    bool Flow()
    {
        power.Clear();
        var q = new Queue<Vector2Int>();
        if ((m[inRow, 0] & 8) != 0) { power.Add(new Vector2Int(inRow, 0)); q.Enqueue(new Vector2Int(inRow, 0)); }
        while (q.Count > 0)
        {
            var p = q.Dequeue();
            for (int d = 0; d < 4; d++)
            {
                var n = p + Dir[d];
                if ((m[p.x, p.y] & 1 << d) == 0 || n.x < 0 || n.y < 0 || n.x >= size || n.y >= size) continue;
                if ((m[n.x, n.y] & 1 << ((d + 2) % 4)) != 0 && power.Add(n)) q.Enqueue(n);
            }
        }
        return power.Contains(new Vector2Int(outRow, size - 1)) && (m[outRow, size - 1] & 2) != 0;
    }

    protected override void Update()
    {
        base.Update();
        if (!open) return;
        if (solvedAt >= 0) { if (Time.time - solvedAt > 1f) Win(); return; }
        left -= Time.deltaTime;
        if (left <= 0) { Build(); timeoutAt = Time.time; Sfx.Play("hack_error", 0.6f); }
    }

    void OnGUI()
    {
        if (!open) return;
        textStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 18, alignment = TextAnchor.MiddleCenter };
        float g = size * Cell + (size - 1) * Gap, pad = 40;
        var p = Panel(g + pad * 2, g + pad * 2 + 50);

        for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)
            {
                var rect = new Rect(p.x + pad + c * (Cell + Gap), p.y + pad + r * (Cell + Gap), Cell, Cell);
                Box(rect, new Color(0.15f, 0.17f, 0.2f));
                if (GUI.Button(rect, GUIContent.none, GUIStyle.none) && solvedAt < 0)
                {
                    m[r, c] = Rot(m[r, c]);
                    Sfx.Play("pipe_rotate", 0.6f);
                    if (Flow()) { solvedAt = Time.time; Sfx.Play("circuit_complete", 0.7f); Sfx.Play("sparks", 0.5f); }
                }
                bool full = power.Contains(new Vector2Int(r, c)), straight = m[r, c] == 5 || m[r, c] == 10;
                int k = 0;   // çizimler: düz boru sol-sağ (10), köşe üst-sol (9); kaç kez 90° döneceğini bul
                for (int b = straight ? 10 : 9; b != m[r, c] && k < 4; k++) b = Rot(b);
                var old = GUI.matrix;
                GUIUtility.RotateAroundPivot(90 * k, rect.center);
                GUI.DrawTexture(rect, Tex((straight ? "straight_" : "corner_") + (full ? "full" : "empty")));
                GUI.matrix = old;
                if (full) Shine(rect);
            }

        float y0 = p.y + pad + inRow * (Cell + Gap) + Cell / 2, y1 = p.y + pad + outRow * (Cell + Gap) + Cell / 2;
        Stub(new Rect(p.x + 4, y0 - Stem / 2, pad - 4, Stem), true);                 // giriş
        Stub(new Rect(p.xMax - pad, y1 - Stem / 2, pad - 4, Stem), solvedAt >= 0);   // çıkış
        var bar = new Rect(p.x + pad, p.y + pad + g + 12, g, 10);                                    // süre çubuğu
        Box(bar, new Color(0.25f, 0.28f, 0.32f));
        Box(new Rect(bar.x, bar.y, g * Mathf.Clamp01(left / time), bar.height),
            left < 6 ? new Color(0.9f, 0.3f, 0.3f) : new Color(0.1f, 0.75f, 0.5f));
        GUI.Label(new Rect(p.x, p.yMax - 40, p.width, 30),
                  solvedAt >= 0 ? "Kaynak tamam"
                  : Time.time - timeoutAt < 1.5f ? "Süre bitti, devre değişti"
                  : Mathf.CeilToInt(left) + " sn   Akımı sağa ulaştır   Esc: çık", textStyle);
    }
}

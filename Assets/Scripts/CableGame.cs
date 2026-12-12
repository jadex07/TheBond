using System.Collections.Generic;
using UnityEngine;

// Kablo/kaynak: parçalara tıklayınca 90° döner. Akım soldaki girişten sağdaki çıkışa ulaşınca çözülür.
// Her açılışta yeni bir devre üretilir. Fareyle oynanır.
public class CableGame : Minigame
{
    public int size = 4;
    public float time = 20f;   // biterse yeni devre üretilir

    const float Cell = 72, Gap = 4, Pipe = 16;
    static readonly Vector2Int[] Dir = { new(-1, 0), new(0, 1), new(1, 0), new(0, -1) };   // K, D, G, B (bit 1,2,4,8)

    int[,] m;                 // her hücrenin açık kenarları (bit maskesi)
    int inRow, outRow;
    HashSet<Vector2Int> power = new HashSet<Vector2Int>();
    float solvedAt = -1, left, timeoutAt = -9;
    GUIStyle textStyle;

    static int Rot(int k) => ((k << 1) | (k >> 3)) & 15;   // saat yönünde 90°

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
        if (left <= 0) { Build(); timeoutAt = Time.time; }
    }

    void OnGUI()
    {
        if (!open) return;
        textStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 18, alignment = TextAnchor.MiddleCenter };
        float g = size * Cell + (size - 1) * Gap, pad = 40;
        var p = Panel(g + pad * 2, g + pad * 2 + 50);
        var on = new Color(1f, 0.6f, 0.15f); var off = new Color(0.45f, 0.5f, 0.55f);

        for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)
            {
                var rect = new Rect(p.x + pad + c * (Cell + Gap), p.y + pad + r * (Cell + Gap), Cell, Cell);
                Box(rect, new Color(0.15f, 0.17f, 0.2f));
                if (GUI.Button(rect, GUIContent.none, GUIStyle.none) && solvedAt < 0)
                {
                    m[r, c] = Rot(m[r, c]);
                    if (Flow()) solvedAt = Time.time;
                }
                var col = power.Contains(new Vector2Int(r, c)) ? on : off;
                float h = Cell / 2, t = Pipe / 2;
                Box(new Rect(rect.center.x - t, rect.center.y - t, Pipe, Pipe), col);
                if ((m[r, c] & 1) != 0) Box(new Rect(rect.center.x - t, rect.y, Pipe, h), col);
                if ((m[r, c] & 2) != 0) Box(new Rect(rect.center.x, rect.center.y - t, h, Pipe), col);
                if ((m[r, c] & 4) != 0) Box(new Rect(rect.center.x - t, rect.center.y, Pipe, h), col);
                if ((m[r, c] & 8) != 0) Box(new Rect(rect.x, rect.center.y - t, h, Pipe), col);
            }

        float y0 = p.y + pad + inRow * (Cell + Gap) + Cell / 2, y1 = p.y + pad + outRow * (Cell + Gap) + Cell / 2;
        Box(new Rect(p.x + 10, y0 - Pipe / 2, pad - 10, Pipe), on);                                   // giriş
        Box(new Rect(p.xMax - pad, y1 - Pipe / 2, pad - 10, Pipe), solvedAt >= 0 ? on : off);        // çıkış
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

using System.Collections.Generic;
using UnityEngine;

// Robot alfabesiyle hack. Izgarada kelimenin sembolleri sırayla seçilir: ilki herhangi bir yerden,
// sonraki öncekinin sütunundan, sonraki satırından... (sırayla). Parazit hücreler arada kilitlenir.
// Yanlış seçim süreden düşer ve yolu sıfırlar; süre biterse ızgara yeniden karışır. Fareyle oynanır.
public class HackGame : Minigame
{
    public string word = "OPEN";
    public int size = 4;
    public float time = 20f, penalty = 3f;
    public int noise = 3;               // parazit hücre sayısı
    public float noiseBlink = 1.5f;     // kaç saniyede bir açılıp kapanırlar

    // Geçici robot alfabesi (çizimler gelince sprite olacak). ALPHA[i] harfi GLYPH[i] sembolüyle gösterilir.
    const string ALPHA = "ABCDEFGHIJKLMNOPRSTUVYZ";
    const string GLYPH = "ΔΣΨΩΞΠΦΓΛΘЖЯБДИЦЧШЭЮЩЪЫ";
    const float Cell = 64, Gap = 8;

    char[,] grid;
    readonly List<Vector2Int> path = new List<Vector2Int>(), locks = new List<Vector2Int>();
    float left, solvedAt = -1, badAt = -1; Vector2Int bad; string msg;
    GUIStyle cellStyle, textStyle;

    static string G(char c) => GLYPH[ALPHA.IndexOf(c)].ToString();

    // Çözülünce i. sembol önce kısa titrer (rastgele semboller), sonra harfe döner; soldan sağa sırayla.
    string Reveal(int i, char c)
    {
        float e = Time.time - solvedAt, t = 0.25f + 0.15f * i;
        if (e >= t) return c.ToString();
        if (e >= t - 0.25f) return GLYPH[Random.Range(0, GLYPH.Length)].ToString();
        return G(c);
    }

    protected override void Build()
    {
        word = word.ToUpperInvariant();
        var sol = Solution();
        grid = new char[size, size];
        for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)   // bir kısmı kelimenin harfi (tuzak), gerisi rastgele
                grid[r, c] = Random.value < 0.3f ? word[Random.Range(0, word.Length)] : ALPHA[Random.Range(0, ALPHA.Length)];
        for (int i = 0; i < sol.Count; i++) grid[sol[i].x, sol[i].y] = word[i];

        var free = new List<Vector2Int>();
        for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)
                if (!sol.Contains(new Vector2Int(r, c))) free.Add(new Vector2Int(r, c));
        locks.Clear();
        for (int i = 0; i < noise && free.Count > 0; i++)
        {
            int k = Random.Range(0, free.Count);
            locks.Add(free[k]); free.RemoveAt(k);
        }
        path.Clear();
        left = time; solvedAt = -1;
        msg = "İlk sembol herhangi bir yerden. Sonra sırayla satır/sütun. Seçili sembole tıklayınca geri alınır.";
    }

    // Kurala uyan rastgele bir yol (x = satır, y = sütun).
    List<Vector2Int> Solution()
    {
        while (true)
        {
            var p = new List<Vector2Int> { new Vector2Int(Random.Range(0, size), Random.Range(0, size)) };
            bool col = Random.value < 0.5f;   // ilk adım sütundan mı satırdan mı
            for (int k = 1; k < word.Length; k++)
            {
                var opts = new List<Vector2Int>();
                for (int i = 0; i < size; i++)
                {
                    var c = (k % 2 == 1) == col ? new Vector2Int(i, p[k - 1].y) : new Vector2Int(p[k - 1].x, i);
                    if (!p.Contains(c)) opts.Add(c);
                }
                if (opts.Count == 0) break;   // sıkıştı, baştan dene
                p.Add(opts[Random.Range(0, opts.Count)]);
            }
            if (p.Count == word.Length) return p;
        }
    }

    bool Locked(Vector2Int c) => (int)(Time.time / noiseBlink) % 2 == 0 && locks.Contains(c);

    // Sıradaki seçim sütundan mı? İkinci seçim serbest (satır ya da sütun), sonrası sırayla değişir.
    bool ColNext() => (path.Count % 2 == 1) == (path[1].y == path[0].y);

    bool InLine(Vector2Int c)
    {
        if (path.Count == 0) return true;
        var a = path[path.Count - 1];
        if (path.Count == 1) return c.x == a.x || c.y == a.y;
        return ColNext() ? c.y == a.y : c.x == a.x;
    }

    void Pick(Vector2Int c)
    {
        int at = path.IndexOf(c);
        if (at >= 0) { path.RemoveRange(at, path.Count - at); msg = "Geri alındı"; return; }   // cezasız geri alma
        if (Locked(c)) return;
        if (InLine(c) && grid[c.x, c.y] == word[path.Count])
        {
            path.Add(c);
            if (path.Count == word.Length) { solvedAt = Time.time; msg = "Erişim sağlandı"; }
            else msg = "Sıradaki: mavi " + (path.Count == 1 ? "satır veya sütunda" : ColNext() ? "sütunda" : "satırda");
            return;
        }
        left -= penalty; path.Clear();
        bad = c; badAt = Time.time;
        msg = "Yanlış! -" + penalty + " sn";
    }

    protected override void Update()
    {
        base.Update();
        if (!open) return;
        if (solvedAt >= 0) { if (Time.time - solvedAt > 0.85f + 0.15f * word.Length) Win(); return; }
        left -= Time.deltaTime;
        if (left <= 0) { Build(); msg = "Süre bitti, semboller karıştı"; }
    }

    void OnGUI()
    {
        if (!open) return;
        cellStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 30, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        textStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 18, wordWrap = true };

        float g = size * Cell + (size - 1) * Gap, side = 260, pad = 20;
        var p = Panel(g + side + pad * 3, g + pad * 2);
        bool done = solvedAt >= 0;

        for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)
            {
                var v = new Vector2Int(r, c);
                var rect = new Rect(p.x + pad + c * (Cell + Gap), p.y + pad + r * (Cell + Gap), Cell, Cell);
                bool on = path.Contains(v), locked = !on && Locked(v);
                bool line = !done && path.Count > 0 && !on && InLine(v);
                bool dim = !done && path.Count > 0 && !on && !line;
                if (line) Box(new Rect(rect.x - 3, rect.y - 3, Cell + 6, Cell + 6), new Color(0.55f, 0.8f, 1f));   // kenarlık
                Box(rect, on ? new Color(0.1f, 0.75f, 0.5f)
                    : v == bad && Time.time - badAt < 0.3f ? new Color(0.9f, 0.25f, 0.25f)
                    : locked ? new Color(0.06f, 0.06f, 0.07f)
                    : line ? new Color(0.15f, 0.45f, 0.95f)
                    : dim ? new Color(0.13f, 0.14f, 0.16f) : new Color(0.24f, 0.27f, 0.32f));
                GUI.contentColor = dim || locked ? new Color(1, 1, 1, 0.35f) : Color.white;
                string label = locked ? "#" : done && on ? Reveal(path.IndexOf(v), grid[r, c]) : G(grid[r, c]);
                if (GUI.Button(rect, label, cellStyle) && !done) Pick(v);
            }
        GUI.contentColor = Color.white;

        float x = p.x + pad * 2 + g, y = p.y + pad;
        GUI.Label(new Rect(x, y, side, 24), "Hedef", textStyle);
        for (int i = 0; i < word.Length; i++)
        {
            var rect = new Rect(x + i * 46, y + 28, 40, 44);
            Box(rect, i < path.Count ? new Color(0.1f, 0.75f, 0.5f) : new Color(0.25f, 0.28f, 0.32f));
            GUI.Label(rect, done ? Reveal(i, word[i]) : G(word[i]), cellStyle);
        }
        y += 90;
        GUI.Label(new Rect(x, y, side, 24), "Süre " + Mathf.CeilToInt(Mathf.Max(0, left)) + " sn", textStyle);
        Box(new Rect(x, y + 28, side, 12), new Color(0.25f, 0.28f, 0.32f));
        Box(new Rect(x, y + 28, side * Mathf.Clamp01(left / time), 12),
            left < 6 ? new Color(0.9f, 0.3f, 0.3f) : new Color(0.1f, 0.75f, 0.5f));
        GUI.Label(new Rect(x, y + 52, side, 80), msg, textStyle);
        GUI.Label(new Rect(x, p.yMax - pad - 24, side, 24), "Esc: çık", textStyle);
    }
}

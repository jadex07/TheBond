using System.Collections.Generic;
using UnityEngine;

// Robot alfabesiyle hack. Izgarada kelimenin sembolleri sırayla seçilir: ilki herhangi bir yerden,
// sonraki öncekinin sütunundan, sonraki satırından... (sırayla). Parazit hücreler arada kilitlenir.
// Yanlış seçim süreden düşer ve yolu sıfırlar; süre biterse ızgara yeniden karışır. Fareyle oynanır.
public class HackGame : Minigame
{
    public string word = "OPEN";         // çözülünce görünen kelime; uzunluğu şifre uzunluğu (en fazla 4, panelde 4 kutu var)
    public int size = 4;                // 4 ya da 5; panel görseli buna göre seçilir
    public float time = 20f, penalty = 3f;
    public int noise = 3;               // parazit hücre sayısı
    public float noiseBlink = 1.5f;     // kaç saniyede bir açılıp kapanırlar

    // Resources/Hack/sym00-14. Şifre her açılışta ilk 6 çizilmiş sembolden rastgele seçilir; gerisi sadece tuzak.
    const int Symbols = 15, Own = 6;

    // Panel görselindeki konumlar (Resources/Hack/panel4-5, 820x663 piksel).
    const float W = 820, H = 663, Tile = 64, Pitch = 67.2f, SlotX = 489.5f, SlotY = 95.5f, SlotPitch = 72, SlotTile = 72;
    static readonly Vector2 Grid4 = new Vector2(106, 108), Grid5 = new Vector2(69.5f, 71.5f);
    static readonly Rect Lcd = new Rect(447, 162, 301, 244);

    int[,] grid; int[] code;            // hücre ve şifre = sembol numarası
    readonly List<Vector2Int> path = new List<Vector2Int>(), locks = new List<Vector2Int>();
    float left, solvedAt = -1, badAt = -1; Vector2Int bad; string msg;
    GUIStyle cellStyle, textStyle;
    Texture2D panel; Texture2D[] sym;
    float k; Vector2 o;                 // panel ölçeği ve ekrandaki sol üst köşesi

    Rect R(float x, float y, float w, float h) => new Rect(o.x + x * k, o.y + y * k, w * k, h * k);

    // s sembolünü çizer. Çözülünce i. sembol önce kısa titrer (rastgele sembol), sonra word'ün i. harfine döner; soldan sağa sırayla.
    void Glyph(Rect r, int i, int s, bool reveal)
    {
        float e = Time.time - solvedAt, t = 0.25f + 0.15f * i;
        if (reveal && e >= t) { Box(r, new Color(0.1f, 0.75f, 0.5f)); GUI.Label(r, word[i].ToString(), cellStyle); return; }
        GUI.DrawTexture(r, sym[reveal && e >= t - 0.25f ? Random.Range(0, Symbols) : s]);
    }

    protected override void Build()
    {
        size = Mathf.Clamp(size, 4, 5);
        panel = Resources.Load<Texture2D>("Hack/panel" + size);
        if (sym == null)
        {
            sym = new Texture2D[Symbols];
            for (int i = 0; i < Symbols; i++) sym[i] = Resources.Load<Texture2D>($"Hack/sym{i:00}");
        }
        word = word.ToUpperInvariant();

        var own = new List<int>();                       // şifre: çizilmiş 6 sembolden farklı olanlar
        for (int i = 0; i < Own; i++) own.Insert(Random.Range(0, own.Count + 1), i);
        code = own.GetRange(0, Mathf.Clamp(word.Length, 1, 4)).ToArray();

        var sol = Solution();
        grid = new int[size, size];
        for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)   // bir kısmı şifrenin sembolü (tuzak), gerisi rastgele
                grid[r, c] = Random.value < 0.3f ? code[Random.Range(0, code.Length)] : Random.Range(0, Symbols);
        for (int i = 0; i < sol.Count; i++) grid[sol[i].x, sol[i].y] = code[i];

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
            for (int k = 1; k < code.Length; k++)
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
            if (p.Count == code.Length) return p;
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
        if (at >= 0) { path.RemoveRange(at, path.Count - at); msg = "Geri alındı"; Sfx.Play("ui_click"); return; }   // cezasız geri alma
        if (Locked(c)) return;
        if (InLine(c) && grid[c.x, c.y] == code[path.Count])
        {
            path.Add(c);
            Sfx.Play(path.Count == code.Length ? "hack_success" : "hack_beep", 0.6f);
            if (path.Count == code.Length) { solvedAt = Time.time; msg = "Erişim sağlandı"; }
            else msg = "Sıradaki: mavi " + (path.Count == 1 ? "satır veya sütunda" : ColNext() ? "sütunda" : "satırda");
            return;
        }
        left -= penalty; path.Clear();
        bad = c; badAt = Time.time;
        msg = "Yanlış! -" + penalty + " sn";
        Sfx.Play("hack_error", 0.6f);
    }

    protected override void Update()
    {
        base.Update();
        if (!open) return;
        if (solvedAt >= 0) { if (Time.time - solvedAt > 0.85f + 0.15f * code.Length) Win(); return; }
        left -= Time.deltaTime;
        if (left <= 0) { Build(); msg = "Süre bitti, semboller karıştı"; Sfx.Play("hack_error", 0.6f); }
    }

    void OnGUI()
    {
        if (!open) return;
        // Panel ekrana sığacak kadar ölçeklenir ve ortalanır.
        k = Mathf.Min(1.25f, Screen.width * 0.95f / W, Screen.height * 0.95f / H);
        o = new Vector2((Screen.width - W * k) / 2, (Screen.height - H * k) / 2);
        Box(new Rect(0, 0, Screen.width, Screen.height), new Color(0, 0, 0, 0.6f));
        GUI.DrawTexture(R(0, 0, W, H), panel);

        cellStyle ??= new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
        textStyle ??= new GUIStyle(GUI.skin.label) { wordWrap = true };
        cellStyle.fontSize = Mathf.RoundToInt(34 * k);
        textStyle.fontSize = Mathf.RoundToInt(20 * k);
        textStyle.normal.textColor = new Color(0.08f, 0.1f, 0.13f);
        bool done = solvedAt >= 0;
        var g0 = size == 5 ? Grid5 : Grid4;

        for (int r = 0; r < size; r++)
            for (int c = 0; c < size; c++)
            {
                var v = new Vector2Int(r, c);
                var rect = R(g0.x + c * Pitch, g0.y + r * Pitch, Tile, Tile);
                bool on = path.Contains(v), locked = !on && Locked(v);
                bool line = !done && path.Count > 0 && !on && InLine(v);
                bool dim = !done && path.Count > 0 && !on && !line;
                if (line) Box(new Rect(rect.x - 3, rect.y - 3, rect.width + 6, rect.height + 6), new Color(1f, 0.85f, 0.2f));   // sarı kenarlık
                if (locked) Box(rect, new Color(0.06f, 0.06f, 0.07f));
                else Glyph(rect, path.IndexOf(v), grid[r, c], done && on);
                if (!done && on) Box(rect, new Color(0.1f, 0.75f, 0.5f, 0.5f));
                if (v == bad && Time.time - badAt < 0.3f) Box(rect, new Color(0.9f, 0.25f, 0.25f, 0.6f));
                if (dim) Box(rect, new Color(0, 0, 0, 0.5f));
                if (!done && GUI.Button(rect, GUIContent.none, GUIStyle.none)) Pick(v);
            }

        for (int i = 0; i < code.Length; i++)
        {
            var rect = R(SlotX + i * SlotPitch - SlotTile / 2, SlotY - SlotTile / 2, SlotTile, SlotTile);
            Glyph(rect, i, code[i], done);
            if (!done && i < path.Count) Box(rect, new Color(0.1f, 0.75f, 0.5f, 0.5f));
        }

        var s = R(Lcd.x + 14, Lcd.y + 12, Lcd.width - 28, Lcd.height - 24);
        float lh = textStyle.fontSize * 1.4f;
        GUI.Label(new Rect(s.x, s.y, s.width, lh), "Süre " + Mathf.CeilToInt(Mathf.Max(0, left)) + " sn", textStyle);
        Box(new Rect(s.x, s.y + lh, s.width, 12 * k), new Color(0.45f, 0.45f, 0.47f));
        Box(new Rect(s.x, s.y + lh, s.width * Mathf.Clamp01(left / time), 12 * k),
            left < 6 ? new Color(0.9f, 0.3f, 0.3f) : new Color(0.1f, 0.75f, 0.5f));
        GUI.Label(new Rect(s.x, s.y + lh + 24 * k, s.width, s.height - lh * 2 - 24 * k), msg, textStyle);
        GUI.Label(new Rect(s.x, s.yMax - lh, s.width, lh), "Esc: çık", textStyle);
    }
}

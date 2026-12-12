using System.Collections.Generic;
using UnityEngine;

// Büyük robotun çizim takımları: normal, öfke (kırmızı) ve sola bakış (ayrıntılı ters çizim).
// Parçalar ada göre eşleşir. Sola bakarken robot yine aynalanır; ters çizimin sprite'ları flipX ile
// çizildiği gibi görünür. Ters çizimde panel öndeki kolda, pençe arkadaki kolda: eller yer değiştirir.
[RequireComponent(typeof(RobotAnimator))]
[DefaultExecutionOrder(100)]   // BallForm kafayı yeniden bağladıktan sonra dinlenme pozunu kaydeder
public class RobotSkin : MonoBehaviour
{
    public GameObject normal, rage, left;   // PSD prefab'ları (öfke yoksa boş)
    public bool raging;                     // RageMode açar/kapar
    public bool blueAntenna = true;         // antenlerde mavi çizim

    // Sola bakışta yer değiştiren el çiftleri. Büyük: pençe↔panel, parmak↔kablo. Kız: pençe↔kaynak.
    public string[] handSwap = { "Claw Hand", "Hack Panel", "Claw Fingers", "Hack Cable" };

    readonly Dictionary<string, string> leftSwap = new();
    HashSet<string> handNames;   // RobotAnimator her kare yerlerini yeniden yazar
    BallForm ball;

    SpriteRenderer[] parts; Vector3[] rest; bool[] hand;
    SpriteRenderer[][] src;   // [takım][parça]: kullanılacak çizim (yoksa parça gizlenir)
    Vector3[][] delta;        // [takım][parça]: çizimin tuvaldeki yerine kayma (ebeveyn ekseninde)
    RobotAnimator anim; int state = -1;

    // RobotAnimator parçaları Awake'te eklemlere bağladıktan sonra, dinlenme pozundayken.
    void Start()
    {
        anim = GetComponent<RobotAnimator>();
        ball = GetComponent<BallForm>();
        for (int i = 0; i + 1 < handSwap.Length; i += 2) { leftSwap[handSwap[i]] = handSwap[i + 1]; leftSwap[handSwap[i + 1]] = handSwap[i]; }
        handNames = new(leftSwap.Keys);
        var baseMap = Map(normal);
        parts = System.Array.FindAll(GetComponentsInChildren<SpriteRenderer>(true), r => baseMap.ContainsKey(r.name));   // top çizimi hariç
        rest = System.Array.ConvertAll(parts, r => r.transform.localPosition);
        hand = System.Array.ConvertAll(parts, r => handNames.Contains(r.name));
        var sets = new[] { baseMap, Map(rage), Map(left) };
        src = new SpriteRenderer[3][]; delta = new Vector3[3][];
        for (int s = 0; s < 3; s++)
        {
            src[s] = new SpriteRenderer[parts.Length]; delta[s] = new Vector3[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                string n = parts[i].name;
                if (s == 2 && leftSwap.TryGetValue(n, out var swapped)) n = swapped;
                if (!sets[s].TryGetValue(n, out var r) || !baseMap.TryGetValue(parts[i].name, out var b)) continue;
                src[s][i] = r;
                var p = r.transform.localPosition;
                if (s == 2) p.x = -p.x;   // aynalı robotta ters çizim
                var t = parts[i].transform;
                delta[s][i] = t.parent.InverseTransformVector(transform.TransformVector(p - b.transform.localPosition));
            }
        }
    }

    static Dictionary<string, SpriteRenderer> Map(GameObject prefab)
    {
        var m = new Dictionary<string, SpriteRenderer>();
        if (prefab) foreach (var r in prefab.GetComponentsInChildren<SpriteRenderer>(true)) m[r.name] = r;
        return m;
    }

    void LateUpdate()
    {
        if (ball && ball.Folding) { state = -1; return; }   // top olurken BallForm yönetir; açılınca yeniden uygulanır
        int s = raging && rage ? 1 : transform.localScale.x < 0 ? 2 : 0;
        if (s != state)
        {
            state = s;
            for (int i = 0; i < parts.Length; i++)
            {
                var r = src[s][i];
                // mavi çizimi olan antenin normal çizimi gizlenir; mavi yoksa (öfke) normal anten kalır
                int blue = blueAntenna ? System.Array.FindIndex(parts, p => p.name == parts[i].name + " Blue") : -1;
                parts[i].enabled = r && !(blue >= 0 && src[s][blue]);
                if (!r) continue;
                parts[i].sprite = r.sprite;
                parts[i].sortingOrder = r.sortingOrder;
                parts[i].flipX = s == 2;
                if (!hand[i]) parts[i].transform.localPosition = rest[i] + delta[s][i];
            }
        }
        if (anim.enabled)
            for (int i = 0; i < parts.Length; i++)
                if (hand[i]) parts[i].transform.localPosition += delta[s][i];
    }
}

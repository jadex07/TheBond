using UnityEngine;

// Karanlık bölge: kontrol edilen robot alanın içindeyken dünya kararır (Vent'in karartması),
// yalnız kızın bağ ışığı yanar; kız büyüğe yaklaştıkça (omzunda en çok) ışık büyür.
[RequireComponent(typeof(Collider2D))]
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class DarkZone : MonoBehaviour
{
    public static bool Active;

    RobotController[] robots; Collider2D zone;

    void Start() { robots = FindObjectsByType<RobotController>(); zone = GetComponent<Collider2D>(); }

    void Update() => Active = System.Array.Exists(robots, r => r.enabled && zone.OverlapPoint(r.transform.position));

    void OnDisable() => Active = false;
}

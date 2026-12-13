using UnityEngine;
using UnityEngine.Events;

// Bond kapısı: iki robot da bu alanın içindeyken (ayak noktası) bir kez tetiklenir, ör. Door.Open.
[RequireComponent(typeof(Collider2D))]
public class BondZone : MonoBehaviour
{
    public UnityEvent onBond;

    RobotController[] robots; Collider2D zone; bool done;

    void Start() { robots = FindObjectsByType<RobotController>(); zone = GetComponent<Collider2D>(); }

    void Update()
    {
        if (done || !System.Array.TrueForAll(robots, r => zone.OverlapPoint(r.transform.position))) return;
        done = true;
        onBond.Invoke();
    }
}

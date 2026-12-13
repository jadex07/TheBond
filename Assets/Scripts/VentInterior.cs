using UnityEngine;

// Vent borusunun içi: yalnız kız ventteyken görünür (dışarıdan bakınca boru gizli).
public class VentInterior : MonoBehaviour
{
    SpriteRenderer[] parts;
    void Start() => parts = GetComponentsInChildren<SpriteRenderer>(true);
    void Update() { foreach (var r in parts) r.enabled = Vent.Inside; }
}

using UnityEngine;

// Kamerayı hedefin biraz üstünde yumuşakça takip ettirir.
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smooth = 5f;
    public Vector2 offset = new(0f, 1.5f);

    public static float shake;   // >0: o kadar birim sarsar, hızla söner (kırılan kapı vb.)

    void LateUpdate()
    {
        if (!target) return;
        Vector3 goal = (Vector2)target.position + offset;
        goal.z = transform.position.z;
        transform.position = Vector3.Lerp(transform.position, goal, smooth * Time.deltaTime);
        if (shake > 0) { transform.position += (Vector3)Random.insideUnitCircle * shake; shake = Mathf.MoveTowards(shake, 0, Time.deltaTime); }
    }
}

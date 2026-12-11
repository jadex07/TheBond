using UnityEngine;

// Kamerayı hedefin biraz üstünde yumuşakça takip ettirir.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smooth = 5f;
    public Vector2 offset = new(0f, 1.5f);

    void LateUpdate()
    {
        if (!target) return;
        Vector3 goal = (Vector2)target.position + offset;
        goal.z = transform.position.z;
        transform.position = Vector3.Lerp(transform.position, goal, smooth * Time.deltaTime);
    }
}

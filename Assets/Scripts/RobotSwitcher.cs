using UnityEngine;
using UnityEngine.InputSystem;

// Tab ile robotlar arasında geçiş yapar; kamerayı aktif robota bağlar.
public class RobotSwitcher : MonoBehaviour
{
    public RobotController[] robots;
    public CameraFollow cam;

    int active;

    void Start() => Select(0);

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame)
            Select((active + 1) % robots.Length);
    }

    void Select(int i)
    {
        active = i;
        for (int j = 0; j < robots.Length; j++) robots[j].enabled = j == i;
        cam.target = robots[i].transform;
    }
}

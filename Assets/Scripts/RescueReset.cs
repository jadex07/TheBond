using UnityEngine;
using UnityEngine.InputSystem;

// 3. bölüm, takılmalara karşı: R her zaman kurtarma noktasına atar; kız hâlâ kapsüldeyse kapsül kırılır.
public class RescueReset : MonoBehaviour
{
    public Checkpoint point;
    public Breakable capsule;

    void Update()
    {
        if (Keyboard.current == null || !Keyboard.current.rKey.wasPressedThisFrame) return;
        if (capsule && capsule.gameObject.activeSelf) { capsule.hits = 1; capsule.Hit(); }
        point.MakeCurrent();
        Checkpoint.ResetAll();
    }
}

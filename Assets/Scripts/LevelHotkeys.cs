using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Test kısayolu: F2 Bölüm 1, F3 Bölüm 2, F4 Bölüm 3. Sadece editörde ve geliştirme sürümünde var.
public class LevelHotkeys : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init() { if (Debug.isDebugBuild) DontDestroyOnLoad(new GameObject("LevelHotkeys", typeof(LevelHotkeys))); }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;
        if (k.f2Key.wasPressedThisFrame) Go("Level1");
        if (k.f3Key.wasPressedThisFrame) Go("Level2");
        if (k.f4Key.wasPressedThisFrame) Go("Level3");
    }

    static void Go(string scene)
    {
        if (Application.CanStreamedLevelBeLoaded(scene)) SceneManager.LoadScene(scene);
        else Debug.Log(scene + " henüz yok ya da Build Settings'te değil.");
    }
}

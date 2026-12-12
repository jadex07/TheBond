using UnityEngine;
using UnityEngine.SceneManagement;

// Bölüm çıkışı: iki robot da alanın içindeyse ekran kararır ve Build Settings'teki sonraki sahne yüklenir.
// Omuzdaki kız da sayılır (fiziği kapalı olsa da konumuna bakılır).
public class LevelExit : MonoBehaviour
{
    public float fadeTime = 0.8f;

    RobotController[] robots; Collider2D area; float fade = -1;

    void Start() { robots = FindAnyObjectByType<RobotSwitcher>().robots; area = GetComponent<Collider2D>(); }

    void Update()
    {
        if (fade < 0)
        {
            foreach (var r in robots) if (!area.OverlapPoint(r.transform.position)) return;
            fade = 0;
            foreach (var r in robots) r.busy = true;
        }
        fade += Time.deltaTime / fadeTime;
        if (fade < 1) return;
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(next < SceneManager.sceneCountInBuildSettings ? next : 0);
    }

    void OnGUI()
    {
        if (fade <= 0) return;
        GUI.color = new Color(0, 0, 0, Mathf.Clamp01(fade));
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
    }
}

using UnityEngine;

// Tek satırla ses: Sfx.Play("hack_beep"). Klipler Resources/Audio'dan adla yüklenir.
// Her çalışta perde biraz değişir (tekrar belli olmasın); 8 kaynak sırayla kullanılır, sesler birbirini kesmez.
[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public static partial class Sfx
{
    static AudioSource[] pool;
    static int next;

    public static AudioClip Clip(string name)
    {
        var c = Resources.Load<AudioClip>("Audio/" + name);
        if (!c) Debug.LogWarning("Ses yok: " + name);
        return c;
    }

    public static void Play(string name, float volume = 1, float pitch = 1)
    {
        var c = Clip(name);
        if (!c) return;
        pool ??= new AudioSource[8];
        var s = pool[next];
        if (!s)   // ilk kez ya da sahne/oyun yeniden başladıysa
        {
            var g = GameObject.Find("Sfx") ?? new GameObject("Sfx");
            Object.DontDestroyOnLoad(g);
            s = pool[next] = g.AddComponent<AudioSource>();
        }
        next = (next + 1) % pool.Length;
        s.pitch = pitch * Random.Range(0.95f, 1.05f);
        s.PlayOneShot(c, volume);
    }

    // Objeye takılı döngü (uğultu, motor). range > 0: o kadar uzakta duyulmaz olur (kamera z=-10, range 10'dan büyük olmalı).
    public static AudioSource Loop(GameObject on, string name, float volume = 1, float range = 0)
    {
        var s = on.AddComponent<AudioSource>();
        s.clip = Clip(name); s.loop = true; s.volume = volume;
        if (range > 0)
        {
            s.spatialBlend = 1; s.rolloffMode = AudioRolloffMode.Linear;
            s.minDistance = range * 0.4f; s.maxDistance = range;
        }
        s.Play();
        return s;
    }
}

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

// Mini oyunların ortak kısmı. Interactable'ın onUse'una Play bağlanır (Interactable.once kapalı olmalı).
// Açıkken robot yürümez, Tab çalışmaz; Esc kapatır. Çözülünce Interactable kapanır ve onSolved çalışır.
public abstract class Minigame : MonoBehaviour
{
    public UnityEvent onSolved = new UnityEvent();     // ör. Door.Open

    protected bool open;
    Interactable it; RobotSwitcher sw;

    public void Play()
    {
        if (open) return;
        it = GetComponent<Interactable>();
        sw = FindAnyObjectByType<RobotSwitcher>();
        open = true;
        Sfx.Play("ui_click");
        it.user.busy = true;
        sw.enabled = false;
        Build();
    }

    protected void Close()
    {
        open = false;
        it.user.busy = false;
        sw.enabled = true;
    }

    protected void Win()
    {
        Close();
        it.Finish();
        onSolved.Invoke();
    }

    protected abstract void Build();

    protected virtual void Update()
    {
        if (open && Keyboard.current.escapeKey.wasPressedThisFrame) Close();
    }

    // Ekranın ortasında w x h boyutunda panel.
    protected static Rect Panel(float w, float h)
    {
        var r = new Rect((Screen.width - w) / 2, (Screen.height - h) / 2, w, h);
        GUI.color = new Color(0.05f, 0.07f, 0.1f, 0.92f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
        return r;
    }

    protected static void Box(Rect r, Color c)
    {
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }
}

using UnityEngine;

// Düşünce balonu çizimleri (Art/UI/emotlar.psd). Resources/Emotes.asset'ten yüklenir.
public class Emotes : ScriptableObject
{
    public Sprite bubble, lines, e, w, s, tab, up, down, ride;   // lines: balonun çevresindeki çizgiler (Katman 3), hep balonla birlikte
    public Material unlit;   // karanlıkta da görünsün
}

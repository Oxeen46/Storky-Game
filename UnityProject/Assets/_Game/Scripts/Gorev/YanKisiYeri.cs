using System;
using System.Collections.Generic;
using UnityEngine;

// Sahnedeki (ya da listenin koyduğu) bir kişiyi başka yerde tutar; silinince ya da koşul bitince asıl yerine döndürür.
// Percy'nin alçak çatıya taşınması ve Omar'ın ana görev sırasında avluda ikinci kez görünmemesi için (yan görev 1 ve 6).
public class YanKisiYeri : MonoBehaviour
{
    // Ayarlar (GorevYonetici verir)
    public Func<Transform> bul;                 // kişi henüz yoksa null
    public Func<bool> etkin;                    // null ise hep
    public Func<Vector3, Vector3> hedef;        // asıl yerden yeni yere

    // Asıl yerler: aynı kişiyi ikinci kez taşıyan, taşınmış yeri asıl sanmasın
    static readonly Dictionary<Transform, Vector3> asilYerler = new Dictionary<Transform, Vector3>();

    // Durum
    Transform kisi;
    float aranacak;

    void LateUpdate()
    {
        if (kisi == null)
        {
            if (Time.unscaledTime < aranacak) return;
            aranacak = Time.unscaledTime + 0.5f;
            kisi = bul?.Invoke();
            if (kisi == null) return;
            if (!asilYerler.ContainsKey(kisi)) asilYerler.Add(kisi, kisi.position);
        }
        Vector3 asil = asilYerler[kisi], yer = etkin == null || etkin() ? hedef(asil) : asil;
        // Küçük kaymalara (konuşmada aralık açma) dokunulmaz
        if ((kisi.position - yer).sqrMagnitude > 4f) kisi.position = yer;
    }

    void OnDestroy()
    {
        if (kisi != null && asilYerler.TryGetValue(kisi, out Vector3 asil)) kisi.position = asil;
    }
}

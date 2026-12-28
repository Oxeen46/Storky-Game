using System;
using System.Collections;
using UnityEngine;

// İş panosu (avluda): beş pano görevi. Görev 2'den sonra, serbest günde açıktır.
public partial class GorevYonetici
{
    const int panoAcilisi = 2;

    KonusmaNoktasi pano;

    // Panonun önündeki etkileşim: yalnızca serbest günde
    void PanoGuncelle()
    {
        if (pano == null)
        {
            Transform t = Yer("AvluPano");
            var g = new GameObject("PanoNoktasi");
            g.transform.SetParent(transform, false);
            g.transform.SetPositionAndRotation(t.position, t.rotation);
            pano = g.AddComponent<KonusmaNoktasi>();
            pano.yazi = "etkilesim.pano";
        }
        bool acik = BitenAna >= panoAcilisi && serbestGun && suren == null && Serbest && !IcMekanGecisi.Iceride;
        if (acik != (pano.konus != null)) pano.konus = acik ? () => StartCoroutine(PanoAc()) : (Action)null;
    }

    IEnumerator PanoAc()
    {
        int secilen = 0;
        yield return kartlar.Pano(PanoListesi(), v => secilen = v);
        if (Array.Find(Isler, i => i.Kimlik == secilen) is Is i) IsBaslat(i);
    }
}

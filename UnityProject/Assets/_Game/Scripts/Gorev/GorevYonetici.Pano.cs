using System;
using System.Collections;
using UnityEngine;

// İş panosu (avluda): beş pano görevi. Görev 1'in sonunda Omar tanıtır, sonra serbest günlerde açıktır. İstenildiği kadar iş alınır.
public partial class GorevYonetici
{
    const int panoAcilisi = 1;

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
        }
        bool acik = BitenAna >= panoAcilisi && serbestGun && suren == null && Serbest && !IcMekanGecisi.Iceride;
        pano.isaret = acik && PanoListesi().Count > 0 ? GorevSimgesi.Tur.Pano : (GorevSimgesi.Tur?)null;
        if (acik != (pano.konus != null)) pano.konus = acik ? () => StartCoroutine(PanoAc()) : (Action)null;
    }

    IEnumerator PanoAc()
    {
        int secilen = 0;
        yield return kartlar.Pano(PanoListesi(), v => secilen = v);
        if (!(Array.Find(Isler, i => i.Kimlik == secilen) is Is i)) yield break;
        OyunKaydi.YanAl(i.no);
        SesCalar.Cal(SesAdi.PanoKagit);
        OyunKaydi.TakipVer(i.Kimlik);
        isTaramasi = 0f;
        ekran.Bildir("yan.alindi", i.Metin("ad"));
    }

    // Görev 1'in sonunda Omar panoyu gösterir
    IEnumerator PanoTanit(Canli omar)
    {
        Transform t = Yer("AvluPano");
        Vector3 bak = t.position + Vector3.up * 1.35f;
        var cekim = new Diyalog.Cekim(KameraYeri(bak, bak + t.forward * 4.2f + t.right * 1.6f + Vector3.up * 0.5f), bak, 40f);
        yield return Konus(false, new[]
        {
            new Diyalog.Satir(omar, null, "kisi.omar", "m1.omar.bitti"),
            new Diyalog.Satir(omar, null, "kisi.omar", "m1.omar.pano1", cekim),
            new Diyalog.Satir(null, omar, "kisi.storky", "m1.s.pano"),
            new Diyalog.Satir(omar, null, "kisi.omar", "m1.omar.pano2", cekim),
            new Diyalog.Satir(omar, null, "kisi.omar", "m1.omar.janice"),
        });
    }
}

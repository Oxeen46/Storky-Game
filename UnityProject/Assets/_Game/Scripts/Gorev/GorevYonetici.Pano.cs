using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

// İş panosu (avluda): beş pano görevi ve isteğe bağlı gece teslimatı. Görev 2'den sonra, serbest günde açıktır.
// Gece teslimatında süre bitince teslimat iptal olmaz, geç sayılır; sona da sayılmaz. Kayıt sabaha kadar değişmez.
public partial class GorevYonetici
{
    // Kapılar "Gorev/Yerler" altında (Kaynak/Gorev/GorevKur.cs); adres anahtarı "adres." + ek
    static readonly (string kapi, string adres)[] panoEvleri =
    {
        ("Kapi4", "adres.4"), ("Kapi6", "adres.6"), ("Kapi7a", "adres.7a"), ("Kapi7b", "adres.7b"),
        ("Pano01", "adres.p01"), ("Pano02", "adres.p02"), ("Pano03", "adres.p03"), ("Pano04", "adres.p04"), ("Pano05", "adres.p05"), ("Pano06", "adres.p06"), ("Pano07", "adres.p07"),
        ("Pano08", "adres.p08"), ("Pano09", "adres.p09"), ("Pano10", "adres.p10"), ("Pano11", "adres.p11"), ("Pano12", "adres.p12"), ("Pano13", "adres.p13"),
    };
    const int panoAcilisi = 2;
    const float panoHazirlik = 90f, panoHiz = 18f;      // süre = hazırlık + yol / hız

    KonusmaNoktasi pano;
    bool panoda;
    int sonEv = -1;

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
        bool acik = BitenAna >= panoAcilisi && serbestGun && suren == null && !panoda && Serbest && !IcMekanGecisi.Iceride;
        if (acik != (pano.konus != null)) pano.konus = acik ? () => StartCoroutine(PanoAc()) : (Action)null;
    }

    IEnumerator PanoAc()
    {
        int secilen = 0;
        yield return kartlar.Pano(PanoListesi(), v => secilen = v);
        if (secilen == geceKimlik)
        {
            StopAllCoroutines();
            Temizle();
            panoda = true;
            StartCoroutine(PanoTeslimati());
        }
        else if (Array.Find(Isler, i => i.Kimlik == secilen) is Is i) IsBaslat(i);
    }

    IEnumerator PanoTeslimati()
    {
        int ev = Random.Range(0, panoEvleri.Length);
        if (ev == sonEv) ev = (ev + 1) % panoEvleri.Length;
        sonEv = ev;
        (string kapi, string adres) = panoEvleri[ev];
        teslimKalibi = Random.value < 0.5f ? "BantKundagi01" : "BantKundagi02";

        Kundak kundak = null;
        yield return Sayfalar("Gece", () => kundak = GeceAvlu(teslimKalibi));
        ekran.Bildir("pano.ust", "pano.ad");
        yield return KundakAl(kundak, "gorev.kundakAl");

        dalga.etkin = true;
        sureDurur = false;
        float kalan = panoHazirlik + Yatay(Yer(kapi).position - leylek.transform.position) / panoHiz;
        Coroutine sayac = StartCoroutine(GeriSay(() => kalan, v => kalan = v, 45f));
        yield return Teslim(kapi, "gorev.teslimEt", adres, () => { StopCoroutine(sayac); ekran.SureVer(null); }, damgaSec: () => kalan > 0f ? "gorev.zamaninda" : "pano.gec");
        bool zamaninda = kalan > 0f;
        SahneyiBirak();

        LeylekNpc omar = null;
        yield return BildirmeyeDon(() => omar = Kisi("Omar01", "AvluOmar"));
        yield return KonusmayaGit(omar, "gorev.omar");
        yield return Konus(false, (omar, !zamaninda ? "pano.omar.gec" : "pano.omar." + Random.Range(1, 4)));
        OyunKaydi.TeslimatVer(zamaninda);
        teslimKalibi = "BantKundagi01";
        yield return Sabah();
        ekran.Bildir("pano.sonuc", "pano.ad", OyunKaydi.Teslimat, OyunKaydi.ZamanindaTeslimat);
        panoda = false;
        StartCoroutine(Hikaye());
    }
}

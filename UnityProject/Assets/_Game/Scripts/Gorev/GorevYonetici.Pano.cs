using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

// Teslimat panosu (HIKAYE bölüm 17): M3'ten sonra avludaki panodan isteğe bağlı gece teslimatı. Görev beklerken ve hikâye bitince açıktır.
// Süre bitince teslimat iptal olmaz, geç sayılır. Kayıt sabaha kadar değişmez: yarıda çıkan oyuncu gündüz avludan sürer.
public partial class GorevYonetici
{
    // Kapılar "Gorev/Yerler" altında (Kaynak/Gorev/GorevKur.cs); adres anahtarı "adres." + ek
    static readonly (string kapi, string adres)[] panoEvleri =
    {
        ("Kapi4", "adres.4"), ("Kapi6", "adres.6"), ("Kapi7a", "adres.7a"), ("Kapi7b", "adres.7b"),
        ("Pano01", "adres.p01"), ("Pano02", "adres.p02"), ("Pano03", "adres.p03"), ("Pano04", "adres.p04"), ("Pano05", "adres.p05"), ("Pano06", "adres.p06"), ("Pano07", "adres.p07"),
        ("Pano08", "adres.p08"), ("Pano09", "adres.p09"), ("Pano10", "adres.p10"), ("Pano11", "adres.p11"), ("Pano12", "adres.p12"), ("Pano13", "adres.p13"),
    };
    const int panoAcilisi = 40;
    const float panoHazirlik = 90f, panoHiz = 18f;      // süre = hazırlık + yol / hız

    KonusmaNoktasi pano;
    bool panoda;
    int sonEv = -1;

    // Panonun önündeki etkileşim: yalnızca görev beklerken
    void PanoGuncelle()
    {
        if (pano == null)
        {
            Transform t = Yer("AvluPano");
            if (t == null) return;
            var g = new GameObject("PanoNoktasi");
            g.transform.SetParent(transform, false);
            g.transform.SetPositionAndRotation(t.position, t.rotation);
            pano = g.AddComponent<KonusmaNoktasi>();
            pano.yazi = "etkilesim.pano";
        }
        bool acik = Simdi >= panoAcilisi && Simdi % 10 == 0 && !panoda && Serbest && !IcMekanGecisi.Iceride && GunSaati.Simdi == GunSaati.Vakit.Gunduz;
        if (acik != (pano.konus != null)) pano.konus = acik ? PanoBaslat : (Action)null;
    }

    void PanoBaslat()
    {
        StopAllCoroutines();
        Temizle();
        panoda = true;
        StartCoroutine(PanoTeslimati());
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
        float kalan = panoHazirlik + Yatay(Yer(kapi).position - leylek.transform.position) / panoHiz;
        Coroutine sayac = StartCoroutine(GeriSay(() => kalan, v => kalan = v, 45f));
        yield return Teslim(kapi, "gorev.teslimEt", adres, () => { StopCoroutine(sayac); ekran.SureVer(null); }, damgaSec: () => kalan > 0f ? "gorev.zamaninda" : "pano.gec");
        bool zamaninda = kalan > 0f;
        SahneyiBirak();

        yield return Donus("gorev.donus");
        LeylekNpc omar = Kisi("Omar01", "AvluOmar");
        yield return KonusmayaGit(omar, "gorev.omar");
        yield return Konus(false, (omar, !zamaninda ? "pano.omar.gec" : "pano.omar." + Random.Range(1, 4)));
        OyunKaydi.TeslimatVer(zamaninda);
        yield return Sabah();
        ekran.Bildir("pano.sonuc", "pano.ad", OyunKaydi.Teslimat, OyunKaydi.ZamanindaTeslimat);
        panoda = false;
        StartCoroutine(Hikaye());
    }
}

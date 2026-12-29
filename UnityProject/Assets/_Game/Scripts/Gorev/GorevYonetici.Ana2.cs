using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Ana görev 4-6 (docs/HIKAYE.md): 4 "Timmy", 5 "Hurricane", 6 "Night Shift"
public partial class GorevYonetici
{
    // Ayarlar (süreler oynandıkça ayarlanır)
    const float geceSuresi = 360f, vipSuresi = 150f, fizzSuresi = 90f;
    static readonly string[] geceKapilari = { "Kapi7a", "Kapi7b", "Pano02", "Pano09", "Pano03", "Pano12" };

    bool sureDurur;                     // teslim sahnesinde süre işlemez
    List<string> haritaKapilari;        // Görev 6'nın bekleyen kapıları; haritada hepsi görünür

    // Görev 4 · Timmy'yi evine götür: ağır yük. Annesi evin içindedir, sesi içeriden gelir (Safa, Oturum 50)
    IEnumerator Gorev4()
    {
        Kundak kundak = null;
        yield return Sayfalar("M5_Timmy", () => { kundak = GeceAvlu(); TimmyBoyu(kundak.gameObject); model.buyukKundak = true; });
        Basladi(4);
        yield return KundakAl(kundak, "gorev.4.al");
        AgirYuk(true);
        dalga.etkin = true;
        gorevYazisi = "ipucu.agir";
        yaziBitis = Time.time + 16f;
        ekran.Altyazi("kisi.storky", "m5.storky.1", 4f);

        teslimOlcegi = LeylekModel.buyukKundakOlcegi;
        Coroutine ses = StartCoroutine(AnneSesi(Yer("Kapi5")));
        yield return Teslim("Kapi5", "gorev.4.teslim", "adres.5", () => StopCoroutine(ses));
        teslimOlcegi = 1f;
        AgirYuk(false);
        ekran.Altyazi("kisi.timmyAnne", "m4.anne.1", 2.4f);
        yield return new WaitForSeconds(2.6f);
        ekran.Altyazi("kisi.storky", "m5.s.pencere", 3f);
        yield return new WaitForSeconds(2.6f);
        // Açık pencereden girip Timmy'yi yatağına koyar
        yield return Sayfalar("M5_Yatak", () => { GeciciSil(); model.kundak = model.buyukKundak = false; });
        ekran.Altyazi("kisi.storky", "m5.storky.2", 3.5f);
        SahneyiBirak();

        LeylekNpc omar = Kisi("Omar01", "FabrikaSimone");
        yield return BildirmeyeDon();
        yield return KonusmayaGit(omar, "gorev.omar");
        yield return Konus(true, (omar, "m5.omar.2"), (null, "m5.storky.3"));
        yield return Sayfalar("M5_Sabah", null, true);
        yield return Tamamlandi(4, true, true);
    }

    // Timmy'nin kundağı: normal kundağın iki katı (Safa, Oturum 50)
    static void TimmyBoyu(GameObject kundak) => kundak.transform.localScale *= LeylekModel.buyukKundakOlcegi;

    // Yaklaşınca içeriden annesinin sesi duyulur, pencerede ışık yanar
    IEnumerator AnneSesi(Transform kapi)
    {
        var isik = new GameObject("EvIsigi").AddComponent<GeceLambasi>();
        isik.transform.SetParent(gecici, false);
        isik.transform.position = kapi.position + kapi.forward * 0.8f + kapi.right * 2.4f + Vector3.up * 2.4f;
        isik.guc = 1.3f;
        isik.menzil = 12f;
        for (int i = 1; ; i = i % 3 + 1)
        {
            while (!Serbest || Yatay(leylek.transform.position - kapi.position) > 75f) yield return null;
            ekran.Altyazi("kisi.timmyAnne", "m4.anne." + i, 2.6f);
            yield return new WaitForSeconds(12f);
        }
    }

    // Işıkta kalınca dolan gösterge
    IEnumerator Gizlen(System.Func<bool> goruldu, float dolma, System.Action<float> yaz, string yazi = "gorev.gorunme")
    {
        float g = 0f;
        while (true)
        {
            if (Serbest && !sureDurur && !Yaniyor)
            {
                float once = g;
                g = Mathf.Clamp01(g + (goruldu() ? Time.deltaTime / dolma : -Time.deltaTime * 0.35f));
                if (once < 1f && g >= 1f) SesCalar.Cal(SesAdi.Yakalandin, menu: true);
                yaz(g);
                ekran.GostergeVer(g > 0.02f ? g : (float?)null, yazi, g > 0.6f);
            }
            yield return null;
        }
    }

    // Fabrikanın içine girmesini bekler
    IEnumerator FabrikayaGir()
    {
        KapiGecisi kapi = Kapi(fabrikaSahnesi);
        while (!(Serbest && IcMekanGecisi.Iceride && IcMekanGecisi.SahneAdi == fabrikaSahnesi && icOmar != null))
        {
            if (Gec()) TestIceri(kapi);
            if (Serbest) HedefGoster("gorev.fabrikayaGir", kapi.transform.position, kapi.SimgeKonumu.y - kapi.transform.position.y);
            yield return null;
        }
    }

    // Görev 5 · fırtına: dev dalgalar, elektriği kesik kasaba. Ev yalnızca şimşek çakınca görünür
    Firtina firtina;

    void FirtinaAc()
    {
        firtina = new GameObject("Firtina").AddComponent<Firtina>();
        firtina.transform.SetParent(transform, false);
        firtina.yagmurMalzemesi = yagmurMalzemesi;
        firtina.simsekMalzemesi = halkaMalzemesi;
    }

    // Ölçüm turu için (OlcumTuru): fırtınayı görev olmadan açıp kapatır
    public void FirtinaDene(bool ac)
    {
        FirtinaKapat();
        if (ac) FirtinaAc();
    }

    void FirtinaKapat()
    {
        if (firtina != null) Destroy(firtina.gameObject);
        firtina = null;
        if (dalga != null) dalga.firtina = false;
    }

    IEnumerator Gorev5()
    {
        Kundak kundak = null;
        yield return Sayfalar("M6_Firtina", () =>
        {
            kundak = GeceAvlu();
            FirtinaAc();
        });
        Basladi(5);
        yield return KundakAl(kundak, "gorev.kundakAl");
        dalga.etkin = dalga.firtina = true;
        gorevYazisi = "ipucu.yuksekUc";
        yaziBitis = Time.time + 14f;
        GizliHedef(new Vector3(2565f, 22f, -285f), 420f, () => firtina != null && firtina.Goruluyor);
        Coroutine ipucu = StartCoroutine(SimsekIpucu());
        yield return Teslim("Kapi6", "gorev.5.bul", "adres.6");
        StopCoroutine(ipucu);
        GizliHedef(null);
        ekran.Altyazi("kisi.storky", "m5.s.uyudun", 4.5f);
        yield return new WaitForSeconds(4f);
        SahneyiBirak();

        Kisi("Omar01", "FabrikaSimone");
        yield return BildirmeyeDon();
        yield return Sayfalar("M6_Sabah", FirtinaKapat, true);
        yield return Tamamlandi(5, true, true);
    }

    IEnumerator SimsekIpucu()
    {
        while (Yatay(leylek.transform.position - Yer("Kapi6").position) > 480f || !Serbest) yield return null;
        gorevYazisi = "ipucu.simsek";
        yaziBitis = Time.time + 12f;
    }

    // Görev 6 · The Daisy'den altı kapı (sıra oyuncunun), sonra VIP
    void DaisyKur()
    {
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        GeciciSil();
        GunSaati.Gec(GunSaati.Vakit.Gece);
        model.kundak = false;
        StorkyKoy("DaisyStorky");
    }

    IEnumerator Gorev6()
    {
        yield return Sayfalar("Gece", DaisyKur);
        Basladi(6);
        while (true)
        {
            float kalan = geceSuresi;
            Coroutine sayac = null;
            var acik = new List<string>(geceKapilari);
            sureDurur = false;
            for (int i = 0; acik.Count > 0; i++)
            {
                Kundak k = KundakKoy("DaisyKundak" + (i % 2 + 1));
                yield return KundakAl(k, "gorev.6.al", () => kalan <= 0f, i + 1, geceKapilari.Length);
                if (kalan <= 0f) break;
                sayac ??= StartCoroutine(GeriSay(() => kalan, v => kalan = v, 45f));
                string kapi = null;
                yield return KapiSec(acik, v => kapi = v, () => kalan <= 0f);
                if (kapi == null) break;
                sureDurur = true;
                yield return KundakBirak(Yer(kapi).position, Yer(kapi).eulerAngles.y);
                ekran.Damgala("gorev.teslim");
                acik.Remove(kapi);
                haritaKapilari = acik;
                sureDurur = false;
            }
            haritaKapilari = null;
            if (sayac != null) StopCoroutine(sayac);
            ekran.SureVer(null);
            ekran.KenarVer(0f);
            if (acik.Count == 0) break;
            yield return Basarisiz("gorev.6.gec", DaisyKur);
        }
        yield return new WaitForSeconds(1.2f);

        // VIP: 90 saniye bitmeyen kanat gücü, denizi tek nefeste geç
        Kundak vip = null;
        yield return Sayfalar("M7_Fizzberry", () => vip = GeceAvlu());
        while (true)
        {
            ekran.Bildir("gorev.6.vip", "gorev.6.hiz");
            yield return KundakAl(vip, "gorev.kundakAl");
            gorevYazisi = "ipucu.fizzberry";
            yaziBitis = Time.time + 8f;
            float kalan = vipSuresi;
            sureDurur = false;
            Coroutine sayac = StartCoroutine(GeriSay(() => kalan, v => kalan = v, 20f)), fizz = StartCoroutine(FizzSuresi());
            void Dur()
            {
                StopCoroutine(sayac);
                StopCoroutine(fizz);
                Fizzberry(false);
                kamera.titreme = 0f;
                ekran.GostergeVer(null);
                ekran.SureVer(null);
                ekran.KenarVer(0f);
            }
            yield return Teslim("Kapi7c", "gorev.6.vipTeslim", "adres.7c", Dur, "gorev.zamaninda", () => kalan <= 0f);
            if (kalan > 0f) break;
            Dur();
            yield return Basarisiz("gorev.6.gec", () => vip = GeceAvlu());
        }
        // Kapıdaki not, sonra fazla kaçan içecek
        ekran.Altyazi("kisi.not", "m6.not", 5f);
        yield return new WaitForSeconds(5f);
        yield return Cekim(leylek.transform.position + leylek.transform.right * 1.6f + leylek.transform.forward * 1.5f + Vector3.up * 1.1f, leylek.transform.position + Vector3.up * 0.8f, 38f, 0.2f);
        ekran.Altyazi("kisi.storky", "m7.storky.2", 3f);
        yield return new WaitForSeconds(3f);
        SahneyiBirak();
        yield return Tamamlandi(6, true);
    }

    IEnumerator FizzSuresi()
    {
        Fizzberry(true);
        // Aç, yut, güç gelir; süren vızıltı başlangıç sesi bitince açılır
        SesCalar.Cal(SesAdi.FizzAc);
        SesCalar.Cal(SesAdi.Yutkunma, gecikme: 0.6f);
        SesCalar.Cal(SesAdi.EnerjiBasla, gecikme: 0.9f);
        if (enerjiSesi == null) enerjiSesi = SesCalar.Dongu(SesAdi.EnerjiDongu, transform);
        for (float t = fizzSuresi; t > 0f; t -= Serbest ? Time.deltaTime : 0f)
        {
            ekran.GostergeVer(t / fizzSuresi, "gorev.6.fizz", t < 12f);
            kamera.titreme = 0.35f;
            bool tekler = t < 10f && Mathf.Repeat(t * 3f, 1f) < 0.3f;
            if (Time.deltaTime > 0f) SesCalar.Ayarla(enerjiSesi, SesAdi.EnerjiDongu, fizzSuresi - t < 1.8f ? 0f : tekler ? 0.3f : 1f, Mathf.Lerp(0.85f, 1f, t / fizzSuresi), 8f);
            else SesCalar.Sustur(enerjiSesi);
            yield return null;
        }
        SesCalar.Cal(SesAdi.EnerjiBitti);
        ekran.GostergeVer(null);
        kamera.titreme = 0f;
        Fizzberry(false);
    }

    // Bekleyen kapılardan birine konulmasını bekler: bakılan yöndeki kapı gösterilir, çok yakındaki her zaman seçilir
    IEnumerator KapiSec(List<string> acik, System.Action<string> sonuc, System.Func<bool> birak)
    {
        haritaKapilari = acik;
        string secili = null;
        float degisim = 0f;
        while (!birak())
        {
            if (Serbest)
            {
                Vector3 p = leylek.transform.position, bak = Duz(kamera.transform.forward);
                string iyi = null;
                float enIyi = float.MaxValue;
                foreach (string ad in acik)
                {
                    Vector3 d = Duz(Yer(ad).position - p);
                    float puan = d.magnitude < 45f ? d.magnitude - 1000f : Vector3.Angle(bak, d) - (ad == secili ? 8f : 0f);
                    if (puan < enIyi) { enIyi = puan; iyi = ad; }
                }
                // Hedef titremesin: yeni seçim kısa süre korunur
                degisim -= Time.deltaTime;
                if (iyi != secili && (degisim <= 0f || enIyi < -500f || !acik.Contains(secili))) { secili = iyi; degisim = 0.6f; ekran.AdresVer(AdresAnahtari(secili)); }
                Transform k = Yer(secili);
                Vector3 halka = Zemin(k.position + k.forward * 4.5f);
                HedefGoster("gorev.6.kapi", halka, 2f, 4.5f, acik.Count);
                if (Gec()) { TestYerde(halka); sonuc(secili); break; }
                if (Yerde && Yatay(p - halka) < 4.5f && Mathf.Abs(p.y - halka.y) < 3f) { konmaIsareti.Parla(); sonuc(secili); break; }
            }
            yield return null;
        }
        ekran.AdresVer(null);
        hedefYeri = null;
        ekran.HedefVer(null, null);
    }

    static string AdresAnahtari(string kapi) => kapi.StartsWith("Pano") ? "adres.p" + kapi.Substring(4) : "adres." + kapi.Substring(4);

    // Geri sayım: ekranda süre; az kalınca kırmızı
    IEnumerator GeriSay(System.Func<float> oku, System.Action<float> yaz, float acil)
    {
        while (oku() > 0f)
        {
            yield return null;
            if (!Serbest || sureDurur || Yaniyor) continue;
            float k = oku() - Time.deltaTime;
            yaz(k);
            ekran.SureVer(k, k < acil);
        }
        ekran.SureVer(null);
    }
}

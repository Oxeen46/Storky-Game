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

    // Görev 4 · Timmy'yi evine götür: ağır yük, sonunda bahçede gizlenme
    IEnumerator Gorev4()
    {
        Kundak kundak = null;
        yield return Sayfalar("M5_Timmy", () => { kundak = GeceAvlu("BuyukKundak01"); model.buyukKundak = true; });
        Basladi(4);
        yield return KundakAl(kundak, "gorev.4.al");
        AgirYuk(true);
        dalga.etkin = true;
        gorevYazisi = "ipucu.agir";
        yaziBitis = Time.time + 16f;
        ekran.Altyazi("kisi.storky", "m5.storky.1", 4f);

        // Annesi elinde fenerle arka kapı ile ön bahçe arasında dolanır
        Transform kapi = Yer("Kapi5");
        var anne = Koy("ParkAnne01", Zemin(kapi.position + kapi.forward * 6f), kapi.eulerAngles.y).GetComponent<Koylu>();
        IsikKonisi fener = IsikKonisi.Kur(gecici, anne.transform.position + Vector3.up * 1.2f, anne.transform.position, 4.2f, huzmeMalzemesi);
        StartCoroutine(AnneDolas(anne, fener, kapi));
        teslimKalibi = "BuyukKundak01";
        while (true)
        {
            float gosterge = 0f;
            Coroutine bakan = StartCoroutine(Gizlen(() => fener.Goruyor || Yerde && Vector3.Distance(leylek.transform.position, anne.transform.position) < 4f, 1.6f, v => gosterge = v));
            yield return Teslim("Kapi5", "gorev.4.teslim", "adres.5", () => { StopCoroutine(bakan); ekran.GostergeVer(null); fener.acik = false; anne.gameObject.SetActive(false); }, "gorev.teslim", () => gosterge >= 1f);
            if (gosterge < 1f) break;
            StopCoroutine(bakan);
            ekran.GostergeVer(null);
            yield return Kararma(() => { Vector3 p = Ust(2236f, -352f); StorkyKoy(p, 300f); }, "gorev.4.gordu", "gorev.yeniden");
        }
        teslimKalibi = "BantKundagi01";
        AgirYuk(false);
        model.buyukKundak = false;
        ekran.Altyazi("kisi.anne", "m4.anne.1", 2.4f);
        yield return new WaitForSeconds(2.5f);
        ekran.Altyazi("kisi.storky", "m5.storky.2", 3.5f);
        yield return new WaitForSeconds(3f);
        SahneyiBirak();

        LeylekNpc omar = Kisi("Omar01", "AvluOmar");
        yield return BildirmeyeDon();
        yield return KonusmayaGit(omar, "gorev.omar");
        yield return Konus(true, (omar, "m5.omar.2"), (null, "m5.storky.3"));
        yield return Sayfalar("M5_Sabah");
        SahneyiBirak();
        yield return Tamamlandi(4);
    }

    // Işıkta kalınca dolan gösterge
    IEnumerator Gizlen(System.Func<bool> goruldu, float dolma, System.Action<float> yaz, string yazi = "gorev.gorunme")
    {
        float g = 0f;
        while (true)
        {
            if (Serbest && !sureDurur)
            {
                g = Mathf.Clamp01(g + (goruldu() ? Time.deltaTime / dolma : -Time.deltaTime * 0.35f));
                yaz(g);
                ekran.GostergeVer(g > 0.02f ? g : (float?)null, yazi, g > 0.6f);
            }
            yield return null;
        }
    }

    // Arka kapının önünden evin öbür yanına gider, bekler, döner. Gittiğinde kapı boştur
    IEnumerator AnneDolas(Koylu anne, IsikKonisi fener, Transform kapi)
    {
        Vector3 f = kapi.forward, r = kapi.right, k = kapi.position;
        Vector3[] yol = { k + f * 6f, k + f * 6f + r * 13f, k - f * 8f + r * 14f, k - f * 18f + r * 11f, k - f * 20f + r * 2f };
        int i = 0, yon = 1;
        float bekle = 4f, sonSes = 0f, dt;
        fener.acik = true;
        while (anne != null && anne.gameObject.activeSelf)
        {
            dt = Time.deltaTime;
            Vector3 hedef = Zemin(yol[i] + Vector3.up), d = Duz(hedef - anne.transform.position);
            if (d.magnitude > 0.4f)
            {
                anne.YuruyusVer(1.7f);
                anne.transform.rotation = Quaternion.RotateTowards(anne.transform.rotation, Quaternion.LookRotation(d), 160f * dt);
                Vector3 p = anne.transform.position + d.normalized * (1.7f * dt);
                anne.transform.position = Zemin(p + Vector3.up * 0.6f);
            }
            else
            {
                bool uc = i == 0 && yon < 0 || i == yol.Length - 1 && yon > 0;
                if (uc)
                {
                    anne.YuruyusVer(0f);
                    if ((bekle -= dt) <= 0f) { yon = -yon; bekle = i == 0 ? 11f : 5f; i += yon; }
                }
                else i += yon;
            }
            // Fener önünü tarar
            Vector3 bak = Quaternion.Euler(0f, 32f * Mathf.Sin(Time.time * 1.1f), 0f) * anne.transform.forward;
            fener.transform.position = anne.transform.position + Vector3.up * 1.2f + anne.transform.forward * 0.45f;
            fener.hedef = Zemin(anne.transform.position + bak * 6.5f + Vector3.up);
            if (Time.time > sonSes && Vector3.Distance(anne.transform.position, leylek.transform.position) < 70f) { sonSes = Time.time + 13f; ekran.Altyazi("kisi.anne", "m4.anne." + Random.Range(1, 4), 2.6f); }
            yield return null;
        }
    }

    // Fabrikanın içine girmesini bekler
    IEnumerator FabrikayaGir()
    {
        KapiGecisi kapi = Kapi(fabrikaSahnesi);
        while (!(Serbest && IcMekanGecisi.Iceride && IcMekanGecisi.SahneAdi == fabrikaSahnesi && icOmar != null))
        {
            if (Serbest) HedefGoster("gorev.fabrikayaGir", kapi.transform.position, kapi.SimgeKonumu.y - kapi.transform.position.y);
            yield return null;
        }
    }

    // Görev 5 · fırtına: dev dalgalar, elektriği kesik kasaba. Ev yalnızca şimşek çakınca görünür
    Firtina firtina;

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
            firtina = new GameObject("Firtina").AddComponent<Firtina>();
            firtina.transform.SetParent(transform, false);
            firtina.yagmurMalzemesi = yagmurMalzemesi;
            firtina.simsekMalzemesi = halkaMalzemesi;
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

        Kisi("Omar01", "AvluOmar");
        yield return BildirmeyeDon();
        yield return Sayfalar("M6_Sabah", FirtinaKapat);
        yield return Tamamlandi(5);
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
            yield return Kararma(DaisyKur, "gorev.6.gec", "gorev.yeniden");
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
            yield return Kararma(() => vip = GeceAvlu(), "gorev.6.gec", "gorev.yeniden");
        }
        // Kapıdaki not, sonra fazla kaçan içecek
        ekran.Altyazi("kisi.not", "m6.not", 5f);
        yield return new WaitForSeconds(5f);
        yield return Cekim(leylek.transform.position + leylek.transform.right * 1.6f + leylek.transform.forward * 1.5f + Vector3.up * 1.1f, leylek.transform.position + Vector3.up * 0.8f, 38f, 0.2f);
        ekran.Altyazi("kisi.storky", "m7.storky.2", 3f);
        yield return new WaitForSeconds(3f);
        SahneyiBirak();
        yield return Tamamlandi(6);
    }

    IEnumerator FizzSuresi()
    {
        Fizzberry(true);
        for (float t = fizzSuresi; t > 0f; t -= Serbest ? Time.deltaTime : 0f)
        {
            ekran.GostergeVer(t / fizzSuresi, "gorev.6.fizz", t < 12f);
            kamera.titreme = 0.35f;
            yield return null;
        }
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
            if (!Serbest || sureDurur) continue;
            float k = oku() - Time.deltaTime;
            yaz(k);
            ekran.SureVer(k, k < acil);
        }
        ekran.SureVer(null);
    }
}

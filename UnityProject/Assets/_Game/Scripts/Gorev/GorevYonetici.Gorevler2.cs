using System.Collections;
using UnityEngine;

// Perde 2'nin ilk yarısı (docs/HIKAYE.md bölüm 11): Görev 4 "Chase", 5 "Timmy", 6 "Hurricane", 7 "Night Shift / Fizzberry Rush"
public partial class GorevYonetici
{
    // Görev 4: rakibin yolu. Kuleden çıkar, feneri dolanır, adacıkların arasından denizi geçer, beşinci adacığa konar
    static readonly Vector3[] rakipYolu =
    {
        new Vector3(-2445f, 82f, 40f), new Vector3(-2240f, 88f, 10f), new Vector3(-2010f, 66f, 130f), new Vector3(-1820f, 48f, 40f),
        new Vector3(-1560f, 38f, 190f), new Vector3(-1300f, 34f, 40f), new Vector3(-1010f, 22f, 170f), new Vector3(-660f, 36f, 10f),
        new Vector3(-350f, 20f, -170f), new Vector3(0f, 40f, 60f), new Vector3(330f, 24f, 190f), new Vector3(650f, 34f, 10f),
        new Vector3(960f, 20f, -90f), new Vector3(1190f, 26f, 90f), new Vector3(1318f, 16f, 118f), new Vector3(1343f, 9f, 122f),
    };
    const float rakipSinir = 330f, rakipSabir = 7f;

    // Görev 7: VIP teslimatın süresi (sn)
    const float vipSuresi = 190f;

    // Görev 4 · rakip kuryeyi takip et, durdur, kundağı kapısına götür
    IEnumerator Gorev4()
    {
        // Sabah: Pip evin önünde
        GameObject pip = GameObject.Find("Pip01");
        if (IcMekanGecisi.Iceride && IcMekanGecisi.SahneAdi == evSahnesi)
        {
            while (IcMekanGecisi.Iceride || !Serbest)
            {
                if (Serbest) HedefGoster("gorev.evdenCik", leylek.transform.position);
                yield return null;
            }
            pip = GameObject.Find("Pip01");
            if (pip != null && pip.TryGetComponent(out Canli p))
            {
                yield return KonusmayaGit(p, "gorev.4.pip");
                yield return Konus(false, (p, "m3.pip.1"), (null, "m3.storky.4"));
            }
        }

        LeylekNpc patron = Kisi("Simone01", "KuleSimone");
        yield return KonusmayaGit(patron, "gorev.4.patron");
        yield return Konus(true, (null, "m4.storky.1"), (patron, "m4.simone.1"), (patron, "m4.simone.2"));

        RakipUcus rakip = null;
        void TakipKur()
        {
            GeciciSil();
            GunSaati.Gec(GunSaati.Vakit.Gece);
            StorkyKoy("KuleStorky");
            rakip = Koy("RakipKurye01", rakipYolu[0], 90f).AddComponent<RakipUcus>();
            rakip.yol = (Vector3[])rakipYolu.Clone();
            rakip.enabled = false;
            // Karanlıkta seçilsin: ardında turuncu iz
            var iz = new GameObject("Iz").AddComponent<TrailRenderer>();
            iz.transform.SetParent(rakip.transform, false);
            iz.transform.localPosition = new Vector3(0f, 0.55f, -0.4f);
            iz.sharedMaterial = halkaMalzemesi;
            iz.time = 2.6f;
            iz.widthCurve = new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 0f));
            iz.minVertexDistance = 0.6f;
            var renk = new MaterialPropertyBlock();
            renk.SetColor("_Renk", new Color(1f, 0.5f, 0.12f));
            iz.SetPropertyBlock(renk);
        }
        yield return Sayfalar("M4_Cagri", TakipKur);
        Basladi(4);

        // Takip: geride kalınırsa uyarı ve geri sayım; süre dolarsa kuleden yeniden
        while (true)
        {
            float geride = 0f;
            bool kacti = false, sozVar = false;
            while (!kacti && !rakip.Kondu)
            {
                yield return null;
                if (!Serbest) continue;
                // Storky havalanınca kaçmaya başlar
                if (!rakip.enabled) { HedefGoster("gorev.4.takip", rakip.transform.position, 1.6f); if (!Yerde) rakip.enabled = true; continue; }
                bool uzak = rakip.Uzaklik > rakipSinir;
                geride = uzak ? geride + Time.deltaTime : 0f;
                kacti = geride > rakipSabir;
                HedefGoster(uzak ? "gorev.4.uzak" : "gorev.4.takip", rakip.transform.position, 1.6f);
                ekran.SureVer(uzak ? rakipSabir - geride : (float?)null, true);
                ekran.KenarVer(uzak ? 0.25f + 0.5f * geride / rakipSabir : 0f);
                if (!sozVar && rakip.Uzaklik < 22f) { sozVar = true; ekran.Altyazi("kisi.rakip", "m4.rakip.1", 3f); }
            }
            ekran.SureVer(null);
            ekran.KenarVer(0f);
            if (!kacti) break;
            yield return Kararma(TakipKur, "gorev.4.kacti", "gorev.yeniden");
        }

        // Yüzleşme: rakip adacığa kondu, kundak gagasında
        var kurye = rakip.GetComponent<LeylekNpc>();
        yield return KonusmayaGit(kurye, "gorev.4.yuzles");
        yield return Konus(true, (kurye, "m4.rakip.2"));
        Kundak kundak = null;
        yield return Sayfalar("M4_Yuzlesme", () =>
        {
            Vector3 yer = rakip.transform.position;
            Destroy(rakip.gameObject);
            Vector3 d = Duz(leylek.transform.position - yer).normalized;
            if (d == Vector3.zero) d = Vector3.back;
            kundak = KundakKoy(Zemin(yer), 0f);
            leylek.Yerlestir(Zemin(yer + d * 2.2f), Quaternion.LookRotation(-d).eulerAngles.y);
            kamera.IsinlanmayaUy(leylek.Yaw);
        });
        yield return KundakAl(kundak, "gorev.4.kundak");
        dalga.etkin = true;
        yield return Teslim("Kapi4", "gorev.teslimEt", "adres.4");
        SahneyiBirak();

        yield return Donus("gorev.donus");
        patron = Kisi("Simone01", "AvluOmar");
        yield return KonusmayaGit(patron, "gorev.patron");
        yield return Konus(false, (patron, "m4.simone.3"), (null, "m4.storky.2"), (patron, "m4.simone.4"), (null, "m4.storky.3"), (patron, "m4.simone.5"), (null, "m4.storky.4"));
        yield return Sabah();
        Tamamlandi(4);
    }

    // Görev 5 · Timmy'yi evine götür
    IEnumerator Gorev5()
    {
        yield return FabrikayaGir();
        yield return KonusmayaGit(icOmar, "gorev.5.omar", () => IcMekanGecisi.Iceride);
        yield return Konus(true, (icOmar, "m5.omar.1"));
        Kundak kundak = null;
        yield return Sayfalar("M5_Timmy", () => kundak = GeceAvlu("BantKundagi02"));
        Basladi(5);
        yield return KundakAl(kundak, "gorev.5.al");
        dalga.etkin = true;
        ekran.Altyazi("kisi.storky", "m5.storky.1", 4f);
        teslimKalibi = "BantKundagi02";
        yield return Teslim("Kapi5", "gorev.5.teslim", "adres.5");
        teslimKalibi = "BantKundagi01";
        SahneyiBirak();
        ekran.Altyazi("kisi.storky", "m5.storky.2", 4f);

        yield return Donus("gorev.donus");
        LeylekNpc omar = Kisi("Omar01", "AvluOmar");
        yield return KonusmayaGit(omar, "gorev.omar");
        yield return Konus(true, (omar, "m5.omar.2"), (null, "m5.storky.3"));
        yield return Sayfalar("M5_Sabah", null, true);
        yield return Sabah();
        Tamamlandi(5);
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

    // Görev 6 · fırtınadan sonra dalgalı deniz
    IEnumerator Gorev6()
    {
        LeylekNpc omar = Kisi("Omar01", "AvluOmar");
        yield return KonusmayaGit(omar, "gorev.omar");
        yield return Konus(true, (omar, "m6.omar.1"), (null, "m6.storky.1"), (omar, "m6.omar.2"));
        Kundak kundak = null;
        yield return Sayfalar("M6_Firtina", () => kundak = GeceAvlu());
        Basladi(6);
        yield return KundakAl(kundak, "gorev.kundakAl");

        Vector2 aralik = dalga.aralik, boy = dalga.boy;
        dalga.aralik = new Vector2(3.5f, 7f);
        dalga.boy = new Vector2(15f, 24f);
        dalga.etkin = true;
        gorevYazisi = "ipucu.yuksekUc";
        yaziBitis = Time.time + 12f;
        yield return Teslim("Kapi6", "gorev.teslimEt", "adres.6");
        SahneyiBirak();
        yield return Donus("gorev.donus");
        dalga.aralik = aralik;
        dalga.boy = boy;

        Kisi("Omar01", "AvluOmar");
        yield return Sayfalar("M6_Sabah", null, true);
        yield return Sabah();
        Tamamlandi(6);
    }

    // Görev 7 · The Daisy'den iki kapı, sonra Fizzberry'li VIP teslimat
    IEnumerator Gorev7()
    {
        LeylekNpc omar = Kisi("Omar01", "AvluOmar");
        yield return KonusmayaGit(omar, "gorev.omar");
        yield return Konus(true, (omar, "m7.omar.1"), (null, "m7.storky.1"), (omar, "m7.omar.2"));
        Kundak kundak = null, ikinci = null;
        yield return Sayfalar("Gece", () =>
        {
            GeciciSil();
            GunSaati.Gec(GunSaati.Vakit.Gece);
            StorkyKoy("DaisyStorky");
            kundak = KundakKoy("DaisyKundak1");
            ikinci = KundakKoy("DaisyKundak2");
            ikinci.enabled = false;
        });
        Basladi(7);
        yield return KundakAl(kundak, "gorev.7.al", 1, 2);
        yield return Teslim("Kapi7a", "gorev.teslimEt", "adres.7a");
        SahneyiBirak();
        ikinci.enabled = true;
        yield return KundakAl(ikinci, "gorev.7.al", 2, 2);
        yield return Teslim("Kapi7b", "gorev.teslimEt", "adres.7b");
        SahneyiBirak();
        yield return new WaitForSeconds(0.8f);

        yield return Sayfalar("M7_Fizzberry", () => { kundak = GeceAvlu(); Fizzberry(true); });
        while (true)
        {
            ekran.Bildir("gorev.7.vip", "gorev.7.hiz");
            yield return KundakAl(kundak, "gorev.kundakAl");
            gorevYazisi = "ipucu.fizzberry";
            yaziBitis = Time.time + 10f;
            float kalan = vipSuresi;
            Coroutine sayac = StartCoroutine(GeriSay(() => kalan, v => kalan = v, 30f));
            yield return Teslim("Kapi7c", "gorev.7.vipTeslim", "adres.7c", () => { StopCoroutine(sayac); ekran.SureVer(null); ekran.KenarVer(0f); }, "gorev.zamaninda", () => kalan <= 0f);
            if (kalan > 0f) break;
            ekran.SureVer(null);
            yield return Kararma(() => { model.kundak = false; kundak = GeceAvlu(); }, "gorev.7.gec", "gorev.yeniden");
        }
        Fizzberry(false);
        yield return Cekim(leylek.transform.position + leylek.transform.right * 1.6f + leylek.transform.forward * 1.5f + Vector3.up * 1.1f, leylek.transform.position + Vector3.up * 0.8f, 38f, 0.2f);
        ekran.Altyazi("kisi.storky", "m7.storky.2", 3f);
        yield return new WaitForSeconds(3f);
        yield return Sabah();
        Tamamlandi(7);
    }

    // Geri sayım: ekranda süre; az kalınca kırmızı
    IEnumerator GeriSay(System.Func<float> oku, System.Action<float> yaz, float acil)
    {
        while (oku() > 0f)
        {
            yield return null;
            if (!Serbest) continue;
            float k = oku() - Time.deltaTime;
            yaz(k);
            ekran.SureVer(k, k < acil);
        }
        ekran.SureVer(null);
    }
}

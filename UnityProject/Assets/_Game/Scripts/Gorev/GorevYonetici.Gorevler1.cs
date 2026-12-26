using System.Collections;
using UnityEngine;

// Perde 1 (docs/HIKAYE.md bölüm 9-10): açılış, Görev 1 "Day One", Görev 2 "Yard Duty", Görev 3 "Across the Water"
public partial class GorevYonetici
{
    LeylekNpc icOmar, icJanice, icSimone;       // fabrikanın içindekiler
    bool fabrikayaKondu;

    // Açılış: siyah ekranın arkasında Storky evine konur
    IEnumerator Acilis()
    {
        bool bitti = false;
        cizgiRoman.Oynat(System.Array.Find(bolumler, b => b != null && b.name == "Acilis"), () => bitti = true);
        while (AnaMenu.Acik || !IcMekanGecisi.GecisHazir) yield return null;
        IcMekanGecisi.Aktif.KapidanGec(Kapi(evSahnesi));
        while (IcMekanGecisi.Mesgul) yield return null;
        IceKoy(evBaslangic);
        while (!bitti) yield return null;
        AdimaGec(fabrikaAdimi);
        ekran.Bildir("gorev.1.ust", "gorev.1.ad");
    }

    // Açılışta mektup kapının altından gelir; Storky evden çıkınca komodinin üstündedir (Safa, Oturum 48)
    void MektupKoy()
    {
        Renderer mektup = null, komodin = null;
        foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (r.gameObject.scene.name != evSahnesi) continue;
            if (r.name.StartsWith("Mektup")) mektup = r;
            else if (r.name.StartsWith("KusKomodin")) komodin = r;
        }
        if (mektup == null || komodin == null) return;
        if (Simdi == acilisAdimi) { mektup.gameObject.SetActive(false); return; }
        Bounds b = komodin.bounds;
        mektup.transform.SetPositionAndRotation(new Vector3(b.center.x + 0.14f, b.max.y, b.center.z + 0.08f), Quaternion.Euler(0f, komodin.transform.eulerAngles.y + 12f, 0f));
    }

    // İçeri girildi, ekran daha siyah
    void IceriGirildi(string sahne)
    {
        if (sahne == evSahnesi) MektupKoy();
        if (sahne != fabrikaSahnesi || Simdi == yok) return;
        icOmar = icJanice = icSimone = null;
        foreach (LeylekNpc k in FindObjectsByType<LeylekNpc>(FindObjectsSortMode.None))
        {
            if (k.gameObject.scene.name != fabrikaSahnesi) continue;
            if (k.name.StartsWith("Omar")) icOmar = k;
            else if (k.name.StartsWith("Janice")) icJanice = k;
            else if (k.name.StartsWith("Simone")) icSimone = k;
        }
        if (icOmar == null || icJanice == null || icSimone == null)
        {
            Debug.LogError("GorevYonetici: fabrikada Omar, Janice ya da Simone yok.", this);
            return;
        }
        // Görev 1: Janice daha gelmedi, Omar kapıya dönük bekler
        if (Simdi == fabrikaAdimi)
        {
            icJanice.gameObject.SetActive(false);
            icOmar.sohbetEsi = icJanice.sohbetEsi = null;
            icOmar.TavirDegistir(LeylekNpc.Tavir.Bekleme);
            icOmar.transform.rotation = Quaternion.LookRotation(Duz(leylek.transform.position - icOmar.transform.position));
        }
        // Dışarıda bir görevde bekleyen, içeride de görünmesin
        foreach (LeylekNpc k in gecici.GetComponentsInChildren<LeylekNpc>())
            foreach (LeylekNpc ic in new[] { icOmar, icJanice, icSimone })
                if (ic.name.StartsWith(k.name.Substring(0, 4))) ic.gameObject.SetActive(false);
    }

    // Görev 1 · evden çık, fabrikaya uç, önüne kon, içeri gir, Omar'la konuş
    IEnumerator Gorev1Fabrika()
    {
        Transform onu = Yer("FabrikaOnu");
        KapiGecisi kapi = Kapi(fabrikaSahnesi);
        while (true)
        {
            yield return null;
            if (!Serbest) continue;
            if (IcMekanGecisi.Iceride && IcMekanGecisi.SahneAdi == fabrikaSahnesi && icOmar != null) break;
            // Kapının yanına başka yerden konan da kapıya yönlendirilir; uzaklaşınca konma yeri yeniden belirir
            float uzak = Vector3.Distance(leylek.transform.position, kapi.transform.position);
            if (Yerde && uzak < 25f || Yerde && Yatay(leylek.transform.position - onu.position) < 6f)
            {
                if (!fabrikayaKondu && !IcMekanGecisi.Iceride) konmaIsareti.Parla();
                fabrikayaKondu = true;
            }
            else if (uzak > 60f) fabrikayaKondu = false;
            if (fabrikayaKondu) HedefGoster("gorev.fabrikayaGir", kapi.transform.position, kapi.SimgeKonumu.y - kapi.transform.position.y);
            else HedefGoster("gorev.1.fabrika", onu.position, 2f, 6f);
        }

        yield return KonusmayaGit(icOmar, "gorev.1.omar", () => IcMekanGecisi.Iceride);
        if (!IcMekanGecisi.Iceride) yield break;
        yield return Konus(true, new[]
        {
            new Diyalog.Satir(icOmar, null, "kisi.omar", "m1.omar.1"),
            new Diyalog.Satir(null, icOmar, "kisi.storky", "m1.storky.1"),
            new Diyalog.Satir(icOmar, null, "kisi.omar", "m1.omar.2"),
            new Diyalog.Satir(icOmar, null, "kisi.omar", "m1.omar.3", IcCekim(new Vector3(18.9f, 4.35f, -5.0f), new Vector3(20.75f, 3.75f, -10.4f), 30f)),
        });
        yield return Sayfalar("M1_Tur", OfiseKoy);
        yield return Konus(false, new[]
        {
            new Diyalog.Satir(icJanice, icSimone, "kisi.janice", "m1.janice.1", IcCekim(new Vector3(19.75f, 4.2f, -10.95f), new Vector3(18.2f, 3.5f, -9.35f), 42f)),
            new Diyalog.Satir(icSimone, null, "kisi.simone", "m1.simone.1"),
            new Diyalog.Satir(null, icSimone, "kisi.storky", "m1.storky.2", IcCekim(new Vector3(19.7f, 4.1f, -10.0f), new Vector3(18.2f, 3.5f, -10.5f), 42f)),
            new Diyalog.Satir(icSimone, null, "kisi.simone", "m1.simone.2"),
            new Diyalog.Satir(icSimone, null, "kisi.simone", "m1.simone.3"),
            new Diyalog.Satir(icSimone, null, "kisi.simone", "m1.simone.4"),
        });
        AdimaGec(avluAdimi);
    }

    // Çizgi romanın son sayfası kurulurken: herkes ofiste, Storky'nin şapkası başında
    void OfiseKoy()
    {
        model.sapka = true;
        icJanice.gameObject.SetActive(true);
        icJanice.transform.SetPositionAndRotation(IcMekanGecisi.IcNokta(janiceOfiste), Quaternion.Euler(0f, janiceOfiste.w, 0f));
        icJanice.TavirDegistir(LeylekNpc.Tavir.Bekleme);
        IceKoy(storkyOfiste);
        Vector3 bas = IcMekanGecisi.IcNokta(storkyOfiste);
        kamera.SahneyeGec(bas + new Vector3(-1.5f, 1.45f, 1.0f), bas + new Vector3(1.6f, 0.75f, 0f), 46f, true);
    }

    // Görev 1 · avluya uç
    IEnumerator Gorev1Avlu()
    {
        yield return Konul(Yer("AvluKonma").position, "gorev.1.avlu");
        Tamamlandi(1);
    }

    // Görev 2 · üç kundak avludan kulenin tepesine
    IEnumerator Gorev2()
    {
        LeylekNpc omar = Kisi("Omar01", "AvluOmar");
        yield return KonusmayaGit(omar, "gorev.omar");
        yield return Konus(false, (omar, "m2.omar.1"), (null, "m2.storky.1"), (omar, "m2.omar.2"), (omar, "m2.omar.3"));
        Basladi(2);

        const int adet = 3;
        var kundaklar = new Kundak[adet];
        for (int i = 0; i < adet; i++)
        {
            kundaklar[i] = KundakKoy("AvluKundak" + (i + 1));
            kundaklar[i].enabled = i == 0;
        }
        for (int i = 0; i < adet; i++)
        {
            kundaklar[i].enabled = true;
            gorevYazisi = Goster(Ipucu.Kundak) ? "ipucu.kundak" : null;
            yaziBitis = Time.time + 20f;
            yield return KundakAl(kundaklar[i], "gorev.2.al", i + 1, adet);
            gorevYazisi = null;
            IpucuAnlat(Ipucu.Termik, "ipucu.termik", 14f);
            yield return Konul(Yer("KuleKonma").position, "gorev.2.kule", 4f, null, i + 1, adet);
            yield return KundakBirak("KuleKundak" + (i + 1));
            if (i == 0) ekran.Altyazi("kisi.storky", "m2.storky.2", 4f);
            else if (i == 1) ekran.Altyazi("kisi.omar", "m2.omar.4", 4f);
        }
        yield return KonusmayaGit(omar, "gorev.omaraDon");
        yield return Konus(false, (omar, "m2.omar.5"));
        Tamamlandi(2);
    }

    // Kundağı önüne bırakır
    IEnumerator KundakBirak(string yer)
    {
        Transform t = Yer(yer);
        giris.etkin = false;
        float yaw = Quaternion.LookRotation(Duz(t.position - leylek.transform.position)).eulerAngles.y;
        for (float s = 0f; s < 0.35f; s += Time.deltaTime) { leylek.Don(yaw, 540f * Time.deltaTime); yield return null; }
        model.Uzan();
        yield return new WaitForSeconds(0.35f);
        model.kundak = false;
        Koy("BantKundagi01", t.position, t.eulerAngles.y);
        yield return new WaitForSeconds(0.4f);
        giris.etkin = true;
    }

    // Görev 3 · ilk gerçek teslimat
    IEnumerator Gorev3()
    {
        LeylekNpc omar = Kisi("Omar01", "AvluOmar");
        yield return KonusmayaGit(omar, "gorev.omar");
        yield return Konus(true, (omar, "m3.omar.1"), (null, "m3.storky.1"), (omar, "m3.omar.2"), (null, "m3.storky.2"), (omar, "m3.omar.3"));
        Kundak kundak = null;
        yield return Sayfalar("M3_Gece", () => kundak = GeceAvlu());
        Basladi(3);
        yield return KundakAl(kundak, "gorev.kundakAl");

        dalga.etkin = true;
        StartCoroutine(DenizIpuclari());
        Koylu baba = null;
        foreach (Koylu k in FindObjectsByType<Koylu>(FindObjectsSortMode.None)) if (k.name.StartsWith("HamakBaba")) baba = k;
        yield return Teslim("Kapi3", "gorev.3.teslim", "adres.3");

        // Uyuyan baba: Storky tek ayak üstünde donakalır
        if (baba != null)
        {
            model.donakaldi = true;
            Vector3 b = baba.BasYeri;
            yield return Cekim(b + Yer("Kapi3").forward * 2.6f + Vector3.up * 0.9f, b, 34f, 0.8f);
            ekran.Altyazi("kisi.baba", "m3.baba", 2.6f);
            yield return new WaitForSeconds(2.8f);
            model.donakaldi = false;
        }
        yield return Sayfalar("M3_Baba", () =>
        {
            GeciciSil();
            if (baba != null) Sakla(baba.gameObject);
            StorkyKoy("Cati3");
        });
        SahneyiBirak();

        yield return Donus("gorev.donus");
        omar = Kisi("Omar01", "AvluOmar");
        yield return KonusmayaGit(omar, "gorev.omar");
        yield return Konus(false, (omar, "m3.omar.4"), (null, "m3.storky.3"), (omar, "m3.omar.5"));
        yield return Sabah();
        Tamamlandi(3);
    }

    // İlk deniz geçişinde: adacık ve dalga ipuçları yeri gelince
    IEnumerator DenizIpuclari()
    {
        Vector3 bas = leylek.transform.position;
        while (Yatay(leylek.transform.position - bas) < 700f || !Serbest) yield return null;
        IpucuAnlat(Ipucu.Dalga, "ipucu.dalga", 9f);
        while (Yatay(leylek.transform.position - bas) < 1050f || !Serbest) yield return null;
        IpucuAnlat(Ipucu.Adacik, "ipucu.adacik", 9f);
    }
}

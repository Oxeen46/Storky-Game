using System.Collections;
using UnityEngine;

// Ana görev 1-3 (docs/HIKAYE.md): açılış, 1 "First Day", 2 "Across the Water", 3 "The Tail"; ayrıca Janice'in görevden önceki konuşmaları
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
    }

    // Açılışta mektup kapının altından gelir; Storky okuyunca komodinin üstünde kalır (Safa, Oturum 48 ve 50)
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

    // Görev 1 · dersler, evden çık, fabrikaya uç, önüne kon, içeri gir, Omar'la konuş
    IEnumerator Gorev1Fabrika()
    {
        Coroutine ders = StartCoroutine(UcusDersi());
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
            if (Gec()) TestIceri(kapi);
        }

        StopCoroutine(ders);
        giris.tamZiplama = false;
        Coz();
        gorevDersi = null;

        // Konuşmadan dışarı çıkarsa yeniden kapıya yönlendirilir
        while (true)
        {
            yield return FabrikayaGir();
            yield return KonusmayaGit(icOmar, "gorev.1.omar", () => IcMekanGecisi.Iceride);
            if (icOmar != null && IcMekanGecisi.Iceride) break;
        }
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

    // Eğitim (Safa, Oturum 50): sırayla tek bir hareket. Evde yürü ve bak; dışarıda zıpla, havada bir daha bas ve uç; hemen ardından çırp ve hızlan;
    // ilk konma yerine yaklaşınca frenle ve frenlerken yönlendir. Her biri oyunu dondurur, yapılınca sürer.
    IEnumerator UcusDersi()
    {
        bool Ucuyor() => leylek.AnlikDurum == LeylekHareket.Durum.Ucus;
        yield return new WaitForSeconds(0.5f);
        yield return DonukDers(Ipucu.Yuru, "ders.yuru", () => giris.Hareket.sqrMagnitude > 0.1f);
        if (IcMekanGecisi.Iceride) yield return new WaitForSeconds(1.4f);
        float bakilan = 0f;
        yield return DonukDers(Ipucu.Bak, "ders.bak", () => (bakilan += giris.KameraDelta.magnitude) > 4f);
        ekran.Bildir("gorev.ust", "gorev.1.ad", 1, anaSayisi);

        while (IcMekanGecisi.Iceride || !Serbest || !Yerde) yield return null;
        yield return new WaitForSeconds(0.6f);
        bool Zipladi() => Tuslar.Basildi(Tuslar.Islem.Zipla);
        while (Goster(Ipucu.Zipla) || Goster(Ipucu.Kalk))
        {
            while (IcMekanGecisi.Iceride) yield return null;      // eve geri girdiyse dışarı çıkması beklenir
            if (Yerde && Serbest)
            {
                IpucuGeriAl(Ipucu.Zipla);
                giris.tamZiplama = true;
                yield return DonukDers(Ipucu.Zipla, "ders.zipla", Zipladi);
                // Zıplanmadan atlandı: havadaki kalkış dersi de atlanır, yoksa ders sonsuza dek yinelenir
                if (dersAtlandi) { giris.tamZiplama = false; IpucuBitti(Ipucu.Kalk); break; }
            }
            // Tam zıplamanın tepesinde, düşüş başlamadan yeniden donar (Safa, Oturum 51). Zıpladığı karede DikeyHiz henüz eski değerdir,
            // o yüzden önce yükselmeye başlaması beklenir. Yere indiyse baştan
            float t = 0f;
            while (Yerde && (t += Time.deltaTime) < 0.3f) yield return null;
            t = 0f;
            while (leylek.AnlikDurum == LeylekHareket.Durum.Havada && leylek.DikeyHiz < 1f && (t += Time.deltaTime) < 0.2f) yield return null;
            while (leylek.AnlikDurum == LeylekHareket.Durum.Havada && leylek.DikeyHiz > 0.35f) yield return null;
            giris.tamZiplama = false;
            if (leylek.AnlikDurum == LeylekHareket.Durum.Havada) yield return DonukDers(Ipucu.Kalk, "ders.kalk", Zipladi);
            else if (!Yerde) { IpucuBitti(Ipucu.Zipla); IpucuBitti(Ipucu.Kalk); }
            yield return null;
        }
        while (!Ucuyor()) yield return null;
        yield return Bekle(0.5f, Ucuyor);
        yield return DonukDers(Ipucu.Cirp, "ders.cirp", Zipladi);
        yield return Bekle(2.2f, Ucuyor);
        yield return DonukDers(Ipucu.Hizlan, "ders.hizlan", () => Tuslar.Basili(Tuslar.Islem.Hizlan));

        // İlk konma yeri: hızlı gelinebilir, o yüzden uzaklık hıza göredir
        Vector3 onu = Yer("FabrikaOnu").position;
        while (!(Ucuyor() && Yatay(leylek.transform.position - onu) < Mathf.Clamp(leylek.Hiz * 3.2f, 55f, 95f))) yield return null;
        yield return DonukDers(Ipucu.Fren, "ders.fren", () => Tuslar.Basili(Tuslar.Islem.Fren));
        yield return Bekle(0.8f, Ucuyor);
        yield return DonukDers(Ipucu.Kon, "ders.kon", () => Tuslar.Basili(Tuslar.Islem.Fren) && giris.Hareket.sqrMagnitude > 0.1f);
        while (!Yerde && !IcMekanGecisi.Iceride)
        {
            gorevDersi = "ders.konSur";
            yield return null;
        }
        gorevDersi = null;
    }

    // Verilen durum bu kadar süre sürünce geçer
    IEnumerator Bekle(float saniye, System.Func<bool> durum)
    {
        for (float t = 0f; t < saniye; t = Serbest && durum() ? t + Time.deltaTime : 0f) yield return null;
    }

    // Yerden yüksekliği verilen noktalardan halka yolu kurar; halkaların yönü yolun gidişidir
    HalkaYolu HalkalarKur(Vector3[] noktalar, float yaricap)
    {
        var h = new HalkaYolu.Halka[noktalar.Length];
        var p = new Vector3[noktalar.Length];
        for (int i = 0; i < p.Length; i++) p[i] = Ust(noktalar[i].x, noktalar[i].z) + Vector3.up * noktalar[i].y;
        for (int i = 0; i < p.Length; i++)
        {
            Vector3 d = Duz(p[Mathf.Min(i + 1, p.Length - 1)] - p[Mathf.Max(i - 1, 0)]);
            h[i] = new HalkaYolu.Halka(p[i], Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, yaricap);
        }
        var yol = new GameObject("HalkaYolu").AddComponent<HalkaYolu>();
        yol.transform.SetParent(gecici, false);
        yol.halkalar = h;
        yol.malzeme = halkaMalzemesi;
        return yol;
    }

    IEnumerator HalkalardanGec(HalkaYolu yol, string yazi)
    {
        while (!yol.Bitti)
        {
            if (Serbest) HedefGoster(yazi, yol.Siradaki, 0f, 0f, yol.No + 1, yol.halkalar.Length);
            if (Gec()) yol.TestBitir();
            yield return null;
        }
        Destroy(yol.gameObject, 1f);
    }

    // Görev 1 · avlu eğitimi: üç kundak. Rüzgâr sütunu; halkalarla keskin dönüş (Air Roll yalnızca öneridir); frenle dar yere konma, sonunda ilk kayıp emzik
    static readonly Vector3[] donusYolu = { new Vector3(-2478f, 17f, 205f), new Vector3(-2452f, 19f, 170f), new Vector3(-2494f, 21f, 136f), new Vector3(-2454f, 22f, 102f), new Vector3(-2496f, 24f, 72f) };

    IEnumerator Gorev1Avlu()
    {
        LeylekNpc omar = Kisi("Omar01", "AvluOmar");
        yield return KonusmayaGit(omar, "gorev.1.avlu");
        yield return Konus(false, (omar, "m2.omar.1"), (null, "m2.storky.1"), (omar, "m2.omar.3"));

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
            if (i > 0) ekran.Altyazi("kisi.omar", i == 1 ? "m1.omar.donus" : "m1.omar.dar", 6f);
            gorevDersi = Goster(Ipucu.Kundak) ? "ipucu.kundak" : null;
            yield return KundakAl(kundaklar[i], "gorev.1.al", i + 1, adet);
            gorevDersi = i == 0 ? "ipucu.termik" : null;
            if (i == 1)
            {
                IpucuAnlat(Ipucu.Roll, "ders.donus", 16f);
                yield return HalkalardanGec(HalkalarKur(donusYolu, 8f), "gorev.1.donus");
            }
            if (i == 2) yield return DarKonma(adet);
            else yield return Konul(Yer("KuleKonma").position, "gorev.1.kule", 4f, i == 0 ? KuleFreni : null, i + 1, adet);
            gorevDersi = null;
            yield return KundakBirak("KuleKundak" + (i + 1));
            if (i == 0) ekran.Altyazi("kisi.storky", "m2.storky.2", 4f);
            else if (i == 1) ekran.Altyazi("kisi.omar", "m2.omar.4", 4f);
        }

        // Kulede ilk emzik: kontrol kilitlenir, kamera emziğe yaklaşır, söz okunur; geri dönünce toplama hedefi çıkar (Safa, Oturum 51)
        IlkEmzigiAc();
        if (!OyunKaydi.EmzikAlindi(0)) yield return EmzigeBak(EmzikYeri(0));
        while (!OyunKaydi.EmzikAlindi(0))
        {
            if (Serbest) HedefGoster("gorev.1.emzik", EmzikYeri(0), 1.4f);
            if (Gec()) TestYerde(Zemin(EmzikYeri(0)));
            yield return null;
        }
        yield return KonusmayaGit(omar, "gorev.omaraDon");
        yield return PanoTanit(omar);
        yield return Tamamlandi(1, false);
    }

    // İlk kundak: fabrikaya yürüyerek giden fren dersini görmemiştir; kuleye yaklaşırken altta yazar, oyunu durdurmaz (Safa, Oturum 51)
    bool KuleFreni()
    {
        Vector3 kule = Yer("KuleKonma").position, p = leylek.transform.position;
        gorevDersi = !Yerde && p.y > kule.y - 3f && Yatay(p - kule) < 75f ? "ders.kuleFren" : "ipucu.termik";
        return false;
    }

    // Üçüncü kundak: küçük çemberin içine konulur. Kulede çemberin dışına konulursa Storky kundakla, havada, yolun yarısından yeniden dener (Safa, Oturum 51)
    const float darHalka = 2.4f, kuleTepesi = 14f;
    IEnumerator DarKonma(int adet)
    {
        Vector3 kule = Yer("KuleKonma").position;
        Vector3 geri = Duz(Yer("AvluKundak3").position - kule);
        for (bool ilk = true; ; ilk = false)
        {
            gorevDersi = "ders.dar";
            float disarida = 0f;
            bool kacti = false;
            yield return Konul(kule, "gorev.1.dar", darHalka, () =>
            {
                float uzak = Yatay(leylek.transform.position - kule);
                bool yanlis = Serbest && Yerde && Mathf.Abs(leylek.transform.position.y - kule.y) < 3f && uzak >= darHalka && uzak < kuleTepesi;
                disarida = yanlis ? disarida + Time.deltaTime : 0f;
                return kacti = disarida > 0.25f;
            }, adet, adet);
            if (!kacti) yield break;

            giris.etkin = false;
            gorevDersi = null;
            HedefKapat();
            ekran.UyariVer("gorev.1.darKacti", true);
            if (ilk) ekran.Altyazi("kisi.storky", "m1.storky.dar", 2.6f);
            yield return new WaitForSeconds(ilk ? 2.4f : 1.3f);
            ekran.UyariVer(null);
            yield return Kararma(() => StorkyKoy(kule + geri * 0.5f, Quaternion.LookRotation(-geri).eulerAngles.y, 12f));
        }
    }

    IEnumerator EmzigeBak(Vector3 emzik)
    {
        HedefKapat();
        float yon = Quaternion.LookRotation(Duz(emzik - leylek.transform.position)).eulerAngles.y;
        yield return Cekim(emzik + new Vector3(1.4f, 0.9f, -5.1f), emzik + Vector3.down * 0.3f, 40f, 0.9f, false);
        ekran.Altyazi("kisi.storky", "m1.storky.emzik", 3.6f);
        // Storky kadrajın dışında emziğe döner; kamera dönünce emzik önündedir
        for (float t = 0f; t < 3.6f; t += Time.deltaTime) { leylek.Don(yon, 360f * Time.deltaTime); yield return null; }
        kamera.IsinlanmayaUy(yon);
        kamera.SahnedenCik();
        yield return new WaitForSeconds(0.7f);
        SahneyiBirak();
    }

    // Kundağı önüne bırakır
    IEnumerator KundakBirak(string yer) => KundakBirak(Yer(yer).position, Yer(yer).eulerAngles.y);
    IEnumerator KundakBirak(Vector3 yer, float yaw, string kalip = "BantKundagi01", System.Action<GameObject> birakilan = null)
    {
        giris.etkin = false;
        Vector3 yon = Duz(yer - leylek.transform.position);
        float bak = yon.sqrMagnitude > 0.01f ? Quaternion.LookRotation(yon).eulerAngles.y : leylek.Yaw;
        for (float s = 0f; s < 0.35f; s += Time.deltaTime) { leylek.Don(bak, 540f * Time.deltaTime); yield return null; }
        model.Uzan();
        yield return new WaitForSeconds(0.35f);
        model.kundak = false;
        GameObject g = Koy(kalip, yer, yaw);
        SesCalar.Cal(SesAdi.KundakBirak);
        birakilan?.Invoke(g);
        yield return new WaitForSeconds(0.4f);
        giris.etkin = true;
    }

    // İş emrinden önce Janice'in anlattıkları. omar yalnızca yanında olduğu günlerde doludur
    IEnumerator AnaTanis(int no, LeylekNpc janice, LeylekNpc omar)
    {
        switch (no)
        {
            case 2:
                yield return Konus(false, (omar, "m3.omar.1"), (null, "m3.storky.1"), (janice, "m2.janice.1"), (null, "m2.s.1"), (janice, "m2.janice.2"), (null, "m2.s.2"),
                    (janice, "m2.janice.3"), (null, "m2.s.3"), (janice, "m2.janice.4"), (null, "m2.s.4"), (janice, "m2.janice.5"));
                break;
            case 3: yield return Konus(false, (janice, "m3.janice.1")); break;
            case 4: yield return Konus(false, (janice, "m4.janice.1")); break;
            case 5: yield return Konus(false, (janice, "m5.janice.1"), (null, "m6.storky.1"), (omar, "m6.omar.2")); break;
            case 6: yield return Konus(false, (janice, "m6.janice.1"), (null, "m6.s.1"), (janice, "m6.janice.2")); break;
            case 7: yield return Konus(false, (janice, "m7.janice.0"), (null, "m7.s.0")); break;
            case 8:
                // Neden uçtukları ve paraşüt oyuncu yakalamaya başlamadan anlatılır (Safa, Oturum 52)
                yield return Sayfalar("M8_Patlama");
                yield return Konus(false, (janice, "m8.janice.tut"), (null, "m8.s.1"), (omar, "m8.omar.1"), (janice, "m8.janice.kac"), (omar, "m8.omar.2"),
                    (null, "m8.s.parasut"), (janice, "m8.janice.parasut"), (janice, "m8.janice.ag"));
                break;
            case 9:
                yield return Konus(false, (janice, "m8.janice.1"), (null, "m8.storky.1"), (janice, "m9.janice.1"), (null, "m8.storky.2"), (janice, "m8.janice.3"));
                break;
            case 10: yield return Konus(false, (janice, "m10.janice.1")); break;
        }
    }

    // Görev 2 · ilk gerçek teslimat. Fişteki üç işaret yalnızca doğru evde birlikte bulunur: mavi balon, limon ağacı, hamak
    class YalanciEv { public Vector3 kapi; public float yon; public string balon; public bool limon, hamak; public GeceLambasi isik; public bool bagirdi; }

    IEnumerator Gorev2()
    {
        Kundak kundak = null;
        Koylu baba = null;
        GameObject brosur = null;
        // y: kapının önündeki zeminin yüksekliği (saçağın üstü değil)
        var evler = new[]
        {
            new YalanciEv { kapi = new Vector3(2866.8f, 15.5f, -196.2f), yon = 17f, balon = "BalonKirmizi01", limon = true },
            new YalanciEv { kapi = new Vector3(2899.5f, 15.5f, -174.2f), yon = 176f, balon = "BalonMavi01", hamak = true },
            new YalanciEv { kapi = new Vector3(2972.2f, 14.1f, -125.3f), yon = 108f, balon = "BalonSari01", limon = true, hamak = true },
        };
        yield return Sayfalar("M3_Gece", () =>
        {
            kundak = GeceAvlu();
            Transform k = Yer("Kapi3");
            EvIsaretleri(k.position, k.eulerAngles.y, "BalonMavi01", true, false);
            // Rakip şirketin kapı önüne bıraktığı el ilanı
            brosur = Koy("ElIlani01", Zemin(k.position + k.right * 1.25f + k.forward * 1.1f) + Vector3.up * 0.03f, k.eulerAngles.y + 170f);
            CimCizici.BoslukVer(brosur.transform.position, 0.62f);
            foreach (YalanciEv e in evler)
            {
                e.kapi = Zemin(e.kapi);
                EvIsaretleri(e.kapi, e.yon, e.balon, e.limon, e.hamak);
            }
        });
        Basladi(2);
        foreach (Koylu k in FindObjectsByType<Koylu>(FindObjectsSortMode.None)) if (k.name.StartsWith("HamakBaba")) baba = k;
        yield return KundakAl(kundak, "gorev.kundakAl");

        dalga.etkin = true;
        StartCoroutine(DenizIpuclari());
        // Ev haritada ve ekranda gösterilmez; uzaktayken yalnızca mahalle gösterilir
        GizliHedef(new Vector3(2890f, 20f, -165f), 330f);
        Coroutine bakan = StartCoroutine(YanlisEvler(evler));
        SurenSes horultu = baba != null ? SurenSes.Kur(gecici, baba.BasYeri, SesAdi.Horlama, 28f) : null;
        yield return Teslim("Kapi3", "gorev.2.bul", "adres.2");
        StopCoroutine(bakan);
        GizliHedef(null);

        // Uyuyan baba: Storky tek ayak üstünde donakalır
        if (baba != null)
        {
            model.donakaldi = true;
            Vector3 b = baba.BasYeri;
            if (horultu != null) Destroy(horultu.gameObject);
            SesCalar.CalYer(SesAdi.HorlamaKesildi, b, 40f);
            SesCalar.CalYer(SesAdi.HamakGicirti, b, 25f, gecikme: 0.3f);
            yield return Cekim(b + Yer("Kapi3").forward * 2.6f + Vector3.up * 0.9f, b, 34f, 0.8f);
            ekran.Altyazi("kisi.baba", "m3.baba", 2.6f);
            yield return new WaitForSeconds(2.8f);
            model.donakaldi = false;
        }
        // Kapının önündeki el ilanı
        if (brosur != null)
        {
            // Storky ilanın yanında durur; üstüne basıp yazıyı kapatmasın
            Vector3 i = brosur.transform.position, yan = -brosur.transform.right * 0.80f + brosur.transform.forward * 0.12f;
            leylek.Yerlestir(Zemin(i + yan) + Vector3.up * 0.02f, Quaternion.LookRotation(-yan).eulerAngles.y);
            yield return Cekim(i - brosur.transform.forward * 0.75f + Vector3.up * 1.5f, i, 36f, 0.5f, false);
            ekran.Altyazi("kisi.storky", "m2.s.ilan", 4f);
            yield return new WaitForSeconds(4.1f);
            ekran.Altyazi("kisi.storky", "m2.s.ilan2", 4.4f);
            yield return new WaitForSeconds(4.4f);
        }
        yield return Sayfalar("M3_Baba", () =>
        {
            GeciciSil();
            if (baba != null) Sakla(baba.gameObject);
            StorkyKoy("Cati3");
        });
        SahneyiBirak();

        LeylekNpc omar = Kisi("Omar01", "FabrikaSimone");
        yield return BildirmeyeDon();
        yield return KonusmayaGit(omar, "gorev.omar");
        yield return Konus(false, (omar, "m3.omar.4"), (null, "m2.s.don"), (omar, "m2.omar.don"));
        yield return Tamamlandi(2, true);
    }

    // Kapının çevresindeki işaretler: posta kutusuna bağlı balonlar, limon ağacı, hamak
    void EvIsaretleri(Vector3 kapi, float yon, string balon, bool limon, bool hamak)
    {
        Quaternion d = Quaternion.Euler(0f, yon, 0f);
        BalonBagla(balon, Zemin(kapi + d * new Vector3(-2.4f, 0.5f, 2.2f)), yon);
        if (limon) Koy("Limon01", Zemin(kapi + d * new Vector3(-6.5f, 1f, 5f)), yon + 40f);
        if (hamak) Koy("Hamak01", Zemin(kapi + d * new Vector3(6f, 1f, 4.5f)), yon + 90f);
    }

    void BalonBagla(string balon, Vector3 yer, float yon) =>
        BalonDemeti.Kur(Koy("PostaKutusu03", yer + Vector3.up * 0.08f, yon), () => Koy(balon, yer, yon), halkaMalzemesi);

    // Yanlış kapıya konunca evin ışığı yanar, içeriden ses gelir
    IEnumerator YanlisEvler(YalanciEv[] evler)
    {
        while (true)
        {
            yield return new WaitForSeconds(0.2f);
            foreach (YalanciEv e in evler)
            {
                bool orada = Serbest && Yerde && Yatay(leylek.transform.position - e.kapi) < 8f;
                if (orada && e.isik == null)
                {
                    e.isik = new GameObject("EvIsigi").AddComponent<GeceLambasi>();
                    e.isik.transform.SetParent(gecici, false);
                    e.isik.transform.position = e.kapi + Quaternion.Euler(0f, e.yon, 0f) * new Vector3(0f, 2.8f, 0.8f);
                    e.isik.guc = 3.2f;
                    e.isik.menzil = 14f;
                    SesCalar.CalYer(SesAdi.IsikAc, e.isik.transform.position, 45f);
                    ekran.Altyazi("kisi.ev", "m2.ev." + Random.Range(1, 4), 3f);
                    yield return new WaitForSeconds(3f);
                    if (Yerde) ekran.Altyazi("kisi.storky", "m2.s.yanlis", 3f);
                }
                else if (!orada && e.isik != null && Yatay(leylek.transform.position - e.kapi) > 25f)
                {
                    SesCalar.CalYer(SesAdi.IsikAc, e.isik.transform.position, 45f, perde: 0.85f);
                    Destroy(e.isik.gameObject);
                    e.isik = null;      // Destroy kare sonunda olur; ses yinelenmesin
                }
            }
        }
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

    // Görev 3 · kuryenin iki yolu: kuleden ikinci adacığa, oradan beşinci adacıktaki depoya. Son noktalar zemine oturur
    static readonly Vector3[] kuryeYolu1 =
    {
        new Vector3(-2445f, 66f, 40f), new Vector3(-2240f, 72f, 10f), new Vector3(-2010f, 58f, 130f), new Vector3(-1820f, 46f, 40f), new Vector3(-1560f, 38f, 190f),
        new Vector3(-1300f, 36f, 30f), new Vector3(-1010f, 28f, 170f), new Vector3(-800f, 32f, -10f), new Vector3(-690f, 24f, -88f), new Vector3(-645f, 13.2f, -112f),
    };
    static readonly Vector3[] kuryeYolu2 =
    {
        new Vector3(-645f, 13.2f, -112f), new Vector3(-590f, 24f, -140f), new Vector3(-350f, 24f, -190f), new Vector3(-120f, 36f, -40f), new Vector3(-20f, 44f, 100f), new Vector3(60f, 40f, 260f),
        new Vector3(330f, 26f, 190f), new Vector3(520f, 34f, 20f), new Vector3(640f, 36f, -80f), new Vector3(780f, 28f, -220f), new Vector3(960f, 22f, -90f), new Vector3(1130f, 28f, 70f), new Vector3(1290f, 20f, 116f), new Vector3(1330f, 9f, 120f),
    };
    static readonly Vector3 molaDinleme = new Vector3(-671f, 14f, -92f);

    IEnumerator Gorev3()
    {
        LeylekNpc patron = Kisi("Simone01", "KuleSimone");
        Basladi(3);
        yield return KonusmayaGit(patron, "gorev.3.patron");
        yield return Konus(false, (null, "m4.storky.1"), (patron, "m4.simone.1"), (patron, "m3.simone.izle"), (null, "m3.s.0"), (patron, "m3.simone.takip"), (null, "m3.s.1"), (patron, "m3.simone.leylek"), (patron, "m3.simone.aksam"));

        // Akşama kadar beklenir: siyah ekran, gün batımı, kurye kulenin önünden geçer
        yield return Kararma(() =>
        {
            GunSaati.Gec(GunSaati.Vakit.Aksam);
            StorkyKoy("KuleStorky");
        }, "gorev.3.aksam", "gorev.3.kule", 2f);
        TakipKurye kurye = null;
        yield return Takip(kuryeYolu1, true, () => StorkyKoy("KuleStorky"), v => kurye = v, k => KuryeGoster(k, patron));

        // Mola: arkasına, görünmeden konup dinle
        kurye.yakin = 10f;
        Vector3 dinle = Zemin(molaDinleme);
        bool duyuldu = false;
        while (!duyuldu)
        {
            bool goruldu = false;
            yield return Konul(dinle, "gorev.3.dinle", 5f, () =>
            {
                ekran.GostergeVer(kurye.Gosterge > 0.02f ? kurye.Gosterge : (float?)null, "gorev.3.fark", kurye.Gosterge > 0.6f);
                return goruldu = kurye.Gosterge >= 1f;
            });
            ekran.GostergeVer(null);
            if (goruldu)
            {
                yield return Basarisiz("gorev.3.gordu", () => { StorkyKoy(dinle + new Vector3(-70f, 0f, 50f), 125f, 40f); kurye.Unut(); });
                continue;
            }
            duyuldu = true;
        }
        Vector3 bas = kurye.transform.position + Vector3.up * 0.9f;
        yield return Cekim(dinle + new Vector3(-2f, 1.7f, 2f), bas, 24f, 0.6f, false);
        for (int i = 1; i <= 2; i++)
        {
            if (kurye.TryGetComponent(out LeylekNpc n)) n.Oynat("Konusma");
            ekran.Altyazi("kisi.rakip", "m3.kurye." + i, 4.6f);
            yield return new WaitForSeconds(4.8f);
        }
        SahneyiBirak();
        Destroy(kurye.gameObject);

        // Depo: beşinci adacıkta, damgalı kutuların arasında
        DepoKur();
        yield return Takip(kuryeYolu2, true, () => StorkyKoy(dinle, 125f), v => kurye = v);
        var npc = kurye.GetComponent<LeylekNpc>();
        kurye.enabled = false;
        yield return KonusmayaGit(npc, "gorev.3.depo", selamlar: false);
        Kundak kundak = null;
        yield return Sayfalar("M4_Yuzlesme", () =>
        {
            Vector3 yer = Zemin(kurye.transform.position);
            GeciciSil();
            GunSaati.Gec(GunSaati.Vakit.Gece);
            DepoKur();
            Vector3 d = Duz(leylek.transform.position - yer).normalized;
            if (d == Vector3.zero) d = Vector3.back;
            kundak = KundakKoy(yer, 0f);
            leylek.Yerlestir(Zemin(yer + d * 2.2f), Quaternion.LookRotation(-d).eulerAngles.y);
            kamera.IsinlanmayaUy(leylek.Yaw);
        });
        yield return KundakAl(kundak, "gorev.3.kundak");
        dalga.etkin = true;
        yield return Teslim("Kapi4", "gorev.teslimEt", "adres.4");
        SahneyiBirak();

        patron = Kisi("Simone01", "FabrikaSimone");
        yield return BildirmeyeDon();
        yield return KonusmayaGit(patron, "gorev.patron");
        yield return Konus(false, (patron, "m4.simone.3"), (null, "m4.storky.2"), (patron, "m4.simone.4"), (null, "m4.storky.3"), (patron, "m4.simone.5"), (null, "m3.s.kapi"));
        yield return Tamamlandi(3, true);
    }

    // Gün batımında kurye görünür: kamera Storky'nin omzundan ona bakar, sonra yanına geçip arkasına bakışını gösterir; Simoné işi söyler
    IEnumerator KuryeGoster(TakipKurye kurye, LeylekNpc patron)
    {
        giris.etkin = false;
        yield return null;
        ekran.Altyazi("kisi.simone", "m3.simone.iste", 5f);
        Vector3 yer = leylek.transform.position + Vector3.up * 1.9f - Duz(kurye.transform.position - leylek.transform.position).normalized * 2.6f;
        for (float t = 0f; t < 1.7f; t += Time.deltaTime)
        {
            kamera.SahneyeGec(yer, kurye.transform.position, Mathf.Lerp(46f, 20f, Mathf.SmoothStep(0f, 1f, t / 1.6f)), t == 0f);
            yield return null;
        }
        kurye.bakisGoster = true;
        for (float t = 0f; t < 3.4f; t += Time.deltaTime)
        {
            Transform k = kurye.transform;
            Vector3 ileri = Duz(k.forward).normalized, sag = Vector3.Cross(Vector3.up, ileri), bak = k.position + Vector3.up * 0.5f - ileri * 2.6f, goz = k.position + sag * 6.5f + ileri * 2.2f + Vector3.up * 2.2f;
            kamera.SahneyiTasi(goz, Quaternion.LookRotation(bak - goz), 48f, true);
            yield return null;
        }
        kurye.bakisGoster = false;
        SahneyiBirak();
        kamera.IsinlanmayaUy(YonBul(Duz(kurye.transform.position - leylek.transform.position)));
    }

    // Kurye verilen yolun sonuna konana kadar izlenir; yakalanınca ya da iz kaybolunca bölüm baştan alınır
    IEnumerator Takip(Vector3[] yol, bool bekler, System.Action bas, System.Action<TakipKurye> sonuc, System.Func<TakipKurye, IEnumerator> tanit = null)
    {
        const float uzakSinir = 160f, sabir = 8f, yakinSinir = 24f, toparlanmaSuresi = 25f;
        TakipKurye Kur()
        {
            var k = Koy("RakipKurye01", yol[0], 90f).AddComponent<TakipKurye>();
            k.yol = (Vector3[])yol.Clone();
            k.yol[k.yol.Length - 1] = Ust(yol[yol.Length - 1].x, yol[yol.Length - 1].z);
            k.huzmeMalzemesi = huzmeMalzemesi;
            k.bekle = bekler;
            return k;
        }
        TakipKurye kurye = Kur();
        if (tanit != null) yield return tanit(kurye);
        while (true)
        {
            float geride = 0f, toparlan = 0f;
            string son = null;
            while (son == null && !kurye.Kondu)
            {
                yield return null;
                if (!kurye.bekle) MuzikCalar.Iste(MuzikCalar.Parca.Sinsi);
                if (!Serbest) continue;
                Vector3 yer = kurye.transform.position;
                if (Gec())
                {
                    // Kurye yolun sonuna konar, Storky gerisinden yaklaşır
                    Vector3 sonu = kurye.yol[kurye.yol.Length - 1], geri = Duz(kurye.yol[kurye.yol.Length - 3] - sonu).normalized;
                    kurye.TestBitir();
                    TestHavada(sonu + geri * 80f + Vector3.up * 26f, sonu);
                    continue;
                }
                if (kurye.bekle)
                {
                    HedefGoster("gorev.3.havalan", yer, 1.6f);
                    if (!Yerde) kurye.bekle = false;
                    continue;
                }
                // Çarpınca iz hemen kaybolmaz: kurye durur, Storky yetişene kadar ağır gider
                if (Yaniyor) { toparlan = toparlanmaSuresi; kurye.hizCarpani = 0f; continue; }
                toparlan = kurye.Uzaklik < uzakSinir * 0.8f ? 0f : toparlan - Time.deltaTime;
                kurye.hizCarpani = toparlan > 0f ? 0.25f : 1f;
                bool uzak = toparlan <= 0f && kurye.Uzaklik > uzakSinir;
                geride = uzak ? geride + Time.deltaTime : Mathf.Max(0f, geride - Time.deltaTime * 2f);
                if (kurye.Gosterge >= 1f) son = "gorev.3.gordu";
                else if (geride > sabir) son = "gorev.3.kacti";
                HedefGoster("gorev.3.takip", yer, 1.6f);
                // Bakış uyarısı ekranın üst ortasındadır: sağdaki hedef yazısı kaçırılabilir
                ekran.UyariVer(kurye.Onde ? "gorev.3.onde" : kurye.Goruyor ? "gorev.3.goruyor" : kurye.Bakiyor ? "gorev.3.bakiyor" : kurye.Isaret ? "gorev.3.bakacak" : uzak ? "gorev.3.uzak" : kurye.Uzaklik < yakinSinir ? "gorev.3.yakin" : null, kurye.Bakiyor || kurye.Onde);
                ekran.GostergeVer(kurye.Gosterge > 0.02f ? kurye.Gosterge : (float?)null, "gorev.3.fark", kurye.Gosterge > 0.6f);
                ekran.SureVer(uzak ? sabir - geride : (float?)null, true);
                ekran.KenarVer(Mathf.Max(uzak ? 0.2f + 0.5f * geride / sabir : 0f, kurye.Gosterge * 0.7f));
            }
            ekran.SureVer(null);
            ekran.GostergeVer(null);
            ekran.UyariVer(null);
            ekran.KenarVer(0f);
            if (son == null) break;
            if (son == "gorev.3.gordu") ekran.Altyazi("kisi.rakip", "m3.kurye.gordu", 2.5f);
            yield return Basarisiz(son, () => { Destroy(kurye.gameObject); bas(); kurye = Kur(); });
        }
        sonuc(kurye);
    }

    // Baby Basket'ın deposu: damgalı kutular
    void DepoKur()
    {
        void Esya(string kalip, float x, float z, float yon) => Koy(kalip, Ust(1335f + x, 122f + z), yon);
        Esya("Palet01", 4f, 3f, 12f);
        Esya("Koli01", 6.5f, 1f, 20f);
        Esya("Koli01", 7.6f, 2.2f, 65f);
        Esya("Koli01", 6.2f, 5.2f, -15f);
        Esya("PaketYigini01", 3.2f, 7f, 80f);
        Esya("PaketYigini01", 8.4f, 5f, 200f);
        Esya("ElArabasi01", -3.5f, 5.5f, 130f);
    }
}

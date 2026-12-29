using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Yan görev 7-12: Liman Canavarı, Ressamın Gözü, Gülümseyin, Suyu Sıçrat, Domates Ateşkesi, Gösteri Uçuşu.
// Sayı ve kurallar GorevTasarimi/Kaynak/yan2.js'ten; yerler sahnedeki koordinatlar, zemin ışınla bulunur.
public partial class GorevYonetici
{
    // Ayarlar
    [System.Serializable]
    class YanIkiAyari
    {
        [Header("7 · Liman canavarı")]
        public Vector3 limanMerkezi = new Vector3(-2415f, 0f, -380f);
        public float canavarHizi = 8f, canavarParcaBoyu = 32f, canavarAlani = 220f;
        public float canavarYakinligi = 22f, canavarYuksekligi = 12f, bakmaSuresi = 2f, bakmaPenceresi = 16f, izKayipSuresi = 4f;

        [Header("8 · Ressamın gözü (üçüncü yer çan kulesinin tepesinden hesaplanır)")]
        public Vector3 luciaYeri = new Vector3(2590f, 0f, 10f);
        public Vector3 canKulesi = new Vector3(2995f, 0f, 262f);
        public Vector3[] manzaraYerleri = { new Vector3(1990f, 35f, -150f), new Vector3(2650f, 70f, 60f), Vector3.zero };
        public Vector3[] manzaraHedefleri = { new Vector3(2250f, 14f, 10f), Vector3.zero, new Vector3(2600f, 20f, 20f) };
        public float[] manzaraGorusleri = { 45f, 32f, 48f };
        public float tamKonum = 25f, sifirKonum = 120f, tamAci = 18f, sifirAci = 60f, uyumEsigi = 0.85f, uyumSuresi = 0.4f, yerIpucuSuresi = 45f;

        [Header("9 · Gülümseyin (kadraj: en, boy, merkezin yüksekliği)")]
        public Vector3 kazYeri = new Vector3(2254f, 0f, 132f);
        public Vector3[] kadrajlar = { new Vector3(7f, 4f, 5f), new Vector3(6f, 3.5f, 4.2f), new Vector3(6f, 2.6f, 1.9f) };
        public float kadrajDerinligi = 3.5f, klikPayi = 0.35f, yenidenPoz = 4f, kadrajYaklasma = 45f;
        public Vector3 fotoSergisi = new Vector3(2602f, 0f, 13f);

        [Header("10 · Suyu sıçrat")]
        public float slalomBasiX = 2910f, slalomKaradanZ = -484f, slalomAcikta = 20f, samandiraAraligi = 32f, samandiraYanali = 5f;
        public int samandiraSayisi = 12;
        public float slalomSuresi = 60f, slalomCezasi = 2f, sicramaPayi = 1f;
        public float cocukOyunuX = 2782f;
        public Vector3 timmyYeri = new Vector3(2876f, 1f, -499f);

        [Header("11 · Domates ateşkesi")]
        public Vector3 pazarMerkezi = new Vector3(2597f, 19.5f, 33.5f);
        public Vector3 rossiYeri = new Vector3(2595f, 19.5f, 32f);
        public Vector3 bianchiYeri = new Vector3(2600f, 19.5f, 35f);
        public Vector3 bianchiBarisYeri = new Vector3(2597f, 19.5f, 32f);
        public Vector3 domatesKasasi = new Vector3(2596.5f, 19.5f, 30.8f);
        public float pazarYariBoyu = 12f, pazarYariEni = 4.5f, pazarYuksekligi = 7f;
        public float domatesUcusu = 1.1f, domatesCekimi = 8f, savurmaUzakligi = 2.2f, isabetUzakligi = 0.8f, savurmaYatisi = 60f;
        public int pazarGecisi = 5, ilkDomates = 3, izinliIsabet = 3;

        [Header("12 · Gösteri uçuşu")]
        public Vector3 gorevliYeri = new Vector3(2582f, 0f, 4f);
        public float gosteriSuresi = 90f, komboSuresi = 5f, gosteriAlani = 220f;
        public int gosteriHedefi = 5000, seyirciSayisi = 7;
        [Tooltip("Dalış, kanat sallama, yan uçuş, keskin dönüş, fren, alçak geçiş, kemer, çeşme.")]
        public int[] hareketPuanlari = { 400, 400, 350, 300, 250, 400, 600, 500 };
        public float dalisAcisi = -35f, dalisHizi = 28f, alcakYukseklik = 5f, alcakHiz = 20f, gosteriYatisi = 35f, yanUcusSuresi = 1f;
        public Vector3[] kemerler = { new Vector3(2560f, 19f, 3f), new Vector3(2567f, 18f, -32f), new Vector3(2595f, 18f, -105f) };
        public Vector3[] cesmeler = { new Vector3(2574f, 18f, -102f), new Vector3(2630f, 20f, 4f) };
    }

    [Header("Yan görev 7-12")]
    [SerializeField] YanIkiAyari yanIki = new YanIkiAyari();

    static readonly string[] gosteriAdlari = { "dalis", "salinim", "yan", "donus", "fren", "alcak", "kemer", "cesme" };

    // Durum
    Canli timmyArkadasi, domatesBianchisi, bianchiAsilEsi;
    YanIkiBekci bianchiBekcisi;
    Vector3 bianchiAsilYeri;
    Quaternion bianchiAsilYonu;
    string bianchiAsilDurusu;

    // Liste
    void YanlariEkle2(List<Is> l)
    {
        YanIkiAyari a = yanIki;
        l.Add(new Is { no = 7, tur = IsTuru.Acik, kisi = "Marti01", ad = "kisi.liman", acilis = 3, tanis = CanavarTanis, oyun = CanavarOyunu, kalici = CanavarKalici });
        l.Add(new Is { no = 8, tur = IsTuru.Acik, kisi = "Lucia01", ad = "kisi.lucia", yer = YanIkiYardim.SokakZemini(a.luciaYeri, 5f), yon = 180f, acilis = 2, tanis = ManzaraTanis, oyun = ManzaraOyunu, kalici = ManzaraKalici });
        l.Add(new Is { no = 9, tur = IsTuru.Acik, kisi = "Kaz01", ad = "kisi.kaz", yer = YanIkiYardim.SokakZemini(a.kazYeri, 8f), yon = 180f, acilis = 4, tanis = KadrajTanis, oyun = KadrajOyunu, kalici = KadrajKalici });
        l.Add(new Is { no = 10, tur = IsTuru.Acik, kisi = "ParkCocuk01", ad = "kisi.timmy", yer = a.timmyYeri, yon = 180f, acilis = 4, tanis = SlalomTanis, oyun = SlalomOyunu, kalici = SlalomKalici });
        var pazar = new Is { no = 11, tur = IsTuru.Acik, kisi = "Rossi01", ad = "kisi.rossi", yer = a.rossiYeri, yon = 60f, acilis = 5, tanis = DomatesTanis, oyun = DomatesOyunu };
        pazar.kalici = () => DomatesKalici(pazar);
        l.Add(pazar);
        l.Add(new Is { no = 12, tur = IsTuru.Acik, kisi = "Halk012", ad = "kisi.gorevli", yer = YanIkiYardim.SokakZemini(a.gorevliYeri, 5f), yon = 90f, acilis = 6, tanis = GosteriTanis, oyun = GosteriOyunu, kalici = GosteriKalici });
    }

    // Ortak
    IEnumerator VereneGit(Canli kim, string yazi)
    {
        if (kim != null) yield return KonusmayaGit(kim, yazi);
    }

    Koylu InsanKoy(string kalip, Vector3 yer, float yaw, string ad)
    {
        GameObject g = Koy(kalip, yer, yaw);
        if (!g.TryGetComponent(out Koylu k)) return null;
        k.selamVerir = false;
        k.DurusVer("Bekleme");
        if (ad != null) AdVer(k, ad);
        return k;
    }

    static float YonBul(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;

    bool Ucuyor => leylek.AnlikDurum == LeylekHareket.Durum.Ucus || leylek.AnlikDurum == LeylekHareket.Durum.Kalkis;

    // 7 · Liman Canavarı
    IEnumerator CanavarTanis(Canli baskan)
    {
        yield return Konus(false, (null, "yan.7.a1"), (baskan, "yan.7.s1"), (null, "yan.7.s2"), (baskan, "yan.7.s3"));
    }

    // Deniz tarafında keskin dönüşlü yol; ilk noktası liman girişi (balonun kalacağı yer)
    Vector3[] CanavarYolu()
    {
        YanIkiAyari a = yanIki;
        Vector3 merkez = Duz(a.limanMerkezi);
        float yon = 0f;
        int enCok = -1;
        for (float d = 0f; d < 360f; d += 22.5f)
        {
            int n = 0;
            for (float s = 30f; s <= 240f; s += 15f) if (YanIkiYardim.Deniz(merkez + YanIkiYardim.Yon(d) * s)) n++;
            if (n > enCok) { enCok = n; yon = d; }
        }
        Vector3 acik = YanIkiYardim.Yon(yon);
        float uzak = 40f;
        while (uzak < 300f && !YanIkiYardim.AcikDeniz(merkez + acik * uzak, 10f)) uzak += 10f;

        float[] kivrim = { 0f, 20f, 85f, -100f, 95f, -70f, -90f, 110f, -85f, 75f };
        float[] sapma = { 0f, 35f, -35f, 70f, -70f, 110f, -110f, 150f, -150f, 180f };
        var yol = new Vector3[kivrim.Length];
        yol[0] = merkez + acik * uzak;
        float bas = yon;
        for (int i = 1; i < yol.Length; i++)
        {
            bas += kivrim[i];
            yol[i] = Vector3.Lerp(yol[i - 1], yol[0] + acik * 60f, 0.5f);
            foreach (float s in sapma)
            {
                Vector3 q = yol[i - 1] + YanIkiYardim.Yon(bas + s) * a.canavarParcaBoyu;
                if (Yatay(q - yol[0]) > a.canavarAlani || !YanIkiYardim.AcikDeniz(q, 10f)) continue;
                yol[i] = q;
                bas += s;
                break;
            }
        }
        return yol;
    }

    bool IzinUstunde(Vector3 iz) => Ucuyor && Yatay(leylek.transform.position - iz) <= yanIki.canavarYakinligi && leylek.transform.position.y <= yanIki.canavarYuksekligi;

    IEnumerator CanavarOyunu(Canli baskan)
    {
        YanIkiAyari a = yanIki;
        Vector3[] yol = CanavarYolu();
        var iz = new GameObject("LimanIzi").AddComponent<YanLimanIzi>();
        iz.transform.SetParent(gecici, false);
        iz.yer = yol[0];
        iz.Kur(halkaMalzemesi, golgeMalzemesi);
        gorevYazisi = "yan.7.ipucu";
        yaziBitis = Time.time + 16f;

        float u = 0f;
        bool bulundu = false;
        for (int k = 0; k < 3; k++)
        {
            ekran.PuanVer("yan.7.h.sayac", k + " / 3");
            float durak = 3f * (k + 1), hedef = durak;
            bool kacti = false;
            while (true)
            {
                // İz ilerler: peşindeyken hızlı, geride kalınca bekler
                float kayip = 0f;
                while (u != hedef)
                {
                    yield return null;
                    if (!Serbest) continue;
                    if (Gec())
                    {
                        bulundu = true;
                        u = hedef;
                        iz.yer = YanIkiYardim.Nokta(yol, u);
                        TestHavada(iz.yer + new Vector3(-30f, 9f, 0f), iz.yer);
                        break;
                    }
                    bool yakin = IzinUstunde(iz.yer);
                    bulundu |= yakin;
                    kayip = yakin ? 0f : kayip + Time.deltaTime;
                    float hiz = kacti || yakin ? a.canavarHizi : bulundu && kayip < a.izKayipSuresi * 0.6f ? a.canavarHizi * 0.4f : 0f;
                    float boy = Mathf.Max(1f, Vector3.Distance(YanIkiYardim.Nokta(yol, u + 0.01f), YanIkiYardim.Nokta(yol, u)) * 100f);
                    u = Mathf.MoveTowards(u, hedef, hiz * Time.deltaTime / boy);
                    Vector3 yeni = YanIkiYardim.Nokta(yol, u);
                    if ((yeni - iz.yer).sqrMagnitude > 1e-6f) iz.yon = yeni - iz.yer;
                    iz.yer = yeni;
                    iz.sutun = kacti || !bulundu || kayip >= a.izKayipSuresi;
                    if (iz.sutun) HedefGoster(bulundu ? "yan.7.h.kayip" : "yan.7.h.iz", iz.yer, 3f);
                    else { hedefYeri = iz.yer; ekran.HedefVer("yan.7.h.takip", null); }
                }

                // Yüzeye yaklaşır: üstünde durup bak
                SesCalar.CalYer(SesAdi.DerinSes, iz.yer, 160f);
                ekran.Altyazi("kisi.storky", "yan.7.a.yaklasti", 2.5f);
                Vector3 orta = YanIkiYardim.Nokta(yol, u);
                float bakma = 0f, pencere = 0f, aci = 0f;
                iz.sutun = false;
                iz.buyukluk = 1.8f;
                while (bakma < a.bakmaSuresi)
                {
                    yield return null;
                    if (!Serbest) continue;
                    if (Gec()) { bakma = a.bakmaSuresi; break; }
                    aci += Time.deltaTime * 40f;
                    Vector3 yeni = orta + YanIkiYardim.Yon(aci) * 2.5f;
                    iz.yon = YanIkiYardim.Yon(aci + 90f);
                    iz.yer = yeni;
                    bool ustunde = IzinUstunde(iz.yer);
                    float uzak = Yatay(leylek.transform.position - iz.yer);
                    bakma = ustunde ? bakma + Time.deltaTime : Mathf.Max(0f, bakma - Time.deltaTime * 0.5f);
                    if (uzak < 60f) pencere += Time.deltaTime;
                    ekran.GostergeVer(bakma / a.bakmaSuresi, "yan.7.h.bak");
                    if (uzak > 60f) HedefGoster("yan.7.h.kayip", iz.yer, 3f);
                    else { hedefYeri = iz.yer; ekran.HedefVer("yan.7.h.ustunde", iz.yer + Vector3.up * 3f); }
                    if (pencere > a.bakmaPenceresi && !ustunde) break;
                }
                ekran.GostergeVer(null);
                iz.buyukluk = 1f;
                if (bakma >= a.bakmaSuresi) break;

                // Kaçtı: kabarcıklar yeni yeri gösterir
                kacti = true;
                hedef = hedef == durak ? durak - 1.5f : durak;
                ekran.Altyazi("kisi.storky", "yan.7.a.kacti", 3f);
            }
        }
        ekran.PuanVer("yan.7.h.sayac", "3 / 3");
        gorevYazisi = null;
        HedefKapat();

        // Balon sudan çıkar
        Vector3 cikis = Duz(iz.yer);
        GameObject balon = Koy("BebekBalonu01", cikis, YonBul(Duz(leylek.transform.position - cikis)));
        YanIkiYardim.KatiligiKaldir(balon);
        float yukseklik = YanIkiYardim.Sinir(balon).size.y;
        YanIkiYardim.TabanaOturt(balon, -yukseklik * 0.25f);
        Vector3 ust = balon.transform.position, alt = ust - Vector3.up * (yukseklik * 0.75f + 0.6f);
        balon.transform.position = alt;
        iz.buyukluk = 2.4f;
        iz.sutun = true;
        bool fiskirdi = false;
        for (float t = 0f; t < 2.5f; t += Time.deltaTime)
        {
            balon.transform.position = Vector3.Lerp(alt, ust, Mathf.SmoothStep(0f, 1f, t / 2.5f));
            // Tepesi su yüzünü deldiği kare (başta 0,6 m altta)
            if (!fiskirdi && balon.transform.position.y - alt.y >= 0.6f)
            {
                fiskirdi = true;
                SesCalar.CalYer(SesAdi.SuFiskirma, cikis, 90f);
            }
            yield return null;
        }
        iz.sutun = false;
        iz.kapali = true;
        var salinim = balon.AddComponent<YanIkiBekci>();
        salinim.herKare = () => balon.transform.position = ust + Vector3.up * (0.25f * Mathf.Sin(Time.time * 1.6f));
        ekran.Buyuk(Metinler.Al("yan.7.h.balon"), 2.2f);
        yield return new WaitForSeconds(1.8f);
        // Balonun fabrikanın çatısından uçtuğu burada anlaşılır
        ekran.Altyazi("kisi.storky", "yan.7.a.balon", 4.5f);
        yield return new WaitForSeconds(2.5f);
        ekran.PuanVer(null, null);

        yield return VereneGit(baskan, "yan.7.h.don");
        yield return Konus(false, (null, "yan.7.s4"), (baskan, "yan.7.s5"), (null, "yan.7.s6"), (baskan, "yan.7.s7"));
    }

    // Balon liman girişinde şamandıra olarak durur
    void CanavarKalici()
    {
        Vector3 giris = CanavarYolu()[0];
        GameObject balon = KaliciKoy("BebekBalonu01", giris, YonBul(Duz(yanIki.limanMerkezi - giris)));
        YanIkiYardim.KatiligiKaldir(balon);
        YanIkiYardim.TabanaOturt(balon, -YanIkiYardim.Sinir(balon).size.y * 0.25f);
    }

    // 8 · Ressamın Gözü
    IEnumerator ManzaraTanis(Canli lucia)
    {
        yield return Konus(false, (null, "yan.8.a1"), (lucia, "yan.8.s1"), (null, "yan.8.s2"), (lucia, "yan.8.s3"));
    }

    IEnumerator ManzaraOyunu(Canli lucia)
    {
        YanIkiAyari a = yanIki;
        var noktalar = new Vector3[3];
        var bakilan = new Vector3[3];
        for (int i = 0; i < 3; i++)
        {
            noktalar[i] = a.manzaraYerleri[i];
            bakilan[i] = a.manzaraHedefleri[i];
        }
        float kuleTepesi = YanIkiYardim.Yukseklik(a.canKulesi.x, a.canKulesi.z);
        var tepe = new Vector3(a.canKulesi.x, kuleTepesi, a.canKulesi.z);
        bakilan[1] = tepe + Vector3.down * 8f;
        noktalar[2] = tepe + Vector3.up * 3f + Duz(bakilan[2] - tepe).normalized * 7f;
        for (int i = 0; i < 2; i++) noktalar[i].y = Mathf.Max(noktalar[i].y, YanIkiYardim.Yukseklik(noktalar[i].x, noktalar[i].z) + 8f);

        // Tablolar görev başında bir kez çekilir
        var resimler = new RenderTexture[3];
        var sergi = new GameObject("TabloResimleri");
        sergi.transform.SetParent(gecici, false);
        sergi.AddComponent<YanIkiBekci>().yikilinca = () =>
        {
            foreach (RenderTexture r in resimler)
                if (r != null) { r.Release(); Destroy(r); }
        };
        for (int i = 0; i < 3; i++)
        {
            resimler[i] = YanIkiYardim.Cek(noktalar[i], bakilan[i], a.manzaraGorusleri[i], 512, 340);
            yield return null;
        }

        for (int no = 0; no < 3; no++)
        {
            ekran.PuanVer("yan.8.h.sayac", no + " / 3");
            float gecen = 0f, uyumda = 0f;
            int firca = 0, nota = 0;
            while (uyumda < a.uyumSuresi)
            {
                yield return null;
                Camera k = Camera.main;
                if (!Serbest || k == null) continue;
                if (Gec()) { TestHavada(noktalar[no], bakilan[no]); break; }
                float konum = Mathf.InverseLerp(a.sifirKonum, a.tamKonum, Vector3.Distance(leylek.Merkez, noktalar[no]));
                float aci = Mathf.InverseLerp(a.sifirAci, a.tamAci, Vector3.Angle(k.transform.forward, bakilan[no] - noktalar[no]));
                float uyum = konum * aci;
                ekran.CerceveVer(resimler[no], uyum);
                uyumda = uyum >= a.uyumEsigi ? uyumda + Time.deltaTime : 0f;
                // Fırça yakınlığın her üçte birinde; sınırda gidip gelince yinelenmez
                if (firca < 2 && uyum >= (firca + 1) / 3f) { firca++; SesCalar.Cal(SesAdi.FircaDarbesi); }
                else if (firca > 0 && uyum < firca / 3f - 0.1f) firca--;
                // Tutarken iki nota; üçüncünün yerinde çerçeve oturur
                if (uyumda <= 0f) nota = 0;
                else if (nota < 2 && uyumda >= a.uyumSuresi * (nota + 1) / 3f) SesCalar.Cal(SesAdi.Isabet, cesit: nota++);
                gecen += Time.deltaTime;
                if (gecen >= a.yerIpucuSuresi) HedefGoster("yan.8.h.git", noktalar[no], 0f);
                else { hedefYeri = null; ekran.HedefVer("yan.8.h.bul", null); }
            }
            HedefKapat();
            ekran.CerceveVer(resimler[no], 1f);
            SesCalar.Cal(SesAdi.CerceveOtur);
            SesCalar.Cal(SesAdi.Parilti, gecikme: 0.08f);
            ekran.Buyuk(Metinler.Al("yan.8.h.oldu"), 1.4f);
            ekran.PuanVer("yan.8.h.sayac", (no + 1) + " / 3");
            yield return new WaitForSeconds(2f);
        }
        ekran.CerceveVer(null, 0f);
        ekran.PuanVer(null, null);

        yield return VereneGit(lucia, "yan.8.h.don");
        yield return Konus(false, (null, "yan.8.s4"), (lucia, "yan.8.s5"), (lucia, "yan.8.s6"), (null, "yan.8.s7"), (lucia, "yan.8.s8"));
    }

    // Meydanda küçük sergi: üç manzara ve Storky'nin portresi
    void ManzaraKalici() => CerceveleriDiz(YanIkiYardim.SokakZemini(yanIki.luciaYeri, 5f) + Vector3.forward * 3f, 2.5f, 0.75f, "Tablo01", "Tablo02", "Tablo03", "Tablo04");

    void CerceveleriDiz(Vector3 orta, float aralik, float olcek, params string[] resimler)
    {
        for (int i = 0; i < resimler.Length; i++)
        {
            Vector3 p = Zemin(orta + Vector3.right * ((i - (resimler.Length - 1) * 0.5f) * aralik));
            GameObject g = KaliciKoy(resimler[i], p, 180f);
            g.transform.localScale *= olcek;
            YanIkiYardim.TabanaOturt(g, p.y + 0.02f);
        }
    }

    // 9 · Gülümseyin
    IEnumerator KadrajTanis(Canli kaz)
    {
        yield return Konus(false, (null, "yan.9.a1"), (kaz, "yan.9.s1"), (null, "yan.9.s2"), (kaz, "yan.9.s3"));
    }

    IEnumerator KadrajOyunu(Canli kaz)
    {
        YanIkiAyari a = yanIki;
        Vector3 grup = YanIkiYardim.GenisYer(a.kazYeri, 24f, 10f, out float yon);
        Vector3 on = YanIkiYardim.Yon(yon), yan = YanIkiYardim.Yon(yon + 90f);
        var turistler = new Koylu[3];
        for (int i = 0; i < turistler.Length; i++)
            turistler[i] = InsanKoy("Halk00" + (i + 1), Zemin(grup + yan * ((i - 1) * 1.1f)), yon, "kisi.turist");
        InsanKoy("Halk005", Zemin(grup + on * 8f), yon + 180f, "kisi.turist");
        Vector3 makine = Zemin(grup + on * 8f) + Vector3.up * 1.4f;

        var cerceve = new GameObject("Kadraj").transform;
        cerceve.SetParent(gecici, false);
        // Her yandan görülen kutu: iki dikdörtgen ve aralarında dört çubuk
        var kenarlar = new Renderer[12];
        for (int i = 0; i < kenarlar.Length; i++) kenarlar[i] = YanIkiYardim.Sekil(PrimitiveType.Cube, halkaMalzemesi, Color.white, cerceve).GetComponent<Renderer>();

        Color bekler = new Color(1f, 0.78f, 0.2f), icinde = new Color(0.3f, 0.95f, 0.42f);
        for (int foto = 0; foto < 3; foto++)
        {
            Vector3 olcu = a.kadrajlar[foto];
            cerceve.SetPositionAndRotation(grup + on * 3.5f + Vector3.up * olcu.z, Quaternion.Euler(0f, yon, 0f));
            for (int i = 0; i < 8; i++)
            {
                bool yatay = i % 4 < 2;
                float isaret = i % 2 == 0 ? 1f : -1f, z = (i < 4 ? 0.5f : -0.5f) * a.kadrajDerinligi;
                kenarlar[i].transform.localPosition = yatay ? new Vector3(0f, isaret * olcu.y * 0.5f, z) : new Vector3(isaret * olcu.x * 0.5f, 0f, z);
                kenarlar[i].transform.localScale = yatay ? new Vector3(olcu.x + 0.16f, 0.16f, 0.16f) : new Vector3(0.16f, olcu.y, 0.16f);
            }
            for (int i = 0; i < 4; i++)
            {
                kenarlar[8 + i].transform.localPosition = new Vector3((i < 2 ? 0.5f : -0.5f) * olcu.x, (i % 2 == 0 ? 0.5f : -0.5f) * olcu.y, 0f);
                kenarlar[8 + i].transform.localScale = new Vector3(0.12f, 0.12f, a.kadrajDerinligi);
            }
            ekran.PuanVer("yan.9.h.sayac", foto + " / 3");
            string hedefYazisi = "yan.9.h." + (foto + 1);

            bool cekildi = false;
            float t = -1f, bekleme = 0f;
            int sayim = 0;
            bool yakalandi = false;
            Color cizilen = Color.clear;
            while (!cekildi)
            {
                yield return null;
                if (!Serbest) continue;
                if (Gec()) break;
                HedefGoster(hedefYazisi, cerceve.position, olcu.y * 0.5f + 0.6f);
                Vector3 yerel = cerceve.InverseTransformPoint(leylek.Merkez);
                bool kadrajda = Mathf.Abs(yerel.x) <= olcu.x * 0.5f + 0.3f && Mathf.Abs(yerel.y) <= olcu.y * 0.5f + 0.3f && Mathf.Abs(yerel.z) <= a.kadrajDerinligi * 0.5f;
                bool tamam = kadrajda && Ucuyor;
                Color renk = tamam ? icinde : bekler;
                if (renk != cizilen)
                {
                    cizilen = renk;
                    foreach (Renderer r in kenarlar) YanIkiYardim.Boya(r, renk);
                }

                if (t < 0f)
                {
                    bekleme -= Time.deltaTime;
                    if (bekleme <= 0f && Ucuyor && Yatay(leylek.transform.position - cerceve.position) < a.kadrajYaklasma) { t = 0f; sayim = 0; yakalandi = false; }
                    continue;
                }
                t += Time.deltaTime;
                if (sayim < 3 && t >= sayim)
                {
                    ekran.Buyuk((3 - sayim).ToString(), 0.8f);
                    if (++sayim == 3)
                        foreach (Koylu k in turistler)
                            if (k != null) k.Oynat("Selam");
                }
                if (tamam && Mathf.Abs(t - 3f) <= a.klikPayi) yakalandi = true;
                if (sayim == 3 && t >= 3f)
                {
                    sayim = 4;
                    ekran.Buyuk(Metinler.Al("yan.9.h.tik"), 0.8f);
                    KadrajFlasi();
                    SesCalar.CalYer(SesAdi.Deklansor, makine, 45f);
                }
                if (t < 3f + a.klikPayi) continue;
                t = -1f;
                cekildi = yakalandi;
                bekleme = a.yenidenPoz;
                ekran.Altyazi("kisi.turist", cekildi ? "yan.9.a.iyi" : "yan.9.a.kacti", 2.8f);
            }
            HedefKapat();
            gorevYazisi = null;
            ekran.PuanVer("yan.9.h.sayac", (foto + 1) + " / 3");
            yield return new WaitForSeconds(2f);
        }
        Destroy(cerceve.gameObject);
        ekran.PuanVer(null, null);

        // Turist fotoğrafı göstermeye kazın yanına gelir
        Koylu gosteren = turistler[0];
        if (gosteren != null && kaz != null)
        {
            Vector3 p = Zemin(kaz.transform.position + kaz.transform.right * 1.7f);
            gosteren.transform.SetPositionAndRotation(p, Quaternion.Euler(0f, YonBul(Duz(kaz.transform.position - p)), 0f));
        }
        yield return VereneGit(kaz, "yan.9.h.don");
        yield return Konus(false, (gosteren, "yan.9.s4"), (kaz, "yan.9.s5"), (null, "yan.9.s6"), (kaz, "yan.9.s7"));
    }

    // Kısa beyaz flaş: kameranın önünde bir an duran düz yüzey
    void KadrajFlasi()
    {
        Camera k = Camera.main;
        if (k == null) return;
        Transform t = YanIkiYardim.Sekil(PrimitiveType.Cube, halkaMalzemesi, new Color(1.2f, 1.2f, 1.2f, 1f), gecici);
        float bitis = Time.time + 0.08f;
        var bekci = t.gameObject.AddComponent<YanIkiBekci>();
        bekci.herKare = () =>
        {
            if (Time.time > bitis) { Destroy(t.gameObject); return; }
            float d = k.nearClipPlane + 0.3f, boy = 2f * d * Mathf.Tan(k.fieldOfView * 0.5f * Mathf.Deg2Rad);
            t.SetPositionAndRotation(k.transform.position + k.transform.forward * d, k.transform.rotation);
            t.localScale = new Vector3(boy * k.aspect * 1.3f, boy * 1.3f, 0.001f);
        };
        bekci.herKare();
    }

    // Meydanda çerçeveli fotoğraflar
    void KadrajKalici() => CerceveleriDiz(YanIkiYardim.SokakZemini(yanIki.fotoSergisi, 5f), 2f, 0.6f, "Foto01", "Foto02", "Foto03");

    // 10 · Suyu Sıçrat
    IEnumerator SlalomTanis(Canli timmy)
    {
        Transform t = timmy != null ? timmy.transform : leylek.transform;
        Vector3 p = Zemin(t.position + t.right * 1.3f);
        timmyArkadasi = InsanKoy("OltaciCocuk01", p, t.eulerAngles.y, "kisi.arkadas");
        yield return Konus(false, (null, "yan.10.a1"), (timmy, "yan.10.s1"), (timmyArkadasi, "yan.10.s2"), (timmy, "yan.10.s3"), (null, "yan.10.s4"));
    }

    IEnumerator SlalomOyunu(Canli timmy)
    {
        YanIkiAyari a = yanIki;
        int adet = a.samandiraSayisi;

        // Parkur kıyıya paralel, batıya doğru; en güneydeki kıyının açığında
        float kiyi = float.MaxValue;
        for (int i = 0; i < adet; i++)
            if (YanIkiYardim.KiyiZ(a.slalomBasiX - i * a.samandiraAraligi, a.slalomKaradanZ, out float z)) kiyi = Mathf.Min(kiyi, z);
        if (kiyi == float.MaxValue) kiyi = a.slalomKaradanZ - 40f;
        var bas = new Vector3(a.slalomBasiX, 0f, kiyi - a.slalomAcikta);
        const float yon = 270f;
        Vector3 ileri = YanIkiYardim.Yon(yon), sag = YanIkiYardim.Yon(yon + 90f);

        var yerleri = new Vector3[adet];
        for (int i = 0; i < adet; i++)
        {
            bool kirmizi = i % 2 == 0;
            yerleri[i] = bas + ileri * (i * a.samandiraAraligi) + sag * (kirmizi ? a.samandiraYanali : -a.samandiraYanali);
            GameObject g = Koy(kirmizi ? "SamandiraKirmizi01" : "SamandiraSari01", yerleri[i], yon);
            YanIkiYardim.KatiligiKaldir(g);
            YanIkiYardim.TabanaOturt(g, -0.3f);
        }
        Vector3 basla = bas - ileri * 40f + Vector3.up * 3f;

        // Batınca son şamandıradan devam
        float batti = -1f;
        System.Action yandi = () => batti = Time.time;
        leylek.Yandi += yandi;
        var bekciNesnesi = new GameObject("SlalomBekcisi");
        bekciNesnesi.transform.SetParent(gecici, false);
        var bekci = bekciNesnesi.AddComponent<YanIkiBekci>();
        bekci.yikilinca = () => leylek.Yandi -= yandi;

        int no = 0;
        float sure = 0f, oncekiBoy = float.MaxValue;
        bool basladi = false;
        ekran.PuanVer("yan.10.h.sayac", "0 / " + adet);
        while (no < adet)
        {
            yield return null;
            if (batti >= 0f)
            {
                if (basladi) sure += Time.deltaTime;
                if (Time.time - batti < 1.2f) continue;
                batti = -1f;
                Vector3 p = basla;
                if (no > 0)
                {
                    bool kirmizi = (no - 1) % 2 == 0;
                    p = yerleri[no - 1] + sag * (kirmizi ? 3f : -3f) + ileri + Vector3.up * 3f;
                }
                leylek.HavayaKoy(p, yon, 12f);
                kamera.IsinlanmayaUy(yon);
                continue;
            }
            if (!Serbest) continue;
            if (Gec()) break;

            Vector3 fark = leylek.Merkez - bas;
            float boy = Vector3.Dot(fark, ileri), yanal = Vector3.Dot(fark, sag);
            float kapi = no * a.samandiraAraligi;
            bool gecti = basladi ? boy >= kapi && Mathf.Abs(yanal) < 40f : oncekiBoy < 0f && boy >= 0f && Mathf.Abs(yanal) < 25f;
            oncekiBoy = boy;
            if (!basladi) HedefGoster("yan.10.h.basla", basla, 1f);
            else HedefGoster(no % 2 == 0 ? "yan.10.h.kirmizi" : "yan.10.h.sari", yerleri[no], 2.5f);
            if (gecti)
            {
                basladi = true;
                float taraf = Vector3.Dot(leylek.Merkez - yerleri[no], sag);
                bool dogru = no % 2 == 0 ? taraf > 0f : taraf < 0f;
                bool islak = Time.time - leylek.SonSuTemasi <= a.sicramaPayi;
                if (!dogru || !islak) sure += a.slalomCezasi;
                else SesCalar.CalYer(SesAdi.SamandiraGec, yerleri[no], 45f);
                ekran.Buyuk(Metinler.Al(!dogru ? "yan.10.h.yanlis" : !islak ? "yan.10.h.kuru" : "yan.10.h.sicradi"), 0.8f);
                no++;
                ekran.PuanVer("yan.10.h.sayac", no + " / " + adet);
            }
            if (!basladi) continue;

            sure += Time.deltaTime;
            float kalan = a.slalomSuresi - sure;
            ekran.SureVer(Mathf.Max(0f, kalan), kalan < 10f);
            if (kalan > 0f) continue;

            // Süre doldu
            ekran.SureVer(null);
            yield return Basarisiz("yan.10.h.doldu", () =>
            {
                leylek.HavayaKoy(basla, yon, 12f);
                kamera.IsinlanmayaUy(yon);
            });
            no = 0;
            sure = 0f;
            batti = -1f;
            basladi = false;
            oncekiBoy = float.MaxValue;
            ekran.SureVer(null);
            ekran.PuanVer("yan.10.h.sayac", "0 / " + adet);
        }
        HedefKapat();
        ekran.SureVer(null);
        ekran.Buyuk(Metinler.Al("yan.10.h.bitis"), 1.6f);

        // Dönüş yolunda batılırsa kumsala
        Vector3 kumsal = timmy != null ? Zemin(timmy.transform.position + timmy.transform.forward * 3f) : basla;
        batti = -1f;
        bekci.herKare = () =>
        {
            if (batti < 0f || Time.time - batti < 1.2f) return;
            batti = -1f;
            leylek.Yerlestir(kumsal, 0f);
            kamera.IsinlanmayaUy(0f);
        };
        yield return new WaitForSeconds(1.5f);
        ekran.PuanVer(null, null);
        yield return VereneGit(timmy, "yan.10.h.don");
        yield return Konus(false, (timmy, "yan.10.s5"), (null, "yan.10.s6"), (timmy, "yan.10.s7"), (null, "yan.10.s8"));
    }

    // Çocuklar kumda slalom oynar
    void SlalomKalici()
    {
        float x = yanIki.cocukOyunuX;
        if (!YanIkiYardim.KiyiZ(x, yanIki.slalomKaradanZ, out float kiyi)) return;
        var orta = new Vector3(x, 0f, kiyi + 6f);
        orta.y = YanIkiYardim.Yukseklik(orta.x, orta.z);
        for (int i = 0; i < 4; i++)
        {
            Vector3 p = Zemin(orta + Vector3.right * (2.5f + i * 5f));
            GameObject g = KaliciKoy("SamandiraKirmizi01", p, 0f);
            YanIkiYardim.KatiligiKaldir(g);
            g.transform.localScale *= 0.4f;
            YanIkiYardim.TabanaOturt(g, p.y);
        }
        string[] cocuklar = { "ParkCocuk01", "KizCocuk01" };
        for (int i = 0; i < cocuklar.Length; i++)
        {
            GameObject g = KaliciKoy(cocuklar[i], orta, 90f);
            const float hiz = 2.4f, boy = 20f;
            float yol = i * 7f;
            bool yurur = false;
            Koylu k = g.GetComponent<Koylu>();
            g.AddComponent<YanIkiBekci>().herKare = () =>
            {
                if (Time.deltaTime <= 0f) return;
                if (!yurur && k != null) { yurur = true; k.YuruyusVer(hiz); }
                yol += hiz * Time.deltaTime;
                float s = Mathf.PingPong(yol, boy);
                Vector3 p = Zemin(orta + new Vector3(s, 0f, Mathf.Sin(s * Mathf.PI / 5f) * 1.6f));
                Vector3 d = p - g.transform.position;
                g.transform.position = p;
                if (d.x * d.x + d.z * d.z > 1e-6f) g.transform.rotation = Quaternion.Euler(0f, YonBul(d), 0f);
            };
        }
    }

    // 11 · Domates Ateşkesi
    IEnumerator DomatesTanis(Canli rossi)
    {
        GameObject g = SahnedeBul("Bianchi01");
        domatesBianchisi = g != null ? g.GetComponent<Canli>() : null;
        if (domatesBianchisi != null) BianchiyiTut(yanIki.bianchiYeri, rossi, gecici);
        else domatesBianchisi = InsanKoy("Bianchi01", Zemin(yanIki.bianchiYeri), 240f, "kisi.bianchi");
        yield return Konus(false, (null, "yan.11.a1"), (rossi, "yan.11.s1"), (domatesBianchisi, "yan.11.s2"), (null, "yan.11.s3"), (rossi, "yan.11.s4"));
    }

    // Sahnedeki Bianchi verilen yerde durur; ata silinince eski yerine döner
    void BianchiyiTut(Vector3 yer, Canli rossi, Transform ata)
    {
        GameObject g = SahnedeBul("Bianchi01");
        if (g == null || !g.TryGetComponent(out Koylu k)) return;
        // Asıl hâli yalnızca ilk kez okunur (sonra yeri değişmiş olabilir)
        if (bianchiAsilDurusu == null)
        {
            bianchiAsilYeri = k.transform.position;
            bianchiAsilYonu = k.transform.rotation;
            bianchiAsilDurusu = k.durus;
            bianchiAsilEsi = k.sohbetEsi;
        }
        // Aynı anda tek yer geçerli: öncekinin tutması biter, geri alması kalır
        if (bianchiBekcisi != null) bianchiBekcisi.herKare = null;

        Vector3 p = Zemin(yer);
        float yaw = rossi != null ? YonBul(Duz(rossi.transform.position - p)) : 240f;
        bool kalici = ata == kalicilar;
        var nesne = new GameObject("BianchiYeri");
        nesne.transform.SetParent(ata, false);
        bianchiBekcisi = nesne.AddComponent<YanIkiBekci>();
        bianchiBekcisi.herKare = () =>
        {
            if (k == null) return;
            // Kalıcıda ikisi birbirine dönük tartışır
            k.sohbetEsi = kalici ? rossi : null;
            if (kalici && rossi != null) rossi.sohbetEsi = k;
            if ((k.transform.position - p).sqrMagnitude < 0.25f) return;
            k.transform.SetPositionAndRotation(p, Quaternion.Euler(0f, yaw, 0f));
            k.DurusVer("Bekleme");
        };
        bianchiBekcisi.yikilinca = () =>
        {
            if (kalici && rossi != null) rossi.sohbetEsi = null;
            if (k == null) return;
            k.transform.SetPositionAndRotation(bianchiAsilYeri, bianchiAsilYonu);
            k.DurusVer(bianchiAsilDurusu);
            k.sohbetEsi = bianchiAsilEsi;
        };
        bianchiBekcisi.herKare();
    }

    // Merkezden (leylek) geçen göreli yolun en yakın noktası
    static float ParcaUzakligi(Vector3 a, Vector3 b)
    {
        Vector3 d = b - a;
        float t = d.sqrMagnitude > 1e-6f ? Mathf.Clamp01(-Vector3.Dot(a, d) / d.sqrMagnitude) : 0f;
        return (a + d * t).magnitude;
    }

    IEnumerator DomatesOyunu(Canli rossi)
    {
        YanIkiAyari a = yanIki;
        Vector3 orta = a.pazarMerkezi;
        orta.y = Zemin(orta).y;

        const int havuz = 14;
        var toplar = new Transform[havuz];
        var hizlar = new Vector3[havuz];
        var omurler = new float[havuz];
        var savruk = new bool[havuz];
        for (int i = 0; i < havuz; i++)
        {
            toplar[i] = YanIkiYardim.Sekil(PrimitiveType.Sphere, halkaMalzemesi, new Color(0.92f, 0.16f, 0.10f), gecici);
            toplar[i].localScale = Vector3.one * 0.34f;
            toplar[i].gameObject.SetActive(false);
        }

        int gecis = 0, isabet = 0, atilan = 0, sira = 0;
        bool seritte = false, gecersiz = false;
        float girisYonu = 0f, sonrakiAtis = 0f, kizarma = 0f;
        Vector3 onceki = leylek.Merkez;
        gorevYazisi = "yan.11.ipucu";
        yaziBitis = Time.time + 20f;
        ekran.PuanVer("yan.11.h.gecis", "0 / " + a.pazarGecisi);
        while (gecis < a.pazarGecisi)
        {
            yield return null;
            float dt = Time.deltaTime;
            Vector3 p = leylek.Merkez;
            if (!Serbest || dt <= 0f) { onceki = p; continue; }
            if (Gec()) break;
            Vector3 hizi = (p - onceki) / dt;
            float u = p.x - orta.x, v = p.z - orta.z, h = p.y - orta.y;

            // Geçiş: bir uçtan girip öteki uçtan çıkmak
            bool serit = Ucuyor && Mathf.Abs(v) <= a.pazarYariEni && h <= a.pazarYuksekligi && h > -1f;
            bool icinde = serit && Mathf.Abs(u) <= a.pazarYariBoyu;
            bool yaklasiyor = Ucuyor && Mathf.Abs(u) <= a.pazarYariBoyu + 8f && Mathf.Abs(v) <= 10f && h <= 12f;
            if (!seritte && icinde && Mathf.Abs(u) > a.pazarYariBoyu - 4f) { seritte = true; girisYonu = Mathf.Sign(u); }
            else if (seritte && !icinde)
            {
                seritte = false;
                if (serit && Mathf.Sign(u) != girisYonu && !gecersiz)
                {
                    gecis++;
                    ekran.PuanVer("yan.11.h.gecis", gecis + " / " + a.pazarGecisi);
                    ekran.Buyuk(Metinler.Al("yan.11.h.tamam"), 1f);
                }
                isabet = atilan = 0;
                gecersiz = false;
            }
            if (!seritte && !yaklasiyor) { isabet = atilan = 0; gecersiz = false; }

            // Atışlar: iki yandan sırayla, leyleğin birazdan olacağı yere
            bool geliyor = Mathf.Abs(u) <= a.pazarYariBoyu || u * hizi.x < 0f;
            if (gecis < a.pazarGecisi && yaklasiyor && geliyor && Mathf.Abs(u) <= a.pazarYariBoyu + 4f && !gecersiz && atilan < a.ilkDomates + gecis && Time.time >= sonrakiAtis)
                for (int i = 0; i < havuz; i++)
                {
                    if (toplar[i].gameObject.activeSelf) continue;
                    Canli atan = (sira++ & 1) == 0 ? rossi : domatesBianchisi;
                    Vector3 el = atan != null ? atan.transform.position + Vector3.up * 1.5f : orta + new Vector3(0f, 1.5f, (sira & 1) == 0 ? 3f : -3f);
                    float sure = a.domatesUcusu;
                    Vector3 hedef = p + hizi * sure;
                    hedef.x = Mathf.Clamp(hedef.x, orta.x - a.pazarYariBoyu - 3f, orta.x + a.pazarYariBoyu + 3f);
                    hedef += Random.insideUnitSphere * 0.35f;
                    hizlar[i] = (hedef - el) / sure + Vector3.up * (0.5f * a.domatesCekimi * sure);
                    toplar[i].position = el;
                    toplar[i].gameObject.SetActive(true);
                    omurler[i] = 0f;
                    savruk[i] = false;
                    if (atan is Koylu kk) kk.Oynat("Selam");
                    SesCalar.CalYer(SesAdi.DomatesAt, el, 45f);
                    atilan++;
                    sonrakiAtis = Time.time + Mathf.Clamp(a.pazarYariBoyu * 2f / Mathf.Max(6f, hizi.magnitude) / (a.ilkDomates + gecis), 0.15f, 0.45f);
                    break;
                }

            // Uçan domatesler: yatışla savrulur, yoksa isabet
            bool yatik = giris.RollSol || giris.RollSag || Mathf.Abs(leylek.Yatis) >= a.savurmaYatisi;
            for (int i = 0; i < havuz; i++)
            {
                if (!toplar[i].gameObject.activeSelf) continue;
                Vector3 eski = toplar[i].position;
                hizlar[i].y -= a.domatesCekimi * dt;
                Vector3 yeni = eski + hizlar[i] * dt;
                toplar[i].position = yeni;
                omurler[i] += dt;
                if (yeni.y < orta.y + 0.1f) SesCalar.CalYer(SesAdi.DomatesIsabet, yeni, 35f, 0.6f);
                if (omurler[i] > 4f || yeni.y < orta.y + 0.1f) { toplar[i].gameObject.SetActive(false); continue; }
                if (savruk[i]) continue;
                float uzak = ParcaUzakligi(eski - onceki, yeni - p);
                if (yatik && uzak < a.savurmaUzakligi)
                {
                    savruk[i] = true;
                    SesCalar.Cal(SesAdi.DomatesSavur);
                    hizlar[i] = ((yeni - p).normalized + Vector3.up * 0.4f) * 10f;
                    ekran.Buyuk(Metinler.Al("yan.11.h.savurdu"), 0.5f);
                }
                else if (uzak < a.isabetUzakligi)
                {
                    toplar[i].gameObject.SetActive(false);
                    kizarma = 1f;
                    SesCalar.Cal(SesAdi.DomatesIsabet);
                    ekran.Buyuk(Metinler.Al("yan.11.h.isabetli"), 0.6f);
                    if (gecersiz || ++isabet < a.izinliIsabet) continue;
                    gecersiz = true;
                    ekran.Bildir("yan.11.h.tekrar.ust", "yan.11.h.tekrar");
                    foreach (Transform t in toplar) t.gameObject.SetActive(false);
                }
            }
            onceki = p;

            kizarma = Mathf.MoveTowards(kizarma, 0f, dt * 1.5f);
            ekran.KenarVer(kizarma);
            ekran.GostergeVer((float)isabet / a.izinliIsabet, "yan.11.h.isabet", isabet >= a.izinliIsabet - 1);
            if (!seritte) HedefGoster("yan.11.h.gir", orta + Vector3.right * (u < 0f ? -a.pazarYariBoyu : a.pazarYariBoyu), 2.5f);
            else { hedefYeri = orta; ekran.HedefVer("yan.11.h.savur", null); }
        }
        foreach (Transform t in toplar) t.gameObject.SetActive(false);
        gorevYazisi = null;
        HedefKapat();
        ekran.KenarVer(0f);
        ekran.GostergeVer(null);
        yield return new WaitForSeconds(1.5f);
        ekran.PuanVer(null, null);

        yield return VereneGit(rossi, "yan.11.h.don");
        yield return Konus(false, (domatesBianchisi, "yan.11.s5"), (rossi, "yan.11.s6"), (null, "yan.11.s7"), (rossi, "yan.11.s8"));
    }

    // İkisi aynı tezgâhta tartışır; tezgâhın yanında küçük domates kasası
    void DomatesKalici(Is pazar)
    {
        GameObject r = VerenBul(pazar);
        BianchiyiTut(yanIki.bianchiBarisYeri, r != null ? r.GetComponent<Canli>() : null, kalicilar);

        GameObject kasa = KaliciKoy("MeyveKasasi01", Zemin(yanIki.domatesKasasi), 15f);
        Bounds b = YanIkiYardim.Sinir(kasa);
        for (int i = 0; i < 7; i++)
        {
            Transform d = YanIkiYardim.Sekil(PrimitiveType.Sphere, halkaMalzemesi, new Color(0.80f, 0.12f, 0.08f), kasa.transform);
            Vector3 yan = i == 0 ? Vector3.zero : YanIkiYardim.Yon(i * 60f) * 0.17f;
            d.position = new Vector3(b.center.x, b.max.y + (i == 0 ? 0.1f : 0.02f), b.center.z) + yan;
            d.localScale = Vector3.one * 0.17f;
        }
    }

    // 12 · Gösteri Uçuşu
    IEnumerator GosteriTanis(Canli gorevli)
    {
        yield return Konus(false, (null, "yan.12.a1"), (gorevli, "yan.12.s1"), (null, "yan.12.s2"), (gorevli, "yan.12.s3"));
    }

    IEnumerator GosteriOyunu(Canli gorevli)
    {
        YanIkiAyari a = yanIki;
        Vector3 meydan = gorevli != null ? gorevli.transform.position : Zemin(a.gorevliYeri);

        // Seyirciler görevlinin çevresinde
        var seyirciler = new Koylu[a.seyirciSayisi];
        for (int i = 0; i < seyirciler.Length; i++)
        {
            float aci = 30f + i * 300f / Mathf.Max(1, seyirciler.Length - 1);
            Vector3 p = YanIkiYardim.SokakZemini(meydan + YanIkiYardim.Yon(aci) * (6f + (i % 2) * 1.5f), 2f);
            if (p.y <= 0f) p = meydan + YanIkiYardim.Yon(aci) * 4f;
            seyirciler[i] = InsanKoy("Halk0" + (13 + i % 8), p, aci + 180f, null);
        }

        int puan = 0, son = -1, tekrar = 0, carpan = 1;
        float gecen = 0f, sonHareket = -100f, sonrakiAlkis = 0f;
        // Hareketlerin takibi
        bool dalisHazir = true, donusHazir = true, frenHazir = true, alcakHazir = true, yanHazir = true;
        float sagAni = -10f, solAni = -10f, yanSure = 0f, donus = 0f, frenSure = 0f, frenHizi = 0f, alcakSure = 0f, oncekiYaw = leylek.Yaw, oncekiHiz = leylek.Hiz;
        var kemerHazir = new bool[a.kemerler.Length];
        var cesmeHazir = new bool[a.cesmeler.Length];

        void Alkisla()
        {
            foreach (Koylu k in seyirciler)
                if (k != null) k.Oynat("Selam");
        }

        void Yap(int h)
        {
            if (h == son) { tekrar++; carpan = 1; }
            else { tekrar = 0; carpan = gecen - sonHareket <= a.komboSuresi ? Mathf.Min(carpan + 1, 3) : 1; }
            int kazanc = (a.hareketPuanlari[h] >> Mathf.Min(tekrar, 10)) * carpan;
            puan += kazanc;
            SesCalar.Cal(SesAdi.Topla);
            SesCalar.CalYer(gosteriAdlari[h] == "alcak" ? SesAdi.SeyirciOoo : SesAdi.SeyirciAlkis, meydan, 260f, gecikme: 0.2f);
            son = h;
            sonHareket = gecen;
            ekran.Buyuk(carpan > 1 ? "+" + kazanc + " x" + carpan : "+" + kazanc, 1f);
            ekran.Altyazi("kisi.gorevli", "yan.12.a." + gosteriAdlari[h], 1.6f);
            ekran.PuanVer("yan.12.h.puan", puan.ToString());
            Alkisla();
        }

        void Sifirla()
        {
            puan = 0;
            son = -1;
            tekrar = 0;
            carpan = 1;
            gecen = 0f;
            sonHareket = -100f;
            sagAni = solAni = -10f;
            sonrakiAlkis = 0f;
            for (int i = 0; i < kemerHazir.Length; i++) kemerHazir[i] = true;
            for (int i = 0; i < cesmeHazir.Length; i++) cesmeHazir[i] = true;
            ekran.PuanVer("yan.12.h.puan", "0");
        }

        Sifirla();
        bool basladi = false;
        gorevYazisi = "yan.12.ipucu";
        yaziBitis = Time.time + 30f;
        while (puan < a.gosteriHedefi)
        {
            yield return null;
            if (basladi) MuzikCalar.Iste(MuzikCalar.Parca.Oyun, 1.5f);
            float dt = Time.deltaTime, yaw = leylek.Yaw, hiz = leylek.Hiz;
            float donen = Mathf.DeltaAngle(oncekiYaw, yaw);
            oncekiYaw = yaw;
            if (!Serbest || dt <= 0f) continue;
            if (Gec()) break;
            Vector3 p = leylek.transform.position;
            float uzak = Yatay(p - meydan);

            if (!basladi)
            {
                if (Ucuyor && uzak < a.gosteriAlani) basladi = true;
                else
                {
                    if (uzak < a.gosteriAlani) { hedefYeri = null; ekran.HedefVer("yan.12.h.kalk", null); }
                    else HedefGoster("yan.12.h.meydan", meydan, 3f);
                    continue;
                }
            }
            gecen += dt;
            if (uzak < a.gosteriAlani) { hedefYeri = null; ekran.HedefVer("yan.12.h.goster", null); }
            else HedefGoster("yan.12.h.meydan", meydan, 3f);
            if (gecen >= sonrakiAlkis)
            {
                sonrakiAlkis = gecen + Random.Range(0.8f, 2f);
                Koylu k = seyirciler.Length > 0 ? seyirciler[Random.Range(0, seyirciler.Length)] : null;
                if (k != null) k.Oynat("Selam");
            }

            if (leylek.AnlikDurum == LeylekHareket.Durum.Ucus && uzak < a.gosteriAlani)
            {
                // Dalış
                if (dalisHazir && leylek.Pitch < a.dalisAcisi && hiz > a.dalisHizi) { dalisHazir = false; Yap(0); }
                else if (leylek.Pitch > -10f) dalisHazir = true;

                // Kanat sallama: kısa sürede iki yana yatış
                if (leylek.Yatis >= a.gosteriYatisi) sagAni = gecen;
                if (leylek.Yatis <= -a.gosteriYatisi) solAni = gecen;
                if (gecen - sagAni < 1.2f && gecen - solAni < 1.2f) { sagAni = solAni = -10f; Yap(1); }

                // Yan uçuş: çubuğa dokunmadan yatık kalmak (Air Roll kendiliğinden döndürür)
                yanSure = Mathf.Abs(leylek.Yatis) >= a.gosteriYatisi && Mathf.Abs(donen) < 105f * dt ? yanSure + dt : 0f;
                if (yanHazir && yanSure >= a.yanUcusSuresi) { yanHazir = false; Yap(2); }
                else if (Mathf.Abs(leylek.Yatis) < 10f) yanHazir = true;

                // Keskin dönüş
                if (Mathf.Abs(donen) >= 112f * dt) donus = donus * donen >= 0f ? donus + donen : donen;
                else { donus = 0f; if (Mathf.Abs(donen) < 40f * dt) donusHazir = true; }
                if (donusHazir && Mathf.Abs(donus) >= 90f) { donusHazir = false; donus = 0f; Yap(3); }

                // Fren: hızlıyken basıp tutmak
                if (leylek.Frenliyor)
                {
                    if (frenSure == 0f) frenHizi = oncekiHiz;
                    frenSure += dt;
                    if (frenHazir && frenSure >= 0.6f && frenHizi >= 13f) { frenHazir = false; Yap(4); }
                }
                else { frenSure = 0f; frenHazir = true; }

                // Alçak geçiş
                alcakSure = leylek.YerUstu < a.alcakYukseklik && hiz > a.alcakHiz ? alcakSure + dt : 0f;
                if (alcakHazir && alcakSure >= 0.3f) { alcakHazir = false; Yap(5); }
                else if (leylek.YerUstu > a.alcakYukseklik + 3f) alcakHazir = true;

                // Kemer altı ve çeşme dibi
                for (int i = 0; i < kemerHazir.Length; i++)
                {
                    float d = Yatay(p - a.kemerler[i]), y = p.y - a.kemerler[i].y;
                    if (kemerHazir[i] && d < 4f && y > -1f && y < 6f) { kemerHazir[i] = false; Yap(6); }
                    else if (d > 12f) kemerHazir[i] = true;
                }
                for (int i = 0; i < cesmeHazir.Length; i++)
                {
                    float d = Yatay(p - a.cesmeler[i]), y = p.y - a.cesmeler[i].y;
                    if (cesmeHazir[i] && d < 6f && y > -1f && y < 6f) { cesmeHazir[i] = false; Yap(7); }
                    else if (d > 14f) cesmeHazir[i] = true;
                }
            }
            oncekiHiz = hiz;

            float kalan = a.gosteriSuresi - gecen;
            ekran.SureVer(Mathf.Max(0f, kalan), kalan < 10f);
            ekran.GostergeVer((float)puan / a.gosteriHedefi, "yan.12.h.gosterge");
            if (kalan > 0f || puan >= a.gosteriHedefi) continue;

            // Dolmadı: hemen yeniden
            ekran.Bildir("yan.12.h.doldu.ust", "yan.12.h.doldu");
            Sifirla();
        }
        gorevYazisi = null;
        HedefKapat();
        ekran.SureVer(null);
        ekran.GostergeVer(1f, "yan.12.h.gosterge");
        ekran.Buyuk(Metinler.Al("yan.12.h.bravo"), 2f);
        Alkisla();
        SesCalar.Cal(SesAdi.SeyirciAlkis);
        yield return new WaitForSeconds(2.5f);
        ekran.GostergeVer(null);
        ekran.PuanVer(null, null);

        yield return VereneGit(gorevli, "yan.12.h.don");
        yield return Konus(false, (gorevli, "yan.12.s4"), (null, "yan.12.s5"), (gorevli, "yan.12.s6"));
    }

    // Şenlik süsleri meydanda kalır
    void GosteriKalici()
    {
        Vector3 meydan = YanIkiYardim.SokakZemini(yanIki.gorevliYeri, 5f);
        string[] balonlar = { "BalonKirmizi01", "BalonMavi01", "BalonSari01" };
        for (int i = 0; i < 6; i++)
        {
            Vector3 p = YanIkiYardim.SokakZemini(meydan + YanIkiYardim.Yon(120f + i * 45f) * 9f, 2f);
            if (p.y <= 0f) continue;
            GameObject g = KaliciKoy(i % 2 == 0 ? "BayrakDirek01" : balonlar[i / 2], p, 120f + i * 45f);
            YanIkiYardim.KatiligiKaldir(g);
            YanIkiYardim.TabanaOturt(g, i % 2 == 0 ? p.y : p.y + 2.2f);
        }
    }
}

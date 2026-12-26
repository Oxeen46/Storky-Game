using System.Collections;
using UnityEngine;

// Hikâyenin akışı (docs/HIKAYE.md, docs/ANLATIM.md). Şimdilik açılış ve Görev 1 "Day One":
// siyah ekran ve açılış sayfaları → evden çık → fabrikaya uç, kapının önüne kon → Omar'la konuş → Janice'in turu (çizgi roman) →
// ofiste Simoné → Cargo Yard'a uç. Adım kayıt yuvasında tutulur; yarıda bırakılan konuşma Omar'dan yeniden başlar.
// Görevlerden önceki kayıtlar ve ölçüm turu görevsizdir (Adim.Yok).
[RequireComponent(typeof(Diyalog), typeof(GorevEkrani))]
public class GorevYonetici : MonoBehaviour
{
    public enum Adim { Yok = 0, Acilis = 10, Fabrika = 11, Avlu = 12, Gorev1Bitti = 20 }
    // Bir kez gösterilen ipuçları; sıra kayıttaki bittir
    enum Ipucu { Yuru, Kalk, Suzul, Hizlan, Kon }

    // Bağlantılar
    [SerializeField] CizgiRoman cizgiRoman;
    [SerializeField] CizgiRomanVerisi acilis, janiceTuru;
    [SerializeField] KonmaIsareti konmaIsareti;

    // Yerler (dünya; zemine ışınla oturtulur)
    [Header("Yerler")]
    [Tooltip("Fabrikanın önündeki konma yeri.")]
    [SerializeField] Vector3 fabrikaOnu = new Vector3(-2620f, 8.2f, 362f);
    [Tooltip("Cargo Yard'daki konma yeri.")]
    [SerializeField] Vector3 avlu = new Vector3(-2478f, 8.4f, 250f);

    // İç mekândaki yerler (iç sahnenin kendi ölçüsü; w: yön)
    [Header("İç mekân (w: yön)")]
    [SerializeField] Vector4 evBaslangic = new Vector4(-0.3f, 0f, -0.2f, 4f);
    [SerializeField] Vector4 storkyOfiste = new Vector4(18.2f, 2.8f, -10.5f, 90f);
    [SerializeField] Vector4 janiceOfiste = new Vector4(18.1f, 2.8f, -9.2f, 115f);

    const string evSahnesi = "StorkyEviIc", fabrikaSahnesi = "FabrikaIc";
    const float yuruIpucuYolu = 2.5f, suzulmeSuresi = 9f, hizIpucuSuresi = 8f, konmaIpucuUzakligi = 220f, selamUzakligi = 6f;

    // Durum
    public static GorevYonetici Aktif { get; private set; }
    // Denemeler açılışı atlayabilir (Kaynak/Oyna.sh)
    public static bool AcilisKapali;
    public Adim Simdi { get; private set; }

    GorevEkrani ekran;
    Diyalog diyalog;
    LeylekHareket leylek;
    LeylekGiris giris;
    LeylekModel model;
    LeylekKamera kamera;
    LeylekNpc omar, janice, simone;
    int ipuclari;
    float ucusSuresi, yurunenYol, hizIpucuGecen;
    Vector3 oncekiYer;
    bool fabrikayaKondu, selamVerdi;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla()
    {
        Aktif = null;
        AcilisKapali = false;
    }

    void Awake()
    {
        Aktif = this;
        ekran = GetComponent<GorevEkrani>();
        diyalog = GetComponent<Diyalog>();
        leylek = FindAnyObjectByType<LeylekHareket>();
        kamera = FindAnyObjectByType<LeylekKamera>();
        giris = leylek.GetComponent<LeylekGiris>();
        model = leylek.GetComponent<LeylekModel>();
    }

    void OnEnable() => IcMekanGecisi.Girildi += IceriGirildi;
    void OnDisable() => IcMekanGecisi.Girildi -= IceriGirildi;

    // Ana menü bir yuvayı açtı; dünya ve leylek yerinde, menü daha kapanmadı
    public void YuvaAcildi(bool yeni)
    {
        StopAllCoroutines();
        diyalog.Kapat();
        ekran.IpucuVer(null);
        ucusSuresi = yurunenYol = hizIpucuGecen = 0f;
        fabrikayaKondu = false;
        oncekiYer = leylek.transform.position;
        if (yeni) OyunKaydi.GorevVer((int)(AcilisKapali ? Adim.Yok : Adim.Acilis));
        ipuclari = OyunKaydi.Ipuclari;
        Simdi = (Adim)OyunKaydi.Gorev;
        model.sapka = Simdi >= Adim.Avlu;
        konmaIsareti.Gizle();
        // Açılışı bitirmeden çıkan yeniden izler
        if (Simdi == Adim.Acilis) StartCoroutine(AcilisiOynat());
    }

    void AdimaGec(Adim yeni)
    {
        Simdi = yeni;
        OyunKaydi.GorevVer((int)yeni);
    }

    // Açılış: siyah ekranın arkasında Storky evine konur
    IEnumerator AcilisiOynat()
    {
        cizgiRoman.Oynat(acilis, () =>
        {
            AdimaGec(Adim.Fabrika);
            ekran.Bildir("gorev.1.ust", "gorev.1.ad");
        });
        while (AnaMenu.Acik || !IcMekanGecisi.GecisHazir) yield return null;
        IcMekanGecisi.Aktif.KapidanGec(Kapi(evSahnesi));
        while (IcMekanGecisi.Mesgul) yield return null;
        IceKoy(evBaslangic);
        oncekiYer = leylek.transform.position;
    }

    // Fabrikaya girilince (ekran daha siyah): Janice yok, Omar kapıya dönük bekler
    void IceriGirildi(string sahne)
    {
        if (sahne != fabrikaSahnesi || Simdi != Adim.Fabrika) return;
        foreach (LeylekNpc k in FindObjectsByType<LeylekNpc>(FindObjectsSortMode.None))
        {
            if (k.name.StartsWith("Omar")) omar = k;
            else if (k.name.StartsWith("Janice")) janice = k;
            else if (k.name.StartsWith("Simone")) simone = k;
        }
        if (omar == null || janice == null || simone == null)
        {
            Debug.LogError("GorevYonetici: fabrikada Omar, Janice ya da Simone yok.", this);
            return;
        }
        selamVerdi = false;
        janice.gameObject.SetActive(false);
        omar.sohbetEsi = janice.sohbetEsi = null;
        omar.TavirDegistir(LeylekNpc.Tavir.Bekleme);
        Vector3 yon = leylek.transform.position - omar.transform.position;
        omar.transform.rotation = Quaternion.Euler(0f, Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg, 0f);
        omar.gameObject.AddComponent<KonusmaNoktasi>().konus = OmarlaKonus;
    }

    // Görev 1 konuşmaları
    void OmarlaKonus()
    {
        diyalog.Baslat(new[]
        {
            new Diyalog.Satir(omar, null, "kisi.omar", "m1.omar.1"),
            new Diyalog.Satir(null, omar, "kisi.storky", "m1.storky.1"),
            new Diyalog.Satir(omar, null, "kisi.omar", "m1.omar.2"),
            new Diyalog.Satir(omar, null, "kisi.omar", "m1.omar.3", IcCekim(new Vector3(18.9f, 4.35f, -5.0f), new Vector3(20.75f, 3.75f, -10.4f), 30f)),
        }, () => cizgiRoman.Oynat(janiceTuru, SimoneyleKonus, OfiseKoy), true);
    }

    // Çizgi romanın son sayfası kurulurken: herkes ofiste, Storky'nin şapkası başında
    void OfiseKoy()
    {
        if (omar.TryGetComponent(out KonusmaNoktasi n)) Destroy(n);
        model.sapka = true;
        janice.gameObject.SetActive(true);
        janice.transform.SetPositionAndRotation(IcMekanGecisi.IcNokta(janiceOfiste), Quaternion.Euler(0f, janiceOfiste.w, 0f));
        janice.TavirDegistir(LeylekNpc.Tavir.Bekleme);
        IceKoy(storkyOfiste);
        Vector3 bas = IcMekanGecisi.IcNokta(storkyOfiste);
        kamera.SahneyeGec(bas + new Vector3(-1.5f, 1.45f, 1.0f), bas + new Vector3(1.6f, 0.75f, 0f), 46f, true);
    }

    void SimoneyleKonus()
    {
        diyalog.Baslat(new[]
        {
            new Diyalog.Satir(janice, simone, "kisi.janice", "m1.janice.1", IcCekim(new Vector3(19.75f, 4.2f, -10.95f), new Vector3(18.2f, 3.5f, -9.35f), 42f)),
            new Diyalog.Satir(simone, janice, "kisi.simone", "m1.simone.1"),
            new Diyalog.Satir(null, simone, "kisi.storky", "m1.storky.2", IcCekim(new Vector3(19.7f, 4.1f, -10.0f), new Vector3(18.2f, 3.5f, -10.5f), 42f)),
            new Diyalog.Satir(simone, null, "kisi.simone", "m1.simone.2"),
            new Diyalog.Satir(simone, null, "kisi.simone", "m1.simone.3"),
            new Diyalog.Satir(simone, null, "kisi.simone", "m1.simone.4"),
        }, () => AdimaGec(Adim.Avlu));
    }

    // Akış
    void Update()
    {
        if (AnaMenu.Acik || CizgiRoman.Acik || Diyalog.Acik || IcMekanGecisi.Mesgul || Time.timeScale <= 0f) return;
        if (Simdi != Adim.Fabrika && Simdi != Adim.Avlu)
        {
            ekran.HedefVer(null, null);
            ekran.IpucuVer(null);
            konmaIsareti.Gizle();
            return;
        }
        HedefGuncelle();
        IpucuGuncelle(Time.deltaTime);
    }

    void HedefGuncelle()
    {
        bool fabrikada = Simdi == Adim.Fabrika, yerde = leylek.AnlikDurum == LeylekHareket.Durum.Yerde;
        if (IcMekanGecisi.Iceride)
        {
            konmaIsareti.Gizle();
            if (fabrikada && IcMekanGecisi.SahneAdi == fabrikaSahnesi && omar != null)
            {
                ekran.HedefVer("gorev.1.omar", omar.transform.position + Vector3.up * 1.6f);
                if (!selamVerdi && Vector3.Distance(leylek.transform.position, omar.transform.position) < selamUzakligi)
                {
                    selamVerdi = true;
                    omar.Oynat("Selam");
                }
                return;
            }
            KapiGecisi cikis = CikisKapisi();
            ekran.HedefVer(fabrikada ? "gorev.1.evdenCik" : "gorev.1.fabrikadanCik", cikis != null ? cikis.SimgeKonumu : (Vector3?)null);
            return;
        }

        Vector3 yer = fabrikada ? fabrikaOnu : avlu;
        bool kondu = yerde && Yatay(leylek.transform.position - yer) < konmaIsareti.yaricap;
        if (fabrikada)
        {
            if (kondu && !fabrikayaKondu)
            {
                fabrikayaKondu = true;
                konmaIsareti.Parla();
            }
            KapiGecisi kapi = Kapi(fabrikaSahnesi);
            // Kapının yanına başka yerden konan da kapıya yönlendirilir; uzaklaşınca konma yeri yeniden belirir
            float kapiyaUzak = Vector3.Distance(leylek.transform.position, kapi.transform.position);
            if (yerde && kapiyaUzak < 25f) fabrikayaKondu = true;
            else if (kapiyaUzak > 60f) fabrikayaKondu = false;
            if (!fabrikayaKondu) konmaIsareti.Goster(yer);
            else konmaIsareti.Gizle();
            ekran.HedefVer(fabrikayaKondu ? "gorev.1.gir" : "gorev.1.fabrika", fabrikayaKondu ? kapi.SimgeKonumu : yer + Vector3.up * 2f);
            return;
        }
        if (kondu)
        {
            konmaIsareti.Parla();
            AdimaGec(Adim.Gorev1Bitti);
            ekran.Bildir("gorev.bitti", "gorev.1.ad");
            return;
        }
        konmaIsareti.Goster(yer);
        ekran.HedefVer("gorev.1.avlu", yer + Vector3.up * 2f);
    }

    // İpuçları: her biri yeri gelince bir kez; oyuncu hareketi yapınca kapanır
    void IpucuGuncelle(float dt)
    {
        LeylekHareket.Durum d = leylek.AnlikDurum;
        bool ucuyor = d == LeylekHareket.Durum.Ucus || d == LeylekHareket.Durum.Kalkis, yerde = d == LeylekHareket.Durum.Yerde;
        Vector3 yer = leylek.transform.position;
        float adim = Yatay(yer - oncekiYer);
        if (yerde && adim < 2f) yurunenYol += adim;
        oncekiYer = yer;
        ucusSuresi = ucuyor ? ucusSuresi + dt : 0f;

        if (yurunenYol > yuruIpucuYolu) Bitti(Ipucu.Yuru);
        if (ucuyor) Bitti(Ipucu.Kalk);
        if (ucusSuresi > suzulmeSuresi) Bitti(Ipucu.Suzul);
        if (Goster(Ipucu.Hizlan) && ucusSuresi > suzulmeSuresi && ((hizIpucuGecen += dt) > hizIpucuSuresi)) Bitti(Ipucu.Hizlan);

        float hedefe = Yatay(yer - (Simdi == Adim.Fabrika ? fabrikaOnu : avlu));
        bool yaklasti = ucuyor && hedefe < konmaIpucuUzakligi;
        if (yerde && hedefe < konmaIpucuUzakligi && Goster(Ipucu.Kon) && !Goster(Ipucu.Kalk)) Bitti(Ipucu.Kon);

        ekran.IpucuVer(Goster(Ipucu.Yuru) && yerde ? "ipucu.yuru"
            : IcMekanGecisi.Iceride ? null
            : Goster(Ipucu.Kalk) && !ucuyor ? "ipucu.kalk"
            : yaklasti && Goster(Ipucu.Kon) ? "ipucu.kon"
            : ucuyor && Goster(Ipucu.Suzul) ? "ipucu.suzul"
            : ucuyor && Goster(Ipucu.Hizlan) ? "ipucu.hizlan" : null);
    }

    bool Goster(Ipucu i) => (ipuclari & 1 << (int)i) == 0;

    void Bitti(Ipucu i)
    {
        if (!Goster(i)) return;
        ipuclari |= 1 << (int)i;
        OyunKaydi.IpucuVer(ipuclari);
    }

    // Harita
    public static bool HaritaHedefi(out Vector3 yer)
    {
        yer = default;
        if (Aktif == null || Aktif.Simdi != Adim.Fabrika && Aktif.Simdi != Adim.Avlu) return false;
        yer = Aktif.Simdi == Adim.Fabrika ? Aktif.fabrikaOnu : Aktif.avlu;
        return true;
    }

    // Yardımcılar
    static float Yatay(Vector3 v) => new Vector2(v.x, v.z).magnitude;

    static KapiGecisi Kapi(string icSahne)
    {
        foreach (KapiGecisi k in FindObjectsByType<KapiGecisi>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (k.icSahne == icSahne) return k;
        return null;
    }

    static KapiGecisi CikisKapisi()
    {
        foreach (EtkilesimNoktasi n in EtkilesimNoktasi.Acik)
            if (n is KapiGecisi k && k.Cikis) return k;
        return null;
    }

    // Ofiste masa ve lamba omuz kamerasını kapatır; çekimler iç sahnenin ölçüsüyle elle verilir
    static Diyalog.Cekim IcCekim(Vector3 yer, Vector3 hedef, float gorus) => new Diyalog.Cekim(IcMekanGecisi.IcNokta(yer), IcMekanGecisi.IcNokta(hedef), gorus);

    void IceKoy(Vector4 yer)
    {
        Physics.SyncTransforms();
        leylek.Yerlestir(IcMekanGecisi.IcNokta(yer), yer.w);
        kamera.IsinlanmayaUy(yer.w);
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(fabrikaOnu, 6f);
        Gizmos.DrawWireSphere(avlu, 6f);
    }
#endif
}

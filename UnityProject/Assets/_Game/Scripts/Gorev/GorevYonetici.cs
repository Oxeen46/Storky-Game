using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Hikâyenin akışı (docs/HIKAYE.md, docs/ANLATIM.md; nasıl çalıştığı docs/TEKNIK.md "Görev sistemi").
// Bu dosya çekirdektir: kayıt, akışın sırası ve görevlerin kullandığı yapı taşları (konuş, konul, kundak al, teslim et, sayfa göster...).
// Görevlerin kendisi GorevYonetici.Gorevler1.cs (açılış, M1-M3), .Gorevler2.cs (M4-M7) ve .Gorevler3.cs (M8, M9, final), panodaki teslimatlar .Pano.cs içindedir.
// Kayıtta tek sayı durur: 10-12 Görev 1'in adımları, n0 "Görev n-1 bitti", n1 "Görev n sürüyor". Yarım kalan görev baştan başlar.
// Görevlerden önceki kayıtlar ve ölçüm turu görevsizdir (0).
[RequireComponent(typeof(Diyalog), typeof(GorevEkrani))]
public partial class GorevYonetici : MonoBehaviour
{
    // Adımlar
    const int yok = 0, acilisAdimi = 10, fabrikaAdimi = 11, avluAdimi = 12, hikayeBitti = 100;
    // Bir kez gösterilen ipuçları; sıra kayıttaki bittir
    enum Ipucu { Yuru, Kalk, Suzul, Hizlan, Kon, Kundak, Termik, Adacik, Dalga }

    // Bağlantılar (Kaynak/CizgiRoman/BolumKur.cs doldurur)
    [SerializeField] CizgiRoman cizgiRoman;
    [SerializeField] CizgiRomanVerisi[] bolumler = { };
    [SerializeField] KonmaIsareti konmaIsareti;
    [SerializeField] DalgaTehlikesi dalga;
    [Tooltip("Görevlerin sahneye koyduğu karakter ve eşyalar.")]
    [SerializeField] GameObject[] kaliplar = { };
    [SerializeField] Material huzmeMalzemesi, halkaMalzemesi;
    [Tooltip("Adlı yerler: çocuk nesnelerin yeri ve yönü. Sahnede oynatılabilir.")]
    [SerializeField] Transform yerler;

    // İç mekândaki yerler (iç sahnenin kendi ölçüsü; w: yön)
    [Header("İç mekân (w: yön)")]
    [SerializeField] Vector4 evBaslangic = new Vector4(-0.3f, 0f, -0.2f, 4f);
    [SerializeField] Vector4 storkyOfiste = new Vector4(18.2f, 2.8f, -10.5f, 90f);
    [SerializeField] Vector4 janiceOfiste = new Vector4(18.1f, 2.8f, -9.2f, 115f);

    [Tooltip("Son sürümde kapatılır: F8 (gamepad: sağ çubuğa bas) sıradaki göreve geçer.")]
    [SerializeField] bool testSurumu = true;

    const string evSahnesi = "StorkyEviIc", fabrikaSahnesi = "FabrikaIc";

    // Durum
    public static GorevYonetici Aktif { get; private set; }
    // Denemeler açılışı atlayabilir (Kaynak/Oyna.sh)
    public static bool AcilisKapali;
    public int Simdi { get; private set; }

    GorevEkrani ekran;
    Diyalog diyalog;
    LeylekHareket leylek;
    LeylekGiris giris;
    LeylekModel model;
    LeylekStamina stamina;
    LeylekEtkilesim etkilesim;
    LeylekKamera kamera;
    Transform gecici;               // görevin sahneye koydukları; adım değişince silinir
    Vector3? hedefYeri;             // haritadaki hedef
    Vector3 ucusAyari;              // hizTavani, itmeTavani, itmeIvmesi (Fizzberry'den önceki)
    readonly List<GameObject> gizlenenler = new List<GameObject>();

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
        stamina = leylek.GetComponent<LeylekStamina>();
        etkilesim = leylek.GetComponent<LeylekEtkilesim>();
        ucusAyari = new Vector3(leylek.hizTavani, leylek.itmeTavani, leylek.itmeIvmesi);
    }

    void OnEnable() => IcMekanGecisi.Girildi += IceriGirildi;
    void OnDisable() => IcMekanGecisi.Girildi -= IceriGirildi;

    // Ana menü bir yuvayı açtı; dünya ve leylek yerinde, menü daha kapanmadı
    public void YuvaAcildi(bool yeni)
    {
        if (yeni) OyunKaydi.GorevVer(AcilisKapali ? yok : acilisAdimi);
        ipuclari = OyunKaydi.Ipuclari;
        int adim = OyunKaydi.Gorev;
        // Yarım kalan görev baştan başlar: Storky avluda, gündüz
        bool yarim = adim > 20 && adim % 10 != 0;
        Baslat(yarim ? adim / 10 * 10 : adim, yarim);
    }

    void Baslat(int adim, bool avluya)
    {
        StopAllCoroutines();
        Temizle();
        Simdi = adim;
        model.sapka = Simdi >= avluAdimi;
        model.altinTuy = Simdi >= hikayeBitti;
        yurunenYol = ucusSuresi = hizIpucuGecen = 0f;
        oncekiYer = leylek.transform.position;
        if (avluya) StorkyKoy("AvluKonma");
        if (Simdi != yok) StartCoroutine(Hikaye());
    }

    // Görevden kalan her şey: karakter, kundak, gece, hız, yazılar
    void Temizle()
    {
        diyalog.Kapat();
        ekran.Temizle();
        konmaIsareti.Gizle();
        dalga.Sifirla();
        GeciciSil();
        gorevYazisi = null;
        hedefYeri = null;
        teslimKalibi = "BantKundagi01";
        donusIpucu = panoda = false;
        model.kundak = model.donakaldi = false;
        Fizzberry(false);
        kamera.SahnedenCik(true);
        giris.etkin = true;
        if (!IcMekanGecisi.Iceride) GunSaati.Gec(GunSaati.Vakit.Gunduz);
    }

    void GeciciSil()
    {
        if (gecici != null) Destroy(gecici.gameObject);
        gecici = new GameObject("Gecici").transform;
        gecici.SetParent(transform, false);
        foreach (GameObject g in gizlenenler) if (g != null) g.SetActive(true);
        gizlenenler.Clear();
    }

    void AdimaGec(int yeni)
    {
        Simdi = yeni;
        OyunKaydi.GorevVer(yeni);
    }

    // Hikâyenin sırası
    IEnumerator Hikaye()
    {
        if (Simdi == acilisAdimi) yield return Acilis();
        while (AnaMenu.Acik) yield return null;
        if (Simdi == fabrikaAdimi) yield return Gorev1Fabrika();
        if (Simdi == avluAdimi) yield return Gorev1Avlu();
        while (Simdi < hikayeBitti)
        {
            int no = Simdi / 10;
            yield return no switch
            {
                2 => Gorev2(), 3 => Gorev3(), 4 => Gorev4(), 5 => Gorev5(), 6 => Gorev6(), 7 => Gorev7(), 8 => Gorev8(), _ => Gorev9(),
            };
        }
    }

    // Görevin oynanan kısmı başladı ya da bitti: ekranda adı, kayıtta adımı
    void Basladi(int no)
    {
        AdimaGec(no * 10 + 1);
        ekran.Bildir("gorev." + no + ".ust", "gorev." + no + ".ad");
    }

    void Tamamlandi(int no)
    {
        AdimaGec(no * 10 + 10);
        ekran.Bildir("gorev.bitti", "gorev." + no + ".ad");
    }

    // Test: sıradaki görevin başı
    void Update()
    {
        PanoGuncelle();
        if (!Serbest) return;
        var k = UnityEngine.InputSystem.Keyboard.current;
        if (testSurumu && Simdi != yok && Simdi < hikayeBitti && k != null && k.f8Key.wasPressedThisFrame)
        {
            if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
            int yeni = Simdi < 20 ? 20 : (Simdi / 10 + 1) * 10;
            OyunKaydi.GorevVer(yeni);
            Baslat(yeni, true);
            return;
        }
        IpucuGuncelle(Time.deltaTime);
    }

    // Yapı taşları

    // Oyuncu oyunda: menü, sayfa, konuşma, kapı geçişi yok
    static bool Serbest => !AnaMenu.Acik && !CizgiRoman.Acik && !Diyalog.Acik && !IcMekanGecisi.Mesgul && Time.timeScale > 0f;
    bool Yerde => leylek.AnlikDurum == LeylekHareket.Durum.Yerde;

    Transform Yer(string ad)
    {
        Transform t = yerler != null ? yerler.Find(ad) : null;
        if (t != null) return t;
        Debug.LogError("GorevYonetici: 'Gorev/Yerler' altında yer yok: " + ad, this);
        return transform;
    }

    void StorkyKoy(string yer)
    {
        Transform t = Yer(yer);
        Physics.SyncTransforms();
        leylek.Yerlestir(t.position, t.eulerAngles.y);
        kamera.SahnedenCik(true);
        kamera.IsinlanmayaUy(t.eulerAngles.y);
        oncekiYer = t.position;
    }

    GameObject Koy(string kalip, Vector3 konum, float yaw)
    {
        foreach (GameObject k in kaliplar)
            if (k != null && k.name == kalip) { GameObject g = Instantiate(k, konum, Quaternion.Euler(0f, yaw, 0f), gecici); g.name = kalip; return g; }
        Debug.LogError("GorevYonetici: kalıp bağlı değil: " + kalip, this);
        return new GameObject(kalip);
    }

    // Karakteri adlı yere koyar; zemine oturur
    LeylekNpc Kisi(string kalip, string yer)
    {
        Transform t = Yer(yer);
        return Koy(kalip, t.position, t.eulerAngles.y).GetComponent<LeylekNpc>();
    }

    // Sahnedeki bir şeyi görev bitene kadar gizler
    void Sakla(GameObject g)
    {
        if (g == null || !g.activeSelf) return;
        g.SetActive(false);
        gizlenenler.Add(g);
    }

    // Hedef yazısı, nokta ve haritadaki yer; içerideyken önce kapı gösterilir. Halka yalnızca içine konulacak yerdedir
    bool HedefGoster(string yazi, Vector3 yer, float yukseklik = 2f, float halka = 0f, params object[] degerler)
    {
        hedefYeri = yer;
        if (IcMekanGecisi.Iceride)
        {
            konmaIsareti.Gizle();
            KapiGecisi c = CikisKapisi();
            ekran.HedefVer(IcMekanGecisi.SahneAdi == fabrikaSahnesi ? "gorev.fabrikadanCik" : "gorev.evdenCik", c != null ? c.SimgeKonumu : (Vector3?)null);
            return false;
        }
        ekran.HedefVer(yazi, yer + Vector3.up * yukseklik, degerler);
        if (halka > 0f) konmaIsareti.Goster(yer, halka); else konmaIsareti.Gizle();
        return true;
    }

    void HedefKapat()
    {
        hedefYeri = null;
        ekran.HedefVer(null, null);
        konmaIsareti.Gizle();
    }

    // Halkanın içine konmasını bekler
    IEnumerator Konul(Vector3 yer, string yazi, float halka = 6f, Func<bool> birak = null, params object[] degerler)
    {
        while (birak == null || !birak())
        {
            if (Serbest && HedefGoster(yazi, yer, 2f, halka, degerler) && Yerde && Yatay(leylek.transform.position - yer) < halka && Mathf.Abs(leylek.transform.position.y - yer.y) < 3f)
            {
                konmaIsareti.Parla();
                break;
            }
            yield return null;
        }
        hedefYeri = null;
        ekran.HedefVer(null, null);
    }

    // Karakterin yanına gidip konuşmasını bekler; karakter yaklaşan Storky'ye döner
    IEnumerator KonusmayaGit(Canli kim, string yazi, Func<bool> iceride = null)
    {
        bool basildi = false, selam = false;
        var nokta = kim.gameObject.AddComponent<KonusmaNoktasi>();
        nokta.konus = () => basildi = true;
        if (kim is LeylekNpc n) { n.sohbetEsi = null; n.TavirDegistir(LeylekNpc.Tavir.Bekleme); }
        while (!basildi)
        {
            if (kim == null) yield break;
            if (Serbest)
            {
                if (iceride != null && iceride()) { hedefYeri = null; konmaIsareti.Gizle(); ekran.HedefVer(yazi, kim.transform.position + Vector3.up * 1.6f); }
                else HedefGoster(yazi, kim.transform.position, 1.7f);
                Vector3 d = leylek.transform.position - kim.transform.position;
                if (d.magnitude < 9f)
                {
                    kim.transform.rotation = Quaternion.RotateTowards(kim.transform.rotation, Quaternion.Euler(0f, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 0f), 200f * Time.deltaTime);
                    if (!selam && d.magnitude < 6f && Yerde) { selam = true; if (kim is LeylekNpc l) l.Oynat("Selam"); else if (kim is Koylu k) k.Oynat("Selam"); }
                }
            }
            yield return null;
        }
        Destroy(nokta);
        HedefKapat();
    }

    // Konuşma: satırlar "kim, metin"; kim null ise Storky, karşısındaki en yakın öteki konuşandır
    IEnumerator Konus(bool sahnedeKal, params (Canli kim, string metin)[] satirlar)
    {
        var liste = new Diyalog.Satir[satirlar.Length];
        for (int i = 0; i < liste.Length; i++)
        {
            Canli kim = satirlar[i].kim, kime = null;
            if (kim == null)
                for (int u = 1; u < liste.Length && kime == null; u++)
                {
                    if (i - u >= 0) kime = satirlar[i - u].kim;
                    if (kime == null && i + u < liste.Length) kime = satirlar[i + u].kim;
                }
            liste[i] = new Diyalog.Satir(kim, kime, KisiAdi(kim), satirlar[i].metin);
        }
        yield return Konus(sahnedeKal, liste);
    }

    IEnumerator Konus(bool sahnedeKal, Diyalog.Satir[] satirlar)
    {
        HedefKapat();
        bool bitti = false;
        diyalog.Baslat(satirlar, () => bitti = true, sahnedeKal);
        while (!bitti) yield return null;
    }

    static string KisiAdi(Canli kim)
    {
        if (kim == null) return "kisi.storky";
        string ad = kim.name.ToLowerInvariant();
        foreach (string k in new[] { "omar", "janice", "simone", "pip", "mufettis" }) if (ad.StartsWith(k)) return "kisi." + k;
        return ad.StartsWith("hamak") ? "kisi.baba" : "kisi.rakip";
    }

    // Çizgi roman bölümü. sonSayfada: sayfaların arkasında sahne değişir. siyahaBiter: bitince ekran siyah kalır (sabah gelir)
    IEnumerator Sayfalar(string bolum, Action sonSayfada = null, bool siyahaBiter = false)
    {
        HedefKapat();
        CizgiRomanVerisi veri = Array.Find(bolumler, b => b != null && b.name == bolum);
        if (veri == null || veri.sayfalar.Length == 0)
        {
            Debug.LogWarning("GorevYonetici: çizgi roman bölümü yok: " + bolum, this);
            yield return ekran.PerdeKay(true, 0.4f);
            sonSayfada?.Invoke();
            giris.etkin = true;
            if (!siyahaBiter) yield return ekran.PerdeKay(false, 0.6f);
            yield break;
        }
        bool bitti = false;
        giris.etkin = true;     // konuşma ya da çekimden gelince kapalıdır; sayfalar kapanınca bulduğu hâli geri verir
        cizgiRoman.Oynat(veri, () =>
        {
            bitti = true;
            if (siyahaBiter) ekran.PerdeHemen(true);
        }, () =>
        {
            kamera.SahnedenCik(true);
            sonSayfada?.Invoke();
        });
        while (!bitti) yield return null;
    }

    // Siyah ekranın arkasında iş yapar; yazı verilirse ekranda biraz durur
    IEnumerator Kararma(Action ortada, string ust = null, string alt = null, float bekle = 1.6f)
    {
        HedefKapat();
        giris.etkin = false;
        ekran.PerdeYazisi(ust, alt);
        yield return ekran.PerdeKay(true, 0.35f);
        ortada?.Invoke();
        if (ust != null || alt != null) yield return new WaitForSecondsRealtime(bekle);
        for (int i = 0; i < 3; i++) yield return null;
        giris.etkin = true;
        yield return ekran.PerdeKay(false, 0.45f);
        ekran.PerdeYazisi(null, null);
    }

    // Yerdeki kundağı alana kadar bekler
    IEnumerator KundakAl(Kundak k, string yazi, params object[] degerler)
    {
        while (!k.Alindi)
        {
            if (Serbest) HedefGoster(yazi, k.transform.position, 0.9f, 0f, degerler);
            yield return null;
        }
        IpucuBitti(Ipucu.Kundak);
        HedefKapat();
        Destroy(k.gameObject);
    }

    Kundak KundakKoy(string yer, string kalip = "BantKundagi01") => KundakKoy(Yer(yer).position, Yer(yer).eulerAngles.y, kalip);
    Kundak KundakKoy(Vector3 konum, float yaw, string kalip = "BantKundagi01") 
    {
        GeceLambasi(konum + Quaternion.Euler(0f, yaw, 0f) * new Vector3(0.8f, 2.2f, 0.9f), 1.6f);
        return Koy(kalip, konum, yaw).AddComponent<Kundak>();
    }

    // Gece alınacak kundak ve teslimat kapısı sıcak bir ışıkla seçilir
    void GeceLambasi(Vector3 yer, float guc)
    {
        if (GunSaati.Simdi != GunSaati.Vakit.Gece) return;
        var l = new GameObject("GeceLambasi").AddComponent<GeceLambasi>();
        l.transform.SetParent(gecici, false);
        l.transform.position = yer;
        l.guc = guc;
    }

    // Teslimat: kapının önündeki halkaya konulur, ekran kararır, kundak kapıdadır; kamera kapıyı gösterir, damga vurulur.
    // Yer nesnesi kundağın kapıdaki yeridir, ileri yönü sokağa bakar; halka onun önündedir.
    IEnumerator Teslim(string kapi, string yazi, string adres, Action kapida = null, string damga = "gorev.teslim", Func<bool> birak = null, float halkaUzakligi = 4.5f, Func<string> damgaSec = null)
    {
        Transform k = Yer(kapi);
        Vector3 halka = Zemin(k.position + k.forward * halkaUzakligi);
        ekran.AdresVer(adres);
        GeceLambasi(k.position + k.forward * 1.9f - k.right * 0.7f + Vector3.up * 2.3f, 2.2f);
        yield return Konul(halka, yazi, 4.5f, birak);
        ekran.AdresVer(null);
        if (birak != null && birak()) yield break;

        giris.etkin = false;
        ekran.PerdeYazisi(null, null);
        yield return ekran.PerdeKay(true, 0.3f);
        model.kundak = false;
        Koy(teslimKalibi, k.position, k.eulerAngles.y);
        Vector3 storky = KapidaYer(k);
        leylek.Yerlestir(storky, Quaternion.LookRotation(Duz(k.position - storky)).eulerAngles.y);
        Vector3 bak = k.position + k.right * 0.35f + Vector3.up * 0.55f;
        kamera.SahneyeGec(KapiKamerasi(k, bak), bak, 42f, true);
        kamera.IsinlanmayaUy(k.eulerAngles.y);
        kapida?.Invoke();
        for (int i = 0; i < 3; i++) yield return null;
        yield return ekran.PerdeKay(false, 0.3f);
        yield return new WaitForSeconds(0.35f);
        ekran.Damgala(damgaSec != null ? damgaSec() : damga);
        yield return new WaitForSeconds(2f);
    }
    string teslimKalibi = "BantKundagi01";

    // Storky kundağın yanında durur; çalının ya da saksının üstüne konmaz
    Vector3 KapidaYer(Transform k)
    {
        foreach (float yan in new[] { 1.15f, -1.15f, 1.6f, -1.6f, 0.8f, -0.8f })
        {
            Vector3 p = Zemin(k.position + k.forward * 0.95f + k.right * yan);
            if (p.y - k.position.y < 0.3f && !Physics.CheckCapsule(p + Vector3.up * 0.5f, p + Vector3.up * 1.1f, 0.25f, kamera.carpismaKatmanlari, QueryTriggerInteraction.Ignore)) return p;
        }
        return Zemin(k.position + k.forward * 1.6f + k.right * 0.8f);
    }

    // Teslimattan sonra oyuna döner
    void SahneyiBirak()
    {
        kamera.SahnedenCik();
        giris.etkin = true;
    }

    // Kısa çekim: oyun durmaz, kontrol bırakılır (yalnızca yerdeyken)
    IEnumerator Cekim(Vector3 yer, Vector3 hedef, float gorus, float saniye, bool hemen = true)
    {
        giris.etkin = false;
        kamera.SahneyeGec(KameraYeri(hedef, yer), hedef, gorus, hemen);
        yield return new WaitForSeconds(saniye);
    }

    // Kapının önünde çalı, saksı, direk olabilir: önü açık ilk yer seçilir
    Vector3 KapiKamerasi(Transform k, Vector3 bak)
    {
        foreach (Vector3 a in new[] { new Vector3(-1.5f, 1.25f, 3.7f), new Vector3(0.2f, 1.6f, 4.3f), new Vector3(1.9f, 1.5f, 3.8f), new Vector3(-0.8f, 2.5f, 4.0f), new Vector3(0.8f, 3.1f, 3.9f) })
        {
            Vector3 yer = k.position + k.right * a.x + Vector3.up * a.y + k.forward * a.z, d = bak + k.forward * 0.9f - yer;
            if (!Physics.CheckSphere(yer, 0.35f, kamera.carpismaKatmanlari, QueryTriggerInteraction.Ignore) && !Physics.SphereCast(yer, 0.3f, d.normalized, out _, d.magnitude, kamera.carpismaKatmanlari, QueryTriggerInteraction.Ignore)) return yer;
        }
        return KameraYeri(bak, k.position + k.forward * 3.6f + Vector3.up * 1.6f);
    }

    // Kamera duvarın içine girmesin
    Vector3 KameraYeri(Vector3 bakilan, Vector3 istenen)
    {
        Vector3 d = istenen - bakilan;
        return Physics.SphereCast(bakilan, 0.25f, d.normalized, out RaycastHit h, d.magnitude, kamera.carpismaKatmanlari, QueryTriggerInteraction.Ignore) && h.distance > 1.2f
            ? bakilan + d.normalized * h.distance : istenen;
    }

    // Avluya dönüş. Uzun yol istenirse geçilir: etkileşim tuşu basılı tutulur
    IEnumerator Donus(string yazi, bool gecilir = true, string yer = "AvluKonma")
    {
        Transform t = Yer(yer);
        float basili = 0f;
        bool gecildi = false;
        yield return null;
        donusIpucu = gecilir;
        yield return Konul(t.position, yazi, 6f, () =>
        {
            if (!gecilir || !Serbest || IcMekanGecisi.Iceride || leylek.AnlikDurum == LeylekHareket.Durum.Kapaklanma || etkilesim != null && etkilesim.Yakindaki != null) basili = 0f;
            else basili = Tuslar.Basili(Tuslar.Islem.Etkilesim) ? basili + Time.deltaTime : 0f;
            return gecildi = basili > 0.7f;
        });
        donusIpucu = false;
        if (gecildi) yield return Kararma(() => StorkyKoy(yer));
    }

    // Gece biter: siyah ekran, horoz, sabah evde
    IEnumerator Sabah()
    {
        HedefKapat();
        giris.etkin = false;
        ekran.PerdeYazisi(null, null);
        yield return ekran.PerdeKay(true, 0.6f);
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        GeciciSil();
        dalga.Sifirla();
        model.kundak = false;
        kamera.SahnedenCik(true);
        GunSaati.Gec(GunSaati.Vakit.Gunduz);
        StorkyKoy("AvluKonma");
        while (!IcMekanGecisi.GecisHazir) yield return null;
        IcMekanGecisi.Aktif.KapidanGec(Kapi(evSahnesi));
        ekran.PerdeYazisi("gorev.sabah", "cr.acilis.13ses");
        float t = Time.unscaledTime;
        while (IcMekanGecisi.Mesgul || Time.unscaledTime - t < 2f) yield return null;
        IceKoy(evBaslangic);
        giris.etkin = true;
        yield return ekran.PerdeKay(false, 0.8f);
        ekran.PerdeYazisi(null, null);
    }

    // Gece avlu: Storky kundağın başında (çizgi romanın arkasında kurulur)
    Kundak GeceAvlu(string kalip = "BantKundagi01")
    {
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        GeciciSil();
        GunSaati.Gec(GunSaati.Vakit.Gece);
        StorkyKoy("AvluGece");
        return KundakKoy("AvluKundak", kalip);
    }

    // Aşırı hız ve sınırsız stamina (Görev 7)
    void Fizzberry(bool acik)
    {
        stamina.sinirsiz = acik;
        leylek.hizTavani = acik ? 62f : ucusAyari.x;
        leylek.itmeTavani = acik ? 50f : ucusAyari.y;
        leylek.itmeIvmesi = acik ? 26f : ucusAyari.z;
    }

    // İpuçları: her biri yeri gelince bir kez; oyuncu hareketi yapınca kapanır
    const float yuruIpucuYolu = 2.5f, suzulmeSuresi = 9f, hizIpucuSuresi = 8f, konmaIpucuUzakligi = 220f;
    int ipuclari;
    float ucusSuresi, yurunenYol, hizIpucuGecen, yaziBitis;
    Vector3 oncekiYer;
    bool donusIpucu;
    string gorevYazisi;             // görevin o anki ipucu; uçuş ipuçlarından önce gelir

    void IpucuGuncelle(float dt)
    {
        if (Simdi == yok) return;
        LeylekHareket.Durum d = leylek.AnlikDurum;
        bool ucuyor = d == LeylekHareket.Durum.Ucus || d == LeylekHareket.Durum.Kalkis, yerde = d == LeylekHareket.Durum.Yerde;
        Vector3 yer = leylek.transform.position;
        float adim = Yatay(yer - oncekiYer);
        if (yerde && adim < 2f) yurunenYol += adim;
        oncekiYer = yer;
        ucusSuresi = ucuyor ? ucusSuresi + dt : 0f;

        if (yurunenYol > yuruIpucuYolu) IpucuBitti(Ipucu.Yuru);
        if (ucuyor) IpucuBitti(Ipucu.Kalk);
        if (ucusSuresi > suzulmeSuresi) IpucuBitti(Ipucu.Suzul);
        if (Goster(Ipucu.Hizlan) && ucusSuresi > suzulmeSuresi && (hizIpucuGecen += dt) > hizIpucuSuresi) IpucuBitti(Ipucu.Hizlan);
        float hedefe = hedefYeri.HasValue ? Yatay(yer - hedefYeri.Value) : float.MaxValue;
        if (yerde && hedefe < konmaIpucuUzakligi && Goster(Ipucu.Kon) && !Goster(Ipucu.Kalk)) IpucuBitti(Ipucu.Kon);
        if (gorevYazisi != null && Time.time > yaziBitis) gorevYazisi = null;

        ekran.IpucuVer(Goster(Ipucu.Yuru) && yerde ? "ipucu.yuru"
            : IcMekanGecisi.Iceride ? null
            : Goster(Ipucu.Kalk) && !ucuyor ? "ipucu.kalk"
            : gorevYazisi ?? (ucuyor && hedefe < konmaIpucuUzakligi && Goster(Ipucu.Kon) ? "ipucu.kon"
            : ucuyor && Goster(Ipucu.Suzul) ? "ipucu.suzul"
            : ucuyor && Goster(Ipucu.Hizlan) ? "ipucu.hizlan"
            : donusIpucu && etkilesim.Yakindaki == null ? "ipucu.donus" : null));
    }

    bool Goster(Ipucu i) => (ipuclari & 1 << (int)i) == 0;

    void IpucuBitti(Ipucu i)
    {
        if (!Goster(i)) return;
        ipuclari |= 1 << (int)i;
        OyunKaydi.IpucuVer(ipuclari);
    }

    // Görevin anlattığı ipucu: bir kez, belli süre
    void IpucuAnlat(Ipucu i, string yazi, float saniye = 8f)
    {
        if (!Goster(i)) return;
        IpucuBitti(i);
        gorevYazisi = yazi;
        yaziBitis = Time.time + saniye;
    }

    // Harita
    public static bool HaritaHedefi(out Vector3 yer)
    {
        yer = Aktif != null && Aktif.hedefYeri.HasValue ? Aktif.hedefYeri.Value : default;
        return Aktif != null && Aktif.hedefYeri.HasValue;
    }

    // Yardımcılar
    static float Yatay(Vector3 v) => new Vector2(v.x, v.z).magnitude;
    static Vector3 Duz(Vector3 v) => new Vector3(v.x, 0f, v.z);

    static Vector3 Zemin(Vector3 p) =>
        Physics.Raycast(p + Vector3.up * 2f, Vector3.down, out RaycastHit h, 8f, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.point : p;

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
        oncekiYer = leylek.transform.position;
    }
}

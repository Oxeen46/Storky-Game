using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Hikâyenin akışı (docs/HIKAYE.md, docs/ANLATIM.md; nasıl çalıştığı docs/TEKNIK.md "Görev sistemi").
// Bu dosya çekirdektir: kayıt, akışın sırası ve görevlerin kullandığı yapı taşları (konuş, konul, kundak al, teslim et, sayfa göster...).
// 10 ana görev .Ana1.cs (1-3), .Ana2.cs (4-6), .Ana3.cs (7-9) ve .Ana4.cs (10 ve sonlar); işlerin listesi, yan görevlerin başlaması ve haritadaki
// işaretler .Isler.cs; yan görevler .Yan1.cs, .Yan2.cs, .Ada.cs; mini oyunlar .Mini.cs; pano .Pano.cs; emzikler .Emzik.cs içindedir.
// Kayıtta tek sayı durur: 10-12 Görev 1'in adımları, n0 "Görev n-1 bitti, serbest gün", n1 "Görev n sürüyor", 110 hikâye bitti. Yarım kalan görev baştan başlar.
// Görevlerden önceki kayıtlar ve ölçüm turu görevsizdir (0).
[RequireComponent(typeof(Diyalog), typeof(GorevEkrani), typeof(GorevKartlari))]
public partial class GorevYonetici : MonoBehaviour
{
    // Adımlar
    const int yok = 0, acilisAdimi = 10, fabrikaAdimi = 11, avluAdimi = 12, hikayeBitti = 110;
    const int anaSayisi = 10;
    // Bir kez gösterilen ipuçları; sıra kayıttaki bittir
    enum Ipucu { Yuru, Kalk, Suzul, Hizlan, Kon, Kundak, Termik, Adacik, Dalga, Kos, Zipla, Cirp, Bak, Fren, Roll, PipTanisma, Mini0, Mini1, Mini2, Mini3 }

    // Bağlantılar (Kaynak/CizgiRoman/BolumKur.cs doldurur)
    [SerializeField] CizgiRoman cizgiRoman;
    [SerializeField] CizgiRomanVerisi[] bolumler = { };
    [SerializeField] KonmaIsareti konmaIsareti;
    [SerializeField] DalgaTehlikesi dalga;
    [Tooltip("Görevlerin sahneye koyduğu karakter ve eşyalar.")]
    [SerializeField] GameObject[] kaliplar = { };
    [SerializeField] Material huzmeMalzemesi, halkaMalzemesi, yagmurMalzemesi, golgeMalzemesi;
    [Tooltip("Adlı yerler: çocuk nesnelerin yeri ve yönü. Sahnede oynatılabilir.")]
    [SerializeField] Transform yerler;

    // İç mekândaki yerler (iç sahnenin kendi ölçüsü; w: yön)
    [Header("İç mekân (w: yön)")]
    [SerializeField] Vector4 evBaslangic = new Vector4(-0.3f, 0f, -0.2f, 4f);
    [SerializeField] Vector4 storkyOfiste = new Vector4(18.2f, 2.8f, -10.5f, 90f);
    [SerializeField] Vector4 janiceOfiste = new Vector4(18.1f, 2.8f, -9.2f, 115f);

    [Tooltip("Son sürümde kapatılır: F6 test paneli, basılı F8 sıradaki hedefi geçer, Shift + F8 sıradaki göreve geçer (GorevYonetici.Test.cs).")]
    [SerializeField] bool testSurumu = true;

    const string evSahnesi = "StorkyEviIc", fabrikaSahnesi = "FabrikaIc";

    // Durum
    public static GorevYonetici Aktif { get; private set; }
    // Denemeler açılışı atlayabilir (Kaynak/Oyna.sh)
    public static bool AcilisKapali;
    public int Simdi { get; private set; }

    GorevEkrani ekran;
    GorevKartlari kartlar;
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
    Vector2 vurusAyari;             // kanat vuruşunun yüksekliği (ağır yükten önceki)
    Vector4 staminaAyari;           // havuz ve maliyetler (emzik ödülünden önceki)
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
        kartlar = GetComponent<GorevKartlari>();
        diyalog = GetComponent<Diyalog>();
        leylek = FindAnyObjectByType<LeylekHareket>();
        kamera = FindAnyObjectByType<LeylekKamera>();
        giris = leylek.GetComponent<LeylekGiris>();
        model = leylek.GetComponent<LeylekModel>();
        stamina = leylek.GetComponent<LeylekStamina>();
        etkilesim = leylek.GetComponent<LeylekEtkilesim>();
        ucusAyari = new Vector3(leylek.hizTavani, leylek.itmeTavani, leylek.itmeIvmesi);
        vurusAyari = new Vector2(leylek.kanatVurusYuksekligi, leylek.hizliVurusYuksekligi);
        staminaAyari = new Vector4(stamina.havuz, stamina.vurusMaliyeti, stamina.itmeMaliyeti, stamina.yuksekHizItmeMaliyeti);
        if (testSurumu) TestPaneli.Kur();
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
        bool yarim = adim > 20 && adim < hikayeBitti && adim % 10 != 0;
        Baslat(yarim ? adim / 10 * 10 : adim, yarim);
    }

    // dogrudan: Janice beklenmez, görev hemen başlar (baştan başlatma)
    void Baslat(int adim, bool avluya, bool dogrudan = false)
    {
        StopAllCoroutines();
        Temizle();
        ekran.TamamKapat();
        Simdi = adim;
        model.sapka = Simdi >= avluAdimi;
        model.altinTuy = false;
        SapkaUygula();
        EmzikOduluUygula();
        oncekiYer = leylek.transform.position;
        if (avluya) StorkyKoy("AvluKonma");
        KalicilariKur();
        if (Simdi != yok) StartCoroutine(Hikaye(dogrudan));
    }

    // Görevden kalan her şey: karakter, kundak, gece, hız, yazılar
    void Temizle()
    {
        leylek.kayitKapali = false;
        // Mini oyun kare sonunda silinir; o arada ekrana yazmasın, Storky'yi sürmesin
        if (mini != null) { mini.Topla(); mini.gameObject.SetActive(false); mini = null; }
        Coz();
        diyalog.Kapat();
        ekran.Temizle();
        konmaIsareti.Gizle();
        dalga.Sifirla();
        GeciciSil();
        gorevYazisi = gorevDersi = null;
        testHizli = false;
        hedefYeri = null;
        GizliHedef(null);
        sureDurur = false;
        haritaKapilari = null;
        YanlisAdresKapat();
        kamera.titreme = 0f;
        teslimKalibi = "BantKundagi01";
        teslimOlcegi = 1f;
        donusIpucu = false;
        suren = null;
        serbestGun = ilkEmzikAcik = gorevde = false;
        kartlar.Kapat();
        giris.yalnizBakis = giris.ziplamaKapali = giris.itmeKapali = giris.dikeyKapali = giris.tamZiplama = false;
        model.kundak = model.donakaldi = false;
        model.buyukKundak = false;
        Fizzberry(false);
        AgirYuk(false);
        FirtinaKapat();
        kamera.SahnedenCik(true);
        giris.etkin = true;
        if (!IcMekanGecisi.Iceride) GunSaati.Gec(GunSaati.Vakit.Gunduz);
    }

    void GeciciSil()
    {
        CimCizici.BoslukVer(Vector3.zero, 0f);
        // Silme karenin sonunda olur; hemen kapatılmazsa yeni konan eşya eskisinin üstüne oturur
        if (gecici != null) { gecici.gameObject.SetActive(false); Destroy(gecici.gameObject); }
        if (kalan != null) { kalan.gameObject.SetActive(false); Destroy(kalan.gameObject); }
        kalan = null;
        foreach (KonusmaNoktasi n in bekleyenNoktalar) if (n != null) Destroy(n);      // yarıda kalan işin kalıcı karakterdeki noktası
        bekleyenNoktalar.Clear();
        gecici = new GameObject("Gecici").transform;
        gecici.SetParent(transform, false);
        foreach (GameObject g in gizlenenler) if (g != null) g.SetActive(true);
        gizlenenler.Clear();
    }

    readonly List<KonusmaNoktasi> bekleyenNoktalar = new List<KonusmaNoktasi>();

    void AdimaGec(int yeni)
    {
        Simdi = yeni;
        OyunKaydi.GorevVer(yeni);
    }

    // Gündüz biten görevin kişileri ve eşyaları: oyuncunun gözü önünde silinmez, uzaklaşınca kalkar
    Transform kalan;
    const float kalanYakin = 45f, kalanUzak = 120f;

    void KalaniBirak()
    {
        gorevde = false;
        if (kalan != null) Destroy(kalan.gameObject);
        kalan = gecici;
        kalan.name = "Kalan";
        gecici = new GameObject("Gecici").transform;
        gecici.SetParent(transform, false);
    }

    // Kameranın arkasında kalan ya da iyice uzaklaşılan kalkar
    void KalanTemizle()
    {
        if (kalan == null) return;
        Vector3 k = kamera.transform.position, bak = kamera.transform.forward;
        foreach (Transform t in kalan)
        {
            float uzak = Yatay(t.position - leylek.transform.position);
            if (uzak > kalanUzak || uzak > kalanYakin && Vector3.Dot(t.position - k, bak) < 0f) Destroy(t.gameObject);
        }
        if (kalan.childCount > 0) return;
        Destroy(kalan.gameObject);
        kalan = null;
    }

    // Aynı karakter iki yerde birden görünmesin
    bool KalanVar(string ad) => kalan != null && kalan.Find(ad) != null;

    // Hikâyenin sırası: görev · bildirme · (gece göreviyse sabah) · serbest gün. İşi Janice verir; serbest günde yönü gösterilir
    IEnumerator Hikaye(bool dogrudan = false)
    {
        gorevde = dogrudan;
        if (Simdi == acilisAdimi) yield return Acilis();
        while (AnaMenu.Acik) yield return null;
        if (Simdi == fabrikaAdimi) yield return Gorev1Fabrika();
        if (Simdi == avluAdimi) yield return Gorev1Avlu();
        while (Simdi < hikayeBitti)
        {
            int no = Simdi / 10;
            if (!dogrudan) yield return AnaBekle(no);
            dogrudan = false;
            yield return no switch
            {
                2 => Gorev2(), 3 => Gorev3(), 4 => Gorev4(), 5 => Gorev5(), 6 => Gorev6(), 7 => Gorev7(), 8 => Gorev8(), 9 => Gorev9(), _ => Gorev10(),
            };
        }
        // Hikâye bitti: yan görevler, emzikler ve mini oyunlar sürer; büyük teslimat yeniden oynanabilir
        while (true)
        {
            if (!dogrudan) yield return AnaBekle(anaSayisi);
            dogrudan = false;
            yield return Gorev10();
        }
    }

    // Serbest gün: Janice fabrikanın önünde bekler. Onunla konuşmak görevi başlatır; ayrı bir onay yoktur (Safa, Oturum 50).
    // Yalnızca hikâye bitince yeniden oynanan son görev sorulur
    IEnumerator AnaBekle(int no)
    {
        bool tekrar = Simdi >= hikayeBitti;
        testHizli = false;
        serbestGun = true;
        anaYeri = Yer("FabrikaJanice").position;
        while (KalanVar("Janice01") || KalanVar("Omar01")) yield return null;
        LeylekNpc janice = Kisi("Janice01", "FabrikaJanice"), omar = !tekrar && (no == 2 || no == 5 || no == 8) ? Kisi("Omar01", "FabrikaSimone") : null;
        while (true)
        {
            yield return SerbestKonus(janice);
            if (!tekrar) { yield return AnaTanis(no, janice, omar); break; }
            bool basla = false;
            yield return kartlar.Sor("gorev." + no + ".ad", "tekrar.metin", "tekrar.evet", "tekrar.hayir", v => basla = v);
            if (basla) break;
        }
        serbestGun = false;
        OyunKaydi.TakipVer(0);
        BaslamaYeri();
    }

    // Bekleyen kişiyle konuşulmasını bekler; ekranda hedef göstermez, başının üstünde ana görevin işareti durur
    IEnumerator SerbestKonus(Canli kim)
    {
        bool basildi = false;
        var nokta = kim.gameObject.AddComponent<KonusmaNoktasi>();
        nokta.isaret = GorevSimgesi.Tur.Ana;
        nokta.konus = () => basildi = true;
        while (!basildi)
        {
            if (Serbest) YaklasaniKarsila(kim);
            if (Gec()) { TestYanina(kim); basildi = true; }
            yield return null;
        }
        Destroy(nokta);
        HedefKapat();
    }

    // Yaklaşan Storky'ye döner
    void YaklasaniKarsila(Canli kim)
    {
        Vector3 d = leylek.transform.position - kim.transform.position;
        if (d.magnitude < 9f) kim.transform.rotation = Quaternion.RotateTowards(kim.transform.rotation, Quaternion.Euler(0f, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 0f), 200f * Time.deltaTime);
    }

    // Görevin oynanan kısmı başladı: ekranda adı, kayıtta adımı
    void Basladi(int no)
    {
        AdimaGec(Simdi >= hikayeBitti ? Simdi : no * 10 + 1);
        ekran.Bildir("gorev.ust", "gorev." + no + ".ad");
    }

    // Görev bitti: oyun durmaz, üstte büyük yazı çıkar. Yalnızca gece biten görevlerden sonra evde sabah olur (Safa, Oturum 50)
    // eveGecildi: sabah sayfası görüldü, ekran siyah; yazı evde çıkar
    IEnumerator Tamamlandi(int no, bool gece, bool eveGecildi = false)
    {
        HedefKapat();
        gorevde = false;
        if (Simdi < hikayeBitti) AdimaGec(no * 10 + 10);
        if (eveGecildi) yield return Sabah();
        ekran.TamamVer("tamam.ana", "gorev." + no + ".ad");
        if (no < anaSayisi) ekran.SonrakiVer("gorev." + (no + 1) + ".ad", () => OyunKaydi.TakipVer(anaKimlik));
        if (eveGecildi) yield break;
        if (gece)
        {
            yield return new WaitForSeconds(GorevEkrani.eveGecis);
            while (IcMekanGecisi.Mesgul) yield return null;
            yield return Sabah();
        }
        else KalaniBirak();
    }

    // Teslimattan sonra: "Bildirmeye dön?" Evet: ekran kararır, bildirilecek yerde (fabrikanın önü). Hayır: uçarak döner
    IEnumerator BildirmeyeDon(string yer = "FabrikaOnu")
    {
        HedefKapat();
        yield return new WaitForSeconds(0.4f);
        bool don = testHizli;
        if (!testHizli) yield return kartlar.Sor("don.baslik", "don.metin", "don.evet", "don.hayir", v => don = v);
        if (don)
        {
            yield return Kararma(() => StorkyKoy(yer));
            yield break;
        }
        yield return Donus("gorev.donus", true, yer);
    }

    // Test: sıradaki görevin başı
    void Update()
    {
        IslerGuncelle();
        KalanTemizle();
        TestGuncelle();
        if (!Serbest) return;
        var k = UnityEngine.InputSystem.Keyboard.current;
        if (testSurumu && Simdi != yok && Simdi < hikayeBitti && k != null && k.shiftKey.isPressed && k.f8Key.wasPressedThisFrame)
        {
            if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
            int yeni = Simdi < 20 ? 20 : (Simdi / 10 + 1) * 10;
            OyunKaydi.GorevVer(yeni);
            Baslat(yeni, true);
            return;
        }
        IpucuGuncelle();
    }

    // Yapı taşları

    // Oyuncu oyunda: menü, sayfa, konuşma, kapı geçişi yok
    static bool Serbest => !AnaMenu.Acik && !GorevKartlari.Acik && !CizgiRoman.Acik && !Diyalog.Acik && !IcMekanGecisi.Mesgul && Time.timeScale > 0f;
    bool Yerde => leylek.AnlikDurum == LeylekHareket.Durum.Yerde;
    // Çarptı, checkpoint'e dönüyor: bu sırada süre işlemez, gösterge dolmaz, kimse kaybetmez
    bool Yaniyor => leylek.AnlikDurum == LeylekHareket.Durum.Kapaklanma;

    Transform Yer(string ad)
    {
        Transform t = yerler != null ? yerler.Find(ad) : null;
        if (t != null) return t;
        Debug.LogError("GorevYonetici: 'Gorev/Yerler' altında yer yok: " + ad, this);
        return transform;
    }

    void StorkyKoy(string yer) => StorkyKoy(Yer(yer).position, Yer(yer).eulerAngles.y);

    // yukseklik doluysa o kadar havada, uçarken başlar
    void StorkyKoy(Vector3 yer, float yaw, float yukseklik = 0f)
    {
        Physics.SyncTransforms();
        if (yukseklik > 0f) leylek.HavayaKoy(yer + Vector3.up * yukseklik, yaw, 15f);
        else leylek.Yerlestir(yer, yaw);
        kamera.SahnedenCik(true);
        kamera.IsinlanmayaUy(yaw);
        oncekiYer = yer;
    }

    GameObject Koy(string kalip, Vector3 konum, float yaw)
    {
        foreach (GameObject k in kaliplar)
        {
            if (k == null || k.name != kalip) continue;
            GameObject g = Instantiate(k, konum, Quaternion.Euler(0f, yaw, 0f), gecici);
            g.name = kalip;
            // Martı kalıpları gök turu için süzülür durur; yere konan ayakta bekler
            if (g.TryGetComponent(out Koylu koylu) && koylu.durus == "Suzulme" && !g.TryGetComponent(out GokTuru _)) koylu.DurusVer("Bekleme");
            return g;
        }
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
        if (gizliBolge.HasValue && !(gizliGorunur != null && gizliGorunur()))
        {
            // Aranan ev: uzaktayken mahalle, yaklaşınca yalnızca yazı; halka dibine gelince belirir
            Vector3 p = leylek.transform.position;
            bool uzakta = Yatay(p - gizliBolge.Value) > gizliUzaklik;
            hedefYeri = uzakta || gizliHaritada ? gizliBolge : null;
            ekran.HedefVer(yazi, uzakta ? gizliBolge : null, degerler);
            if (halka > 0f && Vector3.Distance(p, yer) < gizliHalka) konmaIsareti.Goster(yer, halka); else konmaIsareti.Gizle();
            return true;
        }
        ekran.HedefVer(yazi, yer + Vector3.up * yukseklik, degerler);
        if (halka > 0f) konmaIsareti.Goster(yer, halka); else konmaIsareti.Gizle();
        return true;
    }

    // Hedefin yeri söylenmez: yalnızca bolge (uzaktan) gösterilir. gorunur true döndüğü sürece yeri açıkça görünür (şimşek)
    const float gizliHalka = 26f;
    Vector3? gizliBolge;
    float gizliUzaklik;
    Func<bool> gizliGorunur;
    bool gizliHaritada;         // bölgeye girince de haritada bölgenin işareti kalır
    void GizliHedef(Vector3? bolge, float uzaklik = 300f, Func<bool> gorunur = null, bool haritada = false)
    {
        gizliHaritada = haritada;
        gizliBolge = bolge;
        gizliUzaklik = uzaklik;
        gizliGorunur = gorunur;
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
            if (Gec()) { TestYerde(yer); break; }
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
    IEnumerator KonusmayaGit(Canli kim, string yazi, Func<bool> iceride = null, bool selamlar = true)
    {
        bool basildi = false, selam = !selamlar;
        var nokta = kim.gameObject.AddComponent<KonusmaNoktasi>();
        bekleyenNoktalar.Add(nokta);
        nokta.konus = () => basildi = true;
        nokta.isaret = suren == null ? GorevSimgesi.Tur.Ana : IsaretTuru(suren);
        if (kim is LeylekNpc n) { n.sohbetEsi = null; n.TavirDegistir(LeylekNpc.Tavir.Bekleme); }
        while (!basildi)
        {
            if (kim == null) { HedefKapat(); yield break; }
            if (Gec()) { TestYanina(kim); basildi = true; }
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
        if (testHizli) yield break;
        bool bitti = false;
        diyalog.Baslat(satirlar, () => bitti = true, sahnedeKal);
        while (!bitti) yield return null;
    }

    // Konuşma kutusundaki ad: önce AdVer ile verilen, sonra kalıbın adı
    readonly Dictionary<Canli, string> adlar = new Dictionary<Canli, string>();
    void AdVer(Canli kim, string anahtar) => adlar[kim] = anahtar;

    static readonly (string bas, string ad)[] kisiAdlari =
    {
        ("omar", "omar"), ("janice", "janice"), ("simone", "simone"), ("mufettis", "mufettis"), ("hamak", "baba"), ("rakip", "rakip"), ("pipkuzen", "tubaci"), ("pip", "pip"),
        ("edna", "edna"), ("alder", "alder"), ("percy", "percy"), ("lucia", "lucia"), ("rossi", "rossi"), ("bianchi", "bianchi"), ("karabatak", "cormac"), ("ibibik", "hoopla"), ("mayor", "rosa"),
    };

    string KisiAdi(Canli kim)
    {
        if (kim == null) return "kisi.storky";
        if (adlar.TryGetValue(kim, out string verilen)) return verilen;
        string ad = kim.name.ToLowerInvariant();
        foreach (var (bas, k) in kisiAdlari) if (ad.StartsWith(bas)) return "kisi." + k;
        Debug.LogWarning("GorevYonetici: konuşanın adı yok: " + kim.name, this);
        return "kisi.rakip";
    }

    // Çizgi roman bölümü. sonSayfada: sayfaların arkasında sahne değişir. siyahaBiter: bitince ekran siyah kalır (sabah gelir)
    IEnumerator Sayfalar(string bolum, Action sonSayfada = null, bool siyahaBiter = false)
    {
        HedefKapat();
        CizgiRomanVerisi veri = Array.Find(bolumler, b => b != null && b.name == bolum);
        if (testHizli || veri == null || veri.sayfalar.Length == 0)
        {
            if (!testHizli) Debug.LogWarning("GorevYonetici: çizgi roman bölümü yok: " + bolum, this);
            yield return ekran.PerdeKay(true, 0.4f);
            kamera.SahnedenCik(true);
            sonSayfada?.Invoke();
            giris.etkin = true;
            if (!siyahaBiter) yield return ekran.PerdeKay(false, 0.6f);
            yield break;
        }
        bool bitti = false;
        // Kart, menü ya da harita açıkken sayfa açılmaz; ikisi birden zamanı durdurup bırakamaz
        while (GorevKartlari.Acik || Diyalog.Acik || CizgiRoman.Acik || AyarlarMenusu.Acik || HaritaEkrani.Mesgul || HaritaEkrani.Acik || HataBildirimi.Mesgul) yield return null;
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

    // Görevin bu aşaması kaybedildi: yeniden dene ya da vazgeç (Safa, Oturum 50). yeniden: ekran siyahken aşamayı baştan kurar.
    // Çarpıp yanmak kayıp değildir; o durumda son checkpoint'ten kundakla sürülür
    IEnumerator Basarisiz(string neden, Action yeniden)
    {
        HedefKapat();
        while (Yaniyor) yield return null;
        giris.etkin = false;
        yield return new WaitForSeconds(0.5f);
        bool tekrar = true;
        yield return kartlar.Sor(suren != null ? "kayip.yanBaslik" : "kayip.baslik", neden, "kayip.tekrar", "kayip.vazgec", v => tekrar = v, true);
        if (!tekrar)
        {
            Birak();
            yield break;
        }
        if (yeniden != null) yield return Kararma(yeniden);
    }

    // Yerdeki kundağı alana kadar bekler
    IEnumerator KundakAl(Kundak k, string yazi, params object[] degerler) => KundakAl(k, yazi, null, degerler);
    IEnumerator KundakAl(Kundak k, string yazi, Func<bool> birak, params object[] degerler)
    {
        while (!k.Alindi)
        {
            if (birak != null && birak()) yield break;
            if (Gec()) { TestYerde(Zemin(k.transform.position - Duz(k.transform.forward).normalized * 0.9f), k.transform.eulerAngles.y); model.kundak = true; break; }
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
        // Aranan evde lamba, bulununca yanar
        void Lamba() => GeceLambasi(k.position + k.forward * 1.9f - k.right * 0.7f + Vector3.up * 2.3f, 2.2f);
        if (!gizliBolge.HasValue) Lamba();
        yield return Konul(halka, yazi, 4.5f, birak);
        ekran.AdresVer(null);
        if (birak != null && birak()) yield break;
        if (gizliBolge.HasValue) Lamba();

        sureDurur = true;       // kundak yerine vardı: kararma sürerken süre ve gösterge işlemez
        giris.etkin = false;
        ekran.PerdeYazisi(null, null);
        yield return ekran.PerdeKay(true, 0.3f);
        model.kundak = false;
        Koy(teslimKalibi, k.position, k.eulerAngles.y).transform.localScale *= teslimOlcegi;
        SesCalar.Cal(SesAdi.KundakBirak);
        Vector3 storky = KapidaYer(k);
        leylek.Yerlestir(storky, Quaternion.LookRotation(Duz(k.position - storky)).eulerAngles.y);
        Vector3 bak = k.position + k.right * 0.35f + Vector3.up * 0.55f;
        kamera.SahneyeGec(KapiKamerasi(k, bak), bak, 42f, true);
        kamera.IsinlanmayaUy(k.eulerAngles.y);
        kapida?.Invoke();
        sureDurur = false;
        for (int i = 0; i < 3; i++) yield return null;
        yield return ekran.PerdeKay(false, 0.3f);
        yield return new WaitForSeconds(0.35f);
        ekran.Damgala(damgaSec != null ? damgaSec() : damga);
        yield return new WaitForSeconds(2f);
    }
    string teslimKalibi = "BantKundagi01";
    float teslimOlcegi = 1f;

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
        gorevYazisi = null;     // biten bölümün ipucu sonraki sahneye taşmasın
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

    // Aşırı hız ve sınırsız stamina (Görev 6)
    void Fizzberry(bool acik)
    {
        stamina.sinirsiz = acik;
        leylek.hizTavani = acik ? 62f : ucusAyari.x;
        leylek.itmeTavani = acik ? 50f : ucusAyari.y;
        leylek.itmeIvmesi = acik ? 26f : ucusAyari.z;
        if (!acik) SesCalar.Sustur(enerjiSesi);      // süre yarıda kesilse de döngü susar
    }
    AudioSource enerjiSesi;

    // Ağır yük (Görev 4): çırpış daha az yükseltir, hızlanma yavaştır; düşüş hızı değişmez (Safa, Oturum 50: 0,58 ve 0,55 fazlaydı)
    const float agirVurus = 0.74f, agirItme = 0.72f;
    void AgirYuk(bool acik)
    {
        leylek.kanatVurusYuksekligi = acik ? vurusAyari.x * agirVurus : vurusAyari.x;
        leylek.hizliVurusYuksekligi = acik ? vurusAyari.y * agirVurus : vurusAyari.y;
        if (acik) leylek.itmeIvmesi = ucusAyari.z * agirItme;
        else if (!stamina.sinirsiz) leylek.itmeIvmesi = ucusAyari.z;
    }

    // İpuçları: her biri yeri gelince bir kez; oyuncu hareketi yapınca kapanır
    const float konmaIpucuUzakligi = 220f;
    int ipuclari;
    float yaziBitis;
    Vector3 oncekiYer;
    bool donusIpucu;
    string gorevYazisi;             // görevin o anki ipucu; uçuş ipuçlarından önce gelir
    string gorevDersi;              // görevin o anda anlattığı hareket; yapılana ya da bölüm bitene kadar durur

    // Temel hareketler Görev 1'de, oyun donarak öğretilir (Ana1: UcusDersi)
    void IpucuGuncelle()
    {
        if (Simdi == yok) return;
        oncekiYer = leylek.transform.position;
        if (gorevYazisi != null && Time.time > yaziBitis) gorevYazisi = null;
        if (gorevDersi != null) { ekran.IpucuVer(gorevDersi); return; }
        ekran.IpucuVer(IcMekanGecisi.Iceride || kamera.Sahnede ? null : gorevYazisi ?? (donusIpucu && etkilesim.Yakindaki == null ? "ipucu.donus" : null));
    }

    // Eğitim: oyun donar, altta tek bir tuş büyükçe gösterilir; oyuncu onu yapınca oyun oradan sürer (Safa, Oturum 50)
    bool donuk;
    IEnumerator DonukDers(Ipucu i, string yazi, Func<bool> oldu)
    {
        if (!Goster(i)) yield break;
        while (!Serbest) yield return null;
        donuk = true;
        SesCalar.Cal(SesAdi.DersDur, menu: true);
        for (float bas = Time.unscaledTime; ;)
        {
            // Menü ve harita kapanınca zamanı açar; ders bitmediyse yeniden dondurulur
            if (!AyarlarMenusu.Acik && !HaritaEkrani.Mesgul && !HaritaEkrani.Acik && !HataBildirimi.Mesgul && !AnaMenu.Acik)
            {
                Time.timeScale = 0f;
                ekran.DersVer(yazi);
                if (Time.unscaledTime - bas < 0.3f) giris.ZiplamaTuket();      // donmadan önceki basış sayılmasın
                else if (oldu() || Gec()) break;
            }
            yield return null;
        }
        Coz();
        SesCalar.Cal(SesAdi.DersDur, perde: 1.15f, menu: true);
        IpucuBitti(i);
    }

    // Donmuş oyunu çözer
    void Coz()
    {
        if (!donuk) return;
        donuk = false;
        ekran.DersVer(null);
        if (!AnaMenu.Acik) Time.timeScale = 1f;
    }

    bool Goster(Ipucu i) => (ipuclari & 1 << (int)i) == 0;

    void IpucuBitti(Ipucu i)
    {
        if (!Goster(i)) return;
        ipuclari |= 1 << (int)i;
        OyunKaydi.IpucuVer(ipuclari);
    }

    void IpucuGeriAl(Ipucu i) => ipuclari &= ~(1 << (int)i);

    // Görevin anlattığı ipucu: bir kez, belli süre
    void IpucuAnlat(Ipucu i, string yazi, float saniye = 8f)
    {
        if (!Goster(i)) return;
        IpucuBitti(i);
        gorevYazisi = yazi;
        yaziBitis = Time.time + saniye;
    }

    // Yardımcılar
    static float Yatay(Vector3 v) => new Vector2(v.x, v.z).magnitude;
    static Vector3 Duz(Vector3 v) => new Vector3(v.x, 0f, v.z);

    static Vector3 Zemin(Vector3 p) =>
        Physics.Raycast(p + Vector3.up * 2f, Vector3.down, out RaycastHit h, 8f, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.point : p;

    // Verilen noktada en üstteki zemin (çatı ve ağaç dahil değilse taban verilir)
    static Vector3 Ust(float x, float z, float ustten = 400f) =>
        Physics.Raycast(new Vector3(x, ustten, z), Vector3.down, out RaycastHit h, ustten + 50f, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.point : new Vector3(x, 0f, z);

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

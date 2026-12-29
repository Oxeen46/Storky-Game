using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

// Harita (Safa, Oturum 29): Select / F3 ile açılır. Şimdilik ışınlanma aracıdır; "testSurumu" kapalıysa build'de kendini kapatır.
// Resimler ve noktalar Kaynak/Dunya/HaritaCiz.mjs ile güncel dizimden üretilir (Textures/Harita, Arayuz/HaritaVeri.json).
// Gamepad: sol çubuk ve D-pad nokta seçer, sağ çubuk kaydırır, R2 yakınlaştırır, L2 uzaklaştırır, A ışınlar, B kapatır, Y açıklamayı açıp kapatır.
// Klavye: oklar seçer, WASD kaydırır, E/Q yakınlaştırır, Enter/Space ışınlar, Esc/F3 kapatır, L açıklamayı açıp kapatır. R3 / C Storky'ye döner.
// Düzen (Safa, Oturum 52: açık dünya oyunlarındaki gibi): uzakta yalnızca adalar ve işler, yaklaştıkça bölgeler, sonra parklar görünür; simgeler birbirini iter,
// üst üste binecek adlar gizlenir; pencerenin dışında kalan Storky, hedef ve takip edilen iş kenara tutunur. Resimleri mini harita da kullanır (MiniHarita).
[RequireComponent(typeof(UIDocument))]
public class HaritaEkrani : MonoBehaviour
{
    // Veri (HaritaVeri.json)
    [Serializable] class Parca { public string ad; public float[] kutu; public int gen; public int yuk; }
    [Serializable] class AdaAdi { public string ad; public float x; public float z; }
    [Serializable] class NoktaVeri { public string ad; public string tur; public string ada; public float x; public float z; }
    [Serializable] class Veri { public float[] dunya; public Parca[] parcalar; public AdaAdi[] adalar; public NoktaVeri[] noktalar; }

    class Nokta
    {
        public NoktaVeri v;
        public VisualElement isaret;
        public Label yazi;
        public float guney, kuzey;      // adın durabileceği yerler (z); keşif adasında adanın kıyısı, ötekilerde noktanın kendisi
        public Vector2 Yer => new Vector2(v.x, v.z);
    }

    [Tooltip("Kaynak/Dunya/HaritaCiz.mjs çıktısı")] public TextAsset veriDosyasi;
    [Tooltip("Harita_<Parca>.png resimleri")] public Texture2D[] resimler;
    [Tooltip("Test sürümü: harita ve ışınlanma her build'de açık. Son sürümde kapatılır (Safa, Oturum 29).")]
    public bool testSurumu = true;

    // Görev işaretleri
    [Header("Görev işaretleri")]
    [Tooltip("Fare ya da seçili nokta bu kadar yaklaşınca işaretin adı görünür (ekran pikseli).")]
    [SerializeField] float isAdiUzakligi = 46f;
    [Tooltip("Bu yakınlıktan sonra bütün iş adları görünür.")]
    [SerializeField] float isAdiOlcegi = 2f;
    [SerializeField] float takipBoyu = 1.35f;
    [SerializeField] float takipNabzi = 0.16f;
    [SerializeField] float takipNabizHizi = 5f;
    [SerializeField] float isBoyu = 40f;
    [SerializeField] float emzikBoyu = 30f;
    const float storkyBoyu = 54f, ruzgarBoyu = 26f;
    const int itmeTuru = 4;
    static readonly Vector2 kenarPayi = new Vector2(100f, 130f);     // kenara tutunan işaretin payı (yan, üst)
    const float kenarAltPayi = 110f, kenarOkUzakligi = 56f, gorunmePayi = 24f;

    // Açıklama kutusu ve tuş ipuçları
    [Header("Açıklama ve ipuçları")]
    [SerializeField] float aciklamaSimgeBoyu = 30f;
    [SerializeField] float tusBoyu = 28f;
    const string aciklamaTercihi = "HaritaAciklama";

    // Yakınlaştırma (ekran pikseli / metre, 1920x1080 panel ölçüsünde)
    const float acilisOlcegi = 0.6f;
    const float enBuyukOlcek = 6f;
    const float adaResmiOlcegi = 0.45f;   // bunun altında yalnızca dünya resmi
    const float bolgeAdiOlcegi = 0.45f;   // bunun altında bölge, kayalık ve ışınlanma noktası yok
    const float parkOlcegi = 1.1f;
    static readonly Vector4 dunyaPayi = new Vector4(1230f, 500f, 360f, 500f);     // en uzak görünüşte adaların batısında (açıklama kutusunun yeri), güneyinde, doğusunda ve kuzeyinde kalan deniz (m)
    const float serbestCarpani = 1.6f;    // en uzaktan bu kadar yaklaşınca bütün dünya gezilebilir
    const float adaAdiOlcegi = 0.9f;      // bunun altında büyük ada adları
    const float kiyiPayi = 60f;           // ada resminin çevresindeki deniz payı (HaritaCiz.mjs)
    const float tetikHizi = 1.8f;
    const float kaydirmaHizi = 900f;      // ekran pikseli / sn
    const float takipHizi = 10f;

    // Seçim
    const float cubukEsigi = 0.6f;
    const float ilkTekrar = 0.35f;
    const float sonrakiTekrar = 0.16f;
    const float tiklamaYaricapi = 32f;

    // Zemin arama (ışınlanma)
    const float isinYuksekligi = 500f;
    const float aramaAdimi = 8f;
    const float aramaYaricapi = 200f;
    const float enAzYukseklik = 0.5f;
    const float enAzDuzluk = 0.94f;

    // Durum
    public static bool Acik { get; private set; }
    static int kapanisKaresi = -10;
    public static bool Mesgul => Acik || Time.frameCount <= kapanisKaresi + 1;

    LeylekHareket leylek;
    LeylekGiris giris;
    LeylekKamera kamera;
    VisualElement kok, pencere, resimKatmani, isaretKatmani, hedef;
    VisualElement aciklama, aciklamaSatirlari, baslikKutusu, ipucuKutusu;
    StorkyIsareti storky;
    TusluYazi aciklamaTusu, ipucu;
    bool aciklamaAcik;
    Label seciliYazi, uzaklikYazi;
    int yazilanUzaklik = -1;
    readonly List<VisualElement> adaResimleri = new List<VisualElement>();
    readonly List<Nokta> noktalar = new List<Nokta>();
    readonly List<(Label yazi, Vector2 yer)> adaYazilari = new List<(Label, Vector2)>();
    readonly List<(VisualElement isaret, Transform t)> termikler = new List<(VisualElement, Transform)>();
    readonly Dictionary<string, Vector2> adaMerkezleri = new Dictionary<string, Vector2>();
    readonly List<GorevYonetici.HaritaIsareti> isler = new List<GorevYonetici.HaritaIsareti>();
    readonly List<(VisualElement isaret, Label ad)> isIsaretleri = new List<(VisualElement, Label)>();    // isler ile aynı sıra
    readonly List<Vector2> isKonumlari = new List<Vector2>();       // itilmiş ekran konumları, isler ile aynı sıra
    readonly List<Rect> doluYerler = new List<Rect>();              // bu karede simge ve yazıların kapladığı yerler
    readonly List<VisualElement> kenarOklari = new List<VisualElement>();
    int kullanilanOk;
    Vector2 fareYeri = new Vector2(-10000f, -10000f);
    Veri veri;
    Vector2 merkez, hedefMerkez;
    float olcek = acilisOlcegi;
    bool takip;
    Nokta secili;
    Vector2 sonYon;
    float tekrarSayaci;
    bool giristeBekleyenVar, saklananGirisEtkin;
    bool surukleniyor, surukleOldu;
    Vector2 surukleBas, surukleMerkez;

    // Mini haritanın kullandıkları
    public static readonly Color DenizRengi = new Color32(47, 127, 158, 255);
    public const float AyniYer = 15f;       // hedef takip edilen işe bu kadar yakınsa (m) ayrıca çizilmez
    public bool VeriVar => VeriOku() != null;

    Veri VeriOku() => veri ??= veriDosyasi != null ? JsonUtility.FromJson<Veri>(veriDosyasi.text) : null;

    // Resimleri katmana metre ölçüsünde dizer; sol üst köşenin dünyadaki yerini döner (en batı, en kuzey)
    public Vector2 ResimleriEkle(VisualElement katman, List<VisualElement> adalar)
    {
        VeriOku();
        float dx0 = veri.dunya[0], dz1 = veri.dunya[3];
        katman.style.width = veri.dunya[2] - dx0;
        katman.style.height = dz1 - veri.dunya[1];
        foreach (Parca p in veri.parcalar)
        {
            Texture2D resim = Array.Find(resimler, r => r != null && r.name == "Harita_" + p.ad);
            if (resim == null) { Debug.LogWarning("HaritaEkrani: resim yok: Harita_" + p.ad, this); continue; }
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.style.position = Position.Absolute;
            e.style.backgroundImage = new StyleBackground(resim);
            e.style.backgroundSize = new BackgroundSize(Length.Percent(100f), Length.Percent(100f));
            e.style.left = p.kutu[0] - dx0;
            e.style.top = dz1 - p.kutu[3];
            e.style.width = p.kutu[2] - p.kutu[0];
            e.style.height = p.kutu[3] - p.kutu[1];
            katman.Add(e);
            if (p.ad != "Dunya") adalar.Add(e);
        }
        return new Vector2(dx0, dz1);
    }

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla()
    {
        Acik = false;
        kapanisKaresi = -10;
    }

    void OnEnable()
    {
        BolgeBulucu.Yukle(veriDosyasi);     // kayıt yuvalarındaki yer adı da bu tablodandır
        if (!testSurumu && !Application.isEditor)
        {
            gameObject.SetActive(false);
            return;
        }

        leylek = FindAnyObjectByType<LeylekHareket>();
        kamera = FindAnyObjectByType<LeylekKamera>();
        if (leylek != null) giris = leylek.GetComponent<LeylekGiris>();
        kok = GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("kok");
        if (kok == null || leylek == null || giris == null || kamera == null || veriDosyasi == null)
        {
            Debug.LogError("HaritaEkrani: UXML, veri, leylek veya kamera bulunamadı.", this);
            kok?.AddToClassList("gizli");
            enabled = false;
            return;
        }

        VeriOku();
        pencere = kok.Q<VisualElement>("pencere");
        resimKatmani = kok.Q<VisualElement>("resimler");
        isaretKatmani = kok.Q<VisualElement>("isaretler");
        seciliYazi = kok.Q<Label>("secili");
        uzaklikYazi = kok.Q<Label>("uzaklik");
        baslikKutusu = kok.Q<VisualElement>("baslik");
        aciklama = kok.Q<VisualElement>("aciklama");
        Kur();
        KutulariKur();

        pencere.RegisterCallback<PointerDownEvent>(BasildiFare);
        pencere.RegisterCallback<PointerMoveEvent>(KaydiFare);
        pencere.RegisterCallback<PointerUpEvent>(BirakildiFare);
        pencere.RegisterCallback<WheelEvent>(TekerlekFare);
        kok.AddToClassList("gizli");
    }

    void OnDisable()
    {
        if (Acik) Kapat();
        if (giristeBekleyenVar && giris != null) giris.etkin = saklananGirisEtkin;
        giristeBekleyenVar = false;
    }

    void Kur()
    {
        resimKatmani.Clear();
        isaretKatmani.Clear();
        adaResimleri.Clear();
        noktalar.Clear();
        adaYazilari.Clear();
        termikler.Clear();
        isIsaretleri.Clear();

        ResimleriEkle(resimKatmani, adaResimleri);

        var toplam = new Dictionary<string, Vector3>();
        foreach (NoktaVeri v in veri.noktalar)
        {
            var n = new Nokta { v = v, guney = v.z, kuzey = v.z };
            Parca ada = v.tur == "kesif" ? Array.Find(veri.parcalar, p => p.ad == v.ad.Replace(" ", "")) : null;
            if (ada != null) { n.guney = ada.kutu[1] + kiyiPayi; n.kuzey = ada.kutu[3] - kiyiPayi; }
            n.isaret = new VisualElement { pickingMode = PickingMode.Ignore };
            n.isaret.AddToClassList("harita-nokta");
            if (v.tur == "park") n.isaret.AddToClassList("harita-nokta--park");
            if (v.tur == "kesif" || v.tur == "adacik") n.isaret.AddToClassList("harita-nokta--ada");
            n.yazi = new Label(v.ad) { pickingMode = PickingMode.Ignore };
            n.yazi.AddToClassList("harita-ad");
            if (v.tur == "park") n.yazi.AddToClassList("harita-ad--park");
            if (v.tur == "kesif") n.yazi.AddToClassList("harita-ad--kesif");
            isaretKatmani.Add(n.isaret);
            isaretKatmani.Add(n.yazi);
            noktalar.Add(n);
            toplam.TryGetValue(v.ada, out Vector3 t);
            toplam[v.ada] = t + new Vector3(v.x, v.z, 1f);
        }
        foreach (var t in toplam) adaMerkezleri[t.Key] = new Vector2(t.Value.x, t.Value.y) / t.Value.z;

        foreach (AdaAdi a in veri.adalar)
        {
            var y = new Label(a.ad) { pickingMode = PickingMode.Ignore };
            y.AddToClassList("harita-ad");
            y.AddToClassList("harita-ad--ada");
            isaretKatmani.Add(y);
            adaYazilari.Add((y, new Vector2(a.x, a.z)));
        }

        hedef = Oge("harita-hedef");
        isaretKatmani.Add(hedef);

        kenarOklari.Clear();
        for (int i = 0; i < 3; i++)
        {
            VisualElement ok = new KenarOku(34f);
            isaretKatmani.Add(ok);
            kenarOklari.Add(ok);
        }
        storky = new StorkyIsareti(storkyBoyu, storkyBoyu * 2.4f);
        isaretKatmani.Add(storky);
    }

    static VisualElement Oge(string sinif)
    {
        var e = new VisualElement { pickingMode = PickingMode.Ignore };
        e.AddToClassList(sinif);
        return e;
    }

    // Açıklama kutusu (sol üst) ve tuş ipuçları (sağ alt); yalnızca başlık fareye tepki verir
    void KutulariKur()
    {
        VisualElement baslik = kok.Q<VisualElement>("aciklama-baslik");
        baslik.Clear();
        aciklamaTusu = new TusluYazi();
        baslik.Add(aciklamaTusu);
        var ad = new Label(Metinler.Al("harita.aciklama.baslik")) { pickingMode = PickingMode.Ignore };
        ad.AddToClassList("harita-aciklama-ad");
        baslik.Add(ad);
        baslik.RegisterCallback<ClickEvent>(_ => AciklamaDegistir());

        aciklamaSatirlari = kok.Q<VisualElement>("aciklama-satirlar");
        aciklamaSatirlari.Clear();
        IsSatiri(GorevSimgesi.Tur.Ana, "ana");
        IsSatiri(GorevSimgesi.Tur.Acik, "acik");
        IsSatiri(GorevSimgesi.Tur.Ada, "ada");
        IsSatiri(GorevSimgesi.Tur.Mini, "mini");
        IsSatiri(GorevSimgesi.Tur.Pano, "pano");
        IsSatiri(GorevSimgesi.Tur.Emzik, "emzik");
        IsaretSatiri(Oge("harita-halka-ornek"), "takip", 1f, 0f);
        IsaretSatiri(Oge("harita-hedef"), "hedef", 0.7f, 0f);
        IsaretSatiri(new StorkyIsareti(32f, 0f), "storky", 1f, 0f);
        IsaretSatiri(new RuzgarIsareti(26f), "termik", 1f, 0f);
        IsaretSatiri(Oge("harita-nokta"), "nokta", 1f, 0f);
        VisualElement park = Oge("harita-nokta");
        park.AddToClassList("harita-nokta--park");
        IsaretSatiri(park, "park", 1f, 0f);
        VisualElement kesif = Oge("harita-nokta");
        kesif.AddToClassList("harita-nokta--ada");
        IsaretSatiri(kesif, "kesif", 1f, 0f);

        ipucuKutusu = kok.Q<VisualElement>("ipucu");
        ipucuKutusu.Clear();
        ipucu = new TusluYazi();
        ipucuKutusu.Add(ipucu);

        aciklamaAcik = PlayerPrefs.GetInt(aciklamaTercihi, 1) != 0;
        AciklamayiGoster();
    }

    void IsSatiri(GorevSimgesi.Tur tur, string anahtar) => Satir(new GorevSimgesi(tur, aciklamaSimgeBoyu), anahtar);

    // Haritadaki işaretin aynısı, hücrenin ortasında; kayma, ortası yukarıda kalan şekiller içindir
    void IsaretSatiri(VisualElement isaret, string anahtar, float boy, float kayma)
    {
        VisualElement hucre = Oge("harita-hucre");
        hucre.style.width = hucre.style.height = aciklamaSimgeBoyu;
        Konumla(isaret, new Vector2(aciklamaSimgeBoyu * 0.5f, aciklamaSimgeBoyu * 0.5f + kayma));
        isaret.style.scale = new Scale(new Vector2(boy, boy));
        hucre.Add(isaret);
        Satir(hucre, anahtar);
    }

    void Satir(VisualElement simge, string anahtar)
    {
        VisualElement satir = Oge("harita-satir");
        satir.Add(simge);
        var ad = new Label(Metinler.Al("harita.aciklama." + anahtar)) { pickingMode = PickingMode.Ignore };
        ad.AddToClassList("harita-satir-ad");
        satir.Add(ad);
        aciklamaSatirlari.Add(satir);
    }

    void AciklamaDegistir()
    {
        aciklamaAcik = !aciklamaAcik;
        PlayerPrefs.SetInt(aciklamaTercihi, aciklamaAcik ? 1 : 0);
        PlayerPrefs.Save();
        AciklamayiGoster();
    }

    void AciklamayiGoster() => aciklamaSatirlari.style.display = aciklamaAcik ? DisplayStyle.Flex : DisplayStyle.None;

    // Kol ya da klavye değişince yazılar yenilenir; aynı değerde TusluYazi bir şey yapmaz
    void IpuclariniYaz()
    {
        bool kol = LeylekGiris.GamepadKullaniliyor;
        aciklamaTusu.Yaz(kol ? "{buttonNorth}" : "{key:l}", tusBoyu, kol);
        ipucu.Yaz(Metinler.Al(kol ? "harita.ipucu.kol" : "harita.ipucu.klavye"), tusBoyu, kol);
    }

    // Termikler bölge sahneleriyle gelebilir; harita her açılışta eksikse yeniden arar
    void TermikleriKur()
    {
        if (termikler.Count > 0 && termikler.TrueForAll(t => t.t != null)) return;
        foreach (var (isaret, _) in termikler) isaret.RemoveFromHierarchy();
        termikler.Clear();
        foreach (Termik t in FindObjectsByType<Termik>(FindObjectsSortMode.None))
        {
            var e = new RuzgarIsareti(ruzgarBoyu);
            isaretKatmani.Insert(0, e);
            termikler.Add((e, t.transform));
        }
    }

    // Görev işaretleri: her açılışta yeniden kurulur; hedefin ve Storky'nin altında durur
    void IsIsaretleriniKur()
    {
        foreach (var (isaret, ad) in isIsaretleri)
        {
            isaret.RemoveFromHierarchy();
            ad.RemoveFromHierarchy();
        }
        isIsaretleri.Clear();
        GorevYonetici.HaritaIsaretleri(isler);

        foreach (GorevYonetici.HaritaIsareti i in isler)
        {
            VisualElement e = Oge("harita-is");
            float boy = IsBoyu(i);
            e.style.width = e.style.height = boy;
            e.style.marginLeft = e.style.marginTop = -boy * 0.5f;
            if (i.takipte) e.Add(Oge("harita-halka"));
            GorevSimgesi.Tur tur = i.emzik ? GorevSimgesi.Tur.Emzik : GorevSimgesi.Turu(i.tur);
            e.Add(new GorevSimgesi(tur, boy));

            var ad = new Label(i.ad) { pickingMode = PickingMode.Ignore };
            ad.AddToClassList("harita-ad");
            ad.AddToClassList("harita-ad--is");
            if (i.takipte) ad.AddToClassList("harita-ad--takip");
            isaretKatmani.Insert(isaretKatmani.IndexOf(hedef), e);
            isaretKatmani.Insert(isaretKatmani.IndexOf(hedef), ad);
            isIsaretleri.Add((e, ad));
        }
    }

    float IsBoyu(GorevYonetici.HaritaIsareti i) => i.emzik ? emzikBoyu : isBoyu;

    // Simgelerin ekrandaki yeri: üst üste binenler birbirini iter, Storky'nin üstünde duran kenara çekilir
    void IsleriYerlestir(Vector2 storkyYeri)
    {
        float boyCarpani = IsBoyCarpani;
        isKonumlari.Clear();
        foreach (GorevYonetici.HaritaIsareti i in isler) isKonumlari.Add(EkranKonumu(new Vector2(i.yer.x, i.yer.z)));
        for (int tur = 0; tur < itmeTuru; tur++)
            for (int a = 0; a < isKonumlari.Count; a++)
            {
                float boyA = IsBoyu(isler[a]) * boyCarpani * (isler[a].takipte ? takipBoyu : 1f);
                for (int b = a + 1; b < isKonumlari.Count; b++)
                {
                    float gereken = (boyA + IsBoyu(isler[b]) * boyCarpani * (isler[b].takipte ? takipBoyu : 1f)) * 0.5f;
                    Vector2 fark = isKonumlari[b] - isKonumlari[a];
                    float uzak = fark.magnitude;
                    if (uzak >= gereken) continue;
                    Vector2 yon = uzak > 0.5f ? fark / uzak : Vector2.right;
                    isKonumlari[a] -= yon * (gereken - uzak) * 0.5f;
                    isKonumlari[b] += yon * (gereken - uzak) * 0.5f;
                }
                Vector2 s = isKonumlari[a] - storkyYeri;
                float sUzak = s.magnitude, sGereken = (boyA + storkyBoyu) * 0.5f;
                if (sUzak < sGereken) isKonumlari[a] = storkyYeri + (sUzak > 0.5f ? s / sUzak : Vector2.up) * sGereken;
            }
    }

    // Uzakta küçük, yaklaşınca tam boy
    float IsBoyCarpani => Mathf.Lerp(0.75f, 1f, Mathf.InverseLerp(0.3f, 0.9f, olcek));

    // İşaretler yerine konur; takip edilen halkalı, büyük ve nabız atar, ötekilerin adı yaklaşınca görünür
    void IsleriCiz(Vector2 storkyYeri)
    {
        IsleriYerlestir(storkyYeri);
        // Gamepad'de yaklaşma seçili noktayla (yoksa ekranın ortasıyla), farede imleçle ölçülür
        Vector2 bakis = !LeylekGiris.GamepadKullaniliyor ? fareYeri : secili != null ? EkranKonumu(secili.Yer) : PencereMerkezi();
        float nabiz = takipBoyu + takipNabzi * Mathf.Sin(Time.unscaledTime * takipNabizHizi);
        for (int n = 0; n < isIsaretleri.Count; n++)
        {
            VisualElement isaret = isIsaretleri[n].isaret;
            GorevYonetici.HaritaIsareti i = isler[n];
            if (i.takipte) isKonumlari[n] = Kenarda(isKonumlari[n]);
            Konumla(isaret, isKonumlari[n]);
            float boy = (i.takipte ? nabiz : 1f) * IsBoyCarpani;
            isaret.style.scale = new Scale(new Vector2(boy, boy));
            DoluYap(isKonumlari[n], IsBoyu(i) * IsBoyCarpani * (i.takipte ? takipBoyu : 1f));
        }
        // Adlar bütün simgelerden sonra: önce takip edilen, sonra yaklaşılan
        for (int gecis = 0; gecis < 2; gecis++)
            for (int n = 0; n < isIsaretleri.Count; n++)
            {
                GorevYonetici.HaritaIsareti i = isler[n];
                if (i.takipte != (gecis == 0)) continue;
                Vector2 e = isKonumlari[n];
                bool adAcik = !string.IsNullOrEmpty(i.ad) && (i.takipte || (e - bakis).sqrMagnitude < isAdiUzakligi * isAdiUzakligi || !i.emzik && olcek >= isAdiOlcegi);
                float aralik = IsBoyu(i) * IsBoyCarpani * 0.5f * (i.takipte ? takipBoyu + takipNabzi : 1f) + (i.takipte ? 12f : 4f);
                Yazi(isIsaretleri[n].ad, adAcik, e, e, aralik, true, i.takipte);
            }
    }

    // Pencerenin dışında kalan önemli işaret kenara çekilir, ok nerede olduğunu gösterir
    Vector2 Kenarda(Vector2 e)
    {
        Vector2 b = PencereBoyu(), o = b * 0.5f;
        // Açıklama kutusu açıksa onun da dışında durur
        float sol = kenarPayi.x + (aciklamaAcik && aciklama.layout.width > 0f ? aciklama.layout.xMax : 0f);
        var ic = new Rect(sol, kenarPayi.y, b.x - kenarPayi.x - sol, b.y - kenarPayi.y - kenarAltPayi);
        bool gorunur = e.x > gorunmePayi && e.y > gorunmePayi && e.x < b.x - gorunmePayi && e.y < b.y - gorunmePayi && !(aciklamaAcik && aciklama.layout.Contains(e));
        if (gorunur || kullanilanOk >= kenarOklari.Count) return e;
        Vector2 yon = e - o;
        float t = Mathf.Min(yon.x > 0f ? (ic.xMax - o.x) / yon.x : yon.x < 0f ? (ic.xMin - o.x) / yon.x : 1f, yon.y > 0f ? (ic.yMax - o.y) / yon.y : yon.y < 0f ? (ic.yMin - o.y) / yon.y : 1f);
        Vector2 yer = o + yon * Mathf.Clamp01(t);
        VisualElement ok = kenarOklari[kullanilanOk++];
        ok.style.display = DisplayStyle.Flex;
        Konumla(ok, yer + yon.normalized * kenarOkUzakligi);
        ok.style.rotate = new Rotate(new Angle(Mathf.Atan2(yon.x, -yon.y) * Mathf.Rad2Deg, AngleUnit.Degree));
        return yer;
    }

    // Açma ve kapama
    void Update()
    {
        if (giristeBekleyenVar && !Mesgul)
        {
            giristeBekleyenVar = false;
            giris.etkin = saklananGirisEtkin;
        }
        if (AyarlarMenusu.Acik || AnaMenu.Acik || CizgiRoman.Acik || Diyalog.Acik || GorevKartlari.Acik || IcMekanGecisi.Mesgul) return;

        var klavye = Keyboard.current;
        var gamepad = Gamepad.current;
        bool ac = (klavye != null && klavye.f3Key.wasPressedThisFrame) || (gamepad != null && gamepad.selectButton.wasPressedThisFrame);
        bool kapat = (klavye != null && klavye.escapeKey.wasPressedThisFrame) || (gamepad != null && (gamepad.buttonEast.wasPressedThisFrame || gamepad.startButton.wasPressedThisFrame));

        if (Acik && (ac || kapat)) { Kapat(); return; }
        if (!Acik && ac && !Mesgul) { Ac(); return; }
        if (!Acik) return;

        Girdi(klavye, gamepad, Time.unscaledDeltaTime);
        Ciz();
    }

    // İlk açılış takılmasın diye uzak ve yakın görünüş ekranın dışında bir kez çizilir (AcilisIsitmasi)
    public System.Collections.IEnumerator Isit()
    {
        if (kok == null || !enabled || Acik) yield break;
        AcilisIsitmasi.DisariAl(kok, true);
        kok.RemoveFromClassList("gizli");
        TermikleriKur();
        IsIsaretleriniKur();
        yield return null;      // pencerenin ölçüsü bir kare sonra belli olur
        foreach (float yakinlik in new[] { EnKucukOlcek(), acilisOlcegi, enBuyukOlcek })
        {
            if (Acik) break;
            olcek = yakinlik;
            Ciz();
            yield return null;
            yield return null;
        }
        AcilisIsitmasi.DisariAl(kok, false);
        if (!Acik) kok.AddToClassList("gizli");
    }

    void Ac()
    {
        Acik = true;
        SesCalar.Cal(SesAdi.Kagit, menu: true);
        if (!giristeBekleyenVar) saklananGirisEtkin = giris.etkin;
        giristeBekleyenVar = false;
        giris.etkin = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        kok.RemoveFromClassList("gizli");
        TermikleriKur();
        IsIsaretleriniKur();
        fareYeri = new Vector2(-10000f, -10000f);
        Vector3 p = IcMekanGecisi.HaritaKonumu(leylek.transform.position);
        merkez = hedefMerkez = new Vector2(p.x, p.z);
        olcek = Mathf.Max(acilisOlcegi, EnKucukOlcek());
        takip = false;
        sonYon = Vector2.zero;
        Sec(EnYakin(merkez, float.MaxValue), false);
        Ciz();
    }

    void Kapat()
    {
        Acik = false;
        SesCalar.Cal(SesAdi.Kagit, 0.7f, 0.9f, menu: true);
        kapanisKaresi = Time.frameCount;
        giristeBekleyenVar = true;
        surukleniyor = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        kok?.AddToClassList("gizli");
    }

    // Girdi
    void Girdi(Keyboard klavye, Gamepad gamepad, float dt)
    {
        // Açıklama kutusu
        if ((gamepad != null && gamepad.buttonNorth.wasPressedThisFrame) || (klavye != null && klavye.lKey.wasPressedThisFrame)) AciklamaDegistir();

        // Yakınlaştırma
        float tetik = 0f;
        if (gamepad != null) tetik += gamepad.rightTrigger.ReadValue() - gamepad.leftTrigger.ReadValue();
        if (klavye != null) tetik += (klavye.eKey.isPressed || klavye.equalsKey.isPressed ? 1f : 0f) - (klavye.qKey.isPressed || klavye.minusKey.isPressed ? 1f : 0f);
        if (Mathf.Abs(tetik) > 0.05f) Yakinlas(Mathf.Exp(tetikHizi * tetik * dt), PencereMerkezi());

        // Storky'ye dön
        if ((gamepad != null && gamepad.rightStickButton.wasPressedThisFrame) || (klavye != null && klavye.cKey.wasPressedThisFrame))
        {
            Vector3 p = IcMekanGecisi.HaritaKonumu(leylek.transform.position);
            hedefMerkez = new Vector2(p.x, p.z);
            takip = true;
        }

        // Kaydırma (sağ çubuk, WASD)
        Vector2 kay = Vector2.zero;
        if (gamepad != null) kay += gamepad.rightStick.ReadValue();
        if (klavye != null) kay += new Vector2((klavye.dKey.isPressed ? 1 : 0) - (klavye.aKey.isPressed ? 1 : 0), (klavye.wKey.isPressed ? 1 : 0) - (klavye.sKey.isPressed ? 1 : 0));
        if (kay.sqrMagnitude > 0.04f)
        {
            takip = false;
            merkez += Vector2.ClampMagnitude(kay, 1f) * (kaydirmaHizi / olcek * dt);
            hedefMerkez = merkez;
        }

        // Seçim (D-pad ve oklar tek basış, sol çubuk tekrarlı)
        Vector2 yon = Vector2.zero;
        if (gamepad != null)
        {
            if (gamepad.dpad.up.wasPressedThisFrame) yon = Vector2.up;
            else if (gamepad.dpad.down.wasPressedThisFrame) yon = Vector2.down;
            else if (gamepad.dpad.left.wasPressedThisFrame) yon = Vector2.left;
            else if (gamepad.dpad.right.wasPressedThisFrame) yon = Vector2.right;
        }
        if (klavye != null && yon == Vector2.zero)
        {
            if (klavye.upArrowKey.wasPressedThisFrame) yon = Vector2.up;
            else if (klavye.downArrowKey.wasPressedThisFrame) yon = Vector2.down;
            else if (klavye.leftArrowKey.wasPressedThisFrame) yon = Vector2.left;
            else if (klavye.rightArrowKey.wasPressedThisFrame) yon = Vector2.right;
        }
        if (yon != Vector2.zero) YondeSec(yon);
        else if (gamepad != null)
        {
            Vector2 cubuk = gamepad.leftStick.ReadValue();
            if (cubuk.magnitude < cubukEsigi) { sonYon = Vector2.zero; tekrarSayaci = 0f; }
            else
            {
                tekrarSayaci -= dt;
                if (sonYon == Vector2.zero || tekrarSayaci <= 0f)
                {
                    tekrarSayaci = sonYon == Vector2.zero ? ilkTekrar : sonrakiTekrar;
                    sonYon = cubuk.normalized;
                    YondeSec(sonYon);
                }
            }
        }

        // Işınlanma
        bool git = (gamepad != null && gamepad.buttonSouth.wasPressedThisFrame) || (klavye != null && (klavye.enterKey.wasPressedThisFrame || klavye.spaceKey.wasPressedThisFrame));
        if (git && secili != null) Isinlan(secili);

        if (takip) merkez = Vector2.Lerp(merkez, hedefMerkez, 1f - Mathf.Exp(-takipHizi * dt));
    }

    // Yön: ekranda yukarı = kuzey. Bakılan yöndeki ±60° içindeki en yakın görünür nokta; yoksa harita o yöne kayar.
    void YondeSec(Vector2 yon)
    {
        Vector2 bas = secili != null ? secili.Yer : merkez;
        Nokta en = null;
        float enPuan = float.MaxValue;
        foreach (Nokta n in noktalar)
        {
            if (n == secili || !Secilebilir(n)) continue;
            Vector2 v = (n.Yer - bas) * olcek;
            float u = v.magnitude;
            if (u < 1f) continue;
            float cos = Vector2.Dot(v / u, yon);
            if (cos < 0.5f) continue;
            float puan = u * (1f + 2f * (1f - cos));
            if (puan < enPuan) { enPuan = puan; en = n; }
        }
        if (en != null) Sec(en, true);
        else
        {
            hedefMerkez = merkez + yon * (PencereBoyu().magnitude * 0.25f / olcek);
            takip = true;
        }
    }

    void Sec(Nokta n, bool kaydir)
    {
        if (secili != null)
        {
            secili.isaret.RemoveFromClassList("harita-nokta--secili");
            secili.yazi.RemoveFromClassList("harita-ad--secili");
        }
        secili = n;
        yazilanUzaklik = -1;
        if (n == null) return;
        n.isaret.AddToClassList("harita-nokta--secili");
        n.yazi.AddToClassList("harita-ad--secili");
        n.isaret.BringToFront();
        n.yazi.BringToFront();
        storky.BringToFront();      // seçili nokta Storky'yi örtmesin
        seciliYazi.text = n.v.ad;
        if (!kaydir) return;

        // Seçilen nokta pencerenin orta %70'inin dışındaysa harita ona kayar
        Vector2 boy = PencereBoyu();
        Vector2 e = EkranKonumu(n.Yer);
        if (e.x < boy.x * 0.15f || e.x > boy.x * 0.85f || e.y < boy.y * 0.15f || e.y > boy.y * 0.85f)
        {
            hedefMerkez = n.Yer;
            takip = true;
        }
    }

    bool Secilebilir(Nokta n) => n.v.tur != "park" || olcek >= bolgeAdiOlcegi;

    Nokta EnYakin(Vector2 yer, float enFazla)
    {
        Nokta en = null;
        float enD = enFazla;
        foreach (Nokta n in noktalar)
        {
            if (!Secilebilir(n)) continue;
            float d = Vector2.Distance(n.Yer, yer);
            if (d < enD) { enD = d; en = n; }
        }
        return en;
    }

    // Fare: sürükle kaydırır, tık seçer, seçili noktaya tık ışınlar, tekerlek imlecin altına yakınlaşır
    void BasildiFare(PointerDownEvent e)
    {
        if (e.button != 0) return;
        surukleniyor = true;
        surukleOldu = false;
        surukleBas = e.localPosition;
        surukleMerkez = merkez;
        pencere.CapturePointer(e.pointerId);
    }

    void KaydiFare(PointerMoveEvent e)
    {
        fareYeri = e.localPosition;
        if (!surukleniyor) return;
        Vector2 fark = (Vector2)e.localPosition - surukleBas;
        if (fark.magnitude > 6f) surukleOldu = true;
        if (!surukleOldu) return;
        takip = false;
        merkez = hedefMerkez = surukleMerkez + new Vector2(-fark.x, fark.y) / olcek;
    }

    void BirakildiFare(PointerUpEvent e)
    {
        if (!surukleniyor) return;
        surukleniyor = false;
        pencere.ReleasePointer(e.pointerId);
        if (surukleOldu) return;
        Nokta n = EnYakin(DunyaKonumu(e.localPosition), tiklamaYaricapi / olcek);
        if (n == null) return;
        if (n == secili) Isinlan(n);
        else Sec(n, false);
    }

    void TekerlekFare(WheelEvent e)
    {
        Yakinlas(Mathf.Exp(-e.delta.y * 0.12f), e.localMousePosition);
        e.StopPropagation();
    }

    void Yakinlas(float carpan, Vector2 ekranNoktasi)
    {
        Vector2 once = DunyaKonumu(ekranNoktasi);
        olcek = Mathf.Clamp(olcek * carpan, EnKucukOlcek(), enBuyukOlcek);
        Vector2 sonra = DunyaKonumu(ekranNoktasi);
        merkez += once - sonra;
        hedefMerkez += once - sonra;
    }

    // Dönüşümler (ekran: pencere pikseli, y aşağı; dünya: x doğu, z kuzey)
    Vector2 PencereBoyu()
    {
        Rect r = pencere.contentRect;
        return float.IsNaN(r.width) || r.width < 1f ? new Vector2(1920f, 1080f) : r.size;
    }

    Vector2 PencereMerkezi() => PencereBoyu() * 0.5f;

    // En uzak görünüş: bütün adalar pencereyi doldurur, dünyanın dışı görünmez
    float EnKucukOlcek()
    {
        if (adalarKutusu.width <= 0f)
        {
            float x0 = float.MaxValue, z0 = float.MaxValue, x1 = float.MinValue, z1 = float.MinValue;
            foreach (Parca p in veri.parcalar)
            {
                if (p.ad == "Dunya") continue;
                x0 = Mathf.Min(x0, p.kutu[0]); z0 = Mathf.Min(z0, p.kutu[1]);
                x1 = Mathf.Max(x1, p.kutu[2]); z1 = Mathf.Max(z1, p.kutu[3]);
            }
            adalarKutusu = Rect.MinMaxRect(x0 - dunyaPayi.x, z0 - dunyaPayi.y, x1 + dunyaPayi.z, z1 + dunyaPayi.w);
        }
        Vector2 boy = PencereBoyu();
        float adalar = Mathf.Min(boy.x / adalarKutusu.width, boy.y / adalarKutusu.height);
        return Mathf.Max(adalar, boy.x / (veri.dunya[2] - veri.dunya[0]), boy.y / (veri.dunya[3] - veri.dunya[1]));
    }
    Rect adalarKutusu;

    Vector2 EkranKonumu(Vector2 d)
    {
        Vector2 b = PencereBoyu();
        return new Vector2(b.x * 0.5f + (d.x - merkez.x) * olcek, b.y * 0.5f - (d.y - merkez.y) * olcek);
    }

    Vector2 DunyaKonumu(Vector2 e)
    {
        Vector2 b = PencereBoyu();
        return new Vector2(merkez.x + (e.x - b.x * 0.5f) / olcek, merkez.y - (e.y - b.y * 0.5f) / olcek);
    }

    // Çizim
    void Ciz()
    {
        // En uzakta adalar ortalanır; yaklaştıkça bütün dünya gezilir ama dışı görünmez
        Vector2 yarim = PencereBoyu() * 0.5f / olcek;
        float enKucuk = EnKucukOlcek(), serbest = Mathf.InverseLerp(enKucuk, enKucuk * serbestCarpani, olcek);
        merkez.x = Sinirla(merkez.x, Mathf.Lerp(adalarKutusu.xMin, veri.dunya[0], serbest), Mathf.Lerp(adalarKutusu.xMax, veri.dunya[2], serbest), yarim.x, veri.dunya[0], veri.dunya[2]);
        merkez.y = Sinirla(merkez.y, Mathf.Lerp(adalarKutusu.yMin, veri.dunya[1], serbest), Mathf.Lerp(adalarKutusu.yMax, veri.dunya[3], serbest), yarim.y, veri.dunya[1], veri.dunya[3]);

        Vector2 sol = EkranKonumu(new Vector2(veri.dunya[0], veri.dunya[3]));
        resimKatmani.style.left = sol.x;
        resimKatmani.style.top = sol.y;
        resimKatmani.style.scale = new Scale(new Vector3(olcek, olcek, 1f));
        bool adaResmi = olcek >= adaResmiOlcegi;
        foreach (VisualElement e in adaResimleri) e.style.display = adaResmi ? DisplayStyle.Flex : DisplayStyle.None;

        doluYerler.Clear();
        foreach (VisualElement kutu in new[] { aciklama, baslikKutusu, ipucuKutusu }) if (kutu.layout.width > 0f) doluYerler.Add(kutu.layout);
        kullanilanOk = 0;

        float ruzgarOlcegi = IsBoyCarpani;
        foreach (var (isaret, t) in termikler)
        {
            bool gorunur = t != null && olcek >= bolgeAdiOlcegi;      // uzakta işlerin üstüne binmesin
            isaret.style.display = gorunur ? DisplayStyle.Flex : DisplayStyle.None;
            if (!gorunur) continue;
            Konumla(isaret, EkranKonumu(new Vector2(t.position.x, t.position.z)));
            isaret.style.scale = new Scale(new Vector2(ruzgarOlcegi, ruzgarOlcegi));
        }

        // Storky, aktif görevin hedefi ve işler: önce simgeler yerini alır, adlar kalan boşluğa yazılır
        Vector3 p = IcMekanGecisi.HaritaKonumu(leylek.transform.position);
        Vector2 storkyYeri = Kenarda(EkranKonumu(new Vector2(p.x, p.z)));
        Konumla(storky, storkyYeri);
        storky.Yon(leylek.transform.eulerAngles.y, kamera.transform.eulerAngles.y);
        DoluYap(storkyYeri, storkyBoyu);

        bool hedefVar = GorevYonetici.HaritaHedefi(out Vector3 h);
        foreach (GorevYonetici.HaritaIsareti i in isler) if (i.takipte && (i.yer - h).sqrMagnitude < AyniYer * AyniYer) hedefVar = false;
        hedef.style.display = hedefVar ? DisplayStyle.Flex : DisplayStyle.None;
        if (hedefVar)
        {
            Vector2 e = Kenarda(EkranKonumu(new Vector2(h.x, h.z)));
            Konumla(hedef, e);
            DoluYap(e, 40f);
        }

        IsleriCiz(storkyYeri);
        for (int i = kullanilanOk; i < kenarOklari.Count; i++) kenarOklari[i].style.display = DisplayStyle.None;

        // Adlar: ada, seçili nokta, keşif adası, bölge, park. Sonraki öncekinin üstüne binecekse gizlenir
        bool buyukAd = olcek < adaAdiOlcegi;
        foreach (var (yazi, yer) in adaYazilari) Yazi(yazi, buyukAd, EkranKonumu(yer), EkranKonumu(yer), 0f, true, true);
        for (int sira = 0; sira < 4; sira++)
            foreach (Nokta n in noktalar)
            {
                bool secim = n == secili;
                if ((secim ? 0 : n.v.tur == "kesif" ? 1 : n.v.tur == "park" ? 3 : 2) != sira) continue;
                bool gorunur = secim || olcek >= (n.v.tur == "park" ? parkOlcegi : bolgeAdiOlcegi);
                Vector2 e = EkranKonumu(n.Yer);
                n.isaret.style.display = gorunur ? DisplayStyle.Flex : DisplayStyle.None;
                Konumla(n.isaret, e);
                bool kiyida = n.v.tur == "kesif";
                Yazi(n.yazi, gorunur || kiyida, kiyida ? EkranKonumu(new Vector2(n.v.x, n.guney)) : e, kiyida ? EkranKonumu(new Vector2(n.v.x, n.kuzey)) : e, kiyida ? 4f : secim ? 17f : 10f, false, false);
            }

        IpuclariniYaz();
        BasligiYaz(p);
    }

    // Üstteki başlık: seçili yer ve Storky'ye uzaklığı
    void BasligiYaz(Vector3 storkyYeri)
    {
        baslikKutusu.style.display = secili != null ? DisplayStyle.Flex : DisplayStyle.None;
        if (secili == null) return;
        int metre = Mathf.RoundToInt(Vector2.Distance(secili.Yer, new Vector2(storkyYeri.x, storkyYeri.z)) / 10f) * 10;
        if (metre == yazilanUzaklik) return;
        yazilanUzaklik = metre;
        seciliYazi.text = secili.v.ad;
        string uzaklik = metre < 1000 ? metre + " m" : (metre / 1000f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " km";
        uzaklikYazi.text = string.Format(Metinler.Al("harita.uzaklik"), uzaklik);
    }

    // Görünen parça [enAz, enCok] içinde kalır; sığmıyorsa ortalanır, dünyanın dışına taşmaz
    static float Sinirla(float v, float enAz, float enCok, float yarim, float dunyaAz, float dunyaCok)
    {
        v = enCok - enAz <= yarim * 2f ? (enAz + enCok) * 0.5f : Mathf.Clamp(v, enAz + yarim, enCok - yarim);
        return dunyaCok - dunyaAz <= yarim * 2f ? (dunyaAz + dunyaCok) * 0.5f : Mathf.Clamp(v, dunyaAz + yarim, dunyaCok - yarim);
    }

    void DoluYap(Vector2 orta, float boy) => doluYerler.Add(new Rect(orta.x - boy * 0.5f, orta.y - boy * 0.5f, boy, boy));

    static void Konumla(VisualElement e, Vector2 ekran)
    {
        e.style.left = ekran.x;
        e.style.top = ekran.y;
    }

    // Ad, yatayda ortalı: önce noktanın altına, sığmazsa üstüne yazılır (ustte ise tersi); ikisi de doluysa gizlenir (zorunlu olan yine yazılır)
    void Yazi(Label y, bool gorunur, Vector2 altYer, Vector2 ustYer, float aralik, bool ustte, bool zorunlu)
    {
        y.style.display = gorunur ? DisplayStyle.Flex : DisplayStyle.None;
        if (!gorunur) return;
        float gen = y.resolvedStyle.width, boy = y.resolvedStyle.height;
        if (float.IsNaN(gen) || gen < 1f) { y.style.visibility = Visibility.Hidden; return; }      // ölçüsü bir kare sonra belli olur
        var alt = new Rect(altYer.x - gen * 0.5f, altYer.y + aralik, gen, boy);
        var ust = new Rect(ustYer.x - gen * 0.5f, ustYer.y - aralik - boy, gen, boy);
        Rect ilk = ustte ? ust : alt, ikinci = ustte ? alt : ust;
        // Zorunlu ad iki yere de sığmıyorsa engelin üstüne çıkar
        if (zorunlu && !Bos(ust) && !Bos(alt)) for (int i = 0; i < 6 && !Bos(ilk); i++) ilk.y -= boy * 0.4f;
        bool ilkBos = Bos(ilk), sigar = ilkBos || Bos(ikinci) || zorunlu;
        Rect yer = ilkBos || !Bos(ikinci) ? ilk : ikinci;
        y.style.visibility = sigar ? Visibility.Visible : Visibility.Hidden;
        if (!sigar) return;
        y.style.left = yer.x;
        y.style.top = yer.y;
        doluYerler.Add(yer);
    }

    bool Bos(Rect r)
    {
        foreach (Rect d in doluYerler) if (d.Overlaps(r)) return false;
        return true;
    }

    // Yazı noktanın altında, yatayda ortalı
    static void Yazi(Label y, Vector2 ekran)
    {
        float gen = y.resolvedStyle.width;
        y.style.left = ekran.x - (float.IsNaN(gen) ? 0f : gen * 0.5f);
        y.style.top = ekran.y;
    }

    // Işınlanma
    void Isinlan(Nokta n)
    {
        if (!Acik) return;
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();   // zemin aranmadan önce dünya açılır
        if (!ZeminAra(n.Yer, out Vector3 konum))
        {
            Debug.LogWarning("HaritaEkrani: uygun zemin bulunamadı: " + n.v.ad, this);
            SesCalar.MenuSesi(SesAdi.Yapilamaz);
            return;
        }

        float yaw = 0f;
        if (adaMerkezleri.TryGetValue(n.v.ada, out Vector2 adaMerkezi))
        {
            Vector2 yon = adaMerkezi - new Vector2(konum.x, konum.z);
            if (yon.sqrMagnitude > 25f) yaw = Mathf.Atan2(yon.x, yon.y) * Mathf.Rad2Deg;
        }
        leylek.Isinla(konum, yaw);
        kamera.IsinlanmayaUy(yaw);
        saklananGirisEtkin = true;
        Kapat();
    }

    // Noktadan dışa doğru halkalarla ilk düz ve kuru zemini arar
    bool ZeminAra(Vector2 yer, out Vector3 konum)
    {
        for (float r = 0f; r <= aramaYaricapi; r += aramaAdimi)
        {
            int adet = r == 0f ? 1 : Mathf.CeilToInt(2f * Mathf.PI * r / aramaAdimi);
            for (int i = 0; i < adet; i++)
            {
                float aci = i * 2f * Mathf.PI / adet;
                var bas = new Vector3(yer.x + Mathf.Cos(aci) * r, isinYuksekligi, yer.y + Mathf.Sin(aci) * r);
                if (!Physics.Raycast(bas, Vector3.down, out RaycastHit hit, isinYuksekligi * 2f, leylek.carpismaKatmanlari, QueryTriggerInteraction.Ignore)) continue;
                if (hit.collider.gameObject.layer == leylek.suKatmani) continue;
                if (hit.point.y < leylek.denizSeviyesi + enAzYukseklik || hit.normal.y < enAzDuzluk) continue;
                konum = hit.point;
                return true;
            }
        }
        konum = default;
        return false;
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

// Geçici gösterge: stamina göstergesi, etkileşim noktaları ve yazısı, kapaklanma kararması ve geliştirme bilgisi (F2 açar/kapar).
// UI Toolkit ile çizilir (Oturum 33'te IMGUI'den taşındı); görsel ağaç kodla kurulur. Aynı nesnede UIDocument gerekir;
// panel ayarlarının sıralaması menü panellerinin altında olmalı. Panel 1080p'ye göre ölçeklenir (PanelAyarlari), bu yüzden
// bütün boyutlar "1080p pikseli"dir; panel başka bir yükseklikteyse oran kendiliğinden uygulanır.
// Gerçek arayüz yapılınca yerini o alır.
[RequireComponent(typeof(UIDocument))]
[DefaultExecutionOrder(1000)]
public class LeylekHud : MonoBehaviour
{
    // Bağlantılar
    public LeylekHareket leylek;
    public LeylekStamina stamina;

    // Stamina göstergesi (Safa, Oturum 29): Zelda gibi leyleğin yanında yuvarlak; yeşil, üç vuruşun altı sarı, bir vuruşun altı kırmızı.
    // Ekranın üstüne çizilir (hiçbir şeyin arkasında kalmaz); leyleğin sol üstünde (Zelda gibi), kamera açısına göre yer değiştirir.
    // Görünüş (Safa, Oturum 29, Zelda görseliyle): kalın, içi dolu halka, ortada küçük delik; kenarlar düz ince koyu çizgi,
    // ışıltı yok; dolgu parlak metal gibi (üstte keskin parlama, altta koyu yansıma). Adrenalin okları altın sarısı, aynı metal.
    [Header("Stamina göstergesi")]
    public Color yesil = new Color(0.3f, 1f, 0.18f);
    public Color sari = new Color(1f, 0.86f, 0.08f);
    public Color kirmizi = new Color(1f, 0.2f, 0.15f);
    [Tooltip("Fizzberry: sınırsız stamina.")]
    public Color mor = new Color(0.78f, 0.28f, 1f);
    // Malzeme: halka dolgusu ve okların görünüşü (Safa seçecek, Oturum 29)
    public enum Malzeme { Duz, Toon, Jel, AcikMetal, Cam, Neon, Metal }
    [Tooltip("Gösterge ve okların malzemesi.")]
    public Malzeme malzeme = Malzeme.Toon;   // Safa seçti: çizgi film (Oturum 29)
    public float doluGizlemeSuresi = 1.5f;
    [Tooltip("Göstergenin yarıçapı (1080p ekranda piksel).")]
    public float yaricap = 24f;
    [Tooltip("Göstergenin leyleğin merkezinden uzaklığı (m): sola ve yukarı.")]
    public Vector2 dunyaUzakligi = new Vector2(0.4f, 1.2f);
    [Tooltip("Stamina yetmeyince kırmızı yanıp sönme süresi (sn).")]
    public float yetersizSuresi = 1f;
    [Tooltip("Yer etkisi (yere yakın hızlı dolum) oklarının rengi: altın sarısı.")]
    public Color okRengi = new Color(1f, 0.8f, 0.06f);

    // Geliştirme bilgisi
    [Header("Geliştirme")]
    [Tooltip("Sol üstteki geliştirme bilgisi; F2 açar/kapar. Test sürümünde açık başlar (Safa, Oturum 35).")]
    public bool bilgiGoster = true;

    // Stamina göstergesi durumu
    Texture2D okDoku;
    Malzeme okMalzeme;
    float doluSure;
    Texture2D halkaDoku;
    Color32[] halkaPiksel;
    float[] halkaAci, halkaKeskinlik;   // piksel başına: tepeden saat yönünde açı (0..1) ve dolgu sınırının keskinliği
    readonly Dictionary<(Color, bool, Malzeme), (Color32[] bos, Color32[] dolu)> halkaKaliplari = new Dictionary<(Color, bool, Malzeme), (Color32[] bos, Color32[] dolu)>();
    float sonOran = -1f;
    Malzeme halkaMalzeme;
    Color sonRenk;
    bool sonYanip;
    Vector2 halkaKonum;
    bool halkaKonumVar, halkaAcik, oklarAcik;
    float gorunurluk;
    const int halkaBoyu = 160;
    LeylekEtkilesim etkilesim;

    // Görsel ağaç
    VisualElement kok, halkaOgesi, karartmaOgesi, noktaKabi;
    readonly VisualElement[] okOgeleri = new VisualElement[2];
    Label bilgiYazisi;
    float panelOlcek;   // panel yüksekliği / 1080

    // Etkileşim noktaları havuzu: her nokta bir dış halka ve içinde bir iç nokta
    const int noktaBaslangicSayisi = 16;
    readonly List<VisualElement> noktaDisleri = new List<VisualElement>();
    readonly List<VisualElement> noktaIcleri = new List<VisualElement>();
    int noktaKullanilan;

    // Etkileşim tuşu kutusu
    VisualElement etkilesimKap, etkilesimKutu, tusKutu, tusSekilOgesi;
    Label tusYazisi, etkilesimYazisi;
    readonly Texture2D[] psSekilleri = new Texture2D[4];   // PlayStation tuş şekilleri; bir kez çizilip saklanır
    string sonEtkilesimYazi, sonTusAdi;
    Tuslar.TusSekli sonTusSekli = Tuslar.TusSekli.Yok;
    bool sonGamepad;
    float sonTusKontrol = -10f;
    float etkilesimOlcek = -1f;
    bool etkilesimGorunur;

    // F2 bilgisi: metin 0,1 sn'de bir yenilenir
    float sonBilgiZamani = -10f;
    bool bilgiGorunur;

    // Renk sabitleri
    static readonly Color koyuRenk = new Color(0.08f, 0.1f, 0.14f);
    static readonly Color kremRenk = new Color(1f, 0.97f, 0.9f);

    void Awake()
    {
        if (leylek == null) leylek = FindAnyObjectByType<LeylekHareket>();
        if (stamina == null && leylek != null) stamina = leylek.GetComponent<LeylekStamina>();
        if (leylek != null) etkilesim = leylek.GetComponent<LeylekEtkilesim>();
        // Halkanın bütün renkleri açılışta boyanır; oyun sırasında yalnız karıştırılır
        HalkaKalibi(yesil, false);
        HalkaKalibi(sari, false);
        HalkaKalibi(kirmizi, false);
        HalkaKalibi(kirmizi, true);
        HalkaKalibi(mor, false);
    }

    void OnEnable()
    {
        AgaciKur(GetComponent<UIDocument>().rootVisualElement);
    }

    void OnDisable()
    {
        if (kok != null) kok.RemoveFromHierarchy();
        kok = null;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.f2Key.wasPressedThisFrame) bilgiGoster = !bilgiGoster;
        if (stamina != null) doluSure = stamina.Oran >= 1f ? doluSure + Time.deltaTime : 0f;
    }

    // Çizim işleri kare sonunda yapılır (kamera hareketinden sonra)
    void LateUpdate()
    {
        if (kok == null) return;
        if (leylek == null || AyarlarMenusu.Acik || HaritaEkrani.Acik || AnaMenu.Acik || CizgiRoman.Acik || Diyalog.Acik || HataBildirimi.Acik)
        {
            kok.style.display = DisplayStyle.None;
            return;
        }
        VisualElement panelKoku = kok.parent ?? kok;   // gizli öğenin boyutu sıfır olur; ölçü panel kökünden alınır
        float yukseklik = panelKoku.layout.height, genislik = panelKoku.layout.width;
        if (float.IsNaN(yukseklik) || yukseklik <= 1f || float.IsNaN(genislik) || genislik <= 1f || Screen.height <= 0)
        {
            kok.style.display = DisplayStyle.None;   // panel henüz yerleşmedi
            return;
        }
        kok.style.display = DisplayStyle.Flex;
        panelOlcek = yukseklik / 1080f;
        float ekranOrani = yukseklik / Screen.height;   // ekran pikseli -> panel birimi
        if (!Mathf.Approximately(panelOlcek, etkilesimOlcek)) EtkilesimOlcekle(panelOlcek);

        StaminaGuncelle(panelOlcek, genislik, yukseklik, ekranOrani);
        BilgiGuncelle();
        EtkilesimNoktalariGuncelle(panelOlcek, ekranOrani);
        EtkilesimGuncelle(panelOlcek);

        // Kararma (kapaklanma ve kapı geçişi)
        IcMekanGecisi gecis = IcMekanGecisi.Aktif;
        float karartma = Mathf.Max(leylek.Karartma, gecis != null ? gecis.Karartma : 0f);
        if (karartma > 0f)
        {
            karartmaOgesi.style.display = DisplayStyle.Flex;
            karartmaOgesi.style.backgroundColor = new Color(0f, 0f, 0f, karartma);
        }
        else karartmaOgesi.style.display = DisplayStyle.None;
    }

    // Görsel ağaç kurulumu

    void AgaciKur(VisualElement belgeKoku)
    {
        kok = new VisualElement { name = "leylekHud", pickingMode = PickingMode.Ignore };
        Doldur(kok);
        kok.style.display = DisplayStyle.None;
        belgeKoku.Add(kok);

        // Stamina halkası ve okları
        halkaOgesi = YeniOge(kok);
        halkaOgesi.style.display = DisplayStyle.None;
        halkaOgesi.style.backgroundSize = new BackgroundSize(Length.Percent(100f), Length.Percent(100f));
        for (int i = 0; i < okOgeleri.Length; i++)
        {
            VisualElement ok = YeniOge(kok);
            ok.style.display = DisplayStyle.None;
            ok.style.backgroundSize = new BackgroundSize(Length.Percent(100f), Length.Percent(100f));
            okOgeleri[i] = ok;
        }

        // F2 bilgisi
        bilgiYazisi = new Label { pickingMode = PickingMode.Ignore, enableRichText = true };
        bilgiYazisi.style.position = Position.Absolute;
        bilgiYazisi.style.left = 0f;
        bilgiYazisi.style.top = 0f;
        bilgiYazisi.style.whiteSpace = WhiteSpace.Normal;
        bilgiYazisi.style.unityTextAlign = TextAnchor.UpperLeft;
        bilgiYazisi.style.color = Color.white;
        bilgiYazisi.style.marginLeft = bilgiYazisi.style.marginRight = bilgiYazisi.style.marginTop = bilgiYazisi.style.marginBottom = 0f;
        bilgiYazisi.style.paddingLeft = bilgiYazisi.style.paddingRight = 3f;
        bilgiYazisi.style.paddingTop = 1f;
        bilgiYazisi.style.paddingBottom = 2f;
        bilgiYazisi.style.display = DisplayStyle.None;
        kok.Add(bilgiYazisi);
        bilgiGorunur = false;
        sonBilgiZamani = -10f;

        // Etkileşim noktaları (havuz)
        noktaKabi = YeniOge(kok);
        Doldur(noktaKabi);
        noktaDisleri.Clear();
        noktaIcleri.Clear();
        noktaKullanilan = 0;
        for (int i = 0; i < noktaBaslangicSayisi; i++) NoktaOgesiEkle();

        // Etkileşim tuşu kutusu: kap yatayda ortalar, kutu içeriğine göre genişler
        etkilesimKap = YeniOge(kok);
        etkilesimKap.style.left = 0f;
        etkilesimKap.style.right = 0f;
        etkilesimKap.style.top = Length.Percent(78f);
        etkilesimKap.style.flexDirection = FlexDirection.Row;
        etkilesimKap.style.justifyContent = Justify.Center;
        etkilesimKap.style.display = DisplayStyle.None;

        etkilesimKutu = new VisualElement { pickingMode = PickingMode.Ignore };
        etkilesimKutu.style.flexDirection = FlexDirection.Row;
        etkilesimKutu.style.alignItems = Align.Center;
        etkilesimKutu.style.backgroundColor = new Color(koyuRenk.r, koyuRenk.g, koyuRenk.b, 0.8f);
        etkilesimKap.Add(etkilesimKutu);

        tusKutu = new VisualElement { pickingMode = PickingMode.Ignore };
        tusKutu.style.alignItems = Align.Center;
        tusKutu.style.justifyContent = Justify.Center;
        tusKutu.style.flexShrink = 0f;
        tusKutu.style.backgroundColor = kremRenk;
        etkilesimKutu.Add(tusKutu);

        tusYazisi = YaziOlustur(koyuRenk);
        tusKutu.Add(tusYazisi);
        tusSekilOgesi = new VisualElement { pickingMode = PickingMode.Ignore };
        tusSekilOgesi.style.width = Length.Percent(100f);
        tusSekilOgesi.style.height = Length.Percent(100f);
        tusSekilOgesi.style.backgroundSize = new BackgroundSize(Length.Percent(100f), Length.Percent(100f));
        tusSekilOgesi.style.display = DisplayStyle.None;
        tusKutu.Add(tusSekilOgesi);

        etkilesimYazisi = YaziOlustur(kremRenk);
        etkilesimKutu.Add(etkilesimYazisi);

        etkilesimOlcek = -1f;
        etkilesimGorunur = false;
        sonEtkilesimYazi = null;
        sonTusAdi = null;
        sonTusSekli = Tuslar.TusSekli.Yok;
        sonTusKontrol = -10f;

        // Kararma en üstte
        karartmaOgesi = YeniOge(kok);
        Doldur(karartmaOgesi);
        karartmaOgesi.style.display = DisplayStyle.None;
        halkaKonumVar = halkaAcik = oklarAcik = false;
        sonOran = -1f;   // yeni ağaçta halka dokusu yeniden bağlanır
    }

    VisualElement YeniOge(VisualElement ebeveyn)
    {
        var o = new VisualElement { pickingMode = PickingMode.Ignore };
        o.style.position = Position.Absolute;
        ebeveyn.Add(o);
        return o;
    }

    static void Doldur(VisualElement o)
    {
        o.style.position = Position.Absolute;
        o.style.left = 0f;
        o.style.top = 0f;
        o.style.right = 0f;
        o.style.bottom = 0f;
    }

    static Label YaziOlustur(Color renk)
    {
        var l = new Label { pickingMode = PickingMode.Ignore };
        l.style.color = renk;
        l.style.unityFontStyleAndWeight = FontStyle.Bold;
        l.style.unityTextAlign = TextAnchor.MiddleCenter;
        l.style.whiteSpace = WhiteSpace.NoWrap;
        l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0f;
        l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0f;
        return l;
    }

    void NoktaOgesiEkle()
    {
        var dis = new VisualElement { pickingMode = PickingMode.Ignore };
        dis.style.position = Position.Absolute;
        dis.style.left = 0f;
        dis.style.top = 0f;
        dis.style.alignItems = Align.Center;
        dis.style.justifyContent = Justify.Center;
        dis.style.display = DisplayStyle.None;
        var ic = new VisualElement { pickingMode = PickingMode.Ignore };
        dis.Add(ic);
        noktaKabi.Add(dis);
        noktaDisleri.Add(dis);
        noktaIcleri.Add(ic);
    }

    static void Yuvarlat(VisualElement o, float yaricap)
    {
        o.style.borderTopLeftRadius = yaricap;
        o.style.borderTopRightRadius = yaricap;
        o.style.borderBottomLeftRadius = yaricap;
        o.style.borderBottomRightRadius = yaricap;
    }

    // Etkileşim noktaları (Safa, Oturum 33): yaklaşınca nesnenin üstünde küçük bir nokta belirir, tuş yazmaz.
    // Arada engel varsa görünmez; etkileşime geçilebilecek yerde biraz büyür.
    void EtkilesimNoktalariGuncelle(float olcek, float ekranOrani)
    {
        int kullanilan = 0;
        Camera kam = Camera.main;
        if (kam != null)
        {
            List<EtkilesimNoktasi> liste = EtkilesimNoktasi.Acik;
            for (int i = 0; i < liste.Count; i++)
            {
                EtkilesimNoktasi n = liste[i];
                Vector3 p = n.SimgeKonumu;
                Vector3 e = kam.WorldToScreenPoint(p);
                bool ekranda = e.z > 0f && e.x > 0f && e.x < Screen.width && e.y > 0f && e.y < Screen.height;
                bool goster = ekranda && n.Kullanilabilir && Vector3.Distance(leylek.transform.position, p) < n.simgeMesafesi
                              && !Physics.Linecast(kam.transform.position, p, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
                n.simgeGorunurluk = Mathf.MoveTowards(n.simgeGorunurluk, goster ? 1f : 0f, Time.unscaledDeltaTime * 5f);
                if (n.simgeGorunurluk <= 0f || e.z <= 0f) continue;

                bool yakin = etkilesim != null && etkilesim.Yakindaki == n;
                if (kullanilan >= noktaDisleri.Count) NoktaOgesiEkle();
                NoktaGuncelle(kullanilan, new Vector2(e.x * ekranOrani, (Screen.height - e.y) * ekranOrani), (yakin ? 20f : 14f) * olcek, n.simgeGorunurluk);
                kullanilan++;
            }
        }
        for (int i = kullanilan; i < noktaKullanilan; i++) noktaDisleri[i].style.display = DisplayStyle.None;
        noktaKullanilan = kullanilan;
    }

    // Açık renk nokta, çevresinde ince koyu halka (her zeminde seçilsin)
    void NoktaGuncelle(int sira, Vector2 m, float cap, float a)
    {
        float dis = cap * 1.5f;
        VisualElement d = noktaDisleri[sira], ic = noktaIcleri[sira];
        d.style.display = DisplayStyle.Flex;
        d.style.width = dis;
        d.style.height = dis;
        d.style.translate = new Translate(m.x - dis * 0.5f, m.y - dis * 0.5f);
        d.style.backgroundColor = new Color(0.08f, 0.1f, 0.14f, 0.6f * a);
        Yuvarlat(d, dis * 0.5f);
        ic.style.width = cap;
        ic.style.height = cap;
        ic.style.backgroundColor = new Color(1f, 0.97f, 0.9f, a);
        Yuvarlat(ic, cap * 0.5f);
    }

    // Etkileşim yazısı: ekranın alt ortasında koyu şerit; solda tuş, sağda ne yapacağı (ör. "F  Enter").
    // Tuş kullanılan cihaza göredir: klavye, Xbox, PlayStation (şekliyle) ya da Nintendo.
    void EtkilesimGuncelle(float olcek)
    {
        bool yakinVar = etkilesim != null && etkilesim.Yakindaki != null;
        if (!yakinVar)
        {
            if (etkilesimGorunur) { etkilesimKap.style.display = DisplayStyle.None; etkilesimGorunur = false; }
            return;
        }
        if (!etkilesimGorunur) { etkilesimKap.style.display = DisplayStyle.Flex; etkilesimGorunur = true; sonTusKontrol = -10f; }

        // Yazı: yalnızca değişince
        string yazi = Metinler.Al(etkilesim.Yakindaki.YaziAnahtari);
        if (!string.Equals(yazi, sonEtkilesimYazi))
        {
            sonEtkilesimYazi = yazi;
            etkilesimYazisi.text = yazi;
        }

        // Tuş adı Tuslar.Ad her çağrıda string üretir; bu yüzden aralıklı bakılır (kol/tuş değişimi bir an gecikebilir)
        bool gamepad = LeylekGiris.GamepadKullaniliyor;
        if (gamepad != sonGamepad || Time.unscaledTime - sonTusKontrol > 0.25f)
        {
            sonTusKontrol = Time.unscaledTime;
            sonGamepad = gamepad;
            Tuslar.Cihaz cihaz = gamepad ? Tuslar.Cihaz.Gamepad : Tuslar.Cihaz.KlavyeFare;
            string tus = Tuslar.Ad(Tuslar.Islem.Etkilesim, cihaz);
            Tuslar.TusSekli sekil = gamepad ? Tuslar.Sekil(Tuslar.Islem.Etkilesim) : Tuslar.TusSekli.Yok;
            if (!string.Equals(tus, sonTusAdi) || sekil != sonTusSekli)
            {
                sonTusAdi = tus;
                sonTusSekli = sekil;
                TusGoster(tus, sekil, olcek);
            }
        }
    }

    // Tuş kutusunun içeriği: PlayStation şekli ya da yazı
    void TusGoster(string tus, Tuslar.TusSekli sekil, float olcek)
    {
        Texture2D doku = PsSekli(sekil);
        if (doku != null)
        {
            tusYazisi.style.display = DisplayStyle.None;
            tusSekilOgesi.style.display = DisplayStyle.Flex;
            tusSekilOgesi.style.backgroundImage = new StyleBackground(doku);
            tusKutu.style.width = 44f * olcek;
            tusKutu.style.paddingLeft = 0f;
            tusKutu.style.paddingRight = 0f;
        }
        else
        {
            tusSekilOgesi.style.display = DisplayStyle.None;
            tusYazisi.style.display = DisplayStyle.Flex;
            tusYazisi.text = tus;
            tusKutu.style.width = StyleKeyword.Auto;
            tusKutu.style.paddingLeft = 12f * olcek;
            tusKutu.style.paddingRight = 12f * olcek;
        }
    }

    // Ölçeğe bağlı boyutlar: ölçek değişince bir kez uygulanır
    void EtkilesimOlcekle(float olcek)
    {
        etkilesimOlcek = olcek;
        float pay = 12f * olcek, tusBoy = 44f * olcek;
        etkilesimKap.style.marginTop = 0f;
        etkilesimKutu.style.paddingLeft = pay;
        etkilesimKutu.style.paddingRight = pay * 0.5f;
        etkilesimKutu.style.paddingTop = pay;
        etkilesimKutu.style.paddingBottom = pay;
        Yuvarlat(etkilesimKutu, 16f * olcek);

        tusKutu.style.height = tusBoy;
        tusKutu.style.minWidth = tusBoy;
        tusKutu.style.marginRight = pay * 0.5f;
        Yuvarlat(tusKutu, 9f * olcek);
        tusYazisi.style.fontSize = 28f * olcek;

        etkilesimYazisi.style.fontSize = 28f * olcek;
        etkilesimYazisi.style.height = tusBoy;
        etkilesimYazisi.style.paddingLeft = pay;
        etkilesimYazisi.style.paddingRight = pay;

        bilgiYazisi.style.left = 16f * olcek;
        bilgiYazisi.style.top = 16f * olcek;
        bilgiYazisi.style.width = 520f * olcek;
        bilgiYazisi.style.fontSize = Mathf.RoundToInt(18f * olcek);
        bilgiYazisi.style.textShadow = new TextShadow { offset = new Vector2(1.5f, 1.5f) * olcek, blurRadius = 0f, color = new Color(0f, 0f, 0f, 0.6f) };

        sonTusAdi = null;   // tuş kutusunun boyutları yeniden uygulansın
    }

    Texture2D PsSekli(Tuslar.TusSekli sekil)
    {
        if (sekil == Tuslar.TusSekli.Yok) return null;
        int i = (int)sekil - 1;
        if (psSekilleri[i] == null) psSekilleri[i] = SekilDokusu(sekil);
        return psSekilleri[i];
    }

    static Texture2D SekilDokusu(Tuslar.TusSekli sekil)
    {
        const int n = 96;
        const float kalin = 0.07f;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var p = new Color[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
            float d;   // çizgiye uzaklık
            switch (sekil)
            {
                case Tuslar.TusSekli.Carpi:
                    d = Mathf.Min(Parca(u, v, -0.45f, -0.45f, 0.45f, 0.45f), Parca(u, v, -0.45f, 0.45f, 0.45f, -0.45f));
                    break;
                case Tuslar.TusSekli.Daire:
                    d = Mathf.Abs(Mathf.Sqrt(u * u + v * v) - 0.5f);
                    break;
                case Tuslar.TusSekli.Kare:
                    d = Mathf.Min(Mathf.Min(Parca(u, v, -0.45f, -0.45f, 0.45f, -0.45f), Parca(u, v, -0.45f, 0.45f, 0.45f, 0.45f)),
                                  Mathf.Min(Parca(u, v, -0.45f, -0.45f, -0.45f, 0.45f), Parca(u, v, 0.45f, -0.45f, 0.45f, 0.45f)));
                    break;
                default:
                    d = Mathf.Min(Parca(u, v, -0.52f, -0.35f, 0.52f, -0.35f),
                                  Mathf.Min(Parca(u, v, -0.52f, -0.35f, 0f, 0.55f), Parca(u, v, 0.52f, -0.35f, 0f, 0.55f)));
                    break;
            }
            p[y * n + x] = new Color(0.08f, 0.1f, 0.14f, Mathf.Clamp01((kalin - d) * n * 0.5f + 0.5f));
        }
        t.SetPixels(p);
        t.Apply();
        return t;
    }

    // Noktanın doğru parçasına uzaklığı
    static float Parca(float x, float y, float ax, float ay, float bx, float by)
    {
        Vector2 a = new Vector2(ax, ay), ab = new Vector2(bx, by) - a, ap = new Vector2(x, y) - a;
        return (ap - ab * Mathf.Clamp01(Vector2.Dot(ap, ab) / ab.sqrMagnitude)).magnitude;
    }

    // F2 geliştirme bilgisi: kapalıyken hiç üretilmez, açıkken 0,1 sn'de bir yenilenir
    void BilgiGuncelle()
    {
        if (!bilgiGoster)
        {
            if (bilgiGorunur) { bilgiYazisi.style.display = DisplayStyle.None; bilgiGorunur = false; }
            return;
        }
        if (!bilgiGorunur)
        {
            bilgiYazisi.style.display = DisplayStyle.Flex;
            bilgiGorunur = true;
            sonBilgiZamani = -10f;
        }
        if (Time.unscaledTime - sonBilgiZamani < 0.1f) return;
        sonBilgiZamani = Time.unscaledTime;

        Vector3 konum = leylek.transform.position;
        bilgiYazisi.text =
            $"<b>{leylek.AnlikDurum}</b>\n" +
            $"Konum X {konum.x:0} Y {konum.y:0} Z {konum.z:0}\n" +
            $"Ada: {BolgeBulucu.Ada(konum)}   Bölge: {BolgeBulucu.Bolge(konum)}\n" +
            $"Yükseklik {konum.y:0} m (deniz)   Yer üstü {leylek.YerUstu:0.0} m\n" +
            $"Hız {leylek.Hiz:0.0} m/s   Dikey {leylek.DikeyHiz:+0.0;-0.0} m/s\n" +
            $"Burun {leylek.Pitch:0}°   Yatış {leylek.Yatis:0}°   Zemin {leylek.ZeminAcisi:0}°" + (leylek.Kayiyor ? " KAYIYOR" : "") + "\n" +
            $"Stamina {(stamina != null ? stamina.Deger : 0f):0}" + (leylek.TermikOrani > 0f ? $"   Termik {leylek.TermikOrani * 100f:0}%" : "") + (leylek.YerEtkisinde && leylek.AnlikDurum == LeylekHareket.Durum.Ucus ? "   Yer etkisi" : "") + "\n" +
            "F2 bilgi · F3 harita · F4 hata notu · Esc menü";
    }

    // Yuvarlak stamina göstergesi. Dolu ve sakinken ~1,5 sn sonra söner; yer etkisinde ve stamina yetmeyince görünür.
    void StaminaGuncelle(float olcek, float genislik, float yukseklik, float ekranOrani)
    {
        bool cizildi = StaminaCiz(olcek, genislik, yukseklik, ekranOrani, out bool oklar);
        // Görünürlük yalnız değişince yazılır; her karede yazmak arayüzü yeniden hesaplatır
        if (cizildi != halkaAcik) { halkaAcik = cizildi; halkaOgesi.style.display = cizildi ? DisplayStyle.Flex : DisplayStyle.None; }
        if (oklar != oklarAcik)
        {
            oklarAcik = oklar;
            foreach (VisualElement ok in okOgeleri) ok.style.display = oklar ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }

    bool StaminaCiz(float olcek, float genislik, float yukseklik, float ekranOrani, out bool oklar)
    {
        oklar = false;
        if (stamina == null) return false;
        Camera kam = Camera.main;
        if (kam == null) return false;

        bool yerEtkisi = leylek.YerEtkisinde && leylek.AnlikDurum == LeylekHareket.Durum.Ucus;
        bool yetersiz = Time.time - stamina.SonYetersizZaman < yetersizSuresi;
        bool goster = doluSure < doluGizlemeSuresi || stamina.sinirsiz || yerEtkisi || yetersiz;
        gorunurluk = Mathf.MoveTowards(gorunurluk, goster ? 1f : 0f, Time.unscaledDeltaTime * (goster ? 8f : 3f));
        if (gorunurluk <= 0.001f) { halkaKonumVar = false; return false; }

        // Konum: leyleğin sol üstündeki dünya noktası ekrana izdüşürülür (kameranın soluna göre; açı değişince birlikte döner)
        Vector3 merkez = leylek.transform.position + Vector3.up * 0.9f;
        Vector3 hedefDunya = merkez - kam.transform.right * dunyaUzakligi.x + Vector3.up * (dunyaUzakligi.y - 0.9f);
        Vector3 e = kam.WorldToScreenPoint(hedefDunya);
        Vector3 m = kam.WorldToScreenPoint(merkez);
        if (e.z <= 0f || m.z <= 0f) return false;
        float r = yaricap * olcek;
        float ex = e.x * ekranOrani, ey = e.y * ekranOrani, mx = m.x * ekranOrani, my = m.y * ekranOrani;
        // leyleğe değmesin ama uzak da kalmasın (uzak kamerada en az ~1,8 yarıçap yana)
        Vector2 hedef = new Vector2(Mathf.Min(ex, mx - r * 1.8f), yukseklik - Mathf.Max(ey, my + r * 0.8f));
        hedef.x = Mathf.Clamp(hedef.x, r + 44f * olcek, genislik - r - 8f);
        hedef.y = Mathf.Clamp(hedef.y, r + 8f, yukseklik - r - 8f);
        halkaKonum = halkaKonumVar ? Vector2.Lerp(halkaKonum, hedef, 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime)) : hedef;
        halkaKonumVar = true;

        bool yanip = yetersiz && Mathf.Repeat(Time.time * 7f, 1f) < 0.5f;
        Color renk = stamina.Tukendi ? kirmizi : stamina.Azaldi ? sari : yesil;
        if (stamina.sinirsiz) renk = mor;
        if (yanip) renk = kirmizi;
        HalkaHazirla(stamina.sinirsiz ? 1f : stamina.Oran, renk, yanip);

        halkaOgesi.style.width = r * 2f;
        halkaOgesi.style.height = r * 2f;
        halkaOgesi.style.translate = new Translate(halkaKonum.x - r, halkaKonum.y - r);
        halkaOgesi.style.opacity = gorunurluk;
        if (yerEtkisi) DolumOklariGuncelle(halkaKonum.x - r, halkaKonum.y, olcek);
        oklar = yerEtkisi;
        return true;
    }

    // Malzeme gölgesi. l: dikey konum (-1 alt, +1 üst); t: bandın kalınlığı boyunca 0 (iç) .. 1 (dış).
    // Halka ve oklar aynı işlevi kullanır.
    public static Color Boya(Malzeme m, Color renk, float l, float t)
    {
        Color c;
        switch (m)
        {
            case Malzeme.Duz:   // düz canlı renk, üstte hafif aydınlık
                c = renk * (0.96f + 0.08f * l);
                break;
            case Malzeme.Toon:  // iki ton (çizgi film): üst yarı açık, alt yarı ana renk, üstte ince beyaz parlama
                c = l > 0.05f ? Color.Lerp(renk, Color.white, 0.22f) : renk * 0.9f;
                if (l > 0.5f && l < 0.66f) c = Color.Lerp(c, Color.white, 0.75f);
                break;
            case Malzeme.Jel:   // şeker gibi parlak: üstte yumuşak beyaz parlama, altta hafif geri yansıma
            {
                c = renk * (0.88f + 0.12f * l);
                float ust = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.05f, 0.55f, l)) * (1f - 0.35f * Mathf.InverseLerp(0.85f, 1f, l));
                c = Color.Lerp(c, Color.white, 0.5f * ust);
                c = Color.Lerp(c, Color.white, 0.15f * Mathf.InverseLerp(-0.55f, -0.95f, l));
                break;
            }
            case Malzeme.AcikMetal:   // açık, parlak metal: koyu bant yok, üstte keskin parlama
            {
                c = renk * (0.92f + 0.1f * l);
                c -= renk * 0.1f * Mathf.Exp(-Mathf.Pow((l + 0.1f) / 0.25f, 2f));
                c = Color.Lerp(c, Color.white, 0.7f * Mathf.Exp(-Mathf.Pow((l - 0.42f) / 0.1f, 2f)));
                c = Color.Lerp(c, Color.white, 0.25f * Mathf.Exp(-Mathf.Pow((l + 0.72f) / 0.12f, 2f)));
                break;
            }
            case Malzeme.Cam:   // cam: hafif saydam açık renk, kenarlarında parlak çizgi
            {
                c = Color.Lerp(renk, Color.white, 0.12f);
                float kenarIsik = Mathf.Exp(-Mathf.Pow((t - 0.86f) / 0.07f, 2f)) * Mathf.Clamp01(0.4f + l) + Mathf.Exp(-Mathf.Pow((t - 0.12f) / 0.07f, 2f)) * Mathf.Clamp01(0.4f - l);
                c = Color.Lerp(c, Color.white, 0.75f * kenarIsik);
                c.a = Mathf.Lerp(0.72f, 1f, kenarIsik);
                return c;
            }
            case Malzeme.Neon:  // neon: bandın ortası beyaza yakın parlak, kenarlara doğru doygun renk
                c = Color.Lerp(renk, Color.white, 0.6f * Mathf.Exp(-Mathf.Pow((t - 0.5f) / 0.17f, 2f)));
                break;
            default:            // koyu bantlı metal (eski)
            {
                float ton = 0.72f + 0.28f * l;
                ton -= 0.32f * Mathf.Exp(-Mathf.Pow((l + 0.05f) / 0.2f, 2f));
                ton += 0.18f * Mathf.Exp(-Mathf.Pow((l + 0.75f) / 0.2f, 2f));
                c = renk * Mathf.Max(0.25f, ton);
                c = Color.Lerp(c, Color.white, Mathf.Exp(-Mathf.Pow((l - 0.42f) / 0.1f, 2f)) * 0.75f + Mathf.Clamp01(l - 0.6f) * 0.5f);
                break;
            }
        }
        c.a = 1f;
        return c;
    }

    // Halka dokusu: tepeden saat yönünde dolar. Dışta ve iç delikte düz ince koyu çizgi; dolgu seçili malzeme; boş kısım koyu.
    // Yetersizken boş kısım kırmızılaşır. Doku yalnızca oran, renk, yanıp sönme ya da malzeme değişince yeniden boyanır.
    void HalkaHazirla(float oran, Color renk, bool yanip)
    {
        oran = Mathf.Clamp01(oran);
        if (halkaDoku != null && Mathf.Abs(oran - sonOran) < 0.002f && renk == sonRenk && yanip == sonYanip && malzeme == halkaMalzeme) return;
        halkaMalzeme = malzeme;
        sonYanip = yanip;
        sonOran = oran;
        sonRenk = renk;
        if (halkaDoku == null)
        {
            halkaDoku = new Texture2D(halkaBoyu, halkaBoyu, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            halkaPiksel = new Color32[halkaBoyu * halkaBoyu];
            halkaOgesi.style.backgroundImage = new StyleBackground(halkaDoku);
        }
        else if (halkaOgesi.resolvedStyle.backgroundImage.texture != halkaDoku)
        {
            halkaOgesi.style.backgroundImage = new StyleBackground(halkaDoku);   // ağaç yeniden kurulduysa
        }
        HalkaKaristir(oran, renk, yanip);
        halkaDoku.SetPixels32(halkaPiksel);
        halkaDoku.Apply(false);
        halkaOgesi.MarkDirtyRepaint();
    }

    // Halkayı baştan boyamak ~10 ms sürüyordu ve stamina değiştikçe her karede oluyordu (Oturum 46).
    // Boş ve dolu hâli bir kez boyanır; her piksel, dolgu sınırına göre ikisinin karışımıdır (HalkaBoya ile aynı sonuç).
    (Color32[] bos, Color32[] dolu) HalkaKalibi(Color renk, bool yanip)
    {
        var anahtar = (renk, yanip, malzeme);
        if (halkaKaliplari.TryGetValue(anahtar, out var kalip)) return kalip;
        kalip = (new Color32[halkaBoyu * halkaBoyu], new Color32[halkaBoyu * halkaBoyu]);
        HalkaBoya(kalip.bos, halkaBoyu, -1f, renk, yanip, malzeme);
        HalkaBoya(kalip.dolu, halkaBoyu, 2f, renk, yanip, malzeme);
        halkaKaliplari[anahtar] = kalip;
        return kalip;
    }

    void HalkaKaristir(float oran, Color renk, bool yanip)
    {
        if (halkaAci == null)
        {
            halkaAci = new float[halkaBoyu * halkaBoyu];
            halkaKeskinlik = new float[halkaBoyu * halkaBoyu];
            for (int i = 0; i < halkaAci.Length; i++)
            {
                float u = (i % halkaBoyu + 0.5f) / halkaBoyu * 2f - 1f, v = (i / halkaBoyu + 0.5f) / halkaBoyu * 2f - 1f;
                halkaAci[i] = Mathf.Repeat(Mathf.Atan2(u, v) / (2f * Mathf.PI), 1f);
                halkaKeskinlik[i] = Mathf.PI * halkaBoyu * Mathf.Sqrt(u * u + v * v);
            }
        }
        var (bos, dolu) = HalkaKalibi(renk, yanip);
        for (int i = 0; i < halkaPiksel.Length; i++)
        {
            float d = (oran - halkaAci[i]) * halkaKeskinlik[i];
            halkaPiksel[i] = d <= 0f ? bos[i] : d >= 1f ? dolu[i] : Color32.Lerp(bos[i], dolu[i], d);
        }
    }

    public static void HalkaBoya(Color32[] halkaPiksel, int halkaBoyu, float oran, Color renk, bool yanip, Malzeme malzeme)
    {
        const float disR = 1f, icR = 0.34f, cizgi = 0.07f;
        Color bos = yanip ? new Color(0.5f, 0.07f, 0.05f, 0.85f) : new Color(0.05f, 0.07f, 0.08f, 0.72f);
        Color cizgiRengi = new Color(0.06f, 0.07f, 0.06f, 0.95f);
        float px = 2f / halkaBoyu;
        for (int y = 0; y < halkaBoyu; y++)
        for (int x = 0; x < halkaBoyu; x++)
        {
            float u = (x + 0.5f) / halkaBoyu * 2f - 1f, v = (y + 0.5f) / halkaBoyu * 2f - 1f;
            float d = Mathf.Sqrt(u * u + v * v);
            float kenar = Mathf.Clamp01((disR - d) / px) * Mathf.Clamp01((d - icR) / px);
            if (kenar <= 0f) { halkaPiksel[y * halkaBoyu + x] = new Color32(0, 0, 0, 0); continue; }

            Color c;
            if (d > disR - cizgi || d < icR + cizgi) c = cizgiRengi;
            else
            {
                float a = Mathf.Repeat(Mathf.Atan2(u, v) / (2f * Mathf.PI), 1f);
                float dolu = Mathf.Clamp01((oran - a) * 2f * Mathf.PI * d / px);
                float t = Mathf.InverseLerp(icR + cizgi, disR - cizgi, d);
                c = Color.Lerp(bos, Boya(malzeme, renk, v, t), dolu);
                // çizgiyle dolgu arası yumuşak geçiş
                float gecis = Mathf.Clamp01(Mathf.Min(disR - cizgi - d, d - icR - cizgi) / px);
                c = Color.Lerp(cizgiRengi, c, gecis);
            }
            c.a *= kenar;
            halkaPiksel[y * halkaBoyu + x] = c;
        }
    }

    // Yer etkisi işareti: göstergenin solunda üst üste iki kalın (Oturum 29: 2 katı), altın sarısı yukarı ok; aşağıdan yukarı sırayla nabız gibi parlar
    // halkaSol: halkanın sol kenarı; halkaOrta: halkanın dikey merkezi (panel birimi, yukarıdan aşağı)
    void DolumOklariGuncelle(float halkaSol, float halkaOrta, float olcek)
    {
        if (okDoku == null || okMalzeme != malzeme)
        {
            okDoku = OkDokusuYap(72, okRengi, malzeme);
            okMalzeme = malzeme;
            okOgeleri[0].style.backgroundImage = new StyleBackground(okDoku);
            okOgeleri[1].style.backgroundImage = new StyleBackground(okDoku);
        }
        else if (okOgeleri[0].resolvedStyle.backgroundImage.texture != okDoku)
        {
            okOgeleri[0].style.backgroundImage = new StyleBackground(okDoku);   // ağaç yeniden kurulduysa
            okOgeleri[1].style.backgroundImage = new StyleBackground(okDoku);
        }
        float b = 30f * olcek;
        float x = halkaSol - b * 0.55f;
        float yAlt = halkaOrta + b * 0.2f;
        for (int i = 0; i < 2; i++)
        {
            float faz = Time.time * 4f - i * 1.2f;
            float parlak = 0.7f + 0.3f * Mathf.Clamp01(Mathf.Sin(faz) * 0.5f + 0.5f);
            VisualElement ok = okOgeleri[i];
            ok.style.width = b;
            ok.style.height = b;
            ok.style.translate = new Translate(x - b * 0.5f, yAlt - b * 0.5f * i - b * 0.5f);
            ok.style.unityBackgroundImageTintColor = new Color(parlak, parlak, parlak, 1f);
            ok.style.opacity = gorunurluk;
        }
    }

    // Ok dokusu: kalın ters V, halkayla aynı malzeme; kenarı düz ince koyu çizgi, ışıltı yok
    public static Texture2D OkDokusuYap(int n, Color renk, Malzeme malzeme)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var p = new Color[n * n];
        const float yari = 0.4f, cizgi = 0.07f, olc = 1.28f;
        float px = 2f * olc / n;
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float u = ((x + 0.5f) / n * 2f - 1f) * olc, v = ((y + 0.5f) / n * 2f - 1f) * olc;
            float hat = 0.45f - Mathf.Abs(u) * 0.75f;
            float uzaklik = Mathf.Abs(v - hat) * 0.8f;
            float uc = Mathf.Max(0f, Mathf.Abs(u) - 0.62f);
            uzaklik = Mathf.Sqrt(uzaklik * uzaklik + uc * uc);
            float dis = yari + cizgi;
            float kenar = Mathf.Clamp01((dis - uzaklik) / px);
            if (kenar <= 0f) { p[y * n + x] = Color.clear; continue; }
            // malzeme tonu okun kendi kalınlığı boyunca: l üst kenarda +1, alt kenarda -1
            float l = Mathf.Clamp((v - hat) / (yari / 0.8f), -1f, 1f);
            Color boya = Boya(malzeme, renk, l, l * 0.5f + 0.5f);
            Color c = Color.Lerp(boya, new Color(0.12f, 0.08f, 0.02f, 1f), Mathf.Clamp01((uzaklik - yari) / px + 0.5f));
            c.a = kenar * Mathf.Max(boya.a, Mathf.Clamp01((uzaklik - yari) / px + 0.5f));
            p[y * n + x] = c;
        }
        t.SetPixels(p);
        t.Apply();
        return t;
    }
}

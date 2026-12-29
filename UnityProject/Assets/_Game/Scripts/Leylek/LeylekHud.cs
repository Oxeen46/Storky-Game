using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

// Geçici gösterge: stamina göstergesi, etkileşim noktaları ve tuşu, iş verenlerin baş üstü işareti, kapaklanma kararması ve geliştirme bilgisi (F2 açar/kapar).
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
    MiniHarita miniHarita;
    readonly VisualElement[] okOgeleri = new VisualElement[2];
    Label bilgiYazisi;
    float panelOlcek;   // panel yüksekliği / 1080

    // Etkileşim noktaları havuzu: her nokta bir dış halka ve içinde bir iç nokta
    const int noktaBaslangicSayisi = 16;
    readonly List<VisualElement> noktaDisleri = new List<VisualElement>();
    readonly List<VisualElement> noktaIcleri = new List<VisualElement>();
    int noktaKullanilan;

    // Etkileşim tuşu: alanına girince noktanın yerini tuşun simgesi alır (Safa, Oturum 50)
    const float noktaCapi = 14f, tusBoyu = 48f, tusBelirmeSuresi = 0.16f;
    VisualElement tusKabi;
    string sonTusAdi;
    bool sonGamepad;
    float sonTusKontrol = -10f, bilgiOlcek = -1f;

    // Baş üstü işareti: görevi, mini oyunu ya da panosu olan; haritadaki simgenin aynısı (Safa, Oturum 50)
    const float isaretMesafesi = 25f, isaretBoyu = 50f, isaretYukseklik = 0.55f;
    VisualElement isaretKabi;
    readonly Dictionary<EtkilesimNoktasi, GorevSimgesi> isaretler = new Dictionary<EtkilesimNoktasi, GorevSimgesi>();
    readonly List<EtkilesimNoktasi> silinecekler = new List<EtkilesimNoktasi>();
    static readonly List<Vector3> gorunenler = new List<Vector3>();
    static Vector3? tusYeri;        // görünen tuşun dünyadaki yeri
    float tusBelirme;

    // F2 bilgisi: metin 0,1 sn'de bir yenilenir
    float sonBilgiZamani = -10f;
    bool bilgiGorunur;

    // Renk sabitleri
    static readonly Color koyuRenk = new Color(0.08f, 0.1f, 0.14f);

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
        if (!Mathf.Approximately(panelOlcek, bilgiOlcek)) BilgiOlcekle(panelOlcek);

        StaminaGuncelle(panelOlcek, genislik, yukseklik, ekranOrani);
        miniHarita?.Ciz(leylek, panelOlcek);
        BilgiGuncelle();
        EtkilesimNoktalariGuncelle(panelOlcek, ekranOrani);
        IsaretleriGuncelle(panelOlcek, ekranOrani);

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

        // Etkileşim tuşu ve baş üstü işaretleri
        tusKabi = YeniOge(kok);
        tusKabi.style.left = 0f;
        tusKabi.style.top = 0f;
        tusKabi.style.flexDirection = FlexDirection.Row;
        tusKabi.style.display = DisplayStyle.None;
        isaretKabi = YeniOge(kok);
        Doldur(isaretKabi);
        isaretler.Clear();
        bilgiOlcek = -1f;
        sonTusAdi = null;
        sonTusKontrol = -10f;

        miniHarita = MiniHarita.Kur(kok);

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

    // Etkileşim noktaları: yaklaşınca nesnenin üstünde küçük bir nokta belirir (Safa, Oturum 33); etkileşim alanına girince yerini tuş alır.
    // Arada engel varsa görünmez.
    void EtkilesimNoktalariGuncelle(float olcek, float ekranOrani)
    {
        int kullanilan = 0;
        bool tusVar = false;
        tusYeri = null;
        Camera kam = Camera.main;
        if (kam != null)
        {
            List<EtkilesimNoktasi> liste = EtkilesimNoktasi.Acik;
            for (int i = 0; i < liste.Count; i++)
            {
                EtkilesimNoktasi n = liste[i];
                Vector3 p = n.SimgeKonumu;
                Vector3 e = kam.WorldToScreenPoint(p);
                bool ekranda = Ekranda(e), yakin = etkilesim != null && etkilesim.Yakindaki == n;
                bool goster = (ekranda || yakin) && n.Kullanilabilir && Vector3.Distance(leylek.transform.position, p) < n.simgeMesafesi && (yakin || Acikta(kam, p));
                n.simgeGorunurluk = Mathf.MoveTowards(n.simgeGorunurluk, goster ? 1f : 0f, Time.unscaledDeltaTime * 5f);
                if (yakin && !ekranda) e = KenaraCek(e);      // tuşa basılabiliyorsa simgesi hep görünür
                if (n.simgeGorunurluk <= 0f || e.z <= 0f) continue;

                var m = new Vector2(e.x * ekranOrani, (Screen.height - e.y) * ekranOrani);
                if (yakin)
                {
                    tusVar = true;
                    tusYeri = p;
                    TusGuncelle(m, olcek, n.simgeGorunurluk);
                    continue;
                }
                if (kullanilan >= noktaDisleri.Count) NoktaOgesiEkle();
                NoktaGuncelle(kullanilan, m, noktaCapi * olcek, n.simgeGorunurluk);
                kullanilan++;
            }
        }
        if (!tusVar)
        {
            tusKabi.style.display = DisplayStyle.None;
            tusBelirme = 0f;
        }
        for (int i = kullanilan; i < noktaKullanilan; i++) noktaDisleri[i].style.display = DisplayStyle.None;
        noktaKullanilan = kullanilan;
    }

    static bool Ekranda(Vector3 e) => e.z > 0f && e.x > 0f && e.x < Screen.width && e.y > 0f && e.y < Screen.height;
    // Ekranın dışında ya da arkada kalan noktayı en yakın kenara taşır
    static Vector3 KenaraCek(Vector3 e)
    {
        if (e.z <= 0f) e = new Vector3(Screen.width - e.x, 0f, 1f);
        float pay = Screen.height * 0.09f;
        return new Vector3(Mathf.Clamp(e.x, pay, Screen.width - pay), Mathf.Clamp(e.y, pay, Screen.height - pay), e.z);
    }

    static bool Acikta(Camera kam, Vector3 p) => !Physics.Linecast(kam.transform.position, p, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

    // Kullanılan cihazın etkileşim tuşu, noktanın yerinde
    void TusGuncelle(Vector2 m, float olcek, float a)
    {
        bool gamepad = LeylekGiris.GamepadKullaniliyor;
        if (gamepad != sonGamepad || Time.unscaledTime - sonTusKontrol > 0.25f)     // oyuncu tuşu değiştirmiş olabilir
        {
            sonTusKontrol = Time.unscaledTime;
            string ad = Tuslar.Ad(Tuslar.Islem.Etkilesim, gamepad ? Tuslar.Cihaz.Gamepad : Tuslar.Cihaz.KlavyeFare);
            if (gamepad != sonGamepad || ad != sonTusAdi)
            {
                sonGamepad = gamepad;
                sonTusAdi = ad;
                tusKabi.Clear();
                foreach (TusSimgesi t in Tuslar.Simgeler("Etkilesim", gamepad, tusBoyu * olcek))
                {
                    t.style.marginRight = 0f;      // yazı içindeki boşluk burada tuşu yana kaydırır
                    tusKabi.Add(t);
                }
            }
        }
        tusKabi.style.display = DisplayStyle.Flex;
        // Noktanın yerinde büyüyerek belirir
        tusBelirme = Mathf.MoveTowards(tusBelirme, 1f, Time.unscaledDeltaTime / tusBelirmeSuresi);
        float buyume = Mathf.Lerp(0.45f, 1f, 1f - (1f - tusBelirme) * (1f - tusBelirme));
        tusKabi.style.opacity = a;
        tusKabi.style.scale = new Scale(new Vector2(buyume, buyume));
        float en = tusKabi.resolvedStyle.width, boy = tusKabi.resolvedStyle.height;
        if (float.IsNaN(en) || en < 1f) en = boy = tusBoyu * olcek;
        tusKabi.style.translate = new Translate(m.x - en * 0.5f, m.y - boy * 0.5f);
    }

    // Baş üstü işaretleri: 25 m'den görünür, tuş simgesinin üstüne binmez
    void IsaretleriGuncelle(float olcek, float ekranOrani)
    {
        gorunenler.Clear();
        Camera kam = Camera.main;
        if (kam == null) return;
        foreach (EtkilesimNoktasi n in EtkilesimNoktasi.Acik)
        {
            bool var_ = isaretler.TryGetValue(n, out GorevSimgesi s);
            if (n.isaret == null) { if (var_) s.style.display = DisplayStyle.None; continue; }
            if (!var_ || s.Turu_ != n.isaret.Value)
            {
                if (var_) s.RemoveFromHierarchy();
                isaretler[n] = s = new GorevSimgesi(n.isaret.Value, isaretBoyu * olcek);
                s.style.position = Position.Absolute;
                s.style.left = s.style.top = 0f;
                isaretKabi.Add(s);
            }
            Vector3 p = n.SimgeKonumu + Vector3.up * isaretYukseklik, e = kam.WorldToScreenPoint(p);
            float uzak = Vector3.Distance(leylek.transform.position, p);
            bool goster = Ekranda(e) && n.Kullanilabilir && uzak < isaretMesafesi && Acikta(kam, p);
            n.isaretGorunurluk = Mathf.MoveTowards(n.isaretGorunurluk, goster ? 1f : 0f, Time.unscaledDeltaTime * 4f);
            bool acik = n.isaretGorunurluk > 0f && e.z > 0f;
            s.style.display = acik ? DisplayStyle.Flex : DisplayStyle.None;
            if (!acik) continue;
            gorunenler.Add(p);
            // Uzakta küçülür, hafifçe salınır; altındaki tuşa değmez
            float b = Mathf.Lerp(1f, 0.62f, Mathf.InverseLerp(5f, isaretMesafesi, uzak)), boy = isaretBoyu * olcek;
            float y = (Screen.height - e.y) * ekranOrani - 4f * olcek * Mathf.Sin(Time.unscaledTime * 3f);
            float alt = (Screen.height - kam.WorldToScreenPoint(n.SimgeKonumu).y) * ekranOrani;
            y = Mathf.Min(y, alt - (boy * b + tusBoyu * olcek) * 0.5f - 8f * olcek);
            s.style.opacity = n.isaretGorunurluk;
            s.style.scale = new Scale(new Vector2(b, b));
            s.style.translate = new Translate(e.x * ekranOrani - boy * 0.5f, y - boy * 0.5f);
        }
        // Kapanan ya da silinen noktaların işareti kalkar
        foreach (var c in isaretler) if (c.Key == null || !c.Key.isActiveAndEnabled) silinecekler.Add(c.Key);
        foreach (EtkilesimNoktasi n in silinecekler) { isaretler[n].RemoveFromHierarchy(); isaretler.Remove(n); }
        silinecekler.Clear();
    }

    // Bu yerin üstünde zaten bir işaret ya da tuş duruyor mu (görevin sarı noktası onunla üst üste binmesin)
    public static bool IsaretliMi(Vector3 yer)
    {
        foreach (Vector3 p in gorunenler) if (new Vector2(p.x - yer.x, p.z - yer.z).sqrMagnitude < 4f && Mathf.Abs(p.y - yer.y) < 4f) return true;
        if (tusYeri is not Vector3 t) return false;
        if (new Vector2(t.x - yer.x, t.z - yer.z).sqrMagnitude < 4f && Mathf.Abs(t.y - yer.y) < 4f) return true;
        // Tuşun arkasında kalan daha uzak hedef de ekranda ona binmesin
        Camera k = Camera.main;
        if (k == null) return false;
        Vector3 a = k.WorldToViewportPoint(t), b = k.WorldToViewportPoint(yer);
        return a.z > 0f && b.z > 0f && new Vector2((a.x - b.x) * k.aspect, a.y - b.y).sqrMagnitude < 0.07f * 0.07f;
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

    // F2 yazısının ölçeğe bağlı boyutları: ölçek değişince bir kez uygulanır
    void BilgiOlcekle(float olcek)
    {
        bilgiOlcek = olcek;
        sonTusAdi = null;
        bilgiYazisi.style.left = 16f * olcek;
        bilgiYazisi.style.top = 16f * olcek;
        bilgiYazisi.style.width = 520f * olcek;
        bilgiYazisi.style.fontSize = Mathf.RoundToInt(18f * olcek);
        bilgiYazisi.style.textShadow = new TextShadow { offset = new Vector2(1.5f, 1.5f) * olcek, blurRadius = 0f, color = new Color(0f, 0f, 0f, 0.6f) };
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

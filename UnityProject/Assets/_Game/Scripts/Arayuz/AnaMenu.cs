using System;
using UnityEngine;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

// Ana menü (Safa, Oturum 41): oyun bununla açılır; sağ altta gamepad simgesi durur (Oturum 42). Arkasında oyundan alınmış bir görüntü durur.
// Bölgeler bu sırada arkada yüklenir; dünya çizilmez. Play'e basılınca yükleme beklenir ve ekran solarak oyuna geçilir.
// Duraklatma menüsünden de açılır (Ac); oyun kapanmaz, Continue leyleği bıraktığı yerden sürdürür.
// Kayıt varsa (OyunKaydi) ilk düğme Continue olur ve son checkpoint'ten başlatır; New Game iki kez basılınca baştan başlatır.
[RequireComponent(typeof(UIDocument))]
public class AnaMenu : MonoBehaviour
{
    enum Asama { Menu, Bekleme, Solma }
    enum Baslangic { Surdur, Kayit, Yeni }

    // Bağlantılar
    [SerializeField] AyarlarMenusu ayarlar;
    [SerializeField] BolgeYukleyici yukleyici;
    [Tooltip("Oyundan alınan arka plan görüntüsü.")]
    [SerializeField] Texture2D arkaPlan;
    [Tooltip("Sağ alttaki gamepad silüeti.")]
    [SerializeField] Texture2D gamepadSimgesi;

    // Ayarlar
    [Tooltip("Dünya yeniden çizilmeye başladıktan sonra beklenen kare; ilk takılma menünün arkasında kalır.")]
    [SerializeField, Min(1)] int isinmaKaresi = 20;
    [SerializeField, Min(0.01f)] float cikisSolmasi = 0.8f;

    // Durum
    public static bool Acik { get; private set; }

    Asama asama;
    int cizilenKare;
    float solma;
    bool odakBekliyor;
    bool ayarlarAcikti;
    Baslangic baslangic;
    bool yeniEmin;
    LeylekGiris giris;
    Camera kamera;
    int kameraMaskesi;

    // Arayüz öğeleri
    VisualElement kok, icerik, gamepad;
    Button oyna, yeni;
    Label yukleniyor;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => Acik = false;

    // Arayüz bir kez bağlanır; menü her açılışta OnEnable ile gösterilir
    bool Kur()
    {
        kok = GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("kok");
        if (kok == null)
        {
            Debug.LogError("AnaMenu: UXML içinde 'kok' bulunamadı (UIDocument'a AnaMenu.uxml atanmış mı?).", this);
            return false;
        }
        icerik = kok.Q<VisualElement>("icerik");
        gamepad = kok.Q<VisualElement>("gamepad");
        yukleniyor = kok.Q<Label>("yukleniyor");
        oyna = kok.Q<Button>("oyna");
        if (arkaPlan != null) kok.style.backgroundImage = new StyleBackground(arkaPlan);
        if (gamepadSimgesi != null) kok.Q<VisualElement>("gamepadSimge").style.backgroundImage = new StyleBackground(gamepadSimgesi);

        kok.Q<Label>("ad").text = Metinler.Al("anaMenu.ad");
        kok.Q<Label>("gamepadYazi").text = Metinler.Al("anaMenu.gamepad");
        yukleniyor.text = Metinler.Al("anaMenu.yukleniyor");
        Bagla(oyna, "anaMenu.oyna", Oyna);
        yeni = kok.Q<Button>("yeni");
        Bagla(yeni, "anaMenu.yeni", YeniOyun);
        yeni.RegisterCallback<BlurEvent>(_ => YeniSor(false));
        yeni.RegisterCallback<PointerLeaveEvent>(_ => YeniSor(false));
        Bagla(kok.Q<Button>("nasil"), "menu.nasil", () => ayarlar.NasilAc());
        Bagla(kok.Q<Button>("grafik"), "menu.grafik", () => ayarlar.GrafikAc());
        Bagla(kok.Q<Button>("tuslar"), "menu.tuslar", () => ayarlar.TuslarAc());
        Bagla(kok.Q<Button>("cikis"), "menu.cikis", AyarlarMenusu.Cik);
        return true;
    }

    void OnEnable()
    {
        if (kok == null && !Kur())
        {
            enabled = false;
            return;
        }
        OyunKaydi.Yaz();
        oyna.text = Metinler.Al(OyunKaydi.Var ? "anaMenu.devam" : "anaMenu.oyna");
        yeni.EnableInClassList("gizli", !OyunKaydi.Var);
        YeniSor(false);
        IcerigiGoster(true);
        yukleniyor.AddToClassList("gizli");
        kok.style.opacity = 1f;
        kok.style.display = DisplayStyle.Flex;

        Acik = true;
        asama = Asama.Menu;
        odakBekliyor = true;
        Time.timeScale = 0f;
        giris = FindAnyObjectByType<LeylekGiris>();
        if (giris != null) giris.etkin = false;

        kamera = Camera.main;
        if (kamera != null)
        {
            kameraMaskesi = kamera.cullingMask;
            kamera.cullingMask = 0;
        }
    }

    void OnDisable()
    {
        if (Acik) Bitir();
    }

    // Ayarlar üstteyken basışlar yok sayılır
    void Bagla(Button dugme, string metin, Action islem)
    {
        dugme.text = Metinler.Al(metin);
        dugme.clicked += () =>
        {
            if (Acik && asama == Asama.Menu && !AyarlarMenusu.Acik) islem();
        };
    }

    void IcerigiGoster(bool goster)
    {
        icerik.EnableInClassList("gizli", !goster);
        gamepad.EnableInClassList("gizli", !goster);
    }

    // Duraklatma menüsünün "Main Menu" düğmesi
    public void Ac()
    {
        if (!Acik) enabled = true;
    }

    // Akış
    void Update()
    {
        if (!Acik) return;
        if (asama == Asama.Menu) MenuGuncelle();
        else if (asama == Asama.Bekleme) BeklemeGuncelle();
        else SolmaGuncelle();
    }

    void MenuGuncelle()
    {
        if (Cursor.lockState != CursorLockMode.None || !Cursor.visible)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Ayar sayfası açıkken menü gizlenir; iki ekran aynı panelde olduğu için gezinme karışmasın
        bool ayarlarAcik = AyarlarMenusu.Acik;
        if (ayarlarAcik != ayarlarAcikti)
        {
            ayarlarAcikti = ayarlarAcik;
            IcerigiGoster(!ayarlarAcik);
            odakBekliyor = !ayarlarAcik;
        }
        else if (odakBekliyor)
        {
            odakBekliyor = false;
            oyna.Focus();
        }
    }

    public void Oyna() => Basla(OyunKaydi.Basladi ? Baslangic.Surdur : OyunKaydi.Var ? Baslangic.Kayit : Baslangic.Yeni);

    // Kaydın üstüne yazacağı için ikinci basış ister
    void YeniOyun()
    {
        if (yeniEmin) Basla(Baslangic.Yeni);
        else YeniSor(true);
    }

    void YeniSor(bool sor)
    {
        yeniEmin = sor;
        yeni.text = Metinler.Al(sor ? "anaMenu.yeniEmin" : "anaMenu.yeni");
    }

    void Basla(Baslangic nereden)
    {
        if (!Acik || asama != Asama.Menu) return;
        baslangic = nereden;
        asama = Asama.Bekleme;
        cizilenKare = 0;
        IcerigiGoster(false);
        yukleniyor.RemoveFromClassList("gizli");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void BeklemeGuncelle()
    {
        if (yukleyici != null && !yukleyici.Hazir || !GolgelendiriciIsitma.Bitti) return;
        LeylegiKoy();
        KamerayiAc();
        if (++cizilenKare < isinmaKaresi) return;
        GC.Collect();       // yüklemenin çöpü menünün arkasında toplanır
        asama = Asama.Solma;
        solma = 0f;
        yukleniyor.AddToClassList("gizli");
        Time.timeScale = 1f;
    }

    // Bölgeler yüklendikten sonra bir kez: leylek kayıttaki ya da baştaki yerine konur
    void LeylegiKoy()
    {
        Baslangic nereden = baslangic;
        baslangic = Baslangic.Surdur;
        OyunKaydi.Baslat();
        LeylekHareket leylek = giris != null ? giris.GetComponent<LeylekHareket>() : null;
        if (nereden == Baslangic.Surdur || leylek == null) return;
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        Physics.SyncTransforms();
        if (nereden == Baslangic.Kayit) leylek.KayittanBasla(OyunKaydi.Konum, OyunKaydi.Yaw);
        else leylek.BastanBasla();
        var leylekKamera = FindAnyObjectByType<LeylekKamera>();
        if (leylekKamera != null) leylekKamera.IsinlanmayaUy(leylek.Yaw);
    }

    void SolmaGuncelle()
    {
        solma += Mathf.Min(Time.unscaledDeltaTime, 0.1f) / cikisSolmasi;
        float t = Mathf.Clamp01(solma);
        kok.style.opacity = 1f - t * t * (3f - 2f * t);
        if (t >= 1f) Bitir();
    }

    void KamerayiAc()
    {
        if (kamera != null) kamera.cullingMask = kameraMaskesi;
        kamera = null;
    }

    void Bitir()
    {
        Acik = false;
        KamerayiAc();
        Time.timeScale = 1f;
        if (giris != null) giris.etkin = true;
        kok.style.display = DisplayStyle.None;
        enabled = false;
    }
}

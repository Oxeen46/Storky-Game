using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

// Duraklatma ve ayarlar menüsü: Devam, Nasıl Oynanır, Ayarlar, Ana Menü, Çıkış (KARARLAR "Arayüz").
// Duraklatma sayfası üç bölmedir: solda düğmeler, ortada süren iş, sağda alınmış yan görevler (GorevYonetici.Liste).
// Ayarlar sayfasında solda grafik ve tuş ayarları, sağda seçili ayarın açıklaması durur.
// Arayüz AyarlarMenusu.uxml ve .uss dosyalarındadır; stil yalnızca USS sınıflarıyla verilir.
[RequireComponent(typeof(UIDocument))]
public class AyarlarMenusu : MonoBehaviour
{
    enum Sayfa { Ana, Ayarlar, Nasil }

    // Bağlantılar
    [SerializeField] LeylekGiris giris;
    [SerializeField] AnaMenu anaMenu;

    // Ayarlar
    [SerializeField, Min(0)] int fpsKayitGecikmesiMs = 400;

    // Simge boyları (piksel)
    [SerializeField, Min(8f)] float ipucuTusBoyu = 30f;
    [SerializeField, Min(8f)] float tusSatiriBoyu = 32f;
    [SerializeField, Min(8f)] float nasilTusBoyu = 42f;
    [SerializeField, Min(8f)] float kartSimgeBoyu = 40f;
    [SerializeField, Min(8f)] float listeSimgeBoyu = 28f;

    // Durum
    public static bool Acik { get; private set; }

    Sayfa sayfa = Sayfa.Ana;
    bool anaMenuden;   // tek sayfa ana menüden açıldı; geri dönünce duraklatma menüsü değil ana menü gelir
    bool giristeBekleyenVar;
    bool saklananGirisEtkin = true;
    int girisDonusKaresi;
    int dinlemeBitisKaresi = -10;

    // Ortak arayüz öğeleri
    VisualElement kok, panel, sayfaAna, sayfaAyarlar, sayfaNasil, nasilIcerik;
    Label baslik;
    Button devam, nasilDugme, ayarlarDugme, anaMenuDugme, cikis, geri;
    TusluYazi altIpucu;

    // Ayarlar sayfası: grafik
    Button vsyncAcik, vsyncKapali;
    Button fpsSayacAcik, fpsSayacKapali, fpsAyrintiAcik, fpsAyrintiKapali;
    VisualElement vsyncSatiri, fpsSatiri, fpsAyrintiSatiri;
    SliderInt fpsKaydirici;
    // FPS sınırının kolla değişme hızı (sayı/sn) ve süreleri (sn)
    const float fpsYavasHiz = 10f, fpsHizliHiz = 100f, fpsYavasSure = 0.8f, fpsHizlanmaSuresi = 1.5f;
    const float fpsCubukEsigi = 0.3f, fpsTusIlkBekleme = 0.45f, fpsTusTekrari = 0.12f;
    float fpsKesir, fpsSolSuresi, fpsSolYonu, fpsTusBekleme;
    int fpsTusYonu;
    TextField fpsKutu;
    Label fpsBilgi;

    // Ayarlar sayfası: tuşlar, açıklama ve gezinme
    ScrollView ayarListesi;
    Button sifirla;
    Button[,] tusDugmeleri;                 // [işlem, cihaz]
    Label aciklamaAd, aciklamaMetin, aciklamaOneri;
    VisualElement seciliAyar;
    // Ayar satırı: adı, açıklama kimliği ve grubun ilk satırıysa grup başlığı
    readonly Dictionary<VisualElement, (string ad, string kimlik, VisualElement grup)> ayarSatirlari = new Dictionary<VisualElement, (string, string, VisualElement)>();
    readonly List<VisualElement[]> ayarIzgarasi = new List<VisualElement[]>();     // gezinme: her satırın odaklanan öğeleri
    int ayarSutunu;

    // Duraklatma sayfası
    const int anaToplami = 10;
    Label surenUst, surenAd, surenYer, neBaslik, surenNe;
    VisualElement turSatiri, surenSimge, neBlogu, yapBlogu, surenYap, sapkaBolumu, sapkalar, yanIpucuKutusu;
    Button isiBirak, bastanBasla, takipAna;
    TusluYazi takipAnaYazi, yanIpucu;
    ScrollView yanListesi;
    VisualElement[] solDugmeler;
    VisualElement sonSol, sonSag;       // bölme değiştirip dönünce gelinen öğe
    bool birakOnayi, bastanOnayi;
    bool hikayeBitti;                   // takip düğmesi Janice'i gösterir

    // FPS kaydırıcısı sürüklenirken diske her adımda yazılmaz
    IVisualElementScheduledItem fpsKayitIslemi;
    bool fpsKayitBekliyor;
    int bekleyenFps;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => Acik = false;

    void OnEnable()
    {
        Acik = false;
        var belge = GetComponent<UIDocument>();
        var koku = belge.rootVisualElement;
        kok = koku.Q<VisualElement>("kok");
        if (kok == null)
        {
            Debug.LogError("AyarlarMenusu: UXML içinde 'kok' bulunamadı (UIDocument'a AyarlarMenusu.uxml atanmış mı?).", this);
            return;
        }

        panel = kok.Q<VisualElement>("panel");
        baslik = kok.Q<Label>("baslik");
        sayfaAna = kok.Q<VisualElement>("sayfaAna");
        sayfaAyarlar = kok.Q<VisualElement>("sayfaAyarlar");
        sayfaNasil = kok.Q<VisualElement>("sayfaNasil");
        devam = kok.Q<Button>("devam");
        nasilDugme = kok.Q<Button>("nasil");
        ayarlarDugme = kok.Q<Button>("ayarlar");
        anaMenuDugme = kok.Q<Button>("anaMenu");
        cikis = kok.Q<Button>("cikis");
        geri = kok.Q<Button>("geri");
        vsyncAcik = kok.Q<Button>("vsyncAcik");
        vsyncKapali = kok.Q<Button>("vsyncKapali");
        vsyncSatiri = kok.Q<VisualElement>("vsyncSatiri");
        fpsSatiri = kok.Q<VisualElement>("fpsSatiri");
        fpsSayacAcik = kok.Q<Button>("fpsSayacAcik");
        fpsSayacKapali = kok.Q<Button>("fpsSayacKapali");
        fpsAyrintiAcik = kok.Q<Button>("fpsAyrintiAcik");
        fpsAyrintiKapali = kok.Q<Button>("fpsAyrintiKapali");
        fpsAyrintiSatiri = kok.Q<VisualElement>("fpsAyrintiSatiri");
        fpsKaydirici = kok.Q<SliderInt>("fpsKaydirici");
        fpsKutu = kok.Q<TextField>("fpsKutu");
        fpsBilgi = kok.Q<Label>("fpsBilgi");
        ayarListesi = kok.Q<ScrollView>("ayarListesi");
        sifirla = kok.Q<Button>("sifirla");
        aciklamaAd = kok.Q<Label>("aciklamaAd");
        aciklamaMetin = kok.Q<Label>("aciklamaMetin");
        aciklamaOneri = kok.Q<Label>("aciklamaOneri");

        MetinleriDoldur();
        GrafikBagla();
        AyarlariBagla();
        NasilKur();
        AnaBagla();
        altIpucu = new TusluYazi();
        kok.Q<VisualElement>("altIpucu").Add(altIpucu);
        DugmeleriBagla();
        GezinmeyiKorumaya();
        kok.RegisterCallback<NavigationMoveEvent>(Gezinme, TrickleDown.TrickleDown);

        kok.AddToClassList("gizli");
        SayfaGit(Sayfa.Ana, false);

        Tuslar.Degisti += TusYazilariniYenile;
    }

    void OnDisable()
    {
        Tuslar.Degisti -= TusYazilariniYenile;
        FpsKaydiniBitir();

        // Menü açıkken nesne yok olursa oyun donmuş kalmasın
        if (Acik)
        {
            Acik = false;
            DunyayiSurdur();
        }
        if (giristeBekleyenVar)
        {
            giristeBekleyenVar = false;
            if (GirisBul()) giris.etkin = saklananGirisEtkin;
        }
    }

    // Açma ve kapama
    void Update()
    {
        if (kok == null) return;

        // Kapanıştan sonraki karede oyun girdisi geri gelir (Resume tuşu leyleği zıplatmasın)
        if (giristeBekleyenVar && Time.frameCount > girisDonusKaresi)
        {
            giristeBekleyenVar = false;
            if (giris != null) giris.etkin = saklananGirisEtkin;
        }

        var klavye = Keyboard.current;
        var gamepad = Gamepad.current;
        bool esc = klavye != null && klavye.escapeKey.wasPressedThisFrame;
        bool start = gamepad != null && gamepad.startButton.wasPressedThisFrame;
        bool geriTusu = gamepad != null && gamepad.buttonEast.wasPressedThisFrame;

        // Tuş dinlenirken yalnızca Esc ve Start vardır, o da dinlemeyi iptal eder
        if (Tuslar.Dinleniyor)
        {
            if (esc || start) Tuslar.DinlemeyiIptalEt();
            return;
        }
        if (DinlemeEngeli() || GorevKartlari.Acik || HaritaEkrani.Mesgul || HataBildirimi.Mesgul || IcMekanGecisi.Mesgul) return;

        if (!Acik)
        {
            if ((esc || start) && !AnaMenu.Acik && !CizgiRoman.Acik) Ac(Sayfa.Ana);
            return;
        }

        // Kol ya da kullanılan cihaz değişince tuş simgeleri yenilenir
        if (yazilanKol != Tuslar.Kol || yazilanGamepad != LeylekGiris.GamepadKullaniliyor)
        {
            TusYazilariniYenile();
            KonuGoster(konu);
            IpuclariniYaz();
            if (sayfa == Sayfa.Ana) TakipYenile();
        }

        if (sayfa == Sayfa.Ayarlar) FpsKolla(gamepad, klavye);
        else if (sayfa == Sayfa.Ana) TakipKisayolu(gamepad, klavye);

        if (start) Kapat();
        else if (esc || geriTusu) Geri();
    }

    // Dinleme bittiği kare ve bir sonraki karede tuşlar menüyü etkilemez
    bool DinlemeEngeli() => Tuslar.Dinleniyor || Time.frameCount <= dinlemeBitisKaresi + 1;

    // Ana menünün düğmeleri
    public void NasilAc() => Ac(Sayfa.Nasil);
    public void AyarlarAc() => Ac(Sayfa.Ayarlar);

    void Ac(Sayfa ilk)
    {
        if (Acik) return;
        Acik = true;
        anaMenuden = ilk != Sayfa.Ana;

        if (GirisBul())
        {
            // Kapanış beklerken yeniden açılırsa saklanan değer korunur
            if (!giristeBekleyenVar) saklananGirisEtkin = giris.etkin;
            giris.etkin = false;
            giristeBekleyenVar = false;
        }

        Time.timeScale = 0f;
        AudioListener.pause = true;
        InputSystem.PauseHaptics();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        sayfa = Sayfa.Ana;
        SayfaGit(ilk, true);
        GrafikYenile();
        TusYazilariniYenile();
        IpuclariniYaz();
        kok.RemoveFromClassList("gizli");
    }

    void Geri()
    {
        if (sayfa != Sayfa.Ana && !anaMenuden) SayfaGit(Sayfa.Ana, true);
        else Kapat();
    }

    void Kapat()
    {
        if (!Acik) return;
        Acik = false;
        FpsKaydiniBitir();
        kok.AddToClassList("gizli");
        DunyayiSurdur();

        if (giris != null)
        {
            giristeBekleyenVar = true;
            girisDonusKaresi = Time.frameCount;
        }
    }

    void AnaMenuyeDon()
    {
        Kapat();
        // Bekleyen girdi dönüşü iptal edilir; girdiyi bundan sonra ana menü yönetir
        giristeBekleyenVar = false;
        if (giris != null) giris.etkin = saklananGirisEtkin;
        anaMenu.Ac();
    }

    void DunyayiSurdur()
    {
        AudioListener.pause = false;
        InputSystem.ResumeHaptics();
        if (AnaMenu.Acik) return;   // zamanı ve imleci ana menü yönetir
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    bool GirisBul()
    {
        if (giris == null) giris = FindAnyObjectByType<LeylekGiris>();
        return giris != null;
    }

    // Sayfalar
    void SayfaGit(Sayfa yeni, bool odakla)
    {
        Sayfa eski = sayfa;
        sayfa = yeni;
        bool ana = yeni == Sayfa.Ana;
        Goster(sayfaAna, ana);
        Goster(sayfaAyarlar, yeni == Sayfa.Ayarlar);
        Goster(sayfaNasil, yeni == Sayfa.Nasil);
        Goster(baslik, !ana);
        Goster(geri, !ana);
        Goster(altIpucu.parent, !ana);
        kok.EnableInClassList("duraklatma", ana);
        panel.EnableInClassList("uc", ana);
        panel.EnableInClassList("ayar", yeni == Sayfa.Ayarlar);
        panel.EnableInClassList("genis", yeni == Sayfa.Nasil);
        if (ana && Acik) AnaYenile();
        if (yeni == Sayfa.Ayarlar)
        {
            ayarListesi.scrollOffset = Vector2.zero;
            AciklamaGoster(vsyncSatiri);
        }

        baslik.text = Metinler.Al(yeni == Sayfa.Ayarlar ? "menu.ayarlar" : yeni == Sayfa.Nasil ? "menu.nasil" : "menu.baslik");

        if (!odakla) return;
        Button hedef;
        if (ana) hedef = eski == Sayfa.Ayarlar ? ayarlarDugme : eski == Sayfa.Nasil ? nasilDugme : devam;
        else if (yeni == Sayfa.Ayarlar)
        {
            hedef = OyunAyarlari.VSync ? vsyncAcik : vsyncKapali;
            ayarSutunu = OyunAyarlari.VSync ? 0 : 1;
        }
        else
        {
            KonuGoster(0);
            hedef = konuDugmeleri[0];
        }
        kok.schedule.Execute(() => hedef.Focus());
    }

    static void Goster(VisualElement oge, bool goster) => oge.EnableInClassList("gizli", !goster);

    // Öğe ya da üstlerinden biri gizliyse false
    static bool Gorunur(VisualElement oge)
    {
        for (; oge != null; oge = oge.hierarchy.parent)
            if (oge.ClassListContains("gizli")) return false;
        return true;
    }

    static T Ekle<T>(VisualElement ust, T oge, string sinif) where T : VisualElement
    {
        oge.AddToClassList(sinif);
        ust.Add(oge);
        return oge;
    }

    // Metinler
    void MetinleriDoldur()
    {
        kok.Q<Label>("solBaslik").text = Metinler.Al("menu.baslik");
        devam.text = Metinler.Al("menu.devam");
        nasilDugme.text = Metinler.Al("menu.nasil");
        ayarlarDugme.text = Metinler.Al("menu.ayarlar");
        anaMenuDugme.text = Metinler.Al("menu.anaMenu");
        cikis.text = Metinler.Al("menu.cikis");
        geri.text = Metinler.Al("menu.geri");

        kok.Q<Label>("grafikBaslik").text = Metinler.Al("ayar.grup.grafik");
        kok.Q<Label>("vsyncYazi").text = Metinler.Al("grafik.vsync");
        vsyncAcik.text = Metinler.Al("grafik.acik");
        vsyncKapali.text = Metinler.Al("grafik.kapali");
        kok.Q<Label>("fpsYazi").text = Metinler.Al("grafik.fps");
        kok.Q<Label>("fpsSayacYazi").text = Metinler.Al("grafik.fpsSayac");
        fpsSayacAcik.text = Metinler.Al("grafik.acik");
        fpsSayacKapali.text = Metinler.Al("grafik.kapali");
        kok.Q<Label>("fpsAyrintiYazi").text = Metinler.Al("grafik.fpsAyrinti");
        fpsAyrintiAcik.text = Metinler.Al("grafik.acik");
        fpsAyrintiKapali.text = Metinler.Al("grafik.kapali");

        kok.Q<Label>("tusBaslik").text = Metinler.Al("ayar.grup.tuslar");
        kok.Q<Label>("klavyeYazi").text = Metinler.Al("tuslar.klavye");
        kok.Q<Label>("gamepadYazi").text = Metinler.Al("tuslar.gamepad");
        kok.Q<Label>("tusBilgi").text = Metinler.Al("tuslar.bilgi");
        sifirla.text = Metinler.Al("tuslar.sifirla");
    }

    // Alttaki tuş ipuçları; kol türü değişince de yeniden çizilsin diye önce boşaltılır
    void IpuclariniYaz()
    {
        bool kol = LeylekGiris.GamepadKullaniliyor;
        yanIpucu.Yaz("");
        yanIpucu.Yaz(Metinler.Al(kol ? "menu.yanIpucuKol" : "menu.yanIpucuKlavye"), ipucuTusBoyu, kol);
        altIpucu.Yaz("");
        altIpucu.Yaz(Metinler.Al(kol ? "menu.altIpucuKol" : "menu.altIpucuKlavye"), ipucuTusBoyu, kol);
    }

    // Düğmeler
    void DugmeleriBagla()
    {
        Tikla(devam, Kapat);
        Tikla(nasilDugme, () => SayfaGit(Sayfa.Nasil, true));
        Tikla(ayarlarDugme, () => SayfaGit(Sayfa.Ayarlar, true));
        Tikla(geri, Geri);
        Tikla(anaMenuDugme, AnaMenuyeDon);
        Tikla(cikis, Cik);
        Tikla(sifirla, Tuslar.Sifirla);
    }

    // Dinleme sırasında ve hemen sonrasında basışlar yok sayılır
    void Tikla(Button dugme, Action islem)
    {
        dugme.clicked += () =>
        {
            if (!Acik || DinlemeEngeli()) return;
            islem();
        };
    }

    // Dinlerken gezinme ve onaylama olayları durdurulur; iptali Update yönetir (çift işlem olmasın)
    void GezinmeyiKorumaya()
    {
        kok.RegisterCallback<NavigationCancelEvent>(e => e.StopPropagation(), TrickleDown.TrickleDown);
        kok.RegisterCallback<NavigationMoveEvent>(e => { if (DinlemeEngeli()) e.StopPropagation(); }, TrickleDown.TrickleDown);
        kok.RegisterCallback<NavigationSubmitEvent>(e => { if (DinlemeEngeli()) e.StopPropagation(); }, TrickleDown.TrickleDown);
    }

    public static void Cik()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Gamepad ve oklarla gezinme (duraklatma ve ayarlar sayfaları; How to Play'de Unity'nin kendi gezinmesi)
    void Gezinme(NavigationMoveEvent e)
    {
        if (!Acik || sayfa == Sayfa.Nasil || DinlemeEngeli()) return;
        var yon = e.direction;
        if (yon != NavigationMoveEvent.Direction.Left && yon != NavigationMoveEvent.Direction.Right
            && yon != NavigationMoveEvent.Direction.Up && yon != NavigationMoveEvent.Direction.Down) return;

        e.StopPropagation();
        kok.focusController.IgnoreEvent(e);
        var odakli = kok.focusController.focusedElement as VisualElement;
        VisualElement hedef = sayfa == Sayfa.Ana ? AnaKomsu(odakli, yon) : AyarKomsu(odakli, yon);
        hedef?.Focus();
    }

    // Duraklatma sayfası: sol sütun, orta (takip ve şapkalar), sağ liste
    VisualElement AnaKomsu(VisualElement odakli, NavigationMoveEvent.Direction yon)
    {
        bool sol = yon == NavigationMoveEvent.Direction.Left, sag = yon == NavigationMoveEvent.Direction.Right,
             yukari = yon == NavigationMoveEvent.Direction.Up, asagi = yon == NavigationMoveEvent.Direction.Down;

        int i = Array.IndexOf(solDugmeler, odakli);
        if (i >= 0)
        {
            sonSol = odakli;
            if (yukari || asagi)
            {
                // Gizli düğme atlanır
                for (int s = i + (yukari ? -1 : 1); s >= 0 && s < solDugmeler.Length; s += yukari ? -1 : 1)
                    if (Gorunur(solDugmeler[s])) return solDugmeler[s];
                return null;
            }
            return sag ? OrtaGiris() ?? SagGiris() : null;
        }

        if (odakli == takipAna)
        {
            if (asagi) return SeciliSapka();
            return sol ? sonSol : sag ? SagGiris() : null;
        }

        int h = odakli != null ? sapkalar.IndexOf(odakli) : -1;
        if (h >= 0)
        {
            if (sol) return h > 0 ? sapkalar[h - 1] : sonSol;
            if (sag) return h < sapkalar.childCount - 1 ? sapkalar[h + 1] : SagGiris();
            return yukari && Gorunur(takipAna) ? takipAna : null;
        }

        VisualElement icerik = yanListesi.contentContainer;
        if (odakli != null && odakli.hierarchy.parent == icerik)
        {
            if (sol) return OrtaGiris() ?? sonSol;
            if (sag) return null;
            int s = icerik.IndexOf(odakli) + (yukari ? -1 : 1);
            return s >= 0 && s < icerik.childCount ? icerik[s] : null;
        }
        return devam;
    }

    VisualElement SeciliSapka()
    {
        if (!Gorunur(sapkaBolumu)) return null;
        foreach (VisualElement d in sapkalar.Children())
            if (d.ClassListContains("secili")) return d;
        return sapkalar.childCount > 0 ? sapkalar[0] : null;
    }

    VisualElement OrtaGiris() => Gorunur(takipAna) ? takipAna : SeciliSapka();

    VisualElement SagGiris()
    {
        VisualElement icerik = yanListesi.contentContainer;
        if (sonSag != null && sonSag.hierarchy.parent == icerik) return sonSag;
        return icerik.childCount > 0 && icerik[0] is Button ? icerik[0] : null;
    }

    // Ayarlar sayfası: yukarı-aşağı satır, sağ-sol sütun değiştirir. FPS kaydırıcısında sağ-sol değeri değiştirir (FpsKolla)
    VisualElement AyarKomsu(VisualElement odakli, NavigationMoveEvent.Direction yon)
    {
        if (odakli != null && (odakli == fpsKutu || fpsKutu.Contains(odakli))) odakli = fpsKaydirici;

        int satir = -1, sutun = 0;
        for (int r = 0; r < ayarIzgarasi.Count && satir < 0; r++)
            for (int s = 0; s < ayarIzgarasi[r].Length; s++)
            {
                VisualElement oge = ayarIzgarasi[r][s];
                if (odakli == null || odakli != oge && !oge.Contains(odakli)) continue;
                satir = r;
                sutun = s;
                break;
            }
        if (satir < 0) return OyunAyarlari.VSync ? vsyncAcik : vsyncKapali;

        if (yon == NavigationMoveEvent.Direction.Left || yon == NavigationMoveEvent.Direction.Right)
        {
            int adimX = yon == NavigationMoveEvent.Direction.Left ? -1 : 1;
            for (int s = sutun + adimX; s >= 0 && s < ayarIzgarasi[satir].Length; s += adimX)
            {
                if (!Odaklanir(ayarIzgarasi[satir][s])) continue;
                ayarSutunu = s;
                return ayarIzgarasi[satir][s];
            }
            return null;
        }

        // Tek seçenekli satırdan geçerken eski sütun unutulmaz
        int acikSayisi = 0;
        foreach (VisualElement oge in ayarIzgarasi[satir]) if (Odaklanir(oge)) acikSayisi++;
        if (acikSayisi > 1) ayarSutunu = sutun;

        int adim = yon == NavigationMoveEvent.Direction.Up ? -1 : 1;
        for (int r = satir + adim; r >= 0 && r < ayarIzgarasi.Count; r += adim)
        {
            VisualElement[] sira = ayarIzgarasi[r];
            int istenen = Mathf.Min(ayarSutunu, sira.Length - 1);
            if (Odaklanir(sira[istenen])) return sira[istenen];
            foreach (VisualElement oge in sira) if (Odaklanir(oge)) return oge;
        }
        return null;
    }

    static bool Odaklanir(VisualElement oge) => oge.enabledInHierarchy && Gorunur(oge);

    // Duraklatma sayfası: süren iş, şapka, işi bırakma ve yan görev listesi
    void AnaBagla()
    {
        turSatiri = kok.Q<VisualElement>("turSatiri");
        surenSimge = kok.Q<VisualElement>("surenSimge");
        surenUst = kok.Q<Label>("surenUst");
        surenAd = kok.Q<Label>("surenAd");
        surenYer = kok.Q<Label>("surenYer");
        neBlogu = kok.Q<VisualElement>("neBlogu");
        neBaslik = kok.Q<Label>("neBaslik");
        surenNe = kok.Q<Label>("surenNe");
        yapBlogu = kok.Q<VisualElement>("yapBlogu");
        surenYap = kok.Q<VisualElement>("surenYap");
        takipAna = kok.Q<Button>("takipAna");
        sapkaBolumu = kok.Q<VisualElement>("sapkaBolumu");
        sapkalar = kok.Q<VisualElement>("sapkalar");
        isiBirak = kok.Q<Button>("isiBirak");
        bastanBasla = kok.Q<Button>("bastanBasla");
        yanListesi = kok.Q<ScrollView>("yanListesi");
        yanIpucuKutusu = kok.Q<VisualElement>("yanIpucu");
        solDugmeler = new VisualElement[] { devam, isiBirak, bastanBasla, nasilDugme, ayarlarDugme, anaMenuDugme, cikis };
        sonSol = devam;

        takipAnaYazi = new TusluYazi();
        takipAna.Add(takipAnaYazi);
        yanIpucu = new TusluYazi();
        yanIpucuKutusu.Add(yanIpucu);

        neBaslik.text = Metinler.Al("kart.blok.ne");
        kok.Q<Label>("yapBaslik").text = Metinler.Al("kart.blok.yap");
        kok.Q<Label>("sapkaYazi").text = Metinler.Al("kart.menu.sapka");
        kok.Q<Label>("yanBaslik").text = Metinler.Al("menu.yanBaslik");

        Tikla(takipAna, () => TakipDegistir(GorevYonetici.anaKimlik));
        Tikla(isiBirak, IsiBirak);
        isiBirak.RegisterCallback<FocusOutEvent>(_ => BirakOnayiVer(false));
        Tikla(bastanBasla, BastanBasla);
        bastanBasla.RegisterCallback<FocusOutEvent>(_ => BastanOnayiVer(false));
    }

    void AnaYenile()
    {
        List<GorevYonetici.ListeSatiri> liste = GorevYonetici.Liste();
        SurenYaz(liste);
        SapkalariKur();
        Goster(isiBirak, GorevYonetici.Birakilir);
        BirakOnayiVer(false);
        Goster(bastanBasla, GorevYonetici.BastanBaslar);
        BastanOnayiVer(false);
        YanListesiniKur(liste);
        TakipYenile();
        yanListesi.scrollOffset = Vector2.zero;
        sonSol = devam;
        sonSag = null;
    }

    // Kart: oynanan yan iş; yoksa süren ya da bekleyen ana görev; hikâye bittiyse serbest gün
    void SurenYaz(List<GorevYonetici.ListeSatiri> liste)
    {
        string suruyor = Metinler.Al("liste.suruyor");
        GorevYonetici.ListeSatiri ana = liste.Find(s => s.tur == GorevYonetici.IsTuru.Ana);
        GorevYonetici.ListeSatiri yan = liste.Find(s => s.tur != GorevYonetici.IsTuru.Ana && s.alt == suruyor);
        bool anaVar = ana.kimlik != 0, yanVar = yan.kimlik != 0;     // bulunamayan satırın kimliği 0'dır
        hikayeBitti = anaVar && ana.bitti;

        if (yanVar)
        {
            bool mini = yan.tur == GorevYonetici.IsTuru.Mini;
            string onek = mini ? "mini." + (yan.kimlik - GorevYonetici.miniTabani) : "yan." + (yan.kimlik - GorevYonetici.yanTabani);
            string ust = mini ? Metinler.Al("kart.mini.etiket")
                : string.Format(Metinler.Al("kart.yan.tur"), Metinler.Al("yan.ust"), Metinler.Al("kart.menu.grup." + GorevKartlari.Grup(yan.tur)));
            KartYaz(IsSimgesi(yan.tur), ust, yan.ad, yan.yer, Metinler.Bul(onek + ".ne"), yan.yap);
        }
        else if (anaVar && !ana.bitti)
        {
            string onek = "gorev." + Mathf.Clamp(GorevYonetici.Aktif.Simdi / 10, 1, anaToplami);
            KartYaz(GorevSimgesi.Tur.Ana, Metinler.Al("menu.tur.ana"), ana.ad, ana.alt, Metinler.Bul(onek + ".ne"), Metinler.Bul(onek + ".yap"));
        }
        else KartYaz(null, "", Metinler.Al("kart.menu.bosGun"), "", Metinler.Al("menu.bosGunMetin"), "");

        Goster(takipAna, !yanVar && anaVar && ana.takipEdilir);
    }

    // tur boşsa tür etiketi ve "ne oldu" başlığı yazılmaz
    void KartYaz(GorevSimgesi.Tur? tur, string ust, string ad, string yer, string ne, string yap)
    {
        Goster(turSatiri, tur.HasValue);
        surenSimge.Clear();
        if (tur.HasValue) surenSimge.Add(new GorevSimgesi(tur.Value, kartSimgeBoyu));
        surenUst.text = ust;
        surenAd.text = ad;
        surenYer.text = yer;
        Goster(surenYer, !string.IsNullOrEmpty(yer));
        Goster(neBlogu, !string.IsNullOrEmpty(ne));
        Goster(neBaslik, tur.HasValue);
        surenNe.text = ne;
        Goster(yapBlogu, !string.IsNullOrEmpty(yap));
        surenYap.Clear();
        MaddeleriEkle(surenYap, yap);
    }

    static void MaddeleriEkle(VisualElement ust, string metin)
    {
        if (string.IsNullOrEmpty(metin)) return;
        foreach (string s in metin.Split('\n'))
        {
            VisualElement satir = Ekle(ust, new VisualElement(), "madde");
            Ekle(satir, new VisualElement(), "madde-nokta");
            Ekle(satir, new Label(s), "madde-yazi");
        }
    }

    // Yalnızca alınmış ve bitmemiş yan görevler (mini oyun ve ana görev girmez)
    void YanListesiniKur(List<GorevYonetici.ListeSatiri> liste)
    {
        yanListesi.Clear();
        foreach (GorevYonetici.ListeSatiri s in liste)
        {
            bool yanGorev = s.tur == GorevYonetici.IsTuru.Pano || s.tur == GorevYonetici.IsTuru.Acik || s.tur == GorevYonetici.IsTuru.Ada;
            if (yanGorev && s.alindi && !s.bitti) YanSatiriKur(s);
        }
        bool bos = yanListesi.contentContainer.childCount == 0;
        if (bos)
        {
            var yazi = new Label(Metinler.Al("menu.yanBos"));
            yazi.AddToClassList("yan-bos");
            yanListesi.Add(yazi);
        }
        Goster(yanIpucuKutusu, !bos);
    }

    // Panodan alınan iş, alındıktan sonra öteki yan görevler gibi görünür
    static GorevSimgesi.Tur IsSimgesi(GorevYonetici.IsTuru t) => t == GorevYonetici.IsTuru.Pano ? GorevSimgesi.Tur.Acik : GorevSimgesi.Turu(t);

    // Satır: simge ve ad; basılınca altında yer, kısa özet ve yapılacaklar açılır
    void YanSatiriKur(GorevYonetici.ListeSatiri s)
    {
        var satir = new Button { userData = s.kimlik };
        satir.AddToClassList("yan-satir");

        VisualElement ust = Ekle(satir, new VisualElement(), "yan-ust");
        ust.Add(new GorevSimgesi(IsSimgesi(s.tur), listeSimgeBoyu));
        Ekle(ust, new Label(s.ad), "yan-ad");
        Ekle(ust, new VisualElement(), "yan-takip");

        VisualElement detay = Ekle(satir, new VisualElement(), "yan-detay");
        Goster(detay, false);
        Ekle(detay, new Label(s.yer), "yan-yer");
        Ekle(detay, new Label(Metinler.Bul("yan." + (s.kimlik - GorevYonetici.yanTabani) + ".ne") ?? s.alt), "yan-alt");
        MaddeleriEkle(detay, s.yap);
        if (!s.takipEdilir) Ekle(detay, new Label(Metinler.Al("kart.menu.mesgul")), "yan-not");

        satir.RegisterCallback<FocusInEvent>(_ =>
        {
            sonSag = satir;
            yanListesi.ScrollTo(satir);
        });
        Tikla(satir, () =>
        {
            bool ac = !Gorunur(detay);
            Goster(detay, ac);
            satir.EnableInClassList("acik", ac);
            satir.schedule.Execute(() => yanListesi.ScrollTo(satir)).StartingIn(20);    // yeni boy yerleştikten sonra
        });
        yanListesi.Add(satir);
    }

    // Takip: Y ya da T, yan görev satırındayken o işi, başka yerdeyken karttaki ana görevi takip eder
    void TakipKisayolu(Gamepad gamepad, Keyboard klavye)
    {
        bool basildi = gamepad != null && gamepad.buttonNorth.wasPressedThisFrame || klavye != null && klavye.tKey.wasPressedThisFrame;
        if (!basildi) return;
        var odakli = kok.focusController.focusedElement as VisualElement;
        if (odakli != null && odakli.ClassListContains("yan-satir")) TakipDegistir((int)odakli.userData);
        else if (Gorunur(takipAna)) TakipDegistir(GorevYonetici.anaKimlik);
    }

    void TakipDegistir(int kimlik)
    {
        if (!GorevYonetici.Liste().Exists(s => s.kimlik == kimlik && s.takipEdilir)) return;
        GorevYonetici.TakipEt(kimlik);
        TakipYenile();
    }

    // Altın işaretler ve karttaki takip düğmesi
    void TakipYenile()
    {
        int takip = OyunKaydi.Takip;
        foreach (VisualElement e in yanListesi.Children())
            if (e.userData is int k) e.EnableInClassList("takipte", k == takip);

        bool anaTakipte = takip == GorevYonetici.anaKimlik, kol = LeylekGiris.GamepadKullaniliyor;
        takipAna.EnableInClassList("takipte", anaTakipte);
        string yazi = Metinler.Al(anaTakipte ? "kart.menu.birakTakip" : hikayeBitti ? "menu.takipJanice" : "kart.menu.takip");
        takipAnaYazi.Yaz("");
        takipAnaYazi.Yaz((kol ? "{buttonNorth} " : "{key:t} ") + yazi, ipucuTusBoyu, kol);
    }

    // Şapka seçimi hikâye bitince açılır: kurye şapkası ve sonlardan kazanılanlar
    void SapkalariKur()
    {
        sapkalar.Clear();
        bool acik = OyunKaydi.Son > 0;
        Goster(sapkaBolumu, acik);
        if (!acik) return;
        for (int i = 0; i <= 4; i++)
        {
            if (!OyunKaydi.SapkaVar(i)) continue;
            int no = i;
            var dugme = new Button { text = Metinler.Al("sapka." + i), userData = i };
            dugme.AddToClassList("sapka");
            dugme.EnableInClassList("secili", OyunKaydi.Sapka == i);
            Tikla(dugme, () =>
            {
                GorevYonetici.SapkaTak(no);
                foreach (VisualElement d in sapkalar.Children()) d.EnableInClassList("secili", (int)d.userData == OyunKaydi.Sapka);
            });
            sapkalar.Add(dugme);
        }
    }

    // İş bırakma iki basışla onaylanır
    void IsiBirak()
    {
        if (!birakOnayi)
        {
            BirakOnayiVer(true);
            return;
        }
        GorevYonetici.Birak();
        GorevdenCik();
    }

    // Görevi baştan başlatma da iki basışla onaylanır
    void BastanBasla()
    {
        if (!bastanOnayi)
        {
            BastanOnayiVer(true);
            return;
        }
        GorevYonetici.BastanBaslat();
        GorevdenCik();
    }

    // Onay basışı zıplatmasın diye girdiyi menü kapanışı geri verir
    void GorevdenCik()
    {
        if (GirisBul()) giris.etkin = false;
        saklananGirisEtkin = true;
        Kapat();
    }

    void BastanOnayiVer(bool onay)
    {
        bastanOnayi = onay;
        bastanBasla.text = Metinler.Al(onay ? "kart.menu.bastanOnay" : GorevYonetici.YanSuruyor ? "kart.menu.bastanYan" : "kart.menu.bastan");
        bastanBasla.EnableInClassList("bastan-onay", onay);
    }

    void BirakOnayiVer(bool onay)
    {
        birakOnayi = onay;
        isiBirak.text = Metinler.Al(onay ? "kart.menu.birakOnay" : "kart.menu.birak");
        isiBirak.EnableInClassList("birak-onay", onay);
    }

    // How to Play: solda konular, sağda seçili konunun satırları (metin tablosundan). Tuşlar kullanılan cihaza göre simgeyle yazılır
    Tuslar.KolTuru yazilanKol;
    bool yazilanGamepad;
    Button[] konuDugmeleri;
    int konu;

    void NasilKur()
    {
        VisualElement konular = kok.Q<VisualElement>("nasilKonular");
        nasilIcerik = kok.Q<VisualElement>("nasilIcerik");
        int.TryParse(Metinler.Al("nasil.sayi"), out int sayi);
        konuDugmeleri = new Button[sayi];
        for (int i = 0; i < sayi; i++)
        {
            int sira = i;
            var dugme = new Button { text = Metinler.Al($"nasil.{i}.baslik") };
            dugme.AddToClassList("nasil-konu");
            dugme.RegisterCallback<FocusInEvent>(_ => KonuGoster(sira));
            Tikla(dugme, () => KonuGoster(sira));
            konular.Add(dugme);
            konuDugmeleri[i] = dugme;
        }
        KonuGoster(0);
    }

    void KonuGoster(int sira)
    {
        konu = sira;
        yazilanKol = Tuslar.Kol;
        yazilanGamepad = LeylekGiris.GamepadKullaniliyor;
        for (int i = 0; i < konuDugmeleri.Length; i++) konuDugmeleri[i].EnableInClassList("nasil-secili", i == sira);

        nasilIcerik.Clear();
        Ekle(nasilIcerik, new Label(Metinler.Al($"nasil.{sira}.baslik")), "nasil-baslik");
        string metin = Metinler.Al($"nasil.{sira}.satirlar");
        bool tuslu = metin.IndexOf('|') >= 0;      // tuşlu konuda tuşsuz satır da yazı sütununda durur
        foreach (string satir in metin.Split('\n'))
        {
            int ayrac = satir.IndexOf('|');
            VisualElement oge = Ekle(nasilIcerik, new VisualElement(), "nasil-satir");
            if (tuslu)
            {
                VisualElement tuslar = Ekle(oge, new VisualElement(), "nasil-tuslar");
                if (ayrac > 0) foreach (string ad in satir.Substring(0, ayrac).Split(new[] { '{', '}' }, StringSplitOptions.RemoveEmptyEntries))
                    foreach (TusSimgesi tus in Tuslar.Simgeler(ad, yazilanGamepad, nasilTusBoyu)) tuslar.Add(tus);
            }
            Ekle(oge, new Label(satir.Substring(ayrac + 1)), "nasil-yazi");
        }
    }

    // Grafik
    void GrafikBagla()
    {
        Tikla(vsyncAcik, () => { OyunAyarlari.VSyncSec(true); GrafikYenile(); });
        Tikla(vsyncKapali, () => { OyunAyarlari.VSyncSec(false); GrafikYenile(); });
        Tikla(fpsSayacAcik, () => { OyunAyarlari.FpsGosterSec(true); GrafikYenile(); });
        Tikla(fpsSayacKapali, () => { OyunAyarlari.FpsGosterSec(false); GrafikYenile(); });
        Tikla(fpsAyrintiAcik, () => { OyunAyarlari.FpsAyrintiSec(true); GrafikYenile(); });
        Tikla(fpsAyrintiKapali, () => { OyunAyarlari.FpsAyrintiSec(false); GrafikYenile(); });

        fpsKaydirici.lowValue = OyunAyarlari.EnAzFps;
        fpsKaydirici.highValue = OyunAyarlari.EnCokFps + 1;
        fpsKaydirici.RegisterValueChangedCallback(e =>
        {
            int fps = e.newValue > OyunAyarlari.EnCokFps ? OyunAyarlari.Sinirsiz : e.newValue;
            FpsYazisiniGuncelle(fps);
            bekleyenFps = fps;
            fpsKayitBekliyor = true;
            fpsKayitIslemi?.Pause();
            fpsKayitIslemi = kok.schedule.Execute(FpsKaydiniBitir).StartingIn(fpsKayitGecikmesiMs);
        });
        // Kaydırıcıda A ya da Enter sayı kutusuna geçer
        fpsKaydirici.RegisterCallback<NavigationSubmitEvent>(_ => fpsKutu.Focus());

        fpsKutu.isDelayed = true;
        fpsKutu.RegisterValueChangedCallback(e =>
        {
            if (!FpsCoz(e.newValue, out int fps))
            {
                FpsYazisiniGuncelle(OyunAyarlari.FpsSiniri);
                return;
            }
            fpsKayitBekliyor = false;
            fpsKayitIslemi?.Pause();
            OyunAyarlari.FpsSiniriSec(fps);
            GrafikYenile();
        });
    }

    bool FpsOdakta() => fpsKaydirici.focusController?.focusedElement is VisualElement f && (f == fpsKaydirici || fpsKaydirici.Contains(f));

    // FPS sınırı: yön tuşu ve klavye tek tek, sağ çubuk hızlı; sol çubuk yavaş başlar, basılı tutuldukça sağ çubuğun hızına çıkar
    void FpsKolla(Gamepad gamepad, Keyboard klavye)
    {
        int tus = 0;
        float sol = 0f, sag = 0f;
        if (FpsOdakta() && !OyunAyarlari.VSync)
        {
            if (gamepad != null)
            {
                Vector2 solCubuk = gamepad.leftStick.ReadValue(), sagCubuk = gamepad.rightStick.ReadValue();
                if (Mathf.Abs(solCubuk.x) > fpsCubukEsigi && Mathf.Abs(solCubuk.x) > Mathf.Abs(solCubuk.y)) sol = solCubuk.x;
                if (Mathf.Abs(sagCubuk.x) > fpsCubukEsigi && Mathf.Abs(sagCubuk.x) > Mathf.Abs(sagCubuk.y)) sag = sagCubuk.x;
                tus += (gamepad.dpad.right.isPressed ? 1 : 0) - (gamepad.dpad.left.isPressed ? 1 : 0);
            }
            if (klavye != null) tus += (klavye.rightArrowKey.isPressed ? 1 : 0) - (klavye.leftArrowKey.isPressed ? 1 : 0);
            tus = Math.Sign(tus);
        }
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);

        // Tek tek: her basış 1; basılı tutulunca kısa bir beklemeden sonra yavaşça sürer
        int adim = 0;
        if (tus != fpsTusYonu)
        {
            fpsTusYonu = tus;
            fpsTusBekleme = fpsTusIlkBekleme;
            adim = tus;
        }
        else if (tus != 0 && (fpsTusBekleme -= dt) <= 0f)
        {
            fpsTusBekleme += fpsTusTekrari;
            adim = tus;
        }

        // Çubuklar
        if (sol == 0f || Mathf.Sign(sol) != Mathf.Sign(fpsSolYonu)) fpsSolSuresi = 0f;
        else fpsSolSuresi += dt;
        fpsSolYonu = sol;
        float solHizi = Mathf.Lerp(fpsYavasHiz, fpsHizliHiz, Mathf.InverseLerp(fpsYavasSure, fpsYavasSure + fpsHizlanmaSuresi, fpsSolSuresi));
        float hiz = sag != 0f ? sag * fpsHizliHiz : sol * solHizi;
        if (hiz == 0f) fpsKesir = 0f;
        else
        {
            fpsKesir += hiz * dt;
            int tam = (int)fpsKesir;
            fpsKesir -= tam;
            adim += tam;
        }
        if (adim != 0) fpsKaydirici.value = Mathf.Clamp(fpsKaydirici.value + adim, fpsKaydirici.lowValue, fpsKaydirici.highValue);
    }

    // Yazıyı sayıya çevirir; sınırlara oturtur, sayı değilse false
    static bool FpsCoz(string yazi, out int fps)
    {
        fps = OyunAyarlari.Sinirsiz;
        string temiz = yazi == null ? "" : yazi.Trim();
        if (string.Equals(temiz, Metinler.Al("grafik.sinirsiz"), StringComparison.OrdinalIgnoreCase)) return true;
        if (!int.TryParse(temiz, out int sayi)) return false;
        fps = sayi > OyunAyarlari.EnCokFps ? OyunAyarlari.Sinirsiz : Mathf.Max(sayi, OyunAyarlari.EnAzFps);
        return true;
    }

    // Sürükleme bitince ya da kısa gecikmeyle diske yazılır
    void FpsKaydiniBitir()
    {
        fpsKayitIslemi?.Pause();
        if (!fpsKayitBekliyor) return;
        fpsKayitBekliyor = false;
        OyunAyarlari.FpsSiniriSec(bekleyenFps);
    }

    void FpsYazisiniGuncelle(int fps)
    {
        fpsKutu.SetValueWithoutNotify(fps == OyunAyarlari.Sinirsiz ? Metinler.Al("grafik.sinirsiz") : fps.ToString());
    }

    void GrafikYenile()
    {
        if (kok == null) return;
        Secili(vsyncAcik, OyunAyarlari.VSync);
        Secili(vsyncKapali, !OyunAyarlari.VSync);

        int fps = fpsKayitBekliyor ? bekleyenFps : OyunAyarlari.FpsSiniri;
        fpsKaydirici.SetValueWithoutNotify(fps == OyunAyarlari.Sinirsiz ? fpsKaydirici.highValue : fps);
        FpsYazisiniGuncelle(fps);

        fpsSatiri.SetEnabled(!OyunAyarlari.VSync);
        fpsBilgi.text = OyunAyarlari.VSync ? Metinler.Al("grafik.fpsKapali") : "";

        Secili(fpsSayacAcik, OyunAyarlari.FpsGoster);
        Secili(fpsSayacKapali, !OyunAyarlari.FpsGoster);
        Secili(fpsAyrintiAcik, OyunAyarlari.FpsAyrinti);
        Secili(fpsAyrintiKapali, !OyunAyarlari.FpsAyrinti);
        // Ayrıntı satırı yalnızca sayaç açıkken görünür (gizliyken gezintiye girmez)
        bool ayrintiGorunur = OyunAyarlari.FpsGoster;
        bool odakKaybolacak = !ayrintiGorunur && fpsAyrintiSatiri.focusController?.focusedElement is VisualElement f && fpsAyrintiSatiri.Contains(f);
        Goster(fpsAyrintiSatiri, ayrintiGorunur);
        if (odakKaybolacak) fpsSayacKapali.Focus();
    }

    static void Secili(VisualElement oge, bool secili) => oge.EnableInClassList("secili", secili);

    // Ayar listesi: satırların açıklamaları, tuş satırları ve gezinme ızgarası
    void AyarlariBagla()
    {
        ayarSatirlari.Clear();
        ayarIzgarasi.Clear();
        seciliAyar = null;

        ayarSatirlari[vsyncSatiri] =("grafik.vsync", "vsync", kok.Q<VisualElement>("grafikBaslik"));
        ayarSatirlari[fpsSatiri] = ("grafik.fps", "fps", null);
        ayarSatirlari[kok.Q<VisualElement>("fpsSayacSatiri")] = ("grafik.fpsSayac", "fpsSayac", null);
        ayarSatirlari[fpsAyrintiSatiri] = ("grafik.fpsAyrinti", "fpsAyrinti", null);
        ayarSatirlari[sifirla] = ("tuslar.sifirla", "sifirla", null);
        ayarIzgarasi.Add(new VisualElement[] { vsyncAcik, vsyncKapali });
        ayarIzgarasi.Add(new VisualElement[] { fpsKaydirici });
        ayarIzgarasi.Add(new VisualElement[] { fpsSayacAcik, fpsSayacKapali });
        ayarIzgarasi.Add(new VisualElement[] { fpsAyrintiAcik, fpsAyrintiKapali });
        TusSatirlariniKur();
        ayarIzgarasi.Add(new VisualElement[] { sifirla });
        ayarIzgarasi.Add(new VisualElement[] { geri });

        // Odaktaki ya da farenin üstündeki ayar anlatılır; kaydırma odağı izler
        ayarListesi.RegisterCallback<PointerMoveEvent>(e =>
        {
            VisualElement satir = AyarSatiriBul(e.target as VisualElement);
            if (satir != null) AciklamaGoster(satir);
        }, TrickleDown.TrickleDown);
        ayarListesi.RegisterCallback<FocusInEvent>(e =>
        {
            VisualElement satir = AyarSatiriBul(e.target as VisualElement);
            if (satir == null) return;
            AciklamaGoster(satir);
            VisualElement grup = ayarSatirlari[satir].grup;
            if (grup != null) ayarListesi.ScrollTo(grup);
            ayarListesi.ScrollTo(satir);
        });
    }

    VisualElement AyarSatiriBul(VisualElement oge)
    {
        for (; oge != null && oge != ayarListesi; oge = oge.hierarchy.parent)
            if (ayarSatirlari.ContainsKey(oge)) return oge;
        return null;
    }

    void AciklamaGoster(VisualElement satir)
    {
        if (satir == seciliAyar) return;
        seciliAyar?.RemoveFromClassList("ayar-secili");
        seciliAyar = satir;
        satir.AddToClassList("ayar-secili");

        var (ad, kimlik, _) = ayarSatirlari[satir];
        aciklamaAd.text = Metinler.Al(ad);
        aciklamaMetin.text = Metinler.Al("ayar.aciklama." + kimlik);
        string oneri = Metinler.Bul("ayar.oneri." + kimlik);
        aciklamaOneri.text = oneri;
        Goster(aciklamaOneri, oneri != null);
    }

    // Tuşlar
    void TusSatirlariniKur()
    {
        var islemler = (Tuslar.Islem[])Enum.GetValues(typeof(Tuslar.Islem));
        tusDugmeleri = new Button[islemler.Length, 2];
        VisualElement tusSatirlari = kok.Q<VisualElement>("tusSatirlari");
        tusSatirlari.Clear();

        foreach (var islem in islemler)
        {
            var satir = new VisualElement();
            satir.AddToClassList("satir");
            satir.AddToClassList("ayar-satiri");
            Ekle(satir, new Label(Metinler.Al("islem." + islem)), "satir-yazi");

            for (int c = 0; c < 2; c++)
            {
                var cihaz = (Tuslar.Cihaz)c;
                var dugme = new Button();
                dugme.AddToClassList("tus");
                dugme.SetEnabled(Tuslar.Degistirilebilir(islem, cihaz));
                Tikla(dugme, () => DinlemeyeBasla(islem, cihaz));
                tusDugmeleri[(int)islem, c] = dugme;
                satir.Add(dugme);
            }
            tusSatirlari.Add(satir);
            ayarSatirlari[satir] = ("islem." + islem, "islem." + islem, (int)islem == 0 ? kok.Q<VisualElement>("tusBaslikSatiri") : null);
            ayarIzgarasi.Add(new VisualElement[] { tusDugmeleri[(int)islem, 0], tusDugmeleri[(int)islem, 1] });
        }
        TusYazilariniYenile();
    }

    void DinlemeyeBasla(Tuslar.Islem islem, Tuslar.Cihaz cihaz)
    {
        var dugme = tusDugmeleri[(int)islem, (int)cihaz];
        dugme.Clear();
        dugme.AddToClassList("bekliyor");
        dugme.text = Metinler.Al("tuslar.bekle");
        Tuslar.Dinle(islem, cihaz, () =>
        {
            dinlemeBitisKaresi = Time.frameCount;
            TusYazilariniYenile();
            if (Acik) dugme.Focus();
        });
    }

    void TusYazilariniYenile()
    {
        if (tusDugmeleri == null) return;
        for (int i = 0; i < tusDugmeleri.GetLength(0); i++)
            for (int c = 0; c < 2; c++)
                TusuCiz((Tuslar.Islem)i, (Tuslar.Cihaz)c);
    }

    void TusuCiz(Tuslar.Islem islem, Tuslar.Cihaz cihaz)
    {
        Button dugme = tusDugmeleri[(int)islem, (int)cihaz];
        dugme.RemoveFromClassList("bekliyor");
        dugme.text = "";
        dugme.Clear();

        // Kolda yürüme sol çubuktur: değiştirilemez ve Tuslar'da bağlaması yoktur
        bool pad = cihaz == Tuslar.Cihaz.Gamepad;
        string ad = Tuslar.Degistirilebilir(islem, cihaz) ? islem.ToString() : "leftStick";
        foreach (TusSimgesi simge in Tuslar.Simgeler(ad, pad, tusSatiriBoyu)) dugme.Add(simge);

        // Farenin yan tuşları simgeden ayırt edilemez, adı da yazılır
        if (pad) return;
        string yazi = Tuslar.Ad(islem, cihaz);
        if (yazi == Metinler.Al("tus.<Mouse>/forwardButton") || yazi == Metinler.Al("tus.<Mouse>/backButton"))
            Ekle(dugme, new Label(yazi), "tus-ek");
    }
}

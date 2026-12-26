using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

// Duraklatma ve ayarlar menüsü: Devam, Nasıl Oynanır, Grafik, Tuşlar, Ana Menü, Çıkış (KARARLAR "Arayüz").
// Arayüz AyarlarMenusu.uxml ve .uss dosyalarındadır; stil yalnızca USS sınıflarıyla verilir.
[RequireComponent(typeof(UIDocument))]
public class AyarlarMenusu : MonoBehaviour
{
    enum Sayfa { Ana, Grafik, Tuslar, Nasil }

    // Bağlantılar
    [SerializeField] LeylekGiris giris;
    [SerializeField] AnaMenu anaMenu;

    // Ayarlar
    [SerializeField, Min(0)] int fpsKayitGecikmesiMs = 400;

    // Durum
    public static bool Acik { get; private set; }

    Sayfa sayfa = Sayfa.Ana;
    bool anaMenuden;   // tek sayfa ana menüden açıldı; geri dönünce duraklatma menüsü değil ana menü gelir
    bool giristeBekleyenVar;
    bool saklananGirisEtkin = true;
    int girisDonusKaresi;
    int dinlemeBitisKaresi = -10;

    // Arayüz öğeleri
    VisualElement kok;
    Label baslik;
    VisualElement sayfaAna, sayfaGrafik, sayfaTuslar, sayfaNasil;
    Button devam, nasilDugme, grafikDugme, tuslarDugme, anaMenuDugme, cikis, geri;
    VisualElement panel, nasilIcerik;
    Button vsyncAcik, vsyncKapali;
    Button fpsSayacAcik, fpsSayacKapali, fpsAyrintiAcik, fpsAyrintiKapali;
    VisualElement fpsSatiri, fpsAyrintiSatiri;
    SliderInt fpsKaydirici;
    // FPS sınırının kolla değişme hızı (sayı/sn) ve süreleri (sn)
    const float fpsYavasHiz = 10f, fpsHizliHiz = 100f, fpsYavasSure = 0.8f, fpsHizlanmaSuresi = 1.5f;
    const float fpsCubukEsigi = 0.3f, fpsTusIlkBekleme = 0.45f, fpsTusTekrari = 0.12f;
    float fpsKesir, fpsSolSuresi, fpsSolYonu, fpsTusBekleme;
    int fpsTusYonu;
    TextField fpsKutu;
    Label fpsBilgi;
    ScrollView tusListesi;
    Button sifirla;

    // Tuş satırları ([işlem, cihaz])
    Button[,] tusDugmeleri;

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

        baslik = kok.Q<Label>("baslik");
        sayfaAna = kok.Q<VisualElement>("sayfaAna");
        sayfaGrafik = kok.Q<VisualElement>("sayfaGrafik");
        sayfaTuslar = kok.Q<VisualElement>("sayfaTuslar");
        sayfaNasil = kok.Q<VisualElement>("sayfaNasil");
        panel = kok.Q<VisualElement>("panel");
        nasilDugme = kok.Q<Button>("nasil");
        devam = kok.Q<Button>("devam");
        grafikDugme = kok.Q<Button>("grafik");
        tuslarDugme = kok.Q<Button>("tuslar");
        anaMenuDugme = kok.Q<Button>("anaMenu");
        cikis = kok.Q<Button>("cikis");
        geri = kok.Q<Button>("geri");
        vsyncAcik = kok.Q<Button>("vsyncAcik");
        vsyncKapali = kok.Q<Button>("vsyncKapali");
        fpsSatiri = kok.Q<VisualElement>("fpsSatiri");
        fpsSayacAcik = kok.Q<Button>("fpsSayacAcik");
        fpsSayacKapali = kok.Q<Button>("fpsSayacKapali");
        fpsAyrintiAcik = kok.Q<Button>("fpsAyrintiAcik");
        fpsAyrintiKapali = kok.Q<Button>("fpsAyrintiKapali");
        fpsAyrintiSatiri = kok.Q<VisualElement>("fpsAyrintiSatiri");
        fpsKaydirici = kok.Q<SliderInt>("fpsKaydirici");
        fpsKutu = kok.Q<TextField>("fpsKutu");
        fpsBilgi = kok.Q<Label>("fpsBilgi");
        tusListesi = kok.Q<ScrollView>("tusListesi");
        sifirla = kok.Q<Button>("sifirla");

        MetinleriDoldur();
        GrafikBagla();
        TusSatirlariniKur();
        NasilKur();
        DugmeleriBagla();
        GezinmeyiKorumaya();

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
        if (DinlemeEngeli() || HaritaEkrani.Mesgul || HataBildirimi.Mesgul || IcMekanGecisi.Mesgul) return;

        if (!Acik)
        {
            if ((esc || start) && !AnaMenu.Acik && !CizgiRoman.Acik) Ac(Sayfa.Ana);
            return;
        }

        // Kol ya da kullanılan cihaz değişince tuş adları yenilenir
        if (yazilanKol != Tuslar.Kol || yazilanGamepad != LeylekGiris.GamepadKullaniliyor)
        {
            TusYazilariniYenile();
            KonuGoster(konu);
        }

        if (sayfa == Sayfa.Grafik) FpsKolla(gamepad, klavye);

        if (start) Kapat();
        else if (esc || geriTusu) Geri();
    }

    // Dinleme bittiği kare ve bir sonraki karede tuşlar menüyü etkilemez
    bool DinlemeEngeli() => Tuslar.Dinleniyor || Time.frameCount <= dinlemeBitisKaresi + 1;

    // Ana menünün düğmeleri
    public void NasilAc() => Ac(Sayfa.Nasil);
    public void GrafikAc() => Ac(Sayfa.Grafik);
    public void TuslarAc() => Ac(Sayfa.Tuslar);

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

        SayfaGit(ilk, true);
        GrafikYenile();
        TusYazilariniYenile();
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
        sayfa = yeni;
        Goster(sayfaAna, yeni == Sayfa.Ana);
        Goster(sayfaGrafik, yeni == Sayfa.Grafik);
        Goster(sayfaTuslar, yeni == Sayfa.Tuslar);
        Goster(sayfaNasil, yeni == Sayfa.Nasil);
        Goster(geri, yeni != Sayfa.Ana);
        panel.EnableInClassList("genis", yeni == Sayfa.Nasil);

        string anahtar = yeni == Sayfa.Ana ? "menu.baslik" : yeni == Sayfa.Grafik ? "menu.grafik" : yeni == Sayfa.Nasil ? "menu.nasil" : "menu.tuslar";
        baslik.text = Metinler.Al(anahtar);

        if (!odakla) return;
        Button hedef = null;
        if (yeni == Sayfa.Ana) hedef = devam;
        else if (yeni == Sayfa.Grafik) hedef = OyunAyarlari.VSync ? vsyncAcik : vsyncKapali;
        else if (yeni == Sayfa.Nasil) { KonuGoster(0); hedef = konuDugmeleri[0]; }
        else hedef = IlkTusDugmesi();
        if (hedef != null) kok.schedule.Execute(() => hedef.Focus());
    }

    static void Goster(VisualElement oge, bool goster)
    {
        if (goster) oge.RemoveFromClassList("gizli");
        else oge.AddToClassList("gizli");
    }

    // Metinler
    void MetinleriDoldur()
    {
        devam.text = Metinler.Al("menu.devam");
        nasilDugme.text = Metinler.Al("menu.nasil");
        grafikDugme.text = Metinler.Al("menu.grafik");
        tuslarDugme.text = Metinler.Al("menu.tuslar");
        anaMenuDugme.text = Metinler.Al("menu.anaMenu");
        cikis.text = Metinler.Al("menu.cikis");
        geri.text = Metinler.Al("menu.geri");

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

        kok.Q<Label>("klavyeYazi").text = Metinler.Al("tuslar.klavye");
        kok.Q<Label>("gamepadYazi").text = Metinler.Al("tuslar.gamepad");
        kok.Q<Label>("tusBilgi").text = Metinler.Al("tuslar.bilgi");
        sifirla.text = Metinler.Al("tuslar.sifirla");
    }

    // Düğmeler
    void DugmeleriBagla()
    {
        Tikla(devam, Kapat);
        Tikla(nasilDugme, () => SayfaGit(Sayfa.Nasil, true));
        Tikla(grafikDugme, () => SayfaGit(Sayfa.Grafik, true));
        Tikla(tuslarDugme, () => SayfaGit(Sayfa.Tuslar, true));
        Tikla(geri, Geri);
        Tikla(anaMenuDugme, AnaMenuyeDon);
        Tikla(cikis, Cik);
        Tikla(sifirla, () =>
        {
            Tuslar.Sifirla();
            TusYazilariniYenile();
        });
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
        NasilEkle(nasilIcerik, new Label(Metinler.Al($"nasil.{sira}.baslik")), "nasil-baslik");
        string metin = Metinler.Al($"nasil.{sira}.satirlar");
        bool tuslu = metin.IndexOf('|') >= 0;      // tuşlu konuda tuşsuz satır da yazı sütununda durur
        foreach (string satir in metin.Split('\n'))
        {
            int ayrac = satir.IndexOf('|');
            VisualElement oge = NasilEkle(nasilIcerik, new VisualElement(), "nasil-satir");
            if (tuslu)
            {
                VisualElement tuslar = NasilEkle(oge, new VisualElement(), "nasil-tuslar");
                if (ayrac > 0) foreach (string ad in satir.Substring(0, ayrac).Split(new[] { '{', '}' }, StringSplitOptions.RemoveEmptyEntries))
                    foreach (string yazi in TusAdlari(ad)) TusSimgesi(tuslar, yazi);
            }
            NasilEkle(oge, new Label(satir.Substring(ayrac + 1)), "nasil-yazi");
        }
    }

    static T NasilEkle<T>(VisualElement ust, T oge, string sinif) where T : VisualElement
    {
        oge.AddToClassList(sinif);
        ust.Add(oge);
        return oge;
    }

    void TusSimgesi(VisualElement ust, string yazi)
    {
        var simge = NasilEkle(ust, new Label(yazi), "nasil-tus");
        // Ön tuşlar renkli yuvarlaktır (Nintendo'da harflerin yeri ve rengi farklıdır, düz kalır)
        if (!yazilanGamepad || yazilanKol != Tuslar.KolTuru.Xbox || yazi != "A" && yazi != "B" && yazi != "X" && yazi != "Y") return;
        simge.AddToClassList("nasil-tus-yuvarlak");
        simge.AddToClassList("nasil-tus-" + yazi);
    }

    // Metindeki tuş adının kullanılan cihazdaki karşılığı; oyuncunun değiştirdiği tuş yazılır
    string[] TusAdlari(string ad)
    {
        bool pad = yazilanGamepad;
        Tuslar.Cihaz cihaz = pad ? Tuslar.Cihaz.Gamepad : Tuslar.Cihaz.KlavyeFare;
        switch (ad)
        {
            case "yon":
                if (pad) return new[] { Metinler.Al("tus.solCubuk") };
                return new[] { Tuslar.Ad(Tuslar.Islem.Ileri, cihaz), Tuslar.Ad(Tuslar.Islem.Sol, cihaz), Tuslar.Ad(Tuslar.Islem.Geri, cihaz), Tuslar.Ad(Tuslar.Islem.Sag, cihaz) };
            case "bakis": return new[] { Metinler.Al(pad ? "tus.sagCubuk" : "tus.fare") };
            case "harita": return new[] { pad ? Tuslar.Doldur("{select}") : "F3" };
            case "hata": return new[] { pad ? Metinler.Al("tus.asagi") : "F4" };
        }
        return new[] { Enum.TryParse(ad, out Tuslar.Islem islem) ? Tuslar.Ad(islem, cihaz) : ad };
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

        // Sağ-sol olaylarını kaydırıcı değil FpsKolla işler
        kok.RegisterCallback<NavigationMoveEvent>(e =>
        {
            if (!FpsOdakta() || (e.direction != NavigationMoveEvent.Direction.Left && e.direction != NavigationMoveEvent.Direction.Right)) return;
            e.StopPropagation();
            fpsKaydirici.focusController.IgnoreEvent(e);
        }, TrickleDown.TrickleDown);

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

    static void Secili(VisualElement oge, bool secili)
    {
        if (secili) oge.AddToClassList("secili");
        else oge.RemoveFromClassList("secili");
    }

    // Tuşlar
    void TusSatirlariniKur()
    {
        var islemler = (Tuslar.Islem[])Enum.GetValues(typeof(Tuslar.Islem));
        tusDugmeleri = new Button[islemler.Length, 2];
        tusListesi.Clear();

        foreach (var islem in islemler)
        {
            var satir = new VisualElement();
            satir.AddToClassList("satir");

            var yazi = new Label(Metinler.Al("islem." + islem));
            yazi.AddToClassList("satir-yazi");
            satir.Add(yazi);

            for (int c = 0; c < 2; c++)
            {
                var cihaz = (Tuslar.Cihaz)c;
                var dugme = new Button();
                dugme.AddToClassList("tus");
                dugme.SetEnabled(Tuslar.Degistirilebilir(islem, cihaz));
                dugme.RegisterCallback<FocusInEvent>(_ => tusListesi.ScrollTo(satir));
                Tikla(dugme, () => DinlemeyeBasla(islem, cihaz));
                tusDugmeleri[(int)islem, c] = dugme;
                satir.Add(dugme);
            }
            tusListesi.Add(satir);
        }
        TusYazilariniYenile();
    }

    void DinlemeyeBasla(Tuslar.Islem islem, Tuslar.Cihaz cihaz)
    {
        var dugme = tusDugmeleri[(int)islem, (int)cihaz];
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
        {
            for (int c = 0; c < 2; c++)
            {
                var dugme = tusDugmeleri[i, c];
                dugme.RemoveFromClassList("bekliyor");
                dugme.text = Tuslar.Ad((Tuslar.Islem)i, (Tuslar.Cihaz)c);
            }
        }
    }

    Button IlkTusDugmesi()
    {
        for (int i = 0; i < tusDugmeleri.GetLength(0); i++)
            for (int c = 0; c < 2; c++)
                if (tusDugmeleri[i, c].enabledSelf) return tusDugmeleri[i, c];
        return sifirla;
    }
}

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

// Duraklatma ve ayarlar menüsü: Devam, Nasıl Oynanır, Grafik, Tuşlar, Ana Menü, Çıkış (KARARLAR "Arayüz").
// Duraklatma sayfası üç bölmedir: solda düğmeler, ortada süren iş ve toplananlar, sağda iş listesi (GorevYonetici.Liste).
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

    // Duraklatma sayfasının orta ve sağ bölmeleri
    const int emzikToplami = 40, yanToplami = 16, anaToplami = 10;
    Label surenUst, surenAd, surenYer, surenAlt, emzikSayisi, yanSayisi, sapkaYazi, islerBaslik;
    VisualElement emzikDolu, yanDolu, sapkaBolumu, sapkalar;
    Button isiBirak, bastanBasla, takipDugmesi, seciliSatir, ilkSatir;
    ScrollView isListesi;
    VisualElement[] solDugmeler;
    VisualElement sonSol;       // orta ve sağdan sola dönünce gelinen düğme
    int seciliIs;               // listede altı açık iş (GorevYonetici kimliği; 0 yok)
    bool birakOnayi, bastanOnayi;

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
        AnaBagla();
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
        if (DinlemeEngeli() || GorevKartlari.Acik || HaritaEkrani.Mesgul || HataBildirimi.Mesgul || IcMekanGecisi.Mesgul) return;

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
        panel.EnableInClassList("uc", yeni == Sayfa.Ana);
        if (yeni == Sayfa.Ana && Acik) AnaYenile();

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

    // Duraklatma sayfası: süren iş, toplananlar, şapka, işi bırakma ve iş listesi
    void AnaBagla()
    {
        surenUst = kok.Q<Label>("surenUst");
        surenAd = kok.Q<Label>("surenAd");
        surenYer = kok.Q<Label>("surenYer");
        surenAlt = kok.Q<Label>("surenAlt");
        emzikSayisi = kok.Q<Label>("emzikSayisi");
        emzikDolu = kok.Q<VisualElement>("emzikDolu");
        yanSayisi = kok.Q<Label>("yanSayisi");
        yanDolu = kok.Q<VisualElement>("yanDolu");
        sapkaBolumu = kok.Q<VisualElement>("sapkaBolumu");
        sapkaYazi = kok.Q<Label>("sapkaYazi");
        sapkalar = kok.Q<VisualElement>("sapkalar");
        isiBirak = kok.Q<Button>("isiBirak");
        islerBaslik = kok.Q<Label>("islerBaslik");
        isListesi = kok.Q<ScrollView>("isListesi");
        bastanBasla = kok.Q<Button>("bastanBasla");
        solDugmeler = new VisualElement[] { devam, bastanBasla, nasilDugme, grafikDugme, tuslarDugme, anaMenuDugme, cikis };
        sonSol = devam;

        surenUst.text = Metinler.Al("kart.menu.suren");
        sapkaYazi.text = Metinler.Al("kart.menu.sapka");
        islerBaslik.text = Metinler.Al("kart.menu.isler");

        Tikla(isiBirak, IsiBirak);
        isiBirak.RegisterCallback<FocusOutEvent>(_ => BirakOnayiVer(false));
        Tikla(bastanBasla, BastanBasla);
        bastanBasla.RegisterCallback<FocusOutEvent>(_ => BastanOnayiVer(false));
        kok.RegisterCallback<NavigationMoveEvent>(AnaGezinme, TrickleDown.TrickleDown);
    }

    void AnaYenile()
    {
        List<GorevYonetici.ListeSatiri> liste = GorevYonetici.Liste();
        SurenYaz(liste);

        int emzik = OyunKaydi.EmzikSayisi, yan = OyunKaydi.YanSayisi;
        emzikSayisi.text = string.Format(Metinler.Al("kart.menu.emzik"), emzik, emzikToplami);
        emzikDolu.style.width = Length.Percent(Mathf.Clamp01(emzik / (float)emzikToplami) * 100f);
        yanSayisi.text = string.Format(Metinler.Al("kart.menu.yan"), yan, yanToplami);
        yanDolu.style.width = Length.Percent(Mathf.Clamp01(yan / (float)yanToplami) * 100f);

        SapkalariKur();
        Goster(isiBirak, GorevYonetici.Birakilir);
        BirakOnayiVer(false);
        Goster(bastanBasla, GorevYonetici.BastanBaslar);
        BastanOnayiVer(false);

        seciliIs = 0;
        ListeKur(liste);
        isListesi.scrollOffset = Vector2.zero;
        sonSol = devam;
    }

    // Oynanan iş; yan iş sürerken ana görev satırı da "sürüyor" görünür, bu yüzden önce yan işe bakılır
    static int SurenSira(List<GorevYonetici.ListeSatiri> liste, out bool yanIsSuruyor)
    {
        string suruyor = Metinler.Al("liste.suruyor");
        int yan = -1, ana = -1, takip = -1;
        for (int i = 0; i < liste.Count; i++)
        {
            GorevYonetici.ListeSatiri s = liste[i];
            if (s.takipte) takip = i;
            if (s.alt != suruyor) continue;
            if (s.tur == GorevYonetici.IsTuru.Ana) ana = i;
            else yan = i;
        }
        yanIsSuruyor = yan >= 0;
        return yan >= 0 ? yan : ana >= 0 ? ana : takip;
    }

    void SurenYaz(List<GorevYonetici.ListeSatiri> liste)
    {
        int sira = SurenSira(liste, out _);
        Goster(surenYer, sira >= 0);
        if (sira < 0)
        {
            surenAd.text = Metinler.Al("kart.menu.bosGun");
            surenAlt.text = Metinler.Al("kart.menu.bosGunMetin");
            return;
        }
        GorevYonetici.ListeSatiri s = liste[sira];
        surenAd.text = s.ad;
        surenYer.text = Metinler.Al("kart.menu.grup." + GorevKartlari.Grup(s.tur)) + (string.IsNullOrEmpty(s.yer) ? "" : " · " + s.yer);

        // Ne yapılacağı metin tablosundan; yoksa listedeki alt yazı
        string anahtar = s.tur == GorevYonetici.IsTuru.Ana ? "gorev." + Mathf.Clamp(GorevYonetici.Aktif.Simdi / 10, 1, anaToplami) + ".yap"
            : s.tur == GorevYonetici.IsTuru.Mini ? "mini." + (s.kimlik - GorevYonetici.miniTabani) + ".ne"
            : "yan." + (s.kimlik - GorevYonetici.yanTabani) + ".yap";
        surenAlt.text = Metinler.Bul(anahtar) ?? s.alt;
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

    void ListeKur(List<GorevYonetici.ListeSatiri> liste)
    {
        isListesi.Clear();
        takipDugmesi = seciliSatir = ilkSatir = null;
        if (liste.Count == 0)
        {
            ListeyeYaz(Metinler.Al("kart.menu.bosListe"), "takip-yok");
            return;
        }

        SurenSira(liste, out bool yanIsSuruyor);
        for (int grup = 0; grup <= 4; grup++)
        {
            bool baslikKondu = false;
            foreach (GorevYonetici.ListeSatiri s in liste)
            {
                if (GorevKartlari.Grup(s.tur) != grup) continue;
                if (!baslikKondu) ListeyeYaz(Metinler.Al("kart.menu.grup." + grup), "is-grup");
                baslikKondu = true;

                // Yan iş sürerken ana görev bekliyordur
                string alt = yanIsSuruyor && s.tur == GorevYonetici.IsTuru.Ana ? Metinler.Al(s.bitti ? "liste.yeniden" : "liste.janice") : s.alt;
                Button satir = SatirKur(s, alt);
                if (ilkSatir == null) ilkSatir = satir;
                if (s.kimlik != seciliIs) continue;
                seciliSatir = satir;
                TakipSatiri(s);
            }
        }
    }

    void ListeyeYaz(string metin, string sinif)
    {
        var yazi = new Label(metin);
        yazi.AddToClassList(sinif);
        isListesi.Add(yazi);
    }

    Button SatirKur(GorevYonetici.ListeSatiri s, string alt)
    {
        var satir = new Button { userData = s.kimlik };
        satir.AddToClassList("is-satir");
        satir.EnableInClassList("is-bitti", s.bitti);
        satir.EnableInClassList("is-takipte", s.takipte);
        satir.EnableInClassList("is-acik", s.kimlik == seciliIs);

        VisualElement isaret = NasilEkle(satir, new VisualElement(), "is-isaret");
        if (s.bitti) NasilEkle(isaret, new VisualElement(), "is-tik");
        VisualElement yazilar = NasilEkle(satir, new VisualElement(), "is-yazilar");
        NasilEkle(yazilar, new Label(s.ad), "is-ad");
        NasilEkle(yazilar, new Label(s.yer), "is-yer");
        NasilEkle(yazilar, new Label(alt), "is-alt");

        satir.RegisterCallback<FocusInEvent>(_ => isListesi.ScrollTo(satir));
        Tikla(satir, () =>
        {
            seciliIs = seciliIs == s.kimlik ? 0 : s.kimlik;
            ListeyiYenile(s.kimlik);
        });
        isListesi.Add(satir);
        return satir;
    }

    // Seçili satırın altı: takip düğmesi ya da neden takip edilemediği
    void TakipSatiri(GorevYonetici.ListeSatiri s)
    {
        if (!s.takipEdilir && !s.takipte)
        {
            ListeyeYaz(Metinler.Al(s.bitti ? "kart.menu.bitti" : "kart.menu.mesgul"), "takip-yok");
            return;
        }
        var dugme = new Button { text = Metinler.Al(s.takipte ? "kart.menu.birakTakip" : "kart.menu.takip") };
        dugme.AddToClassList("takip");
        dugme.RegisterCallback<FocusInEvent>(_ => isListesi.ScrollTo(dugme));
        Tikla(dugme, () =>
        {
            GorevYonetici.TakipEt(s.kimlik);
            ListeyiYenile(s.kimlik);
        });
        isListesi.Add(dugme);
        takipDugmesi = dugme;
    }

    // Liste yeniden kurulunca kaydırma yeri ve odak korunur
    void ListeyiYenile(int kimlik)
    {
        Vector2 kaydirma = isListesi.scrollOffset;
        List<GorevYonetici.ListeSatiri> liste = GorevYonetici.Liste();
        ListeKur(liste);
        SurenYaz(liste);

        Button hedef = takipDugmesi ?? seciliSatir ?? SatirBul(kimlik);
        kok.schedule.Execute(() =>
        {
            isListesi.scrollOffset = kaydirma;
            hedef?.Focus();
        }).StartingIn(20);
    }

    // Altı kapatılan satır yeniden bulunur
    Button SatirBul(int kimlik)
    {
        foreach (VisualElement e in isListesi.Children())
            if (e is Button b && b.userData is int k && k == kimlik) return b;
        return ilkSatir;
    }

    // Gamepad ve oklarla bölmeler arasında gezinme: sol sütun, orta (şapkalar ve bırak), sağ liste
    void AnaGezinme(NavigationMoveEvent e)
    {
        if (!Acik || sayfa != Sayfa.Ana || DinlemeEngeli()) return;
        var yon = e.direction;
        if (yon != NavigationMoveEvent.Direction.Left && yon != NavigationMoveEvent.Direction.Right
            && yon != NavigationMoveEvent.Direction.Up && yon != NavigationMoveEvent.Direction.Down) return;

        e.StopPropagation();
        kok.focusController.IgnoreEvent(e);
        Komsu(kok.focusController.focusedElement as VisualElement, yon)?.Focus();
    }

    VisualElement Komsu(VisualElement odakli, NavigationMoveEvent.Direction yon)
    {
        bool sol = yon == NavigationMoveEvent.Direction.Left, sag = yon == NavigationMoveEvent.Direction.Right,
             yukari = yon == NavigationMoveEvent.Direction.Up, asagi = yon == NavigationMoveEvent.Direction.Down;
        bool birakVar = !isiBirak.ClassListContains("gizli");

        int i = Array.IndexOf(solDugmeler, odakli);
        if (i >= 0)
        {
            sonSol = odakli;
            if (yukari || asagi)
            {
                // Gizli düğme atlanır
                for (int s = i + (yukari ? -1 : 1); s >= 0 && s < solDugmeler.Length; s += yukari ? -1 : 1)
                    if (!solDugmeler[s].ClassListContains("gizli")) return solDugmeler[s];
                return odakli;
            }
            return sag ? OrtaGiris() ?? SagGiris() : null;
        }

        int h = odakli != null ? sapkalar.IndexOf(odakli) : -1;
        if (h >= 0)
        {
            if (sol) return h > 0 ? sapkalar[h - 1] : sonSol;
            if (sag) return h < sapkalar.childCount - 1 ? sapkalar[h + 1] : SagGiris();
            return asagi && birakVar ? isiBirak : null;
        }

        if (odakli == isiBirak)
        {
            if (yukari) return SeciliSapka();
            return sol ? sonSol : sag ? SagGiris() : null;
        }

        VisualElement icerik = isListesi.contentContainer;
        if (odakli != null && odakli.hierarchy.parent == icerik)
        {
            if (sol) return OrtaGiris() ?? sonSol;
            if (sag) return null;
            int adim = yukari ? -1 : 1;
            for (int s = icerik.IndexOf(odakli) + adim; s >= 0 && s < icerik.childCount; s += adim)
                if (icerik[s] is Button) return icerik[s];
            return null;
        }
        return devam;
    }

    VisualElement SeciliSapka()
    {
        if (sapkaBolumu.ClassListContains("gizli")) return null;
        foreach (VisualElement d in sapkalar.Children())
            if (d.ClassListContains("secili")) return d;
        return sapkalar.childCount > 0 ? sapkalar[0] : null;
    }

    VisualElement OrtaGiris() => SeciliSapka() ?? (isiBirak.ClassListContains("gizli") ? null : isiBirak);

    VisualElement SagGiris() => seciliSatir ?? ilkSatir;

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
                    foreach (TusSimgesi tus in Tuslar.Simgeler(ad, yazilanGamepad, 42f)) tuslar.Add(tus);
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

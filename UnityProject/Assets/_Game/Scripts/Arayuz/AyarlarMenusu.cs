using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

// Duraklatma ve ayarlar ekranı (KARARLAR "Arayüz"; düzeni Safa, Oturum 51). Oyun arkada görünür, üç bölme vardır:
//   sol: sayfanın seçenekleri. Settings ve How to Play yeni pencere açmaz, yalnızca bu listeyi değiştirir; en altta Back durur.
//   orta: solda ya da sağda üzerinde durulan şeyin içeriği (görev özeti, ayarlar, konu).
//   sağ: görev listesi; ayarlarda seçili ayarın açıklaması.
// "Üzerinde durmak" odaktır: kol ve oklarla gezilir, fare üstüne gelince odağı alır; içerik için tıklamak gerekmez.
// Bu dosya açma-kapama, sayfalar, gezinme ve How to Play'dir. Görev listesi AyarlarMenusu.Gorev.cs, ayarlar AyarlarMenusu.Ayar.cs, çözünürlük ve onayı AyarlarMenusu.Ekran.cs.
// Görünüm AyarlarMenusu.uxml ve .uss dosyalarındadır; stil yalnızca USS sınıflarıyla verilir.
[RequireComponent(typeof(UIDocument))]
public partial class AyarlarMenusu : MonoBehaviour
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
    VisualElement kok, sag, solAna, solAyarlar, solNasil, ortaAna, ortaAyarlar, ortaNasil, sagAna, sagAyarlar;
    Label solBaslik;
    Button devam, nasilDugme, ayarlarDugme, anaMenuDugme, cikis, ayarGeri, nasilGeri;
    TusluYazi altIpucu;
    Tuslar.KolTuru yazilanKol;
    bool yazilanGamepad;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => Acik = false;

    void OnEnable()
    {
        Acik = false;
        kok = GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("kok");
        if (kok == null)
        {
            Debug.LogError("AyarlarMenusu: UXML içinde 'kok' bulunamadı (UIDocument'a AyarlarMenusu.uxml atanmış mı?).", this);
            return;
        }

        SesCalar.MenuyeBagla(kok);
        sag = kok.Q<VisualElement>("sag");
        solAna = kok.Q<VisualElement>("solAna");
        solAyarlar = kok.Q<VisualElement>("solAyarlar");
        solNasil = kok.Q<VisualElement>("solNasil");
        ortaAna = kok.Q<VisualElement>("ortaAna");
        ortaAyarlar = kok.Q<VisualElement>("ortaAyarlar");
        ortaNasil = kok.Q<VisualElement>("ortaNasil");
        sagAna = kok.Q<VisualElement>("sagAna");
        sagAyarlar = kok.Q<VisualElement>("sagAyarlar");
        solBaslik = kok.Q<Label>("solBaslik");

        kok.Q<VisualElement>("altIpucu").Add(altIpucu = new TusluYazi());
        devam = SolDugme("devam", "menu.devam", Kapat);
        nasilDugme = SolDugme("nasil", "menu.nasil", () => SayfaGit(Sayfa.Nasil, true));
        ayarlarDugme = SolDugme("ayarlar", "menu.ayarlar", () => SayfaGit(Sayfa.Ayarlar, true));
        anaMenuDugme = SolDugme("anaMenu", "menu.anaMenu", AnaMenuyeDon);
        cikis = SolDugme("cikis", "menu.cikis", Cik);
        ayarGeri = SolDugme("ayarGeri", "menu.geri", Geri);
        nasilGeri = SolDugme("nasilGeri", "menu.geri", Geri);

        GorevBagla();
        AyarBagla();
        NasilKur();
        GezinmeyiKur();

        kok.AddToClassList("gizli");
        SayfaGit(Sayfa.Ana, false);
        Tuslar.Degisti += TusYazilariniYenile;
    }

    Button SolDugme(string ad, string metin, Action islem)
    {
        var d = kok.Q<Button>(ad);
        if (metin != null) d.text = Metinler.Al(metin);
        Tikla(d, islem);
        UzerineGelince(d);
        return d;
    }

    void OnDisable()
    {
        Tuslar.Degisti -= TusYazilariniYenile;
        FpsKaydiniBitir();

        // Menü açıkken nesne yok olursa oyun donmuş kalmasın
        if (Acik)
        {
            Acik = false;
            PencereGeri();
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
        OnayGuncelle();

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
        if (DinlemeEngeli() || TestPaneli.Acik || GorevKartlari.Acik || HaritaEkrani.Mesgul || HataBildirimi.Mesgul || IcMekanGecisi.Mesgul) return;

        if (!Acik)
        {
            if ((esc || start) && !AnaMenu.Acik && !CizgiRoman.Acik) Ac(Sayfa.Ana);
            return;
        }

        // Kol ya da kullanılan cihaz değişince tuş simgeleri yenilenir
        if (yazilanKol != Tuslar.Kol || yazilanGamepad != LeylekGiris.GamepadKullaniliyor) SimgeleriYenile();

        if (sayfa == Sayfa.Ayarlar) KaydiriciyiKolla(gamepad, klavye);
        else if (sayfa == Sayfa.Ana) TakipKisayolu(gamepad, klavye);

        DikeyTekrar(gamepad, klavye);
        if (start && !PencereAcik) Kapat();
        else if (start || esc || geriTusu) Geri();
        if (Acik) IpucuYaz();
    }

    void SimgeleriYenile()
    {
        yazilanKol = Tuslar.Kol;
        yazilanGamepad = LeylekGiris.GamepadKullaniliyor;
        yazilanIpucu = null;
        TusYazilariniYenile();
        KonuGoster(konu);
        TakipYenile();
    }

    // İlk açılış takılmasın diye sayfalar ekranın dışında bir kez çizilir (AcilisIsitmasi); görev listesi kayıt seçilince
    public System.Collections.IEnumerator Isit(bool gorevler)
    {
        if (kok == null || Acik) yield break;
        AcilisIsitmasi.DisariAl(kok, true);
        kok.RemoveFromClassList("gizli");
        if (gorevler) GorevleriYenile();
        else SimgeleriYenile();
        yield return null;
        yield return null;
        if (!gorevler)
        {
            if (!Acik) SayfaGit(Sayfa.Ayarlar, false);
            for (int i = 0; i < sekmeSayfalari.Length && !Acik; i++) { SekmeGoster((Sekme)i); yield return null; }
            if (!Acik) SayfaGit(Sayfa.Nasil, false);
            for (int i = 0; i < konuDugmeleri.Length && !Acik; i++) { KonuGoster(i); yield return null; }
        }
        AcilisIsitmasi.DisariAl(kok, false);
        if (Acik) yield break;      // oyuncu bu arada açtı: sayfası artık onundur
        SayfaGit(Sayfa.Ana, false);
        kok.AddToClassList("gizli");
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
        SesCalar.MenuSesi(ilk == Sayfa.Ana ? SesAdi.MenuAcilis : SesAdi.MenuOnay);
        anaMenuden = ilk != Sayfa.Ana;
        kok.EnableInClassList("menuden", anaMenuden);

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

        OyunAyarlari.EkraniOku();
        AyarlariYenile();
        SimgeleriYenile();
        sayfa = Sayfa.Ana;
        SayfaGit(ilk, true);
        kok.RemoveFromClassList("gizli");
    }

    // B ve Esc: önce kamera önizlemesinden, sonra ortadaki ayardan sol listeye, sonra duraklatma sayfasına, en son oyuna döner
    void Geri()
    {
        // Menüyü kapatan basışın sesini Kapat verir
        bool kapanir = !PencereAcik && onizlenen == null && !(sayfa == Sayfa.Ayarlar && Odakli is VisualElement v && ortaAyarlar.Contains(v)) && (sayfa == Sayfa.Ana || anaMenuden);
        if (!kapanir) SesCalar.MenuSesi(SesAdi.MenuGeri);
        if (PencereAcik) PencereGeri();
        else if (onizlenen != null) OnizlemeBitir();
        else if (sayfa == Sayfa.Ayarlar && Odakli is VisualElement o && ortaAyarlar.Contains(o)) sekmeDugmeleri[(int)sekme].Focus();
        else if (sayfa != Sayfa.Ana && !anaMenuden) SayfaGit(Sayfa.Ana, true);
        else Kapat();
    }

    void Kapat()
    {
        if (!Acik) return;
        Acik = false;
        if (anaMenuden) SesCalar.MenuSesi(SesAdi.MenuGeri);
        else SesCalar.MenuSesi(SesAdi.MenuAcilis, 0.93f);      // duraklatma menüsü kapanıyor
        PencereGeri();
        OnizlemeBitir();
        FpsKaydiniBitir();
        OyunAyarlari.Kaydet();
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

    public static void Cik()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Sayfalar
    void SayfaGit(Sayfa yeni, bool odakla)
    {
        Sayfa eski = sayfa;
        sayfa = yeni;
        bool ana = yeni == Sayfa.Ana, ayar = yeni == Sayfa.Ayarlar, nasil = yeni == Sayfa.Nasil;
        Goster(solAna, ana);
        Goster(ortaAna, ana);
        Goster(sagAna, ana);
        Goster(solAyarlar, ayar);
        Goster(ortaAyarlar, ayar);
        Goster(sagAyarlar, ayar);
        Goster(solNasil, nasil);
        Goster(ortaNasil, nasil);
        Goster(sag, !nasil);
        solBaslik.text = Metinler.Al(ana ? "menu.baslik" : ayar ? "menu.ayarlar" : "menu.nasil");
        if (ana && Acik) GorevleriYenile();
        if (ayar) SekmeGoster(Sekme.Goruntu);
        if (nasil) KonuGoster(0);

        if (!odakla) return;
        Button hedef = ana ? eski == Sayfa.Ayarlar ? ayarlarDugme : eski == Sayfa.Nasil ? nasilDugme : devam
            : ayar ? sekmeDugmeleri[0] : konuDugmeleri[0];
        kok.schedule.Execute(() => { if (sayfa == yeni) hedef.Focus(); });
    }

    // Öğeler
    static void Goster(VisualElement oge, bool goster) => oge.EnableInClassList("gizli", !goster);

    // Öğe ya da üstlerinden biri gizliyse false
    static bool Gorunur(VisualElement oge)
    {
        for (; oge != null; oge = oge.hierarchy.parent)
            if (oge.ClassListContains("gizli")) return false;
        return true;
    }

    static bool Odaklanir(VisualElement oge) => oge.enabledInHierarchy && Gorunur(oge);
    static void Secili(VisualElement oge, bool secili) => oge.EnableInClassList("secili", secili);

    static T Ekle<T>(VisualElement ust, T oge, string sinif) where T : VisualElement
    {
        oge.AddToClassList(sinif);
        ust.Add(oge);
        return oge;
    }

    VisualElement Odakli => kok.focusController?.focusedElement as VisualElement;

    // Dinleme sırasında ve hemen sonrasında basışlar yok sayılır
    void Tikla(Button dugme, Action islem)
    {
        dugme.clicked += () =>
        {
            if (!Acik || DinlemeEngeli()) return;
            islem();
        };
    }

    // Fare gerçekten hareket ederek üstüne gelince odağı alır; duran farenin altına kayan öğe odağı çalmaz
    void UzerineGelince(VisualElement oge) => oge.RegisterCallback<PointerMoveEvent>(_ =>
    {
        if (Acik && onizlenen == null && !DinlemeEngeli() && Odakli != oge) oge.Focus();
    });

    // Gezinme (kol ve oklar)
    void GezinmeyiKur()
    {
        // Dinlerken gezinme ve onaylama olayları durdurulur; iptali Update yönetir (çift işlem olmasın)
        kok.RegisterCallback<NavigationCancelEvent>(e => e.StopPropagation(), TrickleDown.TrickleDown);
        kok.RegisterCallback<NavigationSubmitEvent>(e => { if (DinlemeEngeli()) e.StopPropagation(); }, TrickleDown.TrickleDown);
        kok.RegisterCallback<NavigationMoveEvent>(Gezinme, TrickleDown.TrickleDown);
    }

    void Gezinme(NavigationMoveEvent e)
    {
        if (!Acik) return;
        if (DinlemeEngeli()) { e.StopPropagation(); return; }
        var yon = e.direction;
        if (yon != NavigationMoveEvent.Direction.Left && yon != NavigationMoveEvent.Direction.Right
            && yon != NavigationMoveEvent.Direction.Up && yon != NavigationMoveEvent.Direction.Down) return;

        e.StopPropagation();
        kok.focusController.IgnoreEvent(e);
        // Basılı tutulan yukarı-aşağıyı DikeyTekrar yürütür; arayüzün kendi yavaş tekrarı araya girmesin
        if (dikeyGecen >= tekrarIlk && (yon == NavigationMoveEvent.Direction.Up || yon == NavigationMoveEvent.Direction.Down)) return;
        KomsuyaGit(yon);
    }

    void KomsuyaGit(NavigationMoveEvent.Direction yon)
    {
        if (onizlenen != null) return;      // yalnızca kaydırıcı çalışır
        VisualElement hedef = PencereAcik ? PencereKomsu(Odakli, yon) : sayfa == Sayfa.Ana ? AnaKomsu(Odakli, yon) : sayfa == Sayfa.Ayarlar ? AyarKomsu(Odakli, yon) : SolKomsu(nasilListesi, Odakli, yon) ?? (Odakli == null ? konuDugmeleri[konu] : null);
        hedef?.Focus();
    }

    // Yukarı-aşağı basılı tutulunca bütün listelerde hızlı gezilir ve giderek hızlanır (Safa, Oturum 51). İlk basış NavigationMoveEvent'tir
    const float tekrarIlk = 0.32f, tekrarYavas = 0.1f, tekrarHizli = 0.045f, tekrarHizlanma = 1.2f;
    int dikeyYon;
    float dikeyGecen, dikeySonraki;

    void DikeyTekrar(Gamepad gamepad, Keyboard klavye)
    {
        int yon = 0;
        if (gamepad != null)
        {
            Vector2 l = gamepad.leftStick.ReadValue();
            if (Mathf.Abs(l.y) > 0.5f && Mathf.Abs(l.y) > Mathf.Abs(l.x)) yon = l.y > 0f ? -1 : 1;
            yon += (gamepad.dpad.down.isPressed ? 1 : 0) - (gamepad.dpad.up.isPressed ? 1 : 0);
        }
        if (klavye != null) yon += (klavye.downArrowKey.isPressed ? 1 : 0) - (klavye.upArrowKey.isPressed ? 1 : 0);
        yon = Math.Sign(yon);
        if (yon == 0 || yon != dikeyYon)
        {
            dikeyYon = yon;
            dikeyGecen = 0f;
            dikeySonraki = tekrarIlk;
            return;
        }
        dikeyGecen += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        if (dikeyGecen < dikeySonraki) return;
        dikeySonraki = dikeyGecen + Mathf.Lerp(tekrarYavas, tekrarHizli, (dikeyGecen - tekrarIlk) / tekrarHizlanma);
        KomsuyaGit(yon < 0 ? NavigationMoveEvent.Direction.Up : NavigationMoveEvent.Direction.Down);
    }

    // Sol listede bir üstteki ya da alttaki görünen düğme
    static VisualElement SolKomsu(IReadOnlyList<VisualElement> liste, VisualElement odakli, NavigationMoveEvent.Direction yon)
    {
        int i = -1;
        for (int s = 0; s < liste.Count; s++) if (liste[s] == odakli) i = s;
        int adim = yon == NavigationMoveEvent.Direction.Up ? -1 : yon == NavigationMoveEvent.Direction.Down ? 1 : 0;
        if (i < 0 || adim == 0) return null;
        for (int s = i + adim; s >= 0 && s < liste.Count; s += adim)
            if (Odaklanir(liste[s])) return liste[s];
        return null;
    }

    // Alttaki tuş ipucu: o an ne yapılabildiğini söyler
    string yazilanIpucu;
    void IpucuYaz()
    {
        bool kol = LeylekGiris.GamepadKullaniliyor;
        VisualElement o = Odakli;
        string ne = PencereAcik ? "geri" : onizlenen != null ? "onizleme"
            : sayfa == Sayfa.Ana ? o != null && o.ClassListContains("grup") ? "grup" : TakipEdilebilir && o != null && o.ClassListContains("is-satiri") ? "is" : "ana"
            : sayfa == Sayfa.Ayarlar && o != null && ortaAyarlar.Contains(o) ? OdakliKaydirici() != null ? "kaydirici" : "ayar" : "geri";
        string anahtar = "menu.ipucu." + ne + (kol ? ".kol" : ".klavye");
        if (anahtar == yazilanIpucu) return;
        yazilanIpucu = anahtar;
        altIpucu.Yaz("");
        altIpucu.Yaz(Metinler.Al(anahtar), ipucuTusBoyu, kol);
    }

    // How to Play: solda konular, ortada üzerinde durulan konunun satırları (metin tablosundan). Tuşlar kullanılan cihaza göre simgeyle yazılır
    Button[] konuDugmeleri;
    readonly List<VisualElement> nasilListesi = new List<VisualElement>();
    ScrollView nasilIcerik;
    int konu;

    void NasilKur()
    {
        var konular = kok.Q<ScrollView>("nasilKonular");
        nasilIcerik = kok.Q<ScrollView>("nasilIcerik");
        int.TryParse(Metinler.Al("nasil.sayi"), out int sayi);
        konuDugmeleri = new Button[sayi];
        nasilListesi.Clear();
        for (int i = 0; i < sayi; i++)
        {
            int sira = i;
            var dugme = new Button { text = Metinler.Al($"nasil.{i}.baslik") };
            dugme.AddToClassList("oge");
            dugme.RegisterCallback<FocusInEvent>(_ => { KonuGoster(sira); konular.ScrollTo(dugme); });
            UzerineGelince(dugme);
            konular.Add(dugme);
            konuDugmeleri[i] = dugme;
            nasilListesi.Add(dugme);
        }
        nasilListesi.Add(nasilGeri);
        KonuGoster(0);
    }

    void KonuGoster(int sira)
    {
        konu = sira;
        for (int i = 0; i < konuDugmeleri.Length; i++) konuDugmeleri[i].EnableInClassList("acik-sekme", i == sira);

        nasilIcerik.Clear();
        nasilIcerik.scrollOffset = Vector2.zero;
        Ekle(nasilIcerik.contentContainer, new Label(Metinler.Al($"nasil.{sira}.baslik")), "nasil-baslik");
        string metin = Metinler.Al($"nasil.{sira}.satirlar");
        bool tuslu = metin.IndexOf('|') >= 0;      // tuşlu konuda tuşsuz satır da yazı sütununda durur
        foreach (string satir in metin.Split('\n'))
        {
            int ayrac = satir.IndexOf('|');
            VisualElement oge = Ekle(nasilIcerik.contentContainer, new VisualElement(), "nasil-satir");
            if (tuslu)
            {
                VisualElement tuslar = Ekle(oge, new VisualElement(), "nasil-tuslar");
                if (ayrac > 0) foreach (string ad in satir.Substring(0, ayrac).Split(new[] { '{', '}' }, StringSplitOptions.RemoveEmptyEntries))
                    foreach (TusSimgesi tus in Tuslar.Simgeler(ad, LeylekGiris.GamepadKullaniliyor, nasilTusBoyu)) tuslar.Add(tus);
            }
            Ekle(oge, new Label(satir.Substring(ayrac + 1)), "nasil-yazi");
        }
    }
}

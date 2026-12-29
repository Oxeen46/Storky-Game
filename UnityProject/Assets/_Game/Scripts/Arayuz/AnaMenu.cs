using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

// Ana menü (Safa, Oturum 41): oyun bununla açılır; sağ altta gamepad simgesi durur (Oturum 42). Arkasında oyundan alınmış bir görüntü durur.
// Bölgeler bu sırada arkada yüklenir; dünya çizilmez. Play'e basılınca yükleme beklenir ve ekran solarak oyuna geçilir.
// Duraklatma menüsünden de açılır (Ac); oyun kapanmaz.
// Play 4 kayıt yuvasını gösterir (Safa, Oturum 46): dolu yuva son checkpoint'ten, oynanan yuva leyleğin bıraktığı yerden sürer; boş
// yuva yeni oyundur; onun açılışını GorevYonetici oynatır ve menü siyaha solar. Yuva ayrı bir tuşla silinir; yalnızca silme onay ister.
[RequireComponent(typeof(UIDocument))]
public class AnaMenu : MonoBehaviour
{
    enum Asama { Menu, Bekleme, Solma }
    enum Ekran { Menu, Yuvalar, Silme }
    enum Baslangic { Surdur, Kayit, Yeni }

    // Bağlantılar
    [SerializeField] AyarlarMenusu ayarlar;
    [SerializeField] BolgeYukleyici yukleyici;
    [Tooltip("Oyundan alınan arka plan görüntüsü.")]
    [SerializeField] Texture2D arkaPlan;

    // Ayarlar
    [Tooltip("Dünya yeniden çizilmeye başladıktan sonra beklenen kare; ilk takılma menünün arkasında kalır.")]
    [SerializeField, Min(1)] int isinmaKaresi = 20;
    [SerializeField, Min(0.01f)] float cikisSolmasi = 0.8f;
    [SerializeField, Min(8f)] float ipucuTusBoyu = 32f;

    // Durum
    public static bool Acik { get; private set; }

    Asama asama;
    int cizilenKare;
    float solma;
    bool odakBekliyor;
    bool ayarlarAcikti, sayfalarIsindi;
    Ekran ekran;
    Baslangic baslangic;
    int secilenYuva;
    int ekranKaresi;        // ekran bu karede değişti: aynı basış yeni ekranda da sayılmasın
    LeylekGiris giris;
    Camera kamera;
    int kameraMaskesi;

    // Arayüz öğeleri
    VisualElement kok, icerik, gaga, gamepad, yuvaSayfasi, silmeSorusu;
    Button oyna, tutulan, silmeVazgec;      // tutulan: gaganın tuttuğu seçenek
    Label yukleniyor, silmeYazi;
    TusluYazi yuvaBilgi;
    Tuslar.KolTuru yuvaKolu;     // yuva ipucunun çizildiği kol
    readonly Button[] yuvaDugmeleri = new Button[OyunKaydi.YuvaSayisi], silDugmeleri = new Button[OyunKaydi.YuvaSayisi];
    readonly Label[] yerYazilari = new Label[OyunKaydi.YuvaSayisi], ayrintiYazilari = new Label[OyunKaydi.YuvaSayisi];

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
        SesCalar.MenuyeBagla(kok);
        icerik = kok.Q<VisualElement>("icerik");
        gamepad = kok.Q<VisualElement>("gamepad");
        yukleniyor = kok.Q<Label>("yukleniyor");
        oyna = kok.Q<Button>("oyna");
        if (arkaPlan != null) kok.style.backgroundImage = new StyleBackground(arkaPlan);
        kok.Q<VisualElement>("gamepadSimge").generateVisualContent += KolCiz;

        kok.Q<Label>("gamepadYazi").text = Metinler.Al("anaMenu.gamepad");
        yukleniyor.text = Metinler.Al("anaMenu.yukleniyor");
        gaga = kok.Q<VisualElement>("gaga");
        Secenek(oyna, "anaMenu.oyna", () => EkranaGec(Ekran.Yuvalar));
        Secenek(kok.Q<Button>("nasil"), "menu.nasil", () => ayarlar.NasilAc());
        Secenek(kok.Q<Button>("ayarlar"), "menu.ayarlar", () => ayarlar.AyarlarAc());
        Secenek(kok.Q<Button>("cikis"), "menu.cikis", AyarlarMenusu.Cik);
        YuvalariKur();
        return true;
    }

    // Menü seçeneği: yazı ve arkasında yazı biçimli yumuşak gölge. Odak alınca ya da fareyle üstüne gelince gaga onu tutar
    void Secenek(Button dugme, string metin, Action islem)
    {
        foreach (string sinif in new[] { "ana-secenek-golge", "" })
        {
            var yazi = new Label(Metinler.Al(metin)) { pickingMode = PickingMode.Ignore };
            yazi.AddToClassList("ana-secenek-yazi");
            if (sinif != "") yazi.AddToClassList(sinif);
            dugme.Add(yazi);
        }
        dugme.RegisterCallback<FocusInEvent>(_ => Tut(dugme));
        dugme.RegisterCallback<PointerEnterEvent>(_ => dugme.Focus());
        dugme.RegisterCallback<GeometryChangedEvent>(_ => { if (tutulan == dugme) GagayiKoy(); });
        Bagla(dugme, null, Ekran.Menu, islem);
    }

    void Tut(Button dugme)
    {
        if (tutulan == dugme) return;
        tutulan?.RemoveFromClassList("tutulan");
        tutulan = dugme;
        dugme.AddToClassList("tutulan");
        GagayiKoy();
        gaga.AddToClassList("gaga-acik");
        gaga.schedule.Execute(() => gaga.RemoveFromClassList("gaga-acik")).StartingIn(110);
    }

    void GagayiKoy()
    {
        Rect r = tutulan.layout;
        if (float.IsNaN(r.height) || r.height <= 0f) return;
        gaga.style.translate = new Translate(0f, r.center.y - gaga.layout.height * 0.5f);
    }

    // Sağ alttaki oyun kolu çizimi: 150 x 100 birimlik alana göre yazılır, öğeye sığdırılır.
    // Gövde dış çizgisi: ilk nokta, sonra her eğri için iki denetim noktası ve uç. Eğriler noktayla çizilir
    static readonly Vector2[] kolGovdesi =
    {
        new Vector2(45, 18),
        new Vector2(62, 14), new Vector2(88, 14), new Vector2(105, 18),
        new Vector2(124, 18), new Vector2(132, 26), new Vector2(136, 40),
        new Vector2(141, 56), new Vector2(146, 70), new Vector2(144, 82),
        new Vector2(143, 96), new Vector2(130, 99), new Vector2(123, 90),
        new Vector2(116, 82), new Vector2(112, 70), new Vector2(100, 69),
        new Vector2(88, 68), new Vector2(62, 68), new Vector2(50, 69),
        new Vector2(38, 70), new Vector2(34, 82), new Vector2(27, 90),
        new Vector2(20, 99), new Vector2(7, 96), new Vector2(6, 82),
        new Vector2(4, 70), new Vector2(9, 56), new Vector2(14, 40),
        new Vector2(18, 26), new Vector2(26, 18), new Vector2(45, 18),
    };

    static void KolCiz(MeshGenerationContext baglam)
    {
        Rect alan = baglam.visualElement.contentRect;
        float k = Mathf.Min(alan.width / 150f, alan.height / 100f);
        if (float.IsNaN(k) || k <= 0f) return;
        Vector2 kose = alan.position + new Vector2(alan.width - 150f * k, alan.height - 100f * k) / 2f;
        Color koyu = new Color32(18, 21, 33, 255), krem = new Color32(255, 247, 230, 255), gri = new Color32(62, 68, 92, 255);
        Color altin = new Color32(255, 196, 40, 255), kirmizi = new Color32(226, 62, 52, 255);
        Painter2D c = baglam.painter2D;
        c.lineJoin = LineJoin.Round;
        c.lineCap = LineCap.Round;

        Vector2 N(float x, float y) => kose + new Vector2(x, y) * k;
        void Daire(float x, float y, float r, Color renk)
        {
            const int adim = 24;
            c.fillColor = renk;
            c.BeginPath();
            for (int i = 0; i < adim; i++)
            {
                float a = i * Mathf.PI * 2f / adim;
                Vector2 p = N(x + Mathf.Cos(a) * r, y + Mathf.Sin(a) * r);
                if (i == 0) c.MoveTo(p); else c.LineTo(p);
            }
            c.ClosePath();
            c.Fill();
        }
        // Uçları yuvarlak kalın çizgi: omuz tuşu, yön tuşu kolu, küçük tuş
        void Cubuk(Color renk, float kalin, float x1, float y1, float x2, float y2)
        {
            c.strokeColor = renk;
            c.lineWidth = kalin * k;
            c.BeginPath();
            c.MoveTo(N(x1, y1));
            c.LineTo(N(x2, y2));
            c.Stroke();
        }
        void Govde(float kayma)
        {
            const int adim = 10;
            Vector2 bas = kolGovdesi[0];
            c.BeginPath();
            c.MoveTo(N(bas.x, bas.y + kayma));
            for (int i = 1; i + 2 < kolGovdesi.Length; i += 3)
            {
                Vector2 a = kolGovdesi[i], b = kolGovdesi[i + 1], uc = kolGovdesi[i + 2];
                int son = i + 3 < kolGovdesi.Length ? adim : adim - 1;      // son nokta başlangıçla aynıdır
                for (int j = 1; j <= son; j++)
                {
                    float t = j / (float)adim, u = 1f - t;
                    Vector2 p = u * u * u * bas + 3f * u * u * t * a + 3f * u * t * t * b + t * t * t * uc;
                    c.LineTo(N(p.x, p.y + kayma));
                }
                bas = uc;
            }
            c.ClosePath();
        }

        // Omuz tuşları gövdenin arkasında
        Cubuk(koyu, 15f, 31, 19, 48, 13);
        Cubuk(koyu, 15f, 102, 13, 119, 19);
        Cubuk(altin, 8f, 31, 19, 48, 13);
        Cubuk(altin, 8f, 102, 13, 119, 19);

        // Gölge, gövde, dış çizgi
        c.fillColor = koyu;
        Govde(4f);
        c.Fill();
        c.fillColor = krem;
        Govde(0f);
        c.Fill();
        c.strokeColor = koyu;
        c.lineWidth = 4f * k;
        Govde(0f);
        c.Stroke();

        // Çubuklar: solda yukarıda, sağda aşağıda
        Daire(37, 40, 11f, koyu);
        Daire(37, 40, 7f, gri);
        Daire(94, 55, 10f, koyu);
        Daire(94, 55, 6f, gri);

        // Yön tuşları
        Cubuk(koyu, 6.5f, 49, 55, 63, 55);
        Cubuk(koyu, 6.5f, 56, 48, 56, 62);

        // Dört ön tuş
        foreach (var (x, y, renk) in new[] { (113f, 30f, altin), (122f, 39f, kirmizi), (113f, 48f, altin), (104f, 39f, kirmizi) })
        {
            Daire(x, y, 5.6f, koyu);
            Daire(x, y, 3.6f, renk);
        }

        // Ortadaki iki küçük tuş
        Cubuk(koyu, 4.5f, 64, 36, 69, 36);
        Cubuk(koyu, 4.5f, 81, 36, 86, 36);
    }

    void YuvalariKur()
    {
        yuvaSayfasi = kok.Q<VisualElement>("yuvaSayfasi");
        silmeSorusu = kok.Q<VisualElement>("silmeSorusu");
        yuvaBilgi = new TusluYazi();
        kok.Q<VisualElement>("yuvaBilgi").Add(yuvaBilgi);
        silmeYazi = kok.Q<Label>("silmeYazi");
        silmeVazgec = kok.Q<Button>("silmeVazgec");
        kok.Q<Label>("yuvaBaslik").text = Metinler.Al("yuva.baslik");
        kok.Q<Label>("silmeBaslik").text = Metinler.Al("yuva.silBaslik");
        Bagla(kok.Q<Button>("yuvaGeri"), "menu.geri", Ekran.Yuvalar, () => EkranaGec(Ekran.Menu));
        Bagla(silmeVazgec, "yuva.vazgec", Ekran.Silme, () => EkranaGec(Ekran.Yuvalar));
        Bagla(kok.Q<Button>("silmeOnay"), "yuva.sil", Ekran.Silme, Sil);

        VisualElement liste = kok.Q<VisualElement>("yuvalar");
        for (int i = 0; i < OyunKaydi.YuvaSayisi; i++)
        {
            int yuva = i;
            VisualElement satir = Ekle(liste, new VisualElement(), "ana-yuva-satir");
            Button dugme = yuvaDugmeleri[i] = Ekle(satir, new Button(), "ana-yuva");
            Ekle(dugme, new Label((i + 1).ToString()) { pickingMode = PickingMode.Ignore }, "ana-yuva-no");
            VisualElement yazilar = Ekle(dugme, new VisualElement { pickingMode = PickingMode.Ignore }, "ana-yuva-yazilar");
            yerYazilari[i] = Ekle(yazilar, new Label { pickingMode = PickingMode.Ignore }, "ana-yuva-yer");
            ayrintiYazilari[i] = Ekle(yazilar, new Label { pickingMode = PickingMode.Ignore }, "ana-yuva-ayrinti");
            Bagla(dugme, null, Ekran.Yuvalar, () => YuvaBaslat(yuva));
            // Fare için; gamepad ve klavyede ayrı tuş var
            silDugmeleri[i] = Ekle(satir, new Button { focusable = false }, "ana-yuva-sil");
            Bagla(silDugmeleri[i], "yuva.sil", Ekran.Yuvalar, () => SilmeyiSor(yuva));
        }
    }

    static T Ekle<T>(VisualElement ust, T oge, string sinif) where T : VisualElement
    {
        oge.AddToClassList(sinif);
        ust.Add(oge);
        return oge;
    }

    void OnEnable()
    {
        if (kok == null && !Kur())
        {
            enabled = false;
            return;
        }
        AcilisIsitmasi.Basla(this, kok.parent, ayarlar);
        OyunKaydi.Yaz();
        ekran = Ekran.Menu;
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
    void Bagla(Button dugme, string metin, Ekran yeri, Action islem)
    {
        if (metin != null) dugme.text = Metinler.Al(metin);
        dugme.clicked += () =>
        {
            if (Acik && asama == Asama.Menu && ekran == yeri && !AyarlarMenusu.Acik && Time.frameCount != ekranKaresi) islem();
        };
    }

    void IcerigiGoster(bool goster)
    {
        icerik.EnableInClassList("gizli", !goster || ekran != Ekran.Menu);
        yuvaSayfasi.EnableInClassList("gizli", !goster || ekran == Ekran.Menu);
        silmeSorusu.EnableInClassList("gizli", !goster || ekran != Ekran.Silme);
        gamepad.EnableInClassList("gizli", !goster);
        // Soru açıkken arkadaki yuvalar gezintiye girmez
        yuvaSayfasi.SetEnabled(ekran != Ekran.Silme);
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
            (ekran == Ekran.Menu ? oyna : ekran == Ekran.Silme ? silmeVazgec : yuvaDugmeleri[secilenYuva]).Focus();
        }
        if (ekran != Ekran.Menu && !ayarlarAcik) YuvaTuslari();
    }

    // Kayıt yuvaları
    void EkranaGec(Ekran yeni)
    {
        if (yeni == Ekran.Yuvalar)
        {
            if (ekran == Ekran.Menu) secilenYuva = SonOynanan();
            YuvalariYaz();
        }
        ekran = yeni;
        ekranKaresi = Time.frameCount;
        IcerigiGoster(true);
        odakBekliyor = true;
    }

    static int SonOynanan()
    {
        if (OyunKaydi.Yuva >= 0) return OyunKaydi.Yuva;
        int son = 0;
        for (int i = 0; i < OyunKaydi.YuvaSayisi; i++)
            if (OyunKaydi.Dolu(i) && (!OyunKaydi.Dolu(son) || OyunKaydi.Tarih(i) > OyunKaydi.Tarih(son))) son = i;
        return son;
    }

    void YuvalariYaz()
    {
        for (int i = 0; i < OyunKaydi.YuvaSayisi; i++)
        {
            bool dolu = OyunKaydi.Dolu(i);
            yuvaDugmeleri[i].EnableInClassList("ana-yuva-bos", !dolu);
            silDugmeleri[i].style.visibility = dolu ? Visibility.Visible : Visibility.Hidden;
            yerYazilari[i].text = dolu ? YerAdi(i) : Metinler.Al("yuva.yeni");
            ayrintiYazilari[i].text = dolu ? Ayrinti(i) : "";
            ayrintiYazilari[i].EnableInClassList("gizli", !dolu);
        }
    }

    static string YerAdi(int yuva)
    {
        string ad = BolgeBulucu.DunyaBolgesi(OyunKaydi.Konum(yuva));
        return string.IsNullOrEmpty(ad) ? string.Format(Metinler.Al("yuva.yer"), yuva + 1) : ad;
    }

    static string Ayrinti(int yuva)
    {
        TimeSpan sure = OyunKaydi.Sure(yuva);
        string s = sure.TotalHours >= 1 ? string.Format(Metinler.Al("yuva.saat"), (int)sure.TotalHours, sure.Minutes) : string.Format(Metinler.Al("yuva.dakika"), sure.Minutes);
        DateTime t = OyunKaydi.Tarih(yuva);
        return t == DateTime.MinValue ? s : s + "   ·   " + t.ToString("d MMM yyyy, HH:mm", CultureInfo.InvariantCulture);
    }

    // Geri ve silme tuşları; onay (A, Enter) düğmenin kendisindedir
    void YuvaTuslari()
    {
        bool gamepadVar = LeylekGiris.GamepadKullaniliyor;
        if (yuvaKolu != Tuslar.Kol)
        {
            yuvaKolu = Tuslar.Kol;
            yuvaBilgi.Yaz("");     // kol türü değişti: simgeler yeniden çizilsin
        }
        yuvaBilgi.Yaz(Metinler.Al(gamepadVar ? "yuva.bilgiGamepad" : "yuva.bilgiKlavye"), ipucuTusBoyu, gamepadVar);
        for (int i = 0; i < yuvaDugmeleri.Length; i++)
            if (yuvaDugmeleri[i].focusController?.focusedElement == yuvaDugmeleri[i]) secilenYuva = i;
        if (Time.frameCount == ekranKaresi) return;

        var klavye = Keyboard.current;
        var pad = Gamepad.current;
        if (klavye != null && klavye.escapeKey.wasPressedThisFrame || pad != null && pad.buttonEast.wasPressedThisFrame)
        {
            SesCalar.MenuSesi(SesAdi.MenuGeri);
            EkranaGec(ekran == Ekran.Silme ? Ekran.Yuvalar : Ekran.Menu);
        }
        else if (ekran == Ekran.Yuvalar && (klavye != null && klavye.deleteKey.wasPressedThisFrame || pad != null && pad.buttonWest.wasPressedThisFrame))
            SilmeyiSor(secilenYuva);
    }

    void SilmeyiSor(int yuva)
    {
        if (!OyunKaydi.Dolu(yuva)) return;
        secilenYuva = yuva;
        silmeYazi.text = YerAdi(yuva) + "\n" + Ayrinti(yuva) + "\n" + Metinler.Al("yuva.silUyari");
        EkranaGec(Ekran.Silme);
    }

    void Sil()
    {
        OyunKaydi.Sil(secilenYuva);
        EkranaGec(Ekran.Yuvalar);
    }

    // Dolu yuva sürer, boş yuva yeni oyundur
    public void YuvaBaslat(int yuva)
    {
        if (!Acik || asama != Asama.Menu) return;
        baslangic = yuva == OyunKaydi.Yuva ? Baslangic.Surdur : OyunKaydi.Dolu(yuva) ? Baslangic.Kayit : Baslangic.Yeni;
        secilenYuva = yuva;
        asama = Asama.Bekleme;
        cizilenKare = 0;
        IcerigiGoster(false);
        yukleniyor.RemoveFromClassList("gizli");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void BeklemeGuncelle()
    {
        if (yukleyici != null && !yukleyici.Hazir || !GolgelendiriciIsitma.Bitti || !AcilisIsitmasi.Bitti) return;
        LeylegiKoy();
        KamerayiAc();
        if (cizilenKare == 0) SayfalariIsit();
        if (++cizilenKare < isinmaKaresi) return;
        GC.Collect();       // yüklemenin çöpü menünün arkasında toplanır
        asama = Asama.Solma;
        solma = 0f;
        yukleniyor.AddToClassList("gizli");
        if (!CizgiRoman.Acik) Time.timeScale = 1f;
    }

    // Görev listesi, harita ve çizgi roman kayda göre değişir; ilk açılışları yükleme yazısının arkasında hazırlanır
    void SayfalariIsit()
    {
        if (sayfalarIsindi) return;
        sayfalarIsindi = true;
        StartCoroutine(ayarlar.Isit(true));
        var harita = FindAnyObjectByType<HaritaEkrani>();
        if (harita != null) StartCoroutine(harita.Isit());
        var cizgiRoman = FindAnyObjectByType<CizgiRoman>();
        if (cizgiRoman != null) StartCoroutine(cizgiRoman.Isit());
    }

    // Bölgeler yüklendikten sonra bir kez: leylek kayıttaki ya da baştaki yerine konur
    void LeylegiKoy()
    {
        Baslangic nereden = baslangic;
        baslangic = Baslangic.Surdur;
        if (nereden != Baslangic.Surdur) OyunKaydi.Sec(secilenYuva);
        LeylekHareket leylek = giris != null ? giris.GetComponent<LeylekHareket>() : null;
        if (nereden == Baslangic.Surdur || leylek == null) return;
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        Physics.SyncTransforms();
        if (nereden == Baslangic.Kayit) leylek.KayittanBasla(OyunKaydi.Konum(secilenYuva), OyunKaydi.Yaw(secilenYuva));
        else leylek.BastanBasla();
        var leylekKamera = FindAnyObjectByType<LeylekKamera>();
        if (leylekKamera != null) leylekKamera.IsinlanmayaUy(leylek.Yaw);
        if (GorevYonetici.Aktif != null) GorevYonetici.Aktif.YuvaAcildi(nereden == Baslangic.Yeni);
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
        // Açılış başladıysa zamanı ve girdiyi o yönetir
        if (!CizgiRoman.Acik)
        {
            Time.timeScale = 1f;
            if (giris != null) giris.etkin = true;
        }
        kok.style.display = DisplayStyle.None;
        enabled = false;
    }
}

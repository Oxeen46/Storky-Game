using UnityEngine;

// Oyuncunun ayarları. Görüntü: VSync, FPS sınırı, ekran kipi ve çözünürlük (KARARLAR "Grafik ayarları", MODEL_STANDARDI bölüm 14).
// Ses, kontrol ve kamera ayarları aşağıdaki tablodadır (Ayar); ayarlar menüsü satırlarını oradan kurar, oyun Oran ve Acik ile okur.
// Oyun tek bir görüntü ayarıyla çalışır; gölge, MSAA, çizim ölçeği, SSAO ve sadeleşme Settings/URP dosyasında ve QualitySettings'tedir.
// Buradan yalnızca dosyada tutulamayanlar uygulanır: VSync ve FPS sınırı.
public static class OyunAyarlari
{
    // Sınırlar
    public const int EnAzFps = 30;
    public const int EnCokFps = 300;
    public const int Sinirsiz = 0;
    const int varsayilanFps = 120;

    // Kayıt anahtarları
    const string vsyncAnahtari = "Ayar_VSync";
    const string fpsAnahtari = "Ayar_FpsSiniri";

    const string fpsGosterAnahtari = "Ayar_FpsGoster";
    const string fpsAyrintiAnahtari = "Ayar_FpsAyrinti";

    // Seçili değerler
    public static bool VSync { get; private set; }
    public static int FpsSiniri { get; private set; }
    public static bool FpsGoster { get; private set; }
    public static bool FpsAyrinti { get; private set; }

    // FPS sayacı ayarı değişince duyurulur
    public static event System.Action FpsSayaciDegisti;

    // Tablodaki ayarlar. Değer tam sayı adımdır; oyuncuya görünen sayı = adım x carpan
    public enum Ayar { KameraUzakligi, GorusAcisi, HizGenislemesi, YatisKamerasi, KameraTitremesi, FareHizi, CubukHizi, KameraTersi, BurunTersi, Titresim, SesGenel, SesMuzik, SesEfekt, SesKonusma, MiniHarita, MiniHaritaDonusu }

    public readonly struct Tanim
    {
        public readonly int enAz, enCok, varsayilan;
        public readonly float carpan;
        public readonly string birim;
        public bool AcKapa => enCok - enAz == 1;
        public Tanim(int enAz, int enCok, int varsayilan, float carpan = 5f, string birim = "%")
        {
            this.enAz = enAz;
            this.enCok = enCok;
            this.varsayilan = varsayilan;
            this.carpan = carpan;
            this.birim = birim;
        }
    }

    // Sıra Ayar ile aynıdır
    static readonly Tanim[] tanimlar =
    {
        new Tanim(14, 30, 20), new Tanim(50, 80, 60, 1f, "°"), new Tanim(0, 20, 20), new Tanim(0, 18, 9, 2.5f, "°"), new Tanim(0, 1, 1),
        new Tanim(2, 60, 20), new Tanim(4, 40, 20), new Tanim(0, 1, 0), new Tanim(0, 1, 0), new Tanim(0, 1, 1),
        new Tanim(0, 20, 10), new Tanim(0, 20, 10), new Tanim(0, 20, 10), new Tanim(0, 20, 10),
        new Tanim(0, 1, 1), new Tanim(0, 1, 0),
    };
    static readonly int[] degerler = new int[tanimlar.Length];

    public static Tanim Bilgi(Ayar a) => tanimlar[(int)a];
    public static int Deger(Ayar a) => degerler[(int)a];
    public static bool Acik(Ayar a) => degerler[(int)a] == 1;
    // Görünen sayı ve varsayılana oranı
    public static float Sayi(Ayar a) => degerler[(int)a] * tanimlar[(int)a].carpan;
    // Ses ayarlarının kazancı: %50 olağan düzeydir, üstü yükseltme payıdır (Safa, Oturum 53)
    public static float Kazanc(Ayar a) => Sayi(a) / 50f;
    const float genelKisma = 0.8f;      // bütün oyun %20 kısık (Safa, Oturum 53)
    public static float Oran(Ayar a) => (float)degerler[(int)a] / tanimlar[(int)a].varsayilan;

    // Diske menü kapanırken yazılır (Kaydet); kaydırıcı sürüklenirken her adımda yazılmaz
    public static void Ver(Ayar a, int deger)
    {
        Tanim t = tanimlar[(int)a];
        degerler[(int)a] = Mathf.Clamp(deger, t.enAz, t.enCok);
        PlayerPrefs.SetInt("Ayar_" + a, degerler[(int)a]);
        if (a == Ayar.SesGenel) AudioListener.volume = Kazanc(a) * genelKisma;
    }

    public static void Varsayilan(Ayar a) => Ver(a, tanimlar[(int)a].varsayilan);
    public static void Kaydet() => PlayerPrefs.Save();

    // Ekran: kip ve çözünürlük (Safa, Oturum 51). Menü önce dener (EkranUygula), oyuncu onaylarsa kaydeder (EkranKaydet).
    public enum Ekran { Tam, Cercevesiz, Pencereli }

    public readonly struct EkranSecimi
    {
        public readonly Ekran kip;
        public readonly int en, boy;
        public EkranSecimi(Ekran kip, int en, int boy)
        {
            this.kip = kip;
            this.en = en;
            this.boy = boy;
        }
        public bool Ayni(EkranSecimi o) => kip == o.kip && en == o.en && boy == o.boy;
    }

    const string ekranAnahtari = "Ayar_Ekran";      // "kip,en,boy"
    public static EkranSecimi EkranSimdi { get; private set; }
    public static Vector2Int EkranBoyu => new Vector2Int(Display.main.systemWidth, Display.main.systemHeight);
    public static EkranSecimi EkranVarsayilani => new EkranSecimi(Ekran.Cercevesiz, EkranBoyu.x, EkranBoyu.y);

    // Sunulan çözünürlükler: en-boy oranına göre gruplu; ekrana sığmayan gösterilmez, ekranın bildirdikleri de eklenir
    static readonly (string ad, float oran)[] oranlar = { ("16:9", 16f / 9f), ("16:10", 1.6f), ("21:9", 2.36f), ("32:9", 32f / 9f), ("3:2", 1.5f), ("4:3", 4f / 3f), ("5:4", 1.25f) };
    static readonly Vector2Int[] hazirlar =
    {
        new Vector2Int(3840, 2160), new Vector2Int(3200, 1800), new Vector2Int(2560, 1440), new Vector2Int(1920, 1080), new Vector2Int(1600, 900), new Vector2Int(1366, 768), new Vector2Int(1280, 720),
        new Vector2Int(3840, 2400), new Vector2Int(2880, 1800), new Vector2Int(2560, 1600), new Vector2Int(1920, 1200), new Vector2Int(1680, 1050), new Vector2Int(1440, 900), new Vector2Int(1280, 800),
        new Vector2Int(5120, 2160), new Vector2Int(3840, 1600), new Vector2Int(3440, 1440), new Vector2Int(2560, 1080), new Vector2Int(1920, 810), new Vector2Int(1680, 720),
        new Vector2Int(5120, 1440), new Vector2Int(3840, 1080), new Vector2Int(1920, 540),
        new Vector2Int(3000, 2000), new Vector2Int(2160, 1440), new Vector2Int(1620, 1080), new Vector2Int(1350, 900), new Vector2Int(1080, 720),
        new Vector2Int(1920, 1440), new Vector2Int(1600, 1200), new Vector2Int(1440, 1080), new Vector2Int(1280, 960), new Vector2Int(1024, 768),
        new Vector2Int(1280, 1024),
    };

    static int OranNo(int en, int boy)
    {
        float o = (float)en / Mathf.Max(boy, 1);
        int iyi = 0;
        for (int i = 1; i < oranlar.Length; i++) if (Mathf.Abs(oranlar[i].oran - o) < Mathf.Abs(oranlar[iyi].oran - o)) iyi = i;
        return iyi;
    }

    public static string OranAdi(int en, int boy) => oranlar[OranNo(en, boy)].ad;

    public static System.Collections.Generic.List<Vector2Int> Cozunurlukler()
    {
        Vector2Int sinir = EkranBoyu;
        var liste = new System.Collections.Generic.List<Vector2Int>();
        void Ekle(Vector2Int c) { if (c.y >= 540 && c.x >= 960 && !liste.Contains(c)) liste.Add(c); }
        foreach (Resolution r in Screen.resolutions)
        {
            sinir = Vector2Int.Max(sinir, new Vector2Int(r.width, r.height));
            Ekle(new Vector2Int(r.width, r.height));
        }
        Ekle(EkranBoyu);
        Ekle(new Vector2Int(EkranSimdi.en, EkranSimdi.boy));
        foreach (Vector2Int c in hazirlar) if (c.x <= sinir.x && c.y <= sinir.y) Ekle(c);
        // Ekranın kendi oranı en üstte, grupta büyükten küçüğe
        int kendi = OranNo(EkranBoyu.x, EkranBoyu.y);
        int Sira(Vector2Int c) { int n = OranNo(c.x, c.y); return n == kendi ? -1 : n; }
        liste.Sort((a, b) => Sira(a) != Sira(b) ? Sira(a).CompareTo(Sira(b)) : a.x != b.x ? b.x.CompareTo(a.x) : b.y.CompareTo(a.y));
        return liste;
    }

    // Pencereli kipin ilk boyu: ekranla aynı oranda, ekrandan küçük en büyük çözünürlük
    public static Vector2Int PencereBoyu()
    {
        Vector2Int e = EkranBoyu;
        foreach (Vector2Int c in Cozunurlukler())
            if (c.x <= e.x * 0.9f && c.y <= e.y * 0.9f && OranNo(c.x, c.y) == OranNo(e.x, e.y)) return c;
        return new Vector2Int(e.x * 3 / 4, e.y * 3 / 4);
    }

    // Editörde pencere değişmez, yalnızca menü çalışır
    public static void EkranUygula(EkranSecimi e)
    {
        EkranSimdi = e;
#if !UNITY_EDITOR
        Screen.SetResolution(e.en, e.boy, Kip(e));
#endif
    }

    // Ekranın bilmediği çözünürlük gerçek tam ekranda açılamaz: çerçevesiz pencerede, oranı bozulmadan büyütülür
    static FullScreenMode Kip(EkranSecimi e)
    {
        if (e.kip == Ekran.Pencereli) return FullScreenMode.Windowed;
        if (e.kip == Ekran.Tam)
            foreach (Resolution r in Screen.resolutions) if (r.width == e.en && r.height == e.boy) return FullScreenMode.ExclusiveFullScreen;
        return FullScreenMode.FullScreenWindow;
    }

    public static void EkranKaydet()
    {
        PlayerPrefs.SetString(ekranAnahtari, (int)EkranSimdi.kip + "," + EkranSimdi.en + "," + EkranSimdi.boy);
        PlayerPrefs.Save();
    }

    // Açılışta onaylanmış görüntü kurulur; onay beklerken kapanan oyun denenen görüntüyle açılmaz. Başka ekrana sığmıyorsa ekranın kendi boyu
    static void EkranAc()
    {
#if UNITY_EDITOR
        EkranSimdi = EkranVarsayilani;
#else
        EkranSimdi = new EkranSecimi(Screen.fullScreenMode == FullScreenMode.Windowed ? Ekran.Pencereli : Screen.fullScreenMode == FullScreenMode.ExclusiveFullScreen ? Ekran.Tam : Ekran.Cercevesiz, Screen.width, Screen.height);
        foreach (string a in System.Environment.GetCommandLineArgs()) if (a.StartsWith("-screen-") || a == "-window-mode") return;
#endif
        string[] p = PlayerPrefs.GetString(ekranAnahtari, "").Split(',');
        if (p.Length != 3 || !int.TryParse(p[0], out int kip) || !int.TryParse(p[1], out int en) || !int.TryParse(p[2], out int boy) || kip < 0 || kip > 2 || en < 640 || boy < 360) return;
        var e = new EkranSecimi((Ekran)kip, en, boy);
        if (!Cozunurlukler().Contains(new Vector2Int(en, boy)) && (en > EkranBoyu.x || boy > EkranBoyu.y)) e = new EkranSecimi((Ekran)kip, EkranBoyu.x, EkranBoyu.y);
#if !UNITY_EDITOR
        if (Screen.width == e.en && Screen.height == e.boy && Screen.fullScreenMode == Kip(e)) { EkranSimdi = e; return; }
#endif
        EkranUygula(e);
    }

    // Alt+Enter ile de değişebildiği için menü açılırken yeniden okunur
    public static void EkraniOku()
    {
#if !UNITY_EDITOR
        Ekran kip = EkranSimdi.kip;
        if (Screen.fullScreen != (kip != Ekran.Pencereli)) kip = Screen.fullScreen ? Ekran.Cercevesiz : Ekran.Pencereli;
        EkranSimdi = new EkranSecimi(kip, Screen.width, Screen.height);
#endif
    }

    // Açılış
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Baslat()
    {
        VSync = PlayerPrefs.GetInt(vsyncAnahtari, 1) == 1;
        FpsGoster = PlayerPrefs.GetInt(fpsGosterAnahtari, 0) == 1;
        FpsAyrinti = PlayerPrefs.GetInt(fpsAyrintiAnahtari, 0) == 1;
        FpsSiniri = FpsDuzelt(PlayerPrefs.GetInt(fpsAnahtari, varsayilanFps));
        KareHiziUygula();
        SesOlceginiTasi();
        for (int i = 0; i < tanimlar.Length; i++) degerler[i] = Mathf.Clamp(PlayerPrefs.GetInt("Ayar_" + (Ayar)i, tanimlar[i].varsayilan), tanimlar[i].enAz, tanimlar[i].enCok);
        AudioListener.volume = Kazanc(Ayar.SesGenel) * genelKisma;
        EkranAc();
        // Test derlemesinde L3 + R3 Unity'nin hata ayıklama ekranını açmasın (Safa, Oturum 46)
        UnityEngine.Rendering.DebugManager.instance.enableRuntimeUI = false;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.playModeStateChanged -= EditordeGeriAl;
        UnityEditor.EditorApplication.playModeStateChanged += EditordeGeriAl;
#endif
    }

    // Eski kayıtta %100 olağan düzeydi, şimdi %50: kaydedilmiş ses ayarları bir kez yarıya iner, duyulan düzey değişmez
    static void SesOlceginiTasi()
    {
        const string anahtar = "Ayar_SesOlcegi";
        if (PlayerPrefs.GetInt(anahtar, 0) == 1) return;
        foreach (Ayar a in new[] { Ayar.SesGenel, Ayar.SesMuzik, Ayar.SesEfekt, Ayar.SesKonusma })
            if (PlayerPrefs.HasKey("Ayar_" + a)) PlayerPrefs.SetInt("Ayar_" + a, (PlayerPrefs.GetInt("Ayar_" + a) + 1) / 2);
        PlayerPrefs.SetInt(anahtar, 1);
        PlayerPrefs.Save();
    }

    // Seçimler (hemen uygulanır ve kaydedilir)
    public static void VSyncSec(bool acik)
    {
        VSync = acik;
        PlayerPrefs.SetInt(vsyncAnahtari, acik ? 1 : 0);
        PlayerPrefs.Save();
        KareHiziUygula();
    }

    public static void FpsSiniriSec(int fps)
    {
        FpsSiniri = FpsDuzelt(fps);
        PlayerPrefs.SetInt(fpsAnahtari, FpsSiniri);
        PlayerPrefs.Save();
        KareHiziUygula();
    }

    public static void FpsGosterSec(bool acik)
    {
        FpsGoster = acik;
        PlayerPrefs.SetInt(fpsGosterAnahtari, acik ? 1 : 0);
        PlayerPrefs.Save();
        FpsSayaciDegisti?.Invoke();
    }

    public static void FpsAyrintiSec(bool acik)
    {
        FpsAyrinti = acik;
        PlayerPrefs.SetInt(fpsAyrintiAnahtari, acik ? 1 : 0);
        PlayerPrefs.Save();
        FpsSayaciDegisti?.Invoke();
    }

    static int FpsDuzelt(int fps) => fps <= Sinirsiz ? Sinirsiz : Mathf.Clamp(fps, EnAzFps, EnCokFps);

    public static void GoruntuyuSifirla()
    {
        VSyncSec(true);
        FpsSiniriSec(varsayilanFps);
        FpsAyrintiSec(false);
        FpsGosterSec(false);
    }

    // Uygulama: VSync açıkken Unity FPS sınırını zaten yok sayar; kapalıyken oyuncunun sınırı geçerlidir
    static void KareHiziUygula()
    {
        QualitySettings.vSyncCount = VSync ? 1 : 0;
        Application.targetFrameRate = VSync || FpsSiniri == Sinirsiz ? -1 : FpsSiniri;
    }

#if UNITY_EDITOR
    // Play'de seçilen VSync ve FPS sınırı proje ayarlarına yazılmasın
    static void EditordeGeriAl(UnityEditor.PlayModeStateChange durum)
    {
        if (durum != UnityEditor.PlayModeStateChange.EnteredEditMode) return;
        UnityEditor.EditorApplication.playModeStateChanged -= EditordeGeriAl;
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = -1;
    }
#endif
}

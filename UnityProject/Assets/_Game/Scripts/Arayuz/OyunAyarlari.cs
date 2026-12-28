using UnityEngine;

// Oyuncunun ayarları. Görüntü: VSync, FPS sınırı, pencere (KARARLAR "Grafik ayarları", MODEL_STANDARDI bölüm 14).
// Ses, kontrol ve kamera ayarları aşağıdaki tablodadır (Ayar); ayarlar menüsü satırlarını oradan kurar, oyun Oran ve Acik ile okur.
// Oyun tek bir görüntü ayarıyla çalışır; gölge, MSAA, çözünürlük, SSAO ve sadeleşme Settings/URP dosyasında ve QualitySettings'tedir.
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
    public enum Ayar { KameraUzakligi, GorusAcisi, HizGenislemesi, YatisKamerasi, KameraTitremesi, FareHizi, CubukHizi, KameraTersi, BurunTersi, Titresim, SesGenel, SesMuzik, SesEfekt, SesKonusma }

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
        new Tanim(0, 20, 20), new Tanim(0, 20, 20), new Tanim(0, 20, 20), new Tanim(0, 20, 20),
    };
    static readonly int[] degerler = new int[tanimlar.Length];

    public static Tanim Bilgi(Ayar a) => tanimlar[(int)a];
    public static int Deger(Ayar a) => degerler[(int)a];
    public static bool Acik(Ayar a) => degerler[(int)a] == 1;
    // Görünen sayı ve varsayılana oranı
    public static float Sayi(Ayar a) => degerler[(int)a] * tanimlar[(int)a].carpan;
    public static float Oran(Ayar a) => (float)degerler[(int)a] / tanimlar[(int)a].varsayilan;

    // Diske menü kapanırken yazılır (Kaydet); kaydırıcı sürüklenirken her adımda yazılmaz
    public static void Ver(Ayar a, int deger)
    {
        Tanim t = tanimlar[(int)a];
        degerler[(int)a] = Mathf.Clamp(deger, t.enAz, t.enCok);
        PlayerPrefs.SetInt("Ayar_" + a, degerler[(int)a]);
        if (a == Ayar.SesGenel) AudioListener.volume = Sayi(a) / 100f;
    }

    public static void Varsayilan(Ayar a) => Ver(a, tanimlar[(int)a].varsayilan);
    public static void Kaydet() => PlayerPrefs.Save();

    // Pencere: tam ekranı Unity kendi hatırlar; alt+enter ile de değişebildiği için menü açılırken yeniden okunur
    public static bool TamEkran { get; private set; } = true;

    public static void EkraniOku()
    {
#if !UNITY_EDITOR
        TamEkran = Screen.fullScreen;
#endif
    }

    public static void TamEkranSec(bool tam)
    {
        TamEkran = tam;
#if !UNITY_EDITOR
        int en = Display.main.systemWidth, boy = Display.main.systemHeight;
        if (tam) Screen.SetResolution(en, boy, FullScreenMode.FullScreenWindow);
        else Screen.SetResolution(en * 3 / 4, boy * 3 / 4, FullScreenMode.Windowed);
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
        for (int i = 0; i < tanimlar.Length; i++) degerler[i] = Mathf.Clamp(PlayerPrefs.GetInt("Ayar_" + (Ayar)i, tanimlar[i].varsayilan), tanimlar[i].enAz, tanimlar[i].enCok);
        AudioListener.volume = Sayi(Ayar.SesGenel) / 100f;
        EkraniOku();
        // Test derlemesinde L3 + R3 Unity'nin hata ayıklama ekranını açmasın (Safa, Oturum 46)
        UnityEngine.Rendering.DebugManager.instance.enableRuntimeUI = false;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.playModeStateChanged -= EditordeGeriAl;
        UnityEditor.EditorApplication.playModeStateChanged += EditordeGeriAl;
#endif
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
        if (!TamEkran) TamEkranSec(true);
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

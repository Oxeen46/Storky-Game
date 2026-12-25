using UnityEngine;

// Oyuncunun grafik ayarları: VSync ve FPS sınırı (KARARLAR "Grafik ayarları", MODEL_STANDARDI bölüm 14).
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

    // Açılış
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Baslat()
    {
        VSync = PlayerPrefs.GetInt(vsyncAnahtari, 1) == 1;
        FpsGoster = PlayerPrefs.GetInt(fpsGosterAnahtari, 0) == 1;
        FpsAyrinti = PlayerPrefs.GetInt(fpsAyrintiAnahtari, 0) == 1;
        FpsSiniri = FpsDuzelt(PlayerPrefs.GetInt(fpsAnahtari, varsayilanFps));
        KareHiziUygula();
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

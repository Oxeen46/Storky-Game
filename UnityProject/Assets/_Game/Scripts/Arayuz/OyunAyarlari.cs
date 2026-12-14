using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

// Oyuncunun grafik ayarları: kademe, VSync ve FPS sınırı (KARARLAR "Grafik ayarları", MODEL_STANDARDI bölüm 14).
// Gölge, MSAA, çözünürlük, SSAO ve sadeleşme kademenin kendi dosyalarındadır (Settings/URP_*, QualitySettings);
// buradan yalnızca dosyada tutulamayanlar uygulanır: FXAA, bloom, parçacık oranı, VSync, FPS sınırı.
public static class OyunAyarlari
{
    // Kademeler (sıra QualitySettings ile aynıdır)
    public enum Kademe { Yuksek, Orta, Dusuk }

    // Sınırlar
    public const int EnAzFps = 30;
    public const int EnCokFps = 300;
    public const int Sinirsiz = 0;
    const int varsayilanFps = 120;

    // Kayıt anahtarları
    const string kademeAnahtari = "Ayar_Grafik";
    const string vsyncAnahtari = "Ayar_VSync";
    const string fpsAnahtari = "Ayar_FpsSiniri";

    // Seçili değerler
    public static Kademe Grafik { get; private set; }
    public static bool VSync { get; private set; }
    public static int FpsSiniri { get; private set; }
    public static float ParcacikOrani => Grafik == Kademe.Yuksek ? 1f : Grafik == Kademe.Orta ? 0.7f : 0.4f;

    // Kademe değişince çalışır (parçacık kuran bileşenler dinler)
    public static event Action Degisti;

    // Açılış
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Baslat()
    {
        Grafik = (Kademe)Mathf.Clamp(PlayerPrefs.GetInt(kademeAnahtari, 0), 0, 2);
        VSync = PlayerPrefs.GetInt(vsyncAnahtari, 1) == 1;
        FpsSiniri = FpsDuzelt(PlayerPrefs.GetInt(fpsAnahtari, varsayilanFps));
        SceneManager.sceneLoaded -= SahneYuklendi;
        SceneManager.sceneLoaded += SahneYuklendi;
        Uygula();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.playModeStateChanged -= EditordeGeriAl;
        UnityEditor.EditorApplication.playModeStateChanged += EditordeGeriAl;
#endif
    }

    static void SahneYuklendi(Scene sahne, LoadSceneMode mod) => SahneyeUygula();

    // Seçimler (hemen uygulanır ve kaydedilir)
    public static void GrafikSec(Kademe kademe)
    {
        Grafik = kademe;
        PlayerPrefs.SetInt(kademeAnahtari, (int)kademe);
        PlayerPrefs.Save();
        Uygula();
        SahneyeUygula();
        Degisti?.Invoke();
    }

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

    static int FpsDuzelt(int fps) => fps <= Sinirsiz ? Sinirsiz : Mathf.Clamp(fps, EnAzFps, EnCokFps);

    // Uygulama
    static void Uygula()
    {
        QualitySettings.SetQualityLevel((int)Grafik, true);
        KareHiziUygula();
    }

    // VSync açıkken Unity FPS sınırını zaten yok sayar; kapalıyken oyuncunun sınırı geçerlidir
    static void KareHiziUygula()
    {
        QualitySettings.vSyncCount = VSync ? 1 : 0;
        Application.targetFrameRate = VSync || FpsSiniri == Sinirsiz ? -1 : FpsSiniri;
    }

    static void SahneyeUygula()
    {
        bool dusuk = Grafik == Kademe.Dusuk;
        foreach (var kamera in UnityEngine.Object.FindObjectsByType<Camera>(FindObjectsSortMode.None))
            kamera.GetUniversalAdditionalCameraData().antialiasing =
                dusuk ? AntialiasingMode.FastApproximateAntialiasing : AntialiasingMode.None;
        // profile (sharedProfile değil): yalnızca çalışan kopya değişir, dosya değişmez
        foreach (var hacim in UnityEngine.Object.FindObjectsByType<Volume>(FindObjectsSortMode.None))
            if (hacim.profile.TryGet(out Bloom bloom)) bloom.active = !dusuk;
    }

#if UNITY_EDITOR
    // Play'de seçilen kademe ve VSync proje ayarlarına yazılmasın
    static void EditordeGeriAl(UnityEditor.PlayModeStateChange durum)
    {
        if (durum != UnityEditor.PlayModeStateChange.EnteredEditMode) return;
        UnityEditor.EditorApplication.playModeStateChanged -= EditordeGeriAl;
        for (int i = QualitySettings.names.Length - 1; i >= 0; i--)
        {
            QualitySettings.SetQualityLevel(i, false);
            QualitySettings.vSyncCount = 1;
        }
        Application.targetFrameRate = -1;
    }
#endif
}

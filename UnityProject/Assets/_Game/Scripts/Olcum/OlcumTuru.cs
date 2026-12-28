using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// Otomatik ölçüm turu (Oturum 41): derleme "-olcumTuru" ile açılınca kamera sabit noktaları gezer, her noktada kare
// süresini ölçer, exe'nin yanındaki Olcumler/Tur_*.csv dosyasına yazar ve oyunu kapatır. Normal açılışta çalışmaz.
// Ek anahtarlar: "-denemeler ad,ad" ağır noktaları ayar değiştirerek tekrar ölçer (Denemeler), "-goruntu" her noktanın
// ekran görüntüsünü alır, "-ucus" takılmaları görmek için kamerayı rotalarda uçurur, "-dokum" (yalnız geliştirme
// derlemesinde) karede en çok zaman alan işleri yazar.
public class OlcumTuru : MonoBehaviour
{
    // Noktalar: ad, kamera x z, zeminden yükseklik, bakış x z, bakış yüksekliği (deniz seviyesinden)
    static readonly (string ad, float x, float z, float ust, float bx, float bz, float by)[] noktalar =
    {
        ("Featherby sokak", -2770f, 46f, 3f, -2730f, 90f, 13f),
        ("Featherby liman", -2230f, -420f, 38f, -2560f, -250f, 18f),
        ("Featherby ustu", -2500f, 300f, 70f, -2800f, 20f, 20f),
        ("Featherby uzak", -1900f, -500f, 150f, -2700f, 0f, 20f),
        ("Villamar sokak", 2700f, 40f, 3f, 2740f, 110f, 18f),
        ("Villamar ustu", 2500f, -150f, 50f, 2760f, 120f, 20f),
        ("Olive Groves", 2900f, -390f, 25f, 3080f, -250f, 18f),
        ("Villamar uzak", 1900f, -500f, 150f, 2660f, 0f, 20f),
        ("Windmill ustu", 2150f, 1080f, 40f, 2400f, 1200f, 30f),
        ("Windmill sokak", 2350f, 1150f, 3f, 2400f, 1210f, 32f),
        ("Twisty ustu", -2900f, -1000f, 60f, -3130f, -1190f, 40f),
        ("Sunny ustu", 450f, -650f, 40f, 620f, -800f, 5f),
        ("Rookstone ustu", -1600f, 900f, 50f, -1750f, 1020f, 25f),
        ("Acik deniz", 0f, 0f, 90f, 2660f, 300f, 20f),
    };

    // Her turda ölçülen oyun durumları (Oturum 51): akşam, gece, fırtına, süren görevin yazıları. "aksamgolge3" akşamı 3 gölge kademesiyle
    // ölçer; zayıf ekran kartında kazandırıyorsa grafik kademelerinde kullanılır
    static readonly string[] durumlar = { "aksam", "aksamgolge3", "gece", "firtina", "gorev" };

    // Uçuş rotaları: ad, hız (m/s), zeminden en az yükseklik, başlangıç ve bitiş (x, z)
    static readonly (string ad, float hiz, float ust, Vector2 bas, Vector2 son)[] rotalar =
    {
        ("Ucus Featherby", 30f, 14f, new Vector2(-2950f, -330f), new Vector2(-2480f, 120f)),
        ("Ucus Featherby ayrilis", 60f, 90f, new Vector2(-1500f, -100f), new Vector2(-950f, -100f)),
        ("Ucus Villamar varis", 60f, 90f, new Vector2(900f, 0f), new Vector2(1500f, 0f)),
        ("Ucus Olive Groves", 30f, 14f, new Vector2(2950f, -460f), new Vector2(3120f, -60f)),
    };

    // Ayarlar
    const string anahtar = "-olcumTuru", denemeAnahtari = "-denemeler", goruntuAnahtari = "-goruntu", ucusAnahtari = "-ucus", dokumAnahtari = "-dokum";
    const float oturmaSuresi = 1.2f, olcumSuresi = 1.5f, kisaOturma = 0.5f, kisaOlcum = 1f;
    static readonly HashSet<string> denemeNoktalari = new HashSet<string> { "Featherby sokak", "Featherby liman", "Villamar sokak", "Olive Groves", "Villamar uzak", "Acik deniz" };

    // Durum
    UniversalRenderPipelineAsset boru;
    readonly List<float> kareler = new List<float>(4096);
    readonly FrameTiming[] zamanlama = new FrameTiming[1];
    ProfilerRecorder ucgen, cizim, bellek;
    string klasor;
    StreamWriter yazici;
    static readonly CultureInfo kultur = CultureInfo.InvariantCulture;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Kur()
    {
        if (Application.isEditor || Array.IndexOf(Environment.GetCommandLineArgs(), anahtar) < 0) return;
        var nesne = new GameObject("OlcumTuru");
        DontDestroyOnLoad(nesne);
        nesne.AddComponent<OlcumTuru>();
    }

    static bool Var(string ad) => Array.IndexOf(Environment.GetCommandLineArgs(), ad) >= 0;

    static string Deger(string ad)
    {
        string[] a = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(a, ad);
        return i >= 0 && i + 1 < a.Length ? a[i + 1] : "";
    }

    // Tur
    IEnumerator Start()
    {
        Application.runInBackground = true;
        float baslangic = Time.realtimeSinceStartup;
        var yukleyici = FindAnyObjectByType<BolgeYukleyici>();
        while (yukleyici != null && !yukleyici.Hazir || !AcilisIsitmasi.Bitti) yield return null;
        float yukleme = Time.realtimeSinceStartup;

        var menu = FindAnyObjectByType<AnaMenu>();
        if (menu != null) menu.enabled = false;
        var giris = FindAnyObjectByType<LeylekGiris>();
        if (giris != null) giris.etkin = false;
        var leylekKamera = FindAnyObjectByType<LeylekKamera>();
        if (leylekKamera != null) leylekKamera.enabled = false;
        yield return null;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;

        boru = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        ucgen = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
        cizim = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
        bellek = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory");

        klasor = Path.Combine(Path.GetDirectoryName(Application.dataPath), "Olcumler");
        Directory.CreateDirectory(klasor);
        yazici = new StreamWriter(Path.Combine(klasor, "Tur_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss", kultur) + ".csv"), false, new UTF8Encoding(false));
        yazici.WriteLine("# " + SystemInfo.graphicsDeviceName + " | " + SystemInfo.graphicsDeviceType + " | " + Screen.width + "x" + Screen.height
            + " | yukleme sn " + yukleme.ToString("0.0", kultur) + " (motor acilisi " + baslangic.ToString("0.0", kultur) + ")");
        yazici.WriteLine("Deneme;Nokta;OrtMs;P99Ms;CpuMs;RenderMs;GpuMs;UcgenBin;Cizim;BellekMB");

        yield return Gez("temel", oturmaSuresi, olcumSuresi, null, Var(goruntuAnahtari));
        yield return TermikOlc();
        foreach (string ad in durumlar) yield return Dene(ad);
        if (Var(dokumAnahtari)) yield return Dokum();
        if (Var(ucusAnahtari)) yield return Uc();
        foreach (string ad in Deger(denemeAnahtari).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            yield return Dene(ad);
        yazici.Dispose();
        Application.Quit();
    }

    // Ayarı ya da durumu uygular, ağır noktaları ölçer, geri alır
    IEnumerator Dene(string ad)
    {
        Action geriAl = Uygula(ad);
        if (geriAl == null) { yazici.WriteLine("# bilinmeyen deneme: " + ad); yield break; }
        yield return new WaitForSecondsRealtime(1f);
        yield return Gez(ad, kisaOturma, kisaOlcum, denemeNoktalari, Var(goruntuAnahtari) && Array.IndexOf(durumlar, ad) >= 0);
        geriAl();
        yield return new WaitForSecondsRealtime(0.5f);
    }

    // Bir termiğin içi ve dışı: saydam duvarlar ekranı doldurunca ekran kartı yükü
    IEnumerator TermikOlc()
    {
        var termik = FindAnyObjectByType<Termik>();
        if (termik == null) yield break;
        Vector3 t = termik.transform.position;
        foreach (var (ad, uzak) in new[] { ("Termik ici", 0f), ("Termik disi", 60f) })
        {
            Vector3 yer = new Vector3(t.x, ZeminYuksekligi(t.x, t.z) + 40f, t.z) + Vector3.back * uzak;
            Camera.main.transform.SetPositionAndRotation(yer, Quaternion.LookRotation(Vector3.forward));
            yield return new WaitForSecondsRealtime(oturmaSuresi);
            yield return Olc("temel", ad, olcumSuresi);
        }
    }

    IEnumerator Gez(string deneme, float oturma, float olcum, HashSet<string> secim, bool goruntu)
    {
        foreach (var n in noktalar)
        {
            if (secim != null && !secim.Contains(n.ad)) continue;
            Camera kamera = Camera.main;
            Vector3 yer = new Vector3(n.x, ZeminYuksekligi(n.x, n.z) + n.ust, n.z);
            kamera.transform.SetPositionAndRotation(yer, Quaternion.LookRotation(new Vector3(n.bx, n.by, n.bz) - yer));
            yield return new WaitForSecondsRealtime(oturma);
            yield return Olc(deneme, n.ad, olcum);
            if (!goruntu) continue;
            ScreenCapture.CaptureScreenshot(Path.Combine(klasor, (deneme == "temel" ? "" : deneme + "_") + n.ad.Replace(' ', '_') + ".png"));
            yield return new WaitForSecondsRealtime(0.3f);
        }
        yazici.Flush();
    }

    // Uçuş: sabit hızla düz rota, zemini yumuşak izler; ortalama değil en kötü kareler önemlidir
    IEnumerator Uc()
    {
        yazici.WriteLine("Rota;OrtMs;P99Ms;P999Ms;EnKotuMs;Kare8ms;Kare16ms;Kare");
        foreach (var r in rotalar)
        {
            float boy = Vector2.Distance(r.bas, r.son);
            var yukseklik = new float[Mathf.CeilToInt(boy / 15f) + 2];
            for (int i = 0; i < yukseklik.Length; i++)
            {
                Vector2 p = Vector2.LerpUnclamped(r.bas, r.son, i * 15f / boy);
                yukseklik[i] = ZeminYuksekligi(p.x, p.y) + r.ust;
            }
            Transform k = Camera.main.transform;
            Vector3 yon = new Vector3(r.son.x - r.bas.x, 0f, r.son.y - r.bas.y).normalized;
            Quaternion bakis = Quaternion.LookRotation(yon + Vector3.down * 0.15f);
            k.SetPositionAndRotation(new Vector3(r.bas.x, yukseklik[0], r.bas.y), bakis);
            yield return new WaitForSecondsRealtime(2f);

            kareler.Clear();
            for (float yol = 0f; yol < boy; yol += Mathf.Min(Time.unscaledDeltaTime, 0.05f) * r.hiz)
            {
                float a = yol / 15f;
                int i = (int)a;
                Vector2 p = Vector2.Lerp(r.bas, r.son, yol / boy);
                k.position = new Vector3(p.x, Mathf.SmoothStep(yukseklik[i], yukseklik[i + 1], a - i), p.y);
                yield return null;
                kareler.Add(Time.unscaledDeltaTime * 1000f);
            }
            float toplam = 0f;
            int uzun8 = 0, uzun16 = 0;
            foreach (float m in kareler) { toplam += m; if (m > 8.33f) uzun8++; if (m > 16.67f) uzun16++; }
            int n = kareler.Count;
            kareler.Sort();
            yazici.WriteLine(string.Format(kultur, "{0};{1:0.00};{2:0.00};{3:0.00};{4:0.00};{5};{6};{7}", r.ad, toplam / n,
                kareler[(int)(n * 0.99f)], kareler[(int)(n * 0.999f)], kareler[n - 1], uzun8, uzun16, n));
        }
        yazici.Flush();
    }

    // Döküm: bütün profil işaretlerinin kare ortalaması, büyükten küçüğe
    IEnumerator Dokum()
    {
        var tutamaclar = new List<Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle>();
        Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle.GetAvailable(tutamaclar);
        foreach (string nokta in new[] { "Olive Groves", "Acik deniz" })
        {
            foreach (var n in noktalar)
            {
                if (n.ad != nokta) continue;
                Vector3 yer = new Vector3(n.x, ZeminYuksekligi(n.x, n.z) + n.ust, n.z);
                Camera.main.transform.SetPositionAndRotation(yer, Quaternion.LookRotation(new Vector3(n.bx, n.by, n.bz) - yer));
            }
            yield return new WaitForSecondsRealtime(1.5f);
            var kayitlar = new List<(string ad, ProfilerRecorder kayit)>();
            foreach (var t in tutamaclar)
            {
                var bilgi = Unity.Profiling.LowLevel.Unsafe.ProfilerRecorderHandle.GetDescription(t);
                if (bilgi.UnitType != ProfilerMarkerDataUnit.TimeNanoseconds) continue;
                var k = new ProfilerRecorder(t, 100, ProfilerRecorderOptions.Default | ProfilerRecorderOptions.SumAllSamplesInFrame);
                k.Start();
                kayitlar.Add((bilgi.Category + "/" + bilgi.Name, k));
            }
            for (int i = 0; i < 101; i++) yield return null;
            var satirlar = new List<(string ad, double ms)>();
            foreach (var (ad, k) in kayitlar)
            {
                double t = 0;
                for (int i = 0; i < k.Count; i++) t += k.GetSample(i).Value;
                if (k.Count > 0) satirlar.Add((ad, t / k.Count / 1e6));
                k.Dispose();
            }
            satirlar.Sort((a, b) => b.ms.CompareTo(a.ms));
            yazici.WriteLine("# Dokum: " + nokta);
            for (int i = 0; i < Mathf.Min(140, satirlar.Count); i++) yazici.WriteLine(satirlar[i].ad + ";" + satirlar[i].ms.ToString("0.000", kultur));
        }
        yazici.Flush();
    }

    static float ZeminYuksekligi(float x, float z)
    {
        return Physics.Raycast(new Vector3(x, 400f, z), Vector3.down, out RaycastHit v, 400f, ~0, QueryTriggerInteraction.Ignore) ? Mathf.Max(0f, v.point.y) : 0f;
    }

    // Ölçüm
    IEnumerator Olc(string deneme, string nokta, float sure)
    {
        kareler.Clear();
        double cpu = 0, render = 0, gpu = 0, uc = 0, ci = 0;
        int z = 0;
        float bitis = Time.realtimeSinceStartup + sure;
        while (Time.realtimeSinceStartup < bitis)
        {
            yield return null;
            kareler.Add(Time.unscaledDeltaTime * 1000f);
            uc += ucgen.LastValue;
            ci += cizim.LastValue;
            FrameTimingManager.CaptureFrameTimings();
            if (FrameTimingManager.GetLatestTimings(1, zamanlama) < 1) continue;
            cpu += zamanlama[0].cpuMainThreadFrameTime;
            render += zamanlama[0].cpuRenderThreadFrameTime;
            gpu += zamanlama[0].gpuFrameTime;
            z++;
        }
        float toplam = 0f;
        foreach (float k in kareler) toplam += k;
        int kare = Mathf.Max(1, kareler.Count);
        z = Mathf.Max(1, z);
        kareler.Sort();
        float p99 = kareler.Count > 0 ? kareler[Mathf.Min(kareler.Count - 1, (int)(kareler.Count * 0.99f))] : 0f;
        yazici.WriteLine(string.Format(kultur, "{0};{1};{2:0.00};{3:0.00};{4:0.00};{5:0.00};{6:0.00};{7:0};{8:0};{9:0}",
            deneme, nokta, toplam / kare, p99, cpu / z, render / z, gpu / z, uc / kare / 1000.0, ci / kare, bellek.LastValue / 1048576.0));
    }

    // Denemeler: ayarı uygular, geri alma işlemini döndürür
    Action Uygula(string ad)
    {
        switch (ad)
        {
            case "aksam": return Isik(GunSaati.Vakit.Aksam);
            case "gece": return Isik(GunSaati.Vakit.Gece);
            case "aksamgolge3": { Action isik = Isik(GunSaati.Vakit.Aksam), golge = Golge(boru.shadowDistance, 3); return () => { golge(); isik(); }; }
            case "firtina":
            {
                GorevYonetici y = GorevYonetici.Aktif;
                if (y == null) return null;
                Action isik = Isik(GunSaati.Vakit.Gece);
                y.FirtinaDene(true);
                return () => { y.FirtinaDene(false); isik(); };
            }
            case "gorev":
            {
                var e = FindAnyObjectByType<GorevEkrani>();
                if (e == null) return null;
                e.HedefVer("gorev.kundakAl", new Vector3(0f, 20f, 0f));
                e.SureVer(90f);
                e.PuanVer(null, "3 / 5");
                e.GostergeVer(0.5f);
                return e.Temizle;
            }
            case "opaksiz": { bool e = boru.supportsCameraOpaqueTexture; boru.supportsCameraOpaqueTexture = false; return () => boru.supportsCameraOpaqueTexture = e; }
            case "ortme": { bool e = boru.gpuResidentDrawerEnableOcclusionCullingInCameras; boru.gpuResidentDrawerEnableOcclusionCullingInCameras = true; return () => boru.gpuResidentDrawerEnableOcclusionCullingInCameras = e; }
            case "kucuk04": return Kucuk(0.4f);
            case "kucuk1": return Kucuk(1f);
            case "golge200": return Golge(200f, boru.shadowCascadeCount);
            case "golge150": return Golge(150f, boru.shadowCascadeCount);
            case "golge3": return Golge(boru.shadowDistance, 3);
            case "golge200x3": return Golge(200f, 3);
            case "golgesiz": return Golge(0f, 1);
            case "golge2048": { int e = boru.mainLightShadowmapResolution; boru.mainLightShadowmapResolution = 2048; return () => boru.mainLightShadowmapResolution = e; }
            case "msaa2": return Msaa(2);
            case "msaa1": return Msaa(1);
            case "ssaosuz": return Ssao();
            case "cimsiz": return Cim(c => c.enabled = false, c => c.enabled = true);
            case "cim70": return Cim(c => c.bitisMesafesi = 70f, c => c.bitisMesafesi = 95f);
            case "hudsuz": return Kapat<UnityEngine.UIElements.UIDocument>();
            case "leyleksiz": return Kapat<LeylekModel>();
            case "vekilsiz": return Kapat<UzakVekiller>();
            case "lod2": { float e = QualitySettings.meshLodThreshold; QualitySettings.meshLodThreshold = 2f; return () => QualitySettings.meshLodThreshold = e; }
            case "dekor05": { float e = QualitySettings.lodBias; QualitySettings.lodBias = 0.5f; return () => QualitySettings.lodBias = e; }
        }
        return null;
    }

    static Action Isik(GunSaati.Vakit vakit)
    {
        GunSaati.Gec(vakit);
        return () => GunSaati.Gec(GunSaati.Vakit.Gunduz);
    }

    Action Kucuk(float yuzde)
    {
        float e = boru.smallMeshScreenPercentage;
        boru.smallMeshScreenPercentage = yuzde;
        return () => boru.smallMeshScreenPercentage = e;
    }

    Action Golge(float mesafe, int kademe)
    {
        float m = boru.shadowDistance;
        int k = boru.shadowCascadeCount;
        boru.shadowDistance = mesafe;
        boru.shadowCascadeCount = kademe;
        return () => { boru.shadowDistance = m; boru.shadowCascadeCount = k; };
    }

    Action Msaa(int ornek)
    {
        int e = boru.msaaSampleCount;
        boru.msaaSampleCount = ornek;
        return () => boru.msaaSampleCount = e;
    }

    Action Ssao()
    {
        ScriptableRendererFeature ozellik = boru.rendererDataList[0].rendererFeatures[0];
        ozellik.SetActive(false);
        return () => ozellik.SetActive(true);
    }

    static Action Kapat<T>() where T : Behaviour
    {
        T[] hepsi = FindObjectsByType<T>(FindObjectsSortMode.None);
        foreach (T b in hepsi) b.enabled = false;
        return () => { foreach (T b in hepsi) b.enabled = true; };
    }

    static Action Cim(Action<CimCizici> uygula, Action<CimCizici> geri)
    {
        CimCizici[] hepsi = FindObjectsByType<CimCizici>(FindObjectsSortMode.None);
        foreach (CimCizici c in hepsi) uygula(c);
        return () => { foreach (CimCizici c in hepsi) geri(c); };
    }
}

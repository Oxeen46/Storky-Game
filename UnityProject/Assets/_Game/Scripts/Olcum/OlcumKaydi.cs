using System;
using System.Globalization;
using System.IO;
using System.Text;
using UnityEngine;

// Sessiz ölçüm kaydı: oyun başında kendiliğinden başlar, ayar gerekmez.
// Her saniye bir satır (konum, bölge, durum, FPS, kare süreleri); takılma olunca ayrıca hemen bir satır yazar.
// Yer: derlemede exe'nin yanındaki Olcumler klasörü. Editörde kayıt tutulmaz.
// Dosya: Olcum_YYYY-MM-DD_HH-mm-ss.csv, ayırıcı ";", ondalık nokta.
// Saniyede bir diske yazılır; düzgün kapanışta son satır "# Kapanis" olur. Bir öncekinde o satır yoksa oyun çökmüş sayılır:
// açılışta önceki oturumun günlüğü ve çökme klasörü Olcumler/Cokme_* içine kopyalanır.
public class OlcumKaydi : MonoBehaviour
{
    // Ayarlar
    const float satirAraligi = 1f;     // sn
    const string kapanisIzi = "# Kapanis";
    const string baslik = "Zaman;Tur;Bolge;X;Y;Z;YerUstu;Hiz;Durum;IcMekan;FPS;OrtMs;EnKotuMs;Low1;Low01;CpuMs;RenderMs;GpuMs;Takilma";

    // Durum
    static OlcumKaydi ornek;
    StreamWriter yazici;
    readonly StringBuilder satir = new StringBuilder(256);
    LeylekHareket leylek;
    float saniyeSayaci;

    static readonly CultureInfo kultur = CultureInfo.InvariantCulture;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => ornek = null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Kur()
    {
        if (ornek != null) return;
        if (Application.isEditor) return;   // editör ölçümü karar için kullanılmaz (Safa, Oturum 33); yalnızca derlemede kayıt
        var nesne = new GameObject("OlcumKaydi") { hideFlags = HideFlags.HideInHierarchy };
        DontDestroyOnLoad(nesne);
        ornek = nesne.AddComponent<OlcumKaydi>();
    }

    void Awake()
    {
        try
        {
            string klasor = KayitKlasoru();
            Directory.CreateDirectory(klasor);
            CokmeyiTopla(klasor);
            string ad = "Olcum_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss", kultur) + ".csv";
            var akis = new FileStream(Path.Combine(klasor, ad), FileMode.Create, FileAccess.Write, FileShare.Read);
            yazici = new StreamWriter(akis, new UTF8Encoding(false), 8192);
            yazici.WriteLine(baslik);
            yazici.WriteLine(SistemBilgisi());
            yazici.Flush();
        }
        catch (Exception h)
        {
            Debug.LogWarning("OlcumKaydi: kayıt dosyası açılamadı: " + h.Message);
            yazici = null;
            enabled = false;
            return;
        }

        KareOlcer.Takilma += TakilmaYaz;
        Application.quitting += Kapat;
    }

    void OnDestroy()
    {
        KareOlcer.Takilma -= TakilmaYaz;
        Application.quitting -= Kapat;
        Kapat();
        if (ornek == this) ornek = null;
    }

    void Kapat()
    {
        if (yazici == null) return;
        try { yazici.WriteLine(kapanisIzi + " " + Time.realtimeSinceStartup.ToString("0.0", kultur)); yazici.Dispose(); }
        catch (Exception h) { Debug.LogWarning("OlcumKaydi: kayıt kapatılamadı: " + h.Message); }
        yazici = null;
    }

    // Her kare: yalnızca sayaçlar; satır saniyede bir yazılır
    void Update()
    {
        if (yazici == null) return;
        float dt = Time.unscaledDeltaTime;

        saniyeSayaci += dt;
        if (saniyeSayaci >= satirAraligi)
        {
            saniyeSayaci -= satirAraligi;
            if (saniyeSayaci > satirAraligi) saniyeSayaci = 0f;
            SatirYaz("saniye", 0f);
        }
    }

    void TakilmaYaz(float zaman, float kareMs)
    {
        if (yazici != null) SatirYaz("takilma", kareMs);
    }

    // Satır
    // kareMs > 0 ise (takılma satırı) EnKotuMs sütununa o karenin süresi yazılır
    void SatirYaz(string tur, float kareMs)
    {
        if (leylek == null) leylek = FindAnyObjectByType<LeylekHareket>();

        // Leylek yoksa (açılış ekranı, iç mekân geçişi) konum boş kalır
        bool konumVar = leylek != null && !IcMekanGecisi.Mesgul;
        bool menu = AyarlarMenusu.Acik || HaritaEkrani.Acik || AnaMenu.Acik || HataBildirimi.Acik;

        satir.Clear();
        satir.Append(Time.realtimeSinceStartup.ToString("0.0", kultur)).Append(';');
        satir.Append(tur).Append(';');
        if (konumVar)
        {
            Vector3 p = leylek.transform.position;
            satir.Append(BolgeBulucu.Bul(p).Replace(';', ',')).Append(';');
            satir.Append(p.x.ToString("0.0", kultur)).Append(';');
            satir.Append(p.y.ToString("0.0", kultur)).Append(';');
            satir.Append(p.z.ToString("0.0", kultur)).Append(';');
            satir.Append(leylek.YerUstu.ToString("0.0", kultur)).Append(';');
            satir.Append(leylek.Hiz.ToString("0.0", kultur)).Append(';');
        }
        else satir.Append(";;;;;;");
        satir.Append(menu ? "Menu" : (konumVar ? leylek.AnlikDurum.ToString() : "")).Append(';');
        satir.Append(IcMekanGecisi.Iceride ? '1' : '0').Append(';');
        satir.Append(KareOlcer.Fps.ToString("0.0", kultur)).Append(';');
        satir.Append(KareOlcer.OrtMs.ToString("0.00", kultur)).Append(';');
        satir.Append((kareMs > 0f ? kareMs : KareOlcer.EnKotuMs).ToString("0.00", kultur)).Append(';');
        satir.Append(KareOlcer.Low1.ToString("0.0", kultur)).Append(';');
        satir.Append(KareOlcer.Low01.ToString("0.0", kultur)).Append(';');
        satir.Append(KareOlcer.CpuMs.ToString("0.00", kultur)).Append(';');
        satir.Append(KareOlcer.RenderMs.ToString("0.00", kultur)).Append(';');
        satir.Append(KareOlcer.GpuMs.ToString("0.00", kultur)).Append(';');
        satir.Append(KareOlcer.TakilmaSayisi.ToString(kultur));

        try { yazici.WriteLine(satir.ToString()); yazici.Flush(); }
        catch (Exception h) { Debug.LogWarning("OlcumKaydi: yazılamadı: " + h.Message); yazici = null; }
    }

    // Çökme izi: son ölçüm dosyası kapanışsız bitmişse önceki oturumun günlüğünü ve çökme klasörlerini yanına alır
    static void CokmeyiTopla(string klasor)
    {
        try
        {
            string[] eskiler = Directory.GetFiles(klasor, "Olcum_*.csv");
            if (eskiler.Length == 0) return;
            Array.Sort(eskiler, StringComparer.Ordinal);
            string son = eskiler[eskiler.Length - 1];
            if (SonSatir(son).StartsWith(kapanisIzi, StringComparison.Ordinal)) return;

            string hedef = Path.Combine(klasor, "Cokme_" + Path.GetFileNameWithoutExtension(son).Substring("Olcum_".Length));
            if (Directory.Exists(hedef)) return;
            Directory.CreateDirectory(hedef);

            string gunluk = Application.consoleLogPath;
            if (!string.IsNullOrEmpty(gunluk))
            {
                string onceki = Path.Combine(Path.GetDirectoryName(gunluk), "Player-prev.log");
                if (File.Exists(onceki)) File.Copy(onceki, Path.Combine(hedef, "Player-prev.log"), true);
            }

            // Yalnızca o oturumda oluşan çökme klasörleri (Unity: %TEMP%/<şirket>/<oyun>/Crashes)
            string cokmeler = Path.Combine(Application.temporaryCachePath, "Crashes");
            if (!Directory.Exists(cokmeler)) return;
            DateTime bas = File.GetCreationTime(son);
            foreach (string c in Directory.GetDirectories(cokmeler))
            {
                if (Directory.GetLastWriteTime(c) < bas) continue;
                string alt = Path.Combine(hedef, Path.GetFileName(c));
                Directory.CreateDirectory(alt);
                foreach (string d in Directory.GetFiles(c)) File.Copy(d, Path.Combine(alt, Path.GetFileName(d)), true);
            }
        }
        catch (Exception h) { Debug.LogWarning("OlcumKaydi: çökme izi toplanamadı: " + h.Message); }
    }

    static string SonSatir(string yol)
    {
        using var akis = new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        akis.Seek(-Math.Min(akis.Length, 512), SeekOrigin.End);
        using var okuyucu = new StreamReader(akis);
        string[] satirlar = okuyucu.ReadToEnd().Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
        return satirlar.Length > 0 ? satirlar[satirlar.Length - 1] : "";
    }

    // Sistem bilgisi: bir kez, # ile başlayan yorum satırı
    static string SistemBilgisi()
    {
        return "# GPU=" + SystemInfo.graphicsDeviceName
            + " | CPU=" + SystemInfo.processorType + " x" + SystemInfo.processorCount
            + " | RAM=" + SystemInfo.systemMemorySize + "MB"
            + " | Res=" + Screen.width + "x" + Screen.height
            + " | VSync=" + QualitySettings.vSyncCount
            + " | FpsLimit=" + Application.targetFrameRate
            + " | Version=" + Application.version
            + " | Unity=" + Application.unityVersion
            + " | Editor=" + Application.isEditor;
    }

    // Kayıt yeri: derlemede exe'nin yanındaki Olcumler, editörde Others/Storky-Others/Olcumler/Editor
    static string KayitKlasoru()
    {
        if (!Application.isEditor)
            return Path.Combine(Path.GetDirectoryName(Application.dataPath), "Olcumler");

        string digerleri = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Others/Storky-Others"));
        if (Directory.Exists(digerleri)) return Path.Combine(digerleri, "Olcumler", "Editor");

        return Path.GetFullPath(Path.Combine(Application.dataPath, "../Temp/Olcumler"));
    }
}

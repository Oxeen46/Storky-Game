using System;
using UnityEngine;

// Ortak kare ölçer: oyun başında kendiliğinden kurulur. FPS sayacı, ölçüm kaydı ve F2 ekranı bu değerleri okur.
// Her karede bellek ayırmaz; sıralama ve özet hesabı yalnızca 0,5 sn'de bir, önceden ayrılmış dizilerde yapılır.
// İşlemci ve ekran kartı süreleri için Player Settings'te "Frame Timing Stats" açık olmalıdır.
public class KareOlcer : MonoBehaviour
{
    // Ayarlar
    const float hesapAraligi = 0.5f;       // sn
    const float tamponSuresi = 10f;        // sn: düşük %1 hesabı için tutulan süre
    const int enAzKare = 2000;             // tampon süresi dolsa da en az bu kadar kare tutulur
    const int tamponBoyu = 16384;
    const float takilmaCarpani = 2.5f;     // son 1 sn ortalamasının katı
    const float takilmaEsigiMs = 25f;      // ve bundan büyük
    const int takilmaIcinEnAzKare = 60;    // açılış yüklemesi takılma sayılmasın

    // Değerler (son hesaplama anındaki)
    public static float Fps { get; private set; }
    public static float OrtMs { get; private set; }
    public static float EnKotuMs { get; private set; }
    public static float Low1 { get; private set; }
    public static float Low01 { get; private set; }
    public static float CpuMs { get; private set; }
    public static float RenderMs { get; private set; }
    public static float GpuMs { get; private set; }

    // Takılma
    public static int TakilmaSayisi { get; private set; }
    public static float SonTakilmaZamani { get; private set; }   // Time.realtimeSinceStartup
    public static float SonTakilmaMs { get; private set; }
    public static event Action<float, float> Takilma;             // (zaman, kare ms)

    // Tampon
    static KareOlcer ornek;
    readonly float[] kareler = new float[tamponBoyu];   // halka tampon, sn
    readonly float[] siralama = new float[tamponBoyu];
    int bas, adet;
    float tamponToplami;

    // Hesap aralığı
    float aralikSuresi;
    int aralikKare;
    float ortalama1sn;

    // Kare zamanlamaları (FrameTimingManager)
    readonly FrameTiming[] zamanlama = new FrameTiming[1];
    double cpuToplam, renderToplam, gpuToplam;
    int zamanlamaSayisi;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla()
    {
        ornek = null;
        Fps = OrtMs = EnKotuMs = Low1 = Low01 = CpuMs = RenderMs = GpuMs = 0f;
        TakilmaSayisi = 0;
        SonTakilmaZamani = SonTakilmaMs = 0f;
        Takilma = null;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Kur()
    {
        if (ornek != null) return;
        var nesne = new GameObject("KareOlcer") { hideFlags = HideFlags.HideInHierarchy };
        DontDestroyOnLoad(nesne);
        ornek = nesne.AddComponent<KareOlcer>();
    }

    // Her kare
    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        if (dt <= 0f) return;

        Yaz(dt);
        ZamanlamaTopla();

        if (adet > takilmaIcinEnAzKare && ortalama1sn > 0f && dt > ortalama1sn * takilmaCarpani && dt * 1000f > takilmaEsigiMs)
        {
            TakilmaSayisi++;
            SonTakilmaZamani = Time.realtimeSinceStartup;
            SonTakilmaMs = dt * 1000f;
            Takilma?.Invoke(SonTakilmaZamani, SonTakilmaMs);
        }

        aralikSuresi += dt;
        aralikKare++;
        if (aralikSuresi >= hesapAraligi) Hesapla();
    }

    void Yaz(float dt)
    {
        int yeni = (bas + adet) % tamponBoyu;
        kareler[yeni] = dt;
        tamponToplami += dt;
        adet++;
        // Eski kareleri at: süre aşıldıysa ve en az kare sayısı korunuyorsa
        while ((tamponToplami > tamponSuresi && adet > enAzKare) || adet > tamponBoyu)
        {
            tamponToplami -= kareler[bas];
            bas = (bas + 1) % tamponBoyu;
            adet--;
        }
    }

    void ZamanlamaTopla()
    {
        FrameTimingManager.CaptureFrameTimings();
        if (FrameTimingManager.GetLatestTimings(1, zamanlama) < 1) return;
        cpuToplam += zamanlama[0].cpuMainThreadFrameTime;
        renderToplam += zamanlama[0].cpuRenderThreadFrameTime;
        gpuToplam += zamanlama[0].gpuFrameTime;
        zamanlamaSayisi++;
    }

    // 0,5 sn'de bir: özet değerler, sıralama ve düşük FPS
    void Hesapla()
    {
        Fps = aralikKare / aralikSuresi;
        aralikSuresi = 0f;
        aralikKare = 0;

        // Son 1 sn: ortalama ve en kötü kare (en yeniden geriye)
        float sure = 0f, enKotu = 0f;
        int n = 0;
        for (int i = adet - 1; i >= 0 && sure < 1f; i--)
        {
            float k = kareler[(bas + i) % tamponBoyu];
            sure += k;
            if (k > enKotu) enKotu = k;
            n++;
        }
        ortalama1sn = n > 0 ? sure / n : 0f;
        OrtMs = ortalama1sn * 1000f;
        EnKotuMs = enKotu * 1000f;

        // Tampondaki en yavaş %1 ve %0,1 kare
        for (int i = 0; i < adet; i++) siralama[i] = kareler[(bas + i) % tamponBoyu];
        Array.Sort(siralama, 0, adet);
        Low1 = DusukFps(Mathf.Max(1, adet / 100));
        Low01 = DusukFps(Mathf.Max(1, adet / 1000));

        // İşlemci ve ekran kartı (0,5 sn ortalaması; yoksa 0)
        if (zamanlamaSayisi > 0)
        {
            CpuMs = (float)(cpuToplam / zamanlamaSayisi);
            RenderMs = (float)(renderToplam / zamanlamaSayisi);
            GpuMs = (float)(gpuToplam / zamanlamaSayisi);
        }
        else CpuMs = RenderMs = GpuMs = 0f;
        cpuToplam = renderToplam = gpuToplam = 0.0;
        zamanlamaSayisi = 0;
    }

    // Sıralı dizinin en yavaş "sayi" karesinin ortalama süresinden FPS
    float DusukFps(int sayi)
    {
        if (adet == 0) return 0f;
        float toplam = 0f;
        for (int i = adet - sayi; i < adet; i++) toplam += siralama[i];
        float ort = toplam / sayi;
        return ort > 0f ? 1f / ort : 0f;
    }
}

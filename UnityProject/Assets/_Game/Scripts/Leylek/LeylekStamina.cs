using UnityEngine;

// Leyleğin staminası (KARARLAR "Stamina ve termik"): havuz 100; havada yalnızca kanat çırpma ve ileri itme harcar. Sayıların hesabı: aynı staminayla A, R2 ile hızlanıp burnu dikmekten ~2 kat çok yükseltir;
// süzülürken dolum, yüksekte sonsuz uçuşa yeten sınırın (alçalma / A verimi = 0,46/sn) altındadır (Oturum 54).
public class LeylekStamina : MonoBehaviour
{
    // Değerler
    [Header("Değerler")]
    public float havuz = 100f;
    [Tooltip("Tam güçte kanat çırpmanın saniye başına maliyeti; güç azken az harcar.")]
    public float cirpmaMaliyeti = 6.5f;
    [Tooltip("R2 ile hızlanırken saniye başına maliyet.")]
    public float itmeMaliyeti = 9f;
    [Tooltip("R2'nin gücü yarıya indikten sonra (30 m/s üstü) saniye başına maliyet.")]
    public float ustItmeMaliyeti = 4.5f;
    [Tooltip("Süzülürken saniye başına dolum.")]
    public float suzulmeDolumu = 0.25f;
    [Tooltip("Termikte ve yere yakın hızlı uçuşta saniye başına dolum.")]
    public float hizliDolum = 5f;
    [Tooltip("Stamina sıfırlanınca A ve R2 bu değere dolana kadar kilitlenir; gösterge o sürece kırmızıdır.")]
    public float kilitEsigi = 15f;
    [Tooltip("Gösterge bunun altında sarıdır; hareketler çalışmaya devam eder.")]
    public float sariEsigi = 15f;
    [Tooltip("Konunca boştan doluya geçen süre (sn).")]
    public float konmaDolumSuresi = 2f;

    // Durum
    // Fizzberry (Görev 7): harcanmaz, gösterge mordur
    [System.NonSerialized] public bool sinirsiz;
    public float Deger { get; private set; }
    public float Oran => havuz > 0f ? Deger / havuz : 0f;
    public bool Bos => Deger <= 0f;
    public bool Azaldi => Deger < sariEsigi;
    // Sıfırlandı; kilitEsigi'ne dolana kadar çırpılmaz ve itilmez
    public bool Kilitli { get; private set; }
    // Stamina yetmediği için yapılamayan son hareketin zamanı (gösterge kırmızı yanıp söner)
    public float SonYetersizZaman { get; private set; } = -10f;

    void Awake()
    {
        Deger = havuz;
    }

    // Harcama
    // Sıfırlanmadıysa son damlasına kadar kullanılır; sıfırlandıysa kilit açılana kadar beklenir
    public bool CirpmaYeter()
    {
        if (sinirsiz || !Kilitli) return true;
        SonYetersizZaman = Time.time;
        return false;
    }

    // gucluSure: geçen süre × çırpmanın gücü
    public bool CirpmaHarca(float gucluSure)
    {
        if (sinirsiz) return true;
        return Harca(cirpmaMaliyeti * gucluSure);
    }

    // ust: 0 tam güçte (30 m/s'ye kadar), 1 yarım güçte
    public bool ItmeHarca(float dt, float ust)
    {
        if (sinirsiz) return true;
        return Harca(Mathf.Lerp(itmeMaliyeti, ustItmeMaliyeti, ust) * dt);
    }

    bool Harca(float miktar)
    {
        if (Kilitli) { SonYetersizZaman = Time.time; return false; }
        Deger = Mathf.Max(0f, Deger - miktar);
        if (Deger <= 0f) Kilitli = true;
        return true;
    }

    // Dolum
    public void SuzulurkenDoldur(float dt, bool hizli) => Ekle((hizli ? hizliDolum : suzulmeDolumu) * dt);
    public void YerdeDoldur(float dt) => Ekle(havuz / Mathf.Max(0.01f, konmaDolumSuresi) * dt);
    public void Doldur()
    {
        Deger = havuz;
        Kilitli = false;
    }

    void Ekle(float miktar)
    {
        Deger = Mathf.Min(havuz, Deger + miktar);
        if (Deger >= Mathf.Min(kilitEsigi, havuz)) Kilitli = false;
    }
}

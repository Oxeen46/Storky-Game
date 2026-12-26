using UnityEngine;

// Leyleğin staminası (KARARLAR "Stamina ve termik"): havuz 100; havada yalnızca kanat vuruşu ve ileri itme harcar.
public class LeylekStamina : MonoBehaviour
{
    // Değerler
    [Header("Değerler")]
    public float havuz = 100f;
    public float vurusMaliyeti = 5f;
    [Tooltip("İleri itmenin saniye başına maliyeti.")]
    public float itmeMaliyeti = 9f;
    [Tooltip("İtme tavanının (18 m/s) üstünde ileri itmenin saniye başına maliyeti.")]
    public float yuksekHizItmeMaliyeti = 18.75f;
    [Tooltip("Süzülürken saniye başına dolum.")]
    public float suzulmeDolumu = 1f;
    [Tooltip("Konunca boştan doluya geçen süre (sn).")]
    public float konmaDolumSuresi = 2f;

    // Durum
    // Fizzberry (Görev 7): harcanmaz, gösterge mordur
    [System.NonSerialized] public bool sinirsiz;
    public float Deger { get; private set; }
    public float Oran => havuz > 0f ? Deger / havuz : 0f;
    public bool Bos => Deger <= 0f;
    // Gösterge renkleri vuruş maliyetine bağlıdır: kırmızıda bir vuruşluk bile kalmamıştır, sarıda en çok üç vuruş kalmıştır
    public bool Tukendi => Deger < vurusMaliyeti;
    public bool Azaldi => Deger < vurusMaliyeti * 3f;
    // Stamina yetmediği için yapılamayan son hareketin zamanı (gösterge kırmızı yanıp söner)
    public float SonYetersizZaman { get; private set; } = -10f;

    void Awake()
    {
        Deger = havuz;
    }

    // Harcama
    public bool VurusHarca()
    {
        if (sinirsiz) return true;
        // vuruş ancak tam maliyeti karşılanırsa yapılır
        if (Deger < vurusMaliyeti) { SonYetersizZaman = Time.time; return false; }
        Deger -= vurusMaliyeti;
        return true;
    }

    // yuksekHizOrani: 0 = itme tavanı ve altı, 1 = en yüksek hız
    public bool ItmeHarca(float dt, float yuksekHizOrani)
    {
        if (sinirsiz) return true;
        if (Deger <= 0f) { SonYetersizZaman = Time.time; return false; }
        float maliyet = yuksekHizOrani > 0f ? yuksekHizItmeMaliyeti : itmeMaliyeti;
        Deger = Mathf.Max(0f, Deger - maliyet * dt);
        return true;
    }

    // Dolum
    public void SuzulurkenDoldur(float dt) => Ekle(suzulmeDolumu * dt);
    public void YerdeDoldur(float dt) => Ekle(havuz / Mathf.Max(0.01f, konmaDolumSuresi) * dt);
    public void Doldur() => Deger = havuz;

    void Ekle(float miktar)
    {
        Deger = Mathf.Min(havuz, Deger + miktar);
    }
}

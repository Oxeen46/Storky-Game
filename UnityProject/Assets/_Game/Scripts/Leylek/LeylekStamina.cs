using UnityEngine;

// Leyleğin staminası (KARARLAR "Stamina ve termik"): havuz 100; havada yalnızca kanat vuruşu ve ileri itme harcar.
public class LeylekStamina : MonoBehaviour
{
    // Değerler
    [Header("Değerler")]
    public float havuz = 100f;
    [Tooltip("Tam güçte kanat çırpmanın saniye başına maliyeti; güç azken az harcar.")]
    public float cirpmaMaliyeti = 7f;
    [Tooltip("Gösterge bunun altında kırmızı, üç katının altında sarıdır.")]
    public float azEsigi = 5f;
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
    public bool Tukendi => Deger < azEsigi;
    public bool Azaldi => Deger < azEsigi * 3f;
    // Stamina yetmediği için yapılamayan son hareketin zamanı (gösterge kırmızı yanıp söner)
    public float SonYetersizZaman { get; private set; } = -10f;

    void Awake()
    {
        Deger = havuz;
    }

    // Harcama
    // Çırpmaya başlamak için en az bir kısa vuruşluk stamina ister
    public bool CirpmaYeter()
    {
        if (sinirsiz || Deger >= cirpmaMaliyeti * 0.3f) return true;
        SonYetersizZaman = Time.time;
        return false;
    }

    // gucluSure: geçen süre × çırpmanın gücü
    public bool CirpmaHarca(float gucluSure)
    {
        if (sinirsiz) return true;
        if (Deger <= 0f) { SonYetersizZaman = Time.time; return false; }
        Deger = Mathf.Max(0f, Deger - cirpmaMaliyeti * gucluSure);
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

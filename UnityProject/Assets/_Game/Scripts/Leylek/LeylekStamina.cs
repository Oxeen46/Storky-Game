using UnityEngine;

// Leyleğin staminası (KARARLAR "Stamina ve termik"): havuz 100; havada yalnızca kanat çırpma ve ileri itme harcar. Sayıların hesabı: aynı staminayla A, R2 ile hızlanıp burnu dikmekten ~2 kat çok yükseltir;
// süzülürken dolum, sonsuz uçuşa yeten sınırın (alçalma / A verimi = 0,46/sn) yarısından azdır (Oturum 54).
public class LeylekStamina : MonoBehaviour
{
    // Değerler
    [Header("Değerler")]
    public float havuz = 100f;
    [Tooltip("Tam güçte kanat çırpmanın saniye başına maliyeti; güç azken az harcar.")]
    public float cirpmaMaliyeti = 6.5f;
    [Tooltip("R2 ile hızlanırken saniye başına maliyet.")]
    public float itmeMaliyeti = 9f;
    [Tooltip("R2 en yüksek hızını yalnızca korurken saniye başına maliyet.")]
    public float seyirMaliyeti = 1.2f;
    [Tooltip("Süzülürken saniye başına dolum.")]
    public float suzulmeDolumu = 0.2f;
    [Tooltip("Termikte ve yere yakın hızlı uçuşta saniye başına dolum.")]
    public float hizliDolum = 5f;
    [Tooltip("Gösterge: kalan güç bu kadar saniyelik çırpmaya inince tam sarı (x) ve tam kırmızı (y); aralar yumuşak geçer.")]
    public Vector2 uyariSureleri = new Vector2(5.5f, 2.5f);
    [Tooltip("Konunca boştan doluya geçen süre (sn).")]
    public float konmaDolumSuresi = 2f;

    // Durum
    // Fizzberry (Görev 7): harcanmaz, gösterge mordur
    [System.NonSerialized] public bool sinirsiz;
    public float Deger { get; private set; }
    public float Oran => havuz > 0f ? Deger / havuz : 0f;
    public bool Bos => Deger <= 0f;
    // Kalan gücün çırpma süresi (sn): maliyet düşerse (emzik ödülü) uyarılar da geç gelir
    public float KalanSure => Deger / Mathf.Max(0.01f, cirpmaMaliyeti);
    public bool Azaldi => KalanSure < uyariSureleri.y;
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

    // gaz: 1 hızlanırken, 0 hızı korurken
    public bool ItmeHarca(float dt, float gaz)
    {
        if (sinirsiz) return true;
        if (Deger <= 0f) { SonYetersizZaman = Time.time; return false; }
        float maliyet = Mathf.Lerp(seyirMaliyeti, itmeMaliyeti, gaz * gaz);
        Deger = Mathf.Max(0f, Deger - maliyet * dt);
        return true;
    }

    // Dolum
    public void SuzulurkenDoldur(float dt, bool hizli) => Ekle((hizli ? hizliDolum : suzulmeDolumu) * dt);
    public void YerdeDoldur(float dt) => Ekle(havuz / Mathf.Max(0.01f, konmaDolumSuresi) * dt);
    public void Doldur() => Deger = havuz;

    void Ekle(float miktar)
    {
        Deger = Mathf.Min(havuz, Deger + miktar);
    }
}

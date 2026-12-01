using UnityEngine;

// Leyleğin staminası (KARARLAR "Stamina ve termik"): havuz 100; havada yalnızca kanat vuruşu ve ileri itme harcar.
public class LeylekStamina : MonoBehaviour
{
    // Değerler
    [Header("Değerler")]
    public float havuz = 100f;
    public float vurusMaliyeti = 10f;
    [Tooltip("İleri itmenin saniye başına maliyeti.")]
    public float itmeMaliyeti = 12f;
    [Tooltip("Süzülürken saniye başına dolum.")]
    public float suzulmeDolumu = 2f;
    [Tooltip("Konunca boştan doluya geçen süre (sn).")]
    public float konmaDolumSuresi = 2f;

    // Durum
    public float Deger { get; private set; }
    public float Oran => havuz > 0f ? Deger / havuz : 0f;
    public bool Bos => Deger <= 0f;

    void Awake()
    {
        Deger = havuz;
    }

    // Harcama
    public bool VurusHarca()
    {
        // vuruş ancak tam maliyeti karşılanırsa yapılır
        if (Deger < vurusMaliyeti) return false;
        Deger -= vurusMaliyeti;
        return true;
    }

    public bool ItmeHarca(float dt)
    {
        if (Deger <= 0f) return false;
        Deger = Mathf.Max(0f, Deger - itmeMaliyeti * dt);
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

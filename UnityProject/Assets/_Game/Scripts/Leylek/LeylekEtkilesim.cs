using UnityEngine;

// Leyleğin önündeki etkileşimi bulur ve tuşa basılınca çalıştırır. Leylek nesnesinde durur.
[RequireComponent(typeof(LeylekHareket), typeof(LeylekGiris))]
public class LeylekEtkilesim : MonoBehaviour
{
    // Alanında durulan etkileşim (yoksa null); HUD alttaki yazıyı buna göre gösterir
    public EtkilesimNoktasi Yakindaki { get; private set; }

    // Bağlantılar
    LeylekHareket leylek;
    LeylekGiris giris;
    LeylekModel model;

    void Awake()
    {
        leylek = GetComponent<LeylekHareket>();
        giris = GetComponent<LeylekGiris>();
        model = GetComponent<LeylekModel>();
    }

    void Update()
    {
        // Basış her karede okunur: uzakta basılan tuş bekleyip sonradan etkileşimi başlatmasın
        bool basildi = giris.EtkilesimTuket();
        Yakindaki = null;
        if (Time.timeScale <= 0f || leylek.AnlikDurum != LeylekHareket.Durum.Yerde) return;

        float enYakin = float.MaxValue;
        foreach (EtkilesimNoktasi n in EtkilesimNoktasi.Acik)
        {
            if (!n.Kullanilabilir || !n.Icinde(transform.position)) continue;
            float uzaklik = (n.SimgeKonumu - transform.position).sqrMagnitude;
            if (uzaklik >= enYakin) continue;
            enYakin = uzaklik;
            Yakindaki = n;
        }
        if (Yakindaki == null || !basildi) return;
        if (model != null && Yakindaki.GagaUzatir) model.Uzan();
        Yakindaki.Etkiles();
    }
}

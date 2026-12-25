using System.Collections.Generic;
using UnityEngine;

// Canlılar sahnesindeki yönetici: kameraya en yakın canlılar tam hareketli, sonrakiler donuk, çok uzaktakiler gizli olur
// (KARARLAR "Dünya"; ölçüler KARAKTERLER 1d). Görünen yürüyenler hep tam hareketlidir (donuk kayan kimse olmasın).
// Tur karelere yayılır (Oturum 45): önce uzaklıklar dilim dilim ölçülür, sonra yalnız görünenler sıralanır, düzeyi değişenler
// birkaçar birkaçar uygulanır. Yeni canlı gelince (açılış, iç mekândan çıkış) tur tek karede biter.
public class CanliYonetici : MonoBehaviour
{
    // Ayarlar
    const int enCokTam = 45, karedeOlculen = 70, karedeDegisen = 5;
    const float yakin = 50f, cevreUzakligi = 25f, atlama = 30f;     // kamera bir karede bu kadar yer değiştirirse ışınlanmıştır

    [Tooltip("Karakterlerin materyali ve kapıda solarken takılan eşi.")]
    public Material karakterMateryali, solanMateryal;

    // Durum
    static readonly List<Canli> hepsi = new List<Canli>();
    static readonly List<Canli> yakindakiler = new List<Canli>();
    static readonly List<Canli> gorunenler = new List<Canli>();
    static readonly List<Canli> cevre = new List<Canli>();
    sealed class Yakinlik : IComparer<Canli> { public int Compare(Canli a, Canli b) => a.oncelik.CompareTo(b.oncelik); }
    static readonly Yakinlik yakinOnce = new Yakinlik();
    static bool hemen;      // yeni gelen var: sıradaki aralık beklenmez
    int olculen, uygulanan;
    bool uyguluyor;
    Vector3 sonYer;
    Transform kamera;

    public static void Ekle(Canli c) { if (!hepsi.Contains(c)) hepsi.Add(c); hemen = true; }
    public static void Cikar(Canli c) => hepsi.Remove(c);
    public static IReadOnlyList<Canli> Hepsi => hepsi;
    public static List<Canli> Yakindakiler => yakindakiler;      // kameranın 50 m çevresinde yer değiştirenler

    void Awake()
    {
        if (solanMateryal == null) return;
        Canli.karakterMateryali = karakterMateryali;
        Canli.solanMateryal = solanMateryal;
    }

    public static List<Canli> Cevre => cevre;                    // Storky'nin çarpabileceği kadar yakındakiler (uçanlar hariç)

    void OnEnable()
    {
        olculen = 0;
        uyguluyor = false;
    }

    void Update()
    {
        if (kamera == null)
        {
            Camera k = Camera.main;
            if (k == null) return;
            kamera = k.transform;
        }
        Vector3 yer = kamera.position;
        if ((yer - sonYer).sqrMagnitude > atlama * atlama) hemen = true;
        sonYer = yer;
        if (hemen)
        {
            hemen = false;
            olculen = 0;
            Olc(int.MaxValue);
            Sec();
            Uygula(int.MaxValue);
        }
        else if (!uyguluyor)
        {
            if (Olc(karedeOlculen)) Sec();
        }
        else Uygula(karedeDegisen);
    }

    // Tur 1: uzaklıklar. Görünmeyecek kadar uzakta olan burada gizlenir. Liste bitince true
    bool Olc(int hak)
    {
        if (olculen == 0) gorunenler.Clear();
        Vector3 yer = kamera.position;
        int son = (int)System.Math.Min(hepsi.Count, (long)olculen + hak);
        for (; olculen < son; olculen++)
        {
            Canli c = hepsi[olculen];
            if (!c.gameObject.activeInHierarchy) continue;      // iç mekândayken dışarısı kapalıdır
            c.oncelik = Vector3.Distance(c.transform.position, yer);
            if (c.oncelik > c.gorunmeMesafesi) c.SeviyeVer(Canli.Duzey.Gizli, c.oncelik);
            else gorunenler.Add(c);
        }
        if (olculen < hepsi.Count) return false;
        olculen = 0;
        return true;
    }

    // Tur 2: görünenler yakından uzağa; en yakın 45'i ve yer değiştirenler tam hareketli
    void Sec()
    {
        gorunenler.Sort(yakinOnce);
        yakindakiler.Clear();
        cevre.Clear();
        int tam = 0;
        foreach (Canli c in gorunenler)
        {
            if (c == null || !c.gameObject.activeInHierarchy) continue;
            if (c.YerDegistirir && c.oncelik < yakin) yakindakiler.Add(c);
            if (c.oncelik < cevreUzakligi && !c.Ucan) cevre.Add(c);
            bool hareketli = c.YerDegistirir || tam < enCokTam;
            if (hareketli) tam++;
            c.verilecek = hareketli ? Canli.Duzey.Tam : Canli.Duzey.Donuk;
        }
        uygulanan = 0;
        uyguluyor = true;
    }

    // Tur 3: yalnız düzeyi değişenler; yakındakiler önce
    void Uygula(int hak)
    {
        for (; uygulanan < gorunenler.Count && hak > 0; uygulanan++)
        {
            Canli c = gorunenler[uygulanan];
            if (c != null && c.gameObject.activeInHierarchy && c.SeviyeVer(c.verilecek, c.oncelik)) hak--;
        }
        if (uygulanan >= gorunenler.Count) uyguluyor = false;
    }
}

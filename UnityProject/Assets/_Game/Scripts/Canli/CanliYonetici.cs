using System.Collections.Generic;
using UnityEngine;

// Canlılar sahnesindeki yönetici: kameraya en yakın canlılar tam hareketli, sonrakiler donuk, çok uzaktakiler gizli olur
// (KARARLAR "Dünya"; ölçüler KARAKTERLER 1d). Görünen yürüyenler hep tam hareketlidir (donuk kayan kimse olmasın).
public class CanliYonetici : MonoBehaviour
{
    // Ayarlar
    const int enCokTam = 45;
    const float aralik = 0.25f, yakin = 50f;

    // Durum
    static readonly List<Canli> hepsi = new List<Canli>();
    static readonly List<Canli> yakindakiler = new List<Canli>();
    static readonly System.Comparison<Canli> sirala = (a, b) => a.oncelik.CompareTo(b.oncelik);
    static bool hemen;      // yeni gelen var: sıradaki aralık beklenmez
    float sonraki;
    Transform kamera;

    public static void Ekle(Canli c) { if (!hepsi.Contains(c)) hepsi.Add(c); hemen = true; }
    public static void Cikar(Canli c) => hepsi.Remove(c);
    public static IReadOnlyList<Canli> Hepsi => hepsi;
    public static List<Canli> Yakindakiler => yakindakiler;      // kameranın 50 m çevresinde yer değiştirenler

    void Update()
    {
        if (!hemen && Time.unscaledTime < sonraki) return;
        sonraki = Time.unscaledTime + aralik;
        if (kamera == null)
        {
            Camera k = Camera.main;
            if (k == null) return;
            kamera = k.transform;
        }
        hemen = false;

        Vector3 yer = kamera.position;
        foreach (Canli c in hepsi) c.oncelik = Vector3.Distance(c.transform.position, yer);
        hepsi.Sort(sirala);
        yakindakiler.Clear();
        int tam = 0;
        foreach (Canli c in hepsi)
        {
            if (!c.gameObject.activeInHierarchy) continue;      // iç mekândayken dışarısı kapalıdır
            if (c.YerDegistirir && c.oncelik < yakin) yakindakiler.Add(c);
            if (c.oncelik > c.gorunmeMesafesi) { c.SeviyeVer(Canli.Duzey.Gizli, c.oncelik); continue; }
            bool hareketli = c.YerDegistirir || tam < enCokTam;
            if (hareketli) tam++;
            c.SeviyeVer(hareketli ? Canli.Duzey.Tam : Canli.Duzey.Donuk, c.oncelik);
        }
    }
}

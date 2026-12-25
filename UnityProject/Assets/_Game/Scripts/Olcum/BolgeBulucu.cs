using System;
using UnityEngine;

// Konuma en yakın harita noktasından ada ve bölge adını bulur (HaritaVeri.json).
// Veriyi HataBildirimi yükler (Yukle); hata bildirimi, ölçüm kaydı ve F2 bilgi ekranı aynı tabloyu kullanır.
public static class BolgeBulucu
{
    // Veri
    [Serializable] class NoktaVeri { public string ad; public string ada; public float x; public float z; }
    [Serializable] class Veri { public NoktaVeri[] noktalar; }

    static Veri veri;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => veri = null;

    public static void Yukle(TextAsset haritaVerisi)
    {
        if (haritaVerisi != null) veri = JsonUtility.FromJson<Veri>(haritaVerisi.text);
    }

    // Sorgular
    // "Ada / Bölge"; iç mekândaysa yer adı; veri yoksa boş
    public static string Bul(Vector3 p)
    {
        if (IcMekanGecisi.Iceride) return IcMekanGecisi.YerAdi;
        NoktaVeri en = EnYakin(p);
        return en == null ? "" : en.ada + " / " + en.ad;
    }

    public static string Ada(Vector3 p)
    {
        if (IcMekanGecisi.Iceride) return "";
        NoktaVeri en = EnYakin(p);
        return en == null ? "" : en.ada;
    }

    public static string Bolge(Vector3 p)
    {
        if (IcMekanGecisi.Iceride) return IcMekanGecisi.YerAdi;
        NoktaVeri en = EnYakin(p);
        return en == null ? "" : en.ad;
    }

    // Kayıttaki yer gibi, hep dışarıda olan bir konumun bölgesi
    public static string DunyaBolgesi(Vector3 p) => EnYakin(p)?.ad ?? "";

    static NoktaVeri EnYakin(Vector3 p)
    {
        if (veri == null || veri.noktalar == null) return null;
        NoktaVeri en = null;
        float enD = float.MaxValue;
        foreach (NoktaVeri n in veri.noktalar)
        {
            float dx = n.x - p.x, dz = n.z - p.z;
            float d = dx * dx + dz * dz;
            if (d < enD) { enD = d; en = n; }
        }
        return en;
    }
}

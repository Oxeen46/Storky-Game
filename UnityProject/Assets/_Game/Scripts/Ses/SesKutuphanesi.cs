using System;
using UnityEngine;

// Oyundaki efektlerin adları. Yeni ses: buraya eklenir, Editor/SesTarifleri.cs'ye tarifi yazılır, "Storky/Sesler" penceresinden üretilir.
// Kayıtlı varlıkta sıra numarası tutulur: araya değil, sona ekle.
public enum SesAdi
{
    MenuGezin, MenuOnay, MenuGeri, Sayac, Bildirim, Topla, Parilti, IsaretOdul, IsaretTamam, Olmadi,
    AdimSert, AdimYumusak, KanatVurus, Konma, Carpma, Damga, Pat, Kagit, Belirme, KundakAl,
    UcusRuzgari, TermikRuzgar, SuyaDusme, SuSicrama, SuSiyirma,
    MenuYumusak, Kaydirma, Ileri, KapiAc, KapiKapan, FrenKanat
}

// Efektlerin klipleri ve çalma ayarları. Klipler kodla üretilir (Editor/SesUretici.cs); düzeyler burada elle değiştirilebilir.
public class SesKutuphanesi : ScriptableObject
{
    [Serializable]
    public class Kayit
    {
        public SesAdi ad;
        [Tooltip("Çeşitler: art arda aynısı çalınmaz.")] public AudioClip[] klipler;
        [Range(0f, 1f)] public float duzey = 0.6f;
        [Tooltip("Her çalışta perde bu oran kadar oynar (0,04 = ±%4).")] [Range(0f, 0.2f)] public float perdeOynamasi = 0.04f;
        [Tooltip("Aynı ses bu süreden sık çalınmaz (sn).")] public float enAzAra = 0.05f;
        [NonSerialized] public int sonKlip = -1;
        [NonSerialized] public float sonZaman = -10f;
    }

    public Kayit[] sesler = { };

    public Kayit Bul(SesAdi ad)
    {
        foreach (Kayit k in sesler) if (k.ad == ad) return k;
        return null;
    }
}

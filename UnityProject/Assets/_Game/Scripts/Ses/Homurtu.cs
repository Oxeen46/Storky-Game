using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

// Bütün konuşmalar konuşan tubadır (Safa, Oturum 54; önce homurtuydu): balon ya da altyazı başına bir söz, kişiye sabit ses. Sözcük duyulmaz.
// Her sesin üç söyleyişi vardır (Ses/Araclar/konusan_tuba.py gerçek tuba kaydından üretir); her söyleyişin altı klibi sırayla: kısa, orta, uzun, soru, kızgın, şaşkın. Klip metnin boyuna ve noktalamasına göre seçilir.
public static class Homurtu
{
    // Kişi (metin anahtarındaki "kisi." ya da resimdeki "Yuz_" sonrası), sesi ve perdesi. Listede olmayan ortak erkek sesiyle konuşur
    static readonly Dictionary<string, (SesAdi ses, float perde)> kisiler = new Dictionary<string, (SesAdi, float)>(StringComparer.OrdinalIgnoreCase)
    {
        ["storky"] = (SesAdi.HomurtuStorky, 1f), ["omar"] = (SesAdi.HomurtuOmar, 1f), ["janice"] = (SesAdi.HomurtuJanice, 1f),
        ["simone"] = (SesAdi.HomurtuSimone, 1f), ["mufettis"] = (SesAdi.HomurtuKadin3, 0.95f), ["postaci"] = (SesAdi.HomurtuErkek, 1.06f),
        ["rakip"] = (SesAdi.HomurtuErkek3, 1f), ["baba"] = (SesAdi.HomurtuErkek, 0.97f), ["baba1"] = (SesAdi.HomurtuErkek2, 1f), ["baba2"] = (SesAdi.HomurtuErkek3, 0.94f),
        ["iskelemarti"] = (SesAdi.HomurtuErkek3, 1.08f), ["marti"] = (SesAdi.HomurtuErkek, 1.1f), ["yanki"] = (SesAdi.HomurtuErkek2, 0.88f), ["gus"] = (SesAdi.HomurtuErkek2, 0.95f),
        ["degirmenci"] = (SesAdi.HomurtuErkek2, 1.07f), ["yeniKurye"] = (SesAdi.HomurtuErkek3, 1.1f), ["percy"] = (SesAdi.HomurtuErkek, 1.08f), ["cormac"] = (SesAdi.HomurtuErkek2, 0.92f),
        ["guvercin"] = (SesAdi.HomurtuErkek3, 1.12f), ["liman"] = (SesAdi.HomurtuErkek2, 1.03f), ["bianchi"] = (SesAdi.HomurtuErkek, 0.93f),
        ["tubaci"] = (SesAdi.HomurtuOmar, 1.12f), ["kaptan"] = (SesAdi.HomurtuOmar, 0.95f), ["alder"] = (SesAdi.HomurtuOmar, 1.05f), ["rossi"] = (SesAdi.HomurtuOmar, 1.08f),
        ["timmyAnne"] = (SesAdi.HomurtuKadin, 1f), ["anne"] = (SesAdi.HomurtuKadin2, 0.96f), ["rosa"] = (SesAdi.HomurtuKadin2, 0.92f), ["lucia"] = (SesAdi.HomurtuKadin2, 1.04f),
        ["edna"] = (SesAdi.HomurtuKadin3, 0.9f), ["ordek"] = (SesAdi.HomurtuKadin3, 1.04f), ["anneOrdek"] = (SesAdi.HomurtuKadin3, 1.04f), ["kaz"] = (SesAdi.HomurtuKadin3, 0.97f),
        ["hoopla"] = (SesAdi.HomurtuKadin2, 1.08f), ["turist"] = (SesAdi.HomurtuKadin, 1.1f), ["gorevli"] = (SesAdi.HomurtuKadin, 1.02f),
        ["timmy"] = (SesAdi.HomurtuCocuk, 0.97f), ["arkadas"] = (SesAdi.HomurtuCocuk2, 0.97f), ["kiz"] = (SesAdi.HomurtuCocuk2, 1.03f), ["pip"] = (SesAdi.HomurtuCocuk, 0.92f),
        ["ev"] = (SesAdi.Nida, 0.95f), ["komsu"] = (SesAdi.Nida, 1f), ["yavru"] = (SesAdi.OrdekYavrusu, 0.95f), ["ordekYavrusu"] = (SesAdi.OrdekYavrusu, 1f),
    };
    static readonly HashSet<string> sessizler = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "not", "kuslar" };

    // Çizgi romanda yüzü yazılmamış balonların sahibi (açılış)
    static readonly Dictionary<string, string> yuzsuzler = new Dictionary<string, string>
    {
        ["cr.acilis.2"] = "anne", ["cr.acilis.3"] = "kiz", ["cr.acilis.5"] = "anne", ["cr.acilis.6"] = "anne", ["cr.acilis.7"] = "kiz", ["cr.acilis.8"] = "anne",
        ["cr.acilis.19"] = "storky", ["cr.acilis.20"] = "storky", ["cr.acilis.21"] = "storky",
    };

    // Tuba sesleri beğenilmedi; yeni konuşma sesleri gelene kadar kişiler sessizdir, yalnız ördek yavruları duyulur (Safa, Oturum 54)
    static readonly bool kisiSesleriAcik = false;

    const string kisiEki = "kisi.", yuzEki = "Yuz_";
    static readonly int[] yedek = { 1, 2, 1, 0, 5, 4 };     // aynı klip art arda gelince bunun yerine çalan
    static readonly Regex etiket = new Regex("<[^>]*>");
    static SesAdi sonSes;
    const int klipSayisi = 6, soyleyis = 3;
    static int sonKlip = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => sonKlip = -1;

    // kisi: metin anahtarı ("kisi.omar"); metin: ekranda görünen yazı
    public static void Soyle(string kisi, string metin, bool menu = false, float gecikme = 0f)
    {
        if (string.IsNullOrEmpty(metin)) return;
        if (kisi != null && kisi.StartsWith(kisiEki, StringComparison.Ordinal)) kisi = kisi.Substring(kisiEki.Length);
        if (kisi != null && sessizler.Contains(kisi)) return;
        metin = etiket.Replace(metin, "").Trim();
        if (!Regex.IsMatch(metin, @"\p{L}")) return;        // "..." sessizdir
        (SesAdi ses, float perde) = kisi != null && kisiler.TryGetValue(kisi, out var bulunan) ? bulunan : (SesAdi.HomurtuErkek, 1f);
        if (!kisiSesleriAcik && ses != SesAdi.OrdekYavrusu) return;

        int boy = metin.Length, klip = metin.Contains("?!") || boy < 8 && metin.EndsWith("-") ? 5 : metin.EndsWith("?") ? 3 : metin.EndsWith("!") ? boy < 14 ? 5 : 4 : boy < 24 ? 0 : boy < 65 ? 1 : 2;
        if (ses == SesAdi.Nida || ses == SesAdi.OrdekYavrusu) { if (ses == sonSes && klip == sonKlip) klip = yedek[klip]; }
        else
        {
            // Aynı söyleyiş art arda gelmez
            int no = UnityEngine.Random.Range(0, soyleyis);
            if (ses == sonSes && klip + no * klipSayisi == sonKlip) no = (no + 1) % soyleyis;
            klip += no * klipSayisi;
        }
        sonSes = ses;
        sonKlip = klip;
        SesCalar.Konus(ses, klip, perde, Mathf.Clamp(0.8f + boy * 0.05f, 1.1f, 4.5f), menu, gecikme);
    }

    // Çizgi roman balonu
    public static void Balon(CizgiRomanVerisi.Yazi y, float gecikme)
    {
        if (y.tur != CizgiRomanVerisi.YaziTuru.Konusma && y.tur != CizgiRomanVerisi.YaziTuru.Bagirma) return;
        string kisi = y.yuz != null ? y.yuz.name.Replace(yuzEki, "") : yuzsuzler.TryGetValue(y.metin, out string k) ? k : null;
        Soyle(kisi, Metinler.Al(y.metin), true, gecikme);
    }
}

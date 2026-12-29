using System.Collections.Generic;
using UnityEngine;

// Yere göre değişen ortam: deniz, kıyı, liman, kır, kasabalar, kanyon, kale, fabrika, gece. Aynı anda biri açıktır, geçişler yumuşaktır.
// Ayrıca nehirler, parklarda oynayan çocuklar, avludaki kreş, çevredeki kuşlar ve sabah horozu. Yerler DunyaPlani.json ve HaritaVeri.json'dandır.
public partial class OrtamSesleri
{
    // Yerler: x, z, yarıçap (m)
    static readonly Vector3[] limanlar = { new Vector3(-2415f, -380f, 110f), new Vector3(2158f, -156f, 120f) };
    static readonly Vector3[] kusKasabasi = { new Vector3(-2807f, -76f, 130f), new Vector3(-2823f, 60f, 120f) };
    static readonly Vector3[] villamar = { new Vector3(2254f, 132f, 150f), new Vector3(2582f, 4f, 170f), new Vector3(2814f, -52f, 150f), new Vector3(2518f, 380f, 130f), new Vector3(2438f, -332f, 130f) };
    static readonly Vector3 kanyon = new Vector3(-3130f, -1194f, 310f), kale = new Vector3(-1765f, 1015f, 85f), fabrika = new Vector3(-2560f, 320f, 130f);
    static readonly Vector2[] kusNehri = { new Vector2(-3170f, -120f), new Vector2(-3000f, -200f), new Vector2(-2760f, -230f), new Vector2(-2540f, -250f), new Vector2(-2370f, -320f) };
    static readonly Vector2[] villaNehri = { new Vector2(2820f, 120f), new Vector2(2760f, -80f), new Vector2(2740f, -300f), new Vector2(2720f, -560f) };
    static readonly Vector2[] oyunYerleri =
    {
        new Vector2(-2502f, 6f), new Vector2(-2937f, -153f), new Vector2(-2881f, 390f), new Vector2(2144f, 345f), new Vector2(2117f, 239f), new Vector2(2469f, -75f),
        new Vector2(2516f, 140f), new Vector2(2685f, -190f), new Vector2(2904f, -78f), new Vector2(2222f, -228f), new Vector2(2742f, -484f),
    };
    static readonly Vector3 kres = new Vector3(-2505f, 11f, 270f);

    // Ayarlar
    const float kiyiUzakligi = 45f, kararSuresi = 0.7f, avluPayi = 0.45f, firtinaPayi = 0.35f;
    static readonly Vector2 kusAraligi = new Vector2(5f, 13f);

    // Durum
    readonly Dictionary<SesAdi, AudioSource> yataklar = new Dictionary<SesAdi, AudioSource>();
    SesAdi? yatak, aday;
    float adayAni, yatakDuzeyi = 1f, sonrakiKus;
    SurenSes nehir, cocuklar;
    SurenSes[] bebekler;
    GunSaati.Vakit? oncekiVakit;

    // Saniyede birkaç kez: hangi yatak çalmalı, yere bağlı sesler nerede durmalı
    void BolgeBak()
    {
        Transform s = Canli.Storky;
        if (s == null) return;
        SesAdi? yeni = YatakSec(s.position, out float duzey);
        if (yeni != aday) { aday = yeni; adayAni = Time.time; }
        if (aday != yatak && (yatak == null || IcMekanGecisi.Iceride || Time.time - adayAni >= kararSuresi)) yatak = aday;
        if (yatak == aday) yatakDuzeyi = duzey;

        Horoz();
        bool disarida = !IcMekanGecisi.Iceride;
        Yerlestir(ref nehir, SesAdi.Nehir, 55f, disarida ? NehirYeri(s.position) : null);
        Yerlestir(ref cocuklar, SesAdi.CocukOyunu, 60f, disarida && GunSaati.Simdi == GunSaati.Vakit.Gunduz ? OyunYeri(s.position) : null);
        Kres(disarida);
        Kuslar(disarida);
    }

    // Yatak
    static bool Icinde(Vector3 p, Vector3 yer) => (p.x - yer.x) * (p.x - yer.x) + (p.z - yer.y) * (p.z - yer.y) < yer.z * yer.z;
    static bool Icinde(Vector3 p, Vector3[] yerler) { foreach (Vector3 y in yerler) if (Icinde(p, y)) return true; return false; }

    static SesAdi? YatakSec(Vector3 p, out float duzey)
    {
        duzey = 1f;
        if (IcMekanGecisi.Iceride) return IcMekanGecisi.SahneAdi.StartsWith("Fabrika", System.StringComparison.Ordinal) ? SesAdi.OrtamFabrika : (SesAdi?)null;
        if (StorkySesleri.RuzgarPayi < 1f) duzey = firtinaPayi;     // fırtınada yağmur ve rüzgâr öndedir
        bool kara = KaraMi(p), kiyida = false;
        for (int i = 0; i < 4 && !kiyida; i++) kiyida = KaraMi(p + Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * kiyiUzakligi) != kara;
        if (Icinde(p, limanlar)) return SesAdi.OrtamLiman;
        if (Icinde(p, kanyon) && kara) return SesAdi.OrtamKanyon;
        if (Icinde(p, kale) && kara) return SesAdi.OrtamKale;
        if (kiyida) return SesAdi.OrtamKiyi;
        if (!kara) return SesAdi.OrtamDeniz;
        if (Icinde(p, fabrika)) { duzey *= avluPayi; return SesAdi.OrtamFabrika; }
        if (GunSaati.Simdi == GunSaati.Vakit.Gece) return SesAdi.OrtamGece;
        return Icinde(p, kusKasabasi) ? SesAdi.OrtamKusKasabasi : Icinde(p, villamar) ? SesAdi.OrtamVillamar : SesAdi.OrtamKir;
    }

    // Serbest uçuşta bu yere yakışan müzik: kasabaların üstünde kendi parçaları, yüksekte ve açık denizde geniş parça
    public static MuzikCalar.Parca MuzikYeri(Vector3 p)
    {
        if (p.y > 130f) return MuzikCalar.Parca.AcikDeniz;
        if (Icinde(p, kusKasabasi) || Icinde(p, fabrika)) return MuzikCalar.Parca.Featherby;
        if (Icinde(p, villamar)) return MuzikCalar.Parca.Villamar;
        if (KaraMi(p)) return MuzikCalar.Parca.Gezinti;
        for (int i = 0; i < 4; i++) if (KaraMi(p + Quaternion.Euler(0f, i * 90f, 0f) * Vector3.forward * 150f)) return MuzikCalar.Parca.Gezinti;
        return MuzikCalar.Parca.AcikDeniz;
    }

    // Altında deniz yüzünün üstünde bir şey var mı (su yüzeyi sayılmaz)
    static bool KaraMi(Vector3 p) => Physics.Raycast(new Vector3(p.x, 300f, p.z), Vector3.down, 299.7f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore);

    // Yükselince yatak söner, yerini yüksek hava alır
    void Yataklar(float yukseklik)
    {
        if (yatak is SesAdi y && !yataklar.ContainsKey(y)) yataklar[y] = SesCalar.Dongu(y, transform);
        foreach (KeyValuePair<SesAdi, AudioSource> k in yataklar)
            SesCalar.Ayarla(k.Value, k.Key, k.Key == yatak ? yatakDuzeyi * (1f - yukseklik) : 0f, 1f, SesCalar.Duzey(k.Key) * (IcMekanGecisi.Iceride ? 4f : 1f));
    }

    void YataklariSustur()
    {
        foreach (AudioSource s in yataklar.Values) SesCalar.Sustur(s);
    }

    // Yere bağlı sürenler: en yakın noktaya taşınır, yer yoksa susar
    void Yerlestir(ref SurenSes s, SesAdi ad, float menzil, Vector3? yer)
    {
        if (yer == null) { if (s != null) s.duzey = 0f; return; }
        if (s == null) s = SurenSes.Kur(transform, yer.Value, ad, menzil);
        s.transform.position = yer.Value;
        s.duzey = 1f;
    }

    static Vector3? NehirYeri(Vector3 p)
    {
        Vector2 q = new Vector2(p.x, p.z), en = default;
        float enAz = 80f * 80f;
        foreach (Vector2[] n in new[] { kusNehri, villaNehri })
            for (int i = 0; i + 1 < n.Length; i++)
            {
                Vector2 ab = n[i + 1] - n[i], c = n[i] + ab * Mathf.Clamp01(Vector2.Dot(q - n[i], ab) / ab.sqrMagnitude);
                if ((q - c).sqrMagnitude < enAz) { enAz = (q - c).sqrMagnitude; en = c; }
            }
        return enAz < 80f * 80f ? new Vector3(en.x, 4f, en.y) : (Vector3?)null;
    }

    static Vector3? OyunYeri(Vector3 p)
    {
        foreach (Vector2 y in oyunYerleri)
            if ((new Vector2(p.x, p.z) - y).sqrMagnitude < 90f * 90f)
                return Physics.Raycast(new Vector3(y.x, 300f, y.y), Vector3.down, out RaycastHit h, 300f, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.point + Vector3.up : new Vector3(y.x, 5f, y.y);
        return null;
    }

    // Kreşte dört bebek ağlar; her on emzikte biri susar
    void Kres(bool disarida)
    {
        if (bebekler == null)
        {
            if (!disarida || SesCalar.Uzaklik(kres) > 60f) return;
            bebekler = new SurenSes[4];
            for (int i = 0; i < bebekler.Length; i++) bebekler[i] = SurenSes.Kur(transform, kres + new Vector3(i % 2 * 3f, 0f, i / 2 * 3f), SesAdi.BebekAglama, 45f, 0f, i);
        }
        int susan = OyunKaydi.EmzikSayisi / 10;
        for (int i = 0; i < bebekler.Length; i++) bebekler[i].duzey = disarida && i >= susan ? 0.55f : 0f;
    }

    // Çevredeki martı, güvercin ve ördeklerden biri arada bir ses çıkarır
    static SesAdi? KusSesi(string ad) =>
        ad.StartsWith("Marti", System.StringComparison.Ordinal) ? SesAdi.MartiSesi : ad.StartsWith("Guvercin", System.StringComparison.Ordinal) ? SesAdi.GuvercinGu :
        ad.StartsWith("Ordek0", System.StringComparison.Ordinal) ? SesAdi.OrdekVak : (SesAdi?)null;

    void Kuslar(bool disarida)
    {
        if (Time.time < sonrakiKus) return;
        sonrakiKus = Time.time + Random.Range(kusAraligi.x, kusAraligi.y);
        if (!disarida || Diyalog.Acik || GunSaati.Simdi == GunSaati.Vakit.Gece) return;
        Canli secilen = null;
        int n = 0;
        foreach (Canli c in CanliYonetici.Hepsi)
            if (c != null && c.isActiveAndEnabled && KusSesi(c.name) != null && SesCalar.Uzaklik(c.transform.position) < 40f && Random.Range(0, ++n) == 0) secilen = c;
        if (secilen != null) SesCalar.CalYer(KusSesi(secilen.name).Value, secilen.BasYeri, 45f);
    }

    // Geceden sabaha geçince horoz öter; Wake-Up Call bittiyse sesi kısıktır
    void Horoz()
    {
        GunSaati.Vakit simdi = GunSaati.Simdi;
        if (oncekiVakit == GunSaati.Vakit.Gece && simdi != GunSaati.Vakit.Gece && !IcMekanGecisi.Iceride)
            SesCalar.Cal(OyunKaydi.YanBitti(2) ? SesAdi.HorozFisilti : SesAdi.Horoz, 0.6f, gecikme: 1.5f);
        oncekiVakit = simdi;
    }
}

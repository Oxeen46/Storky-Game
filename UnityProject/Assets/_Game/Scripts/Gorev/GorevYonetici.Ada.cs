using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Keşif adalarının yan görevleri (13-16). Her biri üç bölüm, tek işte art arda oynanır; yanılınca yalnızca
// o bölümün küçük adımı tekrarlanır.
public partial class GorevYonetici
{
    // Ayarlar: The Fort Ghost
    [Header("Ada görevleri")]
    [SerializeField] float kemerPeriyodu = 4f;
    [SerializeField] float kemerAcikSuresi = 2.2f;
    [SerializeField] int konserHalkaSayisi = 24;
    [SerializeField] float konserVurusu = 0.9f;
    [SerializeField, Range(0f, 1f)] float konserGecme = 0.6f;

    // Ayarlar: Echo Rocks, Message in a Bottle, The Miller's Birds
    [SerializeField] float gusYolHizi = 14f;
    [SerializeField] float gusBeklemeSuresi = 12f;
    [SerializeField] float haritaToplamaYaricapi = 4.5f;
    [SerializeField] float xKonmaYaricapi = 4.5f;
    [SerializeField] int kusSayisi = 40;
    [SerializeField] float kanatCarpmaPayi = 1.1f;
    [SerializeField] int gecisteInenKus = 9;

    // Yerler: Rookstone Fort
    static readonly Vector3 martiIskelesi = new Vector3(-1750f, 4f, 856f);
    static readonly Vector3 kislaYeri = new Vector3(-1822f, 30f, 998f), avluYeri = new Vector3(-1778f, 30f, 1020f), salonYeri = new Vector3(-1704f, 30f, 999f);
    static readonly Vector3 kuleYeri = new Vector3(-1730f, 29f, 1045f), sahneTubacisi = new Vector3(-1717.2f, 30f, 1040.95f);
    static readonly Vector3[] kemerYerleri = { new Vector3(-1800f, 0f, 1065f), new Vector3(-1773f, 0f, 1065f), new Vector3(-1746f, 0f, 1065f) };

    // Yerler: Twisty Canyon
    static readonly Vector3[] yankiKayalari = { new Vector3(-2988f, 42f, -1030f), new Vector3(-3320f, 48f, -1052f), new Vector3(-2958f, 29f, -1320f) };
    static readonly Vector3 kanyonOrtasi = new Vector3(-3130f, 35f, -1190f);
    static readonly Vector2[] kanyonHatti =
    {
        new Vector2(-3370f, -1228f), new Vector2(-3310f, -1234f), new Vector2(-3250f, -1256f), new Vector2(-3205f, -1269f), new Vector2(-3160f, -1235f), new Vector2(-3130f, -1190f),
        new Vector2(-3100f, -1145f), new Vector2(-3055f, -1112f), new Vector2(-3010f, -1124f), new Vector2(-2950f, -1146f), new Vector2(-2890f, -1152f),
    };

    // Yerler: Sunny Lagoon
    static readonly Vector3 haritaSutunu = new Vector3(798f, 3f, -760f);
    static readonly Vector3 batiYigini = new Vector3(604f, 2f, -956f), doguYigini = new Vector3(682f, 1f, -968f);
    static readonly Vector3 sandikYeri = new Vector3(400f, 1f, -848f);
    static readonly Vector3 plajBariYeri = new Vector3(624f, 2f, -687f);

    // Yerler: Windmill Knoll
    static readonly Vector3 kanatGobegi = new Vector3(2350f, 45.35f, 1205.65f), degirmenTepesi = new Vector3(2350f, 51.6f, 1210f);
    static readonly Vector2 tarlaOrtasi = new Vector2(2400f, 1095f);
    static readonly Vector2[] degirmenYolu = { new Vector2(2350f, 985f), new Vector2(2430f, 1045f), new Vector2(2472f, 1140f), new Vector2(2432f, 1238f), new Vector2(2362f, 1220f) };

    // Kayıt
    void AdalariEkle(List<Is> l)
    {
        l.Add(new Is { no = 13, tur = IsTuru.Ada, kisi = "Marti04", yer = martiIskelesi, ad = "kisi.iskelemarti", acilis = 2, tanis = KaleTanis, oyun = KaleOyunu, kalici = KaleKalici });
        l.Add(new Is { no = 14, tur = IsTuru.Ada, kisi = "Ibibik01", acilis = 3, tanis = YankiTanis, oyun = YankiOyunu, kalici = YankiKalici });
        l.Add(new Is { no = 15, tur = IsTuru.Ada, kisi = "Marti02", ad = "kisi.kaptan", acilis = 2, tanis = SiseTanis, oyun = SiseOyunu, kalici = SiseKalici });
        l.Add(new Is { no = 16, tur = IsTuru.Ada, kisi = "Horoz01", ad = "kisi.degirmenci", acilis = 2, tanis = DegirmenTanis, oyun = DegirmenOyunu, kalici = DegirmenKalici });
    }

    // ---- Ortak ----

    IEnumerator AdaBolumu(int no, int bolum)
    {
        // İlk bölümde önce işin adı okunsun
        yield return new WaitForSeconds(bolum == 1 ? 2.5f : 0.6f);
        ekran.Bildir("yan.ada.bolum", "yan." + no + ".b" + bolum, bolum);
    }

    // Görevin ipucu satırı; null kapatır
    void AdaIpucu(string anahtar)
    {
        gorevYazisi = anahtar;
        yaziBitis = float.MaxValue;
    }

    T AdaBileseni<T>(string ad, Transform ust = null) where T : Component
    {
        var g = new GameObject(ad);
        g.transform.SetParent(ust != null ? ust : gecici, false);
        return g.AddComponent<T>();
    }

    static readonly string[] suruKuslari = { "Serce01", "Kizilgerdan01", "Calikusu01" };

    AdaSuru AdaSurusu(string ad, float olcu = 1.15f, Transform ust = null)
    {
        AdaSuru s = AdaBileseni<AdaSuru>(ad, ust);
        s.olcu = olcu;
        s.kalip = i => Koy(suruKuslari[i % suruKuslari.Length], s.transform.position, 0f);
        return s;
    }

    // Görev bitince ya da bırakılınca çalışır
    void AdaGeri(System.Action geriAl) => AdaBileseni<AdaGeriAl>("GeriAl").geriAl = geriAl;

    MeshRenderer AdaParca(Transform ust, Mesh orgu, Vector3 yer, Vector3 olcek, Color renk)
    {
        MeshRenderer r = AdaSekil.Ciz(ust, "Parca", orgu, halkaMalzemesi, renk);
        r.transform.position = yer;
        r.transform.localScale = olcek;
        return r;
    }

    static float AdaYonu(Vector3 nereden, Vector3 nereye)
    {
        Vector3 d = nereye - nereden;
        return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
    }

    // ---- 13: The Fort Ghost ----

    IEnumerator KaleTanis(Canli veren)
    {
        yield return Konus(false, (null, "yan.13.a1"), (veren, "yan.13.s1"));
    }

    IEnumerator KaleOyunu(Canli veren)
    {
        Sakla(SahnedeBul("PipKuzen01"));
        Vector3 salon = Zemin(salonYeri);
        GameObject tubaci = Koy("PipKuzen01", salon, 270f);
        Canli muzisyen = tubaci.GetComponent<Canli>();
        if (muzisyen != null) AdVer(muzisyen, "kisi.tubaci");
        KaleCalgi(tubaci);
        tubaci.SetActive(false);

        AdaNota nota = AdaBileseni<AdaNota>("TubaSesi");
        nota.malzeme = halkaMalzemesi;
        nota.dinleyen = leylek.transform;
        nota.ses = SesAdi.TubaInleme;
        nota.sesMenzili = 220f;

        // Bölüm 1: sesin izini sür
        Vector3[] duraklar = { Zemin(kislaYeri), Zemin(avluYeri), salon };
        nota.transform.position = duraklar[0] + Vector3.up * 2.5f;
        yield return AdaBolumu(13, 1);
        for (int i = 0; i < duraklar.Length; i++)
        {
            nota.transform.position = duraklar[i] + Vector3.up * 2.5f;
            if (i == 2) tubaci.SetActive(true);
            while (true)
            {
                if (!Serbest) { yield return null; continue; }
                if (Gec()) { TestYerde(Zemin(duraklar[i] + Vector3.forward * 3f)); break; }
                Vector3 d = leylek.transform.position - duraklar[i];
                ekran.HedefVer("yan.13.h.ara", null, i + 1);
                ekran.GostergeVer(1f - Mathf.Clamp01(d.magnitude / nota.menzil), "yan.13.h.tuba");
                if (Yatay(d) < 7f && Mathf.Abs(d.y) < 10f) break;
                yield return null;
            }
            if (i < 2) ekran.Altyazi("kisi.storky", "yan.13.h.kacti" + (i + 1), 3.5f);
        }
        ekran.GostergeVer(null);
        nota.sus = true;
        nota.ses = SesAdi.TubaNota;
        nota.sesMenzili = 600f;
        yield return KonusmayaGit(muzisyen, "yan.13.h.tubaci");
        yield return Konus(false, new[]
        {
            new Diyalog.Satir(null, muzisyen, "kisi.storky", "yan.13.s2"),
            new Diyalog.Satir(muzisyen, null, "kisi.tubaci", "yan.13.s3"),
            new Diyalog.Satir(null, muzisyen, "kisi.storky", "yan.13.s4"),
            new Diyalog.Satir(muzisyen, null, "kisi.tubaci", "yan.13.s5"),
            new Diyalog.Satir(null, muzisyen, "kisi.storky", "yan.13.s6"),
        });
        KaleCalgi(tubaci);

        // Bölüm 2: açılan kemerler
        yield return AdaBolumu(13, 2);
        yield return KaleKemerleri(nota);

        // Bölüm 3: konser
        yield return AdaBolumu(13, 3);
        yield return KaleKonseri(nota, tubaci);

        // Konserden sonra avluda
        Vector3 martiAvlu = Zemin(new Vector3(-1772f, 30f, 1012f)), tubaAvlu = Zemin(new Vector3(-1767f, 30f, 1016f)), storkyAvlu = Zemin(new Vector3(-1771f, 30f, 1007f));
        Canli marti = null;
        yield return Kararma(() =>
        {
            tubaci.transform.SetPositionAndRotation(tubaAvlu, Quaternion.Euler(0f, AdaYonu(tubaAvlu, martiAvlu), 0f));
            GameObject m = Koy("Marti04", martiAvlu, AdaYonu(martiAvlu, tubaAvlu));
            KalePamuk(m);
            marti = m.GetComponent<Canli>();
            if (marti != null) AdVer(marti, "kisi.iskelemarti");
            nota.transform.position = tubaAvlu + Vector3.up * 2f;
            StorkyKoy(storkyAvlu, AdaYonu(storkyAvlu, (martiAvlu + tubaAvlu) * 0.5f));
        });
        KaleCalgi(tubaci);
        yield return KonusmayaGit(marti, "yan.13.h.marti");
        yield return Konus(false, (marti, "yan.13.s7"), (muzisyen, "yan.13.s8"));
    }

    static void KaleCalgi(GameObject tubaci)
    {
        if (tubaci.TryGetComponent(out Koylu k)) k.DurusVer("Calgi");
    }

    IEnumerator KaleKemerleri(AdaNota nota)
    {
        AdaKemer kemer = AdaBileseni<AdaKemer>("Kemerler");
        kemer.periyot = kemerPeriyodu;
        kemer.acikSure = kemerAcikSuresi;
        Color tas = new Color(0.55f, 0.52f, 0.47f);
        var halkalar = new HalkaYolu.Halka[kemerYerleri.Length];
        for (int i = 0; i < kemerYerleri.Length; i++)
        {
            Vector3 taban = Ust(kemerYerleri[i].x, kemerYerleri[i].z);
            var kok = new GameObject("Kemer" + i).transform;
            kok.SetParent(gecici, false);
            kok.SetPositionAndRotation(taban, Quaternion.Euler(0f, 90f, 0f));
            // Ayaklar ve lento süs: çarpışması yoktur
            AdaParca(kok, AdaSekil.Kutu, kok.TransformPoint(new Vector3(-3.6f, 3.8f, 0f)), new Vector3(1.2f, 7.6f, 1.2f), tas);
            AdaParca(kok, AdaSekil.Kutu, kok.TransformPoint(new Vector3(3.6f, 3.8f, 0f)), new Vector3(1.2f, 7.6f, 1.2f), tas);
            AdaParca(kok, AdaSekil.Kutu, kok.TransformPoint(new Vector3(0f, 8.1f, 0f)), new Vector3(8.4f, 1f, 1.2f), tas);
            for (int s = -1; s <= 1; s += 2)
            {
                var mentese = new GameObject("Mentese").transform;
                mentese.SetParent(kok, false);
                mentese.localPosition = new Vector3(3f * s, 0f, 0f);
                var kanat = new GameObject("Kanat").transform;
                kanat.SetParent(mentese, false);
                kanat.localPosition = new Vector3(-1.5f * s, 0f, 0f);
                kanat.localRotation = Quaternion.Euler(0f, 180f, 0f);
                GameObject kapak = Koy("KemerKapagi01", kanat.position, 270f);
                kapak.transform.SetParent(kanat, true);
                kanat.localScale = new Vector3(0.5f, 1f, 1f);
                foreach (Collider c in kapak.GetComponentsInChildren<Collider>()) c.enabled = false;
                kemer.Ekle(mentese, s);
            }
            halkalar[i] = new HalkaYolu.Halka(taban + Vector3.up * 3.7f, 90f, 2.9f);
        }
        HalkaYolu yol = AdaBileseni<HalkaYolu>("KemerHalkalari");
        yol.halkalar = halkalar;
        yol.malzeme = halkaMalzemesi;
        yol.gecildi = (no, oldu) =>
        {
            if (!kemer.Acik)
            {
                yol.Sifirla(no);
                ekran.Altyazi("kisi.storky", "yan.13.h.kapali", 3f);
            }
        };
        nota.sus = true;
        kemer.caldi = nota.Cal;

        string vurus = Metinler.Al("yan.13.h.vurus");
        while (!yol.Bitti)
        {
            if (!Serbest) { yield return null; continue; }
            HedefGoster("yan.13.h.kemer", yol.Siradaki, 3f, 0f, yol.No, halkalar.Length);
            if (Gec()) yol.TestBitir();
            ekran.GostergeVer(kemer.Acik ? 1f - kemer.Evre / kemerAcikSuresi : 0f, "yan.13.h.kapak");
            ekran.DunyaYazisi(0, kemer.Evre < 1f ? yol.Siradaki + Vector3.up * 6f : (Vector3?)null, vurus);
            yield return null;
        }
        ekran.DunyaYazisi(0, null);
        ekran.GostergeVer(null);
        HedefKapat();
        yield return new WaitForSeconds(1f);
        kemer.caldi = null;
    }

    IEnumerator KaleKonseri(AdaNota nota, GameObject tubaci)
    {
        Vector3 tepe = Ust(kuleYeri.x, kuleYeri.z);
        float taban = Zemin(avluYeri).y;
        yield return Kararma(() =>
        {
            tubaci.transform.SetPositionAndRotation(tepe, Quaternion.Euler(0f, 270f, 0f));
            nota.transform.position = tepe + Vector3.up * 2.5f;
        });
        KaleCalgi(tubaci);

        // Kulenin çevresinde, batıdan kuzeye dönen halkalar
        var halkalar = new HalkaYolu.Halka[konserHalkaSayisi];
        for (int i = 0; i < halkalar.Length; i++)
        {
            float a = -90f + i * 30f, r = a * Mathf.Deg2Rad;
            var p = new Vector3(kuleYeri.x + Mathf.Sin(r) * 30f, taban + 9f + i * 0.35f + 3f * Mathf.Sin(i * 0.8f), kuleYeri.z + Mathf.Cos(r) * 30f);
            p.y = Mathf.Max(p.y, Ust(p.x, p.z).y + 4.5f);
            halkalar[i] = new HalkaYolu.Halka(p, a + 90f, 4f);
        }
        HalkaYolu yol = AdaBileseni<HalkaYolu>("KonserHalkalari");
        yol.halkalar = halkalar;
        yol.malzeme = halkaMalzemesi;
        yol.kacanGecer = true;
        yol.gorunen = 0;

        AdaSuru seyirci = AdaSurusu("Seyirciler");
        int gelen = 0;
        yol.gecildi = (no, oldu) =>
        {
            yol.gorunen = Mathf.Max(0, yol.gorunen - 1);
            nota.Biriktir(halkalar[no].yer + Vector3.up * 1.5f, !oldu);
            nota.Cal();
            if (!oldu) { ekran.Altyazi("kisi.tubaci", "yan.13.h.falso", 2f); return; }
            if (gelen >= 18) return;
            // Her nota bir kuş çağırır
            float k = gelen++ * 0.9f;
            float x = kuleYeri.x + Mathf.Cos(k) * (11f + gelen % 3 * 2f), z = kuleYeri.z + Mathf.Sin(k) * (11f + gelen % 3 * 2f);
            seyirci.Gonder(halkalar[no].yer + Vector3.up * 25f, Ust(x, z));
        };

        int gerekli = Mathf.CeilToInt(halkalar.Length * konserGecme), yazilan = -1;
        nota.sus = false;
        nota.sabitAralik = konserVurusu;
        while (true)
        {
            float vurus = Time.time;
            while (!yol.Bitti)
            {
                MuzikCalar.Iste(MuzikCalar.Parca.Sus, 6f);      // tubayı Storky çaldırır
                if (!Serbest) { yield return null; continue; }
                if (Time.time >= vurus)
                {
                    vurus = Time.time + konserVurusu;
                    if (yol.gorunen < 3) yol.gorunen++;
                }
                HedefGoster("yan.13.h.konser", yol.Siradaki, 4f);
                if (Gec()) yol.TestBitir();
                if (yol.Gecilen != yazilan)
                {
                    yazilan = yol.Gecilen;
                    ekran.PuanVer("yan.13.h.nota", yazilan + " / " + halkalar.Length);
                }
                yield return null;
            }
            HedefKapat();
            if (yol.Gecilen >= gerekli) break;
            ekran.Altyazi("kisi.tubaci", "yan.13.h.yeniden", 4f);
            yield return new WaitForSeconds(3f);
            nota.Temizle();
            yol.gorunen = 0;
            yol.Sifirla();
            yazilan = -1;
        }
        ekran.PuanVer(null, null);
        yield return new WaitForSeconds(2f);
        nota.sus = true;
        nota.sabitAralik = 0f;
    }

    void KalePamuk(GameObject marti)
    {
        Vector3 bas = marti.TryGetComponent(out Canli c) ? c.BasYeri : marti.transform.position + Vector3.up * 0.8f;
        float olcek = 0.13f / Mathf.Max(0.01f, marti.transform.lossyScale.x);
        for (int s = -1; s <= 1; s += 2)
        {
            MeshRenderer r = AdaSekil.Ciz(marti.transform, "Pamuk", AdaSekil.Elmas, halkaMalzemesi, Color.white);
            r.transform.position = bas + marti.transform.right * (0.14f * s);
            r.transform.localScale = Vector3.one * olcek;
        }
    }

    // Meşaleler yanar; avluda her gün küçük konser, martı pamukla en önde
    void KaleKalici()
    {
        for (int i = 0; i < 6; i++)
        {
            float a = i * Mathf.PI / 3f;
            Vector3 p = Zemin(new Vector3(sahneTubacisi.x + 3f + Mathf.Cos(a) * 9f, sahneTubacisi.y, sahneTubacisi.z + Mathf.Sin(a) * 9f));
            KaliciKoy("Mesale01", p, i * 60f);
        }
        Vector3 marti = Zemin(sahneTubacisi + new Vector3(3.2f, 0f, -0.5f));
        KalePamuk(KaliciKoy("Marti04", marti, AdaYonu(marti, sahneTubacisi)));

        AdaNota nota = AdaBileseni<AdaNota>("AvluKonseri", kalicilar);
        nota.transform.position = Zemin(sahneTubacisi) + Vector3.up * 2.2f;
        nota.malzeme = halkaMalzemesi;
        nota.sabitAralik = 1.2f;
        nota.olcu = 0.7f;
        nota.sesMenzili = 45f;
        nota.sesDuzeyi = 0.5f;
        nota.halkaGoster = false;       // görevden sonra yerde sarı-beyaz halka kalmasın

        AdaSuru seyirci = AdaSurusu("AvluSeyircisi", 1.1f, kalicilar);
        for (int i = 0; i < 7; i++)
        {
            Vector3 p = Zemin(sahneTubacisi + new Vector3(4.5f + i % 2, 0f, -3f + i));
            seyirci.Tunet(p, AdaYonu(p, sahneTubacisi));
        }
    }

    // ---- 14: Echo Rocks ----

    IEnumerator YankiTanis(Canli veren)
    {
        yield return Konus(false, (null, "yan.14.a1"), (veren, "yan.14.s1"));
    }

    static readonly AdaHareket[][] gusTurlari =
    {
        new[] { AdaHareket.Dalis, AdaHareket.SolaYatis },
        new[] { AdaHareket.Dalis, AdaHareket.SolaYatis, AdaHareket.Tirmanis },
        new[] { AdaHareket.SagaYatis, AdaHareket.Dalis, AdaHareket.KeskinDonus, AdaHareket.Tirmanis },
    };
    // AdaHareket sırasıyla
    static readonly string[] hareketAdlari = { "yan.14.h.dalis", "yan.14.h.sol", "yan.14.h.sag", "yan.14.h.keskin", "yan.14.h.tirmanis" };
    static readonly Color[] hareketRenkleri =
    {
        new Color(0.25f, 0.6f, 1.4f), new Color(1.3f, 0.45f, 0.9f), new Color(1.4f, 0.75f, 0.15f), new Color(1.4f, 0.25f, 0.2f), new Color(0.3f, 1.3f, 0.45f),
    };

    IEnumerator YankiOyunu(Canli veren)
    {
        // Bölüm 1: cevap veren kanyon
        yield return AdaBolumu(14, 1);
        GameObject gus = null;
        yield return YankiSeslen(g => gus = g);
        Canli gusKisi = gus.GetComponent<Canli>();
        if (gusKisi != null) AdVer(gusKisi, "kisi.gus");
        yield return Konus(false, new[]
        {
            new Diyalog.Satir(null, gusKisi, "kisi.storky", "yan.14.s2"),
            new Diyalog.Satir(gusKisi, null, "kisi.yanki", "yan.14.s3"),
            new Diyalog.Satir(null, gusKisi, "kisi.storky", "yan.14.s4"),
            new Diyalog.Satir(gusKisi, null, "kisi.gus", "yan.14.s5"),
            new Diyalog.Satir(null, gusKisi, "kisi.storky", "yan.14.s6"),
        });

        // Bölüm 2: göster, tekrarla
        AdaGus ucus = gus.AddComponent<AdaGus>();
        ucus.izMalzemesi = halkaMalzemesi;
        ucus.storky = leylek.transform;
        yield return AdaBolumu(14, 2);
        AdaIpucu("yan.14.h.ipucu");
        yield return YankiTaklit(ucus);

        // Bölüm 3: son sınav
        yield return AdaBolumu(14, 3);
        yield return YankiSinav(ucus);
        AdaIpucu(null);

        Transform h = veren.transform;
        Vector3 storky = Zemin(h.position + h.forward * 3.2f), gusYeri = Zemin(h.position + h.forward * 1.6f + h.right * 2.4f);
        yield return Kararma(() =>
        {
            ucus.enabled = false;
            gus.transform.SetPositionAndRotation(gusYeri, Quaternion.Euler(0f, AdaYonu(gusYeri, storky), 0f));
            if (gus.TryGetComponent(out LeylekNpc n)) n.TavirDegistir(LeylekNpc.Tavir.Bekleme);
            StorkyKoy(storky, AdaYonu(storky, h.position));
        });
        yield return Konus(false, (gusKisi, "yan.14.s7"), (veren, "yan.14.s8"), (gusKisi, "yan.14.s9"));
    }

    // Üç kayadan sonuncusunda Gus çıkar
    IEnumerator YankiSeslen(System.Action<GameObject> bulundu)
    {
        var tepeler = new Vector3[yankiKayalari.Length];
        for (int i = 0; i < tepeler.Length; i++) tepeler[i] = Ust(yankiKayalari[i].x, yankiKayalari[i].z);
        var gidilen = new bool[tepeler.Length];
        bool seslendi = false;
        System.Action seslen = () => seslendi = true;
        KonusmaNoktasi nokta = AdaBileseni<KonusmaNoktasi>("SeslenNoktasi");

        for (int sayi = 0; sayi < tepeler.Length; sayi++)
        {
            int kaya = 0;
            seslendi = false;
            while (!seslendi)
            {
                if (!Serbest) { yield return null; continue; }
                Vector3 p = leylek.transform.position;
                float yakin = float.MaxValue;
                for (int i = 0; i < tepeler.Length; i++)
                {
                    float d = Yatay(tepeler[i] - p);
                    if (!gidilen[i] && d < yakin) { yakin = d; kaya = i; }
                }
                HedefGoster("yan.14.h.kaya", tepeler[kaya], 2f, 7f, sayi);
                bool ustunde = Yerde && yakin < 10f && Mathf.Abs(p.y - tepeler[kaya].y) < 8f;
                nokta.transform.position = p;
                nokta.konus = ustunde ? seslen : null;
                if (Gec()) { TestYerde(tepeler[kaya]); seslendi = true; }
                yield return null;
            }
            nokta.konus = null;
            gidilen[kaya] = true;
            HedefKapat();
            if (sayi == tepeler.Length - 1) break;

            ekran.Altyazi("kisi.storky", "yan.14.h.merhaba", 1.5f);
            yield return new WaitForSeconds(1.4f);
            string yanki = "yan.14.h.yanki" + (sayi + 1);
            ekran.DunyaYazisi(1, tepeler[kaya] + Vector3.up * 7f + leylek.transform.forward * 6f, Metinler.Al(yanki));
            ekran.Altyazi("kisi.yanki", yanki, 3f);
            yield return new WaitForSeconds(3f);
            ekran.DunyaYazisi(1, null);
        }
        Vector3 yer = leylek.transform.position, ileri = Duz(leylek.transform.forward).normalized;
        Vector3 gusYeri = Zemin(yer + ileri * 3.5f);
        bulundu(Koy("RakipKurye01", gusYeri, AdaYonu(gusYeri, yer)));
    }

    bool YankiHavada => leylek.AnlikDurum == LeylekHareket.Durum.Ucus && Yatay(leylek.transform.position - kanyonOrtasi) < 200f && leylek.YerUstu > 18f;

    IEnumerator YankiTaklit(AdaGus gus)
    {
        var okur = new AdaHareketOkur();
        for (int tur = 0; tur < gusTurlari.Length; tur++)
        {
            AdaHareket[] sira = gusTurlari[tur];
            string yazili = Metinler.Al(hareketAdlari[(int)sira[0]]);
            for (int i = 1; i < sira.Length; i++) yazili += ", " + Metinler.Al(hareketAdlari[(int)sira[i]]);

            while (!YankiHavada)
            {
                if (Serbest) HedefGoster("yan.14.h.orta", kanyonOrtasi, 0f);
                if (Gec()) TestHavada(kanyonOrtasi + Vector3.up * 45f, kanyonOrtasi + Vector3.right * 50f);
                yield return null;
            }
            ekran.HedefVer("yan.14.h.izle", null, yazili);
            ekran.PuanVer("yan.14.h.puan", "0 / " + sira.Length);
            yield return new WaitForSeconds(1.5f);
            for (int i = 0; i < sira.Length; i++) yield return YankiGosteri(gus, sira[i]);

            ekran.HedefVer("yan.14.h.sira", null, yazili);
            okur.Sifirla(leylek);
            float bekleme = 0f;
            for (int j = 0; j < sira.Length;)
            {
                if (!Serbest) { yield return null; continue; }
                if (Gec()) break;
                if (!YankiHavada)
                {
                    HedefGoster("yan.14.h.orta", kanyonOrtasi, 0f);
                    okur.Sifirla(leylek);
                    yield return null;
                    continue;
                }
                ekran.HedefVer("yan.14.h.sira", null, yazili);
                AdaHareket beklenen = sira[j];
                AdaHareket? yapilan = okur.Oku(leylek, Time.deltaTime);
                bekleme += Time.deltaTime;
                bool ters = beklenen == AdaHareket.SolaYatis && yapilan == AdaHareket.SagaYatis || beklenen == AdaHareket.SagaYatis && yapilan == AdaHareket.SolaYatis;
                if (yapilan == beklenen)
                {
                    j++;
                    bekleme = 0f;
                    ekran.Buyuk(Metinler.Al(hareketAdlari[(int)beklenen]));
                    ekran.PuanVer("yan.14.h.puan", j + " / " + sira.Length);
                }
                else if (ters || bekleme > gusBeklemeSuresi)
                {
                    // Yalnızca bu hareket yeniden gösterilir
                    ekran.Altyazi("kisi.gus", ters ? "yan.14.h.ters" : "yan.14.h.yine", 3f);
                    yield return new WaitForSeconds(0.8f);
                    yield return YankiGosteri(gus, beklenen);
                    okur.Sifirla(leylek);
                    bekleme = 0f;
                }
                yield return null;
            }
            ekran.Altyazi("kisi.gus", "yan.14.h.tur" + (tur + 1), 3f);
            yield return new WaitForSeconds(2.5f);
        }
        ekran.PuanVer(null, null);
        HedefKapat();
    }

    IEnumerator YankiGosteri(AdaGus gus, AdaHareket h)
    {
        string ad = Metinler.Al(hareketAdlari[(int)h]);
        ekran.Buyuk(ad, 1.4f);
        gus.Oynat(h, hareketRenkleri[(int)h]);
        while (gus.Oynuyor)
        {
            ekran.DunyaYazisi(0, gus.transform.position + Vector3.up * 2.2f, ad);
            yield return null;
        }
        ekran.DunyaYazisi(0, null);
        yield return new WaitForSeconds(0.4f);
    }

    static readonly (int nokta, AdaHareket hareket)[] sinavKapilari =
    {
        (2, AdaHareket.Dalis), (3, AdaHareket.SolaYatis), (6, AdaHareket.Tirmanis), (7, AdaHareket.SagaYatis), (9, AdaHareket.KeskinDonus),
    };

    IEnumerator YankiSinav(AdaGus gus)
    {
        var yol = new Vector3[kanyonHatti.Length];
        for (int i = 0; i < yol.Length; i++) yol[i] = new Vector3(kanyonHatti[i].x, Mathf.Clamp(Ust(kanyonHatti[i].x, kanyonHatti[i].y).y + 10f, 22f, 65f), kanyonHatti[i].y);
        for (int i = 1; i < yol.Length - 1; i++) yol[i].y = Mathf.Max(yol[i].y, (yol[i - 1].y + yol[i + 1].y) * 0.5f);
        // Dalış virajına yüksekten gelinir: yer yakın olmasın
        foreach ((int nokta, AdaHareket hareket) k in sinavKapilari)
            if (k.hareket == AdaHareket.Dalis) { yol[k.nokta - 1].y += 12f; yol[k.nokta].y += 14f; }

        AdaGeri(() => leylek.yanmaz = false);
        yield return Kararma(() =>
        {
            leylek.yanmaz = true;
            float yaw = AdaYonu(yol[0], yol[1]);
            leylek.HavayaKoy(yol[0], yaw, 14f);
            kamera.IsinlanmayaUy(yaw);
            gus.storky = null;
            gus.yol = yol;
            gus.YolaKoy(0.15f);
        });
        ekran.Altyazi("kisi.gus", "yan.14.h.basla", 4f);

        var okur = new AdaHareketOkur();
        for (int kapi = 0; kapi < sinavKapilari.Length; kapi++)
        {
            int n = sinavKapilari[kapi].nokta;
            AdaHareket h = sinavKapilari[kapi].hareket;
            Vector3 yer = yol[n], ileri = Duz(yol[n + 1] - yol[n - 1]).normalized;
            string ad = Metinler.Al(hareketAdlari[(int)h]);
            bool pencere = false, oldu = false;
            while (true)
            {
                if (!Serbest) { yield return null; continue; }
                Vector3 p = leylek.transform.position;
                float s = Vector3.Dot(Duz(p - yer), ileri), uzak = Yatay(p - yer);
                YankiEsle(gus, p);
                HedefGoster("yan.14.h.kapi", yer, 3f, 0f, ad);
                ekran.DunyaYazisi(0, yer + Vector3.up * 4f, ad);
                if (Gec()) oldu = true;
                if (oldu || s > 15f) break;         // hareket yapılınca viraj geçilmiş sayılır
                if (!pencere && s > -35f && uzak < 45f)
                {
                    pencere = true;
                    okur.Sifirla(leylek);
                }
                if (pencere && !oldu && okur.Oku(leylek, Time.deltaTime) == h)
                {
                    oldu = true;
                    ekran.Buyuk(ad);
                    gus.Oynat(h, hareketRenkleri[(int)h]);
                }
                yield return null;
            }
            ekran.DunyaYazisi(0, null);
            if (oldu) continue;

            // Yalnızca bu viraj tekrarlanır
            ekran.Altyazi("kisi.gus", "yan.14.h.kacti", 3f);
            float don = AdaYonu(yol[n - 1], yol[n]);
            yield return Kararma(() =>
            {
                leylek.HavayaKoy(yol[n - 1], don, 12f);
                kamera.IsinlanmayaUy(don);
                gus.YolaKoy(n - 0.75f);
            });
            kapi--;
        }
        HedefKapat();
        yield return new WaitForSeconds(1.5f);
    }

    // Gus oyuncunun yanında kalacak hızda uçar; geride kalınırsa bekler
    void YankiEsle(AdaGus gus, Vector3 storky)
    {
        float onde = Vector3.Dot(Duz(gus.transform.position - storky), gus.transform.forward);
        gus.yolHizi = onde > 60f ? 0f : onde > 25f ? gusYolHizi * 0.6f : onde < 0f ? gusYolHizi * 1.7f : gusYolHizi;
    }

    // Gus kanyonda uçuş okulu açar
    void YankiKalici()
    {
        Vector3 okul = Ust(-3228f, -1192f);
        KaliciKoy("RakipKurye01", okul, 270f);
        AdaSuru ogrenciler = AdaSurusu("UcusOkulu", 1.4f, kalicilar);
        ogrenciler.Dondur(okul + new Vector3(20f, 9f, -5f), 14f, 6);
    }

    // ---- 15: Message in a Bottle ----

    GameObject haritaSisesi;

    IEnumerator SiseTanis(Canli veren)
    {
        Vector3 p = Zemin(veren.transform.position + veren.transform.forward * 1.4f + veren.transform.right * 0.6f);
        haritaSisesi = Koy("FizzberrySisesi01", p, 0f);
        yield return Konus(false, new[] { new Diyalog.Satir(null, veren, "kisi.storky", "yan.15.s1") });
    }

    IEnumerator SiseOyunu(Canli veren)
    {
        // Harita beşe bölünüp rüzgâr sütununa kapılır
        Vector3 sise = haritaSisesi != null ? haritaSisesi.transform.position : veren.transform.position;
        var parcalar = new Transform[5];
        for (int i = 0; i < parcalar.Length; i++)
        {
            parcalar[i] = Koy("HaritaParcasi01", sise + Vector3.up * 0.8f, i * 72f).transform;
            parcalar[i].localScale *= 2f;
            // Uçan kâğıda çarpılmaz, içinden geçilir
            foreach (Collider c in parcalar[i].GetComponentsInChildren<Collider>()) c.enabled = false;
        }
        Vector3 yon = Duz(haritaSutunu - sise).normalized;
        yield return Cekim(sise - yon * 7f + Vector3.up * 3f, sise + yon * 12f + Vector3.up * 8f, 55f, 0.3f);
        SesCalar.Cal(SesAdi.SiseMantar);
        SesCalar.Cal(SesAdi.Kagit, gecikme: 0.3f);       // harita parçaları havalanır
        const float ucusSure = 2.8f;
        for (float t = 0f; t < 1f; t += Time.deltaTime / ucusSure)
        {
            for (int i = 0; i < parcalar.Length; i++)
            {
                float u = Mathf.SmoothStep(0f, 1f, t);
                Vector3 bas = sise + Vector3.up * 0.8f, orta = bas + yon * 25f + Vector3.up * (22f + i * 3f);
                parcalar[i].position = Vector3.Lerp(Vector3.Lerp(bas, orta, u), Vector3.Lerp(orta, SiseParcaYeri(i), u), u);
                parcalar[i].rotation = Quaternion.Euler(t * 500f + i * 40f, t * 700f, 0f);
            }
            yield return null;
        }
        SahneyiBirak();
        yield return Konus(false, new[] { new Diyalog.Satir(null, veren, "kisi.storky", "yan.15.s2") });

        // Bölüm 1: uçan harita
        yield return AdaBolumu(15, 1);
        int toplanan = 0;
        ekran.PuanVer("yan.15.h.puan", "0 / " + parcalar.Length);
        while (toplanan < parcalar.Length)
        {
            if (!Serbest) { yield return null; continue; }
            if (Gec()) { foreach (Transform h in parcalar) h.gameObject.SetActive(false); break; }
            Vector3 p = leylek.Merkez, hedef = haritaSutunu;
            float yakin = float.MaxValue;
            for (int i = 0; i < parcalar.Length; i++)
            {
                if (!parcalar[i].gameObject.activeSelf) continue;
                Vector3 yeri = SiseParcaYeri(i);
                parcalar[i].SetPositionAndRotation(yeri, Quaternion.Euler(Mathf.Sin(Time.time * 2f + i) * 15f, Time.time * 90f + i * 72f, 0f));
                float d = (yeri - p).magnitude;
                if (d < haritaToplamaYaricapi)
                {
                    parcalar[i].gameObject.SetActive(false);
                    toplanan++;
                    SesCalar.Cal(SesAdi.Topla);
                    ekran.PuanVer("yan.15.h.puan", toplanan + " / " + parcalar.Length);
                    ekran.Buyuk(toplanan + " / " + parcalar.Length);
                }
                else if (d < yakin) { yakin = d; hedef = yeri; }
            }
            HedefGoster("yan.15.h.parca", hedef, 1.5f);
            yield return null;
        }
        ekran.PuanVer(null, null);
        HedefKapat();

        // Bölüm 2: kaptanın yolu
        yield return AdaBolumu(15, 2);
        yield return SiseYolu();

        // Bölüm 3: X burada
        yield return AdaBolumu(15, 3);
        yield return SiseDalisi(veren);
    }

    // Sütunda dönen parçanın yeri
    static Vector3 SiseParcaYeri(int i)
    {
        float a = Time.time * 0.5f + i * 1.2566f;
        return new Vector3(haritaSutunu.x + Mathf.Cos(a) * 12f, haritaSutunu.y + 25f + i * 26f, haritaSutunu.z + Mathf.Sin(a) * 12f);
    }

    IEnumerator SiseYolu()
    {
        // Suyun üstünde yolu gösteren halkalar
        Mesh iz = MatematikParkuru.HalkaKur(1.6f, 0.14f);
        AdaGeri(() => Destroy(iz));
        for (int i = 0; i < 7; i++)
        {
            MeshRenderer r = AdaSekil.Ciz(gecici, "Yol", iz, halkaMalzemesi, new Color(1.4f, 0.95f, 0.2f));
            r.transform.SetPositionAndRotation(new Vector3(652f, 2.3f, -926f - i * 12f), Quaternion.Euler(90f, 0f, 0f));
        }
        Vector3 ara = (batiYigini + doguYigini) * 0.5f, hat = doguYigini - batiYigini;
        Vector3 onceki = leylek.transform.position;
        float uyari = 0f;
        while (true)
        {
            if (!Serbest) { yield return null; continue; }
            Vector3 p = leylek.transform.position;
            HedefGoster("yan.15.h.yol", ara, 3f);
            if (Gec()) break;
            float a = hat.x * (onceki.z - batiYigini.z) - hat.z * (onceki.x - batiYigini.x);
            float b = hat.x * (p.z - batiYigini.z) - hat.z * (p.x - batiYigini.x);
            if (a > 0f != b > 0f && (p - onceki).sqrMagnitude < 900f)
            {
                Vector3 q = Vector3.Lerp(onceki, p, a / (a - b));
                float oran = Vector3.Dot(Duz(q - batiYigini), Duz(hat)) / Duz(hat).sqrMagnitude;
                if (oran > 0f && oran < 1f && q.y < 12f)
                {
                    if (q.y < 4.5f && Time.time - leylek.SonSuTemasi < 0.8f) break;
                    if (Time.time > uyari)
                    {
                        uyari = Time.time + 3f;
                        ekran.Altyazi("kisi.storky", "yan.15.h.kuru", 3f);
                    }
                }
            }
            onceki = p;
            yield return null;
        }
        ekran.Buyuk(Metinler.Al("yan.15.h.gecti"));
        HedefKapat();
    }

    IEnumerator SiseDalisi(Canli kaptan)
    {
        // Sahnedeki sandık görev boyunca kuma gömülüdür
        Sakla(SiseSandigiBul());
        Vector3 x = Zemin(sandikYeri);
        Koy("BuyukX01", x, 0f);
        bool hazir = false, daldi = false;
        Vector3 tepe = new Vector3(haritaSutunu.x, haritaSutunu.y + 125f, haritaSutunu.z);
        while (true)
        {
            if (!Serbest) { yield return null; continue; }
            if (Gec()) { if (!hazir) TestHavada(tepe, x); else { TestYerde(x); break; } }
            Vector3 p = leylek.transform.position;
            if (!hazir)
            {
                HedefGoster("yan.15.h.tirman", tepe, 0f);
                ekran.GostergeVer(Mathf.Clamp01((p.y - haritaSutunu.y) / 110f), "yan.15.h.yukseklik");
                if (p.y - haritaSutunu.y >= 110f && Yatay(p - haritaSutunu) < 40f)
                {
                    hazir = true;
                    daldi = false;
                    ekran.GostergeVer(null);
                    ekran.Altyazi("kisi.storky", "yan.15.h.hazir", 4f);
                    AdaIpucu("yan.15.h.fren");
                }
            }
            else
            {
                HedefGoster("yan.15.h.dal", x, 1f, xKonmaYaricapi);
                if (leylek.Pitch < -30f && Yatay(p - x) < 160f && leylek.YerUstu > 12f) daldi = true;
                if (Yerde && daldi && Yatay(p - x) < xKonmaYaricapi) break;
                if (Yerde || leylek.AnlikDurum == LeylekHareket.Durum.Kapaklanma)
                {
                    hazir = false;
                    AdaIpucu(null);
                    ekran.Altyazi("kisi.storky", daldi ? "yan.15.h.iska" : "yan.15.h.yavas", 4f);
                }
            }
            yield return null;
        }
        AdaIpucu(null);
        HedefKapat();

        // Sandık kumdan çıkar, ardından Kaptan
        Vector3 storky = Zemin(x + new Vector3(0f, 0f, -3.2f)), kaptanYeri = Zemin(x + new Vector3(2f, 0f, 1.8f));
        Canli yeni = null;
        Transform sandik = null;
        yield return Kararma(() =>
        {
            StorkyKoy(storky, 0f);
            sandik = Koy("EskiSandik01", x + Vector3.down * 1.4f, 180f).transform;
        });
        giris.etkin = false;
        SesCalar.CalYer(SesAdi.SandikCikis, x, 45f);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 1.6f)
        {
            sandik.position = x + Vector3.down * (1.4f * (1f - Mathf.SmoothStep(0f, 1f, t)));
            yield return null;
        }
        sandik.position = x;
        SesCalar.CalYer(SesAdi.SandikAc, x, 45f);
        SesCalar.Cal(SesAdi.Parilti, gecikme: 0.6f);
        for (int i = 0; i < 9; i++)
        {
            float a = i * 0.7f;
            AdaParca(gecici, AdaSekil.Elmas, x + new Vector3(Mathf.Cos(a) * 0.9f, 1.1f + i % 3 * 0.35f, Mathf.Sin(a) * 0.9f), Vector3.one * 0.16f, new Color(1.8f, 1.35f, 0.3f));
        }
        yield return new WaitForSeconds(0.8f);
        Sakla(kaptan.gameObject);
        GameObject m = Koy("Marti02", kaptanYeri, AdaYonu(kaptanYeri, storky));
        yeni = m.GetComponent<Canli>();
        if (yeni != null) AdVer(yeni, "kisi.kaptan");
        giris.etkin = true;
        yield return Konus(false, new[]
        {
            new Diyalog.Satir(yeni, null, "kisi.kaptan", "yan.15.s3"),
            new Diyalog.Satir(null, yeni, "kisi.storky", "yan.15.s4"),
            new Diyalog.Satir(yeni, null, "kisi.kaptan", "yan.15.s5"),
            new Diyalog.Satir(null, yeni, "kisi.storky", "yan.15.s6"),
            new Diyalog.Satir(yeni, null, "kisi.kaptan", "yan.15.s7"),
        });
    }

    static GameObject SiseSandigiBul()
    {
        foreach (Collider c in Physics.OverlapSphere(sandikYeri, 4f, ~0, QueryTriggerInteraction.Ignore))
            for (Transform t = c.transform; t != null; t = t.parent)
                if (t.name.StartsWith("EskiSandik")) return t.gameObject;
        return null;
    }

    // Plaj barı açılır, şezlonglar dolar
    void SiseKalici()
    {
        for (int i = 0; i < 4; i++)
        {
            Vector3 p = Zemin(plajBariYeri + new Vector3(-7f + i * 4.2f, 1f, -7f));
            KaliciKoy("Sezlong01", p, 180f);
            KaliciKoy(i % 2 == 0 ? "Marti03" : "Marti04", p + Vector3.up * 0.45f, 180f);
        }
        // Tabela
        Vector3 t = Zemin(plajBariYeri + new Vector3(8f, 1f, -5f));
        AdaParca(kalicilar, AdaSekil.Kutu, t + Vector3.up * 1f, new Vector3(0.2f, 2f, 0.2f), new Color(0.4f, 0.26f, 0.14f));
        AdaParca(kalicilar, AdaSekil.Kutu, t + Vector3.up * 2.3f, new Vector3(2.2f, 1f, 0.16f), new Color(0.95f, 0.8f, 0.45f));
        AdaParca(kalicilar, AdaSekil.Elmas, t + new Vector3(0f, 2.3f, -0.15f), new Vector3(0.7f, 0.7f, 0.2f), new Color(0.9f, 0.3f, 0.25f));
    }

    // ---- 16: The Miller's Birds ----

    AdaDon degirmenKanadi;

    IEnumerator DegirmenTanis(Canli veren)
    {
        AdVer(veren, "kisi.degirmenci");
        yield return DegirmeniDurdur();
        yield return Konus(false, (null, "yan.16.a1"), (veren, "yan.16.s1"), (null, "yan.16.s2"), (veren, "yan.16.s3"), (null, "yan.16.s4"), (veren, "yan.16.s5"), (veren, "yan.16.s6"));
    }

    static EsyaHareketi DegirmenParcasi()
    {
        foreach (EsyaHareketi e in FindObjectsByType<EsyaHareketi>(FindObjectsSortMode.None))
            if (e.name.StartsWith("DegirmenKanat") && Vector3.Distance(e.transform.position, kanatGobegi) < 10f) return e;
        return null;
    }

    // Sahnede dönen kanat yalnızca görev boyunca durur
    IEnumerator DegirmeniDurdur()
    {
        EsyaHareketi e = DegirmenParcasi();
        Transform kanat;
        if (e != null)
        {
            float hiz = e.hiz;
            e.hiz = 0f;
            e.enabled = true;
            AdaGeri(() => { if (e != null) e.hiz = hiz; });
            kanat = e.transform;
            // başlangıç duruşuna dönsün
            yield return null;
            yield return null;
        }
        else
        {
            Debug.LogWarning("GorevYonetici: değirmen kanadı bulunamadı");
            kanat = new GameObject("KanatYeri").transform;
            kanat.SetParent(gecici, false);
            kanat.position = kanatGobegi;
        }
        degirmenKanadi = AdaBileseni<AdaDon>("DegirmenDondur");
        degirmenKanadi.hedef = kanat;
        degirmenKanadi.hiz = 0f;
    }

    IEnumerator DegirmenOyunu(Canli veren)
    {
        if (degirmenKanadi == null) yield return DegirmeniDurdur();

        // Bölüm 1: tarladan yola
        AdaSuru suru = AdaSurusu("Kuslar", 1.5f);
        suru.leylek = leylek;
        var yol = new Vector3[degirmenYolu.Length];
        for (int i = 0; i < yol.Length; i++) yol[i] = new Vector3(degirmenYolu[i].x, 0f, degirmenYolu[i].y);
        suru.yol = yol;
        suru.merkez = Ust(tarlaOrtasi.x, tarlaOrtasi.y, 80f);
        for (int i = 0; i < kusSayisi; i++)
        {
            Vector2 r = Random.insideUnitCircle * 14f;
            suru.TarlayaKoy(Ust(tarlaOrtasi.x + r.x, tarlaOrtasi.y + r.y, 80f));
        }
        DegirmenYolIsaretleri(yol);
        yield return AdaBolumu(16, 1);
        int yazilan = -1;
        while (suru.Yolda < kusSayisi)
        {
            if (!Serbest) { yield return null; continue; }
            HedefGoster("yan.16.h.sur", suru.TarlaMerkezi, 2f);
            if (Gec()) break;
            ekran.GostergeVer(suru.Yolda / (float)kusSayisi, "yan.16.h.yol");
            if (suru.Yolda != yazilan)
            {
                yazilan = suru.Yolda;
                ekran.PuanVer("yan.16.h.kus", yazilan + " / " + kusSayisi);
            }
            yield return null;
        }
        ekran.GostergeVer(null);
        ekran.PuanVer(null, null);
        HedefKapat();
        ekran.Altyazi("kisi.degirmenci", "yan.16.h.temiz", 4f);

        // Bölüm 2: sıkışan fren
        yield return AdaBolumu(16, 2);
        yield return DegirmenFreni();
        suru.Bindir(degirmenKanadi);
        ekran.Altyazi("kisi.degirmenci", "yan.16.s7", 5f);
        yield return new WaitForSeconds(3f);

        // Bölüm 3: lunapark
        yield return AdaBolumu(16, 3);
        var kuyruk = new Vector3[kusSayisi];
        for (int i = 0; i < kuyruk.Length; i++) kuyruk[i] = DegirmenKuyrugu(i);
        yield return DegirmenGecisleri(suru, kuyruk);

        yield return KonusmayaGit(veren, "yan.16.h.don");
        Vector3 orta = kuyruk[kuyruk.Length / 2];
        yield return Konus(false, new[]
        {
            new Diyalog.Satir(veren, null, "kisi.degirmenci", "yan.16.s8"),
            new Diyalog.Satir(veren, null, "kisi.kuslar", "yan.16.s9", new Diyalog.Cekim(KameraYeri(orta, orta + new Vector3(4f, 5f, -11f)), orta, 50f)),
        });
    }

    // Değirmenin önünden eve doğru iki sıra ekmek kuyruğu
    static Vector3 DegirmenKuyrugu(int i)
    {
        Vector3 bas = new Vector3(2343f, 0f, 1199f), yon = new Vector3(-0.9f, 0f, -0.44f);
        Vector3 p = bas + yon * (i / 2 * 0.75f) + new Vector3(0.44f, 0f, -0.9f) * (i % 2 * 0.9f);
        return Ust(p.x, p.z, 42f);
    }

    void DegirmenYolIsaretleri(Vector3[] yol)
    {
        Mesh isaret = MatematikParkuru.HalkaKur(1.2f, 0.12f);
        AdaGeri(() => Destroy(isaret));
        Color renk = new Color(1.4f, 0.95f, 0.2f);
        for (int i = 0; i + 1 < yol.Length; i++)
        {
            int n = Mathf.CeilToInt(Vector3.Distance(yol[i], yol[i + 1]) / 11f);
            for (int k = 0; k < n; k++)
            {
                Vector3 p = Vector3.Lerp(yol[i], yol[i + 1], k / (float)n);
                MeshRenderer r = AdaSekil.Ciz(gecici, "YolIsareti", isaret, halkaMalzemesi, renk);
                r.transform.SetPositionAndRotation(Ust(p.x, p.z, 80f) + Vector3.up * 0.3f, Quaternion.Euler(90f, 0f, 0f));
            }
        }
    }

    IEnumerator DegirmenFreni()
    {
        Vector3 tepe = Ust(degirmenTepesi.x, degirmenTepesi.z, 80f);
        if (tepe.y < degirmenTepesi.y - 6f) tepe = degirmenTepesi;
        // Kolun durduğu düz tahta (çatı eğik olabilir)
        var tahta = new GameObject("FrenTahtasi").transform;
        tahta.SetParent(gecici, false);
        tahta.position = tepe + Vector3.up * 0.1f;
        tahta.gameObject.AddComponent<BoxCollider>().size = new Vector3(3f, 0.2f, 3f);
        AdaSekil.Ciz(tahta, "Tahta", AdaSekil.Kutu, halkaMalzemesi, new Color(0.45f, 0.3f, 0.17f)).transform.localScale = new Vector3(3f, 0.2f, 3f);
        var kol = new GameObject("Kol").transform;
        kol.SetParent(tahta, false);
        kol.localPosition = new Vector3(0.9f, 0.1f, 0f);
        kol.localRotation = Quaternion.Euler(0f, 0f, -35f);
        AdaParca(kol, AdaSekil.Kutu, kol.TransformPoint(Vector3.up * 0.6f), new Vector3(0.12f, 1.2f, 0.12f), new Color(0.25f, 0.25f, 0.28f));
        AdaParca(kol, AdaSekil.Elmas, kol.TransformPoint(Vector3.up * 1.3f), Vector3.one * 0.34f, new Color(1.4f, 0.2f, 0.15f));
        Physics.SyncTransforms();

        Vector3 ust = tepe + Vector3.up * 0.2f;
        float durus = 0f;
        while (durus < 0.5f)
        {
            if (!Serbest) { yield return null; continue; }
            Vector3 p = leylek.transform.position;
            HedefGoster("yan.16.h.kol", ust, 2f, 2.5f);
            if (Gec()) { TestYerde(ust); break; }
            bool ustunde = Yatay(p - ust) < 2.6f && Mathf.Abs(p.y - ust.y) < 2.2f && (Yerde || leylek.Frenliyor);
            durus = ustunde ? durus + Time.deltaTime : 0f;
            yield return null;
        }
        HedefKapat();
        SesCalar.CalYer(SesAdi.DegirmenFren, ust, 60f);
        for (float t = 0f; t < 1f; t += Time.deltaTime / 0.7f)
        {
            kol.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(-35f, -80f, t));
            yield return null;
        }
        degirmenKanadi.hiz = 22f;
        SurenSes.Kur(degirmenKanadi.transform, kanatGobegi, SesAdi.DegirmenDonus, 80f);
        ekran.Buyuk(Metinler.Al("yan.16.h.acildi"), 1.5f);
    }

    IEnumerator DegirmenGecisleri(AdaSuru suru, Vector3[] kuyruk)
    {
        AdaGeri(() => leylek.yanmaz = false);
        leylek.yanmaz = true;
        Vector3 gobek = degirmenKanadi.Merkez;
        Vector3 onceki = leylek.Merkez;
        float ara = 0f;
        int yazilan = -1;
        while (suru.Binen > 0)
        {
            if (!Serbest) { yield return null; continue; }
            Vector3 p = leylek.Merkez, n = degirmenKanadi.Eksen;
            HedefGoster("yan.16.h.gec", gobek, 0f);
            if (Gec()) break;
            if (suru.Binen != yazilan)
            {
                yazilan = suru.Binen;
                ekran.PuanVer("yan.16.h.kanatta", yazilan.ToString());
            }
            float a = Vector3.Dot(onceki - gobek, n), b = Vector3.Dot(p - gobek, n);
            if (a > 0f != b > 0f && Time.time > ara && (p - onceki).sqrMagnitude < 900f)
            {
                Vector3 q = Vector3.Lerp(onceki, p, a / (a - b));
                if (Vector3.Distance(q, gobek) < 10.5f)
                {
                    ara = Time.time + 1.2f;
                    SesCalar.CalYer(SesAdi.KanatGecis, q, 40f);
                    if (DegirmenCarpti(q - gobek))
                    {
                        ekran.Altyazi("kisi.storky", "yan.16.h.carpti", 3f);
                        yield return Kararma(() =>
                        {
                            leylek.HavayaKoy(gobek + new Vector3(6f, 2f, -32f), 0f, 12f);
                            kamera.IsinlanmayaUy(0f);
                        });
                        p = leylek.Merkez;
                    }
                    else ekran.Buyuk("+" + suru.Dusur(q, 3.5f, gecisteInenKus, kuyruk));
                }
            }
            onceki = p;
            yield return null;
        }
        ekran.PuanVer(null, null);
        HedefKapat();
        yield return new WaitForSeconds(2.5f);
    }

    // Geçiş noktası (göbeğe göre) dört koldan birine ya da göbeğe denk mi
    bool DegirmenCarpti(Vector3 nokta)
    {
        Vector3 q = Quaternion.Inverse(degirmenKanadi.Donus) * nokta;
        var d = new Vector2(q.x, q.y);
        if (d.magnitude < 1.3f) return true;
        for (int k = 0; k < 4; k++)
        {
            float a = (45f + k * 90f) * Mathf.Deg2Rad;
            var kol = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float boyunca = Vector2.Dot(d, kol);
            if (boyunca > 0f && boyunca < 9.3f && (d - kol * boyunca).magnitude < kanatCarpmaPayi) return true;
        }
        return false;
    }

    // Değirmen döner, kuşlar ekmek kuyruğuna girer
    void DegirmenKalici()
    {
        EsyaHareketi e = DegirmenParcasi();
        if (e == null || e.tur != EsyaHareketi.Tur.Don)
        {
            foreach (Collider c in Physics.OverlapSphere(kanatGobegi, 1.5f, ~0, QueryTriggerInteraction.Ignore))
            {
                Transform t = c.transform;
                while (t != null && !t.name.StartsWith("DegirmenKanat")) t = t.parent;
                if (t == null) continue;
                AdaBileseni<AdaDon>("DegirmenDoner", kalicilar).hedef = t;
                break;
            }
        }
        AdaSuru kuyruk = AdaSurusu("EkmekKuyrugu", 1.15f, kalicilar);
        for (int i = 0; i < 16; i++) kuyruk.Tunet(DegirmenKuyrugu(i), 64f);
    }
}

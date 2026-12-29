using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Ana görev 7-9 (docs/HIKAYE.md): 7 "Wrong Address", 8 "Baby Boom", 9 "Dr. Genius"
public partial class GorevYonetici
{
    // Ayarlar
    const float yanlisAdresSuresi = 810f, sinavSuresi = 240f;
    const int gecerNot = 4;

    // Görev 7 · üç kırmızı, üç mavi kapı; altısında da öteki rengin kundağı durur. Gaga tektir: taşınan kundak doğru renkteki bir kapıya bırakılır,
    // orada duran yanlış kundak alınır, böyle zincirleme sürer; sonuncusu ilk boşalan kapıya gider (Safa, Oturum 52).
    // Kapıların hepsi aynı işaretle gösterilir: rengi görmek için yaklaşmak gerekir
    YanlisKapi[] yanlisKapilar = { };
    Transform yanlisAdres;
    int tasinan = -1;                   // 0 kırmızı şeritli, 1 mavi şeritli kundak
    List<Vector3> haritaYerleri;        // Görev 7'nin bitmeyen kapıları
    static readonly string[] seritliKundak = { "KirmiziKundak", "MaviKundak" }, seritAdi = { "gorev.7.kirmizi", "gorev.7.mavi" };

    IEnumerator Gorev7()
    {
        // Gece: teslimatlar bitmiş, Janice fişlerle bekliyor
        LeylekNpc janice = null;
        yield return Kararma(() =>
        {
            GeciciSil();
            GunSaati.Gec(GunSaati.Vakit.Gece);
            StorkyKoy("FabrikaOnu");
            janice = Kisi("Janice01", "FabrikaJanice");
        }, "gorev.7.gece", "gorev.7.sonra", 2.2f);
        Basladi(7);
        yield return KonusmayaGit(janice, "gorev.janice");
        yield return Konus(false, (janice, "m7.janice.1"), (null, "m7.s.1"), (janice, "m7.janice.2"), (null, "m7.s.2"), (janice, "m7.janice.3"));

        yield return Kararma(DegisKur, "gorev.7.kasaba", null, 1.4f);
        while (true)
        {
            float kalan = yanlisAdresSuresi, gosterge = 0f;
            sureDurur = false;
            Coroutine sayac = StartCoroutine(GeriSay(() => kalan, v => kalan = v, 60f));
            Coroutine evler = StartCoroutine(UyananEvler());
            Coroutine bakan = StartCoroutine(Gizlen(IsikGordu, 2f, v => gosterge = v));
            gorevYazisi = "ipucu.degis";
            yaziBitis = Time.time + 14f;
            bool fisilti = false;
            YanlisKapi sonAlinan = null, uyarilan = null;
            while (kalan > 0f && gosterge < 1f && !System.Array.TrueForAll(yanlisKapilar, k => k.Bitti))
            {
                yield return null;
                if (!Serbest) continue;
                if (Gec())
                {
                    model.kundak = false;
                    foreach (YanlisKapi k in yanlisKapilar) { if (k.yanlis != null) Destroy(k.yanlis); k.yanlis = null; k.dogru = true; Koy(seritliKundak[k.Renk], k.transform.position, k.transform.eulerAngles.y); }
                    break;
                }
                KapilariGoster();
                Vector3 p = leylek.transform.position;
                if (tasinan < 0)
                {
                    YanlisKapi alinan = System.Array.Find(yanlisKapilar, k => k.yanlis != null && k.yanlis.TryGetComponent(out Kundak a) && a.Alindi);
                    if (alinan == null) continue;
                    tasinan = 1 - alinan.Renk;
                    Destroy(alinan.yanlis);
                    alinan.yanlis = null;
                    sonAlinan = uyarilan = alinan;
                    if (!fisilti) { fisilti = true; ekran.Altyazi("kisi.storky", "m7.s.fisilti", 4f); }
                    continue;
                }
                YanlisKapi onunde = Yerde ? System.Array.Find(yanlisKapilar, k => Vector3.Distance(p, k.transform.position) < 2.8f) : null;
                if (onunde == null) { if (uyarilan != null && Vector3.Distance(p, uyarilan.transform.position) > 10f) uyarilan = null; continue; }
                if (onunde.Renk != tasinan)
                {
                    if (onunde != uyarilan && onunde != sonAlinan) ekran.Altyazi("kisi.storky", "m7.s.renk", 3.5f);
                    uyarilan = onunde;
                    continue;
                }
                if (onunde.dogru) continue;
                // Yanlış kundak hâlâ kapıdaysa doğrusu yanına konur
                int no = tasinan;
                tasinan = -1;
                sureDurur = true;
                Vector3 yer = onunde.yanlis == null ? onunde.transform.position : KundakYani(onunde.transform);
                yield return KundakBirak(yer, onunde.transform.eulerAngles.y, seritliKundak[no]);
                onunde.dogru = true;
                sureDurur = false;
            }
            StopCoroutine(sayac);
            StopCoroutine(evler);
            StopCoroutine(bakan);
            for (int i = 0; i < 4; i++) ekran.DunyaYazisi(i, null);
            ekran.CokluIsaret(null);
            haritaYerleri = null;
            ekran.SureVer(null);
            ekran.GostergeVer(null);
            if (kalan > 0f && gosterge < 1f) break;
            // Görüldü ya da saat altı oldu: hiçbir kundak taşınmamış gibi baştan
            if (kalan <= 0f) SesCalar.Cal(SesAdi.SaatVurusu, gecikme: 0.5f, menu: true);
            yield return Basarisiz(kalan <= 0f ? "gorev.7.alti" : "gorev.7.gordu", DegisKur);
        }
        HedefKapat();
        ekran.Damgala("gorev.7.oldu");
        ekran.Altyazi("kisi.storky", "m7.s.say", 4.2f);
        yield return new WaitForSeconds(4.5f);

        yield return Sayfalar("M7_Sabah", () =>
        {
            GeciciSil();
            YanlisAdresKapat();
            GunSaati.Gec(GunSaati.Vakit.Safak);
            StorkyKoy("AvluKonma");
            janice = Kisi("Janice01", "AvluOmar");
        });
        yield return KonusmayaGit(janice, "gorev.janiceKonus");
        yield return Konus(false, (janice, "m7.janice.4"), (null, "m7.s.4"));
        yield return Tamamlandi(7, true);
    }

    // Altı ev ve yanlış kundaklar baştan
    void DegisKur()
    {
        GeciciSil();
        GunSaati.Gec(GunSaati.Vakit.Gece);
        model.kundak = false;
        tasinan = -1;
        yanlisAdres = transform.Find("YanlisAdres");
        yanlisAdres.gameObject.SetActive(true);
        yanlisKapilar = yanlisAdres.GetComponentsInChildren<YanlisKapi>(true);
        for (int i = 0; i < yanlisKapilar.Length; i++)
        {
            YanlisKapi k = yanlisKapilar[i];
            Transform t = k.transform;
            k.dogru = false;
            k.yanlis = Koy(seritliKundak[1 - k.Renk], t.position, t.eulerAngles.y);
            k.yanlis.AddComponent<Kundak>();
            // Işık evin gerçek penceresinden kapının önüne düşer
            Transform pencere = k.pencereler[0].transform;
            k.isik = IsikKonisi.Kur(gecici, pencere.position + t.forward * 0.12f, Zemin(t.position + t.forward * 1.9f + Vector3.up), 3.2f, huzmeMalzemesi);
            k.horultu = SurenSes.Kur(k.isik.transform, k.isik.transform.position, SesAdi.Horlama, 45f, 0f);
            k.PencereYak(false);
            k.sayac = 4f + i * 1.7f;
            GeceLambasi(t.position + t.forward * 1.1f + t.right * 0.9f + Vector3.up * 2.1f, 1.3f);
        }
        StorkyKoy(Ust(2545f, 14f), 180f);
    }

    void YanlisAdresKapat()
    {
        if (yanlisAdres != null) yanlisAdres.gameObject.SetActive(false);
        haritaYerleri = null;
        tasinan = -1;
    }

    // Bitmeyen kapıların hepsi aynı işaretle; yazı taşınan kundağın rengini söyler, kapının rengini söylemez
    void KapilariGoster()
    {
        haritaYerleri ??= new List<Vector3>();
        haritaYerleri.Clear();
        int biten = 0;
        YanlisKapi yakin = null;
        foreach (YanlisKapi k in yanlisKapilar)
        {
            if (k.Bitti) biten++;
            if (k.Bitti || tasinan < 0 && k.yanlis == null) continue;
            haritaYerleri.Add(k.transform.position + Vector3.up * 1.6f);
            if (yakin == null || Yatay(k.transform.position - leylek.transform.position) < Yatay(yakin.transform.position - leylek.transform.position)) yakin = k;
        }
        if (yakin == null) return;
        HedefGoster(tasinan < 0 ? "gorev.7.al" : "gorev.7.birak", yakin.transform.position, 1.6f, 0f, biten, yanlisKapilar.Length, tasinan < 0 ? "" : Metinler.Al(seritAdi[tasinan]));
        hedefYeri = null;       // haritada altısı birden durur
        ekran.CokluIsaret(haritaYerleri);
    }

    // İkinci kundağın yeri: kapının iki yanından düz ve boş olanı
    Vector3 KundakYani(Transform k)
    {
        foreach (float yan in new[] { 0.95f, -0.95f, 1.3f, -1.3f })
        {
            Vector3 p = Zemin(k.position + k.right * yan + Vector3.up * 0.6f);
            if (Mathf.Abs(p.y - k.position.y) < 0.12f && !Physics.CheckSphere(p + Vector3.up * 0.5f, 0.3f, kamera.carpismaKatmanlari, QueryTriggerInteraction.Ignore)) return p;
        }
        return Zemin(k.position + k.forward * 0.95f + Vector3.up * 0.6f);
    }

    // Pencereler: horultu varken ev uykudadır; kesilince birazdan yanar. Kundaklar yerini buldukça evler daha sık uyanır
    IEnumerator UyananEvler()
    {
        while (true)
        {
            yield return null;
            if (!Serbest) continue;
            int yazi = 0, biten = 0;
            foreach (YanlisKapi k in yanlisKapilar) if (k.Bitti) biten++;
            foreach (YanlisKapi k in yanlisKapilar)
            {
                if (k.isik == null) continue;
                k.sayac -= Time.deltaTime;
                bool yanik = k.sayac < 0f, sessiz = k.sayac < 2f;
                k.isik.acik = yanik;
                k.PencereYak(yanik);
                if (sessiz && k.horultu.duzey > 0f) SesCalar.CalYer(SesAdi.HorlamaKesildi, k.isik.transform.position, 60f);
                k.horultu.duzey = sessiz ? 0f : 1f;
                if (k.sayac < -3.4f) k.sayac = Random.Range(7f, 11f) * Mathf.Lerp(1f, 0.75f, biten / 5f);
                if (yanik || yazi >= 4 || Yatay(leylek.transform.position - k.transform.position) > 60f) continue;
                ekran.DunyaYazisi(yazi++, k.isik.transform.position + Vector3.up * 0.8f, Metinler.Al(sessiz ? "m7.sessiz" : (int)(Time.time * 0.8f) % 2 == 0 ? "m7.horultu1" : "m7.horultu2"));
            }
            for (; yazi < 4; yazi++) ekran.DunyaYazisi(yazi, null);
        }
    }

    bool IsikGordu()
    {
        foreach (YanlisKapi k in yanlisKapilar) if (k.isik != null && k.isik.Goruyor) return true;
        return false;
    }

    // Görev 8 · bacadan fırlayan kundaklar: yanından geç, ipini çek. Üçten fazlası kaçarsa dalga yeniden başlar
    static readonly Vector3 bacaAgzi = new Vector3(-2657f, 36f, 414f), agYeri = new Vector3(-2466f, 9f, 240f);

    SurenSes fabrikaBasinci;
    IEnumerator Gorev8()
    {
        Vector3 ag = Ust(agYeri.x, agYeri.z);
        void AgKur()
        {
            for (int i = 0; i < 3; i++) Koy("AgYigini01", ag + Quaternion.Euler(0f, i * 120f, 0f) * Vector3.forward * 1.6f, i * 77f);
        }
        AgKur();
        agdaki = 0;
        Basladi(8);
        gorevYazisi = "ipucu.parasut";
        yaziBitis = Time.time + 16f;

        // Yerler: x, z ve yerden yükseklik; dördüncüsü düşme hızı
        var birinci = new Vector4[6];
        for (int i = 0; i < 6; i++) { float a = i * 60f * Mathf.Deg2Rad; birinci[i] = new Vector4(-2490f + Mathf.Cos(a) * 55f, 230f + Mathf.Sin(a) * 45f, 62f + i * 9f, 1.35f); }
        var ikinci = new Vector4[8];
        for (int i = 0; i < 8; i++) { float a = i * 135f * Mathf.Deg2Rad; ikinci[i] = new Vector4(-2525f + Mathf.Cos(a) * 48f, 32f + Mathf.Sin(a) * 48f, 128f - i * 10f, 1.5f); }
        fabrikaBasinci = SurenSes.Kur(gecici, bacaAgzi, SesAdi.FabrikaBasinc, 280f, 0.6f);
        yield return KundakDalgasi(birinci, 1, "gorev.8.dalga1", false, ag);
        yield return KundakDalgasi(ikinci, 2, "gorev.8.dalga2", false, ag);
        yield return KundakDalgasi(new Vector4[6], 3, "gorev.8.dalga3", true, ag);
        yield return KundakDalgasi(new[] { new Vector4(-2468f, 24f, 34f, -2.6f) }, 4, "gorev.8.dalga4", false, ag);
        ekran.PuanVer(null, null);
        ekran.Damgala("gorev.8.hepsi");
        if (fabrikaBasinci != null) fabrikaBasinci.duzey = 0f;

        LeylekNpc janice = Kisi("Janice01", "AvluOmar");
        LeylekNpc patron = Yanina("Simone01", "AvluOmar", -1.6f), omar = Yanina("Omar01", "AvluOmar", 1.6f);
        yield return KonusmayaGit(janice, "gorev.8.don");
        yield return Konus(false, (null, "m8.s.2"), (patron, "m8.simone.ag"), (omar, "m8.omar.3"), (janice, "m8.janice.merkez"), (patron, "m8.simone.yardim"), (janice, "m8.janice.teftis"));
        yield return Tamamlandi(8, false);
    }

    // Yakalanan kundağın yeri: üç ağ yığınının üstünde üçer, sonra çevrelerindeki zeminde. Altındaki yüzeye tam oturur, eğimine yatar
    int agdaki;
    Pose AgdakiYer(Vector3 ag)
    {
        int i = agdaki++;
        Vector3 p;
        float yaw;
        if (i < 9)
        {
            yaw = i / 3 * 77f;
            p = ag + Quaternion.Euler(0f, i / 3 * 120f, 0f) * Vector3.forward * 1.6f + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * (i % 3 - 1) * 0.4f;
        }
        else
        {
            yaw = (i - 9) * 30f + 15f;
            p = ag + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 3.4f;
        }
        Quaternion d = Quaternion.Euler(0f, yaw, 0f);
        Vector3 Dokun(Vector3 k) => Physics.Raycast(p + d * k + Vector3.up * 2.5f, Vector3.down, out RaycastHit z, 6f, ~(1 << 2), QueryTriggerInteraction.Ignore) ? z.point : p + d * k;
        Vector3 sag = Dokun(Vector3.right * 0.24f), sol = Dokun(Vector3.left * 0.24f), on = Dokun(Vector3.forward * 0.12f), arka = Dokun(Vector3.back * 0.12f);
        Vector3 normal = Vector3.Cross(on - arka, sag - sol).normalized;
        p.y = (sag.y + sol.y + on.y + arka.y) * 0.25f - 0.015f;
        return new Pose(p, Quaternion.FromToRotation(Vector3.up, normal) * d);
    }

    // Adlı yerin sağına (+) ya da soluna (-) koyar
    LeylekNpc Yanina(string kalip, string yer, float yan)
    {
        Transform t = Yer(yer);
        return Koy(kalip, Zemin(t.position + t.right * yan), t.eulerAngles.y).GetComponent<LeylekNpc>();
    }

    IEnumerator KundakDalgasi(Vector4[] yerler_, int no, string yazi, bool bacadan, Vector3 ag)
    {
        while (true)
        {
            var hepsi = new List<ParasutluKundak>();
            int kurulan = 0, kacan = 0, tutulan = 0, agBasi = agdaki;
            float sonraki = 0f;
            int sinir = yerler_.Length > 1 ? 3 : 0;
            ekran.Bildir("gorev.8.dalga", yazi, no, 4);
            if (fabrikaBasinci != null) fabrikaBasinci.duzey = bacadan ? 1f : 0.6f;
            while (true)
            {
                yield return null;
                MuzikCalar.Iste(MuzikCalar.Parca.Telas);
                if (!Serbest) continue;
                if (Gec())
                {
                    foreach (ParasutluKundak k in hepsi) if (k != null && k.Havada) Destroy(k.gameObject);
                    kacan = 0;
                    break;
                }
                // Bacadan birer birer, ötekiler birlikte
                sonraki -= Time.deltaTime;
                while (kurulan < yerler_.Length && sonraki <= 0f)
                {
                    int i = kurulan++;
                    Vector4 y = yerler_[i];
                    Vector3 p = bacadan ? bacaAgzi : Ust(y.x, y.y) + Vector3.up * y.z;
                    var k = Koy("BantKundagi01", p, 0f).AddComponent<ParasutluKundak>();
                    k.dusus = bacadan ? 2.6f : y.w;
                    k.itis = bacadan ? new Vector3(Random.Range(-26f, 26f), 34f, Random.Range(62f, 84f)) : Vector3.zero;
                    k.agYeri = () => AgdakiYer(ag);
                    k.Kur(System.Array.Find(kaliplar, x => x != null && x.name == "Parasut01"));
                    hepsi.Add(k);
                    if (bacadan) { sonraki = 4.2f; ekran.Buyuk(Metinler.Al("gorev.8.pat"), 0.7f); SesCalar.CalYer(SesAdi.BacaFirlat, p, 300f); SesCalar.CalYer(SesAdi.BebekSaskin, p, 300f, gecikme: 0.2f); }
                }
                ParasutluKundak yakin = null;
                float en = float.MaxValue;
                int t = 0, kc = 0;
                foreach (ParasutluKundak k in hepsi)
                {
                    if (k.Havada && k.dusus < 0f && k.transform.position.y > 176f) k.Kacir();
                    if (k.Tutuldu) t++;
                    else if (k.Kacti) kc++;
                    else
                    {
                        // Önce yere en yakın olan önemlidir
                        float u = Vector3.Distance(k.transform.position, leylek.transform.position) + Mathf.Max(0f, k.transform.position.y) * 0.8f;
                        if (u < en) { en = u; yakin = k; }
                    }
                }
                if (t > tutulan) ekran.Buyuk("+1", 0.5f);
                if (kc > kacan) ekran.Altyazi("kisi.omar", "m8.omar.kacti", 2.6f);
                tutulan = t;
                kacan = kc;
                ekran.PuanVer("gorev.8.tutulan", tutulan + " / " + yerler_.Length);
                if (yakin != null) HedefGoster(yazi, yakin.transform.position, 2.4f); else HedefKapat();
                if (kacan > sinir || kurulan == yerler_.Length && yakin == null) break;
            }
            HedefKapat();
            if (kacan <= sinir) { SesCalar.Cal(SesAdi.HedefTamam, gecikme: 0.5f); yield return new WaitForSeconds(1.6f); yield break; }
            yield return Basarisiz("gorev.8.cok", () => { foreach (ParasutluKundak k in hepsi) if (k != null) Destroy(k.gameObject); agdaki = agBasi; });
        }
    }

    // Görev 9 · müfettişin sınavı: kuleden çıkıp kuleye dönen altı soruluk iki tur
    static readonly Vector4[] soruYerleri =
    {
        new Vector4(-2350f, 60f, 26f, 92f), new Vector4(-2130f, 54f, 6f, 78f), new Vector4(-1970f, 56f, 120f, 25f),
        new Vector4(-2110f, 62f, 268f, 290f), new Vector4(-2390f, 74f, 300f, 268f), new Vector4(-2640f, 82f, 200f, 200f),
    };
    static readonly (string soru, string sol, string sag, bool solda)[][] turlar =
    {
        new[] { ("7 + 5 = ?", "12", "13", true), ("9 - 4 = ?", "6", "5", false), ("6 + 8 = ?", "14", "15", true), ("3 x 4 = ?", "14", "12", false), ("20 - 7 = ?", "12", "13", false), ("5 x 5 = ?", "25", "30", true) },
        new[] { ("9 x 3 = ?", "24", "27", false), ("45 - 18 = ?", "27", "33", true), ("6 x 7 = ?", "48", "42", false), ("96 : 8 = ?", "12", "14", true), ("15 x 4 - 9 = ?", "51", "61", true), ("m9.soru.jacob", "2", "1", false) },
    };

    IEnumerator Gorev9()
    {
        LeylekNpc mufettis = null;
        void Kur()
        {
            if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
            GeciciSil();
            StorkyKoy("KuleStorky");
            Transform t = Yer("KuleKundak1");
            mufettis = Koy("Mufettis01", t.position, 200f).GetComponent<LeylekNpc>();
        }
        yield return Sayfalar("M8_Mufettis", Kur);
        Basladi(9);
        int toplam;
        while (true)
        {
            toplam = 0;
            float kalan = sinavSuresi;
            bool kaldi = false, basladi = false;
            for (int tur = 0; tur < turlar.Length && !kaldi; tur++)
            {
                MatematikParkuru parkur = ParkurKur(tur);
                ekran.Bildir("gorev.9.turUst", "gorev.9.tur", tur + 1, turlar.Length);
                while (!parkur.Bitti && kalan > 0f)
                {
                    yield return null;
                    if (!Serbest || parkur.Bitti) continue;
                    if (Gec()) { parkur.TestBitir(); break; }
                    basladi |= !Yerde;
                    if (basladi && !Yaniyor) kalan -= Time.deltaTime;
                    MatematikParkuru.Soru s = parkur.sorular[parkur.No];
                    HedefGoster("gorev.9.soru", s.yer, 0f, 0f, parkur.No + 1, parkur.sorular.Length);
                    ekran.SoruVer(s.soru, kalan, kalan < 40f);
                    ekran.PuanVer("gorev.9.dogru", parkur.Dogru + " / " + parkur.sorular.Length);
                    bool gorunur = (leylek.transform.position - s.yer).magnitude < 280f;
                    Vector3 ust = Vector3.up * (parkur.yaricap + 3.5f);
                    ekran.DunyaYazisi(0, gorunur ? parkur.Merkez(parkur.No, true) + ust : (Vector3?)null, s.sol);
                    ekran.DunyaYazisi(1, gorunur ? parkur.Merkez(parkur.No, false) + ust : (Vector3?)null, s.sag);
                }
                ekran.DunyaYazisi(0, null);
                ekran.DunyaYazisi(1, null);
                ekran.SoruVer(null, 0f);
                toplam += parkur.Dogru;
                kaldi = kalan <= 0f || parkur.Dogru < gecerNot;
                Destroy(parkur.gameObject, 1f);
                if (kaldi) break;
                // Kuleye dönüş: süre işler
                Coroutine sayan = StartCoroutine(GeriSay(() => kalan, v => kalan = v, 40f));
                yield return Konul(Yer("KuleKonma").position, tur == 0 ? "gorev.9.yarim" : "gorev.9.bitir", 4f, () => kalan <= 0f);
                StopCoroutine(sayan);
                ekran.SureVer(null);
                kaldi = kalan <= 0f;
            }
            ekran.PuanVer(null, null);
            HedefKapat();
            if (!kaldi) break;
            if (Yerde) yield return Konus(false, (mufettis, "m9.kaldi")); else ekran.Altyazi("kisi.mufettis", "m9.kaldi", 3f);
            yield return Basarisiz("gorev.9.kaldi", Kur);
        }
        ekran.Damgala("gorev.9.gecti");
        yield return new WaitForSeconds(1.6f);
        // Geçen sınav 8-12 doğrudur; her sayının kendi sözü ve cevapları vardır (Safa, Oturum 52)
        toplam = Mathf.Clamp(toplam, 8, 12);
        yield return Konus(true, (mufettis, "m9.sonuc." + toplam));

        yield return OfiseGec(GeciciSil);
        yield return Konus(true, (null, "m9.s." + toplam), (icSimone, "m9.simone." + toplam), (null, "m8.storky.4"));
        // Gün sürer: sayfa bitince Storky fabrikanın önündedir
        yield return Sayfalar("M8_Zarf", () =>
        {
            if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
            StorkyKoy("FabrikaOnu");
        });
        SahneyiBirak();
        yield return Tamamlandi(9, false);
    }

    MatematikParkuru ParkurKur(int tur)
    {
        var p = new GameObject("Parkur").AddComponent<MatematikParkuru>();
        p.transform.SetParent(gecici, false);
        p.sorular = new MatematikParkuru.Soru[soruYerleri.Length];
        for (int i = 0; i < p.sorular.Length; i++)
        {
            Vector4 y = soruYerleri[i];
            var (soru, sol, sag, solda) = turlar[tur][i];
            if (soru.StartsWith("m9.")) soru = Metinler.Al(soru);
            // İkinci tur biraz daha alçak ve yüksek noktalardan geçer
            p.sorular[i] = new MatematikParkuru.Soru { yer = new Vector3(y.x, y.y + (tur == 0 ? 0f : i % 2 == 0 ? 14f : -10f), y.z), yon = y.w, soru = soru, sol = sol, sag = sag, dogruSolda = solda };
        }
        p.malzeme = halkaMalzemesi;
        p.gecildi = dogru =>
        {
            SesCalar.Cal(SesAdi.MufettisKalem, gecikme: 0.25f, cesit: dogru ? 0 : 1);     // 0 tik, 1 çizik
            ekran.Altyazi("kisi.mufettis", dogru ? "m8.dogru." + Random.Range(1, 4) : "m9.yanlis", 2.2f);
        };
        return p;
    }
}

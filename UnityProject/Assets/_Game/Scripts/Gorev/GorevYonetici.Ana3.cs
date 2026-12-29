using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Ana görev 7-9 (docs/HIKAYE.md): 7 "Wrong Address", 8 "Baby Boom", 9 "Dr. Genius"
public partial class GorevYonetici
{
    // Ayarlar
    const float yanlisAdresSuresi = 270f, sinavSuresi = 300f;
    const int gecerNot = 4;

    // Görev 7 · iki kundak yer değiştirir. Üç yer vardır: kırmızı kapı, mavi kapı, çeşmenin yanı; gaga tektir
    class KundakYeri
    {
        public Vector3 yer;
        public float yon;
        public string ad;
        public int kundak = -1;             // 0 kırmızı şeritli, 1 mavi şeritli
        public GameObject nesne;
        public IsikKonisi isik;
        public float sayac;
        public bool uyari;
    }

    KundakYeri[] degisYerleri;
    int tasinan, birakis;

    IEnumerator Gorev7()
    {
        // Gece: ilk iki teslimat bitmiş, Janice fişlerle bekliyor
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
            Coroutine sayac = StartCoroutine(GeriSay(() => kalan, v => kalan = v, 45f));
            Coroutine evler = StartCoroutine(UyananEvler());
            Coroutine bakan = StartCoroutine(Gizlen(() => IsikGordu(), 2f, v => gosterge = v));
            gorevYazisi = "ipucu.degis";
            yaziBitis = Time.time + 14f;
            bool fisilti = false, sayildi = false;
            while (kalan > 0f && !(degisYerleri[0].kundak == 0 && degisYerleri[1].kundak == 1))
            {
                yield return null;
                if (!Serbest) continue;
                if (Gec())
                {
                    // Kundaklar yerine
                    model.kundak = false;
                    foreach (KundakYeri y in degisYerleri) { if (y.nesne != null) Destroy(y.nesne); y.kundak = -1; }
                    for (int i = 0; i < 2; i++) { degisYerleri[i].kundak = i; degisYerleri[i].nesne = Koy(SeritliKundak(i), degisYerleri[i].yer, degisYerleri[i].yon); }
                    break;
                }
                if (gosterge >= 1f)
                {
                    // Görüldü: çalıya kaçar, yarım dakika gider
                    gosterge = 0f;
                    kalan -= 30f;
                    StopCoroutine(bakan);
                    ekran.GostergeVer(null);
                    yield return Kararma(() => StorkyKoy(degisYerleri[2].yer + new Vector3(3f, 0f, 3f), 200f), "gorev.7.gordu", "gorev.7.ceza");
                    bakan = StartCoroutine(Gizlen(() => IsikGordu(), 2f, v => gosterge = v));
                    continue;
                }
                KundakYeri hedef = SiradakiYer(out bool alinacak);
                HedefGoster(alinacak ? "gorev.7.al" : hedef == degisYerleri[2] ? "gorev.7.cesme" : "gorev.7.birak", Zemin(hedef.yer), 1.4f, 0f, Metinler.Al(hedef.ad));
                if (tasinan < 0)
                {
                    KundakYeri alinan = System.Array.Find(degisYerleri, y => y.nesne != null && y.nesne.TryGetComponent(out Kundak k) && k.Alindi);
                    if (alinan == null) continue;
                    tasinan = alinan.kundak;
                    alinan.kundak = -1;
                    Destroy(alinan.nesne);
                    alinan.nesne = null;
                    birakis = System.Array.IndexOf(degisYerleri, alinan);
                    if (!fisilti && tasinan == 1) { fisilti = true; ekran.Altyazi("kisi.storky", "m7.s.fisilti", 4f); }
                }
                else
                {
                    // Boş bir yerin başına konunca bırakır (az önce aldığı yer dışında)
                    KundakYeri bos = System.Array.Find(degisYerleri, y => y.kundak < 0 && System.Array.IndexOf(degisYerleri, y) != birakis && Yerde && Vector3.Distance(leylek.transform.position, y.yer) < 2.6f);
                    if (birakis >= 0 && Vector3.Distance(leylek.transform.position, degisYerleri[birakis].yer) > 12f) birakis = -1;
                    if (bos == null) continue;
                    int no = tasinan;
                    tasinan = -1;
                    sureDurur = true;
                    yield return KundakBirak(bos.yer, bos.yon, SeritliKundak(no), g => { bos.nesne = g; g.AddComponent<Kundak>(); });
                    bos.kundak = no;
                    sureDurur = false;
                    KomsuUyandir();
                    if (!sayildi && degisYerleri[0].kundak == 0 && degisYerleri[1].kundak == 1) { sayildi = true; ekran.Altyazi("kisi.storky", "m7.s.say", 5f); }
                }
            }
            StopCoroutine(sayac);
            StopCoroutine(evler);
            ekran.DunyaYazisi(0, null);
            ekran.DunyaYazisi(1, null);
            StopCoroutine(bakan);
            ekran.SureVer(null);
            ekran.GostergeVer(null);
            if (kalan > 0f) break;
            SesCalar.Cal(SesAdi.SaatVurusu, gecikme: 0.5f, menu: true);      // süre bitti: saat altı
            yield return Basarisiz("gorev.7.alti", DegisKur);
        }
        ekran.Damgala("gorev.7.oldu");
        yield return new WaitForSeconds(4.5f);

        yield return Sayfalar("M7_Sabah", () =>
        {
            GeciciSil();
            GunSaati.Gec(GunSaati.Vakit.Safak);
            StorkyKoy("AvluKonma");
            janice = Kisi("Janice01", "AvluOmar");
        });
        yield return KonusmayaGit(janice, "gorev.janiceKonus");
        yield return Konus(false, (janice, "m7.janice.4"), (null, "m7.s.4"));
        yield return Tamamlandi(7, true);
    }

    static string SeritliKundak(int no) => no == 0 ? "KirmiziKundak" : "MaviKundak";

    // Meydanın iki yanındaki iki kapı ve çeşme; kundaklar yanlış kapılarda
    void DegisKur()
    {
        GeciciSil();
        GunSaati.Gec(GunSaati.Vakit.Gece);
        model.kundak = false;
        Transform kirmizi = Yer("Pano12"), mavi = Yer("Pano05");
        degisYerleri = new[]
        {
            new KundakYeri { yer = kirmizi.position, yon = kirmizi.eulerAngles.y, ad = "gorev.7.kirmizi", kundak = 1 },
            new KundakYeri { yer = mavi.position, yon = mavi.eulerAngles.y, ad = "gorev.7.mavi", kundak = 0 },
            new KundakYeri { yer = Ust(2549f, 6f), yon = 200f, ad = "gorev.7.cesmeAd" },
        };
        tasinan = birakis = -1;
        for (int i = 0; i < 3; i++)
        {
            KundakYeri y = degisYerleri[i];
            if (y.kundak >= 0)
            {
                y.nesne = Koy(SeritliKundak(y.kundak), y.yer, y.yon);
                y.nesne.AddComponent<Kundak>();
            }
            Quaternion d = Quaternion.Euler(0f, y.yon, 0f);
            if (i < 2)
            {
                // Kapının rengini balon söyler
                BalonBagla(i == 0 ? "BalonKirmizi01" : "BalonMavi01", Zemin(y.yer + d * new Vector3(1.9f, 0.5f, 0.9f)), y.yon);
                y.isik = IsikKonisi.Kur(gecici, y.yer + d * new Vector3(-0.6f, 5.2f, 0.4f), Zemin(y.yer + d * new Vector3(0f, 1f, 2.4f)), 3.6f, huzmeMalzemesi);
                y.sayac = 5f + i * 4f;
            }
            GeceLambasi(y.yer + d * new Vector3(0.8f, 2.2f, 0.9f), 1.3f);
        }
        komsular.Clear();
        StorkyKoy(Ust(2545f, 14f), 180f);
    }

    // Sıradaki yer önerisi: en az taşımayla biten yol
    KundakYeri SiradakiYer(out bool alinacak)
    {
        KundakYeri k = degisYerleri[0], m = degisYerleri[1], c = degisYerleri[2];
        alinacak = tasinan < 0;
        if (!alinacak) { KundakYeri kendi = tasinan == 0 ? k : m; return kendi.kundak < 0 ? kendi : c; }
        if (k.kundak == 1) return k;
        if (m.kundak == 0) return m;
        return c;
    }

    // Pencereler: horultu varken ev uykudadır; kesilince birazdan yanar
    readonly List<IsikKonisi> komsular = new List<IsikKonisi>();
    IEnumerator UyananEvler()
    {
        var horultular = new SurenSes[2];
        while (true)
        {
            yield return null;
            if (!Serbest) continue;
            for (int i = 0; i < 2; i++)
            {
                KundakYeri y = degisYerleri[i];
                if (y.isik == null) continue;
                y.sayac -= Time.deltaTime;
                bool yanik = y.sayac < 0f, sessiz = y.sayac < 2f;
                y.isik.acik = yanik;
                if (horultular[i] == null) horultular[i] = SurenSes.Kur(y.isik.transform, y.isik.transform.position, SesAdi.Horlama, 45f, 0f);
                if (sessiz && horultular[i].duzey > 0f) SesCalar.CalYer(SesAdi.HorlamaKesildi, y.isik.transform.position, 60f);
                horultular[i].duzey = sessiz ? 0f : 1f;
                Vector3 ust = y.isik.transform.position + Vector3.up * 0.8f;
                ekran.DunyaYazisi(i, Yatay(leylek.transform.position - y.yer) < 60f && !yanik ? ust : (Vector3?)null, Metinler.Al(sessiz ? "m7.sessiz" : (int)(Time.time * 0.8f) % 2 == 0 ? "m7.horultu1" : "m7.horultu2"));
                if (y.sayac < -3.4f) y.sayac = Random.Range(7f, 11f);
            }
            for (int i = 0; i < komsular.Count; i++) if (komsular[i] != null) komsular[i].acik = Mathf.Repeat(Time.time + i * 3.1f, 9f) < 3.6f;
        }
    }

    // Her bırakıştan sonra meydanda bir komşu daha uyanır
    void KomsuUyandir()
    {
        Vector3[] yerler_ = { new Vector3(2566f, 0f, -14f), new Vector3(2520f, 0f, -6f), new Vector3(2590f, 0f, -20f) };
        if (komsular.Count >= yerler_.Length) return;
        Vector3 p = yerler_[komsular.Count], y = Ust(p.x, p.z);
        komsular.Add(IsikKonisi.Kur(gecici, y + new Vector3(0f, 8f, -9f), y, 4.2f, huzmeMalzemesi));
    }

    bool IsikGordu()
    {
        if (leylek.transform.position.y > degisYerleri[2].yer.y + 7f) return false;
        foreach (KundakYeri y in degisYerleri) if (y.isik != null && y.isik.Goruyor) return true;
        foreach (IsikKonisi k in komsular) if (k != null && k.Goruyor) return true;
        return false;
    }

    // Görev 8 · bacadan fırlayan kundaklar: yanından geç, ipini çek. Üçten fazlası kaçarsa dalga yeniden başlar
    static readonly Vector3 bacaAgzi = new Vector3(-2620f, 40f, 400f), agYeri = new Vector3(-2466f, 9f, 240f);

    SurenSes fabrikaBasinci;
    IEnumerator Gorev8()
    {
        Vector3 ag = Ust(agYeri.x, agYeri.z);
        void AgKur()
        {
            for (int i = 0; i < 3; i++) Koy("AgYigini01", ag + Quaternion.Euler(0f, i * 120f, 0f) * Vector3.forward * 1.6f, i * 77f);
        }
        AgKur();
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
        yield return Konus(false, (null, "m8.s.2"), (patron, "m8.simone.rekor"), (omar, "m8.omar.3"), (janice, "m8.janice.merkez"), (patron, "m8.simone.tebrik"), (janice, "m8.janice.teftis"));
        yield return Tamamlandi(8, false);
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
            int kurulan = 0, kacan = 0, tutulan = 0;
            float sonraki = 0f;
            int sinir = yerler_.Length > 1 ? 3 : 0;
            ekran.Bildir("gorev.8.dalga", yazi, no, 4);
            if (fabrikaBasinci != null) fabrikaBasinci.duzey = bacadan ? 1f : 0.6f;
            while (true)
            {
                yield return null;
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
                    k.ag = ag + new Vector3(Random.Range(-1.4f, 1.4f), 0.5f, Random.Range(-1.4f, 1.4f));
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
            yield return Basarisiz("gorev.8.cok", () => { foreach (ParasutluKundak k in hepsi) if (k != null) Destroy(k.gameObject); });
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
        yield return Konus(true, (mufettis, toplam >= 12 ? "m9.sonuc.3" : toplam >= 10 ? "m9.sonuc.2" : "m9.sonuc.1"));

        yield return OfiseGec(GeciciSil);
        yield return Konus(true, (null, "m8.storky.3"), (icSimone, "m9.simone.1a"), (null, "m8.storky.4"));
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

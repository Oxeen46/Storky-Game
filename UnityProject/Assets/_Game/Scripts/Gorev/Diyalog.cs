using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Oyunun içindeki konuşma (docs/HIKAYE.md bölüm 7): iki taraf birbirine döner, kamera yaklaşır, altta isim ve altyazı çıkar.
// Yazı harf harf gelir; ilk basış yazıyı tamamlar, sonraki basış sıradaki satıra geçer. Daha önce izlenmiş konuşma atlanabilir. Uçarken konuşulmaz.
// Konuşma başlarken Storky karşısındakinden belli bir uzaklığa çekilir; gagalar iç içe geçmez (Safa, Oturum 48).
// Arada ya da dibinde başka biri duruyorsa Storky karşısındakinin çevresinde açık bir yere yürür; yürüyüp geçenler sayılmaz (Safa, Oturum 51).
// Kamera, dinleyenin omzunun arkasından konuşana bakar. Storky konuşurken yerinden oynamaz: hep karşısındakini gösterir (Safa, Oturum 50).
// Başka biri söze girince ona keser, kaymaz. Adın yanında konuşanın yüzü durur.
[RequireComponent(typeof(GorevEkrani))]
public class Diyalog : MonoBehaviour
{
    // Konuşan ya da dinleyen; null olan taraf Storky'dir
    public readonly struct Satir
    {
        public readonly Canli kim, kime;
        public readonly string ad, metin;
        // Doluysa omuz kamerası yerine bu çekim kullanılır (önü eşyayla kapalı yerler, konuşulan şeyi gösterme)
        public readonly Cekim? cekim;
        public Satir(Canli kim, Canli kime, string ad, string metin, Cekim? cekim = null)
        {
            this.kim = kim;
            this.kime = kime;
            this.ad = ad;
            this.metin = metin;
            this.cekim = cekim;
        }
    }

    // Sabit kamera (dünya)
    public readonly struct Cekim
    {
        public readonly Vector3 yer, hedef;
        public readonly float gorus;
        public Cekim(Vector3 yer, Vector3 hedef, float gorus)
        {
            this.yer = yer;
            this.hedef = hedef;
            this.gorus = gorus;
        }
    }

    // Ayarlar
    [Tooltip("Saniyede yazılan harf.")]
    [SerializeField, Min(5f)] float yaziHizi = 48f;
    [Tooltip("Karşısındakine dönme hızı (derece/sn).")]
    [SerializeField, Min(30f)] float donmeHizi = 300f;
    [Tooltip("Kameranın dinleyenin başına göre yeri: yana, yukarı, arkaya (m).")]
    [SerializeField] Vector3 omuz = new Vector3(0.62f, 0.16f, 0.75f);
    [SerializeField, Range(20f, 70f)] float gorusAcisi = 38f;

    [Tooltip("İki konuşanın arası (m): leylekle ve ondan küçük ya da insan olanla.")]
    [SerializeField] Vector2 aralik = new Vector2(2.05f, 1.7f);

    const float storkyBasYuksekligi = 0.95f, kameraPayi = 0.2f, konusmaTekrari = 2f;

    // Durum
    public static bool Acik { get; private set; }

    GorevEkrani ekran;
    LeylekHareket leylek;
    LeylekGiris giris;
    LeylekModel model;
    LeylekKamera kamera;
    Coroutine akis;
    float yan = 1f;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => Acik = false;

    void Awake()
    {
        ekran = GetComponent<GorevEkrani>();
        leylek = FindAnyObjectByType<LeylekHareket>();
        kamera = FindAnyObjectByType<LeylekKamera>();
        giris = leylek.GetComponent<LeylekGiris>();
        model = leylek.GetComponent<LeylekModel>();
    }

    void OnDisable() => Kapat();

    // Konuşmayı başlatır. sahnedeKal: bitince kamera ve kontrol geri verilmez (ardından çizgi roman gelir).
    public void Baslat(Satir[] satirlar, Action bitti, bool sahnedeKal = false)
    {
        if (akis != null) StopCoroutine(akis);
        Acik = true;
        giris.etkin = false;
        akis = StartCoroutine(Akis(satirlar, bitti, sahnedeKal));
    }

    // Yarıda keser (başka kayda geçilince)
    public void Kapat()
    {
        if (akis != null) StopCoroutine(akis);
        akis = null;
        if (!Acik) return;
        Acik = false;
        SesCalar.KonusmaSus();
        ekran.DiyalogKapat();
        if (kamera != null) kamera.SahnedenCik(true);
        if (giris != null) giris.etkin = true;
    }

    // Akış
    IEnumerator Akis(Satir[] satirlar, Action bitti, bool sahnedeKal)
    {
        YanSec(satirlar[0]);
        yield return null;      // etkileşim basışı ilk satırı geçmesin
        yield return YereGec(satirlar);
        yield return AralikAc(satirlar[0]);
        YanSec(satirlar[0]);
        // İzlenmiş konuşma atlanabilir: ilk sözü ve satır sayısı onu tanıtır
        string kimlik = satirlar[0].metin + "_" + satirlar.Length;
        bool atlanir = AtlamaIpucu.Izlendi(kimlik), atlandi = false;
        for (int i = 0; i < satirlar.Length; i++)
        {
            Satir s = satirlar[i];
            if (atlandi) break;
            KamerayiKoy(satirlar, i);
            Konustur(s.kim, true);
            string metin = Metinler.Al(s.metin), ad = Metinler.Al(s.ad);
            float harf = 0f, sonrakiKonusma = 0f;
            Homurtu.Soyle(s.ad, metin);
            while (true)
            {
                yield return null;
                if (Duraklatildi) continue;
                giris.etkin = false;        // ana menüden dönünce açılmış olabilir
                Birbirine(s);
                bool bitmedi = harf < metin.Length;
                if (bitmedi && s.kim == null && Time.time >= sonrakiKonusma)
                {
                    sonrakiKonusma = Time.time + konusmaTekrari;
                    model.Konus();
                }
                if (AtlamaIpucu.TestGecti || atlanir && ekran.DiyalogAtla()) { atlandi = true; break; }
                bool basildi = IleriBasildi();
                if (basildi) SesCalar.Cal(SesAdi.Ileri);
                if (basildi && !bitmedi) break;
                harf = basildi ? metin.Length : harf + yaziHizi * Time.deltaTime;
                if (harf >= metin.Length) Konustur(s.kim, false);
                ekran.DiyalogGoster(s.ad, ad, metin, Mathf.Min(metin.Length, (int)harf));
            }
            Konustur(s.kim, false);
        }

        AtlamaIpucu.Isaretle(kimlik);
        SesCalar.KonusmaSus();
        ekran.DiyalogKapat();
        if (!sahnedeKal)
        {
            kamera.SahnedenCik();
            yield return null;      // son basış zıplama sayılmasın
            yield return null;
            giris.etkin = true;
        }
        Acik = false;
        akis = null;
        bitti?.Invoke();
    }

    static bool Duraklatildi => AyarlarMenusu.Acik || AnaMenu.Acik || HaritaEkrani.Mesgul || HataBildirimi.Mesgul;

    // Yalnızca ekranda gösterilen tuş ("ileri", Tuslar.Simgeler) ilerletir; çizgi roman da bunu kullanır (Safa, Oturum 50)
    public static bool IleriBasildi() =>
        Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame || Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame;

    // Leylek ve köylü aynı sözle konuşur ve susar
    static void Konustur(Canli kim, bool konusuyor)
    {
        if (kim is LeylekNpc l) l.TavirDegistir(konusuyor ? LeylekNpc.Tavir.Konusma : LeylekNpc.Tavir.Bekleme);
        else if (kim is Koylu k) k.DurusVer(konusuyor ? k.konusmaKlibi : "Bekleme");
    }

    // Yer seçimi: karşısındakinin çevresindeki açılardan, araya kimsenin girmediği en yakını
    const float kisiAraligi = 1.2f, hatAraligi = 0.75f, yerlesmeHizi = 4.2f, yerlesmeSuresi = 2f;

    IEnumerator YereGec(Satir[] satirlar)
    {
        Canli es = satirlar[0].kim != null ? satirlar[0].kim : satirlar[0].kime;
        if (es == null || satirlar[0].cekim != null) yield break;
        // Konuşmaya katılanların hepsi görülmeli
        var katilan = new List<Canli> { es };
        foreach (Satir s in satirlar)
        {
            if (s.kim != null && !katilan.Contains(s.kim)) katilan.Add(s.kim);
            if (s.kime != null && !katilan.Contains(s.kime)) katilan.Add(s.kime);
        }
        Vector3 merkez = es.transform.position, simdi = leylek.transform.position - merkez;
        simdi.y = 0f;
        if (simdi.sqrMagnitude < 0.01f) simdi = es.transform.forward;
        float uzaklik = es is LeylekNpc ? aralik.x : aralik.y;
        float simdikiAci = Mathf.Atan2(simdi.x, simdi.z) * Mathf.Rad2Deg;
        float enIyi = Engel(merkez + simdi.normalized * Mathf.Max(simdi.magnitude, uzaklik), es, katilan);
        if (enIyi < 0.05f) yield break;
        float sapma = 0f;
        for (int i = 1; i <= 18; i++)
        {
            float a = (i + 1) / 2 * 20f * (i % 2 == 0 ? -1f : 1f);
            Vector3 yer = merkez + Quaternion.Euler(0f, simdikiAci + a, 0f) * Vector3.forward * uzaklik;
            if (!YerUygun(ref yer, merkez)) continue;
            float puan = Engel(yer, es, katilan) + Mathf.Abs(a) / 180f * 0.6f;
            if (puan >= enIyi) continue;
            enIyi = puan;
            sapma = a;
        }
        if (sapma == 0f) yield break;

        // Karşısındakinin çevresinden dolaşarak yürür; bu sırada kimseye takılmaz
        float hedefAci = simdikiAci + sapma, aci = simdikiAci, r = simdi.magnitude;
        for (float sure = 0f; sure < yerlesmeSuresi; sure += Time.deltaTime)
        {
            foreach (Canli c in CanliYonetici.Cevre) if (c != null && c != es) c.gecilir = true;
            r = Mathf.MoveTowards(r, uzaklik, yerlesmeHizi * 0.6f * Time.deltaTime);
            aci = Mathf.MoveTowards(aci, hedefAci, yerlesmeHizi / uzaklik * Mathf.Rad2Deg * Time.deltaTime);
            Vector3 hedef = merkez + Quaternion.Euler(0f, aci, 0f) * Vector3.forward * r, d = hedef - leylek.transform.position;
            d.y = 0f;
            bool vardi = aci == hedefAci && Mathf.Abs(r - uzaklik) < 0.01f;
            if (vardi && d.sqrMagnitude < 0.01f) break;
            leylek.Kay(Vector3.ClampMagnitude(d, yerlesmeHizi * 1.3f * Time.deltaTime), true);
            float kalan = Mathf.Abs(hedefAci - aci) * Mathf.Deg2Rad * uzaklik;
            if (kalan > 0.8f && d.sqrMagnitude > 1e-6f) leylek.Don(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, donmeHizi * 1.5f * Time.deltaTime);
            else Birbirine(satirlar[0]);
            yield return null;
        }
    }

    // Storky burada dursa kaç kişi dibinde ya da konuştuğuyla arasında kalır (0: hiç)
    float Engel(Vector3 yer, Canli es, List<Canli> katilan)
    {
        float puan = 0f;
        foreach (Canli c in CanliYonetici.Cevre)
        {
            if (c == null || c == es || c.YerDegistirir || c.Gorunum <= 0f) continue;
            Vector3 p = c.transform.position;
            if (Mathf.Abs(p.y - yer.y) > 2f) continue;
            float yakin = Yatay(p - yer);
            if (yakin < kisiAraligi) puan += 1f + 2f * (kisiAraligi - yakin);
            foreach (Canli k in katilan)
            {
                if (k == c) continue;
                // Kamera Storky'nin omzunun arkasındadır; hat oradan başlar
                Vector3 h = k.transform.position, geri = yer - h;
                geri.y = 0f;
                float hat = HataUzaklik(p, yer + geri.normalized * omuz.z, h);
                if (hat < hatAraligi) puan += (k == es ? 1f : 0.5f) + (hatAraligi - hat);
            }
        }
        return puan;
    }

    static float Yatay(Vector3 v) => new Vector2(v.x, v.z).magnitude;

    // Noktanın a-b doğru parçasına yatay uzaklığı
    static float HataUzaklik(Vector3 p, Vector3 a, Vector3 b)
    {
        Vector2 ab = new Vector2(b.x - a.x, b.z - a.z), ap = new Vector2(p.x - a.x, p.z - a.z);
        float t = Mathf.Clamp01(Vector2.Dot(ap, ab) / Mathf.Max(ab.sqrMagnitude, 1e-4f));
        return (ap - ab * t).magnitude;
    }

    // Zemini var, düz, üstü boş ve karşısındakiyle arasında duvar yok
    bool YerUygun(ref Vector3 yer, Vector3 merkez)
    {
        int maske = kamera.carpismaKatmanlari;
        if (!Physics.Raycast(yer + Vector3.up * 1.2f, Vector3.down, out RaycastHit h, 2f, maske, QueryTriggerInteraction.Ignore)) return false;
        if (Mathf.Abs(h.point.y - merkez.y) > 0.45f || h.normal.y < 0.86f) return false;
        yer = h.point;
        if (Physics.CheckCapsule(yer + Vector3.up * 0.62f, yer + Vector3.up * 1.1f, 0.32f, maske, QueryTriggerInteraction.Ignore)) return false;
        return !Physics.Linecast(yer + Vector3.up * 0.8f, merkez + Vector3.up * 0.8f, maske, QueryTriggerInteraction.Ignore);
    }

    // Storky geri çekilir; arkası kapalıysa karşısındaki çekilir. Kamera bu sırada yaklaşmaya başlar
    IEnumerator AralikAc(Satir s)
    {
        Canli es = s.kim != null ? s.kim : s.kime;
        if (es == null) yield break;
        float istenen = es is LeylekNpc ? aralik.x : aralik.y, sure = 0f;
        while (sure < 0.7f)
        {
            Vector3 d = leylek.transform.position - es.transform.position;
            d.y = 0f;
            if (d.magnitude >= istenen - 0.03f) yield break;
            Vector3 yon = d.sqrMagnitude > 0.01f ? d.normalized : es.transform.forward;
            Vector3 once = leylek.transform.position;
            leylek.Kay(yon * Mathf.Min(istenen - d.magnitude, 2.6f * Time.deltaTime));
            if (sure > 0.05f && (leylek.transform.position - once).sqrMagnitude < 1e-6f) es.transform.position -= yon * Mathf.Min(istenen - d.magnitude, 2.6f * Time.deltaTime);
            Birbirine(s);
            sure += Time.deltaTime;
            yield return null;
        }
    }

    // İki taraf birbirine döner
    void Birbirine(Satir s)
    {
        float adim = donmeHizi * Time.deltaTime;
        Don(s.kim, Yer(s.kime), adim);
        Don(s.kime, Yer(s.kim), adim);
    }

    void Don(Canli kim, Vector3 hedef, float adim)
    {
        Vector3 yon = hedef - Yer(kim);
        float yaw = Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg;
        if (kim == null) leylek.Don(yaw, adim);
        else kim.transform.rotation = Quaternion.RotateTowards(kim.transform.rotation, Quaternion.Euler(0f, yaw, 0f), adim);
    }

    Vector3 Yer(Canli kim) => kim == null ? leylek.transform.position : kim.transform.position;
    // Leyleğin başı canlandırmayla oynadığı için ayağından ölçülür
    Vector3 Bas(Canli kim) => kim == null ? leylek.transform.position + Vector3.up * storkyBasYuksekligi : kim is LeylekNpc ? kim.transform.position + Vector3.up * (storkyBasYuksekligi * kim.transform.lossyScale.y) : kim.BasYeri + Vector3.up * 0.1f;

    // Kamera
    Canli bakilan;
    void KamerayiKoy(Satir[] satirlar, int no)
    {
        Satir s = satirlar[no];
        if (s.cekim is Cekim c) { kamera.SahneyeGec(c.yer, c.hedef, c.gorus, no > 0); bakilan = null; return; }
        // Storky'nin sözünde kamera karşısındakinde kalır; konuşan baştan Storky'yse dinleyeni gösterir
        Canli gosterilen = s.kim != null ? s.kim : s.kime;
        if (no == 0) bakilan = null;
        if (gosterilen == null || gosterilen == bakilan) return;
        kamera.SahneyeGec(KameraYeri(new Satir(gosterilen, null, "", ""), yan), Bas(gosterilen) + Vector3.down * 0.17f, gorusAcisi, bakilan != null);
        bakilan = gosterilen;
    }

    Vector3 KameraYeri(Satir s, float y)
    {
        Vector3 dinleyen = Bas(s.kime), yon = Vector3.ProjectOnPlane(Bas(s.kim) - dinleyen, Vector3.up).normalized;
        // Yan, konuşan değişince ters dönmesin: sıra Storky'deyken eksen çevrilir
        Vector3 sag = Vector3.Cross(Vector3.up, yon) * (s.kim == null ? -y : y);
        Vector3 yer = dinleyen + sag * omuz.x + Vector3.up * omuz.y - yon * omuz.z;
        Vector3 giden = yer - dinleyen;
        float uzak = giden.magnitude;
        if (Physics.SphereCast(dinleyen, kameraPayi, giden / uzak, out RaycastHit h, uzak, kamera.carpismaKatmanlari, QueryTriggerInteraction.Ignore)) uzak = h.distance;
        return dinleyen + giden.normalized * uzak;
    }

    // Bu yandan bakınca konuşanın önüne giren var mı
    float KadrajEngeli(Satir s, float y)
    {
        Canli es = s.kim != null ? s.kim : s.kime;
        if (es == null) return 0f;
        Vector3 k = KameraYeri(new Satir(es, null, "", ""), y);
        float puan = 0f;
        foreach (Canli c in CanliYonetici.Cevre)
        {
            if (c == null || c == es || c.YerDegistirir || c.Gorunum <= 0f || Mathf.Abs(c.transform.position.y - es.transform.position.y) > 2f) continue;
            puan += Mathf.Max(0f, 0.6f - HataUzaklik(c.transform.position, k, es.transform.position)) * 2f;
        }
        return puan;
    }

    // Kameranın iki yandan daha açık olanı bütün konuşma boyunca kullanılır
    void YanSec(Satir s) => yan = Aciklik(s, 1f) >= Aciklik(s, -1f) ? 1f : -1f;

    float Aciklik(Satir s, float y)
    {
        var ters = new Satir(s.kime, s.kim, "", "");
        return Vector3.Distance(KameraYeri(s, y), Bas(s.kime)) + Vector3.Distance(KameraYeri(ters, y), Bas(ters.kime)) - KadrajEngeli(s, y);
    }
}

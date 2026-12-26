using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Oyunun içindeki konuşma (docs/HIKAYE.md bölüm 7): iki taraf birbirine döner, kamera yaklaşır, altta isim ve altyazı çıkar.
// Yazı harf harf gelir; ilk basış yazıyı tamamlar, sonraki basış sıradaki satıra geçer. Uçarken konuşulmaz.
// Kamera, dinleyenin omzunun arkasından konuşana bakar; konuşan değişince karşı omza keser, hep aynı yanda kalır.
[RequireComponent(typeof(GorevEkrani))]
public class Diyalog : MonoBehaviour
{
    // Konuşan ya da dinleyen; null olan taraf Storky'dir
    public readonly struct Satir
    {
        public readonly LeylekNpc kim, kime;
        public readonly string ad, metin;
        // Doluysa omuz kamerası yerine bu çekim kullanılır (önü eşyayla kapalı yerler, konuşulan şeyi gösterme)
        public readonly Cekim? cekim;
        public Satir(LeylekNpc kim, LeylekNpc kime, string ad, string metin, Cekim? cekim = null)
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
        ekran.DiyalogKapat();
        if (kamera != null) kamera.SahnedenCik(true);
        if (giris != null) giris.etkin = true;
    }

    // Akış
    IEnumerator Akis(Satir[] satirlar, Action bitti, bool sahnedeKal)
    {
        YanSec(satirlar[0]);
        yield return null;      // etkileşim basışı ilk satırı geçmesin
        foreach (Satir s in satirlar)
        {
            KamerayiKoy(s);
            if (s.kim != null) s.kim.TavirDegistir(LeylekNpc.Tavir.Konusma);
            string metin = Metinler.Al(s.metin), ad = Metinler.Al(s.ad);
            float harf = 0f, sonrakiKonusma = 0f;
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
                bool basildi = IleriBasildi();
                if (basildi && !bitmedi) break;
                harf = basildi ? metin.Length : harf + yaziHizi * Time.deltaTime;
                if (harf >= metin.Length && s.kim != null) s.kim.TavirDegistir(LeylekNpc.Tavir.Bekleme);
                ekran.DiyalogGoster(ad, metin, Mathf.Min(metin.Length, (int)harf));
            }
            if (s.kim != null) s.kim.TavirDegistir(LeylekNpc.Tavir.Bekleme);
        }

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

    static bool IleriBasildi()
    {
        var k = Keyboard.current;
        var f = Mouse.current;
        var p = Gamepad.current;
        return k != null && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame) || f != null && f.leftButton.wasPressedThisFrame
               || p != null && p.buttonSouth.wasPressedThisFrame;
    }

    // İki taraf birbirine döner
    void Birbirine(Satir s)
    {
        float adim = donmeHizi * Time.deltaTime;
        Don(s.kim, Yer(s.kime), adim);
        Don(s.kime, Yer(s.kim), adim);
    }

    void Don(LeylekNpc kim, Vector3 hedef, float adim)
    {
        Vector3 yon = hedef - Yer(kim);
        float yaw = Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg;
        if (kim == null) leylek.Don(yaw, adim);
        else kim.transform.rotation = Quaternion.RotateTowards(kim.transform.rotation, Quaternion.Euler(0f, yaw, 0f), adim);
    }

    Vector3 Yer(LeylekNpc kim) => kim == null ? leylek.transform.position : kim.transform.position;
    // Başın yeri canlandırmayla oynadığı için ayağından ölçülür
    Vector3 Bas(LeylekNpc kim) => kim == null ? leylek.transform.position + Vector3.up * storkyBasYuksekligi : kim.transform.position + Vector3.up * (storkyBasYuksekligi * kim.transform.lossyScale.y);

    // Kamera
    void KamerayiKoy(Satir s)
    {
        if (s.cekim is Cekim c) kamera.SahneyeGec(c.yer, c.hedef, c.gorus);
        else kamera.SahneyeGec(KameraYeri(s, yan), Bas(s.kim) + Vector3.down * 0.17f, gorusAcisi);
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

    // Kameranın iki yandan daha açık olanı bütün konuşma boyunca kullanılır
    void YanSec(Satir s) => yan = Aciklik(s, 1f) >= Aciklik(s, -1f) ? 1f : -1f;

    float Aciklik(Satir s, float y)
    {
        var ters = new Satir(s.kime, s.kim, "", "");
        return Vector3.Distance(KameraYeri(s, y), Bas(s.kime)) + Vector3.Distance(KameraYeri(ters, y), Bas(ters.kime));
    }
}

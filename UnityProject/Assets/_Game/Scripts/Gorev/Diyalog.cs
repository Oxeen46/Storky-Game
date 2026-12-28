using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Oyunun içindeki konuşma (docs/HIKAYE.md bölüm 7): iki taraf birbirine döner, kamera yaklaşır, altta isim ve altyazı çıkar.
// Yazı harf harf gelir; ilk basış yazıyı tamamlar, sonraki basış sıradaki satıra geçer. Daha önce izlenmiş konuşma atlanabilir. Uçarken konuşulmaz.
// Konuşma başlarken Storky karşısındakinden belli bir uzaklığa çekilir; gagalar iç içe geçmez (Safa, Oturum 48).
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
        ekran.DiyalogKapat();
        if (kamera != null) kamera.SahnedenCik(true);
        if (giris != null) giris.etkin = true;
    }

    // Akış
    IEnumerator Akis(Satir[] satirlar, Action bitti, bool sahnedeKal)
    {
        YanSec(satirlar[0]);
        yield return null;      // etkileşim basışı ilk satırı geçmesin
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
                if (atlanir && ekran.DiyalogAtla()) { atlandi = true; break; }
                bool basildi = IleriBasildi();
                if (basildi && !bitmedi) break;
                harf = basildi ? metin.Length : harf + yaziHizi * Time.deltaTime;
                if (harf >= metin.Length) Konustur(s.kim, false);
                ekran.DiyalogGoster(s.ad, ad, metin, Mathf.Min(metin.Length, (int)harf));
            }
            Konustur(s.kim, false);
        }

        AtlamaIpucu.Isaretle(kimlik);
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

    // Kameranın iki yandan daha açık olanı bütün konuşma boyunca kullanılır
    void YanSec(Satir s) => yan = Aciklik(s, 1f) >= Aciklik(s, -1f) ? 1f : -1f;

    float Aciklik(Satir s, float y)
    {
        var ters = new Satir(s.kime, s.kim, "", "");
        return Vector3.Distance(KameraYeri(s, y), Bas(s.kime)) + Vector3.Distance(KameraYeri(ters, y), Bas(ters.kime));
    }
}

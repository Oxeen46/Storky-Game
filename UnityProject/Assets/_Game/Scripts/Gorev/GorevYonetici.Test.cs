using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Test araçları; son sürümde "testSurumu" kapatılınca hiçbiri çalışmaz (Safa, Oturum 51).
// F8 basılı (kolda D-pad sağ): o an hangi hedef varsa geçilir. Ana, yan görev ve mini oyunda aynıdır; konuşma ve çizgi roman da geçilir.
// F6 (kolda D-pad yukarı): test paneli (TestPaneli). Bütün işler tek tıkla buradan başlar.
// Bir hedefi bekleyen her döngü Gec() sorar: doğru dönünce hedef yapılmış sayılır, gerekiyorsa Storky hedefin yanına konur.
public partial class GorevYonetici
{
    // Durum
    const float gecTutma = 0.45f, gecOmru = 0.5f;
    float gecBasili, gecBitis;
    bool gecTuketildi, testHizli;       // testHizli: panelden "konuşmasız" başlatıldı; konuşma, sayfa ve kartlar atlanır

    public static bool TestAcik => Aktif != null && Aktif.testSurumu;
    public static float GecOrani => Aktif == null || Aktif.gecTuketildi ? 0f : Mathf.Clamp01(Aktif.gecBasili / gecTutma);
    public static event Action<bool> GecSonucu;     // hedef geçildi mi, geçilecek hedef yok muydu

    // Geçme tuşu
    void TestGuncelle()
    {
        if (!testSurumu) return;
        var k = UnityEngine.InputSystem.Keyboard.current;
        var kol = UnityEngine.InputSystem.Gamepad.current;
        bool basili = !TestPaneli.Acik && !AnaMenu.Acik && !AyarlarMenusu.Acik && !HaritaEkrani.Acik && !HataBildirimi.Mesgul && !GorevKartlari.Acik
                      && (k != null && !k.shiftKey.isPressed && k.f8Key.isPressed || kol != null && kol.dpad.right.isPressed);
        gecBasili = basili ? gecBasili + Time.unscaledDeltaTime : 0f;
        if (!basili) gecTuketildi = false;
        if (gecBasili >= gecTutma && !gecTuketildi) TestGec();
        if (gecBitis > 0f && Time.unscaledTime > gecBitis) { gecBitis = 0f; GecSonucu?.Invoke(false); }
    }

    // Sıradaki hedefi geçer (tuş ve denemeler çağırır)
    public static void TestGec()
    {
        if (Aktif == null) return;
        Aktif.gecTuketildi = true;
        if (Diyalog.Acik || CizgiRoman.Acik) { AtlamaIpucu.TestAtla(); GecSonucu?.Invoke(true); }
        else Aktif.gecBitis = Time.unscaledTime + gecOmru;
    }

    // Bekleyen hedef sorar; bir kez doğru döner
    bool Gec()
    {
        if (gecBitis <= 0f) return false;
        gecBitis = 0f;
        GecSonucu?.Invoke(true);
        return true;
    }

    // Storky'yi hedefe koyar; iç mekândaysa önce dışarı çıkarır
    void TestYerde(Vector3 yer, float? yaw = null)
    {
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        StorkyKoy(yer, yaw ?? leylek.Yaw);
    }

    void TestHavada(Vector3 yer, Vector3 bakilan)
    {
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        Physics.SyncTransforms();
        float yaw = Duz(bakilan - yer).sqrMagnitude > 0.01f ? YanYon(bakilan - yer) : leylek.Yaw;
        leylek.HavayaKoy(yer, yaw, 14f);
        kamera.IsinlanmayaUy(yaw);
    }

    // Konuşulacak kişinin önüne
    void TestYanina(Canli kim)
    {
        Vector3 on = Zemin(kim.transform.position + Duz(kim.transform.forward).normalized * 2.2f);
        float yaw = YanYon(kim.transform.position - on);
        bool ic = IcMekanGecisi.Iceride && kim.gameObject.scene.name == IcMekanGecisi.SahneAdi;
        if (!ic) { TestYerde(on, yaw); return; }
        Physics.SyncTransforms();
        leylek.Yerlestir(on, yaw);
        kamera.IsinlanmayaUy(yaw);
    }

    // Kapıdan içeri; başka bir iç mekândaysa önce dışarı
    void TestIceri(KapiGecisi kapi)
    {
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        if (IcMekanGecisi.GecisHazir) IcMekanGecisi.Aktif.KapidanGec(kapi);
    }

    // Panel

    public struct TestSatiri
    {
        public string ad;
        public bool bitti, suruyor;
        public Action<bool> baslat;     // konuşma ve sayfalar da oynasın mı
    }

    public static List<TestSatiri> TestAna()
    {
        var l = new List<TestSatiri>();
        GorevYonetici y = Aktif;
        if (y == null) return l;
        void Ekle(string ad, int adim) => l.Add(new TestSatiri { ad = ad, bitti = y.Simdi >= adim / 10 * 10 + 10, suruyor = y.suren == null && y.gorevde && y.Simdi / 10 == adim / 10, baslat = tam => y.TestAnaBaslat(adim, tam) });
        Ekle("1 · " + Metinler.Al("gorev.1.ad") + " (fabrikaya uçuş)", fabrikaAdimi);
        Ekle("1 · " + Metinler.Al("gorev.1.ad") + " (avlu eğitimi)", avluAdimi);
        for (int no = 2; no <= anaSayisi; no++) Ekle(no + " · " + Metinler.Al("gorev." + no + ".ad"), no * 10);
        for (int s = 1; s <= 4; s++)
        {
            int son = s;
            l.Add(new TestSatiri { ad = "Son " + s + " · " + Metinler.Al("son." + s + ".ad"), bitti = OyunKaydi.Son == s, baslat = tam => y.TestSonBaslat(son, tam) });
        }
        return l;
    }

    public static List<TestSatiri> TestYan(bool mini)
    {
        var l = new List<TestSatiri>();
        GorevYonetici y = Aktif;
        if (y == null) return l;
        foreach (Is i in y.Isler)
        {
            if (i.tur == IsTuru.Mini != mini) continue;
            Is bu = i;
            l.Add(new TestSatiri { ad = (mini ? i.no + 1 : i.no) + " · " + Metinler.Al(i.Metin("ad")), bitti = i.Bitti, suruyor = y.suren == i, baslat = tam => y.TestIsBaslat(bu, tam) });
        }
        return l;
    }

    // Bölümler oyundaki sırasıyla
    static readonly string[] sayfaSirasi =
    {
        "Acilis", "M1_Tur", "M3_Gece", "M3_Baba", "M4_Yuzlesme", "M5_Timmy", "M5_Yatak", "M5_Sabah", "M6_Firtina", "M6_Sabah", "Gece", "M7_Fizzberry", "M7_Sabah",
        "M8_Mufettis", "M8_Zarf", "M9_Ofis", "M9_Rosa", "Final", "Son4_Sabah", "Emzik_Son",
    };

    public static List<CizgiRomanVerisi> TestSayfalari()
    {
        var l = new List<CizgiRomanVerisi>();
        if (Aktif == null) return l;
        foreach (string ad in sayfaSirasi)
        {
            CizgiRomanVerisi v = Array.Find(Aktif.bolumler, b => b != null && b.name == ad);
            if (v != null && v.sayfalar.Length > 0) l.Add(v);
        }
        foreach (CizgiRomanVerisi v in Aktif.bolumler) if (v != null && v.sayfalar.Length > 0 && !l.Contains(v)) l.Add(v);
        return l;
    }

    // Bölümü oyundaki gibi oynatır; görev akışına dokunmaz
    public static void TestOynat(CizgiRomanVerisi v, Action bitti)
    {
        if (Aktif != null) Aktif.cizgiRoman.Oynat(v, bitti);
    }

    // Başlatma

    void TestAnaBaslat(int adim, bool tam)
    {
        PerdeArkasinda(() =>
        {
            if (adim < 20) { ipuclari = 0; OyunKaydi.IpucuVer(0); OyunKaydi.TestGeriAl(-1, 0); }     // dersler ve ilk emzik yeniden
            OyunKaydi.GorevVer(adim);
            // Konuşmalıysa görevi Janice verir; değilse hemen başlar
            Baslat(adim, true, adim >= 20 && !tam);
            testHizli = !tam;
            if (adim == fabrikaAdimi) { KapiGecisi ev = Kapi(evSahnesi); StorkyKoy(ev.Varis, ev.VarisYaw); }
            else if (adim >= 20) StorkyKoy("FabrikaOnu");
        });
    }

    void TestSonBaslat(int son, bool tam)
    {
        PerdeArkasinda(() =>
        {
            OyunKaydi.GorevVer(100);
            Baslat(100, true, true);
            StopAllCoroutines();
            testHizli = !tam;
            StartCoroutine(Akis());
        });
        IEnumerator Akis()
        {
            yield return SonaGec(son, OyunKaydi.YanSayisi);
            yield return Hikaye();
        }
    }

    void TestIsBaslat(Is i, bool tam)
    {
        PerdeArkasinda(() =>
        {
            // Yan işler Görev 1'den sonradır; bitmiş görev yeniden oynanınca bitmemiş hâline döner
            if (Simdi < 20) AdimaGec(20);
            if (i.Bitti) OyunKaydi.TestGeriAl(i.no, -1);
            Temizle();
            KalicilariKur();
            model.sapka = true;
            suren = i;
            GameObject g = VerenBul(i);
            if (g != null)
            {
                if (i.yer.HasValue) g.SetActive(true);
                if (g.GetComponentInChildren<Canli>() is Canli c && i.tur != IsTuru.Mini) TestYanina(c);
                else TestYerde(Zemin(g.transform.position + g.transform.forward * 3f), g.transform.eulerAngles.y + 180f);
            }
            AlinanYer();
            testHizli = !tam;
            StartCoroutine(IsAkisi(i));
        });
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Oyundaki bütün işlerin listesi: 16 yan görev ve 4 mini oyun. Kim verir, nerede durur, ne zaman açılır, bitince ne kalır.
// Yan görev: verenle konuşulur (tanis) → kart çıkar → oynanır (oyun) → üstte bitti yazısı → serbest güne dönülür. Yan görevler gündüzdür ve yalnızca serbest günde başlar.
// Birden çok yan görev alınabilir (kayıtta "alinan"), biri takip edilir, biri oynanır. Pano işinde kart panodadır; veren ancak iş alınınca konuşur.
// Duraklatma ekranındaki görev listesi, "Takip et" ve haritadaki işaretler buradan okunur.
public partial class GorevYonetici
{
    public enum IsTuru { Ana, Pano, Acik, Ada, Mini }

    // Kimlikler: ana görev 1, yan görev 10 + no, mini oyun 31-34
    public const int anaKimlik = 1, yanTabani = 10, miniTabani = 31;

    // Bir iş. Metinleri "yan.<no>.ad/.yer/.ne/.yap/.kural/.sonra" ya da "mini.<no>.…" anahtarlarındadır
    class Is
    {
        public int no;                  // yan görev 1-16, mini oyun 0-3
        public IsTuru tur;
        public string kisi;             // "Canlilar" sahnesindeki nesnenin ya da konulacak kalıbın adı
        public Vector3? yer;            // doluysa kisi kalıbı buraya konur (y yok sayılır, zemine oturur)
        public float yon;
        public string ad;               // konuşma kutusundaki ad anahtarı (boşsa kalıbın adından)
        public int acilis;              // bu ana görev bitince açılır
        public Func<Canli, IEnumerator> tanis, oyun;
        public Action kalici;           // bitince dünyada kalan değişiklik; kayıt açılınca da çağrılır. KaliciKoy ile koyar

        public GameObject nesne;        // veren (bulununca)
        public KonusmaNoktasi nokta;
        public int Kimlik => tur == IsTuru.Mini ? miniTabani + no : yanTabani + no;
        public string Metin(string alan) => (tur == IsTuru.Mini ? "mini." : "yan.") + no + "." + alan;
        public bool Bitti => tur != IsTuru.Mini && OyunKaydi.YanBitti(no);
    }

    Is[] isler;
    Is suren;                   // oynanan yan görev ya da mini oyun
    bool serbestGun;            // ana görev beklerken: yan işler başlayabilir
    Vector3 anaYeri;
    Transform kalicilar;        // biten yan görevlerin dünyada bıraktıkları
    Transform verenler;         // sahnede olmayan, listenin koyduğu kişiler

    Is[] Isler => isler ??= IsleriKur();

    Is[] IsleriKur()
    {
        var l = new List<Is>();
        YanlariEkle1(l);
        YanlariEkle2(l);
        AdalariEkle(l);
        MinileriEkle(l);
        return l.ToArray();
    }

    static int BitenAna => Aktif == null ? 0 : Aktif.Simdi >= hikayeBitti ? anaSayisi : Mathf.Max(0, Aktif.Simdi / 10 - 1);
    bool AcikMi(Is i) => i == suren || Simdi != yok && Simdi >= 20 && BitenAna >= i.acilis;

    // Kalıcılar
    void KalicilariKur()
    {
        if (kalicilar != null) Destroy(kalicilar.gameObject);
        kalicilar = new GameObject("Kalicilar").transform;
        kalicilar.SetParent(transform, false);
        foreach (Is i in Isler) if (i.Bitti) KaliciUygula(i);
    }

    void KaliciUygula(Is i)
    {
        if (i.kalici == null) return;
        try { i.kalici(); }
        catch (Exception e) { Debug.LogException(e, this); }
    }

    // Kalıcı nesne: bölgeler yüklendikten sonra çağrılır, zemine oturmaz (yeri çağıran verir)
    GameObject KaliciKoy(string kalip, Vector3 konum, float yaw)
    {
        GameObject g = Koy(kalip, konum, yaw);
        g.transform.SetParent(kalicilar, true);
        return g;
    }

    // Sahnedeki karakter ya da nesne (kapalı olan da bulunur)
    static GameObject SahnedeBul(string ad)
    {
        Scene s = SceneManager.GetSceneByName("Canlilar");
        if (!s.isLoaded) return null;
        foreach (GameObject kok in s.GetRootGameObjects())
            foreach (Transform t in kok.GetComponentsInChildren<Transform>(true))
                if (t.name == ad) return t.gameObject;
        return null;
    }

    // Verenin nesnesi: yeri verilmişse kalıbı konur, yoksa sahnedeki bulunur
    GameObject VerenBul(Is i)
    {
        if (i.nesne != null) return i.nesne;
        if (i.yer.HasValue)
        {
            if (verenler == null) { verenler = new GameObject("Verenler").transform; verenler.SetParent(transform, false); }
            i.nesne = Koy(i.kisi, i.yer.Value.y > 0f ? Zemin(i.yer.Value) : Ust(i.yer.Value.x, i.yer.Value.z), i.yon);
            i.nesne.transform.SetParent(verenler, true);
            if (i.tur == IsTuru.Mini) BayragaPipKoy(i);
        }
        else
        {
            i.nesne = SahnedeBul(i.kisi);
            // Yerde oturanın kökü zeminin altındadır; konuşmaya kalkınca ayağı gömülmesin diye baştan ayakta bekler
            if (i.nesne != null && i.nesne.TryGetComponent(out Koylu k) && k.durus == "YerdeOturma")
            {
                k.DurusVer("Bekleme");
                k.transform.position = Zemin(k.transform.position);
            }
        }
        if (i.nesne == null) { Debug.LogWarning("GorevYonetici: işi veren bulunamadı: " + i.kisi, this); return null; }
        if (i.ad != null && i.nesne.TryGetComponent(out Canli c)) AdVer(c, i.ad);
        return i.nesne;
    }

    // Her karede: serbest günde açık olan işlerin yanında konuşma noktası durur
    float isTaramasi;
    void IslerGuncelle()
    {
        if (Simdi == yok || AnaMenu.Acik) return;
        PanoGuncelle();
        PipGuncelle();
        EmzikGuncelle();
        bool bosta = serbestGun && suren == null && Serbest, uygun = bosta && !IcMekanGecisi.Iceride && GunSaati.Simdi == GunSaati.Vakit.Gunduz;
        if (bosta) TakipGoster();       // içerideyken önce kapı gösterilir
        if (Time.time >= isTaramasi)
        {
            isTaramasi = Time.time + 0.5f;
            foreach (Is i in Isler)
            {
                if (!AcikMi(i)) { if (i.nesne != null && i.yer.HasValue && i.nesne.activeSelf) i.nesne.SetActive(false); continue; }
                if (i.tur == IsTuru.Pano && !i.yer.HasValue && i.nokta == null && !i.Bitti && !OyunKaydi.YanAlindi(i.no)) continue;     // işi panodan verir
                GameObject g = VerenBul(i);
                if (g == null) continue;
                if (i.yer.HasValue && !g.activeSelf) g.SetActive(true);
                if (i.nokta == null) i.nokta = g.AddComponent<KonusmaNoktasi>();
            }
        }
        foreach (Is i in Isler)
        {
            if (i.nokta == null) continue;
            bool konusur = uygun && AcikMi(i) && (i.Bitti ? Metinler.Bul(i.Metin("sonra")) != null : i.tur != IsTuru.Pano || OyunKaydi.YanAlindi(i.no));
            i.nokta.isaret = konusur && !i.Bitti ? IsaretTuru(i) : (GorevSimgesi.Tur?)null;
            if (konusur == (i.nokta.konus != null)) continue;
            Is bu = i;
            i.nokta.konus = konusur ? () => IsleKonus(bu) : (Action)null;
        }
    }

    // Haritadaki ve başın üstündeki işaret: panodan alınan işin sahibi öteki yan görevler gibi görünür
    static GorevSimgesi.Tur IsaretTuru(Is i) => i.tur == IsTuru.Pano ? GorevSimgesi.Tur.Acik : GorevSimgesi.Turu(i.tur);

    void IsleKonus(Is i)
    {
        if (!i.Bitti) { IsBaslat(i); return; }
        // Biten görevin sahibi: tek satır
        if (i.nesne.TryGetComponent(out Canli c)) diyalog.Baslat(new[] { new Diyalog.Satir(c, null, KisiAdi(c), i.Metin("sonra")) }, null);
    }

    // Yan işi başlatır (serbest günden)
    void IsBaslat(Is i)
    {
        StopAllCoroutines();
        Temizle();
        suren = i;
        ekran.SonrakiKapat();
        AlinanYer();
        StartCoroutine(IsAkisi(i));
    }

    // bastan: görev baştan başlatıldı; konuşma ve kart atlanır
    IEnumerator IsAkisi(Is i, bool bastan = false)
    {
        GameObject g = VerenBul(i);
        Canli veren = g != null ? g.GetComponentInChildren<Canli>() : null;
        bool bitti = false;
        miniIptal = false;
        if (i.tur == IsTuru.Mini) yield return i.oyun(veren);
        else
        {
            // Panodan alınan işte kart panoda görülmüştür. Kartta "Not now" denen iş de alınmış sayılır, listede durur
            bool basla = i.tur == IsTuru.Pano || bastan || testHizli;
            if (!bastan) yield return i.tanis(veren);
            if (!basla) yield return kartlar.YanKart(i.no, v => basla = v);
            OyunKaydi.YanAl(i.no);
            if (basla)
            {
                OyunKaydi.TakipVer(0);
                BaslamaYeri();
                ekran.Bildir("yan.ust", i.Metin("ad"));
                yield return i.oyun(veren);
                HedefKapat();
                bool ilk = !i.Bitti;
                OyunKaydi.YanVer(i.no);
                if (ilk) KaliciUygula(i);
                bitti = true;
            }
        }
        Temizle();
        if (bitti) ekran.TamamVer("tamam.yan", i.Metin("ad"));
        if (miniIptal) ekran.Bildir("mini.iptal.ust", "mini.iptal");
        StartCoroutine(Hikaye());
    }

    // Bırakma ve baştan başlatma

    // Görevin alındığı ve oynanmaya başladığı yer (yerde, dışarıda). Vazgeçince ilkine, baştan başlatınca ikincisine dönülür
    Vector4? alinanYer, baslamaYeri;
    bool gorevde;       // görevin oynanan kısmı sürüyor

    void AlinanYer()
    {
        baslamaYeri = null;
        if (!IcMekanGecisi.Iceride && Yerde) alinanYer = new Vector4(leylek.transform.position.x, leylek.transform.position.y, leylek.transform.position.z, leylek.Yaw);
        else alinanYer = null;
    }

    void BaslamaYeri()
    {
        gorevde = true;
        ekran.SonrakiKapat();
        if (suren == null) AlinanYer();
        baslamaYeri = !IcMekanGecisi.Iceride && Yerde ? new Vector4(leylek.transform.position.x, leylek.transform.position.y, leylek.transform.position.z, leylek.Yaw) : alinanYer;
    }

    void DonusYerineKoy(Vector4? yer)
    {
        if (yer is Vector4 y) StorkyKoy(new Vector3(y.x, y.y, y.z), y.w);
        else StorkyKoy("FabrikaOnu");
    }

    public static bool Birakilir => Aktif != null && (Aktif.suren != null || Aktif.gorevde);
    public static bool YanSuruyor => Aktif != null && Aktif.suren != null;
    public static bool BastanBaslar => Aktif != null && (Aktif.gorevde && Aktif.suren?.tur != IsTuru.Mini || Aktif.Simdi == avluAdimi);

    // Vazgeçme: görev alınmamış hâline döner, Storky onu aldığı yerdedir
    public static void Birak()
    {
        if (!Birakilir) return;
        GorevYonetici y = Aktif;
        int adim = y.Simdi >= hikayeBitti ? hikayeBitti : y.Simdi / 10 * 10;
        Is birakilan = y.suren;
        y.PerdeArkasinda(() =>
        {
            if (adim != y.Simdi) OyunKaydi.GorevVer(adim);
            if (birakilan != null && birakilan.tur != IsTuru.Mini) OyunKaydi.YanBirak(birakilan.no);
            y.Baslat(adim, false);
            y.DonusYerineKoy(y.alinanYer);
        });
    }

    // Süren görevi baştan başlatır; konuşma ve kart yinelenmez
    public static void BastanBaslat()
    {
        if (!BastanBaslar) return;
        GorevYonetici y = Aktif;
        Is i = y.suren;
        Vector4? yer = y.baslamaYeri;
        y.PerdeArkasinda(() =>
        {
            if (i != null)
            {
                y.Temizle();
                y.DonusYerineKoy(yer);
                y.suren = i;
                y.StartCoroutine(y.IsAkisi(i, true));
                return;
            }
            bool avlu = y.Simdi == avluAdimi;
            y.Baslat(y.Simdi >= hikayeBitti ? hikayeBitti : avlu ? avluAdimi : y.Simdi / 10 * 10, avlu, !avlu);
            if (avlu) return;
            y.DonusYerineKoy(yer);
            y.baslamaYeri = yer;
        });
    }

    // Süren her şeyi durdurur, ekranı karartır, işi siyahın arkasında yapar
    void PerdeArkasinda(Action is_)
    {
        StopAllCoroutines();
        StartCoroutine(Akis());
        IEnumerator Akis()
        {
            diyalog.Kapat();
            kartlar.Kapat();
            ekran.PerdeYazisi(null, null);
            for (Coroutine k = StartCoroutine(ekran.PerdeKay(true, 0.3f)); !ekran.PerdeKapali;) { giris.etkin = false; yield return null; }
            if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
            is_();          // buradaki Temizle ve Baslat bu akışı da durdurur; perdeyi ekran kendisi açar
            ekran.PerdeAcil(0.5f);
        }
    }

    // Takip edilen işin yönü
    void TakipGoster()
    {
        int k = OyunKaydi.Takip;
        if (k == 0) return;
        if (!TakipYeri(k, out Vector3 yer, out string ad)) { OyunKaydi.TakipVer(0); HedefKapat(); return; }
        HedefGoster(ad, yer, 2f);
    }

    bool TakipYeri(int kimlik, out Vector3 yer, out string ad)
    {
        yer = default;
        ad = null;
        if (kimlik == anaKimlik) { yer = anaYeri; ad = "gorev.janice"; return serbestGun; }
        Is i = Array.Find(Isler, x => x.Kimlik == kimlik);
        if (i == null || !AcikMi(i) || i.Bitti) return false;
        yer = IsYeri(i);
        ad = i.Metin("ad");
        return true;
    }

    Vector3 IsYeri(Is i)
    {
        if (i.tur == IsTuru.Pano && !OyunKaydi.YanAlindi(i.no)) return Yer("AvluPano").position;
        GameObject g = VerenBul(i);
        return g != null ? g.transform.position : default;
    }

    // Duraklatma ekranındaki liste
    public struct ListeSatiri
    {
        public int kimlik;
        public IsTuru tur;
        public string ad, yer, alt;         // metin (anahtar değil)
        public bool bitti, takipte, takipEdilir;
        public bool alindi;                 // yan görev alındı (oyuncunun listesinde durur)
        public bool suruyor;                // şu an oynanıyor
        public string yap;                  // ne yapılacağı (satırlar "\n" ile ayrılır)
        public string onek;                 // metin tablosundaki öneki ("gorev.3", "yan.5")
    }

    public static List<ListeSatiri> Liste()
    {
        var l = new List<ListeSatiri>();
        GorevYonetici y = Aktif;
        if (y == null || y.Simdi == yok) return l;
        int takip = OyunKaydi.Takip, no = Mathf.Clamp(y.Simdi / 10, 1, anaSayisi);
        bool hepsi = y.Simdi >= hikayeBitti, oynuyor = hepsi && y.gorevde && y.suren == null;     // son görev yeniden oynanıyor
        l.Add(new ListeSatiri
        {
            kimlik = anaKimlik, tur = IsTuru.Ana, bitti = hepsi && !oynuyor, takipte = takip == anaKimlik, takipEdilir = y.serbestGun, suruyor = !y.serbestGun && y.suren == null, onek = "gorev." + no,
            ad = Metinler.Al("gorev." + no + ".ad"), yer = "",
            alt = Metinler.Al(oynuyor ? "liste.suruyor" : hepsi ? "liste.yeniden" : y.serbestGun ? "liste.janice" : "liste.suruyor"),
        });
        foreach (Is i in y.Isler)
        {
            if (!y.AcikMi(i)) continue;
            l.Add(new ListeSatiri
            {
                kimlik = i.Kimlik, tur = i.tur, bitti = i.Bitti, takipte = takip == i.Kimlik, takipEdilir = y.serbestGun && !i.Bitti, suruyor = y.suren == i, onek = (i.tur == IsTuru.Mini ? "mini." : "yan.") + i.no,
                ad = Metinler.Al(i.Metin("ad")), yer = Metinler.Al(i.Metin("yer")), alindi = y.suren == i || i.tur != IsTuru.Mini && OyunKaydi.YanAlindi(i.no), yap = Metinler.Bul(i.Metin("yap")) ?? "",
                alt = y.suren == i ? Metinler.Al("liste.suruyor") : i.tur == IsTuru.Mini ? string.Format(Metinler.Al("liste.rekor"), OyunKaydi.Rekor(i.no)) : Metinler.Al(OyunKaydi.YanAlindi(i.no) && !i.Bitti ? "liste.konus" : i.Metin("ne")),
            });
        }
        return l;
    }

    // Bitmiş görevler: ana hikâye oynanış sırasıyla, sonra yan görevler. Kimlikleri eksidir, takip edilmezler
    public static List<ListeSatiri> Bitenler()
    {
        var l = new List<ListeSatiri>();
        GorevYonetici y = Aktif;
        if (y == null || y.Simdi == yok) return l;
        for (int no = 1; no <= BitenAna; no++)
            l.Add(new ListeSatiri { kimlik = -no, tur = IsTuru.Ana, bitti = true, ad = Metinler.Al("gorev." + no + ".ad"), yer = "", alt = "", onek = "gorev." + no });
        foreach (Is i in y.Isler)
            if (i.Bitti) l.Add(new ListeSatiri { kimlik = -i.Kimlik, tur = i.tur, bitti = true, ad = Metinler.Al(i.Metin("ad")), yer = Metinler.Al(i.Metin("yer")), alt = "", onek = "yan." + i.no });
        return l;
    }

    // İkinci kez basılırsa takip bırakılır
    public static void TakipEt(int kimlik)
    {
        OyunKaydi.TakipVer(OyunKaydi.Takip == kimlik ? 0 : kimlik);
        if (Aktif != null && OyunKaydi.Takip == 0) Aktif.HedefKapat();
    }

    // Panodaki işler
    List<ListeSatiri> PanoListesi() => Liste().FindAll(s => s.tur == IsTuru.Pano && !s.bitti && !s.alindi);

    // Harita: süren işin hedefi ayrı gösterilir (HaritaHedefi); bunlar başlanabilecek işlerdir
    public struct HaritaIsareti
    {
        public Vector3 yer;
        public IsTuru tur;
        public string ad;
        public bool takipte, emzik;
    }

    public static bool HaritaHedefi(out Vector3 yer)
    {
        yer = Aktif != null && Aktif.hedefYeri.HasValue ? Aktif.hedefYeri.Value : default;
        return Aktif != null && Aktif.hedefYeri.HasValue;
    }

    public static void HaritaIsaretleri(List<HaritaIsareti> l)
    {
        l.Clear();
        GorevYonetici y = Aktif;
        if (y != null && y.haritaKapilari != null)
            foreach (string k in y.haritaKapilari) l.Add(new HaritaIsareti { yer = y.Yer(k).position, tur = IsTuru.Ana, ad = Metinler.Al(AdresAnahtari(k)).Split((char)10)[0] });
        if (y != null && y.haritaYerleri != null)
            foreach (Vector3 k in y.haritaYerleri) l.Add(new HaritaIsareti { yer = k, tur = IsTuru.Ana, ad = Metinler.Al("gorev.7.kapi") });
        if (y == null || !y.serbestGun) return;
        int takip = OyunKaydi.Takip;
        l.Add(new HaritaIsareti { yer = y.anaYeri, tur = IsTuru.Ana, ad = Metinler.Al("gorev." + Mathf.Clamp(y.Simdi / 10, 1, anaSayisi) + ".ad"), takipte = takip == anaKimlik });
        if (BitenAna >= panoAcilisi) l.Add(new HaritaIsareti { yer = y.Yer("AvluPano").position, tur = IsTuru.Pano, ad = Metinler.Al("pano.panosu") });
        foreach (Is i in y.Isler)
            if (y.AcikMi(i) && !i.Bitti && (i.tur != IsTuru.Pano || OyunKaydi.YanAlindi(i.no))) l.Add(new HaritaIsareti { yer = y.IsYeri(i), tur = i.tur == IsTuru.Pano ? IsTuru.Acik : i.tur, ad = Metinler.Al(i.Metin("ad")), takipte = takip == i.Kimlik });
        y.EmzikIsaretleri(l);
    }

    // Takılan şapka: hikâye bitince kazanılanlardan seçilir
    void SapkaUygula() => model.patronSapkasi = OyunKaydi.Sapka;
    public static void SapkaTak(int no)
    {
        OyunKaydi.SapkaSec(no);
        if (Aktif != null) Aktif.SapkaUygula();
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Oyundaki bütün işlerin listesi: 16 yan görev, 4 mini oyun ve gece teslimatı. Kim verir, nerede durur, ne zaman açılır, bitince ne kalır.
// Yan görev: verenle konuşulur (tanis) → kart çıkar → oynanır (oyun) → bitti kartı → serbest güne dönülür. Yan görevler gündüzdür ve yalnızca serbest günde başlar.
// Duraklatma ekranındaki görev listesi, "Takip et" ve haritadaki işaretler buradan okunur.
public partial class GorevYonetici
{
    public enum IsTuru { Ana, Gece, Pano, Acik, Ada, Mini }

    // Kimlikler: ana görev 1, gece teslimatı 2, yan görev 10 + no, mini oyun 31-34
    public const int anaKimlik = 1, geceKimlik = 2, yanTabani = 10, miniTabani = 31;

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
    bool AcikMi(Is i) => Simdi != yok && Simdi >= 20 && BitenAna >= i.acilis;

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
        }
        else i.nesne = SahnedeBul(i.kisi);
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
        EmzikGuncelle();
        bool uygun = serbestGun && suren == null && Serbest && !IcMekanGecisi.Iceride && GunSaati.Simdi == GunSaati.Vakit.Gunduz;
        if (uygun) TakipGoster();
        if (Time.time >= isTaramasi)
        {
            isTaramasi = Time.time + 0.5f;
            foreach (Is i in Isler)
            {
                if (!AcikMi(i)) { if (i.nesne != null && i.yer.HasValue && i.nesne.activeSelf) i.nesne.SetActive(false); continue; }
                if (i.tur == IsTuru.Pano && !i.yer.HasValue && i.nokta == null && !i.Bitti) continue;     // işi panodan verir
                GameObject g = VerenBul(i);
                if (g == null) continue;
                if (i.yer.HasValue && !g.activeSelf) g.SetActive(true);
                if (i.nokta == null)
                {
                    i.nokta = g.AddComponent<KonusmaNoktasi>();
                    if (i.tur == IsTuru.Mini) i.nokta.yazi = "etkilesim.mini";
                }
            }
        }
        foreach (Is i in Isler)
        {
            if (i.nokta == null) continue;
            bool konusur = uygun && AcikMi(i) && (i.Bitti ? Metinler.Bul(i.Metin("sonra")) != null : i.tur != IsTuru.Pano);
            if (konusur == (i.nokta.konus != null)) continue;
            Is bu = i;
            i.nokta.konus = konusur ? () => IsleKonus(bu) : (Action)null;
        }
    }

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
        gorevBasi = Time.time;
        StartCoroutine(IsAkisi(i));
    }

    IEnumerator IsAkisi(Is i)
    {
        GameObject g = VerenBul(i);
        Canli veren = g != null ? g.GetComponent<Canli>() : null;
        if (i.tur == IsTuru.Mini) yield return i.oyun(veren);
        else
        {
            // Panodan alınan işte önce verene gidilir; kart panoda görülmüştür
            bool basla = i.tur == IsTuru.Pano;
            if (basla) yield return KonusmayaGit(veren, "yan.git");
            yield return i.tanis(veren);
            if (!basla) yield return kartlar.YanKart(i.no, v => basla = v);
            if (basla)
            {
                OyunKaydi.TakipVer(0);
                gorevBasi = Time.time;
                ekran.Bildir("yan.ust", i.Metin("ad"));
                yield return i.oyun(veren);
                HedefKapat();
                bool ilk = !i.Bitti;
                OyunKaydi.YanVer(i.no);
                if (ilk) KaliciUygula(i);
                yield return kartlar.YanBitti(i.no, Time.time - gorevBasi, OyunKaydi.YanSayisi);
            }
        }
        Temizle();
        StartCoroutine(Hikaye());
    }

    // Süren işi bırakır: yan işte bulunduğu yerde kalır, ana görevde görev avluda baştan bekler
    public static bool Birakilir => Aktif != null && (Aktif.suren != null || Aktif.panoda || Aktif.Simdi > 20 && Aktif.Simdi < hikayeBitti && Aktif.Simdi % 10 != 0 && !Aktif.serbestGun || Aktif.Simdi >= hikayeBitti && !Aktif.serbestGun);

    public static void Birak()
    {
        if (!Birakilir) return;
        GorevYonetici y = Aktif;
        bool yerinde = y.suren != null && !y.panoda;
        y.panoda = false;
        if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        int adim = y.Simdi >= hikayeBitti ? hikayeBitti : y.Simdi / 10 * 10;
        if (adim != y.Simdi) OyunKaydi.GorevVer(adim);
        y.Baslat(adim, !yerinde);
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
        if (kimlik == geceKimlik) { yer = Yer("AvluPano").position; ad = "pano.git"; return BitenAna >= panoAcilisi; }
        Is i = Array.Find(Isler, x => x.Kimlik == kimlik);
        if (i == null || !AcikMi(i) || i.Bitti) return false;
        yer = IsYeri(i);
        ad = i.Metin("ad");
        return true;
    }

    Vector3 IsYeri(Is i)
    {
        if (i.tur == IsTuru.Pano) return Yer("AvluPano").position;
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
    }

    public static List<ListeSatiri> Liste()
    {
        var l = new List<ListeSatiri>();
        GorevYonetici y = Aktif;
        if (y == null || y.Simdi == yok) return l;
        int takip = OyunKaydi.Takip, no = Mathf.Clamp(y.Simdi / 10, 1, anaSayisi);
        bool hepsi = y.Simdi >= hikayeBitti;
        l.Add(new ListeSatiri
        {
            kimlik = anaKimlik, tur = IsTuru.Ana, bitti = hepsi, takipte = takip == anaKimlik, takipEdilir = y.serbestGun,
            ad = Metinler.Al("gorev." + no + ".ad"), yer = no + " / " + anaSayisi,
            alt = Metinler.Al(hepsi ? "liste.yeniden" : y.serbestGun ? "liste.janice" : "liste.suruyor"),
        });
        if (y.suren == null && BitenAna >= panoAcilisi)
            l.Add(new ListeSatiri { kimlik = geceKimlik, tur = IsTuru.Gece, takipte = takip == geceKimlik, takipEdilir = y.serbestGun, ad = Metinler.Al("pano.ad"), yer = Metinler.Al("pano.yer"), alt = y.panoda ? Metinler.Al("liste.suruyor") : string.Format(Metinler.Al("pano.sayi"), OyunKaydi.Teslimat) });
        foreach (Is i in y.Isler)
        {
            if (!y.AcikMi(i)) continue;
            l.Add(new ListeSatiri
            {
                kimlik = i.Kimlik, tur = i.tur, bitti = i.Bitti, takipte = takip == i.Kimlik, takipEdilir = y.serbestGun && !i.Bitti,
                ad = Metinler.Al(i.Metin("ad")), yer = Metinler.Al(i.Metin("yer")),
                alt = y.suren == i ? Metinler.Al("liste.suruyor") : i.tur == IsTuru.Mini ? string.Format(Metinler.Al("liste.rekor"), OyunKaydi.Rekor(i.no)) : Metinler.Al(i.Metin("ne")),
            });
        }
        return l;
    }

    // İkinci kez basılırsa takip bırakılır
    public static void TakipEt(int kimlik)
    {
        OyunKaydi.TakipVer(OyunKaydi.Takip == kimlik ? 0 : kimlik);
        if (Aktif != null && OyunKaydi.Takip == 0) Aktif.HedefKapat();
    }

    // Panodaki işler
    List<ListeSatiri> PanoListesi() => Liste().FindAll(s => s.tur == IsTuru.Gece || s.tur == IsTuru.Pano && !s.bitti);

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
        if (y == null || !y.serbestGun) return;
        int takip = OyunKaydi.Takip;
        l.Add(new HaritaIsareti { yer = y.anaYeri, tur = IsTuru.Ana, ad = Metinler.Al("gorev." + Mathf.Clamp(y.Simdi / 10, 1, anaSayisi) + ".ad"), takipte = takip == anaKimlik });
        if (BitenAna >= panoAcilisi) l.Add(new HaritaIsareti { yer = y.Yer("AvluPano").position, tur = IsTuru.Pano, ad = Metinler.Al("pano.panosu"), takipte = takip == geceKimlik });
        foreach (Is i in y.Isler)
            if (i.tur != IsTuru.Pano && y.AcikMi(i) && !i.Bitti) l.Add(new HaritaIsareti { yer = y.IsYeri(i), tur = i.tur, ad = Metinler.Al(i.Metin("ad")), takipte = takip == i.Kimlik });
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

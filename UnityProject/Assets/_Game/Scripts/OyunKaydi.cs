using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

// Kalıcı kayıt: 4 yuva (Safa, Oturum 46). Her yuva son checkpoint'i, oyun süresini ve son tarihi tutar; dolu yuva oradan sürer.
// Dosyalar: persistentDataPath/Kayit1.json ... Kayit4.json (editörde Kayit_Editor1.json ...). Checkpoint değiştikçe bellekte tutulur;
// en çok 30 sn'de bir arka planda, ana menüye dönünce ve oyun kapanırken yazılır. Görev adımı, yan görevler, emzikler ve madalyalar da buradadır.
// Sürüm 2 (Oturum 49): 10 ana görev. Eski kayıtlar okunurken yeni numaralara çevrilir.
public static class OyunKaydi
{
    [Serializable]
    class Veri
    {
        public int surum = gecerliSurum;
        public Vector3 konum;
        public float yaw;
        public float sure;      // oynanan süre (sn); menüde ve duraklatınca ilerlemez
        public long tarih;      // son yazma, yerel saat (DateTime.Ticks)
        public int gorev;       // GorevYonetici.Adim; görevlerden önceki kayıtlarda 0
        public int ipuclari;    // bir kez gösterilen ipuçları (bit)
        public int yan;         // biten yan görevler (bit: no - 1)
        public int alinan;      // oyuncunun aldığı, daha bitirmediği yan görevler (bit: no - 1)
        public long emzik;      // toplanan emzikler (bit: sıra)
        public int emzikOdul;   // 0: Edna'yla tanışılmadı; 1: tanışıldı; 2-5: 10, 20, 30, 40 emziğin ödülü alındı
        public long emzikIpucu; // Edna'nın haritada gösterdiği emzikler
        public int takip;       // duraklatma ekranında "Takip et" denen iş (GorevYonetici kimliği; 0 yok)
        public int son;         // görülen son (1-4)
        public int sapkalar;    // kazanılan patron şapkaları (bit: son - 1)
        public int sapka;       // takılan şapka (0 kurye şapkası, 1-4 sonların şapkası)
        public int[] rekor = new int[4];    // mini oyunların en iyi puanı
    }

    // Ayarlar
    public const int YuvaSayisi = 4;
    const int gecerliSurum = 2;
    const float yazmaAraligi = 30f;

    // Durum
    static readonly Veri[] veriler = new Veri[YuvaSayisi + 1];      // sonuncusu deneme yuvası (Kaynak/Oyna.sh); menüde görünmez
    static bool degisti;
    static float sonYazma, sureBasi;
    static Task yazma;
    static readonly object kilit = new object();

    // Oynanan yuva; -1: henüz seçilmedi (ölçüm turu ve menü kayda dokunmaz)
    public static int Yuva { get; private set; } = -1;

    // Açılış
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Yukle()
    {
        Yuva = -1;
        degisti = false;
        sonYazma = 0f;
        Application.quitting -= Kapanista;
        Application.quitting += Kapanista;
        EskiKaydiTasi();
        // yazma yarıda kesilmişse sağlam kalan yedek okunur
        for (int i = 0; i < veriler.Length; i++) veriler[i] = Oku(Yol(i)) ?? Oku(Yol(i) + ".yedek");
    }

    static string Ek => Application.isEditor ? "Kayit_Editor" : "Kayit";
    static string Yol(int yuva) => Path.Combine(Application.persistentDataPath, Ek + (yuva + 1) + ".json");

    // Yuvalardan önceki tek kayıt 1. yuvaya bir kez geçer. Oyunun adı değişmeden önceki klasöre de bakılır
    static void EskiKaydiTasi()
    {
        string anahtar = Ek + "_Tasindi";
        if (PlayerPrefs.GetInt(anahtar, 0) == 1) return;
        PlayerPrefs.SetInt(anahtar, 1);
        PlayerPrefs.Save();
        if (File.Exists(Yol(0))) return;
        try
        {
            string klasor = Application.persistentDataPath;
            foreach (string yer in new[] { klasor, Path.Combine(klasor, "..", "..", "DefaultCompany", "UnityProject") })
            {
                string eski = Path.Combine(yer, Ek + ".json");
                Veri v = Oku(eski) ?? Oku(eski + ".yedek");
                if (v == null) continue;
                if (v.tarih == 0) v.tarih = File.GetLastWriteTime(File.Exists(eski) ? eski : eski + ".yedek").Ticks;
                File.WriteAllText(Yol(0), JsonUtility.ToJson(v, true));
                return;
            }
        }
        catch (Exception e)
        {
            Debug.LogWarning("OyunKaydi: eski kayıt taşınamadı: " + e.Message);
        }
    }

    static Veri Oku(string dosya)
    {
        try
        {
            if (!File.Exists(dosya)) return null;
            Veri v = JsonUtility.FromJson<Veri>(File.ReadAllText(dosya));
            if (v == null || v.surum < 1 || v.surum > gecerliSurum || !Gecerli(v.konum.x) || !Gecerli(v.konum.y) || !Gecerli(v.konum.z) || !Gecerli(v.yaw)) return null;
            if (!Gecerli(v.sure) || v.sure < 0f) v.sure = 0f;
            if (v.surum < gecerliSurum) Yukselt(v);
            if (v.rekor == null || v.rekor.Length != 4) v.rekor = new int[4];
            return v;
        }
        catch (Exception e)
        {
            Debug.LogWarning("OyunKaydi: kayıt okunamadı: " + e.Message);
            return null;
        }
    }

    // Eski 9 görevli kayıt: "n0" n-1 bitti demekti. Eski M1 + M2 = yeni 1; eski 3-7 = yeni 2-6; eski 8 = yeni 9; eski 9 = yeni 10
    static void Yukselt(Veri v)
    {
        int biten = v.gorev >= 100 ? 9 : v.gorev >= 20 ? v.gorev / 10 - 1 : 0;
        if (v.gorev >= 20) v.gorev = biten == 9 ? 110 : biten == 8 ? 100 : biten == 1 ? 12 : biten * 10;
        if (biten == 9) { v.son = 2; v.sapkalar = 2; v.sapka = 2; }
        v.surum = gecerliSurum;
    }

    static bool Gecerli(float f) => !float.IsNaN(f) && !float.IsInfinity(f);

    // Yuvalar (ana menü)
    public static bool Dolu(int yuva) => veriler[yuva] != null;
    public static Vector3 Konum(int yuva) => veriler[yuva].konum;
    public static float Yaw(int yuva) => veriler[yuva].yaw;
    public static TimeSpan Sure(int yuva) => TimeSpan.FromSeconds(yuva == Yuva ? OynananSure() : veriler[yuva].sure);

    public static DateTime Tarih(int yuva)
    {
        long t = veriler[yuva].tarih;
        return t > DateTime.MinValue.Ticks && t < DateTime.MaxValue.Ticks ? new DateTime(t) : DateTime.MinValue;
    }

    // Oyun bu yuvada sürer
    public static void Sec(int yuva)
    {
        if (yuva == Yuva) return;
        Yaz();
        Yuva = yuva;
        degisti = false;
        sureBasi = Time.time - (Dolu(yuva) ? veriler[yuva].sure : 0f);
    }

    // Yuvayı boşaltır; dosyası ve yedeği silinir
    public static void Sil(int yuva)
    {
        veriler[yuva] = null;
        if (yuva == Yuva)
        {
            Yuva = -1;
            degisti = false;
        }
        string hedef = Yol(yuva);
        Sirala(() =>
        {
            File.Delete(hedef);
            File.Delete(hedef + ".yedek");
        });
    }

    // Oyun
    static float OynananSure() => Mathf.Max(0f, Time.time - sureBasi);     // Time.time menüde ve duraklatınca durur

    public static void KonumVer(Vector3 konum, float yaw)
    {
        if (Yuva < 0) return;
        Veri v = veriler[Yuva] ??= new Veri();
        v.konum = konum;
        v.yaw = yaw;
        v.tarih = DateTime.Now.Ticks;
        degisti = true;
        if (Time.unscaledTime - sonYazma >= yazmaAraligi) Yaz();
    }

    // Görev adımı ve gösterilen ipuçları; adım değişince hemen yazılır
    public static int Gorev => Yuva >= 0 && veriler[Yuva] != null ? veriler[Yuva].gorev : 0;
    public static int Ipuclari => Yuva >= 0 && veriler[Yuva] != null ? veriler[Yuva].ipuclari : 0;

    public static void GorevVer(int adim)
    {
        if (Yuva < 0 || veriler[Yuva] == null) return;
        veriler[Yuva].gorev = adim;
        degisti = true;
        Yaz();
    }

    // Yan görev, emzik, mini oyun, son ve şapka. Değişince hemen yazılır
    static Veri Su => Yuva >= 0 ? veriler[Yuva] : null;

    static void Degistir(Action<Veri> is_)
    {
        if (Su == null) return;
        is_(Su);
        degisti = true;
        Yaz();
    }

    public static bool YanBitti(int no) => Su != null && (Su.yan >> (no - 1) & 1) == 1;
    public static int YanSayisi { get { int n = 0; for (int i = 1; i <= 16; i++) if (YanBitti(i)) n++; return n; } }
    public static void YanVer(int no) => Degistir(v => { v.yan |= 1 << (no - 1); v.alinan &= ~(1 << (no - 1)); });
    // Alınan yan görev oyuncunun listesinde durur; birden çok alınabilir (Safa, Oturum 50)
    public static bool YanAlindi(int no) => Su != null && (Su.alinan >> (no - 1) & 1) == 1;
    public static void YanAl(int no) { if (!YanAlindi(no) && !YanBitti(no)) Degistir(v => v.alinan |= 1 << (no - 1)); }
    public static void YanBirak(int no) { if (YanAlindi(no)) Degistir(v => v.alinan &= ~(1 << (no - 1))); }

    // Test paneli: biten yan görevi (yan > 0) ya da alınan emziği (emzik >= 0) geri alır
    public static void TestGeriAl(int yan, int emzik) => Degistir(v => { if (yan > 0) v.yan &= ~(1 << (yan - 1)); if (emzik >= 0) v.emzik &= ~(1L << emzik); });

    public static bool EmzikAlindi(int sira) => Su != null && (Su.emzik >> sira & 1L) == 1L;
    public static int EmzikSayisi { get { int n = 0; for (int i = 0; i < 64; i++) if (EmzikAlindi(i)) n++; return n; } }
    public static void EmzikVer(int sira) => Degistir(v => v.emzik |= 1L << sira);
    public static int EmzikOdul => Su != null ? Su.emzikOdul : 0;
    public static void EmzikOdulVer(int kademe) => Degistir(v => v.emzikOdul = kademe);
    public static bool EmzikIpucuVar(int sira) => Su != null && (Su.emzikIpucu >> sira & 1L) == 1L;
    public static void EmzikIpucuVer(int sira) => Degistir(v => v.emzikIpucu |= 1L << sira);

    public static int Takip => Su != null ? Su.takip : 0;
    public static void TakipVer(int kimlik) => Degistir(v => v.takip = kimlik);

    public static int Son => Su != null ? Su.son : 0;
    public static bool SapkaVar(int no) => no == 0 || Su != null && (Su.sapkalar >> (no - 1) & 1) == 1;
    public static int Sapka => Su != null ? Su.sapka : 0;
    public static void SapkaSec(int no) => Degistir(v => v.sapka = SapkaVar(no) ? no : 0);
    public static void SonVer(int no) => Degistir(v => { v.son = no; v.sapkalar |= 1 << (no - 1); v.sapka = no; });

    public static int Rekor(int oyun) => Su != null ? Su.rekor[oyun] : 0;
    public static void RekorVer(int oyun, int puan) => Degistir(v => v.rekor[oyun] = Mathf.Max(v.rekor[oyun], puan));

    public static void IpucuVer(int bitler)
    {
        if (Yuva < 0 || veriler[Yuva] == null) return;
        veriler[Yuva].ipuclari = bitler;
        degisti = true;
    }

    public static void Yaz()
    {
        if (Yuva < 0 || !degisti || veriler[Yuva] == null) return;
        degisti = false;
        sonYazma = Time.unscaledTime;
        veriler[Yuva].sure = OynananSure();
        string metin = JsonUtility.ToJson(veriler[Yuva], true), hedef = Yol(Yuva);
        // önce yanına yazılır, sonra yer değiştirir; eskisi yedek kalır
        Sirala(() =>
        {
            string gecici = hedef + ".yeni";
            File.WriteAllText(gecici, metin);
            if (File.Exists(hedef)) File.Replace(gecici, hedef, hedef + ".yedek");
            else File.Move(gecici, hedef);
        });
    }

    // Dosya işleri arka planda ve sırayla yapılır: son yazılan kalır
    static void Sirala(Action isi)
    {
        Task onceki = yazma;
        yazma = Task.Run(() =>
        {
            onceki?.Wait();
            lock (kilit)
            {
                try { isi(); }
                catch (Exception e) { Debug.LogWarning("OyunKaydi: dosya işi yapılamadı: " + e.Message); }
            }
        });
    }

    static void Kapanista()
    {
        Yaz();
        yazma?.Wait(3000);
    }
}

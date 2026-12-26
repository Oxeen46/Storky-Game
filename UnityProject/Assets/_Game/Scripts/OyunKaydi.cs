using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

// Kalıcı kayıt: 4 yuva (Safa, Oturum 46). Her yuva son checkpoint'i, oyun süresini ve son tarihi tutar; dolu yuva oradan sürer.
// Dosyalar: persistentDataPath/Kayit1.json ... Kayit4.json (editörde Kayit_Editor1.json ...). Checkpoint değiştikçe bellekte tutulur;
// en çok 30 sn'de bir arka planda, ana menüye dönünce ve oyun kapanırken yazılır. Görev adımı da buradadır; toplananlar eklenecek.
public static class OyunKaydi
{
    [Serializable]
    class Veri
    {
        public int surum = 1;
        public Vector3 konum;
        public float yaw;
        public float sure;      // oynanan süre (sn); menüde ve duraklatınca ilerlemez
        public long tarih;      // son yazma, yerel saat (DateTime.Ticks)
        public int gorev;       // GorevYonetici.Adim; görevlerden önceki kayıtlarda 0
        public int ipuclari;    // bir kez gösterilen ipuçları (bit)
        public int teslimat, zamaninda;     // panodan alınan teslimatlar
    }

    // Ayarlar
    public const int YuvaSayisi = 4;
    const int gecerliSurum = 1;
    const float yazmaAraligi = 30f;

    // Durum
    static readonly Veri[] veriler = new Veri[YuvaSayisi];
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
        for (int i = 0; i < YuvaSayisi; i++) veriler[i] = Oku(Yol(i)) ?? Oku(Yol(i) + ".yedek");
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
            if (v == null || v.surum != gecerliSurum || !Gecerli(v.konum.x) || !Gecerli(v.konum.y) || !Gecerli(v.konum.z) || !Gecerli(v.yaw)) return null;
            if (!Gecerli(v.sure) || v.sure < 0f) v.sure = 0f;
            return v;
        }
        catch (Exception e)
        {
            Debug.LogWarning("OyunKaydi: kayıt okunamadı: " + e.Message);
            return null;
        }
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

    // Panodan alınan teslimatlar
    public static int Teslimat => Yuva >= 0 && veriler[Yuva] != null ? veriler[Yuva].teslimat : 0;
    public static int ZamanindaTeslimat => Yuva >= 0 && veriler[Yuva] != null ? veriler[Yuva].zamaninda : 0;

    public static void TeslimatVer(bool zamaninda)
    {
        if (Yuva < 0 || veriler[Yuva] == null) return;
        veriler[Yuva].teslimat++;
        if (zamaninda) veriler[Yuva].zamaninda++;
        degisti = true;
        Yaz();
    }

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

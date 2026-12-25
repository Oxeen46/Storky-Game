using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;

// Kalıcı kayıt (Safa, Oturum 46): oyun kapanıp açılınca Continue son checkpoint'ten başlatır.
// Dosya: persistentDataPath/Kayit.json (editörde ayrı dosya). Checkpoint değiştikçe bellekte tutulur; en çok 30 sn'de bir
// arka planda, ana menüye dönünce ve oyun kapanırken yazılır. Görevler ve toplananlar da buraya eklenecek.
public static class OyunKaydi
{
    [Serializable]
    class Veri
    {
        public int surum = 1;
        public Vector3 konum;
        public float yaw;
    }

    // Ayarlar
    const int gecerliSurum = 1;
    const float yazmaAraligi = 30f;

    // Durum
    static Veri veri;
    static bool degisti;
    static float sonYazma;
    static string yol;
    static Task yazma;
    static readonly object kilit = new object();

    public static bool Var => veri != null;
    // Oyuncu Play, Continue ya da New Game dedi; ölçüm turu ve menü kayda dokunmaz
    public static bool Basladi { get; private set; }
    public static Vector3 Konum => veri.konum;
    public static float Yaw => veri.yaw;

    // Açılış
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Yukle()
    {
        veri = null;
        degisti = Basladi = false;
        sonYazma = 0f;
        yol = Path.Combine(Application.persistentDataPath, Application.isEditor ? "Kayit_Editor.json" : "Kayit.json");
        Application.quitting -= Kapanista;
        Application.quitting += Kapanista;
        // yazma yarıda kesilmişse sağlam kalan yedek okunur
        if (!Oku(yol)) Oku(yol + ".yedek");
    }

    static bool Oku(string dosya)
    {
        try
        {
            if (!File.Exists(dosya)) return false;
            Veri v = JsonUtility.FromJson<Veri>(File.ReadAllText(dosya));
            if (v == null || v.surum != gecerliSurum || !Gecerli(v.konum.x) || !Gecerli(v.konum.y) || !Gecerli(v.konum.z) || !Gecerli(v.yaw)) return false;
            veri = v;
            return true;
        }
        catch (Exception e)
        {
            Debug.LogWarning("OyunKaydi: kayıt okunamadı: " + e.Message);
            return false;
        }
    }

    static bool Gecerli(float f) => !float.IsNaN(f) && !float.IsInfinity(f);

    // Oyun
    public static void Baslat() => Basladi = true;

    public static void KonumVer(Vector3 konum, float yaw)
    {
        if (!Basladi) return;
        if (veri == null) veri = new Veri();
        veri.konum = konum;
        veri.yaw = yaw;
        degisti = true;
        if (Time.unscaledTime - sonYazma >= yazmaAraligi) Yaz();
    }

    // Dosya: önce yanına yazılır, sonra yer değiştirir; eskisi yedek kalır
    public static void Yaz()
    {
        if (!degisti || veri == null) return;
        degisti = false;
        sonYazma = Time.unscaledTime;
        string metin = JsonUtility.ToJson(veri, true), hedef = yol;
        Task onceki = yazma;
        yazma = Task.Run(() =>
        {
            onceki?.Wait();     // sıra bozulmasın: son yazılan kalır
            lock (kilit) DosyayaYaz(hedef, metin);
        });
    }

    static void DosyayaYaz(string hedef, string metin)
    {
        try
        {
            string gecici = hedef + ".yeni";
            File.WriteAllText(gecici, metin);
            if (File.Exists(hedef)) File.Replace(gecici, hedef, hedef + ".yedek");
            else File.Move(gecici, hedef);
        }
        catch (Exception e)
        {
            Debug.LogWarning("OyunKaydi: kayıt yazılamadı: " + e.Message);
        }
    }

    static void Kapanista()
    {
        Yaz();
        yazma?.Wait(3000);
    }
}

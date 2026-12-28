using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Sabit ışıklar (KARARLAR "Gün saati"): gündüz, gece, şafak ve Görev 3'ün akşamı. Saat akmaz; görev, siyah ekranın ya da çizgi romanın arkasında değiştirir.
// Gündüz değerleri sahneden okunur. Gece pencereler, lambalar, yıldızlar ve ay gölgelendiricide yanar (_StorkyGece).
// Gece sokaktakiler evindedir: Canlilar sahnesinden yalnızca fabrika ve avlu çalışanları ile hamakta uyuyan baba kalır.
[RequireComponent(typeof(Atmosfer))]
public class GunSaati : MonoBehaviour
{
    public enum Vakit { Gunduz, Gece, Safak, Aksam }

    [Serializable]
    public class Isik
    {
        [Header("Gök")]
        public Color gokTepe;
        public Color gokUfuk;
        public Color gokAlt;
        public Color parilti;
        [Range(0f, 2f)] public float pariltiGucu;
        [Header("Güneş ya da ay")]
        public Color renk;
        public float siddet;
        [Tooltip("Işığın geldiği yer: yükseklik ve yön (0 kuzey, 90 doğu), derece.")]
        public Vector2 yer;
        [Header("Ortam")]
        public Color ortamUst;
        public Color ortamOrta;
        public Color ortamAlt;
        [Tooltip("Pencere, lamba, yıldız ve ayın gücü (0 gündüz, 1 gece).")]
        [Range(0f, 1f)] public float gece;
    }

    // Ayarlar
    [SerializeField] Isik gece = new Isik
    {
        gokTepe = new Color(0.030f, 0.065f, 0.21f), gokUfuk = new Color(0.15f, 0.26f, 0.51f), gokAlt = new Color(0.09f, 0.17f, 0.37f),
        parilti = new Color(0.22f, 0.32f, 0.52f), pariltiGucu = 0.55f,
        renk = new Color(0.64f, 0.78f, 1f), siddet = 1.0f, yer = new Vector2(38f, 48f),
        ortamUst = new Color(0.24f, 0.33f, 0.60f), ortamOrta = new Color(0.20f, 0.27f, 0.50f), ortamAlt = new Color(0.09f, 0.11f, 0.24f), gece = 1f,
    };
    [SerializeField] Isik safak = new Isik
    {
        gokTepe = new Color(0.22f, 0.36f, 0.70f), gokUfuk = new Color(0.99f, 0.70f, 0.52f), gokAlt = new Color(0.78f, 0.62f, 0.62f),
        parilti = new Color(1f, 0.50f, 0.18f), pariltiGucu = 1.1f,
        renk = new Color(1f, 0.72f, 0.46f), siddet = 1.25f, yer = new Vector2(13f, 98f),
        ortamUst = new Color(0.52f, 0.56f, 0.80f), ortamOrta = new Color(0.82f, 0.66f, 0.62f), ortamAlt = new Color(0.44f, 0.38f, 0.42f), gece = 0.22f,
    };
    [SerializeField] Isik aksam = new Isik
    {
        gokTepe = new Color(0.20f, 0.27f, 0.62f), gokUfuk = new Color(1f, 0.58f, 0.40f), gokAlt = new Color(0.74f, 0.50f, 0.56f),
        parilti = new Color(1f, 0.42f, 0.16f), pariltiGucu = 1.2f,
        renk = new Color(1f, 0.62f, 0.38f), siddet = 1.1f, yer = new Vector2(11f, 262f),
        ortamUst = new Color(0.46f, 0.48f, 0.76f), ortamOrta = new Color(0.78f, 0.58f, 0.60f), ortamAlt = new Color(0.40f, 0.34f, 0.42f), gece = 0.45f,
    };
    [Tooltip("Canlilar sahnesinde gece de kalan topluluklar.")]
    [SerializeField] string[] geceKalanlar = { "StorkWorks", "Avlu" };
    [SerializeField] string geceUyuyan = "HamakBaba01";

    // Durum
    public static GunSaati Aktif { get; private set; }
    public static Vakit Simdi { get; private set; }
    static readonly int idGece = Shader.PropertyToID("_StorkyGece");

    Atmosfer atmosfer;
    Isik gunduz;
    readonly System.Collections.Generic.List<GameObject> uyuyanlar = new System.Collections.Generic.List<GameObject>();

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla()
    {
        Aktif = null;
        Simdi = Vakit.Gunduz;
        Shader.SetGlobalFloat(idGece, 0f);
    }

    void Awake()
    {
        Aktif = this;
        atmosfer = GetComponent<Atmosfer>();
        Light g = atmosfer.gunes;
        Vector3 yon = -g.transform.forward;
        gunduz = new Isik
        {
            gokTepe = atmosfer.gokTepe, gokUfuk = atmosfer.gokUfuk, gokAlt = atmosfer.gokAlt, parilti = atmosfer.gunesPariltisi, pariltiGucu = atmosfer.pariltiGucu,
            renk = g.color, siddet = g.intensity, yer = new Vector2(Mathf.Asin(yon.y) * Mathf.Rad2Deg, Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg),
            ortamUst = RenderSettings.ambientSkyColor, ortamOrta = RenderSettings.ambientEquatorColor, ortamAlt = RenderSettings.ambientGroundColor,
        };
    }

    void OnDestroy() => Shader.SetGlobalFloat(idGece, 0f);

    // Işığı değiştirir. Dışarıdayken çağrılır: ortam ışığı etkin sahnenindir
    public static void Gec(Vakit yeni)
    {
        if (Aktif == null || Simdi == yeni) return;
        Simdi = yeni;
        Aktif.Uygula(Aktif.IsikBul(yeni));
        Aktif.Uyut(yeni != Vakit.Gunduz);
    }

    // Fırtına gibi geçici ışık oyunlarından sonra vaktin kendi ışığını geri verir
    public static void Yenile()
    {
        if (Aktif != null) Aktif.Uygula(Aktif.IsikBul(Simdi));
    }
    public static Atmosfer Gok => Aktif != null ? Aktif.atmosfer : null;

    Isik IsikBul(Vakit v) => v switch { Vakit.Gece => gece, Vakit.Safak => safak, Vakit.Aksam => aksam, _ => gunduz };

    void Uygula(Isik i)
    {
        atmosfer.gokTepe = i.gokTepe;
        atmosfer.gokUfuk = i.gokUfuk;
        atmosfer.gokAlt = i.gokAlt;
        atmosfer.gunesPariltisi = i.parilti;
        atmosfer.pariltiGucu = i.pariltiGucu;
        Light g = atmosfer.gunes;
        g.color = i.renk;
        g.intensity = i.siddet;
        g.transform.rotation = Quaternion.Euler(i.yer.x, i.yer.y + 180f, 0f);
        RenderSettings.ambientSkyColor = i.ortamUst;
        RenderSettings.ambientEquatorColor = i.ortamOrta;
        RenderSettings.ambientGroundColor = i.ortamAlt;
        Shader.SetGlobalFloat(idGece, i.gece);
        atmosfer.Uygula();
    }

    // Sokaktakiler
    void Uyut(bool uyusun)
    {
        foreach (GameObject g in uyuyanlar) if (g != null) g.SetActive(true);
        uyuyanlar.Clear();
        if (!uyusun) return;
        Scene s = SceneManager.GetSceneByName("Canlilar");
        if (!s.isLoaded) return;
        foreach (GameObject kok in s.GetRootGameObjects())
            foreach (Transform topluluk in kok.transform)
            {
                if (Array.IndexOf(geceKalanlar, topluluk.name) >= 0) continue;
                Transform baba = topluluk.Find(geceUyuyan);
                if (baba == null) Kapat(topluluk.gameObject);
                else foreach (Transform kisi in topluluk) if (kisi != baba) Kapat(kisi.gameObject);
            }
    }

    void Kapat(GameObject g)
    {
        if (!g.activeSelf) return;
        g.SetActive(false);
        uyuyanlar.Add(g);
    }
}

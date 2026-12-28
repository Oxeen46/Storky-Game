using UnityEngine;
using UnityEngine.InputSystem;

// Su sıyırma uyarısı (Safa, Oturum 15): sıyırırken ekranın alt kenarında su damlacıkları ve hafif gamepad titreşimi.
// Sudan çıkınca damlacıklar yavaşça aşağı kayarak kaybolur, titreşim hemen durur.
public class LeylekSuUyarisi : MonoBehaviour
{
    // Bağlantı
    public LeylekHareket leylek;

    // Damlacıklar
    [Header("Damlacıklar")]
    public int damlaSayisi = 16;
    [Tooltip("Damlacıkların yerleştiği alt şeridin ekran yüksekliğine oranı.")]
    [Range(0.05f, 0.6f)] public float seritOrani = 0.28f;
    public Vector2 boyut = new Vector2(18f, 54f);
    [Tooltip("Sudan çıkınca damlacıkların kaybolma süresi (sn).")]
    public float sonmeSuresi = 1.5f;
    [Tooltip("Kaybolurken aşağı kayma (1080p'de piksel).")]
    public float kayma = 40f;

    // Titreşim
    [Header("Titreşim")]
    [Range(0f, 1f)] public float dusukMotor = 0.12f;
    [Range(0f, 1f)] public float yuksekMotor = 0.3f;

    // Durum
    const float temasPayi = 0.12f;
    Texture2D damlaDoku;
    Vector4[] damlalar;      // x, y (0–1, alttan), boyut (0–1), gecikme
    float temasBaslangic = -10f, temasBitis = -10f;
    bool oncekiTemas, titresiyor;
    Cizici cizici;

    // Yaşam döngüsü
    void Awake()
    {
        if (leylek == null) leylek = FindAnyObjectByType<LeylekHareket>();
        damlaDoku = DamlaDokusuYap(64);
        damlalar = new Vector4[0];
        cizici = gameObject.AddComponent<Cizici>();
        cizici.sahip = this;
        cizici.useGUILayout = false;
        cizici.enabled = false;
    }

    void Update()
    {
        if (leylek == null) return;
        bool temas = Time.time - leylek.SonSuTemasi < temasPayi;

        // Yeni temas: eski damlacıklar büyük ölçüde sönmüşse yeniden dağıt
        if (temas && !oncekiTemas && (damlalar.Length == 0 || Time.time - temasBitis > sonmeSuresi * 0.7f))
            Dagit();
        if (!temas && oncekiTemas) temasBitis = Time.time;
        oncekiTemas = temas;

        Titret(temas);
        bool gorunur = damlalar.Length > 0 && Gorunurluk() > 0f;
        if (cizici.enabled != gorunur) cizici.enabled = gorunur;
    }

    void OnDisable()
    {
        Titret(false);
        if (cizici != null) cizici.enabled = false;
    }

    // 1: suya değiyor; sonra sönerek 0
    float Gorunurluk()
    {
        if (leylek == null) return 0f;
        float gecen = Time.time - leylek.SonSuTemasi;
        if (gecen < temasPayi) return 1f;
        return Mathf.Clamp01(1f - (gecen - temasPayi) / Mathf.Max(0.01f, sonmeSuresi));
    }

    void Dagit()
    {
        temasBaslangic = Time.time;
        damlalar = new Vector4[damlaSayisi];
        for (int i = 0; i < damlaSayisi; i++)
        {
            float x = Random.value;
            // kenarlarda ve en altta daha yoğun
            float y = Mathf.Pow(Random.value, 1.8f) * seritOrani;
            damlalar[i] = new Vector4(x, y, Random.value, Random.value * 0.15f);
        }
    }

    // Titreşim
    void Titret(bool ac)
    {
        if (ac == titresiyor) return;
        titresiyor = ac;
        var pad = Gamepad.current;
        if (pad == null) return;
        if (ac && OyunAyarlari.Acik(OyunAyarlari.Ayar.Titresim)) pad.SetMotorSpeeds(dusukMotor, yuksekMotor);
        else pad.SetMotorSpeeds(0f, 0f);
    }

    // Çizim: OnGUI her karede çöp bırakır, bu yüzden yalnız damla varken açık olan ayrı parçadadır
    class Cizici : MonoBehaviour
    {
        public LeylekSuUyarisi sahip;
        void OnGUI() { if (Event.current.type == EventType.Repaint) sahip.DamlalariCiz(); }
    }

    void DamlalariCiz()
    {
        float gor = Gorunurluk();
        if (gor <= 0f || damlalar.Length == 0) return;
        float olcek = Screen.height / 1080f;
        float soluk = 1f - gor;
        Color eski = GUI.color;
        for (int i = 0; i < damlalar.Length; i++)
        {
            Vector4 d = damlalar[i];
            float beliris = Mathf.Clamp01((Time.time - temasBaslangic - d.w) / 0.08f);
            float a = beliris * gor;
            if (a <= 0f) continue;
            float b = Mathf.Lerp(boyut.x, boyut.y, d.z) * olcek;
            float px = d.x * Screen.width - b * 0.5f;
            float py = Screen.height - d.y * Screen.height - b * 0.5f + soluk * kayma * olcek * (0.5f + d.z);
            GUI.color = new Color(1f, 1f, 1f, a);
            GUI.DrawTexture(new Rect(px, py, b, b * 1.15f), damlaDoku);
        }
        GUI.color = eski;
    }

    // Yumuşak kenarlı, ışık vuran damla dokusu (kodla üretilir)
    static Texture2D DamlaDokusuYap(int n)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var p = new Color[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
            float r = Mathf.Sqrt(u * u + v * v);
            float kenar = Mathf.Clamp01((1f - r) / 0.12f);
            // kenar halkası biraz koyu, içi açık; sol üstte parlak benek
            float halka = Mathf.SmoothStep(0.55f, 0.95f, r);
            float parlak = Mathf.Clamp01(1f - Vector2.Distance(new Vector2(u, v), new Vector2(-0.35f, 0.4f)) / 0.25f);
            Color c = Color.Lerp(new Color(0.85f, 0.93f, 1f), new Color(0.55f, 0.7f, 0.85f), halka);
            c = Color.Lerp(c, Color.white, parlak);
            c.a = kenar * Mathf.Lerp(0.22f, 0.6f, Mathf.Max(halka, parlak));
            p[y * n + x] = c;
        }
        t.SetPixels(p);
        t.Apply();
        return t;
    }
}

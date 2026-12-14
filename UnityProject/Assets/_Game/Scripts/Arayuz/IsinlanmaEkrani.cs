using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;

// Işınlanma ekranı: yalnızca geliştirme aracıdır, yayın build'inde kendini kapatır (Safa, Oturum 28).
// F3 ya da gamepad View tuşuyla açılır; seçilen bölgenin en yakın düz kuru zeminine ışınlar.
[RequireComponent(typeof(UIDocument))]
public class IsinlanmaEkrani : MonoBehaviour
{
    // Noktalar (DunyaPlani.json: ada merkezi + bölge tohumu)
    readonly struct Nokta
    {
        public readonly string ad;
        public readonly Vector2 yer;
        public readonly Vector2? bakis;
        public Nokta(string ad, float x, float z) { this.ad = ad; yer = new Vector2(x, z); bakis = null; }
        public Nokta(string ad, float x, float z, float bx, float bz) { this.ad = ad; yer = new Vector2(x, z); bakis = new Vector2(bx, bz); }
    }

    static readonly Vector2 featherbyMerkezi = new Vector2(-2700f, 0f);
    static readonly Nokta[] featherby =
    {
        new Nokta("Featherby Harbor", 380f, -340f), new Nokta("Plume Square", -110f, -60f),
        new Nokta("Old Featherby", -140f, 90f), new Nokta("Riverside", 80f, -230f),
        new Nokta("Cargo Yard", 250f, 230f), new Nokta("StorkWorks", 60f, 360f),
        new Nokta("Launch Tower", 190f, 30f), new Nokta("The Lighthouse", 770f, 70f),
        new Nokta("The Grove", -230f, 350f), new Nokta("Cliffside", -470f, 200f),
        new Nokta("Reedmarsh", 440f, 420f), new Nokta("Eastridge", 470f, -40f),
        new Nokta("South Gardens", -280f, -360f), new Nokta("Highland Meadow", -560f, -170f),
        new Nokta("Pinewood", -430f, 460f),
    };

    static readonly Vector2 villamarMerkezi = new Vector2(2660f, 0f);
    static readonly Nokta[] villamar =
    {
        new Nokta("Villamar Harbor", -560f, -90f), new Nokta("Fountain Square", -60f, 0f),
        new Nokta("Old Town", -350f, 110f), new Nokta("Central Villas", 150f, -70f),
        new Nokta("North Villas", -170f, 330f), new Nokta("South Villas", -200f, -340f),
        new Nokta("East Villas", 600f, 60f), new Nokta("Bell Tower Hill", 330f, 290f),
        new Nokta("Olive Groves", 430f, -330f), new Nokta("South Beach", 90f, -560f),
        new Nokta("Pine Ridge", 580f, 400f),
    };

    static readonly Nokta[] kesifAdalari =
    {
        new Nokta("Rookstone Fort", -1750f, 1020f), new Nokta("Twisty Canyon", -3130f, -1190f),
        new Nokta("Sunny Lagoon", 620f, -800f), new Nokta("Windmill Knoll", 2350f, 1180f),
    };

    static readonly Nokta[] adaciklar =
    {
        new Nokta("Stone 1", -1300f, 150f), new Nokta("Stone 2", -650f, -110f), new Nokta("Stone 3", 0f, 180f),
        new Nokta("Stone 4", 650f, -140f), new Nokta("Stone 5", 1340f, 120f),
    };

    // Arazi görünüş denemesi (Oturum 28); seçimden sonra silinir
    static readonly Nokta[] araziDenemesi =
    {
        new Nokta("A - Plain", 890f, 1318f, 820f, 1350f), new Nokta("B - Textured", 1190f, 1318f, 1120f, 1350f),
        new Nokta("C - Full", 1490f, 1318f, 1420f, 1350f),
    };

    // Zemin arama
    const float isinYuksekligi = 500f;
    const float aramaAdimi = 8f;
    const float aramaYaricapi = 200f;
    const float enAzYukseklik = 0.5f;
    const float enAzDuzluk = 0.94f;   // yüzey normalinin y'si (~20°)

    // Durum
    public static bool Acik { get; private set; }
    static int kapanisKaresi = -10;

    // Açıkken ve kapandığı karede diğer menü ve kamera tuşları işlemez (Esc iki menüyü birden etkilemesin)
    public static bool Mesgul => Acik || Time.frameCount <= kapanisKaresi + 1;

    LeylekHareket leylek;
    LeylekGiris giris;
    LeylekKamera kamera;
    VisualElement kok;
    Button ilkDugme;
    bool giristeBekleyenVar;
    bool saklananGirisEtkin;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla()
    {
        Acik = false;
        kapanisKaresi = -10;
    }

    void OnEnable()
    {
        if (!Debug.isDebugBuild)
        {
            gameObject.SetActive(false);
            return;
        }

        leylek = FindAnyObjectByType<LeylekHareket>();
        kamera = FindAnyObjectByType<LeylekKamera>();
        if (leylek != null) giris = leylek.GetComponent<LeylekGiris>();

        kok = GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("kok");
        if (kok == null || leylek == null || giris == null || kamera == null)
        {
            Debug.LogError("IsinlanmaEkrani: UXML, leylek veya kamera bulunamadı.", this);
            kok?.AddToClassList("gizli");
            enabled = false;
            return;
        }

        kok.Q<Label>("baslik").text = Metinler.Al("isinlanma.baslik");
        kok.Q<Label>("bilgi").text = Metinler.Al("isinlanma.bilgi");
        var gruplar = kok.Q<VisualElement>("gruplar");
        GrupEkle(SutunEkle(gruplar, "isinlanma-sutun-genis"), "Featherby Isle", featherby, featherbyMerkezi);
        GrupEkle(SutunEkle(gruplar, "isinlanma-sutun-genis"), "Villamar", villamar, villamarMerkezi);
        var sonSutun = SutunEkle(gruplar, "isinlanma-sutun");
        GrupEkle(sonSutun, Metinler.Al("isinlanma.kesif"), kesifAdalari, Vector2.zero);
        GrupEkle(sonSutun, Metinler.Al("isinlanma.adacik"), adaciklar, Vector2.zero);
        GrupEkle(sonSutun, Metinler.Al("isinlanma.deneme"), araziDenemesi, Vector2.zero);
        kok.AddToClassList("gizli");
    }

    void OnDisable()
    {
        if (Acik) Kapat();
        if (giristeBekleyenVar && giris != null) giris.etkin = saklananGirisEtkin;
        giristeBekleyenVar = false;
    }

    static VisualElement SutunEkle(VisualElement ust, string sinif)
    {
        var sutun = new VisualElement();
        sutun.AddToClassList(sinif);
        ust.Add(sutun);
        return sutun;
    }

    void GrupEkle(VisualElement sutun, string ad, Nokta[] noktalar, Vector2 merkez)
    {
        var yazi = new Label(ad);
        yazi.AddToClassList("isinlanma-baslik");
        sutun.Add(yazi);

        var liste = new VisualElement();
        liste.AddToClassList("isinlanma-liste");
        sutun.Add(liste);

        foreach (Nokta n in noktalar)
        {
            Vector2 yer = merkez + n.yer;
            Vector2 bakis = n.bakis ?? merkez;
            var dugme = new Button(() => Git(yer, bakis)) { text = n.ad, name = n.ad };
            dugme.AddToClassList("dugme");
            dugme.AddToClassList("isinlanma-dugme");
            liste.Add(dugme);
            ilkDugme ??= dugme;
        }
    }

    // Açma ve kapama
    void Update()
    {
        // Kapanıştan sonraki karelerde oyun girdisi geri gelir (seçim tuşu leyleği zıplatmasın)
        if (giristeBekleyenVar && !Mesgul)
        {
            giristeBekleyenVar = false;
            giris.etkin = saklananGirisEtkin;
        }
        if (AyarlarMenusu.Acik) return;

        var klavye = Keyboard.current;
        var gamepad = Gamepad.current;
        bool ac = (klavye != null && klavye.f3Key.wasPressedThisFrame)
                  || (gamepad != null && gamepad.selectButton.wasPressedThisFrame);
        bool kapat = (klavye != null && klavye.escapeKey.wasPressedThisFrame)
                     || (gamepad != null && (gamepad.buttonEast.wasPressedThisFrame || gamepad.startButton.wasPressedThisFrame));

        if (Acik && (ac || kapat)) Kapat();
        else if (!Acik && ac && !Mesgul) Ac();
    }

    void Ac()
    {
        Acik = true;
        if (!giristeBekleyenVar) saklananGirisEtkin = giris.etkin;
        giristeBekleyenVar = false;
        giris.etkin = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        kok.RemoveFromClassList("gizli");
        kok.schedule.Execute(() => ilkDugme.Focus());
    }

    void Kapat()
    {
        Acik = false;
        kapanisKaresi = Time.frameCount;
        giristeBekleyenVar = true;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        kok?.AddToClassList("gizli");
    }

    // Işınlanma
    void Git(Vector2 yer, Vector2 bakilan)
    {
        if (!Acik) return;
        if (!ZeminAra(yer, out Vector3 konum))
        {
            Debug.LogWarning("IsinlanmaEkrani: uygun zemin bulunamadı: " + yer, this);
            return;
        }

        Vector2 yon = bakilan - new Vector2(konum.x, konum.z);
        float yaw = Mathf.Atan2(yon.x, yon.y) * Mathf.Rad2Deg;
        leylek.Isinla(konum, yaw);
        kamera.IsinlanmayaUy(yaw);
        saklananGirisEtkin = true;
        Kapat();
    }

    // Noktadan dışa doğru halkalarla ilk düz ve kuru zemini arar
    bool ZeminAra(Vector2 yer, out Vector3 konum)
    {
        for (float r = 0f; r <= aramaYaricapi; r += aramaAdimi)
        {
            int adet = r == 0f ? 1 : Mathf.CeilToInt(2f * Mathf.PI * r / aramaAdimi);
            for (int i = 0; i < adet; i++)
            {
                float aci = i * 2f * Mathf.PI / adet;
                var bas = new Vector3(yer.x + Mathf.Cos(aci) * r, isinYuksekligi, yer.y + Mathf.Sin(aci) * r);
                if (!Physics.Raycast(bas, Vector3.down, out RaycastHit hit, isinYuksekligi * 2f, leylek.carpismaKatmanlari, QueryTriggerInteraction.Ignore)) continue;
                if (hit.collider.gameObject.layer == leylek.suKatmani) continue;
                if (hit.point.y < leylek.denizSeviyesi + enAzYukseklik || hit.normal.y < enAzDuzluk) continue;
                konum = hit.point;
                return true;
            }
        }
        konum = default;
        return false;
    }
}

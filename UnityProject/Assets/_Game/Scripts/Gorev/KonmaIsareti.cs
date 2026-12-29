using System.Collections.Generic;
using UnityEngine;

// İçine konulacak yer (Safa, Oturum 48: ışık sütunu yok): yaklaşınca yerde beliren, büyüyüp küçülen halka ve yükselen tüyler.
// Uzaktan yönü ekrandaki nokta gösterir (GorevEkrani). Konunca halka bir kez parlar ve kapanır. Örgü kodla kurulur, hareketi gölgelendirici yapar.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class KonmaIsareti : MonoBehaviour
{
    // Ayarlar
    [Tooltip("Halkanın yarıçapı (m); konma da bu alanda sayılır.")]
    public float yaricap = 6f;
    [Tooltip("Halkanın belirmeye başladığı ve tam göründüğü uzaklık (m).")]
    [SerializeField] Vector2 belirme = new Vector2(190f, 120f);
    [SerializeField] int tuySayisi = 16;

    // Durum
    static readonly int idGorunum = Shader.PropertyToID("_Gorunum"), idParlama = Shader.PropertyToID("_Parlama"), idYaricap = Shader.PropertyToID("_Yaricap");
    MeshRenderer cizici;
    MaterialPropertyBlock degerler;
    Mesh orgu;
    const float orguYaricapi = 6f;
    const int izgara = 17;
    readonly List<Vector3> koseler = new List<Vector3>();
    float gorunum, parlama;
    bool acik, belirdi;
    Vector3 istenen;

    void Awake()
    {
        cizici = GetComponent<MeshRenderer>();
        cizici.enabled = false;
        degerler = new MaterialPropertyBlock();
        GetComponent<MeshFilter>().sharedMesh = orgu = OrguKur();
    }

    void OnDestroy() => Destroy(orgu);

    // Yönetim
    public void Goster(Vector3 yer, float cap = 0f)
    {
        acik = true;
        if (cap <= 0f) cap = 6f;
        if (yer == istenen && cap == yaricap) return;
        yaricap = cap;
        transform.localScale = new Vector3(cap / orguYaricapi, 1f, cap / orguYaricapi);
        istenen = yer;
        belirdi = false;
        transform.position = Zemin(yer);
    }

    // Halka havada kalmasın, eğime de gömülmesin: her köşesi altındaki zemine oturur (geri bildirim, Oturum 49)
    Vector3 Zemin(Vector3 yer)
    {
        float orta = Alt(yer, yer.y, out float y0) ? y0 : yer.y;
        orgu.GetVertices(koseler);
        for (int i = 0; i < izgara * izgara; i++)
        {
            Vector3 k = koseler[i], p = new Vector3(yer.x + k.x * yaricap / orguYaricapi, orta, yer.z + k.z * yaricap / orguYaricapi);
            k.y = (Alt(p, orta, out float y) ? Mathf.Clamp(y - orta, -2.5f, 1.4f) : 0f) + 0.14f;
            koseler[i] = k;
        }
        orgu.SetVertices(koseler);
        return new Vector3(yer.x, orta, yer.z);
    }

    static bool Alt(Vector3 p, float orta, out float y)
    {
        bool var_ = Physics.Raycast(new Vector3(p.x, orta + 2f, p.z), Vector3.down, out RaycastHit h, 6f, ~(1 << 2), QueryTriggerInteraction.Ignore);
        y = h.point.y;
        return var_;
    }

    public void Gizle() => acik = false;

    public void Parla()
    {
        acik = belirdi = false;
        parlama = 1f;
        SesCalar.Cal(SesAdi.HedefTamam);
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        gorunum = Mathf.MoveTowards(gorunum, acik || parlama > 0.4f ? 1f : 0f, dt / 0.6f);
        parlama = Mathf.MoveTowards(parlama, 0f, dt / 1.1f);
        cizici.enabled = gorunum > 0f;
        if (!cizici.enabled) return;
        Camera k = Camera.main;
        float uzak = k != null ? Vector3.Distance(k.transform.position, transform.position) : 0f;
        float saydam = gorunum * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(belirme.x, belirme.y, uzak));
        if (acik && !belirdi && saydam >= 0.99f)
        {
            belirdi = true;
            SesCalar.Cal(SesAdi.HalkaBelirme);
        }
        degerler.SetFloat(idGorunum, saydam);
        degerler.SetFloat(idParlama, parlama);
        degerler.SetFloat(idYaricap, orguYaricapi);
        cizici.SetPropertyBlock(degerler);
    }

    // Örgü: uv2.x türü verir (1 halka, 2 tüy), uv2.y tüyün tohumudur
    Mesh OrguKur()
    {
        var kose = new List<Vector3>();
        var uv = new List<Vector2>();
        var tur = new List<Vector2>();
        var ucgen = new List<int>();

        void Dortgen(Vector3 k, System.Func<float, float, Vector3> yer, Vector2 t)
        {
            int n = kose.Count;
            for (int j = 0; j < 4; j++)
            {
                float u = j % 2 * 2f - 1f, v = j / 2 * 2f - 1f;
                kose.Add(k + yer(u, v));
                uv.Add(new Vector2(u, v));
                tur.Add(t);
            }
            ucgen.AddRange(new[] { n, n + 2, n + 1, n + 1, n + 2, n + 3 });
        }
        // Halka: zemine uyan ızgara (ilk köşeler onundur)
        for (int j = 0; j < izgara; j++)
            for (int i = 0; i < izgara; i++)
            {
                float u = i * 2f / (izgara - 1) - 1f, v = j * 2f / (izgara - 1) - 1f;
                kose.Add(new Vector3(u * orguYaricapi * 1.3f, 0.14f, v * orguYaricapi * 1.3f));
                uv.Add(new Vector2(u, v));
                tur.Add(new Vector2(1f, 0f));
                if (i == izgara - 1 || j == izgara - 1) continue;
                int n = j * izgara + i;
                ucgen.AddRange(new[] { n, n + izgara, n + 1, n + 1, n + izgara, n + izgara + 1 });
            }
        for (int i = 0; i < tuySayisi; i++) Dortgen(Vector3.zero, (u, v) => Vector3.zero, new Vector2(2f, (i + 0.5f) / tuySayisi));

        var m = new Mesh { name = "KonmaIsareti" };
        m.SetVertices(kose);
        m.SetUVs(0, uv);
        m.SetUVs(1, tur);
        m.SetTriangles(ucgen, 0);
        m.bounds = new Bounds(Vector3.up * 4f, new Vector3(orguYaricapi * 3f, 10f, orguYaricapi * 3f));
        return m;
    }
}

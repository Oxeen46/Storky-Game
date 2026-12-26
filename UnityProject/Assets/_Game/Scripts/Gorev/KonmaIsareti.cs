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
    float gorunum, parlama;
    bool acik;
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
        transform.position = Zemin(yer);
    }

    // Halka eğimde toprağa gömülmesin: altındaki en yüksek yere oturur
    Vector3 Zemin(Vector3 yer)
    {
        float y = float.NegativeInfinity;
        for (int i = 0; i < 9; i++)
        {
            Vector3 p = yer + (i == 0 ? Vector3.zero : Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * yaricap) + Vector3.up * 3f;
            if (Physics.Raycast(p, Vector3.down, out RaycastHit h, 8f, ~(1 << 2), QueryTriggerInteraction.Ignore)) y = Mathf.Max(y, h.point.y);
        }
        return float.IsInfinity(y) ? yer : new Vector3(yer.x, y, yer.z);
    }

    public void Gizle() => acik = false;

    public void Parla()
    {
        acik = false;
        parlama = 1f;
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
        degerler.SetFloat(idGorunum, gorunum * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(belirme.x, belirme.y, uzak)));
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
        Dortgen(Vector3.up * 0.12f, (u, v) => new Vector3(u, 0f, v) * orguYaricapi * 1.3f, new Vector2(1f, 0f));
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

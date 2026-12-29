using UnityEngine;

// Liman canavarının izi (Yan görev 7): su yüzünde kuyruklu koyu gölge (Shaders/SuGolgesi) ve köpük kabarcıkları. Görev yerini ve yönünü verir.
public class YanLimanIzi : MonoBehaviour
{
    // Görev verir
    public Vector3 yer, yon = Vector3.forward;
    public float buyukluk = 1f;
    public bool sutun, kapali;          // sutun: uzaktan görünsün diye yükselen kabarcıklar

    // Ayarlar
    [SerializeField] int adet = 90;
    [SerializeField] float omur = 1.8f, siklik = 16f;
    [SerializeField] float sesAraligi = 1.4f, sesMenzili = 45f;

    // Durum
    const float golgeYuksekligi = 0.28f;            // en yüksek dalganın hemen üstü: dalgayla titremez
    static readonly Color kopuk = new Color(0.85f, 0.96f, 1f);
    static Mesh dortgen;
    Transform[] kabarciklar;
    float[] yaslar, boylar;
    Vector3[] hizlar;
    Transform golge;
    float birikim, sonrakiSes;
    int sira;

    public void Kur(Material malzeme, Material golgeMalzemesi)
    {
        kabarciklar = new Transform[adet];
        yaslar = new float[adet];
        boylar = new float[adet];
        hizlar = new Vector3[adet];
        for (int i = 0; i < adet; i++)
        {
            kabarciklar[i] = YanIkiYardim.Sekil(PrimitiveType.Sphere, malzeme, kopuk, transform);
            kabarciklar[i].gameObject.SetActive(false);
        }
        if (dortgen == null)
            dortgen = new Mesh
            {
                name = "LimanGolgesi",
                vertices = new[] { new Vector3(-0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f) },
                uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) },
                normals = new[] { Vector3.up, Vector3.up, Vector3.up, Vector3.up },
                triangles = new[] { 0, 1, 2, 0, 2, 3 },
            };
        var g = new GameObject("Golge", typeof(MeshFilter), typeof(MeshRenderer));
        g.GetComponent<MeshFilter>().sharedMesh = dortgen;
        var r = g.GetComponent<MeshRenderer>();
        r.sharedMaterial = golgeMalzemesi;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        golge = g.transform;
        golge.SetParent(transform, false);
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f || kabarciklar == null) return;

        golge.gameObject.SetActive(!kapali);
        if (!kapali && Time.time >= sonrakiSes)
        {
            sonrakiSes = Time.time + sesAraligi;
            SesCalar.CalYer(SesAdi.Kabarcik, yer, sesMenzili);
        }
        float salinim = 1f + 0.05f * Mathf.Sin(Time.time * 2.3f);
        Vector3 ileri = new Vector3(yon.x, 0f, yon.z);
        golge.SetPositionAndRotation(new Vector3(yer.x, golgeYuksekligi, yer.z),
            ileri.sqrMagnitude > 1e-6f ? Quaternion.Slerp(golge.rotation, Quaternion.LookRotation(ileri), 1f - Mathf.Exp(-4f * dt)) : golge.rotation);
        golge.localScale = new Vector3(9f * buyukluk * salinim, 1f, 11f * buyukluk / salinim);

        birikim += kapali ? 0f : dt * siklik * buyukluk * (sutun ? 2f : 1f);
        for (; birikim >= 1f; birikim -= 1f) Dogur();

        for (int i = 0; i < kabarciklar.Length; i++)
        {
            Transform k = kabarciklar[i];
            if (!k.gameObject.activeSelf) continue;
            yaslar[i] += dt / omur;
            if (yaslar[i] >= 1f) { k.gameObject.SetActive(false); continue; }
            k.position += hizlar[i] * dt;
            k.localScale = Vector3.one * (boylar[i] * Mathf.Sin(yaslar[i] * Mathf.PI));
        }
    }

    void Dogur()
    {
        int i = sira;
        sira = (sira + 1) % kabarciklar.Length;
        Vector2 r = Random.insideUnitCircle * (2.2f * buyukluk);
        bool yuksek = sutun && (i & 1) == 0;
        if (yuksek) r *= 0.3f;
        kabarciklar[i].position = new Vector3(yer.x + r.x, 0.1f, yer.z + r.y);
        hizlar[i] = Vector3.up * (yuksek ? Random.Range(5f, 9f) : Random.Range(0.1f, 0.5f));
        boylar[i] = Random.Range(0.25f, 0.75f) * (yuksek ? 1.4f : 1f);
        yaslar[i] = 0f;
        kabarciklar[i].localScale = Vector3.zero;
        kabarciklar[i].gameObject.SetActive(true);
    }
}

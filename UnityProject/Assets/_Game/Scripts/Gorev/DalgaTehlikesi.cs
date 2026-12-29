using System.Collections.Generic;
using UnityEngine;

// Dalgalar (KARARLAR "Dalgalar"): açık denizin üstünde alçaktan uçarken arada bir önde deniz kabarır; önce köpüklü bir şişme (uyarı),
// sonra yüksek bir sırt. Değen yanar. 25 m'nin (fırtınada 45 m) üstünde uçan görmez. Fırtınada (Görev 5) sık, geniş ve yüksektir.
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class DalgaTehlikesi : MonoBehaviour
{
    // Ayarlar
    [Tooltip("İki dalga arasındaki süre (sn).")]
    public Vector2 aralik = new Vector2(12f, 22f);
    [Tooltip("Tepenin denizden yüksekliği (m).")]
    public Vector2 boy = new Vector2(6f, 9f);
    [SerializeField] float en = 52f, kalinlik = 17f;
    [Tooltip("Bundan alçakta uçana dalga gelir (m).")]
    [SerializeField] float yukseklikSiniri = 25f;
    [Header("Fırtınada")]
    [SerializeField] Vector2 firtinaAraligi = new Vector2(2.2f, 4.5f);
    [SerializeField] Vector2 firtinaBoyu = new Vector2(22f, 36f);
    [SerializeField] float firtinaEni = 110f, firtinaKalinligi = 30f, firtinaSiniri = 45f;
    [Tooltip("Uyarı, yükselme, durma ve inme süresi (sn).")]
    [SerializeField] Vector4 sureler = new Vector4(2.0f, 0.7f, 1.1f, 1.3f);
    [Tooltip("Dalganın Storky'ye doğru hızı (m/s).")]
    [SerializeField] float hiz = 5f;
    [Tooltip("Dalganın çıkacağı denizin en az derinliği (m).")]
    [SerializeField] float enAzDerinlik = 5f;

    const float uyariBoyu = 0.14f, varisSuresi = 3.5f;

    // Durum
    [System.NonSerialized] public bool etkin;
    LeylekHareket leylek;
    MeshRenderer cizici;
    float sonraki, gecen = -1f, tepe, buEn, buKalinlik;
    [System.NonSerialized] public bool firtina;
    bool kirildi;
    Vector3 oncekiYer;
    Mesh orgu;

    void Awake()
    {
        leylek = FindAnyObjectByType<LeylekHareket>();
        cizici = GetComponent<MeshRenderer>();
        cizici.enabled = false;
        GetComponent<MeshFilter>().sharedMesh = orgu = OrguKur();
        sonraki = aralik.x;
    }

    void OnDestroy() => Destroy(orgu);

    public void Sifirla()
    {
        etkin = firtina = false;
        gecen = -1f;
        cizici.enabled = false;
        sonraki = aralik.x;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        Vector3 yer = leylek.transform.position, v = (yer - oncekiYer) / dt;
        oncekiYer = yer;
        if (gecen >= 0f) Ilerlet(dt, yer);
        else if (etkin && leylek.AnlikDurum == LeylekHareket.Durum.Ucus && yer.y < (firtina ? firtinaSiniri : yukseklikSiniri) && v.sqrMagnitude < 4000f && (sonraki -= dt) <= 0f) Kaldir(yer, v);
    }

    // Leyleğin birazdan geçeceği yerde kabarır
    void Kaldir(Vector3 yer, Vector3 v)
    {
        v.y = 0f;
        if (v.magnitude < 4f) return;
        buEn = firtina ? firtinaEni : en;
        buKalinlik = firtina ? firtinaKalinligi : kalinlik;
        Vector3 p = yer + v * varisSuresi;
        p.y = 0f;
        // sığ yerde, kıyıda ve adacıkta çıkmaz
        Vector3 yan = Vector3.Cross(Vector3.up, v.normalized);
        for (int i = -1; i <= 1; i++)
            if (Physics.Raycast(p + yan * (i * buEn * 0.55f) + Vector3.up * 60f, Vector3.down, out RaycastHit h, 60f + enAzDerinlik, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) { sonraki = 1f; return; }
        transform.SetPositionAndRotation(p, Quaternion.LookRotation(-v.normalized));
        Vector2 b = firtina ? firtinaBoyu : boy;
        tepe = Random.Range(b.x, b.y);
        gecen = 0f;
        kirildi = false;
        cizici.enabled = true;
        // Hızlı uçarken dalga 90 m'den uzakta doğar; uyarı yine de duyulsun
        SesCalar.CalYer(SesAdi.DalgaYaklasma, p, Mathf.Max(90f, SesCalar.Uzaklik(p) * 2f));
    }

    void Ilerlet(float dt, Vector3 yer)
    {
        gecen += dt;
        float t = gecen, k;
        if (t < sureler.x) k = uyariBoyu * Mathf.SmoothStep(0f, 1f, t / sureler.x * 2f) * (1f + 0.25f * Mathf.Sin(t * 14f));
        else if ((t -= sureler.x) < sureler.y) k = Mathf.Lerp(uyariBoyu, 1f, Mathf.SmoothStep(0f, 1f, t / sureler.y));
        else if ((t -= sureler.y) < sureler.z) k = 1f;
        else if ((t -= sureler.z) < sureler.w) { k = 1f - Mathf.SmoothStep(0f, 1f, t / sureler.w); Kir(yer); }
        else
        {
            gecen = -1f;
            cizici.enabled = false;
            Vector2 a = firtina ? firtinaAraligi : aralik;
            sonraki = Random.Range(a.x, a.y);
            return;
        }
        transform.position += transform.forward * (hiz * dt);
        float y = tepe * k;
        transform.localScale = new Vector3(buEn * 0.5f, Mathf.Max(0.02f, y), buKalinlik * 0.5f);

        // Temas
        if (leylek.AnlikDurum != LeylekHareket.Durum.Ucus) return;
        Vector3 d = Quaternion.Inverse(transform.rotation) * (yer - transform.position);
        float x = d.x / (buEn * 0.5f), z = d.z / (buKalinlik * 0.5f);
        if (Mathf.Abs(x) < 1f && Mathf.Abs(z) < 1f && d.y < Yukseklik(x, z) * y - 0.2f) { Kir(yer); leylek.Carpildi(true); }
    }

    // Dalga inerken ya da Storky'ye çarpınca bir kez
    void Kir(Vector3 yer)
    {
        if (kirildi) return;
        kirildi = true;
        SesCalar.CalYer(SesAdi.DalgaKirilma, transform.position, Mathf.Max(120f, SesCalar.Uzaklik(transform.position) * 1.6f));
    }

    // Biçim: ortası yüksek, iki ucu alçalan, öne yatık sırt
    static float Yukseklik(float x, float z)
    {
        float uc = 1f - Mathf.Pow(Mathf.Abs(x), 2.4f);
        float sirt = Mathf.Exp(-Mathf.Pow((z - 0.12f) / (z > 0.12f ? 0.34f : 0.5f), 2f));
        return uc * sirt * (0.9f + 0.1f * Mathf.Sin(x * 11f));
    }

    static Mesh OrguKur()
    {
        const int nx = 30, nz = 14;
        var kose = new List<Vector3>();
        var uv = new List<Vector2>();
        var ucgen = new List<int>();
        Vector3 Nokta(int i, int j)
        {
            float x = i * 2f / nx - 1f, z = j * 2f / nz - 1f;
            float h = Yukseklik(x, z);
            // Kenarlar denizin altında kalır: kıyısı düz çizgi değil, dalganın kendi biçimidir
            return new Vector3(x * (1f + 0.05f * Mathf.Sin(j * 1.9f)), h * (1.12f + 0.07f * Mathf.Sin(i * 2.3f + j)) - 0.13f - 0.05f * Mathf.Sin(i * 1.3f + j * 2.1f), z + h * h * 0.42f);
        }
        void Ucgen(Vector3 a, Vector3 b, Vector3 c)
        {
            foreach (Vector3 p in new[] { a, b, c }) { ucgen.Add(kose.Count); kose.Add(p); uv.Add(new Vector2(p.x * 0.5f + 0.5f, Mathf.Clamp01(p.y))); }
        }
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < nz; j++)
            {
                Vector3 a = Nokta(i, j), b = Nokta(i, j + 1), c = Nokta(i + 1, j), d = Nokta(i + 1, j + 1);
                Ucgen(a, b, c);
                Ucgen(c, b, d);
            }
        var m = new Mesh { name = "Dalga" };
        m.SetVertices(kose);
        m.SetUVs(0, uv);
        m.SetTriangles(ucgen, 0);
        m.RecalculateBounds();
        return m;
    }
}

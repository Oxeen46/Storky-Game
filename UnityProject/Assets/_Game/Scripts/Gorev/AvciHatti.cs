using System.Collections.Generic;
using UnityEngine;

// Görev 9'un tehlikesi (KARARLAR "Avcı tasarımı"): denizde sabit duran tekneler, göğü tarayan projektörler.
// Işıkta kalan Storky beyaz parlar ve ekranın kenarı kızarır; süre dolarsa vurulur ve mevcut kaza kuralıyla son checkpoint'ten sürer.
// Işıktan çıkınca sayaç sıfırlanır. Işık gerçek ışık değildir, ucuz bir konidir.
public class AvciHatti : MonoBehaviour
{
    // Ayarlar
    [Tooltip("Işıkta kalınabilen süre (sn).")]
    [SerializeField] float sabir = 1.5f;
    [Tooltip("Hüzmenin boyu (m) ve yarı açısı (derece).")]
    [SerializeField] float huzmeBoyu = 300f;
    [SerializeField, Range(1f, 15f)] float huzmeAcisi = 5f;
    [Tooltip("Projektörün teknedeki yeri (m).")]
    [SerializeField] Vector3 lamba = new Vector3(0f, 4.2f, -0.4f);
    [Tooltip("Vurulduktan sonra korunulan süre (sn).")]
    [SerializeField] float korunma = 4f;

    // Durum
    static readonly int idUyari = Shader.PropertyToID("_Uyari"), idParlama = Shader.PropertyToID("_Parlama");
    class Tekne
    {
        public Transform govde, huzme;
        public MeshRenderer cizici;
        public int desen;
        public float faz, uyari, yon;
    }
    readonly List<Tekne> tekneler = new List<Tekne>();
    LeylekHareket leylek;
    Renderer[] govde;
    MaterialPropertyBlock degerler;
    Mesh koni;
    float isikta, korunmaBitis, beyaz;

    // 0 güvende, 1 vurulmak üzere
    public float Tehlike => Mathf.Clamp01(isikta / sabir);
    public System.Action vuruldu;

    void Awake()
    {
        leylek = FindAnyObjectByType<LeylekHareket>();
        degerler = new MaterialPropertyBlock();
    }

    void OnDestroy()
    {
        Parlat(0f);
        if (koni != null) Destroy(koni);
    }

    // Kurulum: yerler deniz üstündedir; w teknenin yönü
    public void Kur(GameObject tekneKalibi, Material malzeme, Vector4[] yerler)
    {
        koni = KoniKur();
        govde = leylek.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < yerler.Length; i++)
        {
            Vector4 y = yerler[i];
            var t = new Tekne { desen = i % 3, faz = i * 1.7f, yon = y.w };
            t.govde = Instantiate(tekneKalibi, new Vector3(y.x, y.y, y.z), Quaternion.Euler(0f, y.w, 0f), transform).transform;
            var h = new GameObject("Huzme", typeof(MeshFilter), typeof(MeshRenderer));
            h.transform.SetParent(transform, false);
            h.transform.position = t.govde.TransformPoint(lamba);
            float r = Mathf.Tan(huzmeAcisi * Mathf.Deg2Rad) * huzmeBoyu;
            h.transform.localScale = new Vector3(r, r, huzmeBoyu);
            h.GetComponent<MeshFilter>().sharedMesh = koni;
            t.cizici = h.GetComponent<MeshRenderer>();
            t.cizici.sharedMaterial = malzeme;
            t.cizici.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            t.huzme = h.transform;
            tekneler.Add(t);
        }
    }

    // Tarama
    void Update()
    {
        float dt = Time.deltaTime, zaman = Time.time;
        if (dt <= 0f) return;
        Vector3 kus = leylek.transform.position + Vector3.up * 0.7f;
        bool ucuyor = leylek.AnlikDurum == LeylekHareket.Durum.Ucus || leylek.AnlikDurum == LeylekHareket.Durum.Kalkis;
        bool goruldu = false;
        foreach (Tekne t in tekneler)
        {
            float a = zaman * 0.32f + t.faz, yon, dik;
            if (t.desen == 0) { yon = 75f * Mathf.Sin(a); dik = 38f + 12f * Mathf.Sin(a * 0.6f); }             // sağa sola
            else if (t.desen == 1) { yon = 25f * Mathf.Sin(a * 0.5f); dik = 46f + 34f * Mathf.Sin(a * 1.1f); }  // aşağı yukarı
            else { yon = 60f * Mathf.Sin(a); dik = 48f + 26f * Mathf.Cos(a); }                                    // daire
            t.huzme.rotation = Quaternion.Euler(-dik, t.yon + yon, 0f);

            Vector3 d = kus - t.huzme.position;
            bool icinde = ucuyor && zaman > korunmaBitis && d.sqrMagnitude < huzmeBoyu * huzmeBoyu && Vector3.Angle(t.huzme.forward, d) < huzmeAcisi * 1.12f
                          && !Physics.Raycast(kus, -d.normalized, d.magnitude - 8f, leylek.carpismaKatmanlari, QueryTriggerInteraction.Ignore);
            goruldu |= icinde;
            t.uyari = Mathf.MoveTowards(t.uyari, icinde ? 1f : 0f, dt * 6f);
            degerler.Clear();
            degerler.SetFloat(idUyari, t.uyari);
            t.cizici.SetPropertyBlock(degerler);
        }
        isikta = goruldu ? isikta + dt : 0f;
        beyaz = Mathf.MoveTowards(beyaz, goruldu ? 0.55f + 0.25f * Mathf.Sin(zaman * 26f) : 0f, dt * 8f);
        Parlat(beyaz);
        if (isikta < sabir) return;
        isikta = 0f;
        korunmaBitis = zaman + korunma;
        leylek.Carpildi(false);
        vuruldu?.Invoke();
    }

    void Parlat(float guc)
    {
        if (govde == null) return;
        foreach (Renderer r in govde)
        {
            if (r == null) continue;
            if (guc <= 0f) { r.SetPropertyBlock(null); continue; }
            degerler.Clear();
            degerler.SetFloat(idParlama, guc);
            r.SetPropertyBlock(degerler);
        }
    }

    // Birim koni: ucu başlangıçta, ağzı z = 1'de
    static Mesh KoniKur()
    {
        const int dilim = 28;
        var kose = new List<Vector3>();
        var uv = new List<Vector2>();
        var ucgen = new List<int>();
        for (int i = 0; i <= dilim; i++)
        {
            float a = i * Mathf.PI * 2f / dilim;
            for (int j = 0; j < 2; j++)
            {
                float r = j == 0 ? 0.03f : 1f;
                kose.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, j));
                uv.Add(new Vector2((float)i / dilim, j));
            }
            if (i == dilim) break;
            int n = i * 2;
            ucgen.AddRange(new[] { n, n + 1, n + 2, n + 2, n + 1, n + 3 });
        }
        var m = new Mesh { name = "Huzme" };
        m.SetVertices(kose);
        m.SetUVs(0, uv);
        m.SetTriangles(ucgen, 0);
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }
}

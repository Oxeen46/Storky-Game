using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

// Kameranın yakınındaki çimenli üçgenlere 3D çim ve çiçek çizer (Oturum 28).
// Arazi parçasına içe aktarılırken takılır (ModelIceAktarici); çimin yeri ve rengi palet hücresinden okunur.
// Uzaklaşan hücrelerin tamponu bırakılır; geri gelince aynı tohumla aynı çim kurulur.
[RequireComponent(typeof(MeshFilter))]
public class CimCizici : MonoBehaviour
{
    // Ayarlar
    [Header("Görünüm")]
    public Material materyal;
    [Tooltip("Metrekareye düşen çim öbeği")] public float siklik = 9f;
    [Tooltip("Metrekareye düşen çiçek (yalnızca çiçekli lekelerde)")] public float cicekSikligi = 0.5f;
    [Tooltip("Bu eğimden dik yere çim konmaz (normalin y'si)")] public float enAzDuzluk = 0.78f;

    [Header("Mesafe (Yüksek, Orta, Düşük)")]
    public Vector3 tamMesafe = new Vector3(35f, 22f, 12f);
    public Vector3 bitisMesafesi = new Vector3(95f, 60f, 35f);
    public Vector3 siklikOrani = new Vector3(1f, 0.6f, 0.35f);

    // Sabitler
    const float hucreBoyu = 16f;
    const int karedeKurulacak = 3;
    const float ustIsin = 14f;
    const float yakinModel = 10f;      // bundan uzakta yaprak tek üçgendir
    const float birakmaPayi = 60f;     // bitişten bu kadar uzaklaşan hücrenin tamponu bırakılır
    const string araziOnEki = "Arazi_";
    const float leylekEtkisi = 0.9f;

    // Veri
    [StructLayout(LayoutKind.Sequential)]
    struct Yer { public Vector3 konum; public uint paket; }

    class Hucre
    {
        public readonly List<int> ucgenler = new List<int>();
        public Bounds sinir;
        public bool kuruldu;
        public Vector2Int anahtar;
        public GraphicsBuffer cim, cicek;
        public int cimSayisi, cicekSayisi;
        public MaterialPropertyBlock cimBlok, cicekBlok;
    }

    readonly Dictionary<Vector2Int, Hucre> hucreler = new Dictionary<Vector2Int, Hucre>();
    readonly List<Yer> gecici = new List<Yer>();
    Vector3[] koseler;
    int[] indeksler;
    byte[] satirlar, sutunlar;
    Bounds parcaSiniri;
    bool parcaVar;
    Mesh cimMesh, cimMeshUzak, cicekMesh;
    Transform leylek;
    static readonly int yerlerId = Shader.PropertyToID("_Yerler"), sayiId = Shader.PropertyToID("_YerSayisi"),
        mesafeId = Shader.PropertyToID("_CimMesafe"), leylekId = Shader.PropertyToID("_LeylekYeri");

    int kurulu;
    public int CizilenUcgen { get; private set; }

    // Kurulum
    void OnEnable()
    {
        Mesh m = GetComponent<MeshFilter>().sharedMesh;
        if (materyal == null || m == null || !m.isReadable)
        {
            Debug.LogError("CimCizici: materyal yok ya da mesh okunamıyor.", this);
            enabled = false;
            return;
        }
        var hareket = FindAnyObjectByType<LeylekHareket>();
        leylek = hareket != null ? hareket.transform : null;

        cimMesh = CimMeshKur(false);
        cimMeshUzak = CimMeshKur(true);
        cicekMesh = CicekMeshKur();
        HucrelereAyir(m);
    }

    void OnDisable()
    {
        foreach (Hucre h in hucreler.Values) Birak(h);
        hucreler.Clear();
        if (cimMesh != null) Destroy(cimMesh);
        if (cimMeshUzak != null) Destroy(cimMeshUzak);
        if (cicekMesh != null) Destroy(cicekMesh);
    }

    void HucrelereAyir(Mesh m)
    {
        koseler = m.vertices;
        for (int i = 0; i < koseler.Length; i++) koseler[i] = transform.TransformPoint(koseler[i]);
        indeksler = m.triangles;
        Vector2[] uv = m.uv;
        int adet = indeksler.Length / 3;
        satirlar = new byte[adet];
        sutunlar = new byte[adet];

        for (int t = 0; t < adet; t++)
        {
            Vector2 u = uv[indeksler[t * 3]];
            int satir = Mathf.Clamp((int)((1f - u.y) * 16f), 0, 15), sutun = Mathf.Clamp((int)(u.x * 16f), 0, 15);
            if (satir != 0 && satir != 12) continue;   // yalnızca çimen ve çiçekli çayır
            Vector3 a = koseler[indeksler[t * 3]], b = koseler[indeksler[t * 3 + 1]], c = koseler[indeksler[t * 3 + 2]];
            if (Vector3.Cross(b - a, c - a).normalized.y < enAzDuzluk) continue;
            satirlar[t] = (byte)satir;
            sutunlar[t] = (byte)sutun;

            Vector3 o = (a + b + c) / 3f;
            var anahtar = new Vector2Int(Mathf.FloorToInt(o.x / hucreBoyu), Mathf.FloorToInt(o.z / hucreBoyu));
            if (!hucreler.TryGetValue(anahtar, out Hucre h)) hucreler[anahtar] = h = new Hucre { sinir = new Bounds(a, Vector3.zero), anahtar = anahtar };
            h.ucgenler.Add(t);
            h.sinir.Encapsulate(a); h.sinir.Encapsulate(b); h.sinir.Encapsulate(c);
        }
        foreach (Hucre h in hucreler.Values) { h.sinir.Expand(new Vector3(1f, 1.5f, 1f)); parcaSiniri = parcaVar ? Birlestir(parcaSiniri, h.sinir) : h.sinir; parcaVar = true; }
    }

    // Bir hücrenin çim ve çiçek yerleri (her açılışta aynı)
    void Kur(Hucre h, int tohum)
    {
        h.kuruldu = true;
        kurulu++;
        var r = new System.Random(tohum);
        Serp(h, r, siklik, false);
        h.cimSayisi = Yaz(ref h.cim, ref h.cimBlok);
        Serp(h, r, cicekSikligi, true);
        h.cicekSayisi = Yaz(ref h.cicek, ref h.cicekBlok);
    }

    void Birak(Hucre h)
    {
        if (!h.kuruldu) return;
        h.cim?.Release(); h.cicek?.Release();
        h.cim = h.cicek = null;
        h.cimSayisi = h.cicekSayisi = 0;
        h.kuruldu = false;
        kurulu--;
    }

    static Bounds Birlestir(Bounds a, Bounds b) { a.Encapsulate(b); return a; }

    void Serp(Hucre h, System.Random r, float yogunluk, bool cicek)
    {
        gecici.Clear();
        foreach (int t in h.ucgenler)
        {
            Vector3 a = koseler[indeksler[t * 3]], b = koseler[indeksler[t * 3 + 1]], c = koseler[indeksler[t * 3 + 2]];
            Vector3 n = Vector3.Cross(b - a, c - a).normalized;
            float beklenen = Vector3.Cross(b - a, c - a).magnitude * 0.5f * yogunluk * (cicek && satirlar[t] == 12 ? 2f : 1f);
            int adet = (int)beklenen + (r.NextDouble() < beklenen - (int)beklenen ? 1 : 0);
            for (int i = 0; i < adet; i++)
            {
                float u = (float)r.NextDouble(), v = (float)r.NextDouble();
                if (u + v > 1f) { u = 1f - u; v = 1f - v; }
                Vector3 p = a + (b - a) * u + (c - a) * v;
                uint rast = (uint)r.Next(256) | ((uint)(n.x * 127.5f + 127.5f) << 8) | ((uint)(n.z * 127.5f + 127.5f) << 16);
                uint satir = satirlar[t], sutun = sutunlar[t];
                if (cicek)
                {
                    float leke = Mathf.PerlinNoise(p.x * 0.045f + 31f, p.z * 0.045f + 7f);
                    if (satir != 12 && leke < 0.58f) continue;
                    satir = 12;
                    float tur = Mathf.PerlinNoise(p.x * 0.11f + 90f, p.z * 0.11f + 50f);
                    sutun = tur < 0.4f ? 0u : tur < 0.52f ? 3u : tur < 0.63f ? 5u : 7u;
                }
                // ev, yol ve ağaç gövdesinin altına girmesin
                if (Physics.Raycast(p + Vector3.up * ustIsin, Vector3.down, out RaycastHit hit, ustIsin + 0.3f, ~0, QueryTriggerInteraction.Ignore) && !hit.collider.name.StartsWith(araziOnEki)) continue;
                gecici.Add(new Yer { konum = p, paket = satir | (sutun << 4) | (rast << 8) });
            }
        }
        // sıra karıştırılır: uzakta ilk N tane çizilince seyrelme eşit dağılır
        for (int i = gecici.Count - 1; i > 0; i--) { int j = r.Next(i + 1); (gecici[i], gecici[j]) = (gecici[j], gecici[i]); }
    }

    int Yaz(ref GraphicsBuffer tampon, ref MaterialPropertyBlock blok)
    {
        if (gecici.Count == 0) return 0;
        tampon = new GraphicsBuffer(GraphicsBuffer.Target.Structured, gecici.Count, 16);
        tampon.SetData(gecici);
        blok = new MaterialPropertyBlock();
        blok.SetBuffer(yerlerId, tampon);
        return gecici.Count;
    }

    // Çizim
    void LateUpdate()
    {
        Camera k = Camera.main;
        if (k == null) return;
        int kademe = Mathf.Clamp(QualitySettings.names.Length - 1 - QualitySettings.GetQualityLevel(), 0, 2);
        string ad = QualitySettings.names[QualitySettings.GetQualityLevel()];
        kademe = ad.StartsWith("Y") ? 0 : ad.StartsWith("O") ? 1 : ad.StartsWith("D") ? 2 : kademe;
        float tam = tamMesafe[kademe], bitis = bitisMesafesi[kademe], oran = siklikOrani[kademe];

        Shader.SetGlobalVector(mesafeId, new Vector4(tam, bitis, 0f, 0f));
        Shader.SetGlobalVector(leylekId, leylek == null ? Vector4.zero : new Vector4(leylek.position.x, leylek.position.y, leylek.position.z, leylekEtkisi));

        Vector3 kam = k.transform.position;
        CizilenUcgen = 0;
        if (!parcaVar || Mathf.Sqrt(parcaSiniri.SqrDistance(kam)) > bitis + birakmaPayi)
        {
            if (kurulu > 0) foreach (Hucre h in hucreler.Values) Birak(h);
            return;
        }
        int kurulan = 0;
        foreach (var cift in hucreler)
        {
            Hucre h = cift.Value;
            float uzak = Mathf.Sqrt(h.sinir.SqrDistance(kam));
            if (uzak > bitis) { if (h.kuruldu && uzak > bitis + birakmaPayi) Birak(h); continue; }
            if (!h.kuruldu)
            {
                if (kurulan >= karedeKurulacak) continue;
                kurulan++;
                Kur(h, cift.Key.x * 73856093 ^ cift.Key.y * 19349663);
            }
            float yogun = Mathf.Clamp01((bitis - uzak) / (bitis - tam)) * oran;
            Ciz(h.cimBlok, uzak > yakinModel ? cimMeshUzak : cimMesh, h.cimSayisi, yogun, oran, h.sinir, k);
            Ciz(h.cicekBlok, cicekMesh, h.cicekSayisi, yogun, oran, h.sinir, k);
        }
    }

    void Ciz(MaterialPropertyBlock blok, Mesh mesh, int sayi, float yogun, float oran, Bounds sinir, Camera k)
    {
        int n = Mathf.CeilToInt(sayi * yogun);
        if (n == 0) return;
        blok.SetFloat(sayiId, Mathf.Max(1f, sayi * oran));
        var p = new RenderParams(materyal) { worldBounds = sinir, matProps = blok, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true, camera = k };
        Graphics.RenderMeshPrimitives(p, mesh, 0, n);
        CizilenUcgen += n * (int)(mesh.GetIndexCount(0) / 3);
    }

    // Modeller: altı yapraklı öbek ve beş yapraklı çiçek
    static Mesh CimMeshKur(bool uzak)
    {
        var v = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>();
        var r = new System.Random(5);
        for (int i = 0; i < 6; i++)
        {
            float aci = i * 1.0472f + (float)r.NextDouble() * 0.6f, boy = 0.15f + (float)r.NextDouble() * 0.13f, en = 0.020f + (float)r.NextDouble() * 0.010f;
            var disa = new Vector3(Mathf.Cos(aci), 0f, Mathf.Sin(aci));
            var yan = new Vector3(-disa.z, 0f, disa.x) * en;
            Vector3 dip = disa * (0.03f + (float)r.NextDouble() * 0.10f);
            Vector3 orta = dip + disa * boy * 0.18f + Vector3.up * boy * 0.55f, uc = dip + disa * boy * 0.55f + Vector3.up * boy;
            int b = v.Count;
            if (uzak)
            {
                v.Add(dip - yan * 1.15f); v.Add(dip + yan * 1.15f); v.Add(uc);
                u.Add(Vector2.zero); u.Add(Vector2.zero); u.Add(new Vector2(0f, 1f));
                t.AddRange(new[] { b, b + 2, b + 1 });
                continue;
            }
            v.Add(dip - yan); v.Add(dip + yan); v.Add(orta - yan * 0.8f); v.Add(orta + yan * 0.8f); v.Add(uc);
            u.Add(Vector2.zero); u.Add(Vector2.zero); u.Add(new Vector2(0f, 0.55f)); u.Add(new Vector2(0f, 0.55f)); u.Add(new Vector2(0f, 1f));
            t.AddRange(new[] { b, b + 2, b + 1, b + 1, b + 2, b + 3, b + 2, b + 4, b + 3 });
        }
        return MeshYap("CimObegi", v, u, t);
    }

    static Mesh CicekMeshKur()
    {
        var v = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>();
        // sap
        const float boy = 0.36f;
        v.Add(new Vector3(-0.012f, 0f, 0f)); v.Add(new Vector3(0.012f, 0f, 0f)); v.Add(new Vector3(0f, boy, 0f));
        u.Add(Vector2.zero); u.Add(Vector2.zero); u.Add(new Vector2(0f, 1f));
        t.AddRange(new[] { 0, 2, 1 });
        // taç
        int o = v.Count;
        v.Add(new Vector3(0f, boy - 0.015f, 0f)); u.Add(Vector2.one);
        for (int i = 0; i < 10; i++)
        {
            float a = i * Mathf.PI / 5f, r = i % 2 == 0 ? 0.085f : 0.04f;
            v.Add(new Vector3(Mathf.Cos(a) * r, boy + (i % 2 == 0 ? 0.025f : 0f), Mathf.Sin(a) * r)); u.Add(Vector2.one);
            t.AddRange(new[] { o, o + 1 + (i + 1) % 10, o + 1 + i });
        }
        return MeshYap("Cicek", v, u, t);
    }

    static Mesh MeshYap(string ad, List<Vector3> v, List<Vector2> u, List<int> t)
    {
        var m = new Mesh { name = ad };
        m.SetVertices(v); m.SetUVs(0, u); m.SetTriangles(t, 0);
        m.UploadMeshData(true);
        return m;
    }
}

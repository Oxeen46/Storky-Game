using UnityEngine;
using UnityEngine.Rendering;

// Uçuşun görsel efektleri (Safa, Oturum 45):
// · 16 m/s üstünde kanat uçlarında ince, saydam hava izleri;
// · 35 m/s ve üstünde ekranın kenarlarında hız çizgileri;
// · suya yaklaştıkça su yüzünde leyleğin gölgesi ve halkalar (Storky/Su okur), arkada köpük izi, değince damlalar.
// Yüksekliği suya bakarak anlamak için: gölge ve halka alçaldıkça küçülüp keskinleşir.
[RequireComponent(typeof(LeylekHareket))]
[DefaultExecutionOrder(200)]
public class LeylekEfektleri : MonoBehaviour
{
    // Malzemeler
    [Header("Malzemeler")]
    public Material izMalzemesi;
    public Material cizgiMalzemesi;
    public Material suIziMalzemesi;
    public Material damlaMalzemesi;

    // Hava izleri
    [Header("Hava izleri")]
    [Tooltip("İzlerin belirmeye başladığı ve tam güce ulaştığı hız (m/s).")]
    public Vector2 izHizi = new Vector2(16f, 32f);
    [Tooltip("Ana izin ve ince tellerin kalma süresi (sn).")]
    public Vector2 izSuresi = new Vector2(0.9f, 0.55f);
    [Tooltip("Ana izin ve ince tellerin en geniş yeri (m).")]
    public Vector2 izGenisligi = new Vector2(0.07f, 0.03f);
    public Color izRengi = new Color(0.94f, 0.98f, 1f, 0.34f);

    // Hız çizgileri
    [Header("Hız çizgileri")]
    [Tooltip("Çizgilerin çıktığı hız ve en güçlü olduğu hız (m/s).")]
    public Vector2 cizgiHizi = new Vector2(35f, 40f);
    [Tooltip("Belirme ve kaybolma süresi (sn).")]
    public float cizgiGecisi = 0.35f;

    // Su
    [Header("Su")]
    [Tooltip("Köpük izinin başladığı yükseklik (m; modelin altından suya).")]
    public float suIziYuksekligi = 2.5f;
    [Tooltip("Damlaların sıçradığı yükseklik (m).")]
    public float damlaYuksekligi = 0.35f;

    // Sabitler
    static readonly int gucId = Shader.PropertyToID("_Guc"), merkezId = Shader.PropertyToID("_Merkez"),
        kusId = Shader.PropertyToID("_StorkyKus"), kusYonId = Shader.PropertyToID("_StorkyKusYon");

    // Parçalar
    LeylekHareket hareket;
    readonly TrailRenderer[] izler = new TrailRenderer[6];
    TrailRenderer suIzi;
    ParticleSystem damlalar;
    Mesh cerceve;
    Material izKopya, cizgiKopya;
    float izGucu, cizgiGucu;

    // Kurulum: model LeylekModel.Awake'te kurulur, kemikler Start'ta hazırdır
    void Start()
    {
        hareket = GetComponent<LeylekHareket>();
        if (izMalzemesi != null)
        {
            izKopya = new Material(izMalzemesi);
            int n = 0;
            foreach (string yan in new[] { "_R", "_L" })
            {
                Transform uc = Bul(transform, "UcTuylerDis" + yan), el = Bul(transform, "El" + yan);
                if (uc == null || el == null) continue;
                Vector3 disa = (uc.position - el.position).normalized;
                izler[n++] = HavaIzi(uc, disa * 0.25f, izSuresi.x, izGenisligi.x, 1f);
                izler[n++] = HavaIzi(uc, disa * 0.16f - transform.forward * 0.07f, izSuresi.y, izGenisligi.y, 0.6f);
                izler[n++] = HavaIzi(uc, disa * 0.05f - transform.forward * 0.13f, izSuresi.y * 0.8f, izGenisligi.y, 0.45f);
            }
        }
        if (cizgiMalzemesi != null)
        {
            cizgiKopya = new Material(cizgiMalzemesi);
            cerceve = CerceveKur();
        }
        if (suIziMalzemesi != null) suIzi = SuIziKur();
        if (damlaMalzemesi != null) damlalar = DamlaKur();
    }

    void OnDisable() => Shader.SetGlobalVector(kusId, Vector4.zero);

    void OnDestroy()
    {
        if (izKopya != null) Destroy(izKopya);
        if (cizgiKopya != null) Destroy(cizgiKopya);
        if (cerceve != null) Destroy(cerceve);
    }

    // Kamera yerini aldıktan sonra
    void LateUpdate()
    {
        bool ucuyor = hareket.AnlikDurum == LeylekHareket.Durum.Ucus || hareket.AnlikDurum == LeylekHareket.Durum.Kalkis;
        float hiz = ucuyor ? hareket.Hiz : 0f;
        HavaIzleri(hiz);
        HizCizgileri(hiz);
        Su(ucuyor, hiz);
    }

    void HavaIzleri(float hiz)
    {
        if (izKopya == null) return;
        izGucu = Mathf.MoveTowards(izGucu, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(izHizi.x, izHizi.y, hiz)), Time.deltaTime * 2.5f);
        izKopya.SetFloat(gucId, izGucu);
        bool acik = hiz > izHizi.x;
        foreach (TrailRenderer iz in izler)
            if (iz != null && iz.emitting != acik) iz.emitting = acik;
    }

    void HizCizgileri(float hiz)
    {
        if (cizgiKopya == null) return;
        // sınırda yanıp sönmesin: bir kez çıkınca 1 m/s altına kadar sürer
        bool acik = hiz >= cizgiHizi.x - (cizgiGucu > 0f ? 1f : 0f);
        float hedef = acik ? Mathf.Lerp(0.45f, 1f, Mathf.InverseLerp(cizgiHizi.x, cizgiHizi.y, hiz)) : 0f;
        cizgiGucu = Mathf.MoveTowards(cizgiGucu, hedef, Time.deltaTime / Mathf.Max(0.01f, cizgiGecisi));
        Camera k = Camera.main;
        if (cizgiGucu <= 0f || k == null || k.cullingMask == 0) return;

        // çizgiler gidilen yönden çıkar; kamera başka yere çevrilmişse ekranın ortasından
        Vector3 yon = Quaternion.Euler(-hareket.Pitch, hareket.Yaw, 0f) * Vector3.forward;
        Vector3 e = k.WorldToViewportPoint(k.transform.position + yon * 100f);
        Vector2 merkez = e.z > 0f ? new Vector2(Mathf.Clamp(e.x, 0.35f, 0.65f), Mathf.Clamp(e.y, 0.35f, 0.65f)) : new Vector2(0.5f, 0.5f);
        cizgiKopya.SetFloat(gucId, cizgiGucu);
        cizgiKopya.SetVector(merkezId, merkez);
        var p = new RenderParams(cizgiKopya) { camera = k, worldBounds = new Bounds(k.transform.position, Vector3.one * 1000f), shadowCastingMode = ShadowCastingMode.Off };
        Graphics.RenderMesh(p, cerceve, 0, Matrix4x4.identity);
    }

    void Su(bool ucuyor, float hiz)
    {
        bool suda = hareket.SuUstunde(out float suY, out float yukseklik) && ucuyor;
        Vector3 yer = transform.position;
        Shader.SetGlobalVector(kusId, new Vector4(yer.x, suY + Mathf.Max(0f, yukseklik), yer.z, suda ? 1f : 0f));
        float a = hareket.Yaw * Mathf.Deg2Rad;
        Shader.SetGlobalVector(kusYonId, new Vector4(Mathf.Sin(a), Mathf.Cos(a), Mathf.Clamp01(hiz / 16f), 0f));

        bool izVar = suda && yukseklik < suIziYuksekligi && hiz > 5f;
        if (suIzi != null)
        {
            suIzi.transform.SetPositionAndRotation(new Vector3(yer.x, suY + 0.1f, yer.z), Quaternion.Euler(-90f, 0f, 0f));
            if (suIzi.emitting != izVar) suIzi.emitting = izVar;
        }
        if (damlalar != null)
        {
            bool sicrar = suda && yukseklik < damlaYuksekligi && hiz > 5f;
            damlalar.transform.position = new Vector3(yer.x, suY, yer.z);
            if (sicrar != damlalar.isEmitting) { if (sicrar) damlalar.Play(); else damlalar.Stop(); }
        }
    }

    // Kurucular
    TrailRenderer HavaIzi(Transform kemik, Vector3 kayma, float sure, float genislik, float guc)
    {
        TrailRenderer iz = Serit("HavaIzi", kemik, izKopya, sure, genislik, izRengi, guc);
        iz.transform.position = kemik.position + kayma;
        // baş ince başlar, hemen açılır, kuyruk uzun uzun incelir
        iz.widthCurve = new AnimationCurve(new Keyframe(0f, 0.15f), new Keyframe(0.18f, 1f), new Keyframe(1f, 0.25f));
        iz.minVertexDistance = 0.25f;
        return iz;
    }

    TrailRenderer SuIziKur()
    {
        TrailRenderer iz = Serit("SuIzi", null, suIziMalzemesi, 1.7f, 2.8f, new Color(0.96f, 0.99f, 1f, 0.8f), 1f);
        iz.alignment = LineAlignment.TransformZ;
        iz.widthCurve = new AnimationCurve(new Keyframe(0f, 0.16f), new Keyframe(0.35f, 0.55f), new Keyframe(1f, 1f));
        iz.minVertexDistance = 0.4f;
        return iz;
    }

    static TrailRenderer Serit(string ad, Transform ebeveyn, Material m, float sure, float genislik, Color renk, float guc)
    {
        var iz = new GameObject(ad).AddComponent<TrailRenderer>();
        iz.transform.SetParent(ebeveyn, false);
        iz.time = sure;
        iz.widthMultiplier = genislik;
        iz.sharedMaterial = m;
        iz.shadowCastingMode = ShadowCastingMode.Off;
        iz.receiveShadows = false;
        var g = new Gradient();
        float a = renk.a * guc;
        g.SetKeys(new[] { new GradientColorKey(renk, 0f), new GradientColorKey(renk, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(a, 0.08f), new GradientAlphaKey(a * 0.55f, 0.45f), new GradientAlphaKey(0f, 1f) });
        iz.colorGradient = g;
        iz.emitting = false;
        return iz;
    }

    // Suya değince arkaya ve yukarı sıçrayan küçük katı damlalar
    ParticleSystem DamlaKur()
    {
        var ps = new GameObject("SuDamlalari").AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var ana = ps.main;
        ana.playOnAwake = false;
        ana.simulationSpace = ParticleSystemSimulationSpace.World;
        ana.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
        ana.startSpeed = new ParticleSystem.MinMaxCurve(1.5f, 3.8f);
        ana.startSize = new ParticleSystem.MinMaxCurve(0.03f, 0.09f);
        ana.gravityModifier = 0.9f;
        ana.maxParticles = 90;
        var salim = ps.emission;
        salim.rateOverTime = 40f;
        salim.rateOverDistance = 2f;
        var sekil = ps.shape;
        sekil.shapeType = ParticleSystemShapeType.Cone;
        sekil.angle = 38f;
        sekil.radius = 0.22f;
        sekil.rotation = new Vector3(-90f, 0f, 0f);
        var boy = ps.sizeOverLifetime;
        boy.enabled = true;
        boy.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.7f), new Keyframe(0.3f, 1f), new Keyframe(1f, 0.1f)));
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Mesh;
        r.mesh = CesmeSicramasi.Damla();
        r.enableGPUInstancing = false;
        r.sharedMaterial = damlaMalzemesi;
        r.shadowCastingMode = ShadowCastingMode.Off;
        return ps;
    }

    // Ortası boş ekran çerçevesi (köşeler -1..1 ekran konumu)
    static Mesh CerceveKur()
    {
        const float ic = 0.3f;
        var m = new Mesh { name = "HizCercevesi", hideFlags = HideFlags.HideAndDontSave };
        m.vertices = new[] { new Vector3(-1, -1), new Vector3(1, -1), new Vector3(1, 1), new Vector3(-1, 1),
            new Vector3(-ic, -ic), new Vector3(ic, -ic), new Vector3(ic, ic), new Vector3(-ic, ic) };
        m.triangles = new[] { 0, 4, 1, 1, 4, 5, 1, 5, 2, 2, 5, 6, 2, 6, 3, 3, 6, 7, 3, 7, 0, 0, 7, 4 };
        m.bounds = new Bounds(Vector3.zero, Vector3.one * 1000f);
        return m;
    }

    static Transform Bul(Transform kok, string ad)
    {
        if (kok.name == ad) return kok;
        foreach (Transform c in kok)
        {
            Transform t = Bul(c, ad);
            if (t != null) return t;
        }
        return null;
    }
}

using UnityEngine;

// Çeşmede suyun havuza düştüğü yerde küçük sıçrama damlaları (KARARLAR "Meydan çeşmesi"; Safa, Oturum 39).
// Damlalar katı küçük topaktır, saydam değildir. Leylek uzaktayken durur. Prefab'a YerlesimPrefabKurucu ekler.
public class CesmeSicramasi : MonoBehaviour
{
    // Ayarlar
    [Tooltip("Sıçrama halkaları: yarıçap, yükseklik, damla boyu (m), saniyede damla.")]
    public Vector4[] halkalar;
    public Material malzeme;
    [Tooltip("Kamera bundan uzaktaysa damla çizilmez (m).")]
    public float gorusMesafesi = 70f;

    // Durum
    static Mesh damla;
    GameObject kok;
    float sonrakiBakis;

    // Yaşam döngüsü
    void Awake()
    {
        if (halkalar == null || malzeme == null) { enabled = false; return; }
        kok = new GameObject("Sicrama");
        kok.transform.SetParent(transform, false);
        foreach (Vector4 h in halkalar) HalkaKur(h);
        kok.SetActive(false);
    }

    void Update()
    {
        if (Time.time < sonrakiBakis) return;
        sonrakiBakis = Time.time + 0.5f;
        Camera kam = Camera.main;
        bool yakin = kam != null && (kam.transform.position - transform.position).sqrMagnitude < gorusMesafesi * gorusMesafesi;
        if (kok.activeSelf != yakin) kok.SetActive(yakin);
    }

    // Kurulum
    void HalkaKur(Vector4 h)
    {
        var go = new GameObject("Halka");
        go.transform.SetParent(kok.transform, false);
        go.transform.localPosition = Vector3.up * h.y;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var ana = ps.main;
        ana.loop = true;
        ana.simulationSpace = ParticleSystemSimulationSpace.Local;
        ana.scalingMode = ParticleSystemScalingMode.Hierarchy;
        ana.startLifetime = new ParticleSystem.MinMaxCurve(0.3f, 0.5f);
        ana.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 1.1f);
        ana.startSize = new ParticleSystem.MinMaxCurve(h.z * 0.6f, h.z * 1.3f);
        ana.gravityModifier = 0.45f;
        ana.maxParticles = Mathf.CeilToInt(h.w * 0.5f) + 4;

        var salim = ps.emission;
        salim.rateOverTime = h.w;

        var sekil = ps.shape;
        sekil.enabled = true;
        sekil.shapeType = ParticleSystemShapeType.ConeVolume;
        sekil.angle = 18f;
        sekil.length = 0.01f;
        sekil.radius = h.x;
        sekil.radiusThickness = 0.12f;
        sekil.rotation = new Vector3(-90f, 0f, 0f);

        var boy = ps.sizeOverLifetime;
        boy.enabled = true;
        boy.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.6f), new Keyframe(0.3f, 1f), new Keyframe(1f, 0.2f)));

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Mesh;
        r.mesh = Damla();
        r.enableGPUInstancing = false;
        r.sharedMaterial = malzeme;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        ps.Play();
    }

    // Sekiz yüzlü damla
    static Mesh Damla()
    {
        if (damla != null) return damla;
        Vector3[] k = { Vector3.up * 0.6f, Vector3.right * 0.5f, Vector3.forward * 0.5f, Vector3.left * 0.5f, Vector3.back * 0.5f, Vector3.down * 0.5f };
        int[] u = { 0, 2, 1, 0, 3, 2, 0, 4, 3, 0, 1, 4, 5, 1, 2, 5, 2, 3, 5, 3, 4, 5, 4, 1 };
        var v = new Vector3[u.Length]; var t = new int[u.Length];
        for (int i = 0; i < u.Length; i++) { v[i] = k[u[i]]; t[i] = i; }
        damla = new Mesh { name = "Damla", hideFlags = HideFlags.HideAndDontSave, vertices = v, triangles = t };
        damla.RecalculateNormals();
        return damla;
    }
}

using UnityEngine;

// Büyük yapıların bacasından çıkan çizgi film dumanı (Safa, Oturum 38: evlerin bacasında duman yok).
// Duman yuvarlak, low poly topaklardan oluşur: ağızdan puf puf çıkar, hızla yükselir, büyüyerek rüzgâra yatar, göğün rengine
// karışıp dağılır. Topaklar eşit boyda ve aralıkla çıkarsa sütun hareket ettiği hâlde donuk görünür; onun için boyları farklıdır, çıkış dalgalanır (Oturum 42).
// Küçük buhar da (çaydanlık, kazan, makine) aynı topaklardan çıkar: yukselme verilince yavaş, dar ve hep beyazdır (Oturum 44).
// Topaklar saydam değildir; sıralama ve üst üste çizim maliyeti yoktur. Prefab'a YerlesimPrefabKurucu ekler.
public class BacaDumani : MonoBehaviour
{
    // Ayarlar
    [Tooltip("Baca ağızları: modele göre konum (x, y, z) ve ağız yarıçapı (w), metre.")]
    public Vector4[] bacalar;
    public Material malzeme;
    [Tooltip("Baca başına saniyede çıkan topak.")]
    public float siklik = 5.5f;
    [Tooltip("Topağın ömrü (sn).")]
    public Vector2 omur = new Vector2(5f, 8f);
    [Tooltip("Ağız yarıçapına göre topağın en büyük çapı.")]
    public Vector2 boyOrani = new Vector2(2.4f, 5.6f);
    [Tooltip("Rüzgârın dumanı ittiği yön ve hız (dünya, m/sn).")]
    public Vector3 ruzgar = new Vector3(3.2f, 0f, 1.5f);
    [Tooltip("Kamera bundan uzaktaysa duman hesaplanmaz (m); topak orada birkaç pikseldir.")]
    public float gorusMesafesi = 2000f;

    [Tooltip("0'dan büyükse küçük buhar: yükselme hızı (m/sn).")]
    public float yukselme;

    // Kurulum
    void Awake()
    {
        if (bacalar == null || malzeme == null) return;
        var kok = new GameObject("Dumanlar");
        kok.transform.SetParent(transform, false);
        foreach (Vector4 b in bacalar) BacaKur(kok.transform, new Vector3(b.x, b.y, b.z), b.w);
        MesafeyeGoreAcik.Kur(gameObject, kok, gorusMesafesi);
    }

    void BacaKur(Transform kok, Vector3 yer, float yaricap)
    {
        var go = new GameObject("Duman");
        go.transform.SetParent(kok, false);
        go.transform.localPosition = yer + Vector3.down * (yaricap * 0.5f);   // topak ağzın içinden çıksın
        go.transform.rotation = Quaternion.identity;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var ana = ps.main;
        ana.loop = true;
        ana.prewarm = true;
        ana.simulationSpace = ParticleSystemSimulationSpace.Local;
        ana.startLifetime = new ParticleSystem.MinMaxCurve(omur.x, omur.y);
        ana.startSpeed = 0f;
        ana.startSize = new ParticleSystem.MinMaxCurve(yaricap * boyOrani.x, yaricap * boyOrani.y);
        ana.startRotation3D = true;
        var aci = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        ana.startRotationX = aci;
        ana.startRotationY = aci;
        ana.startRotationZ = aci;
        ana.maxParticles = Mathf.CeilToInt(siklik * omur.y * 1.2f) + 4;

        var salim = ps.emission;
        // puflar: her döngüde üç kez yoğunlaşır, arada seyrelir ama kopmaz (ortalaması yaklaşık siklik)
        ana.duration = Random.Range(5.5f, 7f);
        salim.rateOverTime = new ParticleSystem.MinMaxCurve(siklik * 1.5f, new AnimationCurve(
            new Keyframe(0f, 0.4f), new Keyframe(0.12f, 1f), new Keyframe(0.28f, 0.35f), new Keyframe(0.42f, 0.95f),
            new Keyframe(0.6f, 0.4f), new Keyframe(0.78f, 1f), new Keyframe(1f, 0.4f)));

        var sekil = ps.shape;
        sekil.enabled = true;
        sekil.shapeType = ParticleSystemShapeType.Circle;
        sekil.radius = yaricap * 0.45f;
        sekil.rotation = new Vector3(-90f, 0f, 0f);

        // Yükselme yukarı çıktıkça yavaşlar; rüzgâr yukarıda etkili olur
        bool buhar = yukselme > 0f;
        float hizY = buhar ? yukselme : 2f + yaricap * 1.9f;
        var hiz = ps.velocityOverLifetime;
        hiz.enabled = true;
        hiz.space = ParticleSystemSimulationSpace.World;
        // x, y, z aynı eğri türünde olmalı; yoksa Unity hızı uygulamaz
        hiz.x = Egri(ruzgar.x, 0.1f, 1f);
        hiz.y = Egri(hizY, 1f, 0.35f);
        hiz.z = Egri(ruzgar.z, 0.1f, 1f);

        var boy = ps.sizeOverLifetime;
        boy.enabled = true;
        boy.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 0.4f), new Keyframe(0.3f, 0.68f), new Keyframe(0.75f, 1f), new Keyframe(1f, 0f)));

        // savrulma: topaklar aynı çizgide gitmez
        var savrulma = ps.noise;
        savrulma.enabled = true;
        savrulma.strength = buhar ? yukselme * 0.3f : 0.7f + yaricap * 0.5f;
        savrulma.frequency = buhar ? 1.5f : 0.16f;
        savrulma.scrollSpeed = 0.35f;
        savrulma.quality = ParticleSystemNoiseQuality.Low;

        // dağılma: yaşlandıkça göğün rengine karışır (Duman shader'ı köşe renginin saydamlığını okur)
        var renk = ps.colorOverLifetime;
        renk.enabled = true;
        var gecis = new Gradient();
        gecis.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.35f), new GradientAlphaKey(buhar ? 1f : 0.2f, 1f) });
        renk.color = gecis;

        var donme = ps.rotationOverLifetime;
        donme.enabled = true;
        donme.z = new ParticleSystem.MinMaxCurve(-0.9f, 0.9f);

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Mesh;
        r.mesh = Topak();
        r.enableGPUInstancing = false;   // Duman shader'ı parçacık örneklemesini bilmez
        r.alignment = ParticleSystemRenderSpace.World;
        r.sharedMaterial = malzeme;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;

        ps.Play();
    }

    static ParticleSystem.MinMaxCurve Egri(float deger, float bas, float son)
        => new ParticleSystem.MinMaxCurve(deger, AnimationCurve.EaseInOut(0f, bas, 1f, son));

    // Duman topağı: çapı 1 m, bir kez bölünmüş ikosahedron (80 üçgen), hafif girintili
    static Mesh topak;
    static Mesh Topak()
    {
        if (topak != null) return topak;
        float t = (1f + Mathf.Sqrt(5f)) * 0.5f;
        var kose = new System.Collections.Generic.List<Vector3>
        {
            new Vector3(-1, t, 0), new Vector3(1, t, 0), new Vector3(-1, -t, 0), new Vector3(1, -t, 0),
            new Vector3(0, -1, t), new Vector3(0, 1, t), new Vector3(0, -1, -t), new Vector3(0, 1, -t),
            new Vector3(t, 0, -1), new Vector3(t, 0, 1), new Vector3(-t, 0, -1), new Vector3(-t, 0, 1),
        };
        int[] yuz =
        {
            0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
            3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1,
        };
        for (int i = 0; i < 12; i++) kose[i] = kose[i].normalized;

        var orta = new System.Collections.Generic.Dictionary<int, int>();
        int Orta(int a, int b)
        {
            int k = Mathf.Min(a, b) * 100 + Mathf.Max(a, b);
            if (orta.TryGetValue(k, out int s)) return s;
            kose.Add((kose[a] + kose[b]).normalized);
            return orta[k] = kose.Count - 1;
        }
        var ucgen = new System.Collections.Generic.List<int>();
        for (int i = 0; i < yuz.Length; i += 3)
        {
            int a = yuz[i], b = yuz[i + 1], c = yuz[i + 2], ab = Orta(a, b), bc = Orta(b, c), ca = Orta(c, a);
            ucgen.AddRange(new[] { a, ab, ca, b, bc, ab, c, ca, bc, ab, bc, ca });
        }
        for (int i = 0; i < kose.Count; i++) kose[i] *= 0.5f * (1f - 0.1f * Mathf.Repeat(i * 0.618f, 1f));

        topak = new Mesh { name = "DumanTopagi", hideFlags = HideFlags.DontSave };
        topak.SetVertices(kose);
        topak.SetTriangles(ucgen, 0);
        topak.RecalculateNormals();
        topak.RecalculateBounds();
        return topak;
    }
}

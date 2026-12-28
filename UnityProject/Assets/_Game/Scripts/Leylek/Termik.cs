using System.Collections.Generic;
using UnityEngine;

// Termik (KARARLAR "Stamina ve termik"): dikey silindir; içinde tepeye yükselinir, itme tepedeki son metrelerde söner.
// Nesnenin konumu termiğin tabanıdır (zemine konur). Görünüş üç parçadır (Safa, Oturum 51: dolgun olsun, sınırı ve içeride olunduğu belli olsun):
// sınırı gösteren saydam duvar (Shaders/Termik.shader), içinde sarmal çizerek yükselen şeritler, Storky içerideyken çevresinde hızla yükselen ince çizgiler.
// Checkpoint değildir (Safa, Oturum 46).
public class Termik : MonoBehaviour
{
    // Ayarlar
    [Header("Ayarlar")]
    [Tooltip("Silindirin çapı (m). Sınıflar (KARARLAR): ana ada 60, keşif adası 45, büyük kayalık 30.")]
    [Range(20f, 80f)] public float cap = 60f;
    [Tooltip("Tabandan tepeye yükseklik (m); bütün termiklerde 180 (Safa, Oturum 45).")]
    public float yukseklik = 180f;
    [Tooltip("İçinde asılıyken net yükselme (m/s). Yalnızca yükseklik verir; leyleğin hızına dokunmaz.")]
    public float guc = 22.5f;
    [Tooltip("İtme tepedeki bu kadar metrede kademeli söner (m).")]
    public float sonmeMesafesi = 10f;
    [Tooltip("Kenarda gücün kalan oranı (merkezde 1). 1: kenarda da merkezle aynı güç.")]
    [Range(0f, 1f)] public float kenarOrani = 1f;

    [Header("Görünüş")]
    public bool gorunusGoster = true;
    [Tooltip("Sınırı gösteren saydam duvarın malzemesi (Materials/TermikDuvar).")]
    public Material duvarMalzemesi;
    [Tooltip("Şeritlerin rengi; alfa genel saydamlıktır.")]
    public Color cizgiRengi = new Color(1f, 1f, 1f, 0.2f);
    [Tooltip("Saniyede doğan şerit sayısı, 60 m çaplı termik için; çapın karesiyle ölçeklenir.")]
    public float cizgiSayisi = 44f;
    [Tooltip("Şeritlerin yukarı süzülme hızı (m/s).")]
    public float cizgiYukselmeHizi = 16.5f;
    [Tooltip("Eksen çevresinde dönme hızı (radyan/sn); şeritler sarmal çizer.")]
    public float cizgiDonmeHizi = 0.32f;
    [Tooltip("Şerit genişliği aralığı (m).")]
    public Vector2 cizgiKalinligi = new Vector2(0.45f, 1.1f);
    [Tooltip("Şeridin uzunluğu: parçacık ömrünün bu oranı kadar iz bırakır.")]
    [Range(0.02f, 0.4f)] public float izOrani = 0.13f;
    [Tooltip("Kamera bundan uzaktaysa şeritler hesaplanmaz (m); şerit orada bir pikselden incedir.")]
    public float gorusMesafesi = 1500f;

    // Bütün termikler (leylek buradan sorar)
    static readonly List<Termik> hepsi = new List<Termik>();
    public Vector3 Taban => transform.position;

    // Taban yamaçta ya da kuledeyse sütun aşağıya, çevredeki en alçak zemine (ya da suya) kadar iner: altı boş kalmaz
    const float enCokUzama = 60f;
    float altUzama;

    void AltiOlc()
    {
        float alt = Taban.y;
        for (int i = 0; i < 24; i++)
        {
            float a = i * Mathf.PI / 12f, r = cap * (i % 2 == 0 ? 0.5f : 0.35f);
            Vector3 p = Taban + new Vector3(Mathf.Cos(a) * r, 2f, Mathf.Sin(a) * r);
            alt = Mathf.Min(alt, Physics.Raycast(p, Vector3.down, out RaycastHit h, enCokUzama + 2f, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.point.y : 0f);
        }
        altUzama = Mathf.Clamp(Taban.y - Mathf.Max(0f, alt), 0f, enCokUzama);
    }

    // Yaşam döngüsü
    void OnEnable()
    {
        hepsi.Add(this);
    }

    void OnDisable()
    {
        hepsi.Remove(this);
    }

    void Start()
    {
        AltiOlc();
        if (!gorunusGoster) return;
        GorunusuKur();
        DuvariKur();
    }

    void Update() => IcRuzgariGuncelle();

    // İtme oranı: 0 dışarıda, 1 merkezde ve tepeden uzakta
    public float Oran(Vector3 konum)
    {
        Vector3 taban = Taban;
        float yer = konum.y - taban.y;
        if (yer < -2f - altUzama || yer > yukseklik) return 0f;
        float r = cap * 0.5f;
        float uzaklik = new Vector2(konum.x - taban.x, konum.z - taban.z).magnitude;
        if (uzaklik > r) return 0f;
        float kenar = Mathf.Lerp(1f, kenarOrani, uzaklik / r);
        float tepe = Mathf.Clamp01((yukseklik - yer) / Mathf.Max(0.01f, sonmeMesafesi));
        return kenar * tepe;
    }

    // Konumdaki en güçlü termik
    public static Termik Bul(Vector3 konum, out float oran)
    {
        Termik enIyi = null;
        oran = 0f;
        for (int i = 0; i < hepsi.Count; i++)
        {
            float o = hepsi[i].Oran(konum);
            if (o > oran) { oran = o; enIyi = hepsi[i]; }
        }
        return enIyi;
    }

    // Nokta bir termiğin silindirinde mi (yüksekliğe bakmaz; pay kenardan uzaklıktır)
    public static bool Icinde(float x, float z, float pay)
    {
        foreach (Termik t in hepsi)
        {
            float dx = x - t.Taban.x, dz = z - t.Taban.z, r = t.cap * 0.5f + pay;
            if (dx * dx + dz * dz < r * r) return true;
        }
        return false;
    }

    // Şerit yoğunluğu: çapın karesiyle büyür
    ParticleSystem seritler;

    void YogunlukUygula()
    {
        if (seritler == null) return;
        var salim = seritler.emission;
        salim.rateOverTime = cizgiSayisi * (cap * cap) / (60f * 60f);
    }

    // Yukarı hava akımı (Zelda tarzı): tabanda doğan parçacıklar sarmal çizerek tepeye süzülür ve arkalarında
    // uçları incelen, yumuşak kenarlı şeritler bırakır. Parçacığın kendisi çizilmez, yalnızca izi görünür.
    // Şeritler tabanda ve tepede silikleşir; içe ve dışa hafif salınım düz yağmur çizgisi görüntüsünü kırar.
    void GorunusuKur()
    {
        var go = new GameObject("RuzgarSeritleri");
        go.transform.SetParent(transform, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        float omur = yukseklik / Mathf.Max(0.1f, cizgiYukselmeHizi);
        float oran = (cap * cap) / (60f * 60f);
        var ana = ps.main;
        ana.loop = true;
        ana.prewarm = true;
        ana.simulationSpace = ParticleSystemSimulationSpace.Local;
        ana.startLifetime = new ParticleSystem.MinMaxCurve(omur * 0.75f, omur);
        ana.startSpeed = 0f;
        ana.startSize = new ParticleSystem.MinMaxCurve(cizgiKalinligi.x, cizgiKalinligi.y);
        ana.startColor = Color.white;
        ana.gravityModifier = 0f;
        ana.maxParticles = Mathf.CeilToInt(cizgiSayisi * oran * omur * 1.3f) + 10;

        seritler = ps;
        YogunlukUygula();

        // Taban dairesi (XZ düzlemi); şeritler eksene yakın ve kenarda karışık doğar
        var sekil = ps.shape;
        sekil.enabled = true;
        sekil.shapeType = ParticleSystemShapeType.Circle;
        sekil.radius = cap * 0.5f * 0.9f;
        sekil.radiusThickness = 1f;
        sekil.rotation = new Vector3(-90f, 0f, 0f);

        // Yukarı süzülme, eksen çevresinde dönme (sarmal) ve hafif içe-dışa salınım
        var hiz = ps.velocityOverLifetime;
        hiz.enabled = true;
        hiz.space = ParticleSystemSimulationSpace.Local;
        // x, y, z aynı eğri türünde olmalı (iki sabit); yoksa Unity hızı uygulamaz
        hiz.x = new ParticleSystem.MinMaxCurve(0f, 0f);
        hiz.y = new ParticleSystem.MinMaxCurve(cizgiYukselmeHizi * 0.85f, cizgiYukselmeHizi * 1.15f);
        hiz.z = new ParticleSystem.MinMaxCurve(0f, 0f);
        hiz.orbitalX = new ParticleSystem.MinMaxCurve(0f, 0f);
        hiz.orbitalZ = new ParticleSystem.MinMaxCurve(0f, 0f);
        hiz.orbitalY = new ParticleSystem.MinMaxCurve(cizgiDonmeHizi * 0.7f, cizgiDonmeHizi * 1.3f);
        var salinim = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.3f, 1f), new Keyframe(0.65f, -1f), new Keyframe(1f, 0.4f));
        hiz.radial = new ParticleSystem.MinMaxCurve(cap * 0.02f, salinim);

        var gurultu = ps.noise;
        gurultu.enabled = true;
        gurultu.strength = 0.6f;
        gurultu.frequency = 0.15f;
        gurultu.scrollSpeed = 0.2f;
        gurultu.quality = ParticleSystemNoiseQuality.Medium;

        // Yükseklik boyunca saydamlık: tabanda ve tepede silik
        var renk = ps.colorOverLifetime;
        renk.enabled = true;
        var g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(1f, 0.7f), new GradientAlphaKey(0f, 1f) });
        renk.color = g;

        // İz: uçları incelen şerit; kuyruğa doğru silikleşir
        var iz = ps.trails;
        iz.enabled = true;
        iz.mode = ParticleSystemTrailMode.PerParticle;
        iz.ratio = 1f;
        iz.lifetime = izOrani;
        iz.minVertexDistance = 1.2f;
        iz.worldSpace = false;
        iz.dieWithParticles = true;
        iz.textureMode = ParticleSystemTrailTextureMode.Stretch;
        iz.sizeAffectsWidth = true;
        iz.inheritParticleColor = true;
        iz.widthOverTrail = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(
            new Keyframe(0f, 0.15f), new Keyframe(0.25f, 1f), new Keyframe(0.7f, 0.8f), new Keyframe(1f, 0f)));
        var izRenk = new Gradient();
        izRenk.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0.2f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0.6f, 0.6f), new GradientAlphaKey(0f, 1f) });
        iz.colorOverTrail = izRenk;

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.None;
        r.trailMaterial = SeritMalzemesi(cizgiRengi);
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;

        ps.Play();
        MesafeyeGoreAcik.Kur(gameObject, go, gorusMesafesi);
    }

    static Material SeritMalzemesi(Color renk) => new Material(Shader.Find("Sprites/Default")) { mainTexture = SeritDokusu(), color = renk };

    // Duvar: birim silindir, çapa ve yüksekliğe göre büyütülür; çarpışması yoktur
    static Mesh silindir;

    void DuvariKur()
    {
        if (duvarMalzemesi == null) return;
        if (silindir == null) silindir = SilindirKur();
        var go = new GameObject("Duvar");
        go.transform.SetParent(transform, false);
        go.transform.localPosition = Vector3.down * altUzama;
        go.transform.localScale = new Vector3(cap * 0.5f, yukseklik + altUzama, cap * 0.5f);
        go.AddComponent<MeshFilter>().sharedMesh = silindir;
        var r = go.AddComponent<MeshRenderer>();
        r.sharedMaterial = duvarMalzemesi;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;
    }

    static Mesh SilindirKur()
    {
        const int dilim = 72;
        var yerler = new Vector3[(dilim + 1) * 2];
        var yonler = new Vector3[yerler.Length];
        var uv = new Vector2[yerler.Length];
        var ucgenler = new int[dilim * 6];
        for (int i = 0; i <= dilim; i++)
        {
            float a = i * Mathf.PI * 2f / dilim;
            var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            for (int k = 0; k < 2; k++)
            {
                yerler[i * 2 + k] = d + Vector3.up * k;
                yonler[i * 2 + k] = d;
                uv[i * 2 + k] = new Vector2((float)i / dilim, k);
            }
            if (i == dilim) break;
            int v = i * 2, u = i * 6;
            ucgenler[u] = v; ucgenler[u + 1] = v + 1; ucgenler[u + 2] = v + 2;
            ucgenler[u + 3] = v + 2; ucgenler[u + 4] = v + 1; ucgenler[u + 5] = v + 3;
        }
        return new Mesh { name = "TermikDuvar", vertices = yerler, normals = yonler, uv = uv, triangles = ucgenler };
    }

    // İçerideki rüzgâr: Storky termiğin içindeyken çevresinde ondan hızlı yükselen ince çizgiler doğar, dışarı çıkınca kesilir
    const float icYaricap = 13f, icOmur = 0.95f, icSayi = 46f;
    ParticleSystem icRuzgar;

    void IcRuzgariGuncelle()
    {
        if (!gorunusGoster) return;
        Transform storky = Canli.Storky;
        float oran = storky != null ? Oran(storky.position) : 0f;
        if (oran <= 0f && icRuzgar == null) return;
        if (icRuzgar == null) IcRuzgariKur();
        var salim = icRuzgar.emission;
        salim.rateOverTime = icSayi * oran;
        if (oran > 0f) icRuzgar.transform.position = storky.position + Vector3.down * 9f;
    }

    void IcRuzgariKur()
    {
        var go = new GameObject("IcRuzgar");
        go.transform.SetParent(transform, false);
        icRuzgar = go.AddComponent<ParticleSystem>();
        icRuzgar.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var ana = icRuzgar.main;
        ana.loop = true;
        ana.simulationSpace = ParticleSystemSimulationSpace.World;
        ana.startLifetime = new ParticleSystem.MinMaxCurve(icOmur * 0.8f, icOmur);
        ana.startSpeed = 0f;
        ana.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.11f);
        ana.startColor = new Color(1f, 0.98f, 0.9f, 1f);
        ana.maxParticles = 80;

        var sekil = icRuzgar.shape;
        sekil.enabled = true;
        sekil.shapeType = ParticleSystemShapeType.Circle;
        sekil.radius = icYaricap;
        sekil.radiusThickness = 0.85f;      // Storky'nin tam üstünden geçmez
        sekil.rotation = new Vector3(-90f, 0f, 0f);

        var hiz = icRuzgar.velocityOverLifetime;
        hiz.enabled = true;
        hiz.space = ParticleSystemSimulationSpace.World;
        hiz.x = new ParticleSystem.MinMaxCurve(0f, 0f);
        hiz.y = new ParticleSystem.MinMaxCurve(guc + 12f, guc + 24f);
        hiz.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        var renk = icRuzgar.colorOverLifetime;
        renk.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
        renk.color = g;

        var iz = icRuzgar.trails;
        iz.enabled = true;
        iz.mode = ParticleSystemTrailMode.PerParticle;
        iz.ratio = 1f;
        iz.lifetime = 0.16f;
        iz.minVertexDistance = 0.6f;
        iz.worldSpace = true;
        iz.dieWithParticles = true;
        iz.sizeAffectsWidth = true;
        iz.inheritParticleColor = true;
        iz.widthOverTrail = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.2f), new Keyframe(0.3f, 1f), new Keyframe(1f, 0f)));

        var r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.None;
        r.trailMaterial = SeritMalzemesi(new Color(1f, 1f, 1f, 0.6f));
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        icRuzgar.Play();
    }

    // Şerit dokusu: enine yumuşak kenarlı (ortası dolu, kenarları saydam) beyaz çizgi
    static Texture2D seritDokusu;
    static Texture2D SeritDokusu()
    {
        if (seritDokusu != null) return seritDokusu;
        const int boy = 32;
        seritDokusu = new Texture2D(4, boy, TextureFormat.RGBA32, false);
        seritDokusu.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < boy; y++)
        {
            float v = (y + 0.5f) / boy * 2f - 1f;
            float a = Mathf.Exp(-v * v * 3.2f) * Mathf.Clamp01((1f - Mathf.Abs(v)) * 4f);
            for (int x = 0; x < 4; x++) seritDokusu.SetPixel(x, y, new Color(1f, 1f, 1f, a));
        }
        seritDokusu.Apply();
        return seritDokusu;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.85f, 0.3f, 0.7f);
        Vector3 t = Taban;
        float r = cap * 0.5f;
        for (int i = 0; i < 4; i++)
        {
            float a = i * Mathf.PI * 0.5f;
            Vector3 d = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            Gizmos.DrawLine(t + d, t + d + Vector3.up * yukseklik);
        }
    }
}

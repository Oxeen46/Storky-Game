using System.Collections.Generic;
using UnityEngine;

// Termik prototipi (KARARLAR "Stamina ve termik"): dikey silindir; içinde yavaşça tepeye yükselinir, itme tepedeki son metrelerde söner.
// Nesnenin konumu termiğin tabanıdır (zemine konur). Görünüş: tabandan spiral çizerek yükselen, uçları incelen yarı saydam rüzgâr şeritleri.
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
    public float guc = 15f;
    [Tooltip("İtme tepedeki bu kadar metrede kademeli söner (m).")]
    public float sonmeMesafesi = 10f;
    [Tooltip("Kenarda gücün kalan oranı (merkezde 1). 1: kenarda da merkezle aynı güç.")]
    [Range(0f, 1f)] public float kenarOrani = 1f;

    // Görünüş: Zelda tarzı yukarı hava akımı; yukarı süzülen ince rüzgâr çizgileri, sınır çizgisi yok (Safa, Oturum 18)
    [Header("Görünüş")]
    public bool gorunusGoster = true;
    [Tooltip("Şeritlerin rengi; alfa genel saydamlıktır.")]
    public Color cizgiRengi = new Color(1f, 1f, 1f, 0.22f);
    [Tooltip("Saniyede doğan şerit sayısı, 60 m çaplı termik için; çapın karesiyle ölçeklenir.")]
    public float cizgiSayisi = 26f;
    [Tooltip("Şeritlerin yukarı süzülme hızı (m/s).")]
    public float cizgiYukselmeHizi = 11f;
    [Tooltip("Eksen çevresinde dönme hızı (radyan/sn); şeritler sarmal çizer.")]
    public float cizgiDonmeHizi = 0.32f;
    [Tooltip("Şerit genişliği aralığı (m).")]
    public Vector2 cizgiKalinligi = new Vector2(0.3f, 0.6f);
    [Tooltip("Şeridin uzunluğu: parçacık ömrünün bu oranı kadar iz bırakır.")]
    [Range(0.02f, 0.4f)] public float izOrani = 0.13f;
    [Tooltip("Kamera bundan uzaktaysa şeritler hesaplanmaz (m); şerit orada bir pikselden incedir.")]
    public float gorusMesafesi = 1500f;

    // Bütün termikler (leylek buradan sorar)
    static readonly List<Termik> hepsi = new List<Termik>();
    public Vector3 Taban => transform.position;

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
        if (gorunusGoster) GorunusuKur();
    }

    // İtme oranı: 0 dışarıda, 1 merkezde ve tepeden uzakta
    public float Oran(Vector3 konum)
    {
        Vector3 taban = Taban;
        float yer = konum.y - taban.y;
        if (yer < -2f || yer > yukseklik) return 0f;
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
        var mat = new Material(Shader.Find("Sprites/Default"));
        mat.mainTexture = SeritDokusu();
        mat.color = cizgiRengi;
        r.trailMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;

        ps.Play();
        MesafeyeGoreAcik.Kur(gameObject, go, gorusMesafesi);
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

using System.Collections.Generic;
using UnityEngine;

// Termik prototipi (KARARLAR "Stamina ve termik"): dikey silindir; içinde yavaşça tepeye yükselinir, itme tepedeki son metrelerde söner.
// Nesnenin konumu termiğin tabanıdır (zemine konur). Asıl görünüşü (bulut, tüy, toz) yok; deneme için ince halkalar çizer.
// Leylek termiğe girince taban noktası checkpoint olur.
public class Termik : MonoBehaviour
{
    // Ayarlar
    [Header("Ayarlar")]
    [Tooltip("Silindirin çapı (m). En küçük termik 32 m (Safa, Oturum 18).")]
    [Range(32f, 80f)] public float cap = 32f;
    [Tooltip("Tabandan tepeye yükseklik (m). Ana ada ~90, keşif adası ~50, kayalık ~40.")]
    public float yukseklik = 90f;
    [Tooltip("İçinde asılıyken net yükselme (m/s). Yalnızca yükseklik verir; leyleğin hızına dokunmaz.")]
    public float guc = 15f;
    [Tooltip("İtme tepedeki bu kadar metrede kademeli söner (m).")]
    public float sonmeMesafesi = 10f;
    [Tooltip("Kenarda gücün kalan oranı (merkezde 1). 1: kenarda da merkezle aynı güç.")]
    [Range(0f, 1f)] public float kenarOrani = 1f;

    // Görünüş: Zelda tarzı yukarı hava akımı; yukarı süzülen ince rüzgâr çizgileri, sınır çizgisi yok (Safa, Oturum 18)
    [Header("Görünüş")]
    public bool gorunusGoster = true;
    public Color cizgiRengi = new Color(1f, 1f, 1f, 0.35f);
    [Tooltip("Saniyede doğan rüzgâr çizgisi sayısı.")]
    public float cizgiSayisi = 60f;
    [Tooltip("Çizgilerin yukarı süzülme hızı (m/s).")]
    public float cizgiYukselmeHizi = 12f;
    [Tooltip("Çizgilerin termik ekseni çevresinde dönme hızı (radyan/sn); spiral için.")]
    public float cizgiDonmeHizi = 0.4f;
    [Tooltip("Çizgi kalınlığı aralığı (m) ve uzunluğunun kalınlığa oranı.")]
    public Vector2 cizgiKalinligi = new Vector2(0.05f, 0.1f);
    public float cizgiUzunlukOrani = 35f;

    // Bütün termikler (leylek buradan sorar)
    static readonly List<Termik> hepsi = new List<Termik>();
    public Vector3 Taban => transform.position;

    // Yaşam döngüsü
    void OnEnable() => hepsi.Add(this);
    void OnDisable() => hepsi.Remove(this);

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

    // Yukarı hava akımı: tabanda doğan ince beyaz çizgiler spiral çizerek tepeye süzülür, başta ve sonda silikleşir
    void GorunusuKur()
    {
        var go = new GameObject("RuzgarCizgileri");
        go.transform.SetParent(transform, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        float omur = yukseklik / Mathf.Max(0.1f, cizgiYukselmeHizi);
        var ana = ps.main;
        ana.loop = true;
        ana.prewarm = true;
        ana.simulationSpace = ParticleSystemSimulationSpace.Local;
        ana.startLifetime = omur;
        ana.startSpeed = 0f;
        ana.startSize = new ParticleSystem.MinMaxCurve(cizgiKalinligi.x, cizgiKalinligi.y);
        ana.startColor = cizgiRengi;
        ana.gravityModifier = 0f;
        ana.maxParticles = Mathf.CeilToInt(cizgiSayisi * omur * 1.3f) + 10;

        var salim = ps.emission;
        salim.rateOverTime = cizgiSayisi;

        // Taban dairesi: XZ düzleminde, çapın içinde rastgele
        var sekil = ps.shape;
        sekil.enabled = true;
        sekil.shapeType = ParticleSystemShapeType.Circle;
        sekil.radius = cap * 0.5f * 0.95f;
        sekil.radiusThickness = 1f;
        sekil.rotation = new Vector3(-90f, 0f, 0f);

        // Yukarı süzülme ve eksen çevresinde dönme (spiral)
        var hiz = ps.velocityOverLifetime;
        hiz.enabled = true;
        hiz.space = ParticleSystemSimulationSpace.Local;
        hiz.x = new ParticleSystem.MinMaxCurve(0f);
        hiz.y = new ParticleSystem.MinMaxCurve(cizgiYukselmeHizi);
        hiz.z = new ParticleSystem.MinMaxCurve(0f);
        hiz.orbitalY = new ParticleSystem.MinMaxCurve(cizgiDonmeHizi);

        // Ömür boyunca yumuşak belirip silinir
        var renk = ps.colorOverLifetime;
        renk.enabled = true;
        var g = new Gradient();
        g.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.12f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) });
        renk.color = g;

        // Çizgi: hız yönünde uzayan düz şerit
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.lengthScale = cizgiUzunlukOrani;
        r.velocityScale = 0f;
        r.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;

        ps.Play();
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

using UnityEngine;

// Görev 5'in fırtınası: kara bulutlu gök, sönük pencereler ve sokaklar, yağmur, birkaç saniyede bir şimşek.
// Şimşek çakınca her yer iki saniye gündüz gibi görünür (Aydinlik 1'e çıkar); arada karanlıktır. Silinince gecenin kendi ışığı döner.
public class Firtina : MonoBehaviour
{
    // Ayarlar
    public Material yagmurMalzemesi, simsekMalzemesi;
    [Tooltip("İki şimşek arası (sn).")]
    public Vector2 aralik = new Vector2(5f, 8f);
    [Tooltip("Şimşeğin aydınlattığı süre (sn).")]
    public float sure = 2f;

    // Durum
    public float Aydinlik { get; private set; }     // 0 karanlık, 1 şimşek
    public bool Goruluyor => Aydinlik > 0.25f;
    public int Sayi { get; private set; }
    static readonly int idGece = Shader.PropertyToID("_StorkyGece"), idRenk = Shader.PropertyToID("_Renk");
    static readonly Color karaTepe = new Color(0.020f, 0.030f, 0.060f), karaUfuk = new Color(0.060f, 0.080f, 0.130f), karaAlt = new Color(0.030f, 0.045f, 0.080f);
    static readonly Color akTepe = new Color(0.42f, 0.50f, 0.68f), akUfuk = new Color(0.70f, 0.78f, 0.92f), akAlt = new Color(0.40f, 0.48f, 0.62f);
    Atmosfer gok;
    float sayac = 3f, gecen = 100f, yazilan = -1f;
    LineRenderer simsek;
    Transform yagmur;
    Mesh yagmurOrgusu;
    AudioSource ruzgar, yagmurSesi;

    void Start()
    {
        ruzgar = SesCalar.Dongu(SesAdi.FirtinaRuzgari, transform);
        yagmurSesi = SesCalar.Dongu(SesAdi.Yagmur, transform);
        StorkySesleri.RuzgarPayi = 0.7f;     // uçuş rüzgârı fırtınaya yer açar
        gok = GunSaati.Gok;
        YagmurKur();
        SimsekKur();
        Uygula(0f);
    }

    void OnDestroy()
    {
        StorkySesleri.RuzgarPayi = 1f;
        if (yagmurOrgusu != null) Destroy(yagmurOrgusu);
        GunSaati.Yenile();
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        Camera k = Camera.main;
        if (k != null && yagmur != null) yagmur.position = k.transform.position;
        if (dt <= 0f) { SesCalar.Sustur(ruzgar); SesCalar.Sustur(yagmurSesi); return; }
        // Fırtınanın gücü yavaş dalgalarla değişir (yaklaşık 7 sn)
        SesCalar.Ayarla(ruzgar, SesAdi.FirtinaRuzgari, Mathf.Lerp(0.6f, 1f, 0.5f + 0.5f * Mathf.Sin(Time.time * 0.85f)), 1f, 0.5f);
        SesCalar.Ayarla(yagmurSesi, SesAdi.Yagmur, IcMekanGecisi.Iceride ? 0.4f : 1f, 1f, 0.3f);
        MuzikCalar.Iste(MuzikCalar.Parca.Firtina);
        gecen += dt;
        if ((sayac -= dt) <= 0f)
        {
            sayac = Random.Range(aralik.x, aralik.y) + sure;
            gecen = 0f;
            Sayi++;
            if (k != null) SimsekCiz(k.transform);
            SesCalar.Cal(SesAdi.GokGurultusu, gecikme: Random.Range(0.35f, 1.1f), yon: Random.Range(-0.6f, 0.6f));     // ışıktan sonra gelir
        }
        // İki kısa parlama, sonra ağır sönme
        float t = gecen / sure;
        float a = t > 1f ? 0f : t < 0.05f ? 1f : t < 0.10f ? 0.35f : 1f - Mathf.SmoothStep(0f, 1f, (t - 0.55f) / 0.45f);
        simsek.enabled = gecen < 0.28f;
        Uygula(a);
    }

    void Uygula(float a)
    {
        Aydinlik = a;
        if (gok == null || Mathf.Abs(a - yazilan) < 0.01f) return;
        yazilan = a;
        gok.gokTepe = Color.Lerp(karaTepe, akTepe, a);
        gok.gokUfuk = Color.Lerp(karaUfuk, akUfuk, a);
        gok.gokAlt = Color.Lerp(karaAlt, akAlt, a);
        gok.pariltiGucu = 0f;
        gok.gunes.color = Color.Lerp(new Color(0.45f, 0.55f, 0.85f), new Color(0.88f, 0.93f, 1f), a);
        gok.gunes.intensity = Mathf.Lerp(0.30f, 2.1f, a);
        RenderSettings.ambientSkyColor = Color.Lerp(new Color(0.09f, 0.12f, 0.22f), new Color(0.62f, 0.70f, 0.90f), a);
        RenderSettings.ambientEquatorColor = Color.Lerp(new Color(0.07f, 0.10f, 0.19f), new Color(0.52f, 0.60f, 0.78f), a);
        RenderSettings.ambientGroundColor = Color.Lerp(new Color(0.04f, 0.05f, 0.10f), new Color(0.28f, 0.32f, 0.42f), a);
        Shader.SetGlobalFloat(idGece, 0f);      // elektrik kesik: pencere, lamba, yıldız ve ay yok
        gok.Uygula();
    }

    // Şimşek: ufukta kırık çizgi
    void SimsekKur()
    {
        simsek = new GameObject("Simsek").AddComponent<LineRenderer>();
        simsek.transform.SetParent(transform, false);
        simsek.sharedMaterial = simsekMalzemesi;
        simsek.positionCount = 12;
        simsek.widthCurve = new AnimationCurve(new Keyframe(0f, 9f), new Keyframe(1f, 2f));
        simsek.enabled = false;
        var renk = new MaterialPropertyBlock();
        renk.SetColor(idRenk, new Color(3f, 3.2f, 4f));
        simsek.SetPropertyBlock(renk);
    }

    void SimsekCiz(Transform k)
    {
        float yon = k.eulerAngles.y + Random.Range(-38f, 38f);
        Vector3 p = k.position + Quaternion.Euler(0f, yon, 0f) * Vector3.forward * 1300f;
        for (int i = 0; i < simsek.positionCount; i++)
        {
            float t = i / (simsek.positionCount - 1f);
            simsek.SetPosition(i, new Vector3(p.x + Random.Range(-45f, 45f), Mathf.Lerp(620f, 0f, t), p.z + Random.Range(-45f, 45f)));
        }
    }

    // Yağmur: kameranın çevresinde dönen ince çizgiler; düşüşü gölgelendirici yapar
    void YagmurKur()
    {
        if (yagmurMalzemesi == null) return;
        const int adet = 1400;
        var kose = new Vector3[adet * 4];
        var uv = new Vector2[adet * 4];
        var ucgen = new int[adet * 6];
        for (int i = 0; i < adet; i++)
        {
            var c = new Vector3(Random.Range(-22f, 22f), Random.Range(-14f, 14f), Random.Range(-22f, 22f));
            for (int j = 0; j < 4; j++) { kose[i * 4 + j] = c; uv[i * 4 + j] = new Vector2(j % 2 * 2f - 1f, j / 2); }
            int n = i * 4, m = i * 6;
            ucgen[m] = n; ucgen[m + 1] = n + 2; ucgen[m + 2] = n + 1; ucgen[m + 3] = n + 1; ucgen[m + 4] = n + 2; ucgen[m + 5] = n + 3;
        }
        yagmurOrgusu = new Mesh { name = "Yagmur", vertices = kose, uv = uv, triangles = ucgen, bounds = new Bounds(Vector3.zero, Vector3.one * 60f) };
        var g = new GameObject("Yagmur", typeof(MeshFilter), typeof(MeshRenderer));
        yagmur = g.transform;
        yagmur.SetParent(transform, false);
        g.GetComponent<MeshFilter>().sharedMesh = yagmurOrgusu;
        var r = g.GetComponent<MeshRenderer>();
        r.sharedMaterial = yagmurMalzemesi;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }
}

using UnityEngine;

// Yer tutucu leylek: 1,1 m, kutulardan; kanatlar ve bacaklar kodla hareket eder.
// Kahraman model gelince bu bileşen kaldırılır. Burun açısı, yatış, dönüş eğilmesi ve kapaklanma yalnızca görünüşü döndürür;
// kök nesne yalnızca yön (yaw) taşır.
[RequireComponent(typeof(LeylekHareket))]
public class LeylekGorunus : MonoBehaviour
{
    // Renkler
    [Header("Renkler")]
    public Color beyaz = new Color(0.93f, 0.92f, 0.88f);
    public Color siyah = new Color(0.08f, 0.08f, 0.09f);
    public Color kirmizi = new Color(0.86f, 0.25f, 0.14f);
    [Tooltip("URP Lit bulunamazsa kullanılır.")]
    public Material yedekMateryal;

    // Hareket görünüşü
    [Header("Görünüş")]
    [Tooltip("Çubukla dönerken görsel eğilme (derece).")]
    public float donusEgilmesi = 20f;
    [Tooltip("Frende gövdenin dikleşmesi (derece).")]
    public float frenDiklesmesi = 50f;
    public float kanatVurusGenligi = 40f;
    public float yumusaklik = 12f;
    [Tooltip("Air Roll düze oturunca sallantının açısı (derece) ve süresi (sn).")]
    public float oturmaGenligi = 6f;
    public float oturmaSuresi = 0.35f;
    [Tooltip("Suda batarken başın kalkması (derece) ve kanat çırpınma sıklığı (vuruş/sn).")]
    public float batmaDiklesmesi = 35f;
    public float batmaCirpinmaSikligi = 5f;

    // Kanat ucu izleri (KARARLAR: ~16 m/s üstünde ince iz çizgileri)
    [Header("Kanat ucu izleri")]
    public float izHizi = 16f;
    public float izSuresi = 0.35f;
    public float izGenisligi = 0.035f;
    public Color izRengi = new Color(1f, 1f, 1f, 0.55f);

    // Parçalar
    LeylekHareket hareket;
    Transform model, kanatSol, kanatSag, bacaklar, boyun;
    TrailRenderer izSol, izSag;
    float gorselPitch, gorselRoll, kanatYana, kanatYukari, kanatIleri, bacakAci, takla;

    // Yaşam döngüsü
    void Awake()
    {
        hareket = GetComponent<LeylekHareket>();
        Kur();
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        float k = 1f - Mathf.Exp(-yumusaklik * dt);
        var durum = hareket.AnlikDurum;
        bool ucuyor = durum == LeylekHareket.Durum.Ucus || durum == LeylekHareket.Durum.Kalkis;
        bool batiyor = durum == LeylekHareket.Durum.Kapaklanma && hareket.SudaBatiyor;

        // Gövde açıları
        float hedefPitch = 0f, hedefRoll = 0f;
        if (ucuyor)
        {
            hedefPitch = hareket.Pitch + (hareket.Frenliyor ? frenDiklesmesi : 0f);
            hedefRoll = hareket.Yatis + hareket.CubukDonus * donusEgilmesi;
        }
        else if (batiyor)
        {
            // çırpınarak batma: baş yukarıda, gövde iki yana sallanır
            hedefPitch = batmaDiklesmesi;
            hedefRoll = 12f * Mathf.Sin(Time.time * 14f);
        }
        gorselPitch = Mathf.Lerp(gorselPitch, hedefPitch, k);
        gorselRoll = Mathf.Lerp(gorselRoll, hedefRoll, k);

        if (durum == LeylekHareket.Durum.Kapaklanma && !batiyor) takla += 540f * dt * Mathf.Clamp01(1.2f - hareket.KapaklanmaSuresiGecen);
        else takla = Mathf.Lerp(takla, 0f, k);

        // Düze oturma: kısa, sönümlü bir sallantı ("tık" diye yerine oturur)
        float oturmaT = Time.time - hareket.DuzeOturmaZamani;
        float oturma = oturmaT < oturmaSuresi ? oturmaGenligi * Mathf.Sin(oturmaT / oturmaSuresi * Mathf.PI * 3f) * (1f - oturmaT / oturmaSuresi) : 0f;
        model.localRotation = Quaternion.Euler(-gorselPitch + takla, 0f, -gorselRoll + oturma);

        // Kanat ucu izleri: hız eşiğinin üstünde
        bool izAcik = ucuyor && hareket.Hiz > izHizi;
        izSol.emitting = izAcik;
        izSag.emitting = izAcik;

        // Kanatlar: kapalı (yerde), açık (süzülme), vuruş, fren
        float yana = 85f, yukari = 0f, ileri = 0f;
        if (ucuyor)
        {
            yana = 0f;
            yukari = 6f;
            float faz = -1f;
            if (durum == LeylekHareket.Durum.Kalkis) faz = (hareket.KalkisIlerleme * 3f) % 1f;
            else if (hareket.KanatVurusIlerleme >= 0f) faz = hareket.KanatVurusIlerleme;
            if (faz >= 0f) yukari = kanatVurusGenligi * Mathf.Cos(faz * Mathf.PI * 2f);
            if (hareket.Frenliyor) { ileri = 30f; yukari = 25f; }
        }
        else if (durum == LeylekHareket.Durum.Havada)
        {
            yana = 60f;
            yukari = 10f;
        }
        else if (batiyor)
        {
            yana = 10f;
            yukari = 20f + 45f * Mathf.Sin(Time.time * Mathf.PI * 2f * batmaCirpinmaSikligi);
        }
        kanatYana = Mathf.Lerp(kanatYana, yana, k);
        kanatYukari = VurusSuruyor(durum) || batiyor ? yukari : Mathf.Lerp(kanatYukari, yukari, k);
        kanatIleri = Mathf.Lerp(kanatIleri, ileri, k);
        kanatSag.localRotation = Quaternion.Euler(0f, kanatYana - kanatIleri, kanatYukari);
        kanatSol.localRotation = Quaternion.Euler(0f, -kanatYana + kanatIleri, -kanatYukari);

        // Bacaklar: uçarken geriye uzanır, frende aşağı
        float hedefBacak = ucuyor && !hareket.Frenliyor ? 75f : 0f;
        bacakAci = Mathf.Lerp(bacakAci, hedefBacak, k * 0.5f);
        bacaklar.localRotation = Quaternion.Euler(bacakAci, 0f, 0f);

        // Boyun: uçarken öne uzanır
        boyun.localRotation = Quaternion.Euler(ucuyor ? 55f : 12f, 0f, 0f);
    }

    // Vuruş sırasında kanat açısı yumuşatılmaz (vuruş keskin görünsün)
    bool VurusSuruyor(LeylekHareket.Durum durum)
    {
        return durum == LeylekHareket.Durum.Kalkis || hareket.KanatVurusIlerleme >= 0f;
    }

    // Model kurulumu (ölçüler metre; model +Z'ye bakar)
    void Kur()
    {
        Material mBeyaz = Materyal(beyaz), mSiyah = Materyal(siyah), mKirmizi = Materyal(kirmizi);

        model = Bos("Model", transform, new Vector3(0f, hareket.merkezYuksekligi, 0f));

        Kutu("Govde", model, new Vector3(0f, 0.15f, 0f), new Vector3(0.28f, 0.28f, 0.6f), mBeyaz);
        Kutu("Kuyruk", model, new Vector3(0f, 0.17f, -0.36f), new Vector3(0.22f, 0.05f, 0.18f), mSiyah);

        boyun = Bos("Boyun", model, new Vector3(0f, 0.22f, 0.24f));
        Kutu("BoyunKutu", boyun, new Vector3(0f, 0.16f, 0f), new Vector3(0.08f, 0.34f, 0.08f), mBeyaz);
        Transform bas = Bos("Bas", boyun, new Vector3(0f, 0.34f, 0.02f));
        bas.localRotation = Quaternion.Euler(-12f, 0f, 0f);
        Kutu("BasKutu", bas, Vector3.zero, new Vector3(0.1f, 0.1f, 0.15f), mBeyaz);
        Kutu("Gaga", bas, new Vector3(0f, -0.01f, 0.18f), new Vector3(0.035f, 0.035f, 0.24f), mKirmizi);

        bacaklar = Bos("Bacaklar", model, new Vector3(0f, 0.03f, 0.02f));
        Kutu("BacakSol", bacaklar, new Vector3(-0.06f, -0.29f, 0f), new Vector3(0.035f, 0.58f, 0.035f), mKirmizi);
        Kutu("BacakSag", bacaklar, new Vector3(0.06f, -0.29f, 0f), new Vector3(0.035f, 0.58f, 0.035f), mKirmizi);

        kanatSag = Bos("KanatSag", model, new Vector3(0.14f, 0.24f, 0.08f));
        Kutu("Ust", kanatSag, new Vector3(0.45f, 0f, 0.03f), new Vector3(0.9f, 0.03f, 0.17f), mBeyaz);
        Kutu("Ucluk", kanatSag, new Vector3(0.47f, -0.002f, -0.12f), new Vector3(0.94f, 0.028f, 0.16f), mSiyah);

        kanatSol = Bos("KanatSol", model, new Vector3(-0.14f, 0.24f, 0.08f));
        Kutu("Ust", kanatSol, new Vector3(-0.45f, 0f, 0.03f), new Vector3(0.9f, 0.03f, 0.17f), mBeyaz);
        Kutu("Ucluk", kanatSol, new Vector3(-0.47f, -0.002f, -0.12f), new Vector3(0.94f, 0.028f, 0.16f), mSiyah);

        izSag = Iz(kanatSag, new Vector3(0.9f, 0f, -0.05f));
        izSol = Iz(kanatSol, new Vector3(-0.9f, 0f, -0.05f));

        // Su ölçümü: gövde, boyun, baş ve bacaklar (kanatlar vuruşta aşağı indiği için hariç)
        var parcalar = new System.Collections.Generic.List<Renderer>();
        foreach (var r in model.GetComponentsInChildren<MeshRenderer>())
            if (!r.transform.IsChildOf(kanatSag) && !r.transform.IsChildOf(kanatSol)) parcalar.Add(r);
        hareket.suKaplamasi = parcalar.ToArray();
    }

    TrailRenderer Iz(Transform ebeveyn, Vector3 konum)
    {
        Transform t = Bos("Iz", ebeveyn, konum);
        var iz = t.gameObject.AddComponent<TrailRenderer>();
        iz.time = izSuresi;
        iz.widthMultiplier = izGenisligi;
        iz.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
        iz.minVertexDistance = 0.2f;
        iz.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        iz.receiveShadows = false;
        var renk = new Gradient();
        renk.SetKeys(
            new[] { new GradientColorKey(izRengi, 0f), new GradientColorKey(izRengi, 1f) },
            new[] { new GradientAlphaKey(izRengi.a, 0f), new GradientAlphaKey(0f, 1f) });
        iz.colorGradient = renk;
        Shader s = Shader.Find("Sprites/Default");
        if (s != null) iz.sharedMaterial = new Material(s);
        iz.emitting = false;
        return iz;
    }

    static Transform Bos(string ad, Transform ebeveyn, Vector3 konum)
    {
        var t = new GameObject(ad).transform;
        t.SetParent(ebeveyn, false);
        t.localPosition = konum;
        return t;
    }

    static void Kutu(string ad, Transform ebeveyn, Vector3 konum, Vector3 olcu, Material m)
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = ad;
        DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(ebeveyn, false);
        g.transform.localPosition = konum;
        g.transform.localScale = olcu;
        g.GetComponent<MeshRenderer>().sharedMaterial = m;
    }

    Material Materyal(Color renk)
    {
        Shader s = Shader.Find("Universal Render Pipeline/Lit");
        Material m = s != null ? new Material(s) : new Material(yedekMateryal);
        m.SetColor("_BaseColor", renk);
        m.SetFloat("_Smoothness", 0.1f);
        return m;
    }
}

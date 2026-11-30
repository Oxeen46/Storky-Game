using UnityEngine;
using UnityEngine.Rendering;

// Sahnenin gök rengi, sis ve harita kenarı sisi ayarları.
// Değerleri bütün Storky shader'larına global olarak verir; editörde de anında görünür.
[ExecuteAlways]
public class Atmosfer : MonoBehaviour
{
    // Gök renkleri
    [Header("Gök")]
    public Color gokTepe = new Color(0.20f, 0.50f, 0.95f);
    public Color gokUfuk = new Color(0.66f, 0.84f, 0.98f);
    public Color gokAlt = new Color(0.60f, 0.80f, 0.96f);
    public Color gunesPariltisi = new Color(0.60f, 0.40f, 0.18f);
    [Range(0f, 2f)] public float pariltiGucu = 0.8f;
    public Light gunes;

    // Mesafe ve yükseklik sisi
    [Header("Sis")]
    [Tooltip("Metre başına yoğunluk. Büyüdükçe adalar daha yakında göğe karışır.")]
    public float sisYogunlugu = 0.00022f;
    [Tooltip("Yükseldikçe sisin incelme hızı (1/m).")]
    public float yukseklikAzalmasi = 0.006f;
    public float sisTabanYuksekligi = 0f;
    [Tooltip("Bu mesafeye kadar hiç sis yok (m).")]
    public float sisBaslangici = 150f;
    [Range(0f, 1f)] public float enFazlaSis = 1f;
    [Tooltip("Uzak sis rengi ne kadar ufuk rengine çekilsin (0 = tam ufuk).")]
    [Range(0f, 1f)] public float sisUfukKarisimi = 0f;

    // Harita kenarı sisi
    [Header("Harita kenarı")]
    [Tooltip("Adaları çevreleyen dikdörtgen + 1 km (KARARLAR, Dünya sınırı): x en küçük x, y en küçük z, z en büyük x, w en büyük z (m).")]
    public Vector4 sinir = new Vector4(-4600f, -2340f, 4550f, 2300f);
    [Tooltip("Sınırın dışında sisin tam yoğunluğa ulaştığı mesafe (m).")]
    public float kenarGenisligi = 700f;
    [Range(0f, 1f)] public float kenarYogunlugu = 1f;

    // Shader değişken adları
    static readonly int idGokTepe = Shader.PropertyToID("_StorkyGokTepe");
    static readonly int idGokUfuk = Shader.PropertyToID("_StorkyGokUfuk");
    static readonly int idGokAlt = Shader.PropertyToID("_StorkyGokAlt");
    static readonly int idParilti = Shader.PropertyToID("_StorkyGunesParilti");
    static readonly int idGunesYonu = Shader.PropertyToID("_StorkyGunesYonu");
    static readonly int idSis = Shader.PropertyToID("_StorkySis");
    static readonly int idSis2 = Shader.PropertyToID("_StorkySis2");
    static readonly int idSinir = Shader.PropertyToID("_StorkySinir");
    static readonly int idSinir2 = Shader.PropertyToID("_StorkySinir2");

    // Yaşam döngüsü
    void OnEnable() => Uygula();
    void OnValidate() => Uygula();
    void Update() => Uygula();

    // Değerleri shader'lara gönderir
    public void Uygula()
    {
        Shader.SetGlobalVector(idGokTepe, gokTepe.linear);
        Shader.SetGlobalVector(idGokUfuk, gokUfuk.linear);
        Shader.SetGlobalVector(idGokAlt, gokAlt.linear);
        Shader.SetGlobalVector(idParilti, gunesPariltisi.linear);

        Vector3 gunesYonu = gunes != null ? -gunes.transform.forward : new Vector3(0.5f, 0.6f, 0.5f).normalized;
        Shader.SetGlobalVector(idGunesYonu, new Vector4(gunesYonu.x, gunesYonu.y, gunesYonu.z, pariltiGucu));

        Shader.SetGlobalVector(idSis, new Vector4(sisYogunlugu, yukseklikAzalmasi, sisTabanYuksekligi, sisBaslangici));
        Shader.SetGlobalVector(idSis2, new Vector4(enFazlaSis, sisUfukKarisimi, 0f, 0f));
        Shader.SetGlobalVector(idSinir, sinir);
        Shader.SetGlobalVector(idSinir2, new Vector4(kenarGenisligi, kenarYogunlugu, 0f, 0f));
    }

#if UNITY_EDITOR
    // Ortam ışığını gök renginden kurar (yalnızca editörde, değer değişince)
    [ContextMenu("Ortam ışığını gökten al")]
    void OrtamIsiginiGuncelle()
    {
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = Color.Lerp(gokTepe, gokUfuk, 0.45f);
        RenderSettings.ambientEquatorColor = gokUfuk;
        RenderSettings.ambientGroundColor = Color.Lerp(gokAlt, new Color(0.45f, 0.42f, 0.36f), 0.5f);
        RenderSettings.fog = false;
        DynamicGI.UpdateEnvironment();
    }
#endif
}

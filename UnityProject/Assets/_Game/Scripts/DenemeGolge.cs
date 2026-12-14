using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// DENEME (Oturum 28): leylek bu alanın üstündeyken yalnızca Yüksek'in gölgesini keskinleştirir; alandan çıkınca geri alır.
public class DenemeGolge : MonoBehaviour
{
    // Ayarlar
    public Vector2 yariBoy = new Vector2(150f, 150f);
    public int cozunurluk = 4096;
    public float mesafe = 260f;
    public Vector3 bolunme = new Vector3(0.07f, 0.20f, 0.48f);

    // Durum
    UniversalRenderPipelineAsset ayar;
    int eskiCozunurluk;
    float eskiMesafe;
    Vector3 eskiBolunme;
    Transform leylek;

    void Start()
    {
        var h = FindAnyObjectByType<LeylekHareket>();
        if (h != null) leylek = h.transform;
    }

    void Update()
    {
        if (leylek == null) return;
        Vector3 f = leylek.position - transform.position;
        bool icinde = Mathf.Abs(f.x) < yariBoy.x && Mathf.Abs(f.z) < yariBoy.y;
        var simdiki = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if (ayar != null && (!icinde || simdiki != ayar)) GeriAl();
        if (ayar == null && icinde && simdiki != null && simdiki.shadowCascadeCount == 4) Uygula(simdiki);
    }

    void OnDisable() => GeriAl();

    // Uygulama ve geri alma
    void Uygula(UniversalRenderPipelineAsset a)
    {
        ayar = a;
        eskiCozunurluk = a.mainLightShadowmapResolution;
        eskiMesafe = a.shadowDistance;
        eskiBolunme = a.cascade4Split;
        a.mainLightShadowmapResolution = cozunurluk;
        a.shadowDistance = mesafe;
        a.cascade4Split = bolunme;
    }

    void GeriAl()
    {
        if (ayar == null) return;
        ayar.mainLightShadowmapResolution = eskiCozunurluk;
        ayar.shadowDistance = eskiMesafe;
        ayar.cascade4Split = eskiBolunme;
        ayar = null;
    }
}

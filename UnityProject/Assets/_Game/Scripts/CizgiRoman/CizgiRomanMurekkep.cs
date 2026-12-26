using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.RenderGraphModule.Util;
using UnityEngine.Rendering.Universal;

// Çizgi roman görünüşü: kamera görüntüsüne siyah kontur, renk kademesi ve gölgede nokta desen ekler.
// Hem hazır panellerin çekiminde hem de son panelde oyunun canlı görüntüsünde aynı materyal kullanılır;
// son panel oyuna dönüşürken guc 1'den 0'a iner. Kapalıyken hiçbir maliyeti yoktur.
public class CizgiRomanMurekkep : ScriptableRenderPass
{
    static readonly int idGuc = Shader.PropertyToID("_Guc");

    readonly Material materyal;
    readonly Camera kamera;
    bool acik;

    public CizgiRomanMurekkep(Material materyal, Camera kamera)
    {
        this.materyal = new Material(materyal);
        this.kamera = kamera;
        renderPassEvent = RenderPassEvent.AfterRenderingPostProcessing;
        requiresIntermediateTexture = true;
        ConfigureInput(ScriptableRenderPassInput.Depth);
    }

    public void Ac(float guc)
    {
        materyal.SetFloat(idGuc, guc);
        if (acik) return;
        acik = true;
        RenderPipelineManager.beginCameraRendering += Ekle;
    }

    public void Kapat()
    {
        if (!acik) return;
        acik = false;
        RenderPipelineManager.beginCameraRendering -= Ekle;
    }

    void Ekle(ScriptableRenderContext baglam, Camera cizen)
    {
        if (cizen == kamera) cizen.GetUniversalAdditionalCameraData().scriptableRenderer.EnqueuePass(this);
    }

    public override void RecordRenderGraph(RenderGraph cizelge, ContextContainer kare)
    {
        var kaynaklar = kare.Get<UniversalResourceData>();
        if (kaynaklar.isActiveTargetBackBuffer) return;
        TextureDesc tanim = cizelge.GetTextureDesc(kaynaklar.activeColorTexture);
        tanim.name = "_StorkyMurekkep";
        tanim.clearBuffer = false;
        TextureHandle hedef = cizelge.CreateTexture(tanim);
        cizelge.AddBlitPass(new RenderGraphUtils.BlitMaterialParameters(kaynaklar.activeColorTexture, hedef, materyal, 0), "Storky murekkep");
        kaynaklar.cameraColor = hedef;
    }
}

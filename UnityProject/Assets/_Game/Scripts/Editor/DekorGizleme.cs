using UnityEngine;

namespace Storky.Editor
{
    // Küçük dekorun uzakta gizlenmesi (MODEL_STANDARDI bölüm 5): prefab köküne LOD Group kurar.
    // Gizlenme mesafesi eşyanın boyuna göredir: eşya ekranda ~8 piksele inince (1080p) kaybolur, en çok 300 m (Oturum 41).
    // Son metrelerde noktalanarak silinir (LOD_FADE_CROSSFADE), birden kaybolmaz.
    // Ev, ağaç ve araziye uygulanmaz. Tarla bloğu gizlenmez; uzakta sade kütlesine geçer.
    public static class DekorGizleme
    {
        // Ayarlar
        const float metreBasinaMesafe = 120f;
        const float enYakin = 80f, enUzak = 300f;
        const float gecisPayi = 0.12f;    // mesafenin son bu kadarında silinir
        const float gorusAcisi = 60f;     // oyun kamerasının taban görüş açısı

        public static float Mesafe(float boy) => Mathf.Clamp(boy * metreBasinaMesafe, enYakin, enUzak);

        // sade verilirse mesafeden sonra gizlenmez, o çizilir (hiç kaybolmaz)
        public static void Kur(GameObject kok, float mesafe, MeshRenderer sade = null)
        {
            var grup = kok.GetComponent<LODGroup>();
            if (grup == null) grup = kok.AddComponent<LODGroup>();
            grup.fadeMode = LODFadeMode.CrossFade;
            grup.animateCrossFading = false;
            Renderer[] gorunenler = System.Array.FindAll(kok.GetComponentsInChildren<MeshRenderer>(true), r => r != sade);
            grup.SetLODs(new[] { new LOD(0.5f, gorunenler) });
            grup.RecalculateBounds();

            // Nesnenin ekrandaki oranı bu mesafede eşiğin altına iner
            Vector3 o = kok.transform.lossyScale;
            float boy = grup.size * Mathf.Max(Mathf.Abs(o.x), Mathf.Abs(o.y), Mathf.Abs(o.z));
            float oran = boy / (2f * mesafe * Mathf.Tan(gorusAcisi * 0.5f * Mathf.Deg2Rad));
            var yakin = new LOD(Mathf.Clamp(oran, 0.0001f, 0.99f), gorunenler) { fadeTransitionWidth = gecisPayi };
            grup.SetLODs(sade == null ? new[] { yakin } : new[] { yakin, new LOD(0.0005f, new Renderer[] { sade }) });
        }
    }
}

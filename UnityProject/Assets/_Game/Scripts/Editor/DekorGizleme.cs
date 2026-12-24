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
        public const float hicGizlenmez = 0.0005f;   // son kademenin ekran oranı

        public static float Mesafe(float boy) => Mathf.Clamp(boy * metreBasinaMesafe, enYakin, enUzak);

        // sade verilirse mesafeden sonra o çizilir; gizleme verilirse o da oradan sonra gizlenir (0: hiç kaybolmaz)
        public static void Kur(GameObject kok, float mesafe, MeshRenderer sade = null, float gizleme = 0f)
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
            float Oran(float m) => Mathf.Clamp(boy / (2f * m * Mathf.Tan(gorusAcisi * 0.5f * Mathf.Deg2Rad)), 0.001f, 0.99f);
            // Unity geçiş payını mesafeden değil, kademenin ekran oranı aralığından hesaplar (ilk kademe 1'den başlar).
            // Doğrudan 0,12 yazılırsa küçük eşya daha 3 m'de noktalanmaya başlar; pay mesafeye çevrilir.
            float Pay(float ust, float alt) => Mathf.Clamp01((alt / (1f - gecisPayi) - alt) / Mathf.Max(ust - alt, 0.0001f));
            float ilk = Oran(mesafe);
            var yakin = new LOD(ilk, gorunenler) { fadeTransitionWidth = Pay(1f, ilk) };
            if (sade == null) { grup.SetLODs(new[] { yakin }); return; }
            float son = gizleme > 0f ? Oran(gizleme) : hicGizlenmez;
            var uzak = new LOD(son, new Renderer[] { sade }) { fadeTransitionWidth = Pay(ilk, son) };
            grup.SetLODs(new[] { yakin, uzak });
        }
    }
}

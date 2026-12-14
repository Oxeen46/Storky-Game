using UnityEngine;

namespace Storky.Editor
{
    // Küçük dekorun uzakta gizlenmesi (MODEL_STANDARDI bölüm 14): prefab köküne tek kademeli LOD Group kurar.
    // Mesafe Yüksek kademe içindir (300 m); Orta (200 m) ve Düşük (120 m) QualitySettings'teki lodBias'tan gelir.
    // Dünya dizilirken küçük dekor prefab'larına uygulanır; ev, ağaç ve araziye uygulanmaz.
    // Bu modellerde Mesh LOD kapalı olmalıdır (ikisi birlikte kullanılmaz, MODEL_STANDARDI bölüm 5).
    public static class DekorGizleme
    {
        // Ayarlar
        public const float Mesafe = 300f;
        const float gorusAcisi = 60f; // oyun kamerasının taban görüş açısı

        public static void Kur(GameObject kok, float mesafe = Mesafe)
        {
            var grup = kok.GetComponent<LODGroup>();
            if (grup == null) grup = kok.AddComponent<LODGroup>();
            var gorunenler = kok.GetComponentsInChildren<MeshRenderer>(true);
            grup.SetLODs(new[] { new LOD(0.5f, gorunenler) });
            grup.RecalculateBounds();

            // Nesnenin ekrandaki oranı bu mesafede eşiğin altına iner
            Vector3 o = kok.transform.lossyScale;
            float boy = grup.size * Mathf.Max(Mathf.Abs(o.x), Mathf.Abs(o.y), Mathf.Abs(o.z));
            float oran = boy / (2f * mesafe * Mathf.Tan(gorusAcisi * 0.5f * Mathf.Deg2Rad));
            grup.SetLODs(new[] { new LOD(Mathf.Clamp(oran, 0.0001f, 0.99f), gorunenler) });
        }
    }
}

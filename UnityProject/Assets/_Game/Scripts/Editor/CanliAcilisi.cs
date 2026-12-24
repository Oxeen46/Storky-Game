using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Storky.Editor
{
    // Editörde (Play dışında) kalabalığı parça parça açar. Play'den çıkınca ya da sahne açılınca 835 canlı aynı karede
    // ekran kartına yüklenince konsola "Ran out of Graphics Ring Buffer space" uyarısı düşüyordu (Oturum 45).
    // forceRenderingOff sahneye kaydedilmez; sahne değişmiş sayılmaz.
    [InitializeOnLoad]
    static class CanliAcilisi
    {
        // Ayarlar
        const int adimda = 25;

        // Durum
        static readonly Queue<Renderer> bekleyen = new Queue<Renderer>();

        static CanliAcilisi() => Canli.EditordeYuklendi += Gizle;

        // Sahne yüklenirken, ilk çizimden önce çağrılır
        static void Gizle(Canli c)
        {
            if (!c.gameObject.scene.IsValid()) return;      // prefab dosyası
            foreach (Renderer r in c.GetComponentsInChildren<Renderer>())
            {
                if (r.forceRenderingOff) continue;
                r.forceRenderingOff = true;
                bekleyen.Enqueue(r);
            }
            EditorApplication.update -= Ac;
            EditorApplication.update += Ac;
        }

        // Her adımda birkaç kişi açılır; bitince kendini kapatır
        static void Ac()
        {
            for (int i = 0; i < adimda && bekleyen.Count > 0; i++)
            {
                Renderer r = bekleyen.Dequeue();
                if (r != null) r.forceRenderingOff = false;
            }
            SceneView.RepaintAll();
            if (bekleyen.Count == 0) EditorApplication.update -= Ac;
        }
    }
}

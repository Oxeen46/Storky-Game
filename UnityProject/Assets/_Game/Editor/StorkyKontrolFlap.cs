using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Storky.EditorTools
{
    // Kontrol turu: Flap klibindeki OnFlapForce olay zamanını doğrular
    public static class StorkyKontrolFlap
    {
        [MenuItem("Storky/Dalga 03/Kontrol: Flap olay zamanı")]
        public static void Run()
        {
            var clip = AssetDatabase.LoadAllAssetsAtPath("Assets/_Game/Art/Stork/v2/Storky_v2.fbx").OfType<AnimationClip>().FirstOrDefault(c => c.name == "Flap");
            if (clip == null) { Debug.LogWarning("[Kontrol] Flap klibi yok"); return; }
            foreach (var e in AnimationUtility.GetAnimationEvents(clip))
                Debug.Log($"[Kontrol] Flap süre {clip.length:F4} sn, fps {clip.frameRate}, olay {e.functionName} @ {e.time:F4} sn");
        }
    }
}

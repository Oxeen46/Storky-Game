using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Storky.EditorTools
{
    /// <summary>
    /// Storky_v2.fbx ve paleti için içe aktarma kuralları (Teknik tasarım bölüm 10).
    /// Yalnızca Art/Stork/v2 altındaki iki dosyaya dokunur. Tekrar çalıştırılabilir.
    /// </summary>
    public sealed class StorkyFbxPostprocessor : AssetPostprocessor
    {
        // Yollar
        public const string FbxPath = "Assets/_Game/Art/Stork/v2/Storky_v2.fbx";
        public const string PalettePath = "Assets/_Game/Art/Stork/v2/Storky_v2_Palette.png";

        // Kurallar: sayılar belgeden
        private const float ScaleFactor = 0.864f;
        private const string RootBoneName = "Root";
        private const string ClipPrefix = "Storky_Rig|";
        private const string FlapEventFunction = "OnFlapForce";
        private const float FlapEventSeconds = 0.3333f;
        private const float ClipFrameRate = 30f; // Blender sahnesi 30 fps varsayımı

        // Döngü klipleri (Loop Time + Loop Pose açık)
        private static readonly HashSet<string> LoopClips = new HashSet<string>
        {
            "Idle", "Walk", "Run", "Jump_Air", "Jump_Fall", "Glide", "Glide_PitchUp", "Glide_PitchDown",
            "Lean_Left", "Lean_Right", "Flap", "Thrust", "Brake", "Parachute", "Talk", "Idle_Variant"
        };

        // Varsayılan klip adları (FBX'te beklenen; yalnızca Animator kurucu ve belge için)
        public static readonly string[] ExpectedClips =
        {
            "Idle", "Walk", "Run", "Jump_Start", "Jump_Air", "Jump_Fall", "Land_Soft", "Land", "Takeoff",
            "WingOpen", "Glide", "Glide_PitchUp", "Glide_PitchDown", "Lean_Left", "Lean_Right", "Flap",
            "Thrust", "Brake", "Parachute", "Crash", "WaterSkim", "Interact", "Talk", "Idle_Variant"
        };

        // AssetPostprocessor kancaları
        private void OnPreprocessModel()
        {
            if (!IsSame(assetPath, FbxPath)) return;
            ConfigureModel((ModelImporter)assetImporter);
        }

        private void OnPreprocessTexture()
        {
            if (!IsSame(assetPath, PalettePath)) return;
            ConfigurePalette((TextureImporter)assetImporter);
        }

        // Ayar uygulama
        /// <summary>Rig, ölçek ve klip ayarlarını uygular; tekrar çağrılabilir.</summary>
        public static void ConfigureModel(ModelImporter importer)
        {
            // Ölçek
            importer.useFileScale = false;
            importer.globalScale = ScaleFactor;

            // Rig
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.motionNodeName = RootBoneName;
            importer.importAnimation = true;

            // Klipler: varsayılan listeden (kare aralıkları korunur) üret
            ModelImporterClipAnimation[] defaults = importer.defaultClipAnimations;
            if (defaults == null || defaults.Length == 0)
            {
                // İlk içe aktarmada liste boş olabilir; menüdeki ikinci geçiş bunu düzeltir
                return;
            }

            var clips = new ModelImporterClipAnimation[defaults.Length];
            for (int i = 0; i < defaults.Length; i++)
            {
                ModelImporterClipAnimation clip = defaults[i];
                clip.name = StripPrefix(clip.name);

                bool loop = LoopClips.Contains(clip.name);
                clip.loopTime = loop;
                clip.loopPose = loop;

                // Kök hareketi pozda sabit: root motion yok
                clip.lockRootRotation = true;
                clip.lockRootHeightY = true;
                clip.lockRootPositionXZ = true;
                clip.keepOriginalOrientation = true;
                clip.keepOriginalPositionY = true;
                clip.keepOriginalPositionXZ = true;

                clip.events = clip.name == "Flap" ? new[] { MakeFlapEvent(clip) } : new AnimationEvent[0];
                clips[i] = clip;
            }

            importer.clipAnimations = clips;
        }

        /// <summary>Palet dokusu: Point, sıkıştırma yok, mipmap kapalı.</summary>
        public static void ConfigurePalette(TextureImporter importer)
        {
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.npotScale = TextureImporterNPOTScale.None;
        }

        // Yardımcılar
        private static AnimationEvent MakeFlapEvent(ModelImporterClipAnimation clip)
        {
            // Model içe aktarıcıdaki klip olay zamanı normalleştirilmiştir (0..1)
            float duration = Mathf.Max(0.001f, (clip.lastFrame - clip.firstFrame) / ClipFrameRate);
            return new AnimationEvent
            {
                functionName = FlapEventFunction,
                time = Mathf.Clamp01(FlapEventSeconds / duration)
            };
        }

        private static string StripPrefix(string name)
        {
            return name.StartsWith(ClipPrefix, StringComparison.Ordinal) ? name.Substring(ClipPrefix.Length) : name;
        }

        private static bool IsSame(string a, string b)
        {
            return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        // Menü
        [MenuItem("Storky/Dalga 03/FBX ve palet ayarlarını uygula")]
        public static void ApplyAndReimport()
        {
            var palette = AssetImporter.GetAtPath(PalettePath) as TextureImporter;
            if (palette != null)
            {
                ConfigurePalette(palette);
                palette.SaveAndReimport();
                Debug.Log("[Storky] Palet ayarları uygulandı: " + PalettePath);
            }
            else
            {
                Debug.LogWarning("[Storky] Palet bulunamadı: " + PalettePath);
            }

            var model = AssetImporter.GetAtPath(FbxPath) as ModelImporter;
            if (model == null)
            {
                Debug.LogWarning("[Storky] FBX bulunamadı: " + FbxPath);
                return;
            }

            // İki geçiş: ilkinde rig ve ölçek, ikincisinde varsayılan klip listesi hazır olur
            ConfigureModel(model);
            model.SaveAndReimport();
            model = (ModelImporter)AssetImporter.GetAtPath(FbxPath);
            ConfigureModel(model);
            model.SaveAndReimport();

            int count = model.clipAnimations != null ? model.clipAnimations.Length : 0;
            Debug.Log("[Storky] FBX ayarları uygulandı. Klip sayısı: " + count);
        }
    }
}

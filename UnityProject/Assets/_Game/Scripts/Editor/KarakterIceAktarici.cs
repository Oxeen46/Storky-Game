using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Storky.Editor
{
    // Karakter modellerinin (Models/Karakterler) ice aktarma ayarlari: MODEL_STANDARDI bolum 8 ve 11.
    // Model FBX'i (or. Storky.fbx) kendi Generic avatarini kurar; animasyon FBX'i (*_Animasyonlar.fbx)
    // ayni iskeletin avatarini kopyalar ve klipleri adlandirir, donguleri isaretler.
    public class KarakterIceAktarici : AssetPostprocessor
    {
        // Yollar
        const string karakterOnek = "Assets/_Game/Models/Karakterler/";
        const string animasyonSonEki = "_Animasyonlar.fbx";
        const string avatarKaynagi = "Assets/_Game/Models/Karakterler/Storky.fbx";
        const string percyOnek = "Percy";
        const string percyAvatarKaynagi = "Assets/_Game/Models/Karakterler/Percy01.fbx";
        const string karakterMateryalYolu = "Assets/_Game/Materials/Karakter.mat";

        // Dongu klipleri (geri kalanlar bir kez oynar)
        static readonly HashSet<string> donguKlipleri = new HashSet<string>
        {
            "Bekleme", "Yurume", "Kosma", "HavadaDusme", "Suzulme", "Itme", "Fren", "Parasut", "Batma",
            "BurunYukari", "BurunAsagi", "HizliSuzulme", "Tasima", "Kapaklanma",
            "Konusma", "Sevinc", "Calisma"
        };

        // Surum: ayarlar degisince artirilir
        const uint surum = 4;

        public override uint GetVersion()
        {
            return surum;
        }

        // Kapsam
        bool KarakterMi()
        {
            return assetPath.StartsWith(karakterOnek) && assetPath.EndsWith(".fbx");
        }

        bool AnimasyonMu()
        {
            return assetPath.EndsWith(animasyonSonEki);
        }

        // Ice aktarma ayarlari
        void OnPreprocessModel()
        {
            if (!KarakterMi()) return;
            var importer = (ModelImporter)assetImporter;

            importer.meshCompression = ModelImporterMeshCompression.Off;
            importer.isReadable = false;
            importer.importNormals = ModelImporterNormals.Import;
            importer.importTangents = ModelImporterTangents.None;
            importer.importBlendShapes = false;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importVisibility = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            importer.generateSecondaryUV = false;
            importer.bakeAxisConversion = true;
            importer.generateMeshLods = false;
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.optimizeGameObjects = false;
            importer.animationCompression = ModelImporterAnimationCompression.Optimal;

            if (AnimasyonMu())
            {
                importer.importAnimation = true;
                // Percy'nin ölçüsü farklı: klipleri kendi iskeletine bağlanır; diğer leylekler Storky'ninkini paylaşır
                string kaynak = System.IO.Path.GetFileName(assetPath).StartsWith(percyOnek) ? percyAvatarKaynagi : avatarKaynagi;
                context.DependsOnArtifact(kaynak);
                Avatar avatar = AvatarBul(kaynak);
                if (avatar != null)
                {
                    importer.avatarSetup = ModelImporterAvatarSetup.CopyFromOther;
                    importer.sourceAvatar = avatar;
                }
            }
            else
            {
                importer.importAnimation = false;
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            }
            context.DependsOnSourceAsset(karakterMateryalYolu);
        }

        // Klipler: "Iskelet|Bekleme" -> "Bekleme"; donguler isaretlenir; root motion yok
        void OnPreprocessAnimation()
        {
            if (!KarakterMi() || !AnimasyonMu()) return;
            var importer = (ModelImporter)assetImporter;
            ModelImporterClipAnimation[] klipler = importer.defaultClipAnimations;
            foreach (var k in klipler)
            {
                string ad = k.takeName;
                int ayrac = ad.LastIndexOf('|');
                if (ayrac >= 0) ad = ad.Substring(ayrac + 1);
                k.name = ad;
                bool dongu = donguKlipleri.Contains(ad);
                k.loopTime = dongu;
                k.loopPose = false;
                k.lockRootRotation = true;
                k.lockRootHeightY = true;
                k.lockRootPositionXZ = true;
                k.keepOriginalOrientation = true;
                k.keepOriginalPositionY = true;
                k.keepOriginalPositionXZ = true;
            }
            importer.clipAnimations = klipler;
        }

        // Materyal: butun karakter parcalarina Karakter.mat
        void OnPostprocessModel(GameObject kok)
        {
            if (!KarakterMi()) return;
            var materyal = AssetDatabase.LoadAssetAtPath<Material>(karakterMateryalYolu);
            if (materyal == null) return;
            foreach (var r in kok.GetComponentsInChildren<Renderer>(true))
            {
                var yeni = new Material[Mathf.Max(1, r.sharedMaterials.Length)];
                for (int i = 0; i < yeni.Length; i++) yeni[i] = materyal;
                r.sharedMaterials = yeni;
            }
        }

        static Avatar AvatarBul(string yol)
        {
            foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(yol))
                if (o is Avatar a) return a;
            return null;
        }
    }
}

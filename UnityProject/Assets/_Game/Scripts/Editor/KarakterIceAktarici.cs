using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Storky.Editor
{
    // Karakter modellerinin (Models/Karakterler) ice aktarma ayarlari: MODEL_STANDARDI bolum 8 ve 11.
    // Model FBX'i (or. Storky.fbx) kendi Generic avatarini kurar; animasyon FBX'i (*_Animasyonlar.fbx)
    // ayni iskeletin avatarini kopyalar ve klipleri adlandirir, donguleri isaretler.
    // Insanlar (Models/Karakterler/Insanlar) Humanoid'dir: her model kendi avatarini kurar, hareketler
    // Insan_Animasyonlar.fbx'ten ortak gelir ve her boya uyarlanir.
    // Kucuk kuslar (Models/Karakterler/Kuslar) Generic'tir: klipler Kus<Govde>_Animasyonlar.fbx'ten kemik yoluyla baglanir.
    public class KarakterIceAktarici : AssetPostprocessor
    {
        // Yollar
        const string karakterOnek = "Assets/_Game/Models/Karakterler/";
        const string insanOnek = "Assets/_Game/Models/Karakterler/Insanlar/";
        const string kusOnek = "Assets/_Game/Models/Karakterler/Kuslar/";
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
            "Konusma", "Sevinc", "Calisma",
            "Oturma", "Donakalma", "Yatma", "Anlatma", "OturmaSohbet", "OturmaUyuklama",
            "Saticilik", "Supurme", "Sulama", "BalikTutma", "Calgi", "AgOnarma", "KumOynama", "Capalama", "Toplama",
            "Gagalama", "KanatCirpma", "OturmaKonusma", "YerdeOturma"
        };

        // Ayakta duran insan klipleri: yukseklik ayak tabanindan alinir (her boyda ayak yere basar)
        static readonly HashSet<string> ayaktaKlipler = new HashSet<string>
        {
            "Bekleme", "Konusma", "Anlatma", "Selam", "EtrafaBakma", "Tezgah", "Saticilik", "Supurme", "Sulama", "Calgi", "Capalama", "Toplama"
        };

        // Insan iskeleti: Unity Humanoid kemigi, bizim kemigimiz (InsanUret.py), hareket dosyasindaki kemik (Meshy)
        static readonly string[,] insanKemikleri =
        {
            { "Hips", "Kalca", "Hips" }, { "Spine", "Omurga", "Spine02" }, { "Chest", "Gogus", "Spine01" }, { "UpperChest", "", "Spine" },
            { "Neck", "Boyun", "neck" }, { "Head", "Bas", "Head" },
            { "LeftShoulder", "Omuz_L", "LeftShoulder" }, { "LeftUpperArm", "UstKol_L", "LeftArm" }, { "LeftLowerArm", "AltKol_L", "LeftForeArm" }, { "LeftHand", "El_L", "LeftHand" },
            { "RightShoulder", "Omuz_R", "RightShoulder" }, { "RightUpperArm", "UstKol_R", "RightArm" }, { "RightLowerArm", "AltKol_R", "RightForeArm" }, { "RightHand", "El_R", "RightHand" },
            { "LeftUpperLeg", "UstBacak_L", "LeftUpLeg" }, { "LeftLowerLeg", "AltBacak_L", "LeftLeg" }, { "LeftFoot", "Ayak_L", "LeftFoot" }, { "LeftToes", "Parmak_L", "LeftToeBase" },
            { "RightUpperLeg", "UstBacak_R", "RightUpLeg" }, { "RightLowerLeg", "AltBacak_R", "RightLeg" }, { "RightFoot", "Ayak_R", "RightFoot" }, { "RightToes", "Parmak_R", "RightToeBase" }
        };

        // Surum: ayarlar degisince artirilir
        const uint surum = 9;

        public override uint GetVersion()
        {
            return surum;
        }

        // Kapsam
        bool KarakterMi()
        {
            return assetPath.StartsWith(karakterOnek) && assetPath.EndsWith(".fbx");
        }

        bool InsanMi()
        {
            return assetPath.StartsWith(insanOnek);
        }

        bool KusMu()
        {
            return assetPath.StartsWith(kusOnek);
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

            if (InsanMi())
            {
                importer.importAnimation = AnimasyonMu();
                importer.animationType = ModelImporterAnimationType.Human;
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                importer.autoGenerateAvatarMappingIfUnspecified = false;
                // T pozu (skeleton) modelden okunup "Storky > Insan kadrosunu kur" ile yazilir; yazildiysa korunur
                if (importer.humanDescription.skeleton.Length == 0)
                    importer.humanDescription = InsanTanimi(AnimasyonMu() ? 2 : 1, new SkeletonBone[0]);
            }
            else if (KusMu())
            {
                importer.importAnimation = AnimasyonMu();
                importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            }
            else if (AnimasyonMu())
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

        // Humanoid eslemesi: poz modelin kendi T pozundan alinir
        public static HumanDescription InsanTanimi(int sutun, SkeletonBone[] tPozu)
        {
            var kemikler = new List<HumanBone>();
            for (int i = 0; i < insanKemikleri.GetLength(0); i++)
            {
                if (insanKemikleri[i, sutun] == "") continue;
                kemikler.Add(new HumanBone
                {
                    humanName = insanKemikleri[i, 0],
                    boneName = insanKemikleri[i, sutun],
                    limit = new HumanLimit { useDefaultValues = true }
                });
            }
            return new HumanDescription
            {
                human = kemikler.ToArray(), skeleton = tPozu,
                upperArmTwist = 0.5f, lowerArmTwist = 0.5f, upperLegTwist = 0.5f, lowerLegTwist = 0.5f,
                armStretch = 0.05f, legStretch = 0.05f, feetSpacing = 0f, hasTranslationDoF = false
            };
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
                k.heightFromFeet = InsanMi() && ayaktaKlipler.Contains(ad);
                k.keepOriginalPositionY = !k.heightFromFeet;
                k.keepOriginalPositionXZ = !InsanMi();   // insanda klip kendi merkezine alinir
            }
            // A_TPoz yalnizca durus referansidir, klip olarak alinmaz
            importer.clipAnimations = System.Array.FindAll(klipler, k => k.name != "A_TPoz");
        }

        // Kus klipleri: kalca disindaki kemiklerin yalniz donusu kalir (boynu uzun kus da ayni klibi bozulmadan oynar)
        void OnPostprocessAnimation(GameObject kok, AnimationClip klip)
        {
            if (!KusMu()) return;
            foreach (EditorCurveBinding b in AnimationUtility.GetCurveBindings(klip))
            {
                bool donus = b.propertyName.StartsWith("m_LocalRotation") || b.propertyName.StartsWith("localEuler");
                bool kalcaYeri = b.propertyName.StartsWith("m_LocalPosition") && b.path.EndsWith("/Kalca");
                if (!donus && !kalcaYeri) AnimationUtility.SetEditorCurve(klip, b, null);
            }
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

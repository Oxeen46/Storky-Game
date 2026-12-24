using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Storky.Editor
{
    // Insanlarin ortak Animator denetleyicisini ve prefab'larini kurar (menu: Storky > Insan kadrosunu kur).
    // Her durus bir durumdur; gecis yoktur, durumu InsanNpc secer.
    public static class InsanAnimatorKurucu
    {
        // Yollar
        const string modelKlasoru = "Assets/_Game/Models/Karakterler/Insanlar";
        const string klipYolu = modelKlasoru + "/Insan_Animasyonlar.fbx";
        const string denetleyiciYolu = "Assets/_Game/Animasyon/Insan.controller";
        const string prefabKlasoru = "Assets/_Game/Prefabs/Karakterler";

        [MenuItem("Storky/Insan kadrosunu kur")]
        public static void Kur()
        {
            foreach (string g in AssetDatabase.FindAssets("t:Model", new[] { modelKlasoru })) TPozuYaz(AssetDatabase.GUIDToAssetPath(g));
            var ac = Denetleyici();
            foreach (string g in AssetDatabase.FindAssets("t:Model", new[] { modelKlasoru }))
            {
                string yol = AssetDatabase.GUIDToAssetPath(g);
                if (yol != klipYolu) PrefabKur(yol, ac);
            }
            AssetDatabase.SaveAssets();
        }

        // T pozu: modelin dosyadaki durusu (T) avatar tanimina yazilir. Yazilmazsa Unity durusu yanlis tahmin eder
        // ve hareketler bozuk oynar. Iskelet olcusu degisince yeniden calistirilir.
        static void TPozuYaz(string yol)
        {
            var importer = (ModelImporter)AssetImporter.GetAtPath(yol);
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            var poz = model.GetComponentsInChildren<Transform>(true).Select(t => new SkeletonBone
            {
                name = t.name, position = t.localPosition, rotation = t.localRotation, scale = t.localScale
            }).ToArray();
            importer.humanDescription = KarakterIceAktarici.InsanTanimi(yol == klipYolu ? 2 : 1, poz);
            importer.SaveAndReimport();
        }

        // Denetleyici: yerinde yenilenir, silinmez (prefab baglari kopmasin)
        static AnimatorController Denetleyici()
        {
            var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(denetleyiciYolu);
            if (ac == null) ac = AnimatorController.CreateAnimatorControllerAtPath(denetleyiciYolu);
            var makine = ac.layers[0].stateMachine;
            var klipler = AssetDatabase.LoadAllAssetsAtPath(klipYolu).OfType<AnimationClip>().Where(k => !k.name.StartsWith("__")).ToList();
            foreach (string ad in Enum.GetNames(typeof(InsanNpc.Durus)))
            {
                var klip = klipler.FirstOrDefault(k => k.name == ad);
                if (klip == null) throw new Exception("Klip yok: " + ad);
                var durum = makine.states.Select(s => s.state).FirstOrDefault(s => s.name == ad);
                if (durum == null) durum = makine.AddState(ad);
                durum.motion = klip;
                if (ad == "Bekleme") makine.defaultState = durum;
            }
            EditorUtility.SetDirty(ac);
            return ac;
        }

        // Prefab: model + Animator + InsanNpc
        static void PrefabKur(string modelYolu, AnimatorController ac)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelYolu);
            string yol = prefabKlasoru + "/" + model.name + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(yol) == null)
            {
                var ornek = (GameObject)PrefabUtility.InstantiatePrefab(model);
                PrefabUtility.SaveAsPrefabAsset(ornek, yol);
                UnityEngine.Object.DestroyImmediate(ornek);
            }
            var icerik = PrefabUtility.LoadPrefabContents(yol);
            var anim = icerik.TryGetComponent(out Animator a) ? a : icerik.AddComponent<Animator>();
            anim.runtimeAnimatorController = ac;
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.CullCompletely;
            if (!icerik.TryGetComponent(out InsanNpc _)) icerik.AddComponent<InsanNpc>();
            PrefabUtility.SaveAsPrefabAsset(icerik, yol);
            PrefabUtility.UnloadPrefabContents(icerik);
        }
    }
}

using System;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Storky.Editor
{
    // Leylek Animator denetleyicisini, katman maskelerini ve Storky prefab'ini kurar (menu: Storky > Leylek Animator kur).
    // Durum gecislerini LeylekModel kodu CrossFade ile yapar; denetleyicide gecis yoktur.
    public static class LeylekAnimatorKurucu
    {
        // Yollar
        const string modelYolu = "Assets/_Game/Models/Karakterler/Storky.fbx";
        const string klipYolu = "Assets/_Game/Models/Karakterler/Leylek_Animasyonlar.fbx";
        const string klasor = "Assets/_Game/Animasyon";
        const string denetleyiciYolu = klasor + "/Leylek.controller";
        const string prefabYolu = "Assets/_Game/Prefabs/Storky.prefab";

        // Katman adlari (LeylekModel ile ayni)
        public const string KatmanVurus = "Vurus";
        public const string KatmanTasima = "Tasima";
        public const string KatmanGoz = "Goz";

        [MenuItem("Storky/Leylek Animator kur")]
        public static void Kur()
        {
            if (!AssetDatabase.IsValidFolder(klasor)) AssetDatabase.CreateFolder("Assets/_Game", "Animasyon");
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelYolu);

            // Maskeler
            AvatarMask kanat = Maske(model, "Kanat", p => p.Contains("Omuz_") || p.Contains("Kuyruk"));
            AvatarMask tasima = Maske(model, "Tasima", p => p.Contains("/Boyun1") && !p.Contains("GozKapagi"));
            AvatarMask goz = Maske(model, "Goz", p => p.Contains("GozKapagi"));

            // Denetleyici
            AssetDatabase.DeleteAsset(denetleyiciYolu);
            var ac = AnimatorController.CreateAnimatorControllerAtPath(denetleyiciYolu);
            foreach (var p in new[] { "YerHiz", "AdimHizi", "Burun", "Hizli", "FrenHiz" })
                ac.AddParameter(p, AnimatorControllerParameterType.Float);
            ac.parameters = Ayarla(ac.parameters, "AdimHizi", 1f);

            var govde = ac.layers[0].stateMachine;
            ac.layers[0].name = "Govde";

            // Yerde: bekleme, yürüme, koşma (hız m/s)
            var yer = YeniAgac(ac, "Yer", "YerHiz");
            yer.AddChild(Klip("Bekleme"), 0f);
            yer.AddChild(Klip("Yurume"), 3.5f);
            yer.AddChild(Klip("Kosma"), 13.5f);
            var yerDurum = govde.AddState("Yer");
            yerDurum.motion = yer;
            yerDurum.speedParameter = "AdimHizi";
            yerDurum.speedParameterActive = true;
            govde.defaultState = yerDurum;

            // Uçuş: süzülme, burun açısı ve yüksek hız pozları
            var ucus = new BlendTree { name = "Ucus", blendType = BlendTreeType.FreeformCartesian2D, blendParameter = "Burun", blendParameterY = "Hizli", hideFlags = HideFlags.HideInHierarchy };
            AssetDatabase.AddObjectToAsset(ucus, ac);
            ucus.AddChild(Klip("Suzulme"), new Vector2(0f, 0f));
            ucus.AddChild(Klip("BurunYukari"), new Vector2(1f, 0f));
            ucus.AddChild(Klip("BurunAsagi"), new Vector2(-1f, 0f));
            ucus.AddChild(Klip("HizliSuzulme"), new Vector2(0f, 1f));
            govde.AddState("Ucus").motion = ucus;

            // Fren: hız sıfıra inince paraşüt pozu
            var fren = YeniAgac(ac, "Fren", "FrenHiz");
            fren.AddChild(Klip("Parasut"), 0f);
            fren.AddChild(Klip("Fren"), 4f);
            govde.AddState("Fren").motion = fren;

            foreach (var ad in new[] { "Zipla", "HavadaDusme", "YereInis", "Kalkis", "KanatAcma", "Konma", "Itme", "Kapaklanma", "Yigilma", "Batma" })
                govde.AddState(ad).motion = Klip(ad);

            // Üst katmanlar: ağırlıkları kod açar ve kapatır
            KatmanEkle(ac, KatmanVurus, kanat, "KanatVurus");
            KatmanEkle(ac, KatmanTasima, tasima, "Tasima");
            KatmanEkle(ac, KatmanGoz, goz, "GozKirpma");

            AssetDatabase.SaveAssets();

            // Prefab: model + Animator (varsa açılıp denetleyici yeniden bağlanır)
            if (AssetDatabase.LoadAssetAtPath<GameObject>(prefabYolu) == null)
            {
                var ornek = (GameObject)PrefabUtility.InstantiatePrefab(model);
                PrefabUtility.SaveAsPrefabAsset(ornek, prefabYolu);
                UnityEngine.Object.DestroyImmediate(ornek);
            }
            ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(denetleyiciYolu);
            var icerik = PrefabUtility.LoadPrefabContents(prefabYolu);
            var anim = icerik.GetComponent<Animator>() ?? icerik.AddComponent<Animator>();
            anim.runtimeAnimatorController = ac;
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            PrefabUtility.SaveAsPrefabAsset(icerik, prefabYolu);
            PrefabUtility.UnloadPrefabContents(icerik);
            AssetDatabase.SaveAssets();
            Debug.Log("Leylek Animator kuruldu: " + denetleyiciYolu + ", " + prefabYolu);
        }

        // Yardımcılar
        static AnimationClip Klip(string ad)
        {
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(klipYolu))
                if (o is AnimationClip c && c.name == ad) return c;
            throw new Exception("Klip yok: " + ad);
        }

        static BlendTree YeniAgac(AnimatorController ac, string ad, string parametre)
        {
            var bt = new BlendTree { name = ad, blendType = BlendTreeType.Simple1D, blendParameter = parametre, useAutomaticThresholds = false, hideFlags = HideFlags.HideInHierarchy };
            AssetDatabase.AddObjectToAsset(bt, ac);
            return bt;
        }

        static void KatmanEkle(AnimatorController ac, string ad, AvatarMask maske, string klip)
        {
            var sm = new AnimatorStateMachine { name = ad, hideFlags = HideFlags.HideInHierarchy };
            AssetDatabase.AddObjectToAsset(sm, ac);
            var bos = sm.AddState("Bos");
            sm.defaultState = bos;
            bos.writeDefaultValues = false;
            sm.AddState(klip).motion = Klip(klip);
            ac.AddLayer(new AnimatorControllerLayer
            {
                name = ad, stateMachine = sm, avatarMask = maske, defaultWeight = 0f, blendingMode = AnimatorLayerBlendingMode.Override
            });
        }

        static AvatarMask Maske(GameObject model, string ad, Func<string, bool> secim)
        {
            string yol = klasor + "/Maske_" + ad + ".mask";
            AssetDatabase.DeleteAsset(yol);
            var m = new AvatarMask();
            m.AddTransformPath(model.transform, true);
            for (int i = 0; i < m.transformCount; i++)
                m.SetTransformActive(i, secim(m.GetTransformPath(i)));
            AssetDatabase.CreateAsset(m, yol);
            return m;
        }

        static AnimatorControllerParameter[] Ayarla(AnimatorControllerParameter[] ps, string ad, float deger)
        {
            foreach (var p in ps) if (p.name == ad) p.defaultFloat = deger;
            return ps;
        }
    }
}

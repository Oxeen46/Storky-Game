using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Storky.Editor
{
    // Insanlarin ve kucuk kuslarin Animator denetleyicilerini ve prefab'larini kurar (menu: Storky > Koylu kadrosunu kur).
    // Her klip bir durumdur; gecis yoktur, durumu Koylu secer. Kisinin ne yaptigi yerlesimde yazilir (CanliDizici).
    public static class KoyluKurucu
    {
        // Yollar
        const string insanKlasoru = "Assets/_Game/Models/Karakterler/Insanlar";
        const string kusKlasoru = "Assets/_Game/Models/Karakterler/Kuslar";
        const string insanKlipleri = insanKlasoru + "/Insan_Animasyonlar.fbx";
        const string animasyonKlasoru = "Assets/_Game/Animasyon";
        const string prefabKlasoru = "Assets/_Game/Prefabs/Karakterler";

        [MenuItem("Storky/Koylu kadrosunu kur")]
        public static void Kur()
        {
            InsanKur();
            KusKur();
        }

        public static void InsanKur()
        {
            string[] modeller = Modeller(insanKlasoru);
            // Yeniden içe aktarmalar birlikte yapılır (yüzlerce model)
            AssetDatabase.StartAssetEditing();
            try { foreach (string yol in modeller) TPozuYaz(yol); }
            finally { AssetDatabase.StopAssetEditing(); }
            var ac = Denetleyici("Insan", insanKlipleri);
            foreach (string yol in modeller)
                if (yol != insanKlipleri) PrefabKur(yol, ac);
            AssetDatabase.SaveAssets();
        }

        // Kuslar: her govdenin (Kucuk, Orta, Su) kendi klip dosyasi ve denetleyicisi vardir; model adinin govdesi klip dosyasinin
        // yanindaki KusGovdeleri.json'dan okunur (Kaynak/Blender/KusKadro.py yazar)
        public static void KusKur()
        {
            string tablo = kusKlasoru + "/KusGovdeleri.json";
            if (!File.Exists(tablo)) return;
            var govde = JsonUtility.FromJson<GovdeTablosu>(File.ReadAllText(tablo)).kuslar.ToDictionary(k => k.ad, k => k);
            var denetleyici = new Dictionary<string, AnimatorController>();
            foreach (string yol in Modeller(kusKlasoru))
            {
                string ad = Path.GetFileNameWithoutExtension(yol);
                if (!govde.TryGetValue(ad, out Govde g)) continue;
                if (!denetleyici.TryGetValue(g.govde, out var ac))
                    denetleyici[g.govde] = ac = Denetleyici("Kus" + g.govde, kusKlasoru + "/Kus" + g.govde + "_Animasyonlar.fbx");
                PrefabKur(yol, ac, g);
            }
            AssetDatabase.SaveAssets();
        }

        [System.Serializable] class GovdeTablosu { public Govde[] kuslar; }
        [System.Serializable] class Govde { public string ad, govde; public float klipHizi, olcek; public bool ucar; }

        static string[] Modeller(string klasor) => AssetDatabase.IsValidFolder(klasor)
            ? AssetDatabase.FindAssets("t:Model", new[] { klasor }).Select(AssetDatabase.GUIDToAssetPath).ToArray() : new string[0];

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
            var eski = importer.humanDescription.skeleton;
            if (eski.Length == poz.Length && !poz.Where((b, i) => b.name != eski[i].name || (b.position - eski[i].position).sqrMagnitude > 1e-9f
                || Quaternion.Angle(b.rotation, eski[i].rotation) > 0.02f).Any()) return;      // degismedi
            importer.humanDescription = KarakterIceAktarici.InsanTanimi(yol == insanKlipleri ? 2 : 1, poz);
            importer.SaveAndReimport();
        }

        // Denetleyici: yerinde yenilenir, silinmez (prefab baglari kopmasin)
        static AnimatorController Denetleyici(string ad, string klipYolu)
        {
            string yol = animasyonKlasoru + "/" + ad + ".controller";
            var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(yol);
            if (ac == null) ac = AnimatorController.CreateAnimatorControllerAtPath(yol);
            var katmanlar = ac.layers;
            katmanlar[0].iKPass = false;
            ac.layers = katmanlar;
            var makine = ac.layers[0].stateMachine;
            var klipler = AssetDatabase.LoadAllAssetsAtPath(klipYolu).OfType<AnimationClip>().Where(k => !k.name.StartsWith("__")).ToList();
            if (klipler.Count == 0) throw new System.Exception("Klip yok: " + klipYolu);
            foreach (var s in makine.states)
                if (klipler.All(k => k.name != s.state.name)) makine.RemoveState(s.state);
            foreach (var klip in klipler)
            {
                var durum = makine.states.Select(s => s.state).FirstOrDefault(s => s.name == klip.name);
                if (durum == null) durum = makine.AddState(klip.name);
                durum.motion = klip;
                if (klip.name == "Bekleme") makine.defaultState = durum;
            }
            EditorUtility.SetDirty(ac);
            return ac;
        }

        // Prefab: model + Animator + Koylu (ucan kusta davranisi GokTuru yurutur, Koylu yalniz goz kirpar)
        const float kusKapagi = 74f;
        static void PrefabKur(string modelYolu, AnimatorController ac, Govde kus = null)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelYolu);
            string yol = prefabKlasoru + "/" + model.name + ".prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(yol) == null)
            {
                var ornek = (GameObject)PrefabUtility.InstantiatePrefab(model);
                PrefabUtility.SaveAsPrefabAsset(ornek, yol);
                Object.DestroyImmediate(ornek);
            }
            var icerik = PrefabUtility.LoadPrefabContents(yol);
            var anim = icerik.TryGetComponent(out Animator a) ? a : icerik.AddComponent<Animator>();
            anim.runtimeAnimatorController = ac;
            anim.applyRootMotion = false;
            anim.cullingMode = AnimatorCullingMode.CullCompletely;
            var koylu = icerik.TryGetComponent(out Koylu k) ? k : icerik.AddComponent<Koylu>();
            if (kus != null)
            {
                koylu.klipHizi = kus.klipHizi;
                koylu.kapanmaAcisi = kusKapagi;
                icerik.transform.localScale = Vector3.one * kus.olcek;
                if (kus.ucar) koylu.durus = "Suzulme";
            }
            if (kus == null) { koylu.klipHizi = insanKlipHizi; koylu.kosmaKlipHizi = insanKosmaHizi; }
            KoyluEsya.Tak(icerik);
            PrefabUtility.SaveAsPrefabAsset(icerik, yol);
            PrefabUtility.UnloadPrefabContents(icerik);
        }

        // Yurume klibinde yerdeki ayagin hizi / humanScale (olculdu)
        const float insanKlipHizi = 1.58f, insanKosmaHizi = 5.1f;
    }
}

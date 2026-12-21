using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Storky.Editor
{
    // Ic mekan camlarinin materyalleri (Oturum 34):
    // "_Pencere" parcalari (dis pencereler ve fabrika cati cami) arkasinda binanin yerinden cekilmis 360 derece goruntu,
    // "_OfisCami" saydam cam. Sahne kurucu (IcMekanDizici) bunlari kullanir; mevcut sahnelere menuden de uygulanir.
    public static class IcMekanCamlari
    {
        // Yollar
        const string materyalKlasoru = "Assets/_Game/Materials";
        const string camYolu = "Assets/_Game/Materials/OfisCami.mat";

        public static string PencereMateryali(string sahne) => materyalKlasoru + "/Pencere_" + sahne + ".mat";

        // Materyaller
        public static Material PencereMateryaliHazirla(string sahne)
        {
            string yol = PencereMateryali(sahne);
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m != null) return m;
            m = new Material(Shader.Find("Storky/PencereKupHarita"));
            AssetDatabase.CreateAsset(m, yol);
            return m;
        }

        public static Material CamHazirla()
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(camYolu);
            if (m != null) return m;
            m = new Material(Shader.Find("Storky/Cam"));
            AssetDatabase.CreateAsset(m, camYolu);
            return m;
        }

        // Bir gorunuse uygun cam materyali; cam degilse null
        public static Material Sec(Renderer r, string sahne)
        {
            if (r.name.EndsWith("_OfisCami")) return CamHazirla();
            if (r.name.EndsWith("_Pencere") && sahne != "CocukOdasi") return PencereMateryaliHazirla(sahne);
            return null;
        }

        // Mevcut sahnelere uygula
        [MenuItem("Storky/Ic mekan/Cam materyallerini uygula")]
        static void MenuUygula() => Debug.Log(Uygula());

        public static string Uygula()
        {
            if (Application.isPlaying) return "Play acikken uygulanmaz.";
            string ozet = "";
            foreach (string ad in new[] { "StorkyEviIc", "FabrikaIc", "CocukOdasi" })
            {
                string yol = "Assets/_Game/Scenes/IcMekan/" + ad + ".unity";
                Scene sahne = SceneManager.GetSceneByPath(yol);
                bool acikti = sahne.isLoaded;
                if (!acikti) sahne = EditorSceneManager.OpenScene(yol, OpenSceneMode.Additive);
                int n = 0;
                foreach (GameObject kok in sahne.GetRootGameObjects())
                    foreach (MeshRenderer r in kok.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        Material m = Sec(r, ad);
                        if (m == null) continue;
                        r.sharedMaterial = m;
                        r.shadowCastingMode = ShadowCastingMode.Off;
                        n++;
                    }
                EditorSceneManager.MarkSceneDirty(sahne);
                EditorSceneManager.SaveScene(sahne);
                if (!acikti) EditorSceneManager.CloseScene(sahne, true);
                ozet += ad + ": " + n + " cam  ";
            }
            AssetDatabase.SaveAssets();
            return ozet;
        }
    }
}

using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Storky.Editor
{
    // Bolge sahnelerini hiyerarside klasor gibi gosterir: Dunya > Bolgeler > ada > bolge.
    // Sahne dosyalari ayri kalir; yalnizca gorunus degisir. Klasorler Dunya sahnesindeki bos nesnelerdir (EditorOnly: build'e girmez).
    [InitializeOnLoad]
    public static class BolgeHiyerarsi
    {
        const string kokAdi = "Bolgeler";

        static BolgeHiyerarsi()
        {
            SceneHierarchyHooks.provideSubScenes = AltSahneler;
            SceneHierarchyHooks.provideSubSceneName = bilgi => bilgi.transform != null ? bilgi.transform.name : "";
            EditorSceneManager.sceneOpened += (sahne, _) => Isaretle(sahne);
            SceneManager.sceneLoaded += (sahne, _) => Isaretle(sahne);
            EditorApplication.delayCall += HepsiniIsaretle;
        }

        // Alt sahneler
        static SceneHierarchyHooks.SubSceneInfo[] AltSahneler()
        {
            var sonuc = new List<SceneHierarchyHooks.SubSceneInfo>();
            GameObject kok = KokBul();
            if (kok == null) return sonuc.ToArray();
            foreach (Transform ada in kok.transform)
                foreach (Transform bolge in ada)
                {
                    string yol = DunyaDizici.BolgeYolu(ada.name, bolge.name);
                    var dosya = AssetDatabase.LoadAssetAtPath<SceneAsset>(yol);
                    if (dosya == null) continue;
                    sonuc.Add(new SceneHierarchyHooks.SubSceneInfo
                    {
                        transform = bolge,
                        scene = SceneManager.GetSceneByPath(yol),
                        sceneAsset = dosya,
                        color = Color.clear
                    });
                }
            return sonuc.ToArray();
        }

        static void HepsiniIsaretle()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++) Isaretle(SceneManager.GetSceneAt(i));
        }

        // Klasoru olan bolge sahnesi en ust duzeyde ayrica gorunmez
        static void Isaretle(Scene sahne)
        {
            if (!sahne.IsValid() || sahne.isSubScene || !sahne.path.StartsWith(DunyaDizici.bolgeKlasoru + "/")) return;
            GameObject kok = KokBul();
            if (kok == null) return;
            foreach (Transform ada in kok.transform)
                foreach (Transform bolge in ada)
                    if (DunyaDizici.BolgeYolu(ada.name, bolge.name) == sahne.path) { sahne.isSubScene = true; return; }
        }

        // Klasorler: plandaki bolgelerden eksik olanlari ekler, sahnesi kalmayanlari siler
        public static void Kur()
        {
            Scene dunya = SceneManager.GetSceneByPath(DunyaDizici.dunyaYolu);
            if (Application.isPlaying || !dunya.isLoaded) return;

            bool degisti = false;
            GameObject kok = KokBul();
            if (kok == null)
            {
                kok = new GameObject(kokAdi) { tag = "EditorOnly" };
                SceneManager.MoveGameObjectToScene(kok, dunya);
                degisti = true;
            }
            foreach (var (ada, bolge, _) in DunyaDizici.Bolgeler())
            {
                bool dosyaVar = AssetDatabase.LoadAssetAtPath<SceneAsset>(DunyaDizici.BolgeYolu(ada, bolge)) != null;
                Transform klasor = kok.transform.Find(ada + "/" + bolge);
                if (dosyaVar && klasor == null)
                {
                    new GameObject(bolge).transform.SetParent(AltKlasor(kok.transform, ada), false);
                    degisti = true;
                }
                else if (!dosyaVar && klasor != null)
                {
                    Object.DestroyImmediate(klasor.gameObject);
                    degisti = true;
                }
            }
            if (degisti) EditorSceneManager.MarkSceneDirty(dunya);
            HepsiniIsaretle();
            EditorApplication.RepaintHierarchyWindow();
        }

        // Yardimcilar
        static Transform AltKlasor(Transform ust, string ad)
        {
            Transform klasor = ust.Find(ad);
            if (klasor != null) return klasor;
            klasor = new GameObject(ad).transform;
            klasor.SetParent(ust, false);
            return klasor;
        }

        static GameObject KokBul()
        {
            Scene dunya = SceneManager.GetSceneByPath(DunyaDizici.dunyaYolu);
            if (!dunya.isLoaded) return null;
            foreach (GameObject g in dunya.GetRootGameObjects())
                if (g.name == kokAdi) return g;
            return null;
        }
    }
}

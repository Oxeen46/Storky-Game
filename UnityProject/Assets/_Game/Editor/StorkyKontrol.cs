using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Storky.EditorTools
{
    // Kontrol turu: eksik prefab/script temizliği ve boş referans denetimi
    public static class StorkyKontrol
    {
        static readonly string[] ScenePaths =
        {
            "Assets/_Game/Scenes/FlightTest.unity",
            "Assets/_Game/Scenes/HumanIsland.unity"
        };

        // Menü girişleri
        [MenuItem("Storky/Dalga 03/Kontrol: temizlik ve referans denetimi")]
        public static void Run()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/_Game/Prefabs" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var root = PrefabUtility.LoadPrefabContents(path);
                int removed = 0;
                foreach (var t in root.GetComponentsInChildren<Transform>(true))
                    removed += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                if (removed > 0) PrefabUtility.SaveAsPrefabAsset(root, path);
                Debug.Log($"[Kontrol] prefab {path}: eksik script {removed}");
                ReportNulls(root, path);
                PrefabUtility.UnloadPrefabContents(root);
            }

            foreach (string p in ScenePaths)
            {
                Scene scene = EditorSceneManager.OpenScene(p, OpenSceneMode.Single);
                int missingPrefab = 0, missingScript = 0;
                foreach (var root in scene.GetRootGameObjects().ToArray())
                    missingPrefab += RemoveMissingPrefabs(root);
                foreach (var root in scene.GetRootGameObjects())
                    foreach (var t in root.GetComponentsInChildren<Transform>(true))
                        missingScript += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
                Debug.Log($"[Kontrol] sahne {scene.name}: eksik prefab nesnesi {missingPrefab}, eksik script {missingScript}");
                var sb = new StringBuilder();
                foreach (var root in scene.GetRootGameObjects()) sb.Append(root.name).Append(" | ");
                Debug.Log($"[Kontrol] {scene.name} kökler: {sb}");
                foreach (var root in scene.GetRootGameObjects())
                    if (root.name == "Storky" || root.name.StartsWith("StorkSystems")) ReportNulls(root, scene.name + "/" + root.name);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }
        }

        // Yardımcılar
        static int RemoveMissingPrefabs(GameObject go)
        {
            if (go == null) return 0;
            if (PrefabUtility.IsPrefabAssetMissing(go)) { Debug.Log($"[Kontrol] eksik prefab siliniyor: {go.name}"); Object.DestroyImmediate(go); return 1; }
            int n = 0;
            foreach (var child in go.transform.Cast<Transform>().Select(t => t.gameObject).ToArray()) n += RemoveMissingPrefabs(child);
            return n;
        }

        static void ReportNulls(GameObject root, string label)
        {
            foreach (var c in root.GetComponentsInChildren<Component>(true))
            {
                if (c == null) continue;
                var so = new SerializedObject(c);
                var it = so.GetIterator();
                while (it.NextVisible(true))
                    if (it.propertyType == SerializedPropertyType.ObjectReference && it.objectReferenceValue == null && it.name != "m_Script")
                        Debug.Log($"[Kontrol] BOŞ {label}: {c.GetType().Name}.{it.propertyPath}");
            }
        }
    }
}

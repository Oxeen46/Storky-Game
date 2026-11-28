using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Storky
{
    // Dalga 01: InputSystem_Actions asset'ini FlightTest sahnesi ve StorkPlayer prefab'ına bağlar
    public static class Dalga01_SahneGirdi
    {
        const string ActionsPath = "Assets/InputSystem_Actions.inputactions";
        const string ScenePath = "Assets/_Game/Scenes/FlightTest.unity";
        const string PrefabPath = "Assets/_Game/Prefabs/StorkPlayer.prefab";

        [MenuItem("Storky/Dalga 01/Sahne: Girdi asset'ini bağla")]
        static void Bind()
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath);
            if (!asset) { Debug.LogError("[Dalga01] Asset bulunamadı: " + ActionsPath); return; }
            if (asset.FindActionMap("Stork") == null) { Debug.LogError("[Dalga01] 'Stork' haritası asset içinde yok."); return; }
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            // Prefab
            var prefab = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                int count = Assign(prefab.GetComponentsInChildren<StorkPrototype>(true), asset);
                PrefabUtility.SaveAsPrefabAsset(prefab, PrefabPath);
                Debug.Log("[Dalga01] Prefab: " + count + " StorkPrototype.actions bağlandı (" + PrefabPath + ").");
            }
            finally { PrefabUtility.UnloadPrefabContents(prefab); }

            // Sahne
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            int sceneCount = Assign(Object.FindObjectsByType<StorkPrototype>(FindObjectsInactive.Include, FindObjectsSortMode.None), asset);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            Debug.Log("[Dalga01] Sahne: " + sceneCount + " StorkPrototype.actions bağlandı (" + ScenePath + ").");
        }

        static int Assign(StorkPrototype[] players, InputActionAsset asset)
        {
            int count = 0;
            foreach (var player in players)
            {
                var so = new SerializedObject(player);
                var property = so.FindProperty("actions");
                if (property.objectReferenceValue != asset)
                {
                    property.objectReferenceValue = asset;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                count++;
            }
            return count;
        }
    }
}

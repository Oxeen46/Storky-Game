using System.Linq;
using Storky.World;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Storky.EditorTools
{
    // FlightTest ve HumanIsland sahnelerine yeni leyleği, sistemleri, termiği ve checkpoint'i yerleştirir
    public static class StorkyScenesBuilder
    {
        const string Root = "Assets/_Game/";

        // Menü girişleri
        [MenuItem("Storky/Dalga 03/Sahneleri kur (FlightTest + HumanIsland)")]
        public static void BuildAll()
        {
            Build(Root + "Scenes/FlightTest.unity", 12f, 50f, true);
            Build(Root + "Scenes/HumanIsland.unity", 20f, 60f, false);
        }

        // Tek sahne kurulumu
        static void Build(string scenePath, float thermalRadius, float thermalHeight, bool thermalAheadOfStart)
        {
            Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);

            // Eski nesnelerin konumunu al ve kaldır
            Vector3 startPos = Vector3.zero; float yaw = 0f; bool foundPlayer = false;
            Vector3 oldThermalPos = Vector3.zero; bool foundThermal = false;
            foreach (var go in scene.GetRootGameObjects().ToArray())
            {
                if (go.name == "Stork Player") { startPos = go.transform.position; yaw = go.transform.eulerAngles.y; foundPlayer = true; Object.DestroyImmediate(go); }
                else if (go.name == "Coastal Updraft") { oldThermalPos = go.transform.position; foundThermal = true; Object.DestroyImmediate(go); }
            }
            foreach (var go in scene.GetRootGameObjects())
                foreach (var t in go.GetComponentsInChildren<Transform>(true))
                {
                    if (t.name == "Coastal Updraft") { oldThermalPos = t.position; foundThermal = true; Object.DestroyImmediate(t.gameObject); break; }
                }
            foreach (var go in scene.GetRootGameObjects())
                foreach (var t in go.GetComponentsInChildren<Transform>(true))
                    GameObjectUtility.RemoveMonoBehavioursWithMissingScript(t.gameObject);
            Debug.Log($"[Storky] {scene.name}: eski oyuncu {(foundPlayer ? "bulundu" : "YOK")} {startPos}, eski termik {(foundThermal ? "bulundu" : "yok")} {oldThermalPos}");

            // Kamera: CinemachineBrain
            Camera cam = Camera.main;
            if (cam == null) cam = Object.FindFirstObjectByType<Camera>();
            if (cam != null && cam.GetComponent<CinemachineBrain>() == null) cam.gameObject.AddComponent<CinemachineBrain>();

            // Leylek, sistemler, checkpoint
            var storky = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Prefabs/Stork/Storky.prefab"), scene);
            storky.transform.SetPositionAndRotation(startPos, Quaternion.Euler(0f, yaw, 0f));
            var systems = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Prefabs/Stork/StorkSystems.prefab"), scene);
            var marker = new GameObject("CheckpointMarker - Başlangıç", typeof(CheckpointMarker));
            marker.transform.SetPositionAndRotation(startPos, Quaternion.Euler(0f, yaw, 0f));

            // Termik
            Vector3 thermalPos = thermalAheadOfStart || !foundThermal
                ? startPos + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 40f
                : oldThermalPos;
            if (!thermalAheadOfStart && foundThermal) thermalPos = oldThermalPos;
            var thermal = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Root + "Prefabs/Stork/Thermal.prefab"), scene);
            thermal.transform.position = thermalPos;
            var so = new SerializedObject(thermal.GetComponent<Thermal>());
            so.FindProperty("radius").floatValue = thermalRadius;
            so.FindProperty("height").floatValue = thermalHeight;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[Storky] {scene.name} kuruldu: başlangıç {startPos}, termik {thermalPos} (r{thermalRadius}, h{thermalHeight}).");
        }
    }
}

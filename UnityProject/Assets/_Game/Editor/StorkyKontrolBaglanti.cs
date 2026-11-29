using Storky.Player;
using Storky.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Storky.EditorTools
{
    // Kontrol turu: sahnelerdeki boş referansları doldurur
    public static class StorkyKontrolBaglanti
    {
        [MenuItem("Storky/Dalga 03/Kontrol: sahne referanslarını doldur")]
        public static void Run()
        {
            foreach (string p in new[] { "Assets/_Game/Scenes/FlightTest.unity", "Assets/_Game/Scenes/HumanIsland.unity" })
            {
                Scene scene = EditorSceneManager.OpenScene(p, OpenSceneMode.Single);
                var controller = Object.FindFirstObjectByType<StorkController>();
                var reader = Object.FindFirstObjectByType<StorkInputReader>();
                var rig = Object.FindFirstObjectByType<StorkCameraRig>();
                var hud = Object.FindFirstObjectByType<StaminaHud>();
                var menu = Object.FindFirstObjectByType<SettingsMenu>();
                var binder = Object.FindFirstObjectByType<SettingsBinder>();
                Camera cam = Camera.main;
                Set(controller, "cameraTransform", cam != null ? cam.transform : null);
                Set(rig, "target", controller);
                Set(hud, "controller", controller);
                Set(menu, "inputReader", reader);
                Set(binder, "menu", menu);
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[Kontrol] {scene.name} referanslar dolduruldu (controller {controller != null}, reader {reader != null}, rig {rig != null}, cam {cam != null})");
            }
        }

        static void Set(Object owner, string field, Object value)
        {
            if (owner == null || value == null) { Debug.LogWarning($"[Kontrol] {field} atanamadı"); return; }
            var so = new SerializedObject(owner);
            var prop = so.FindProperty(field);
            if (prop == null) { Debug.LogWarning($"[Kontrol] alan yok: {owner.GetType().Name}.{field}"); return; }
            prop.objectReferenceValue = value;
            so.ApplyModifiedProperties();
        }
    }
}

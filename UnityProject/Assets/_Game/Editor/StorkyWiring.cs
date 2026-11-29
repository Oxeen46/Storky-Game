using Storky.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Storky.EditorTools
{
    // StorkSystems prefab'ına ayarlar menüsü bağlantılarını ekler
    public static class StorkyWiring
    {
        const string SystemsPath = "Assets/_Game/Prefabs/Stork/StorkSystems.prefab";

        [MenuItem("Storky/Dalga 03/StorkSystems ayar bağlantısı")]
        public static void Wire()
        {
            var root = PrefabUtility.LoadPrefabContents(SystemsPath);
            try
            {
                var menu = root.GetComponentInChildren<SettingsMenu>();
                if (menu == null) { Debug.LogWarning("[Storky] SettingsMenu prefab'ta yok."); return; }
                var so = new SerializedObject(menu);
                so.FindProperty("visualTree").objectReferenceValue = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Game/UI/SettingsMenu.uxml");
                so.FindProperty("styleSheet").objectReferenceValue = AssetDatabase.LoadAssetAtPath<StyleSheet>("Assets/_Game/UI/SettingsMenu.uss");
                so.ApplyModifiedPropertiesWithoutUndo();
                if (menu.GetComponent<SettingsBinder>() == null) menu.gameObject.AddComponent<SettingsBinder>();
                PrefabUtility.SaveAsPrefabAsset(root, SystemsPath);
                Debug.Log("[Storky] Ayar bağlantısı kuruldu.");
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
        }
    }
}

using System;
using Storky.Player;
using Storky.World;
using UnityEditor;
using UnityEngine;

namespace Storky.EditorTools
{
    /// <summary>
    /// StorkSystems.prefab (kamera, checkpoint, ekran karartma, varsa HUD ve ayarlar menüsü) ile
    /// Thermal.prefab'ı kurar. Tekrar çalıştırılabilir: var olan prefab'a yalnızca eksik bileşen eklenir.
    /// Sahneye koymaz.
    /// </summary>
    public static class StorkySystemsBuilder
    {
        // Yollar
        private const string FolderPath = "Assets/_Game/Prefabs/Stork";
        private const string SystemsPath = FolderPath + "/StorkSystems.prefab";
        private const string ThermalPath = FolderPath + "/Thermal.prefab";

        // Başka şeritlerin yazdığı isteğe bağlı bileşenler
        private static readonly string[] OptionalTypeNames =
        {
            "Storky.UI.StaminaHud",
            "Storky.UI.SettingsMenu"
        };

        // Menü
        [MenuItem("Storky/Dalga 03/StorkSystems prefab kur")]
        public static void Build()
        {
            EnsureFolder();
            BuildSystems();
            BuildThermal();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        // StorkSystems

        private static void BuildSystems()
        {
            GameObject root = LoadOrCreate(SystemsPath, "StorkSystems", out bool created);
            try
            {
                EnsureComponent(root, typeof(StorkCameraRig));
                EnsureComponent(root, typeof(CheckpointService));
                EnsureComponent(root, typeof(ScreenFader));

                int added = 0;
                for (int i = 0; i < OptionalTypeNames.Length; i++)
                {
                    Type type = FindType(OptionalTypeNames[i]);
                    if (type == null || !typeof(Component).IsAssignableFrom(type))
                    {
                        Debug.Log("[Storky] " + OptionalTypeNames[i] + " bulunamadı, atlandı.");
                        continue;
                    }
                    if (EnsureComponent(root, type)) added++;
                }

                PrefabUtility.SaveAsPrefabAsset(root, SystemsPath);
                Debug.Log("[Storky] StorkSystems.prefab " + (created ? "oluşturuldu" : "güncellendi") + " (isteğe bağlı eklenen: " + added + ").");
            }
            finally
            {
                Release(root, created);
            }
        }

        // Thermal

        private static void BuildThermal()
        {
            GameObject root = LoadOrCreate(ThermalPath, "Thermal", out bool created);
            try
            {
                Thermal thermal = root.GetComponent<Thermal>();
                if (thermal == null) thermal = root.AddComponent<Thermal>();

                // Yalnızca ilk kurulumda varsayılan değerler yazılır
                if (created)
                {
                    SerializedObject serialized = new SerializedObject(thermal);
                    serialized.FindProperty("radius").floatValue = 12f;
                    serialized.FindProperty("height").floatValue = 50f;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                }

                PrefabUtility.SaveAsPrefabAsset(root, ThermalPath);
                Debug.Log("[Storky] Thermal.prefab " + (created ? "oluşturuldu (yarıçap 12, yükseklik 50)" : "güncellendi") + ".");
            }
            finally
            {
                Release(root, created);
            }
        }

        // Yardımcılar

        private static void EnsureFolder()
        {
            if (!AssetDatabase.IsValidFolder(FolderPath)) AssetDatabase.CreateFolder("Assets/_Game/Prefabs", "Stork");
        }

        private static GameObject LoadOrCreate(string path, string objectName, out bool created)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(path) != null)
            {
                created = false;
                return PrefabUtility.LoadPrefabContents(path);
            }

            created = true;
            return new GameObject(objectName);
        }

        private static void Release(GameObject root, bool created)
        {
            if (created) UnityEngine.Object.DestroyImmediate(root);
            else PrefabUtility.UnloadPrefabContents(root);
        }

        private static bool EnsureComponent(GameObject target, Type type)
        {
            if (target.GetComponent(type) != null) return false;
            target.AddComponent(type);
            return true;
        }

        private static Type FindType(string fullName)
        {
            Type type = Type.GetType(fullName);
            if (type != null) return type;

            System.Reflection.Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < assemblies.Length; i++)
            {
                type = assemblies[i].GetType(fullName);
                if (type != null) return type;
            }
            return null;
        }
    }
}

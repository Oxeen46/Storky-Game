using Storky.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Storky.EditorTools
{
    /// <summary>
    /// StorkTuning asset'ini, Storky_v2 materyalini ve Storky.prefab'ı koddan kurar (Teknik tasarım bölüm 10).
    /// Tekrar çalıştırılabilir: StorkTuning varsa dokunulmaz, materyal ve prefab güncellenir.
    /// </summary>
    public static class StorkyPrefabBuilder
    {
        // Yollar
        private const string TuningPath = "Assets/_Game/Settings/StorkTuning.asset";
        private const string MaterialPath = "Assets/_Game/Materials/Storky_v2.mat";
        private const string PrefabPath = "Assets/_Game/Prefabs/Stork/Storky.prefab";
        private const string ActionsPath = "Assets/_Game/Input/Storky.inputactions";
        private const string ControllerPath = "Assets/_Game/Animation/Stork/Storky.controller";

        // Gövde ölçüleri (bölüm 2)
        private const float BodyRadius = 0.22f;
        private const float BodyHeight = 0.9f;
        private const float BodyCenterY = 0.45f;

        // Menü
        [MenuItem("Storky/Dalga 03/Storky prefab kur")]
        public static void Build()
        {
            StorkTuning tuning = EnsureTuning();
            Material material = EnsureMaterial();
            BuildPrefab(tuning, material);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Storky] Prefab kuruldu: " + PrefabPath);
        }

        // StorkTuning: varsa kalsın
        private static StorkTuning EnsureTuning()
        {
            StorkTuning existing = AssetDatabase.LoadAssetAtPath<StorkTuning>(TuningPath);
            if (existing != null)
            {
                Debug.Log("[Storky] StorkTuning zaten var, dokunulmadı: " + TuningPath);
                return existing;
            }

            EnsureFolder("Assets/_Game/Settings");
            StorkTuning created = StorkTuning.CreateDefault();
            AssetDatabase.CreateAsset(created, TuningPath);
            Debug.Log("[Storky] StorkTuning oluşturuldu: " + TuningPath);
            return created;
        }

        // Materyal: URP Lit, palet texture'ı, düz renk (smoothness 0)
        private static Material EnsureMaterial()
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
            {
                Debug.LogError("[Storky] URP Lit shader bulunamadı.");
                return null;
            }

            Texture2D palette = AssetDatabase.LoadAssetAtPath<Texture2D>(StorkyFbxPostprocessor.PalettePath);
            if (palette == null) Debug.LogWarning("[Storky] Palet texture'ı bulunamadı: " + StorkyFbxPostprocessor.PalettePath);

            Material material = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            bool isNew = material == null;
            if (isNew) material = new Material(shader);
            material.shader = shader;
            material.name = "Storky_v2";

            material.SetTexture("_BaseMap", palette);
            material.SetColor("_BaseColor", Color.white);
            material.SetFloat("_Smoothness", 0f);
            material.SetFloat("_Metallic", 0f);
            material.SetFloat("_SpecularHighlights", 0f);
            material.SetFloat("_EnvironmentReflections", 0f);
            material.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            material.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");

            if (isNew) AssetDatabase.CreateAsset(material, MaterialPath);
            else EditorUtility.SetDirty(material);
            return material;
        }

        // Prefab: kök (gövde ve betikler) + model çocuğu
        private static void BuildPrefab(StorkTuning tuning, Material material)
        {
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(StorkyFbxPostprocessor.FbxPath);
            if (model == null)
            {
                Debug.LogError("[Storky] FBX bulunamadı: " + StorkyFbxPostprocessor.FbxPath);
                return;
            }

            EnsureFolder("Assets/_Game/Prefabs/Stork");

            Scene preview = EditorSceneManager.NewPreviewScene();
            try
            {
                GameObject root = new GameObject("Storky");
                SceneManager.MoveGameObjectToScene(root, preview);

                AddBody(root);
                InputReaderSetup(root);
                GameObject visual = AddModel(root, model, material);

                StorkController controller = root.AddComponent<StorkController>();
                StorkAnimatorDriver driver = root.AddComponent<StorkAnimatorDriver>();
                WireReferences(controller, driver, tuning, visual);

                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(preview);
            }
        }

        private static void AddBody(GameObject root)
        {
            CharacterController body = root.AddComponent<CharacterController>();
            body.radius = BodyRadius;
            body.height = BodyHeight;
            body.center = new Vector3(0f, BodyCenterY, 0f);
        }

        private static void InputReaderSetup(GameObject root)
        {
            StorkInputReader reader = root.AddComponent<StorkInputReader>();
            InputActionAsset actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath);
            if (actions == null) Debug.LogWarning("[Storky] Girdi dosyası bulunamadı: " + ActionsPath);

            SerializedObject so = new SerializedObject(reader);
            so.FindProperty("actions").objectReferenceValue = actions;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject AddModel(GameObject root, GameObject model, Material material)
        {
            GameObject visual = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
            visual.name = "Model";
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;

            // Animator: controller + avatar, kök hareket kapalı
            Animator animator = visual.GetComponent<Animator>();
            if (animator == null) animator = visual.AddComponent<Animator>();
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(ControllerPath);
            animator.avatar = FindAvatar();
            animator.applyRootMotion = false;
            animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;

            if (animator.runtimeAnimatorController == null) Debug.LogWarning("[Storky] Animator Controller bulunamadı: " + ControllerPath);
            if (animator.avatar == null) Debug.LogWarning("[Storky] FBX içinde avatar bulunamadı.");

            // Tek materyal
            if (material != null)
            {
                foreach (Renderer renderer in visual.GetComponentsInChildren<Renderer>(true))
                {
                    Material[] slots = new Material[Mathf.Max(1, renderer.sharedMaterials.Length)];
                    for (int i = 0; i < slots.Length; i++) slots[i] = material;
                    renderer.sharedMaterials = slots;
                }
            }

            return visual;
        }

        private static Avatar FindAvatar()
        {
            foreach (Object asset in AssetDatabase.LoadAllAssetsAtPath(StorkyFbxPostprocessor.FbxPath))
            {
                Avatar avatar = asset as Avatar;
                if (avatar != null) return avatar;
            }
            return null;
        }

        private static void WireReferences(StorkController controller, StorkAnimatorDriver driver, StorkTuning tuning, GameObject visual)
        {
            SerializedObject controllerObject = new SerializedObject(controller);
            controllerObject.FindProperty("tuning").objectReferenceValue = tuning;
            controllerObject.FindProperty("visualRoot").objectReferenceValue = visual.transform;
            controllerObject.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject driverObject = new SerializedObject(driver);
            driverObject.FindProperty("animator").objectReferenceValue = visual.GetComponent<Animator>();
            driverObject.ApplyModifiedPropertiesWithoutUndo();
        }

        // Klasör zinciri
        private static void EnsureFolder(string folder)
        {
            string[] parts = folder.Split('/');
            string path = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = path + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(path, parts[i]);
                path = next;
            }
        }
    }
}

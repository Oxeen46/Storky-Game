using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Storky.EditorTools
{
    /// <summary>
    /// Storky.controller ve kanat/baş maskelerini koddan üretir (Teknik tasarım bölüm 10).
    /// Çalıştıkça var olan dosyaları silip yeniden kurar. Eksik klip uyarı verir, kurulumu durdurmaz.
    /// </summary>
    public static class StorkyAnimatorBuilder
    {
        // Yollar
        private const string AnimFolder = "Assets/_Game/Animation/Stork";
        private const string ControllerPath = AnimFolder + "/Storky.controller";
        private const string WingsMaskPath = AnimFolder + "/Wings.mask";
        private const string HeadMaskPath = AnimFolder + "/Head.mask";

        // Yürüme eşikleri (m/s): Idle, Walk, Run
        private const float WalkSpeed = 1.2f;
        private const float RunSpeed = 4.0f;

        // Kurulum sırasında yüklenen klipler
        private static Dictionary<string, AnimationClip> clips;

        // Menü
        [MenuItem("Storky/Dalga 03/Animator Controller kur")]
        public static void Build()
        {
            EnsureFolder();
            LoadClips();

            AvatarMask wingsMask = BuildMask(WingsMaskPath, name => name.StartsWith("Wing"));
            AvatarMask headMask = BuildMask(HeadMaskPath, name => name == "Head" || name == "Beak" || name.StartsWith("Neck_"));

            // Var olan controller'ı sil, yeniden kur
            if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath) != null)
                AssetDatabase.DeleteAsset(ControllerPath);

            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            AddParameters(controller);
            BuildBaseLayer(controller);
            BuildBrakeLayer(controller);
            BuildWingsLayer(controller, wingsMask);
            BuildHeadLayer(controller, headMask);

            EditorUtility.SetDirty(controller);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Storky] Animator Controller kuruldu: " + ControllerPath + " (4 katman, " + controller.parameters.Length + " parametre).");
        }

        // Hazırlık
        private static void EnsureFolder()
        {
            string[] parts = AnimFolder.Split('/');
            string path = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = path + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(path, parts[i]);
                path = next;
            }
        }

        private static void LoadClips()
        {
            clips = new Dictionary<string, AnimationClip>();
            Object[] all = AssetDatabase.LoadAllAssetsAtPath(StorkyFbxPostprocessor.FbxPath);
            foreach (Object o in all)
            {
                var clip = o as AnimationClip;
                if (clip == null || clip.name.StartsWith("__preview__")) continue;
                string n = clip.name;
                int bar = n.IndexOf('|');
                if (bar >= 0) n = n.Substring(bar + 1);
                clips[n] = clip;
            }

            foreach (string expected in StorkyFbxPostprocessor.ExpectedClips)
            {
                if (!clips.ContainsKey(expected))
                    Debug.LogWarning("[Storky] Klip bulunamadı: " + expected + " (önce 'FBX ve palet ayarlarını uygula' menüsünü çalıştır).");
            }
        }

        private static AnimationClip Clip(string name)
        {
            AnimationClip clip;
            return clips.TryGetValue(name, out clip) ? clip : null;
        }

        private static void AddParameters(AnimatorController c)
        {
            string[] floats = { "GroundSpeed", "AnimSpeed", "Pitch", "Lean", "Brake", "Parachute" };
            string[] bools = { "Grounded", "Flying", "Thrust", "Carry", "Talk" };
            string[] triggers = { "Jump", "Takeoff", "Flap", "WingOpen", "Land", "LandSoft", "Crash", "WaterSkim", "Interact", "IdleVariant" };

            foreach (string n in floats) c.AddParameter(n, AnimatorControllerParameterType.Float);
            foreach (string n in bools) c.AddParameter(n, AnimatorControllerParameterType.Bool);
            foreach (string n in triggers) c.AddParameter(n, AnimatorControllerParameterType.Trigger);

            // AnimSpeed varsayılanı 1 (Idle'da hız çarpanı bozulmasın)
            AnimatorControllerParameter[] ps = c.parameters;
            for (int i = 0; i < ps.Length; i++)
                if (ps[i].name == "AnimSpeed") ps[i].defaultFloat = 1f;
            c.parameters = ps;
        }

        // Katman 1: Base
        private static void BuildBaseLayer(AnimatorController c)
        {
            AnimatorStateMachine sm = c.layers[0].stateMachine;

            // Durumlar
            AnimatorState ground = sm.AddState("Ground", new Vector3(300, 0, 0));
            ground.motion = MakeGroundTree(c);
            ground.speedParameterActive = true;
            ground.speedParameter = "AnimSpeed";
            sm.defaultState = ground;

            AnimatorState jumpStart = AddClipState(sm, "Jump_Start", new Vector3(560, -120, 0));
            AnimatorState jumpAir = AddClipState(sm, "Jump_Air", new Vector3(560, -60, 0));
            AnimatorState jumpFall = AddClipState(sm, "Jump_Fall", new Vector3(560, 0, 0));
            AnimatorState landSoft = AddClipState(sm, "Land_Soft", new Vector3(560, 60, 0));
            AnimatorState takeoff = AddClipState(sm, "Takeoff", new Vector3(820, -120, 0));
            AnimatorState wingOpen = AddClipState(sm, "WingOpen", new Vector3(820, -60, 0));
            AnimatorState fly = sm.AddState("Fly", new Vector3(820, 0, 0));
            fly.motion = MakeFlyTree(c);
            AnimatorState land = AddClipState(sm, "Land", new Vector3(820, 60, 0));
            AnimatorState waterSkim = AddClipState(sm, "WaterSkim", new Vector3(820, 120, 0));
            AnimatorState crash = AddClipState(sm, "Crash", new Vector3(560, 180, 0));
            AnimatorState interact = AddClipState(sm, "Interact", new Vector3(300, -120, 0));
            AnimatorState idleVariant = AddClipState(sm, "Idle_Variant", new Vector3(300, 120, 0));

            // Yer -> zıplama ve etkileşim
            Trigger(ground, jumpStart, "Jump");
            Trigger(ground, interact, "Interact");
            Trigger(ground, idleVariant, "IdleVariant");
            AnimatorStateTransition edgeFall = ground.AddTransition(jumpFall);
            edgeFall.hasExitTime = false;
            edgeFall.duration = 0.1f;
            edgeFall.AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded");
            edgeFall.AddCondition(AnimatorConditionMode.IfNot, 0, "Flying");

            // Zıplama zinciri
            ExitTime(jumpStart, jumpAir, 1f, 0.05f);
            ExitTime(jumpAir, jumpFall, 1f, 0.1f);
            Trigger(jumpFall, landSoft, "LandSoft");
            Trigger(jumpAir, landSoft, "LandSoft");
            ExitTime(landSoft, ground, 0.9f, 0.1f);

            // Kalkış ve kanat açma
            foreach (AnimatorState s in new[] { jumpStart, jumpAir, jumpFall }) Trigger(s, takeoff, "Takeoff");
            foreach (AnimatorState s in new[] { jumpAir, jumpFall }) Trigger(s, wingOpen, "WingOpen");
            ExitTime(takeoff, fly, 0.95f, 0.15f);
            ExitTime(wingOpen, fly, 0.95f, 0.15f);

            // Uçuştan iniş ve sıyırma
            Trigger(fly, land, "Land");
            Trigger(fly, waterSkim, "WaterSkim");
            ExitTime(land, ground, 0.9f, 0.15f);
            ExitTime(waterSkim, fly, 0.95f, 0.1f);

            // Etkileşim ve boşta varyantı biter, yere döner
            ExitTime(interact, ground, 0.95f, 0.1f);
            ExitTime(idleVariant, ground, 0.95f, 0.2f);

            // Kapaklanma: her durumdan; yeniden doğmada yere ya da uçuşa
            AnimatorStateTransition crashIn = sm.AddAnyStateTransition(crash);
            crashIn.hasExitTime = false;
            crashIn.duration = 0.05f;
            crashIn.canTransitionToSelf = false;
            crashIn.AddCondition(AnimatorConditionMode.If, 0, "Crash");

            AnimatorStateTransition crashToFly = crash.AddTransition(fly);
            crashToFly.hasExitTime = false;
            crashToFly.duration = 0.2f;
            crashToFly.AddCondition(AnimatorConditionMode.If, 0, "Flying");

            AnimatorStateTransition crashToGround = crash.AddTransition(ground);
            crashToGround.hasExitTime = false;
            crashToGround.duration = 0.2f;
            crashToGround.AddCondition(AnimatorConditionMode.If, 0, "Grounded");
            crashToGround.AddCondition(AnimatorConditionMode.IfNot, 0, "Flying");
        }

        private static Motion MakeGroundTree(AnimatorController c)
        {
            BlendTree tree = NewTree(c, "Ground", BlendTreeType.Simple1D, "GroundSpeed");
            AddChild1D(tree, Clip("Idle"), 0f);
            AddChild1D(tree, Clip("Walk"), WalkSpeed);
            AddChild1D(tree, Clip("Run"), RunSpeed);
            return tree;
        }

        private static Motion MakeFlyTree(AnimatorController c)
        {
            // x = Pitch (+ burun yukarı), y = Lean (+ sağ)
            BlendTree tree = NewTree(c, "Fly", BlendTreeType.FreeformCartesian2D, "Pitch");
            tree.blendParameterY = "Lean";
            AddChild2D(tree, Clip("Glide"), new Vector2(0f, 0f));
            AddChild2D(tree, Clip("Glide_PitchDown"), new Vector2(-1f, 0f));
            AddChild2D(tree, Clip("Glide_PitchUp"), new Vector2(1f, 0f));
            AddChild2D(tree, Clip("Lean_Left"), new Vector2(0f, -1f));
            AddChild2D(tree, Clip("Lean_Right"), new Vector2(0f, 1f));
            return tree;
        }

        // Katman 2: Brake (ağırlığı sürücü Brake parametresine göre ayarlar)
        private static void BuildBrakeLayer(AnimatorController c)
        {
            AnimatorStateMachine sm = AddLayer(c, "Brake", null, 0f);
            AnimatorState state = sm.AddState("BrakeBlend", new Vector3(300, 0, 0));
            BlendTree tree = NewTree(c, "BrakeBlend", BlendTreeType.Simple1D, "Parachute");
            AddChild1D(tree, Clip("Brake"), 0f);
            AddChild1D(tree, Clip("Parachute"), 1f);
            state.motion = tree;
            sm.defaultState = state;
        }

        // Katman 3: Wings (Flap tetik, Thrust bool)
        private static void BuildWingsLayer(AnimatorController c, AvatarMask mask)
        {
            AnimatorStateMachine sm = AddLayer(c, "Wings", mask, 1f);
            AnimatorState empty = sm.AddState("Empty", new Vector3(300, 0, 0));
            AnimatorState flap = AddClipState(sm, "Flap", new Vector3(560, -60, 0));
            AnimatorState thrust = AddClipState(sm, "Thrust", new Vector3(560, 60, 0));
            sm.defaultState = empty;

            Trigger(empty, flap, "Flap", 0.05f);
            Trigger(thrust, flap, "Flap", 0.05f);
            ExitTime(flap, empty, 0.95f, 0.1f);

            AnimatorStateTransition toThrust = empty.AddTransition(thrust);
            toThrust.hasExitTime = false;
            toThrust.duration = 0.1f;
            toThrust.AddCondition(AnimatorConditionMode.If, 0, "Thrust");

            AnimatorStateTransition fromThrust = thrust.AddTransition(empty);
            fromThrust.hasExitTime = false;
            fromThrust.duration = 0.1f;
            fromThrust.AddCondition(AnimatorConditionMode.IfNot, 0, "Thrust");
        }

        // Katman 4: Head (Carry bool, Talk bool; ikisi birlikteyse Carry kalır)
        private static void BuildHeadLayer(AnimatorController c, AvatarMask mask)
        {
            AnimatorStateMachine sm = AddLayer(c, "Head", mask, 1f);
            AnimatorState empty = sm.AddState("Empty", new Vector3(300, 0, 0));
            AnimatorState carry = sm.AddState("Carry", new Vector3(560, -60, 0)); // Carry klibi FBX'te yok: yer tutucu
            AnimatorState talk = AddClipState(sm, "Talk", new Vector3(560, 60, 0));
            sm.defaultState = empty;

            // Carry önce eklenir: öncelik onun
            AnimatorStateTransition toCarry = empty.AddTransition(carry);
            toCarry.hasExitTime = false;
            toCarry.duration = 0.15f;
            toCarry.AddCondition(AnimatorConditionMode.If, 0, "Carry");

            AnimatorStateTransition toTalk = empty.AddTransition(talk);
            toTalk.hasExitTime = false;
            toTalk.duration = 0.1f;
            toTalk.AddCondition(AnimatorConditionMode.If, 0, "Talk");
            toTalk.AddCondition(AnimatorConditionMode.IfNot, 0, "Carry");

            AnimatorStateTransition fromCarry = carry.AddTransition(empty);
            fromCarry.hasExitTime = false;
            fromCarry.duration = 0.15f;
            fromCarry.AddCondition(AnimatorConditionMode.IfNot, 0, "Carry");

            AnimatorStateTransition talkToCarry = talk.AddTransition(carry);
            talkToCarry.hasExitTime = false;
            talkToCarry.duration = 0.15f;
            talkToCarry.AddCondition(AnimatorConditionMode.If, 0, "Carry");

            AnimatorStateTransition fromTalk = talk.AddTransition(empty);
            fromTalk.hasExitTime = false;
            fromTalk.duration = 0.1f;
            fromTalk.AddCondition(AnimatorConditionMode.IfNot, 0, "Talk");
        }

        // Maskeler
        private static AvatarMask BuildMask(string path, System.Func<string, bool> isActiveName)
        {
            if (AssetDatabase.LoadAssetAtPath<AvatarMask>(path) != null) AssetDatabase.DeleteAsset(path);

            var paths = new List<string>();
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(StorkyFbxPostprocessor.FbxPath);
            if (model != null) CollectPaths(model.transform, "", paths);
            else Debug.LogWarning("[Storky] FBX yüklenemedi, maske boş kuruldu: " + path);

            var mask = new AvatarMask();
            mask.transformCount = paths.Count;
            int active = 0;
            for (int i = 0; i < paths.Count; i++)
            {
                string p = paths[i];
                string leaf = p.Substring(p.LastIndexOf('/') + 1);
                bool on = p.Length > 0 && isActiveName(leaf);
                mask.SetTransformPath(i, p);
                mask.SetTransformActive(i, on);
                if (on) active++;
            }

            // Genel (Generic) rig: insansı vücut bölümleri kapalı
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++)
                mask.SetHumanoidBodyPartActive((AvatarMaskBodyPart)i, false);

            AssetDatabase.CreateAsset(mask, path);
            Debug.Log("[Storky] Maske kuruldu: " + path + " (" + active + "/" + paths.Count + " kemik aktif)");
            return mask;
        }

        private static void CollectPaths(Transform t, string parentPath, List<string> result)
        {
            // Kök kendisi "" yolu ile eklenir; çocuklar köke göre
            bool isRoot = parentPath == "" && result.Count == 0;
            string path = isRoot ? "" : (parentPath.Length == 0 ? t.name : parentPath + "/" + t.name);
            result.Add(path);
            foreach (Transform child in t) CollectPaths(child, path, result);
        }

        // Yardımcılar
        private static AnimatorStateMachine AddLayer(AnimatorController c, string name, AvatarMask mask, float weight)
        {
            c.AddLayer(name);
            AnimatorControllerLayer[] layers = c.layers;
            AnimatorControllerLayer layer = layers[layers.Length - 1];
            layer.blendingMode = AnimatorLayerBlendingMode.Override;
            layer.avatarMask = mask;
            layer.defaultWeight = weight;
            c.layers = layers;
            return layers[layers.Length - 1].stateMachine;
        }

        private static AnimatorState AddClipState(AnimatorStateMachine sm, string name, Vector3 pos)
        {
            AnimatorState state = sm.AddState(name, pos);
            AnimationClip clip = Clip(name);
            if (clip != null) state.motion = clip;
            return state;
        }

        private static BlendTree NewTree(AnimatorController c, string name, BlendTreeType type, string parameter)
        {
            var tree = new BlendTree
            {
                name = name,
                blendType = type,
                blendParameter = parameter,
                useAutomaticThresholds = false
            };
            AssetDatabase.AddObjectToAsset(tree, c);
            return tree;
        }

        private static void AddChild1D(BlendTree tree, AnimationClip clip, float threshold)
        {
            if (clip != null) tree.AddChild(clip, threshold);
        }

        private static void AddChild2D(BlendTree tree, AnimationClip clip, Vector2 position)
        {
            if (clip != null) tree.AddChild(clip, position);
        }

        private static void Trigger(AnimatorState from, AnimatorState to, string trigger, float duration = 0.05f)
        {
            AnimatorStateTransition t = from.AddTransition(to);
            t.hasExitTime = false;
            t.duration = duration;
            t.AddCondition(AnimatorConditionMode.If, 0, trigger);
        }

        private static void ExitTime(AnimatorState from, AnimatorState to, float exitTime, float duration)
        {
            AnimatorStateTransition t = from.AddTransition(to);
            t.hasExitTime = true;
            t.exitTime = exitTime;
            t.duration = duration;
        }
    }
}

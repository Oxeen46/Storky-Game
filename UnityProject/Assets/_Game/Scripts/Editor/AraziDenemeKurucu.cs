using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Storky.Editor
{
    // DENEME (Oturum 28): South Villas'in 250 x 250 m'lik karesini uc gorunusle yan yana kurar.
    // A duz boya (simdiki), B dokulu, C dokulu + tepeli + 3D cim + keskin golge. Secimden sonra silinir.
    public static class AraziDenemeKurucu
    {
        // Yollar ve yerler
        const string sahneYolu = "Assets/_Game/Scenes/Bolgeler/AraziDeneme.unity";
        const string dunyaYolu = "Assets/_Game/Scenes/Dunya.unity";
        const string modelKlasoru = "Assets/_Game/Models/AraziDeneme/AraziDeneme_";
        const string materyalKlasoru = "Assets/_Game/Materials/";
        const string dokuYolu = "Assets/_Game/Textures/ZeminDoku.png";
        const string bolge = "South Villas/";
        static readonly string[] turler = { "Evler", "Agaclar", "Bitki" };
        static readonly Vector2 kareOrtasi = new Vector2(2375f, -375f);
        const float yariBoy = 123f;
        const float merkezZ = 1300f, merkezX = 1150f, aralik = 300f;

        [MenuItem("Storky/Dunya/Arazi denemesini kur")]
        public static string Kur()
        {
            if (Application.isPlaying) return "Play modunda kurulamaz.";
            DokuAyarla();
            Material duz = AssetDatabase.LoadAssetAtPath<Material>(materyalKlasoru + "Dunya.mat");
            Material doku = MateryalAl("DunyaDoku", "Storky/DunyaDoku", duz);
            doku.SetTexture("_Zemin", AssetDatabase.LoadAssetAtPath<Texture>(dokuYolu));
            Material cim = MateryalAl("Cim", "Storky/Cim", duz);

            Scene eski = SceneManager.GetSceneByPath(sahneYolu);
            if (eski.IsValid()) EditorSceneManager.CloseScene(eski, true);
            Scene sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);

            string ozet = Alan(sahne, "A_DuzBoya", "Duz", merkezX - aralik, duz, null, false)
                        + Alan(sahne, "B_Dokulu", "Duz", merkezX, doku, null, false)
                        + Alan(sahne, "C_Hepsi", "Tepeli", merkezX + aralik, doku, cim, true);

            EditorSceneManager.SaveScene(sahne, sahneYolu);
            var liste = EditorBuildSettings.scenes.ToList();
            if (!liste.Any(s => s.path == sahneYolu)) liste.Add(new EditorBuildSettingsScene(sahneYolu, true));
            EditorBuildSettings.scenes = liste.ToArray();
            Scene dunya = SceneManager.GetSceneByPath(dunyaYolu);
            if (dunya.isLoaded) SceneManager.SetActiveScene(dunya);
            AssetDatabase.SaveAssets();
            return ozet;
        }

        // Alan kurma
        static string Alan(Scene sahne, string ad, string model, float x, Material zeminMat, Material cim, bool golge)
        {
            var kok = new GameObject(ad);
            SceneManager.MoveGameObjectToScene(kok, sahne);
            var kaynak = AssetDatabase.LoadAssetAtPath<GameObject>(modelKlasoru + model + ".fbx");
            var arazi = (GameObject)PrefabUtility.InstantiatePrefab(kaynak, kok.transform);
            kok.transform.position = new Vector3(x, 0f, merkezZ);

            MeshCollider zemin = null;
            foreach (var f in arazi.GetComponentsInChildren<MeshFilter>())
            {
                f.GetComponent<MeshRenderer>().sharedMaterial = zeminMat;
                if (f.name.StartsWith("Cizgi")) continue;
                var c = f.gameObject.AddComponent<MeshCollider>();
                c.sharedMesh = f.sharedMesh;
                if (!f.name.StartsWith("Arazi")) continue;
                zemin = c;
                if (cim != null) f.gameObject.AddComponent<CimCizici>().materyal = cim;
            }
            if (golge) kok.AddComponent<DenemeGolge>();
            Physics.SyncTransforms();

            int adet = 0, yok = 0;
            var plan = (JObject)YerlesimPrefabKurucu.PlanAl()["adalar"]["Villamar"];
            foreach (string tur in turler)
            {
                var ust = new GameObject(tur);
                ust.transform.SetParent(kok.transform, false);
                foreach (JArray s in (JArray)plan[bolge + tur])
                {
                    float dx = (float)s[1] - kareOrtasi.x, dz = (float)s[3] - kareOrtasi.y;
                    if (Mathf.Abs(dx) > yariBoy || Mathf.Abs(dz) > yariBoy) continue;
                    var prefab = PrefabBul((string)s[0]);
                    if (prefab == null || !zemin.Raycast(new Ray(new Vector3(x + dx, 300f, merkezZ + dz), Vector3.down), out RaycastHit hit, 400f)) { yok++; continue; }
                    var n = (GameObject)PrefabUtility.InstantiatePrefab(prefab, ust.transform);
                    n.transform.SetPositionAndRotation(hit.point, Quaternion.Euler(0f, (float)s[4], 0f));
                    n.transform.localScale = Vector3.one * (float)s[5];
                    adet++;
                }
            }
            return ad + ": " + adet + " nesne, atlanan " + yok + ", zemin " + zemin.bounds.min.y.ToString("0.0") + ".." + zemin.bounds.max.y.ToString("0.0") + "\n";
        }

        // Yardimcilar
        static readonly Dictionary<string, GameObject> onbellek = new Dictionary<string, GameObject>();
        static GameObject PrefabBul(string ad)
        {
            if (onbellek.TryGetValue(ad, out var p) && p != null) return p;
            foreach (string g in AssetDatabase.FindAssets(ad + " t:Prefab", new[] { "Assets/_Game/Prefabs/Yerlesim" }))
            {
                string yol = AssetDatabase.GUIDToAssetPath(g);
                if (System.IO.Path.GetFileNameWithoutExtension(yol) == ad) p = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            }
            return onbellek[ad] = p;
        }

        static Material MateryalAl(string ad, string shader, Material ornek)
        {
            string yol = materyalKlasoru + ad + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m != null) return m;
            m = new Material(Shader.Find(shader));
            AssetDatabase.CreateAsset(m, yol);
            m.SetTexture("_BaseMap", ornek.GetTexture("_BaseMap"));
            foreach (string o in new[] { "_Kademe", "_KademeKarisim", "_FasetGucu", "_OrtamGucu" })
                if (m.HasProperty(o) && ornek.HasProperty(o)) m.SetFloat(o, ornek.GetFloat(o));
            m.SetColor("_GolgeRengi", ornek.GetColor("_GolgeRengi"));
            return m;
        }

        static void DokuAyarla()
        {
            AssetDatabase.ImportAsset(dokuYolu);
            var i = (TextureImporter)AssetImporter.GetAtPath(dokuYolu);
            var a = new TextureImporterSettings();
            i.ReadTextureSettings(a);
            if (a.textureShape == TextureImporterShape.Texture2DArray) return;
            a.textureShape = TextureImporterShape.Texture2DArray;
            a.flipbookColumns = 1;
            a.flipbookRows = 6;
            a.sRGBTexture = false;
            a.mipmapEnabled = true;
            a.wrapMode = TextureWrapMode.Repeat;
            a.filterMode = FilterMode.Trilinear;
            a.aniso = 8;
            i.SetTextureSettings(a);
            i.maxTextureSize = 4096;
            i.textureCompression = TextureImporterCompression.CompressedHQ;
            i.SaveAndReimport();
        }
    }
}

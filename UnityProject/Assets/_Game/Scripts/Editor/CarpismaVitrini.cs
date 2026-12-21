using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Storky.Editor
{
    // Çarpışma vitrini (Safa, Oturum 36): bütün modeller değil; yalnız sınırı geçemeyenler
    // (Siniflar.csv "KALDI") ve her sınıftan birkaç örnek, ayrı sahnede yan yana.
    // Solda model ve üstünde turuncu çarpışması, sağda yalnız çarpışması. Ağaç tacının yavaşlatma alanı yeşildir.
    // Pencerede her modele işaret ve not konur; Others/Storky-Others/Carpisma/Isaretler.json içine anında yazılır.
    public class CarpismaVitrini : EditorWindow
    {
        // ==================== Ayarlar ====================

        const string sahneYolu = "Assets/_Game/Scenes/CarpismaVitrini.unity";
        const string materyalKlasoru = "Assets/_Game/Materials";
        const float satirGenisligi = 170f;
        static readonly string[] isaretler = { "Tamam", "Çok büyük", "Çok küçük", "Çatı yanlış", "Çıkıntı katı olmasın" };

        // her sınıftan örnek (CarpismaUretici.Sinif sırasıyla)
        static readonly string[] ornekler =
        {
            "Fici01", "MeyveKasasi01", "Koli01", "Masa01", "Bank01", "KucukKaya03", "KusAniti01", "MeydanCesmesi01",
            "BalikTezgahi01", "VillaEv02_Beyaz", "KusEvi02_AcikSari", "BalikciTeknesi01", "FabrikaAnaBina01",
            "SokakLambasi01", "KusLamba01", "CitAhsap01", "YuruyusYoluDuz01", "Elma01",
        };

        class Isaret { public string model, isaret = "", not = ""; }

        // ==================== Durum ====================

        List<string> modeller = new List<string>();
        Dictionary<string, Isaret> kayit = new Dictionary<string, Isaret>();
        Vector2 kaydirma;
        int secili = -1;
        bool yalnizBakilmayan;
        string arama = "";

        [MenuItem("Storky/Dunya/Carpisma vitrini")]
        static void Ac()
        {
            if (SceneManager.GetActiveScene().path != sahneYolu)
            {
                if (!File.Exists(sahneYolu)) Kur();
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                EditorSceneManager.OpenScene(sahneYolu);
            }
            GetWindow<CarpismaVitrini>("Çarpışma vitrini").Yenile();
        }

        // ==================== Sahne kurulumu ====================

        [MenuItem("Storky/Dunya/Carpisma vitrinini yeniden kur")]
        static void KurMenu() { Debug.Log(Kur()); }

        public static string Kur()
        {
            if (SceneManager.GetSceneByPath(sahneYolu).isLoaded) return "Önce vitrin sahnesini kapat (Dunya sahnesini aç), sonra yeniden kur.";
            var olcum = CarpismaOlcum.SinifOku().Values.Where(k => k[4] == "KALDI").Select(k => k[0]).Union(ornekler)
                .Select(CarpismaOlcum.Olc).Where(s => s != null && s.carpismaVar).ToList();
            Scene onceki = SceneManager.GetActiveScene();
            Scene sahne = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            try
            {
                SceneManager.SetActiveScene(sahne);
                Material kati = Materyal("CarpismaKati", new Color(1f, 0.35f, 0.1f, 0.5f)), tac = Materyal("CarpismaTac", new Color(0.2f, 0.9f, 0.3f, 0.25f));

                var isik = new GameObject("Isik").AddComponent<Light>(); isik.type = LightType.Directional; isik.intensity = 1.3f; isik.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.55f, 0.6f, 0.65f);

                var zemin = GameObject.CreatePrimitive(PrimitiveType.Plane); zemin.name = "Zemin"; UnityEngine.Object.DestroyImmediate(zemin.GetComponent<Collider>());
                zemin.transform.position = new Vector3(satirGenisligi / 2f, -0.02f, -200f); zemin.transform.localScale = new Vector3(40f, 1f, 70f);

                // küçükten büyüğe üç boy; her boyda en farklı olanlar önde, ağaçlar sonda
                bool Agac(CarpismaOlcum.Sonuc s) => CarpismaOlcum.PrefabAl(s.model).GetComponentInChildren<AgacTaci>(true) != null;
                int Boy(CarpismaOlcum.Sonuc s) { float b = Mathf.Max(s.boyut.x, s.boyut.z); return b < 3f ? 0 : b < 9f ? 1 : 2; }
                float x = 0f, z = 0f, satirDerinligi = 0f; int grup = -1, sira = 0;
                foreach (var s in olcum.OrderBy(s => Agac(s) ? 1 : 0).ThenBy(Boy).ThenByDescending(s => s.Puan))
                {
                    int g = (Agac(s) ? 10 : 0) + Boy(s); float pay = Boy(s) == 0 ? 1.2f : 3f;
                    float gen = s.boyut.x * 2f + pay * 2f;
                    if (x > 0f && (x + gen > satirGenisligi || g != grup)) { z -= satirDerinligi + (g != grup ? 10f : 3f); x = 0f; satirDerinligi = 0f; }
                    grup = g;
                    Koy(s.model, sira++, new Vector3(x + s.boyut.x / 2f, 0f, z - s.boyut.z / 2f), s.boyut, pay, kati, tac);
                    x += gen; satirDerinligi = Mathf.Max(satirDerinligi, s.boyut.z + 2f);
                }
                EditorSceneManager.SaveScene(sahne, sahneYolu);
                return "Vitrin kuruldu: " + sira + " model.";
            }
            finally
            {
                if (onceki.IsValid()) SceneManager.SetActiveScene(onceki);
                EditorSceneManager.CloseScene(sahne, true);
            }
        }

        static void Koy(string model, int sira, Vector3 yer, Vector3 boyut, float pay, Material kati, Material tac)
        {
            var kok = new GameObject(sira.ToString("000") + " " + model); kok.transform.position = yer;
            var o = (GameObject)PrefabUtility.InstantiatePrefab(CarpismaOlcum.PrefabAl(model), kok.transform);
            // modelin orta noktası yere: pivotu köşede olan modeller komşusuna taşmasın
            var gor = o.GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled).ToList();
            Bounds k = gor[0].bounds; foreach (var r in gor) k.Encapsulate(r.bounds);
            o.transform.position += yer - new Vector3(k.center.x, k.min.y, k.center.z);
            foreach (var c in o.GetComponentsInChildren<MeshCollider>(true))
            {
                if (c.sharedMesh == null) continue;
                for (int i = 0; i < 2; i++)
                {
                    var g = new GameObject(i == 0 ? "UstundeCarpisma" : "YalnizCarpisma"); g.transform.SetParent(kok.transform);
                    g.transform.SetPositionAndRotation(c.transform.position + Vector3.right * (i * (boyut.x + pay)), c.transform.rotation); g.transform.localScale = c.transform.lossyScale;
                    g.AddComponent<MeshFilter>().sharedMesh = c.sharedMesh; g.AddComponent<MeshRenderer>().sharedMaterial = c.isTrigger ? tac : kati;
                }
            }
            var y = new GameObject("Ad"); y.transform.SetParent(kok.transform);
            y.transform.position = yer + new Vector3(0f, boyut.y + 0.3f, -boyut.z / 2f);
            var t = y.AddComponent<TextMesh>(); t.text = model; t.anchor = TextAnchor.LowerCenter; t.fontSize = 60; t.color = Color.black;
            t.characterSize = Mathf.Clamp(boyut.x * 0.012f, 0.025f, 0.25f);
        }

        static Material Materyal(string ad, Color renk)
        {
            string yol = materyalKlasoru + "/" + ad + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(Shader.Find("Storky/CarpismaGoster")); AssetDatabase.CreateAsset(m, yol); }
            m.SetColor("_Renk", renk); return m;
        }

        // ==================== Kayıt ====================

        static string Dosya() => Path.Combine(CarpismaOlcum.Klasor(), "Isaretler.json");
        void Kaydet() => File.WriteAllText(Dosya(), JsonConvert.SerializeObject(kayit.Values.Where(i => i.isaret != "" || i.not != ""), Formatting.Indented), new UTF8Encoding(false));

        void Yenile()
        {
            modeller = SceneManager.GetActiveScene().path != sahneYolu ? new List<string>()
                : SceneManager.GetActiveScene().GetRootGameObjects().Where(g => g.name.Length > 4 && char.IsDigit(g.name[0])).Select(g => g.name).OrderBy(a => a, StringComparer.Ordinal).ToList();
            kayit = File.Exists(Dosya()) ? JsonConvert.DeserializeObject<List<Isaret>>(File.ReadAllText(Dosya())).ToDictionary(i => i.model) : new Dictionary<string, Isaret>();
        }

        // ==================== Pencere ====================

        void OnEnable() { Yenile(); EditorApplication.hierarchyChanged += Yenile; }
        void OnDisable() { EditorApplication.hierarchyChanged -= Yenile; }

        // sahnede tıklanan model pencerede de seçilir
        void OnSelectionChange()
        {
            if (Selection.activeTransform == null) return;
            int i = modeller.IndexOf(Selection.activeTransform.root.name); if (i < 0) return;
            secili = i; Repaint();
        }

        Isaret Al(string ad) { string m = ad.Substring(4); return kayit.TryGetValue(m, out Isaret i) ? i : kayit[m] = new Isaret { model = m }; }

        void Git(int i)
        {
            if (i < 0 || i >= modeller.Count) return;
            secili = i; GUI.FocusControl(null);
            GameObject g = GameObject.Find("/" + modeller[i]); if (g == null) return;
            var r = g.GetComponentsInChildren<MeshRenderer>(); Bounds k = r[0].bounds; foreach (var q in r) k.Encapsulate(q.bounds);
            SceneView s = SceneView.lastActiveSceneView; if (s != null) s.LookAt(k.center, Quaternion.Euler(25f, -20f, 0f), k.extents.magnitude * 1.1f);
        }

        void OnGUI()
        {
            if (modeller.Count == 0) { EditorGUILayout.HelpBox("Vitrin sahnesi açık değil.", MessageType.Info); if (GUILayout.Button("Vitrini aç")) Ac(); return; }

            // Seçili model
            if (secili >= 0 && secili < modeller.Count)
            {
                Isaret s = Al(modeller[secili]);
                GUILayout.Label(s.model + (s.isaret == "" ? "" : "  →  " + s.isaret), EditorStyles.boldLabel);
                foreach (string i in isaretler)
                    if (GUILayout.Button(i, GUILayout.Height(26))) { s.isaret = i; Kaydet(); if (i == isaretler[0]) Git(secili + 1); }
                EditorGUI.BeginChangeCheck();
                GUILayout.Label("Not"); s.not = EditorGUILayout.TextArea(s.not, GUILayout.MinHeight(38));
                if (EditorGUI.EndChangeCheck()) Kaydet();
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("◄ Önceki")) Git(secili - 1);
                if (GUILayout.Button("Sonraki ►")) Git(secili + 1);
            }

            // Liste
            int bakilan = modeller.Count(m => kayit.TryGetValue(m.Substring(4), out Isaret i) && i.isaret != "");
            GUILayout.Label("Bakılan: " + bakilan + " / " + modeller.Count);
            arama = EditorGUILayout.TextField("Ara", arama); yalnizBakilmayan = EditorGUILayout.ToggleLeft("Yalnız bakılmayanlar", yalnizBakilmayan);
            kaydirma = EditorGUILayout.BeginScrollView(kaydirma);
            for (int i = 0; i < modeller.Count; i++)
            {
                string ad = modeller[i].Substring(4); kayit.TryGetValue(ad, out Isaret k); string im = k == null ? "" : k.isaret;
                if (yalnizBakilmayan && im != "" || arama != "" && ad.IndexOf(arama, StringComparison.OrdinalIgnoreCase) < 0) continue;
                GUI.backgroundColor = i == secili ? Color.cyan : im == "" ? Color.white : im == isaretler[0] ? Color.green : new Color(1f, 0.6f, 0.3f);
                if (GUILayout.Button(ad + (im == "" ? "" : "   (" + im + ")"), EditorStyles.miniButton)) Git(i);
            }
            GUI.backgroundColor = Color.white;
            EditorGUILayout.EndScrollView();
        }
    }
}

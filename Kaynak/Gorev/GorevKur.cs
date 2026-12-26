// Dunya sahnesindeki "Gorev" nesnesini kurar: görev akışı, konuşma, ekran yazıları, konma işareti, dalga, kalıplar ve adlı yerler.
// Editörde, Play kapalıyken (önce CizgiRoman/BolumKur.cs):
// unity command script run --file <tam yol>/Kaynak/Gorev/GorevKur.cs --entry GorevKur.Yap --project-path UnityProject
// Yerler "Gorev/Yerler" altındadır. Sahnede oynatılmış yer EZİLMEZ; baştan kurmak için GorevKur.YerleriYenile.
using System.Collections.Generic; using System.Linq; using System.Text; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.UIElements;

public static class GorevKur
{
    // ad, x, z, yön, taban (ışın buradan 2,3 m yukarıdan iner: saçağın altı bulunur; NaN ise en üstten)
    static readonly (string ad, float x, float z, float yon, float taban)[] yerler =
    {
        ("FabrikaOnu", -2620, 362, 0, float.NaN), ("AvluKonma", -2478, 250, 180, float.NaN), ("AvluOmar", -2473.5f, 255.5f, 225, float.NaN),
        ("AvluKundak1", -2482.5f, 256, 180, float.NaN), ("AvluKundak2", -2481.3f, 257, 180, float.NaN), ("AvluKundak3", -2483.6f, 257.2f, 180, float.NaN),
        ("AvluGece", -2478, 246, 0, float.NaN), ("AvluKundak", -2478, 249.2f, 0, float.NaN),
        ("KuleKonma", -2525, 32, 0, 46), ("KuleStorky", -2525, 30.5f, 90, 46), ("KuleKundak1", -2523.2f, 34.2f, 0, 46), ("KuleKundak2", -2522.2f, 32, 0, 46), ("KuleKundak3", -2523.2f, 29.8f, 0, 46),
        ("KuleSimone", -2513, 40, 200, float.NaN),
        ("FabrikaJanice", -2614, 366, 200, float.NaN), ("FabrikaMufettis", -2611.6f, 364.6f, 220, float.NaN), ("FabrikaSimone", -2616, 366.5f, 190, float.NaN),
        ("DaisyStorky", 2173.9f, -70.1f, 315, 1.5f), ("DaisyKundak1", 2171.9f, -69.1f, 315, 1.5f), ("DaisyKundak2", 2167.2f, -70.4f, 315, 2f),
        ("Kapi3", 2889.4f, -200.6f, 0, 15.5f), ("Cati3", 2872.5f, -199, 90, float.NaN),
        ("Kapi4", 2442.5f, 80.2f, 185, 16.8f), ("Kapi5", 2203.4f, -317.9f, 72, 7.4f), ("Kapi6", 2576, -290.6f, 173, 16.8f),
        ("Kapi7a", 2257.8f, -8f, 260, 2.4f), ("Kapi7b", 2222.4f, 82.2f, 65, 8f), ("Kapi7c", 3244.4f, 182f, 161, 12f),
        ("Kapi9", 3021.2f, 230.7f, 270, 55.5f), ("Cati9", 3033, 237.5f, 262, float.NaN),
        // Teslimat panosu ve evleri (kapı yeri: evBilgi.mjs KAPI)
        ("AvluPano", -2470, 259.9f, 180, float.NaN),
        ("Pano01", 2433.9f, 317.6f, 186, 12.4f), ("Pano02", 2637.2f, 220, 170, 19.9f), ("Pano03", 2287.2f, -315.3f, 355, 9.7f), ("Pano04", 2361.9f, -231.9f, 30, 13.7f), ("Pano05", 2472.8f, -8.6f, 357, 17.9f),
        ("Pano06", 2972.2f, -125.3f, 108, 14.1f), ("Pano07", 3001.8f, -127.3f, 285, 12f), ("Pano08", 3273.1f, 185.9f, 174, 7.8f), ("Pano09", 3291.2f, -20.7f, 275, 4.6f),
        ("Pano10", 2161.1f, -153.1f, 312, 1.6f), ("Pano11", 2093.2f, -263.2f, 286, 1.8f), ("Pano12", 2582.4f, -30.8f, 6, 18.5f), ("Pano13", 2607.4f, -33.4f, 6, 18.8f),
    };

    static readonly string[] kaliplar =
    {
        "Karakterler/Omar01", "Karakterler/Janice01", "Karakterler/Simone01", "Karakterler/Mufettis01", "Karakterler/RakipKurye01",
        "Yerlesim/AvciTekne01", "Model/BantKundagi01", "Model/BantKundagi02",
    };

    static readonly StringBuilder rapor = new StringBuilder();

    public static string YerleriYenile()
    {
        Transform y = Object.FindAnyObjectByType<GorevYonetici>().transform.Find("Yerler");
        if (y != null) Object.DestroyImmediate(y.gameObject);
        return Yap();
    }

    public static string Yap()
    {
        rapor.Clear();
        var cr = Object.FindAnyObjectByType<CizgiRoman>();
        var gorev = Object.FindAnyObjectByType<GorevYonetici>();
        if (gorev == null) gorev = new GameObject("Gorev", typeof(UIDocument), typeof(GorevEkrani), typeof(Diyalog), typeof(GorevYonetici)).GetComponent<GorevYonetici>();
        var belge = gorev.GetComponent<UIDocument>();
        belge.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/_Game/Arayuz/PanelAyarlari_Hud.asset");
        belge.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Game/Arayuz/Gorev.uxml");
        belge.sortingOrder = 1;

        var isaret = Parca<KonmaIsareti>(gorev.transform, "KonmaIsareti", Malzeme("KonmaIsareti", "Storky/KonmaIsareti"));
        var dalga = Parca<DalgaTehlikesi>(gorev.transform, "Dalga", Malzeme("Dalga", "Storky/Dalga"));
        var atmosfer = Object.FindAnyObjectByType<Atmosfer>();
        if (atmosfer.GetComponent<GunSaati>() == null) atmosfer.gameObject.AddComponent<GunSaati>();

        Transform ust = gorev.transform.Find("Yerler");
        if (ust == null) { ust = new GameObject("Yerler").transform; ust.SetParent(gorev.transform); }
        Physics.SyncTransforms();
        foreach (var y in yerler)
        {
            Transform t = ust.Find(y.ad);
            if (t == null)
            {
                float bas = float.IsNaN(y.taban) ? 200f : y.taban + 2.3f;
                bool var_ = Physics.Raycast(new Vector3(y.x, bas, y.z), Vector3.down, out RaycastHit h, 260f, ~(1 << 2), QueryTriggerInteraction.Ignore);
                t = new GameObject(y.ad).transform;
                t.SetParent(ust);
                t.SetPositionAndRotation(new Vector3(y.x, var_ ? h.point.y : 0f, y.z), Quaternion.Euler(0f, y.yon, 0f));
                bool dolu = Physics.CheckCapsule(t.position + Vector3.up * 0.45f, t.position + Vector3.up * 1f, 0.3f, ~(1 << 2), QueryTriggerInteraction.Ignore);
                rapor.Append(y.ad + " y" + t.position.y.ToString("0.0") + " " + (var_ ? h.collider.transform.name : "ZEMIN YOK") + (dolu ? " DOLU" : "") + "\n");
            }
        }

        var s = new SerializedObject(gorev);
        s.FindProperty("cizgiRoman").objectReferenceValue = cr;
        s.FindProperty("konmaIsareti").objectReferenceValue = isaret;
        s.FindProperty("dalga").objectReferenceValue = dalga;
        s.FindProperty("yerler").objectReferenceValue = ust;
        s.FindProperty("huzmeMalzemesi").objectReferenceValue = Malzeme("Projektor", "Storky/Projektor");
        s.FindProperty("halkaMalzemesi").objectReferenceValue = Malzeme("ParkurHalkasi", "Storky/ParkurHalkasi");
        Liste(s.FindProperty("bolumler"), AssetDatabase.FindAssets("t:CizgiRomanVerisi", new[] { "Assets/_Game/Veri/CizgiRoman" }).Select(g => (Object)AssetDatabase.LoadAssetAtPath<CizgiRomanVerisi>(AssetDatabase.GUIDToAssetPath(g))).Where(v => v.name != "BosSablon").ToList());
        Liste(s.FindProperty("kaliplar"), kaliplar.Select(Kalip).ToList());
        s.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(gorev.gameObject.scene);
        EditorSceneManager.SaveScene(gorev.gameObject.scene);
        return "kuruldu\n" + rapor;
    }

    static T Parca<T>(Transform ust, string ad, Material mat) where T : Component
    {
        T p = ust.GetComponentInChildren<T>(true);
        if (p == null)
        {
            p = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer), typeof(T)).GetComponent<T>();
            p.transform.SetParent(ust);
        }
        var c = p.GetComponent<MeshRenderer>();
        c.sharedMaterial = mat; c.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; c.receiveShadows = false;
        return p;
    }

    static Material Malzeme(string ad, string golgelendirici)
    {
        string yol = "Assets/_Game/Materials/" + ad + ".mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
        if (m == null) { m = new Material(Shader.Find(golgelendirici)); AssetDatabase.CreateAsset(m, yol); }
        return m;
    }

    static Object Kalip(string yol)
    {
        string ad = yol.Substring(yol.IndexOf('/') + 1);
        string bulunan = yol.StartsWith("Model/") ? AssetDatabase.FindAssets(ad + " t:Model").Select(AssetDatabase.GUIDToAssetPath).FirstOrDefault(p => p.EndsWith("/" + ad + ".fbx")) : "Assets/_Game/Prefabs/" + yol + ".prefab";
        var g = AssetDatabase.LoadAssetAtPath<GameObject>(bulunan);
        if (g == null) rapor.Append("KALIP YOK " + yol + "\n");
        else rapor.Append(ad + " malzeme " + string.Join(",", g.GetComponentsInChildren<Renderer>().SelectMany(r => r.sharedMaterials).Where(m => m != null).Select(m => m.name).Distinct()) + "\n");
        return g;
    }

    static void Liste(SerializedProperty p, List<Object> l)
    {
        p.arraySize = l.Count;
        for (int i = 0; i < l.Count; i++) p.GetArrayElementAtIndex(i).objectReferenceValue = l[i];
    }
}

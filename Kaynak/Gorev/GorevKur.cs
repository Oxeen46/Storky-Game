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
        "Karakterler/Omar01", "Karakterler/Janice01", "Karakterler/Pip01", "Karakterler/Simone01", "Karakterler/Mufettis01", "Karakterler/RakipKurye01", "Karakterler/Edna01", "Karakterler/Alder01",
        "Karakterler/Percy01", "Karakterler/Horoz01", "Karakterler/Ibibik01", "Karakterler/PipKuzen01", "Karakterler/Kaz01", "Karakterler/Marti01", "Karakterler/Marti02",
        "Karakterler/Marti03", "Karakterler/Marti04", "Karakterler/Ordek01", "Karakterler/Guvercin01", "Karakterler/Baykus01", "Karakterler/Serce01", "Karakterler/Calikusu01",
        "Karakterler/Kizilgerdan01", "Karakterler/SivilLeylek01", "Karakterler/SivilLeylek02", "Karakterler/SivilLeylek03", "Karakterler/LeylekIsci01", "Karakterler/Kurye01",
        "Karakterler/ParkAnne01", "Karakterler/KizCocuk01", "Karakterler/ParkCocuk01", "Karakterler/OltaciCocuk01", "Karakterler/Lucia01", "Karakterler/Rossi01",
        "Karakterler/Bianchi01", "Karakterler/Halk001", "Karakterler/Halk002", "Karakterler/Halk003", "Karakterler/Halk005", "Karakterler/Halk012", "Karakterler/Halk013",
        "Karakterler/Halk014", "Karakterler/Halk015", "Karakterler/Halk016", "Karakterler/Halk017", "Karakterler/Halk018", "Karakterler/Halk019", "Karakterler/Halk020",
        "Yerlesim/AvciTekne01", "Yerlesim/AgYigini01", "Yerlesim/BalonKirmizi01", "Yerlesim/BalonMavi01", "Yerlesim/BalonSari01", "Yerlesim/BayrakDirek01",
        "Yerlesim/BebekBalonu01", "Yerlesim/BuyukX01", "Yerlesim/DartTahtasi01", "Yerlesim/DevElma01", "Yerlesim/DevTop01", "Yerlesim/ElArabasi01",
        "Yerlesim/Emzik01", "Yerlesim/Emzik02", "Yerlesim/Emzik03", "Yerlesim/EskiSandik01", "Yerlesim/FizzberrySisesi01", "Yerlesim/Hamak01", "Yerlesim/HaritaParcasi01",
        "Yerlesim/Kale01", "Yerlesim/KemerKapagi01", "Yerlesim/Koli01", "Yerlesim/Limon01", "Yerlesim/MeyveKasasi01", "Yerlesim/OrdekYavrusu01",
        "Yerlesim/PaketYigini01", "Yerlesim/PostaKutusu03", "Yerlesim/ElIlani01", "Yerlesim/Palet01", "Yerlesim/Parasut01", "Yerlesim/PipBayragi01", "Yerlesim/SamandiraKirmizi01", "Yerlesim/SamandiraSari01",
        "Yerlesim/Sezlong01", "Yerlesim/TabloCercevesi01", "Yerlesim/Tablo01", "Yerlesim/Tablo02", "Yerlesim/Tablo03", "Yerlesim/Tablo04", "Yerlesim/Foto01", "Yerlesim/Foto02", "Yerlesim/Foto03", "Yerlesim/KirmiziKundak", "Yerlesim/MaviKundak",
        "Model/BantKundagi01", "Model/BantKundagi02", "Model/KaleciMaket01", "Model/OrdekKanadi01", "Model/Mesale01",
        "Model/KanyonParkuru01", "Model/KanyonParkuru02", "Model/KanyonParkuru03", "Model/KanyonParkuru04", "Model/KanyonParkuru05", "Model/KanyonParkuru06",
        "Model/KanyonParkuru07", "Model/KanyonParkuru08", "Model/KanyonParkuru09", "Model/KanyonParkuru10", "Model/KanyonParkuru11", "Model/KanyonParkuru12",
        "Model/KoridorSutun01", "Model/KoridorSutun02", "Model/KoridorDuvar01", "Model/KoridorKemer01", "Model/KoridorSal01", "Model/KoridorKapi01",
    };
    // Sonların şapka süsleri (1-4)
    static readonly string[] sapkaSusleri = { "SapkaMonokl01", "SapkaAltinTuy01", "SapkaUcTuy01", "SapkaKagitLeylek01" };

    static readonly StringBuilder rapor = new StringBuilder();

    public static string YerleriYenile()
    {
        Transform y = Object.FindAnyObjectByType<GorevYonetici>().transform.Find("Yerler");
        if (y != null) Object.DestroyImmediate(y.gameObject);
        return Yap();
    }

    // Villamar kliniği: sıradan bir dükkânın kapısına tabela ve posta kutusu (evin yeri ve yönü; eşyalar evin ekseninde)
    static void KlinikKur(Transform ust)
    {
        Transform eski = ust.Find("Klinik"); if (eski != null) Object.DestroyImmediate(eski.gameObject);
        var k = new GameObject("Klinik").transform; k.SetParent(ust, false); k.SetPositionAndRotation(new Vector3(2493.8f, 18.5f, 31.2f), Quaternion.Euler(0, 259, 0));
        foreach (var (ad, yer) in new[] { ("KlinikTabelasi01", new Vector3(0, 3.78f, 5.6f)), ("KlinikPostaKutusu01", new Vector3(1.7f, 0, 6.1f)) })
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Yerlesim/" + ad + ".prefab"), k); g.transform.localPosition = yer; g.transform.localRotation = Quaternion.identity;
        }
    }

    // Sergilerin çerçeveli resimleri (resimleri PanelCekimi "Resimler" çeker)
    static void ResimleriKur()
    {
        foreach (string ad in new[] { "Tablo01", "Tablo02", "Tablo03", "Tablo04", "Foto01", "Foto02", "Foto03" })
        {
            var doku = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Game/Textures/Resimler/" + ad + ".png"); if (doku == null) { rapor.Append("resim yok: " + ad + "; "); continue; }
            string yol = "Assets/_Game/Materials/Resimler/" + ad + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { System.IO.Directory.CreateDirectory("Assets/_Game/Materials/Resimler"); AssetDatabase.Refresh(); m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, yol); }
            m.SetTexture("_BaseMap", doku); m.SetFloat("_Smoothness", 0.1f); m.SetFloat("_Cull", 0); EditorUtility.SetDirty(m);
            var g = new GameObject(ad); var c = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Yerlesim/TabloCercevesi01.prefab"), g.transform); c.transform.localPosition = Vector3.zero;
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Resim"; Object.DestroyImmediate(q.GetComponent<Collider>()); q.transform.SetParent(g.transform, false); q.transform.localRotation = Quaternion.Euler(0, 180, 0); q.transform.localScale = new Vector3(2.62f, 1.62f, 1); q.GetComponent<Renderer>().sharedMaterial = m;
            PrefabUtility.SaveAsPrefabAsset(g, "Assets/_Game/Prefabs/Yerlesim/" + ad + ".prefab"); Object.DestroyImmediate(g);
        }
    }

    // Görev 2: Baby Basket'ın kapı önünde yatan el ilanı (yazısının üstü ileri bakar)
    static void ElIlaniKur()
    {
        const string yol = "Assets/_Game/Prefabs/Yerlesim/ElIlani01.prefab", malYolu = "Assets/_Game/Materials/Resimler/ElIlani01.mat";
        var doku = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Game/Textures/Resimler/ElIlani01.png"); if (doku == null) { rapor.Append("resim yok: ElIlani01; "); return; }
        var m = AssetDatabase.LoadAssetAtPath<Material>(malYolu); if (m == null) { m = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(m, malYolu); }
        m.SetTexture("_BaseMap", doku); m.SetFloat("_Smoothness", 0.1f); m.SetFloat("_Cull", 0); EditorUtility.SetDirty(m);
        var g = new GameObject("ElIlani01"); var q = GameObject.CreatePrimitive(PrimitiveType.Quad); q.name = "Kagit"; Object.DestroyImmediate(q.GetComponent<Collider>()); q.transform.SetParent(g.transform, false);
        q.transform.localPosition = new Vector3(0f, 0.035f, 0f); q.transform.localRotation = Quaternion.Euler(87f, 0f, 0f); q.transform.localScale = new Vector3(0.65f, 0.87f, 1f); q.GetComponent<Renderer>().sharedMaterial = m;
        PrefabUtility.SaveAsPrefabAsset(g, yol); Object.DestroyImmediate(g);
    }

    public static string Yap()
    {
        rapor.Clear(); ResimleriKur(); ElIlaniKur();
        var cr = Object.FindAnyObjectByType<CizgiRoman>();
        var gorev = Object.FindAnyObjectByType<GorevYonetici>();
        if (gorev == null) gorev = new GameObject("Gorev", typeof(UIDocument), typeof(GorevEkrani), typeof(Diyalog), typeof(GorevKartlari), typeof(GorevYonetici)).GetComponent<GorevYonetici>();
        var belge = gorev.GetComponent<UIDocument>();
        belge.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/_Game/Arayuz/PanelAyarlari_Hud.asset");
        belge.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Game/Arayuz/Gorev.uxml");
        belge.sortingOrder = 1;

        // Konuşanların yüzleri (PanelCekimi "Yuz_<Ad>" çeker)
        var es = new SerializedObject(gorev.GetComponent<GorevEkrani>());
        Liste(es.FindProperty("yuzler"), AssetDatabase.FindAssets("Yuz_ t:Texture2D", new[] { "Assets/_Game/Textures/CizgiRoman" }).Select(g => (Object)AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(g))).ToList());
        es.ApplyModifiedPropertiesWithoutUndo();

        var kart = gorev.GetComponent<GorevKartlari>();
        if (kart == null) kart = gorev.gameObject.AddComponent<GorevKartlari>();
        var ks = new SerializedObject(kart);
        ks.FindProperty("kartAgaci").objectReferenceValue = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Game/Arayuz/GorevKart.uxml");
        ks.FindProperty("panel").objectReferenceValue = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/_Game/Arayuz/PanelAyarlari.asset");
        ks.ApplyModifiedPropertiesWithoutUndo();
        SeritliKundak("KirmiziKundak", new Color(0.86f, 0.2f, 0.18f));
        SeritliKundak("MaviKundak", new Color(0.16f, 0.4f, 0.85f));

        // Storky'nin sonlarda aldığı asistan şapkası
        var model = Object.FindAnyObjectByType<LeylekModel>();
        Undo.RecordObject(model, "Gorev");
        model.asistanKalibi = Kalip("Yerlesim/AsistanSapkasi01") as GameObject;
        model.sapkaSusleri = sapkaSusleri.Select(a => Kalip("Yerlesim/" + a) as GameObject).ToArray();
        model.sapkaYeri = new Vector3(0f, 1.045f, 0.063f);
        EditorUtility.SetDirty(model);
        PrefabUtility.RecordPrefabInstancePropertyModifications(model);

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

        KlinikKur(gorev.transform);
        var s = new SerializedObject(gorev);
        s.FindProperty("cizgiRoman").objectReferenceValue = cr;
        s.FindProperty("konmaIsareti").objectReferenceValue = isaret;
        s.FindProperty("dalga").objectReferenceValue = dalga;
        s.FindProperty("yerler").objectReferenceValue = ust;
        s.FindProperty("huzmeMalzemesi").objectReferenceValue = Malzeme("Projektor", "Storky/Projektor");
        s.FindProperty("halkaMalzemesi").objectReferenceValue = Malzeme("ParkurHalkasi", "Storky/ParkurHalkasi");
        s.FindProperty("golgeMalzemesi").objectReferenceValue = Malzeme("SuGolgesi", "Storky/SuGolgesi");
        s.FindProperty("yagmurMalzemesi").objectReferenceValue = Malzeme("Yagmur", "Storky/Yagmur");
        Liste(s.FindProperty("bolumler"), AssetDatabase.FindAssets("t:CizgiRomanVerisi", new[] { "Assets/_Game/Veri/CizgiRoman" }).Select(g => (Object)AssetDatabase.LoadAssetAtPath<CizgiRomanVerisi>(AssetDatabase.GUIDToAssetPath(g))).Where(v => v.name != "BosSablon").ToList());
        Liste(s.FindProperty("kaliplar"), kaliplar.Select(Kalip).ToList());
        s.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(gorev.gameObject.scene);
        EditorSceneManager.SaveScene(gorev.gameObject.scene);
        return "kuruldu\n" + rapor;
    }

    // Görev 7'nin iki kundağı: bant kundağının beline renkli kurdele
    static void SeritliKundak(string ad, Color renk)
    {
        string yol = "Assets/_Game/Prefabs/Yerlesim/" + ad + ".prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(yol) != null) return;
        string malYolu = "Assets/_Game/Materials/" + ad + ".mat";
        var mal = AssetDatabase.LoadAssetAtPath<Material>(malYolu);
        if (mal == null)
        {
            mal = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = renk };
            mal.SetFloat("_Smoothness", 0.15f);
            AssetDatabase.CreateAsset(mal, malYolu);
        }
        var kok = new GameObject(ad);
        var govde = (GameObject)PrefabUtility.InstantiatePrefab(Kalip("Model/BantKundagi01"), kok.transform);
        govde.transform.localPosition = Vector3.zero;
        Bounds b = govde.GetComponentInChildren<Renderer>().bounds;
        rapor.Append(ad + " kundak " + b.size + " orta " + b.center + "\n");
        // Uzun eksene dik iki ince halka
        bool x = b.size.x > b.size.z;
        foreach (float u in new[] { -0.17f, 0.17f })
        {
            var h = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            h.name = "Serit";
            Object.DestroyImmediate(h.GetComponent<Collider>());
            h.transform.SetParent(kok.transform, false);
            float boy = x ? b.size.x : b.size.z, en = x ? b.size.z : b.size.x;
            h.transform.localPosition = b.center + (x ? Vector3.right : Vector3.forward) * boy * u;
            h.transform.localRotation = x ? Quaternion.Euler(0f, 0f, 90f) : Quaternion.Euler(90f, 0f, 0f);
            h.transform.localScale = x ? new Vector3(b.size.y * 1.04f, boy * 0.04f, en * 1.04f) : new Vector3(en * 1.04f, boy * 0.04f, b.size.y * 1.04f);
            h.GetComponent<Renderer>().sharedMaterial = mal;
        }
        PrefabUtility.SaveAsPrefabAsset(kok, yol);
        Object.DestroyImmediate(kok);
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

// Çizgi roman bölümlerini (sayfa düzeni, balon yerleri) ve Dunya sahnesindeki CizgiRoman nesnesini kurar. Editörde, Play kapalıyken:
// unity command script run --file <tam yol>/Kaynak/CizgiRoman/BolumKur.cs --entry BolumKur.Yap --project-path UnityProject
// Panel görüntüleri Textures/CizgiRoman/<ad>.png'dir; PanelCekimi.cs çeker. Görüntüsü olmayan panel gri örnek çizilir.
using System.Collections.Generic; using System.IO; using System.Linq; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.UIElements;
using V = CizgiRomanVerisi; using T = CizgiRomanVerisi.YaziTuru;

public static class BolumKur
{
    const string veriYolu = "Assets/_Game/Veri/CizgiRoman/", resimYolu = "Assets/_Game/Textures/CizgiRoman/";

    // Sayfa satırlardan, satır panellerden oluşur; boy ve en yüzdedir (satırlar ve bir satırın panelleri 100'e tamamlanır).
    // Ses yazısı öncekiyle aynı basışta gelir, balon kendi basışını bekler. Kısaltmalar: Y = yazı (panele göre yeri, kuyruğun ucu), P = panel, R = satır, S = sayfa
    static V.Yazi Y(T tur, string metin, float x, float y, float kx = 0.5f, float ky = 0.5f, float en = 340, float egim = 0, float boyut = 0) =>
        new V.Yazi { tur = tur, metin = metin, yer = new Vector2(x, y), kuyruk = new Vector2(kx, ky), genislik = en, egim = egim, boyut = boyut, birlikte = tur == T.Ses };
    static V.Panel P(string ad, float en, params V.Yazi[] yazilar) =>
        new V.Panel { ad = ad, yer = new Rect(0, 0, en, 0), resim = Resim(ad), yazilar = yazilar, kayma = new Vector2(0.03f, -0.02f) };
    static V.Panel Canli(float en, params V.Yazi[] yazilar) => new V.Panel { ad = "Oyun", canli = true, yer = new Rect(0, 0, en, 0), yazilar = yazilar };
    static (float boy, V.Panel[] p) R(float boy, params V.Panel[] p) => (boy, p);
    static V.Sayfa S(params (float boy, V.Panel[] p)[] satirlar)
    {
        const float sol = 44, ust = 40, en = 1832, boy = 996, araX = 24, araY = 26;
        float y = ust;
        foreach (var s in satirlar)
        {
            float h = Mathf.Round((boy - araY * (satirlar.Length - 1)) * s.boy / 100), x = sol;
            foreach (var p in s.p)
            {
                float w = Mathf.Round((en - araX * (s.p.Length - 1)) * p.yer.width / 100);
                p.yer = new Rect(x, y, w, h);
                x += w + araX;
            }
            y += h + araY;
        }
        return new V.Sayfa { paneller = satirlar.SelectMany(s => s.p).ToArray() };
    }

    // Açılıştaki siyah ekran yazıları
    static readonly Dictionary<string, string[]> perdeler = new Dictionary<string, string[]> { ["Acilis"] = new[] { "cr.acilis.perde1", "cr.acilis.perde2" } };

    // Bölümler
    static readonly Dictionary<string, System.Func<V.Sayfa[]>> bolumler = new Dictionary<string, System.Func<V.Sayfa[]>>
    {
        ["BosSablon"] = () => new[]
        {
            S(R(50, Canli(60, Y(T.Anlatici, "cr.sablon.anlatici", 0.24f, 0.1f, en: 420)),
                    P("", 40, Y(T.Konusma, "cr.sablon.konusma", 0.36f, 0.2f, 0.25f, 0.75f), Y(T.Konusma, "cr.sablon.cevap", 0.64f, 0.52f, 0.8f, 0.95f))),
              R(50, P("", 35, Y(T.Bagirma, "cr.sablon.bagirma", 0.5f, 0.3f, 0.35f, 0.8f)),
                    P("", 65, Y(T.Ses, "cr.sablon.ses", 0.5f, 0.45f, en: 900, egim: -9, boyut: 210)))),
            S(R(100, P("", 31, Y(T.Anlatici, "cr.sablon.sayfa2", 0.5f, 0.07f)),
                     Canli(69, Y(T.Anlatici, "cr.sablon.canli", 0.5f, 0.93f, en: 620)))),
        },
        ["Acilis"] = () => new[]
        {
            S(R(55, P("Acilis_01", 100, Y(T.Anlatici, "cr.acilis.1", 0.14f, 0.09f))),
              R(45, P("Acilis_02", 34), P("Acilis_03", 33), P("Acilis_04", 33, Y(T.Konusma, "cr.acilis.2", 0.72f, 0.16f, 0.5f, 0.42f, 220)))),
            S(R(50, P("Acilis_05", 60, Y(T.Konusma, "cr.acilis.3", 0.45f, 0.15f, 0.70f, 0.47f, 300)), P("Acilis_06", 40, Y(T.Ses, "cr.acilis.4ses", 0.8f, 0.24f, egim: 8, boyut: 130))),
              R(50, P("Acilis_07", 45, Y(T.Konusma, "cr.acilis.5", 0.17f, 0.13f, 0.35f, 0.24f, 200), Y(T.Konusma, "cr.acilis.6", 0.30f, 0.85f, 0.38f, 0.36f, 400)),
                    P("Acilis_08", 55, Y(T.Konusma, "cr.acilis.7", 0.74f, 0.2f, 0.58f, 0.44f, 300)))),
            S(R(42, P("Acilis_09", 38, Y(T.Konusma, "cr.acilis.8", 0.75f, 0.22f, 0.51f, 0.47f, 270)), P("Acilis_10", 62, Y(T.Anlatici, "cr.acilis.9", 0.31f, 0.11f, en: 620))),
              R(58, P("Acilis_11", 100, Y(T.Anlatici, "cr.acilis.10", 0.88f, 0.9f)))),
            S(R(38, P("Acilis_12", 45), P("Acilis_13", 55, Y(T.Tabela, "cr.acilis.11", 0.28f, 0.76f, en: 700))),
              R(62, P("Acilis_14", 45), P("Acilis_15", 55, Y(T.Logo, "cr.acilis.12", 0.5f, 0.22f, en: 1000)))),
            S(R(50, P("Acilis_16", 56, Y(T.Ses, "cr.acilis.13ses", 0.42f, 0.14f, en: 900, egim: -5, boyut: 92)), P("Acilis_17", 44)),
              R(50, P("Acilis_18", 44, Y(T.Anlatici, "cr.acilis.14", 0.24f, 0.11f)),
                    P("Acilis_19", 56, Y(T.Anlatici, "cr.acilis.15", 0.22f, 0.11f, en: 420), Y(T.Anlatici, "cr.acilis.16", 0.74f, 0.89f, en: 460)))),
            S(R(50, P("Acilis_20", 50, Y(T.Ses, "cr.acilis.17ses", 0.27f, 0.76f, egim: -10, boyut: 100)), P("Acilis_21", 50, Y(T.Mektup, "cr.acilis.18", 0.5f, 0.52f, en: 620))),
              R(50, Canli(100))),
        },
        ["M1_Tur"] = () => new[]
        {
            S(R(50, Canli(44), P("M1_01", 56, Y(T.Konusma, "cr.m1.1", 0.27f, 0.17f, 0.4f, 0.42f, 360))),
              R(50, P("M1_02", 56, Y(T.Konusma, "cr.m1.2", 0.28f, 0.17f, 0.4f, 0.42f, 360)), P("M1_03", 44, Y(T.Ses, "cr.m1.3", 0.78f, 0.2f, boyut: 130)))),
            S(R(46, P("M1_04", 100, Y(T.Konusma, "cr.m1.4", 0.34f, 0.16f, 0.56f, 0.45f, 460), Y(T.Konusma, "cr.m1.5", 0.80f, 0.16f, 0.625f, 0.45f, 480))),
              R(54, P("M1_05", 60, Y(T.Tabela, "cr.m1.6", 0.27f, 0.87f, en: 700, boyut: 64), Y(T.Ses, "cr.m1.6ses", 0.62f, 0.15f, en: 900, egim: -6, boyut: 96)), P("M1_06", 40))),
            S(R(50, P("M1_07", 58, Y(T.Konusma, "cr.m1.7", 0.72f, 0.17f, 0.6f, 0.45f, 460), Y(T.Ses, "cr.m1.7ses", 0.2f, 0.24f, egim: -10, boyut: 90)), P("M1_08", 42, Y(T.Ses, "cr.m1.8ses", 0.3f, 0.2f, egim: -8, boyut: 100))),
              R(50, P("M1_09", 100, Y(T.Konusma, "cr.m1.9", 0.76f, 0.2f, 0.585f, 0.48f, 480)))),
            S(R(50, P("M1_10", 56, Y(T.Konusma, "cr.m1.10", 0.27f, 0.17f, 0.4f, 0.42f, 400)), P("M1_11", 44, Y(T.Ses, "cr.m1.11ses", 0.74f, 0.18f, egim: 7, boyut: 110))),
              R(50, P("M1_12", 42, Y(T.Konusma, "cr.m1.12", 0.21f, 0.15f, 0.36f, 0.42f, 220)), Canli(58))),
        },
    };

    // Panelin çekileceği boy (2 kat keskinlik); PanelCekimi.cs aynı oranı kullanır
    static Texture2D Resim(string ad) => ad == "" ? null : AssetDatabase.LoadAssetAtPath<Texture2D>(resimYolu + ad + ".png");

    public static string Yap()
    {
        Directory.CreateDirectory(veriYolu); Directory.CreateDirectory(resimYolu);
        AssetDatabase.Refresh();
        foreach (string yol in Directory.GetFiles(resimYolu, "*.png"))
        {
            var a = (TextureImporter)AssetImporter.GetAtPath(yol.Replace('\\', '/'));
            if (a.mipmapEnabled == false && a.maxTextureSize == 2048 && a.npotScale == TextureImporterNPOTScale.None) continue;
            a.mipmapEnabled = false; a.npotScale = TextureImporterNPOTScale.None; a.maxTextureSize = 2048; a.wrapMode = TextureWrapMode.Clamp;
            a.textureCompression = TextureImporterCompression.CompressedHQ; a.SaveAndReimport();
        }
        var veriler = new List<V>();
        foreach (var b in bolumler)
        {
            string yol = veriYolu + b.Key + ".asset";
            var v = AssetDatabase.LoadAssetAtPath<V>(yol);
            if (v == null) { v = ScriptableObject.CreateInstance<V>(); AssetDatabase.CreateAsset(v, yol); }
            v.sayfalar = b.Value();
            v.perde = perdeler.TryGetValue(b.Key, out var perde) ? perde : new string[0];
            EditorUtility.SetDirty(v); veriler.Add(v);
        }
        const string matYolu = "Assets/_Game/Materials/CizgiRoman.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(matYolu);
        if (mat == null) { mat = new Material(Shader.Find("Storky/CizgiRoman")); AssetDatabase.CreateAsset(mat, matYolu); }

        var cr = Object.FindAnyObjectByType<CizgiRoman>();
        if (cr == null) cr = new GameObject("CizgiRoman", typeof(UIDocument), typeof(CizgiRoman)).GetComponent<CizgiRoman>();
        var belge = cr.GetComponent<UIDocument>();
        belge.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/_Game/Arayuz/PanelAyarlari.asset");
        belge.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Game/Arayuz/CizgiRoman.uxml");
        belge.sortingOrder = 5;
        var s = new SerializedObject(cr);
        s.FindProperty("murekkep").objectReferenceValue = mat;
        var d = s.FindProperty("denemeler"); d.arraySize = veriler.Count;
        for (int i = 0; i < veriler.Count; i++) d.GetArrayElementAtIndex(i).objectReferenceValue = veriler[i];
        s.ApplyModifiedPropertiesWithoutUndo();
        GorevNesnesi(cr, veriler);
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(cr.gameObject.scene);
        EditorSceneManager.SaveScene(cr.gameObject.scene);
        return "kuruldu: " + string.Join(", ", bolumler.Keys);
    }

    // Dunya'daki "Gorev" nesnesi: görev akışı, konuşma, ekran yazıları ve konma işareti
    static void GorevNesnesi(CizgiRoman cr, List<V> veriler)
    {
        const string matYolu = "Assets/_Game/Materials/KonmaIsareti.mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(matYolu);
        if (mat == null) { mat = new Material(Shader.Find("Storky/KonmaIsareti")); AssetDatabase.CreateAsset(mat, matYolu); }
        var gorev = Object.FindAnyObjectByType<GorevYonetici>();
        if (gorev == null) gorev = new GameObject("Gorev", typeof(UIDocument), typeof(GorevEkrani), typeof(Diyalog), typeof(GorevYonetici)).GetComponent<GorevYonetici>();
        var belge = gorev.GetComponent<UIDocument>();
        belge.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/_Game/Arayuz/PanelAyarlari_Hud.asset");
        belge.visualTreeAsset = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Assets/_Game/Arayuz/Gorev.uxml");
        belge.sortingOrder = 1;
        var isaret = gorev.GetComponentInChildren<KonmaIsareti>(true);
        if (isaret == null)
        {
            isaret = new GameObject("KonmaIsareti", typeof(MeshFilter), typeof(MeshRenderer), typeof(KonmaIsareti)).GetComponent<KonmaIsareti>();
            isaret.transform.SetParent(gorev.transform);
        }
        var cizici = isaret.GetComponent<MeshRenderer>();
        cizici.sharedMaterial = mat; cizici.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; cizici.receiveShadows = false;
        var s = new SerializedObject(gorev);
        s.FindProperty("cizgiRoman").objectReferenceValue = cr;
        s.FindProperty("acilis").objectReferenceValue = veriler.First(v => v.name == "Acilis");
        s.FindProperty("janiceTuru").objectReferenceValue = veriler.First(v => v.name == "M1_Tur");
        s.FindProperty("konmaIsareti").objectReferenceValue = isaret;
        s.ApplyModifiedPropertiesWithoutUndo();
    }
}

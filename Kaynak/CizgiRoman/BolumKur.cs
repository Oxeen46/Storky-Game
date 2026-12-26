// Çizgi roman bölümlerini (sayfa düzeni, balon yerleri) ve Dunya sahnesindeki CizgiRoman nesnesini kurar. Editörde, Play kapalıyken:
// unity command script run --file <tam yol>/Kaynak/CizgiRoman/BolumKur.cs --entry BolumKur.Yap --project-path UnityProject
// Panel görüntüleri Textures/CizgiRoman/<ad>.png'dir; PanelCekimi.cs çeker. Görüntüsü olmayan panel gri örnek çizilir.
using System.Collections.Generic; using System.IO; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.UIElements;
using V = CizgiRomanVerisi; using T = CizgiRomanVerisi.YaziTuru;

public static class BolumKur
{
    const string veriYolu = "Assets/_Game/Veri/CizgiRoman/", resimYolu = "Assets/_Game/Textures/CizgiRoman/";

    // Yazım kısaltmaları: Y = yazı, P = panel (sol, üst, genişlik, yükseklik)
    static V.Yazi Y(T tur, string metin, float x, float y, float kx = 0.5f, float ky = 0.5f, float en = 340, float egim = 0, float boyut = 0) =>
        new V.Yazi { tur = tur, metin = metin, yer = new Vector2(x, y), kuyruk = new Vector2(kx, ky), genislik = en, egim = egim, boyut = boyut };
    static V.Panel P(string ad, float x, float y, float en, float boy, params V.Yazi[] yazilar) =>
        new V.Panel { ad = ad, yer = new Rect(x, y, en, boy), resim = Resim(ad), yazilar = yazilar, kayma = new Vector2(0.03f, -0.02f) };
    static V.Panel Canli(float x, float y, float en, float boy, params V.Yazi[] yazilar) =>
        new V.Panel { ad = "Oyun", canli = true, yer = new Rect(x, y, en, boy), yazilar = yazilar };
    static V.Sayfa S(params V.Panel[] p) => new V.Sayfa { paneller = p };

    // Bölümler
    static readonly Dictionary<string, System.Func<V.Sayfa[]>> bolumler = new Dictionary<string, System.Func<V.Sayfa[]>>
    {
        ["BosSablon"] = () => new[]
        {
            S(P("", 44, 40, 1080, 480, Y(T.Anlatici, "cr.sablon.anlatici", 0.24f, 0.1f, en: 420)),
              P("", 1148, 40, 728, 480, Y(T.Konusma, "cr.sablon.konusma", 0.36f, 0.2f, 0.25f, 0.75f), Y(T.Konusma, "cr.sablon.cevap", 0.64f, 0.52f, 0.8f, 0.95f)),
              P("", 44, 546, 640, 490, Y(T.Bagirma, "cr.sablon.bagirma", 0.5f, 0.3f, 0.35f, 0.8f)),
              P("", 708, 546, 1168, 490, Y(T.Ses, "cr.sablon.ses", 0.5f, 0.45f, en: 900, egim: -9, boyut: 170))),
            S(P("", 44, 40, 560, 996, Y(T.Anlatici, "cr.sablon.sayfa2", 0.5f, 0.07f)),
              Canli(628, 40, 1248, 996, Y(T.Anlatici, "cr.sablon.canli", 0.5f, 0.93f, en: 620))),
        },
        ["Acilis"] = () => new[]
        {
            S(P("Acilis_1", 44, 40, 1130, 480, Y(T.Anlatici, "cr.acilis.1", 0.17f, 0.1f)),
              P("Acilis_2", 1198, 40, 678, 480, Y(T.Konusma, "cr.acilis.2", 0.74f, 0.17f, 0.54f, 0.5f, 270)),
              P("Acilis_3", 44, 546, 678, 490, Y(T.Konusma, "cr.acilis.3", 0.25f, 0.2f, 0.56f, 0.4f, 260)),
              P("Acilis_4", 746, 546, 1130, 490, Y(T.Anlatici, "cr.acilis.4", 0.27f, 0.1f, en: 560), Y(T.Ses, "cr.acilis.4ses", 0.2f, 0.72f, en: 500, egim: -12))),
            S(P("Acilis_5", 44, 40, 760, 480, Y(T.Anlatici, "cr.acilis.5", 0.5f, 0.88f)),
              P("Acilis_6", 828, 40, 1048, 480, Y(T.Logo, "anaMenu.ad", 0.5f, 0.78f, en: 1000, egim: -4)),
              P("Acilis_7", 44, 546, 760, 490, Y(T.Ses, "cr.acilis.7", 0.5f, 0.9f, en: 760, egim: -5, boyut: 58)),
              Canli(828, 546, 1048, 490)),
        },
        ["M1_Tur"] = () => new[]
        {
            S(P("M1_1", 44, 40, 800, 480, Y(T.Konusma, "cr.m1.1", 0.52f, 0.11f, 0.41f, 0.5f, 520)),
              P("M1_2", 868, 40, 1008, 480, Y(T.Konusma, "cr.m1.2", 0.46f, 0.13f, 0.41f, 0.5f, 460)),
              P("M1_3", 44, 546, 620, 490, Y(T.Konusma, "cr.m1.3", 0.64f, 0.14f, 0.56f, 0.44f, 400)),
              P("M1_4", 688, 546, 330, 490, Y(T.Ses, "cr.m1.4ses", 0.5f, 0.14f, en: 400, egim: -8, boyut: 72)),
              P("M1_5", 1042, 546, 400, 490, Y(T.Konusma, "cr.m1.5", 0.5f, 0.86f, -0.05f, 0.5f, 310)),
              Canli(1466, 546, 410, 490)),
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
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(cr.gameObject.scene);
        EditorSceneManager.SaveScene(cr.gameObject.scene);
        return "kuruldu: " + string.Join(", ", bolumler.Keys);
    }
}

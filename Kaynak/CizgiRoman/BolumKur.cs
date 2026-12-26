// Çizgi roman bölümlerini (sayfa düzeni, balon yerleri) ve Dunya sahnesindeki CizgiRoman nesnesini kurar. Editörde, Play kapalıyken:
// unity command script run --file <tam yol>/Kaynak/CizgiRoman/BolumKur.cs --entry BolumKur.Yap --project-path UnityProject
// Ardından Kaynak/Gorev/GorevKur.cs çalıştırılır (görevlere bölümleri bağlar).
// Panel görüntüleri Textures/CizgiRoman/<ad>.png'dir; PanelCekimi.cs çeker. Görüntüsü olmayan panel gri örnek çizilir.
using System.Collections.Generic; using System.IO; using System.Linq; using UnityEditor; using UnityEditor.SceneManagement; using UnityEngine; using UnityEngine.UIElements;
using V = CizgiRomanVerisi; using T = CizgiRomanVerisi.YaziTuru;

public static class BolumKur
{
    const string veriYolu = "Assets/_Game/Veri/CizgiRoman/", resimYolu = "Assets/_Game/Textures/CizgiRoman/";

    // Sayfa satırlardan, satır panellerden oluşur; boy ve en yüzdedir (satırlar ve bir satırın panelleri 100'e tamamlanır).
    // Ses yazısı öncekiyle aynı basışta gelir, balon kendi basışını bekler. Kısaltmalar: Y = yazı (panele göre yeri, kuyruğun ucu), P = panel, R = satır, S = sayfa
    static V.Yazi Y(T tur, string metin, float x, float y, float kx = 0.5f, float ky = 0.5f, float en = 340, float egim = 0, float boyut = 0, bool birlikte = false) =>
        new V.Yazi { tur = tur, metin = metin, yer = new Vector2(x, y), kuyruk = new Vector2(kx, ky), genislik = en, egim = egim, boyut = boyut, birlikte = birlikte || tur == T.Ses };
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
            S(R(100, P("Acilis_Dunya", 100, Y(T.Anlatici, "cr.acilis.dunya1", 0.5f, 0.07f, en: 760),
                    Y(T.Anlatici, "cr.acilis.dunya2", 0.24f, 0.80f, en: 520), Y(T.Tabela, "cr.acilis.featherby", 0.24f, 0.30f, en: 600, boyut: 74, birlikte: true),
                    Y(T.Anlatici, "cr.acilis.dunya3", 0.76f, 0.80f, en: 520), Y(T.Tabela, "cr.acilis.villamar", 0.76f, 0.30f, en: 600, boyut: 74, birlikte: true)))),
            S(R(55, P("Acilis_01", 100, Y(T.Anlatici, "cr.acilis.1", 0.14f, 0.09f))),
              R(45, P("Acilis_02", 34), P("Acilis_03", 33), P("Acilis_04", 33, Y(T.Konusma, "cr.acilis.2", 0.72f, 0.16f, 0.5f, 0.42f, 220)))),
            S(R(50, P("Acilis_05", 60, Y(T.Konusma, "cr.acilis.3", 0.45f, 0.15f, 0.70f, 0.47f, 300)), P("Acilis_06", 40, Y(T.Ses, "cr.acilis.4ses", 0.8f, 0.24f, egim: 8, boyut: 130))),
              R(50, P("Acilis_07", 45, Y(T.Konusma, "cr.acilis.5", 0.17f, 0.13f, 0.35f, 0.24f, 200), Y(T.Konusma, "cr.acilis.6", 0.30f, 0.85f, 0.38f, 0.36f, 400)),
                    P("Acilis_08", 55, Y(T.Konusma, "cr.acilis.7", 0.74f, 0.2f, 0.58f, 0.44f, 300)))),
            S(R(42, P("Acilis_09", 48, Y(T.Konusma, "cr.acilis.8", 0.79f, 0.24f, 0.58f, 0.44f, 280)), P("Acilis_10", 52, Y(T.Anlatici, "cr.acilis.9", 0.31f, 0.11f, en: 620))),
              R(58, P("Acilis_11", 100, Y(T.Vurgu, "cr.acilis.10", 0.76f, 0.80f, en: 900, egim: -5)))),
            S(R(38, P("Acilis_12", 45), P("Acilis_13", 55, Y(T.Tabela, "cr.acilis.11", 0.19f, 0.17f, en: 420, boyut: 44))),
              R(62, P("Acilis_14", 45), P("Acilis_15", 55, Y(T.Logo, "cr.acilis.12", 0.5f, 0.22f, en: 1000)))),
            S(R(100, P("Acilis_Sabah", 100, Y(T.Tabela, "cr.acilis.sabah1", 0.5f, 0.13f, en: 700, boyut: 84), Y(T.Anlatici, "cr.acilis.sabah2", 0.15f, 0.92f, en: 460)))),
            S(R(50, P("Acilis_16", 56, Y(T.Ses, "cr.acilis.13ses", 0.42f, 0.14f, en: 900, egim: -5, boyut: 92)), P("Acilis_17", 44)),
              R(50, P("Acilis_18", 44, Y(T.Anlatici, "cr.acilis.14", 0.24f, 0.11f)),
                    P("Acilis_19", 56, Y(T.Anlatici, "cr.acilis.15", 0.22f, 0.11f, en: 420), Y(T.Anlatici, "cr.acilis.16", 0.74f, 0.89f, en: 460)))),
            S(R(50, P("Acilis_20", 50, Y(T.Ses, "cr.acilis.17ses", 0.27f, 0.76f, egim: -10, boyut: 100)), P("Acilis_21", 50, Y(T.Mektup, "cr.acilis.18", 0.5f, 0.52f, en: 620))),
              R(50, P("Acilis_22", 100, Y(T.Bagirma, "cr.acilis.19", 0.25f, 0.32f, 0.44f, 0.42f, 560)))),
            S(R(52, P("Acilis_23", 58, Y(T.Konusma, "cr.acilis.20", 0.22f, 0.20f, 0.41f, 0.40f, 380)), P("Acilis_24", 42, Y(T.Bagirma, "cr.acilis.21", 0.5f, 0.16f, 0.5f, 0.34f, 560))),
              R(48, Canli(100))),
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
        ["Gece"] = () => new[]
        {
            S(R(45, Canli(42), P("Gece_01", 58, Y(T.Anlatici, "cr.gece", 0.17f, 0.12f))),
              R(55, P("Gece_02", 34), Canli(66))),
        },
        ["M3_Gece"] = () => new[]
        {
            S(R(48, Canli(42), P("M3a_01", 58, Y(T.Anlatici, "cr.gece", 0.17f, 0.12f))),
              R(52, P("M3a_02", 50), P("M3a_03", 50, Y(T.Anlatici, "cr.m3.1", 0.5f, 0.13f, en: 700)))),
            S(R(45, P("M3a_05", 34, Y(T.Ses, "cr.m3.3ses", 0.28f, 0.24f, egim: -8)), P("M3a_04", 66, Y(T.Anlatici, "cr.m3.2", 0.27f, 0.13f, en: 600))),
              R(55, Canli(100))),
        },
        ["M3_Baba"] = () => new[]
        {
            S(R(48, Canli(40), P("M3b_01", 60, Y(T.Ses, "cr.m3b.1ses", 0.74f, 0.2f, egim: 8, boyut: 130))),
              R(52, P("M3b_02", 56, Y(T.Konusma, "cr.m3b.2", 0.24f, 0.18f, 0.44f, 0.36f, 380)), Canli(44))),
        },
        ["M4_Cagri"] = () => new[]
        {
            S(R(48, Canli(42), P("M4a_01", 58, Y(T.Anlatici, "cr.gece", 0.16f, 0.11f), Y(T.Konusma, "cr.m4a.2", 0.66f, 0.15f, 0.40f, 0.38f, 420))),
              R(52, P("M4a_02", 56, Y(T.Tabela, "cr.m4a.3", 0.20f, 0.86f, en: 460, boyut: 56)), Canli(44, Y(T.Bagirma, "cr.m4a.4", 0.5f, 0.86f, 0.1f, 1.1f, 640)))),
        },
        ["M4_Yuzlesme"] = () => new[]
        {
            S(R(50, Canli(44), P("M4_01", 56)),
              R(50, P("M4_02", 100, Y(T.Konusma, "cr.m4.1", 0.24f, 0.18f, 0.42f, 0.38f, 460)))),
            S(R(48, P("M4_03", 36, Y(T.Ses, "cr.m4.2ses", 0.3f, 0.2f, egim: -8)), P("M4_04", 64, Y(T.Konusma, "cr.m4.3", 0.2f, 0.16f, 0.40f, 0.46f, 360), Y(T.Bagirma, "cr.m4.4", 0.68f, 0.18f, 0.44f, 0.46f, 440))),
              R(52, P("M4_05", 56, Y(T.Ses, "cr.m4.5ses", 0.28f, 0.15f, en: 900, egim: -6, boyut: 80)), Canli(44))),
        },
        ["M5_Timmy"] = () => new[]
        {
            S(R(48, Canli(46, Y(T.Konusma, "cr.m5.1", 0.5f, 0.12f, 0.5f, 0.35f, 520)), P("M5_01", 54, Y(T.Konusma, "cr.m5.2", 0.24f, 0.16f, 0.60f, 0.30f, 400))),
              R(52, P("M5_02", 50, Y(T.Konusma, "cr.m5.3", 0.28f, 0.17f, 0.52f, 0.54f, 420)), P("M5_03", 50, Y(T.Konusma, "cr.m5.4", 0.74f, 0.17f, 0.46f, 0.54f, 420)))),
            S(R(50, P("M5_04", 58, Y(T.Konusma, "cr.m5.5", 0.5f, 0.11f, 0.50f, 0.36f, 520)), P("M5_05", 42, Y(T.Ses, "cr.m5.6ses", 0.4f, 0.18f, egim: -7, boyut: 100))),
              R(50, P("M5_06", 100, Y(T.Ses, "cr.m5.7ses", 0.5f, 0.16f, boyut: 150)))),
            S(R(58, P("M5_07", 100, Y(T.Bagirma, "cr.m5.8", 0.2f, 0.26f, 0.46f, 0.30f, 560), Y(T.Konusma, "cr.m5.9", 0.82f, 0.22f, 0.545f, 0.30f, 380))),
              R(42, P("M5_08", 33, Y(T.Konusma, "cr.m5.10", 0.22f, 0.17f, 0.37f, 0.38f, 240)), P("M5_09", 33, Y(T.Konusma, "cr.m5.11", 0.22f, 0.17f, 0.37f, 0.38f, 240)), P("M5_10", 34))),
            S(R(50, P("M5_11", 100, Y(T.Ses, "cr.m5.12ses", 0.27f, 0.5f, en: 900, egim: -9, boyut: 260))),
              R(50, P("M5_12", 45, Y(T.Konusma, "cr.m5.13", 0.4f, 0.88f, 0.27f, 0.62f, 560)), P("M5_13", 55, Y(T.Bagirma, "cr.m5.14", 0.25f, 0.16f, 0.35f, 0.42f, 420), Y(T.Konusma, "cr.m5.15", 0.77f, 0.15f, 0.69f, 0.46f, 380)))),
            S(R(50, P("M5_14", 42, Y(T.Konusma, "cr.m5.16", 0.5f, 0.13f, 0.50f, 0.40f, 640)), P("M5_15", 58, Y(T.Konusma, "cr.m5.17", 0.30f, 0.16f, 0.40f, 0.44f, 500), Y(T.Konusma, "cr.m5.18", 0.16f, 0.84f, 0.34f, 0.62f, 260))),
              R(50, P("M5_16", 42, Y(T.Anlatici, "cr.gece", 0.2f, 0.12f), Y(T.Konusma, "cr.m5.19", 0.70f, 0.18f, 0.32f, 0.35f, 300)), Canli(58))),
        },
        ["M5_Sabah"] = () => new[]
        {
            S(R(48, Canli(38), P("M5b_01", 62, Y(T.Konusma, "cr.m5b.1", 0.3f, 0.2f, 0.52f, 0.44f, 240))),
              R(52, P("M5b_02", 100, Y(T.Bagirma, "cr.m5b.2", 0.80f, 0.2f, 0.60f, 0.42f, 520), Y(T.Konusma, "cr.m5b.3", 0.17f, 0.16f, 0.35f, 0.32f, 420)))),
            S(R(100, P("M5b_03", 50, Y(T.Konusma, "cr.m5b.4", 0.32f, 0.16f, 0.45f, 0.4f, 300)), P("M5b_04", 50))),
        },
        ["M6_Firtina"] = () => new[]
        {
            S(R(50, Canli(42), P("M6a_01", 58, Y(T.Anlatici, "cr.gece", 0.16f, 0.11f), Y(T.Ses, "cr.m6.1ses", 0.66f, 0.2f, en: 800, egim: -7, boyut: 120))),
              R(50, P("M6a_02", 50), P("M6a_03", 50, Y(T.Konusma, "cr.m6.2", 0.28f, 0.18f, 0.44f, 0.4f, 380)))),
            S(R(52, P("M6a_04", 100, Y(T.Anlatici, "cr.m6.3", 0.24f, 0.11f, en: 760))),
              R(48, Canli(100))),
        },
        ["M6_Sabah"] = () => new[]
        {
            S(R(50, Canli(38), P("M6b_01", 62, Y(T.Bagirma, "cr.m6b.1", 0.27f, 0.23f, 0.62f, 0.42f, 480))),
              R(50, P("M6b_02", 50, Y(T.Ses, "cr.m6b.2ses", 0.3f, 0.2f, en: 700, egim: -8, boyut: 120)), P("M6b_03", 50, Y(T.Konusma, "cr.m6b.3", 0.27f, 0.17f, 0.05f, 0.5f, 400)))),
        },
        ["M7_Fizzberry"] = () => new[]
        {
            S(R(50, Canli(42), P("M7_01", 58, Y(T.Konusma, "cr.m7.1", 0.25f, 0.2f, 0.45f, 0.42f, 420))),
              R(50, P("M7_02", 100, Y(T.Konusma, "cr.m7.2", 0.24f, 0.2f, 0.45f, 0.40f, 460)))),
            S(R(48, P("M7_03", 60, Y(T.Konusma, "cr.m7.3", 0.21f, 0.15f, 0.33f, 0.37f, 440), Y(T.Konusma, "cr.m7.4", 0.83f, 0.15f, 0.70f, 0.37f, 300)), P("M7_04", 40, Y(T.Konusma, "cr.m7.5", 0.24f, 0.17f, 0.38f, 0.42f, 240))),
              R(52, P("M7_05", 56), P("M7_06", 44, Y(T.Tabela, "cr.m7.6", 0.27f, 0.86f, en: 460, boyut: 60), Y(T.Ses, "cr.m7.6ses", 0.72f, 0.17f, en: 600, egim: 8, boyut: 110)))),
            S(R(50, P("M7_07", 50, Y(T.Konusma, "cr.m7.7", 0.7f, 0.17f, 0.62f, 0.42f, 460)), P("M7_08", 50, Y(T.Konusma, "cr.m7.8", 0.74f, 0.15f, 0.68f, 0.33f, 400), Y(T.Konusma, "cr.m7.9", 0.27f, 0.85f, 0.36f, 0.5f, 420))),
              R(50, P("M7_09", 40, Y(T.Ses, "cr.m7.10ses", 0.3f, 0.2f, egim: -10, boyut: 130)), Canli(60))),
        },
        ["M8_Mufettis"] = () => new[]
        {
            S(R(50, Canli(40), P("M8a_01", 60, Y(T.Konusma, "cr.m8.1", 0.25f, 0.18f, 0.45f, 0.40f, 420))),
              R(50, P("M8a_02", 60, Y(T.Tabela, "cr.m8.2", 0.575f, 0.10f, en: 500, boyut: 60), Y(T.Tabela, "cr.m8.2a", 0.465f, 0.35f, en: 200, boyut: 56, birlikte: true), Y(T.Tabela, "cr.m8.2b", 0.685f, 0.35f, en: 200, boyut: 56, birlikte: true), Y(T.Konusma, "cr.m8.3", 0.18f, 0.19f, 0.24f, 0.5f, 330)), Canli(40, Y(T.Konusma, "cr.m8.4", 0.5f, 0.14f, 0.5f, 0.42f, 420)))),
        },
        ["M8_Zarf"] = () => new[]
        {
            S(R(50, Canli(42, Y(T.Konusma, "cr.m8b.1", 0.5f, 0.13f, 0.5f, 0.35f, 460)), P("M8b_01", 58, Y(T.Bagirma, "cr.m8b.2", 0.27f, 0.22f, 0.40f, 0.42f, 640))),
              R(50, P("M8b_02", 50, Y(T.Ses, "cr.m8b.3ses", 0.76f, 0.2f, boyut: 140)), Canli(50, Y(T.Konusma, "cr.m8b.4", 0.5f, 0.87f, 1.1f, 0.8f, 420)))),
        },
        ["M9_Ofis"] = () => new[]
        {
            S(R(50, Canli(44, Y(T.Konusma, "cr.m9.1", 0.5f, 0.13f, 0.4f, 0.4f, 520)), P("M9a_01", 56, Y(T.Konusma, "cr.m9.2", 0.26f, 0.17f, 0.45f, 0.38f, 380))),
              R(50, P("M9a_02", 100, Y(T.Konusma, "cr.m9.3", 0.50f, 0.87f, 0.31f, 0.68f, 460)))),
            S(R(60, P("M9a_03", 100, Y(T.Ses, "cr.m9.4ses", 0.86f, 0.86f, egim: -6, boyut: 110))),
              R(40, P("M9a_04", 50, Y(T.Anlatici, "cr.m9.5", 0.5f, 0.12f, en: 760)), P("M9a_05", 50, Y(T.Konusma, "cr.m9.6", 0.25f, 0.2f, 0.45f, 0.42f, 360)))),
            S(R(50, P("M9a_06", 100, Y(T.Konusma, "cr.m9.7", 0.18f, 0.15f, 0.235f, 0.36f, 460))),
              R(50, P("M9a_07", 50, Y(T.Konusma, "cr.m9.8", 0.21f, 0.15f, 0.44f, 0.34f, 340)), P("M9a_08", 50, Y(T.Konusma, "cr.m9.9", 0.27f, 0.17f, 0.52f, 0.50f, 400)))),
            S(R(50, P("M9a_09", 100)),
              R(50, P("M9a_10", 46, Y(T.Konusma, "cr.m9.10", 0.29f, 0.17f, 0.52f, 0.52f, 400), Y(T.Konusma, "cr.m9.11", 0.84f, 0.84f, 1.05f, 0.7f, 220)), Canli(54))),
        },
        ["M9_Rosa"] = () => new[]
        {
            S(R(50, Canli(46), P("M9b_01", 54, Y(T.Ses, "cr.m9b.1ses", 0.26f, 0.2f, en: 700, egim: -7))),
              R(50, P("M9b_02", 50), P("M9b_03", 50))),
            S(R(58, P("M9b_04", 100, Y(T.Konusma, "cr.m9b.2", 0.24f, 0.2f, 0.43f, 0.36f, 440))),
              R(42, P("M9b_05", 40), Canli(60))),
        },
        ["Final"] = () => new[]
        {
            S(R(48, Canli(42), P("Final_01", 58, Y(T.Bagirma, "cr.final.1", 0.24f, 0.22f, 0.57f, 0.40f, 460))),
              R(52, P("Final_02", 100, Y(T.Ses, "cr.final.2ses", 0.5f, 0.15f, en: 900, egim: -4, boyut: 170)))),
            S(R(50, P("Final_03", 50, Y(T.Konusma, "cr.final.3", 0.27f, 0.17f, 0.60f, 0.43f, 360)), P("Final_04", 50, Y(T.Konusma, "cr.final.4", 0.30f, 0.16f, 0.15f, 0.47f, 300))),
              R(50, P("Final_05", 100, Y(T.Konusma, "cr.final.5", 0.28f, 0.24f, 0.45f, 0.48f, 300)))),
            S(R(48, P("Final_06", 50, Y(T.Konusma, "cr.final.6", 0.33f, 0.15f, 0.62f, 0.44f, 540)), P("Final_07", 50, Y(T.Konusma, "cr.final.7", 0.33f, 0.15f, 0.57f, 0.44f, 540))),
              R(52, P("Final_08", 60, Y(T.Ses, "cr.final.8ses", 0.26f, 0.24f, egim: -8, boyut: 150)), P("Final_09", 40, Y(T.Konusma, "cr.final.9", 0.27f, 0.16f, 0.40f, 0.40f, 320)))),
            S(R(46, P("Final_10", 58), P("Final_11", 42, Y(T.Konusma, "cr.final.10", 0.28f, 0.16f, 0.45f, 0.45f, 260))),
              R(54, P("Final_12", 40, Y(T.Logo, "cr.final.11", 0.5f, 0.83f, en: 700, boyut: 130)), Canli(60))),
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
        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(cr.gameObject.scene);
        EditorSceneManager.SaveScene(cr.gameObject.scene);
        return "kuruldu: " + string.Join(", ", bolumler.Keys);
    }
}

using UnityEngine;
using UnityEngine.UIElements;

// Bir işin simgesi (Safa, Oturum 50): ana görev kundak, açık dünya görevi "?", ada görevi "!", mini oyun kupa, pano, kayıp emzik.
// Başın üstündeki işarette, haritada, harita açıklamasında ve emzik bildiriminde aynı çizim kullanılır. Boy verilen sayıdır (kare).
public class GorevSimgesi : VisualElement
{
    public enum Tur { Ana, Acik, Ada, Mini, Pano, Emzik }

    static readonly Color koyu = new Color32(18, 21, 33, 255), krem = new Color32(255, 247, 230, 255), altin = new Color32(255, 196, 40, 255);

    readonly Tur tur;
    public Tur Turu_ => tur;

    public GorevSimgesi(Tur tur, float boy)
    {
        this.tur = tur;
        pickingMode = PickingMode.Ignore;
        style.width = style.height = boy;
        style.flexShrink = 0f;
        generateVisualContent += Ciz;
    }

    public static Tur Turu(GorevYonetici.IsTuru t) => t switch
    {
        GorevYonetici.IsTuru.Ana => Tur.Ana,
        GorevYonetici.IsTuru.Acik => Tur.Acik,
        GorevYonetici.IsTuru.Ada => Tur.Ada,
        GorevYonetici.IsTuru.Mini => Tur.Mini,
        _ => Tur.Pano,
    };

    // Zeminin rengi; harita ve açıklama da bunu kullanır
    public static Color Renk(Tur t) => t switch
    {
        Tur.Ana => new Color32(255, 196, 40, 255),
        Tur.Acik => new Color32(64, 156, 255, 255),
        Tur.Ada => new Color32(240, 120, 60, 255),
        Tur.Mini => new Color32(46, 190, 140, 255),
        Tur.Pano => new Color32(176, 122, 72, 255),
        _ => new Color32(255, 160, 196, 255),
    };

    // Çizim: koyu çerçeve, renkli yuvarlak, ortada şekil. 100 birimlik kareye göre yazılır
    void Ciz(MeshGenerationContext baglam)
    {
        float b = resolvedStyle.width;
        if (float.IsNaN(b) || b < 4f) return;
        Painter2D c = baglam.painter2D;
        c.lineJoin = LineJoin.Round;
        c.lineCap = LineCap.Round;
        float k = b / 100f;
        Vector2 N(float x, float y) => new Vector2(x * k, y * k);
        void Daire(float x, float y, float r, Color renk) { c.fillColor = renk; c.BeginPath(); Yay(c, N(x, y), r * k, 0f, 360f, true); c.ClosePath(); c.Fill(); }
        void Cokgen(Color renk, params Vector2[] p) { c.fillColor = renk; c.BeginPath(); for (int i = 0; i < p.Length; i++) { Vector2 v = p[i] * k; if (i == 0) c.MoveTo(v); else c.LineTo(v); } c.ClosePath(); c.Fill(); }
        void Cizgi(Color renk, float kalin, params Vector2[] p) { c.strokeColor = renk; c.lineWidth = kalin * k; c.BeginPath(); for (int i = 0; i < p.Length; i++) { Vector2 v = p[i] * k; if (i == 0) c.MoveTo(v); else c.LineTo(v); } c.Stroke(); }

        Daire(50f, 50f, 49f, koyu);
        Daire(50f, 50f, 42f, krem);
        Daire(50f, 50f, 37f, Renk(tur));
        switch (tur)
        {
            case Tur.Ana:       // kundak: düğümlü bez
                Cokgen(koyu, new Vector2(50, 40), new Vector2(34, 18), new Vector2(24, 26), new Vector2(42, 42));
                Cokgen(koyu, new Vector2(50, 40), new Vector2(66, 18), new Vector2(76, 26), new Vector2(58, 42));
                Daire(50f, 59f, 25f, koyu);
                Cokgen(krem, new Vector2(48, 39), new Vector2(34, 23), new Vector2(30, 27), new Vector2(43, 41));
                Cokgen(krem, new Vector2(52, 39), new Vector2(66, 23), new Vector2(70, 27), new Vector2(57, 41));
                Daire(50f, 59f, 20f, krem);
                Daire(50f, 41f, 7f, koyu);
                Daire(50f, 41f, 3.5f, altin);
                break;
            case Tur.Acik:      // soru işareti
                foreach (var (renk, kalin) in new[] { (koyu, 19f), (krem, 11f) })
                {
                    c.strokeColor = renk;
                    c.lineWidth = kalin * k;
                    c.BeginPath();
                    Yay(c, N(50f, 38f), 14f * k, 190f, 415f, true);
                    c.LineTo(N(50f, 57f));
                    c.LineTo(N(50f, 61f));
                    c.Stroke();
                    Daire(50f, 76f, kalin * 0.55f, renk);
                }
                break;
            case Tur.Ada:       // ünlem
                Cokgen(koyu, new Vector2(39, 20), new Vector2(61, 20), new Vector2(57, 64), new Vector2(43, 64));
                Cokgen(krem, new Vector2(43.5f, 24), new Vector2(56.5f, 24), new Vector2(53.5f, 60), new Vector2(46.5f, 60));
                Daire(50f, 75f, 10f, koyu);
                Daire(50f, 75f, 6f, krem);
                break;
            case Tur.Mini:      // kupa
                Cizgi(koyu, 14f, new Vector2(33, 32), new Vector2(24, 34), new Vector2(27, 47), new Vector2(38, 50));
                Cizgi(koyu, 14f, new Vector2(67, 32), new Vector2(76, 34), new Vector2(73, 47), new Vector2(62, 50));
                Cokgen(koyu, new Vector2(30, 22), new Vector2(70, 22), new Vector2(67, 48), new Vector2(56, 60), new Vector2(56, 68), new Vector2(68, 72), new Vector2(68, 81), new Vector2(32, 81), new Vector2(32, 72), new Vector2(44, 68), new Vector2(44, 60), new Vector2(33, 48));
                Cizgi(altin, 6f, new Vector2(33, 32), new Vector2(24, 34), new Vector2(27, 47), new Vector2(38, 50));
                Cizgi(altin, 6f, new Vector2(67, 32), new Vector2(76, 34), new Vector2(73, 47), new Vector2(62, 50));
                Cokgen(altin, new Vector2(35, 27), new Vector2(65, 27), new Vector2(62.5f, 46), new Vector2(52, 56), new Vector2(52, 71), new Vector2(63, 75.5f), new Vector2(63, 77), new Vector2(37, 77), new Vector2(37, 75.5f), new Vector2(48, 71), new Vector2(48, 56), new Vector2(37.5f, 46));
                break;
            case Tur.Pano:      // iğneli kâğıt
                Cokgen(koyu, new Vector2(28, 26), new Vector2(72, 26), new Vector2(72, 78), new Vector2(28, 78));
                Cokgen(krem, new Vector2(33, 31), new Vector2(67, 31), new Vector2(67, 73), new Vector2(33, 73));
                for (int i = 0; i < 3; i++) Cizgi(koyu, 4f, new Vector2(39, 45 + i * 9), new Vector2(i == 2 ? 54 : 61, 45 + i * 9));
                Daire(50f, 28f, 8f, koyu);
                Daire(50f, 28f, 4.5f, new Color32(226, 62, 52, 255));
                break;
            default:            // emzik: halka, kalkan, uç
                foreach (var (renk, kalin) in new[] { (koyu, 13f), (altin, 6f) })
                {
                    c.strokeColor = renk;
                    c.lineWidth = kalin * k;
                    c.BeginPath();
                    Yay(c, N(50f, 71f), 11f * k, 0f, 360f, true);
                    c.ClosePath();
                    c.Stroke();
                }
                Daire(50f, 27f, 14f, koyu);
                Daire(50f, 27f, 9.5f, krem);
                Cokgen(koyu, new Vector2(43, 30), new Vector2(57, 30), new Vector2(57, 48), new Vector2(43, 48));
                Cokgen(krem, new Vector2(47, 28), new Vector2(53, 28), new Vector2(53, 48), new Vector2(47, 48));
                Cizgi(koyu, 21f, new Vector2(33, 52), new Vector2(67, 52));
                Cizgi(new Color32(96, 190, 255, 255), 12f, new Vector2(33, 52), new Vector2(67, 52));
                break;
        }
    }

    // Eğriler noktayla çizilir: Painter2D'nin eğri komutları sivri uç bırakabiliyor. Açı 0 sağ, 90 aşağıdır
    static void Yay(Painter2D c, Vector2 o, float r, float bas, float son, bool yeni)
    {
        const int n = 28;
        for (int i = 0; i <= n; i++)
        {
            float a = Mathf.Lerp(bas, son, i / (float)n) * Mathf.Deg2Rad;
            Vector2 p = o + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
            if (i == 0 && yeni) c.MoveTo(p); else c.LineTo(p);
        }
    }
}

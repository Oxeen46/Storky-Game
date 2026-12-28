using UnityEngine;
using UnityEngine.UIElements;

// Bir tuşun çizimi (geri bildirim, Oturum 49): çubuk, fare tuşu, kol tuşu, omuz tuşu ya da klavye tuşu. Çubukta ve farede yazı yoktur.
// Stili Arayuz/Tus.uss'tir; boy verilen sayıdır, enini yazı belirler.
public class TusSimgesi : VisualElement
{
    enum Tur { Klavye, Fare, Cubuk, Dugme, Omuz, Yon }

    static readonly Color koyu = new Color32(18, 21, 33, 255), acik = new Color32(255, 247, 230, 255), golge = new Color32(196, 184, 158, 255), vurgu = new Color32(255, 196, 40, 255);

    readonly Tur tur;
    readonly string yol;
    readonly float boy;
    readonly Tuslar.TusSekli sekil;
    readonly char harf;         // ön tuşun harfi (A, B, X, Y): yazı tipiyle değil çizgiyle çizilir, tam ortadadır

    public TusSimgesi(string yol, string yazi, float boy)
    {
        this.yol = yol;
        this.boy = boy;
        pickingMode = PickingMode.Ignore;
        AddToClassList("tus-simge");
        bool pad = yol.StartsWith("<Gamepad>");
        tur = yol.StartsWith("<Mouse>") ? Tur.Fare
            : pad && (yol.EndsWith("Stick") || yol.EndsWith("StickPress")) ? Tur.Cubuk
            : pad && yol.Contains("/button") ? Tur.Dugme
            : pad && yol.Contains("/dpad") ? Tur.Yon
            : pad ? Tur.Omuz : Tur.Klavye;
        sekil = tur == Tur.Dugme ? Tuslar.Sekil(yol) : Tuslar.TusSekli.Yok;

        if (tur == Tur.Dugme && sekil == Tuslar.TusSekli.Yok && yazi != null && yazi.Length == 1 && "ABXY".Contains(yazi)) harf = yazi[0];

        style.height = boy;
        style.minWidth = tur == Tur.Fare ? boy * 0.78f : boy;
        bool yaziVar = tur == Tur.Klavye || tur == Tur.Omuz || tur == Tur.Dugme && sekil == Tuslar.TusSekli.Yok && harf == 0;
        if (tur == Tur.Cubuk) yazi = yol.Contains("/left") ? "L" : "R";
        if (yaziVar || tur == Tur.Cubuk)
        {
            var l = new Label(yazi) { pickingMode = PickingMode.Ignore };
            l.AddToClassList("tus-yazi");
            l.style.fontSize = boy * (tur == Tur.Cubuk ? 0.40f : 0.56f);
            l.style.color = tur == Tur.Dugme || tur == Tur.Cubuk ? acik : koyu;
            if (tur == Tur.Klavye || tur == Tur.Omuz) l.style.paddingLeft = l.style.paddingRight = boy * 0.28f;
            if (tur == Tur.Klavye) l.style.paddingBottom = boy * 0.08f;
            Add(l);
        }
        generateVisualContent += Ciz;
    }

    // Çizim
    void Ciz(MeshGenerationContext baglam)
    {
        float en = resolvedStyle.width, h = resolvedStyle.height;
        if (float.IsNaN(en) || en < 2f) return;
        Painter2D c = baglam.painter2D;
        c.lineJoin = LineJoin.Round;
        c.lineCap = LineCap.Round;
        var orta = new Vector2(en / 2f, h / 2f);
        switch (tur)
        {
            case Tur.Klavye:
                Kutu(c, new Rect(0f, 0f, en, h), h * 0.22f, koyu);
                Kutu(c, new Rect(3f, 3f, en - 6f, h - 6f), h * 0.18f, golge);
                Kutu(c, new Rect(3f, 3f, en - 6f, h * 0.84f - 3f), h * 0.18f, acik);
                break;
            case Tur.Omuz:
                Kutu(c, new Rect(0f, h * 0.08f, en, h * 0.84f), h * 0.34f, koyu);
                Kutu(c, new Rect(3f, h * 0.08f + 3f, en - 6f, h * 0.84f - 6f), h * 0.30f, acik);
                break;
            case Tur.Dugme:
                DugmeCiz(c, orta, h);
                if (sekil != Tuslar.TusSekli.Yok) SekilCiz(c, orta + new Vector2(0f, -h * 0.025f), h * 0.19f);
                else if (harf != 0) HarfCiz(c, orta + new Vector2(0f, -h * 0.025f), h * 0.2f);
                break;
            case Tur.Cubuk:
                Daire(c, orta, h * 0.5f, acik);
                Daire(c, orta, h * 0.5f - 3f, koyu);
                if (yol.EndsWith("Press")) Daire(c, orta, h * 0.31f, vurgu);
                else for (int i = 0; i < 4; i++)
                {
                    Vector2 d = Don(Vector2.up, i * 90f), y = new Vector2(-d.y, d.x);
                    Ucgen(c, orta + d * h * 0.43f, orta + d * h * 0.32f + y * h * 0.09f, orta + d * h * 0.32f - y * h * 0.09f, vurgu);
                }
                Daire(c, orta, h * 0.27f, new Color32(62, 68, 92, 255));
                break;
            case Tur.Yon:
                YonCiz(c, orta, h);
                break;
            case Tur.Fare:
                FareCiz(c, en, h);
                break;
        }
    }

    // Yön tuşları: artı biçimi; yol tek bir yönü söylüyorsa o kol renklidir
    void YonCiz(Painter2D c, Vector2 o, float h)
    {
        float r = h * 0.48f, e = h * 0.17f;
        foreach (var (pay, renk) in new[] { (0f, koyu), (3f, acik) })
        {
            Kutu(c, new Rect(o.x - r + pay, o.y - e + pay * 0.6f, 2f * (r - pay), 2f * (e - pay * 0.6f)), h * 0.07f, renk);
            Kutu(c, new Rect(o.x - e + pay * 0.6f, o.y - r + pay, 2f * (e - pay * 0.6f), 2f * (r - pay)), h * 0.07f, renk);
        }
        for (int i = 0; i < 4; i++)
        {
            string ad = i == 0 ? "/down" : i == 1 ? "/left" : i == 2 ? "/up" : "/right";
            bool secili = yol.EndsWith("dpad") || yol.EndsWith(ad);
            if (!secili) continue;
            Vector2 d = Don(Vector2.up, i * 90f), y = new Vector2(-d.y, d.x);
            Ucgen(c, o + d * h * 0.41f, o + d * h * 0.27f + y * h * 0.09f, o + d * h * 0.27f - y * h * 0.09f, yol.EndsWith("dpad") ? koyu : new Color32(226, 62, 52, 255));
        }
    }

    // Fare: basılacak tuş renklidir; yalnız fareyse yön okları çizilir
    void FareCiz(Painter2D c, float en, float h)
    {
        float w = h * 0.66f, x = (en - w) / 2f, r = w * 0.48f, orta = x + w / 2f, bolme = h * 0.42f;
        Kutu(c, new Rect(x, 0f, w, h), r, koyu);
        Kutu(c, new Rect(x + 3f, 3f, w - 6f, h - 6f), r - 3f, acik);
        bool sol = yol.EndsWith("leftButton"), sag = yol.EndsWith("rightButton");
        if (sol || sag)
        {
            float r2 = r - 3f;
            c.fillColor = vurgu;
            c.BeginPath();
            float ic = orta, dis = sol ? x + 3f : x + w - 3f, yan = sol ? 1f : -1f;
            c.MoveTo(new Vector2(ic, bolme));
            c.LineTo(new Vector2(ic, 3f));
            for (int i = 0; i <= 8; i++)
            {
                float a = i / 8f * Mathf.PI * 0.5f;
                c.LineTo(new Vector2(dis + yan * r2 * (1f - Mathf.Sin(a)), 3f + r2 * (1f - Mathf.Cos(a))));
            }
            c.LineTo(new Vector2(dis, bolme));
            c.ClosePath();
            c.Fill();
        }
        c.strokeColor = koyu;
        c.lineWidth = 3f;
        c.BeginPath(); c.MoveTo(new Vector2(x + 2f, bolme)); c.LineTo(new Vector2(x + w - 2f, bolme)); c.Stroke();
        c.BeginPath(); c.MoveTo(new Vector2(orta, 2f)); c.LineTo(new Vector2(orta, bolme)); c.Stroke();
        if (!sol && !sag) Kutu(c, new Rect(orta - h * 0.07f, h * 0.12f, h * 0.14f, h * 0.22f), h * 0.06f, yol.EndsWith("middleButton") ? vurgu : koyu);
    }

    // Ön tuş: açık çerçeve içinde koyu, bombeli düğme; ışık üstten gelir
    static void DugmeCiz(Painter2D c, Vector2 o, float h)
    {
        Daire(c, o, h * 0.5f, acik);
        Daire(c, o, h * 0.455f, new Color32(8, 10, 18, 255));
        Daire(c, o + new Vector2(0f, -h * 0.025f), h * 0.42f, new Color32(74, 80, 102, 255));
        Daire(c, o + new Vector2(0f, -h * 0.008f), h * 0.405f, new Color32(36, 40, 56, 255));
        Daire(c, o + new Vector2(0f, h * 0.012f), h * 0.37f, new Color32(28, 31, 45, 255));
    }

    // Harfin rengi gerçek Xbox kolundaki gibidir; Nintendo'da harfler beyazdır
    Color HarfRengi() => Tuslar.Kol == Tuslar.KolTuru.Nintendo ? acik
        : harf == 'A' ? new Color32(124, 222, 92, 255) : harf == 'B' ? new Color32(255, 98, 84, 255)
        : harf == 'X' ? new Color32(92, 178, 255, 255) : new Color32(255, 206, 62, 255);

    void HarfCiz(Painter2D c, Vector2 o, float r)
    {
        c.lineWidth = r * 0.44f;
        c.strokeColor = HarfRengi();
        void Cizgi(params Vector2[] n)
        {
            c.BeginPath();
            for (int i = 0; i < n.Length; i++) if (i == 0) c.MoveTo(o + n[i] * r); else c.LineTo(o + n[i] * r);
            c.Stroke();
        }
        switch (harf)
        {
            case 'A':
                Cizgi(new Vector2(-0.82f, 0.95f), new Vector2(0f, -1f), new Vector2(0.82f, 0.95f));
                Cizgi(new Vector2(-0.52f, 0.36f), new Vector2(0.52f, 0.36f));
                break;
            case 'B':
                var b = new System.Collections.Generic.List<Vector2> { new Vector2(-0.64f, 0f), new Vector2(-0.64f, -1f) };
                for (int i = 0; i <= 8; i++) b.Add(new Vector2(0.06f, -0.5f) + Don(new Vector2(0f, -0.5f), i * 22.5f));
                b.Add(new Vector2(-0.64f, 0f));
                b.Add(new Vector2(-0.64f, 1f));
                for (int i = 8; i >= 0; i--) b.Add(new Vector2(0.14f, 0.5f) + Don(new Vector2(0f, -0.5f), i * 22.5f));
                Cizgi(b.ToArray());
                break;
            case 'X':
                Cizgi(new Vector2(-0.74f, -0.95f), new Vector2(0.74f, 0.95f));
                Cizgi(new Vector2(0.74f, -0.95f), new Vector2(-0.74f, 0.95f));
                break;
            case 'Y':
                Cizgi(new Vector2(-0.76f, -1f), new Vector2(0f, 0.08f), new Vector2(0.76f, -1f));
                Cizgi(new Vector2(0f, 0.08f), new Vector2(0f, 1f));
                break;
        }
    }

    void SekilCiz(Painter2D c, Vector2 o, float r)
    {
        c.lineWidth = r * 0.42f;
        c.strokeColor = sekil == Tuslar.TusSekli.Carpi ? new Color32(140, 176, 255, 255) : sekil == Tuslar.TusSekli.Daire ? new Color32(255, 118, 112, 255)
                      : sekil == Tuslar.TusSekli.Kare ? new Color32(246, 156, 214, 255) : new Color32(92, 222, 182, 255);
        if (sekil == Tuslar.TusSekli.Carpi)
        {
            c.BeginPath(); c.MoveTo(o + new Vector2(-r, -r)); c.LineTo(o + new Vector2(r, r)); c.Stroke();
            c.BeginPath(); c.MoveTo(o + new Vector2(r, -r)); c.LineTo(o + new Vector2(-r, r)); c.Stroke();
            return;
        }
        int n = sekil == Tuslar.TusSekli.Daire ? 24 : sekil == Tuslar.TusSekli.Kare ? 4 : 3;
        c.BeginPath();
        for (int i = 0; i < n; i++)
        {
            Vector2 p = o + Don(new Vector2(0f, -r * (n == 24 ? 1.05f : 1.25f)), i * 360f / n + (n == 4 ? 45f : 0f));
            if (i == 0) c.MoveTo(p); else c.LineTo(p);
        }
        c.ClosePath();
        c.Stroke();
    }

    // Biçimler. Eğriler noktayla çizilir: Painter2D'nin eğri komutları sivri uç bırakabiliyor
    static Vector2 Don(Vector2 v, float derece)
    {
        float a = derece * Mathf.Deg2Rad;
        return new Vector2(v.x * Mathf.Cos(a) - v.y * Mathf.Sin(a), v.x * Mathf.Sin(a) + v.y * Mathf.Cos(a));
    }

    static void Daire(Painter2D c, Vector2 o, float r, Color renk) => Kutu(c, new Rect(o.x - r, o.y - r, r * 2f, r * 2f), r, renk);

    static void Ucgen(Painter2D c, Vector2 a, Vector2 b, Vector2 d, Color renk)
    {
        c.fillColor = renk;
        c.BeginPath();
        c.MoveTo(a); c.LineTo(b); c.LineTo(d);
        c.ClosePath();
        c.Fill();
    }

    static void Kutu(Painter2D c, Rect r, float yari, Color renk)
    {
        yari = Mathf.Min(yari, r.width / 2f, r.height / 2f);
        c.fillColor = renk;
        c.BeginPath();
        const int adim = 10;
        for (int kose = 0; kose < 4; kose++)
        {
            var m = new Vector2(kose == 0 || kose == 3 ? r.xMax - yari : r.xMin + yari, kose < 2 ? r.yMax - yari : r.yMin + yari);
            for (int i = 0; i <= adim; i++)
            {
                float a = (kose + (float)i / adim) * Mathf.PI * 0.5f;
                Vector2 p = m + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * yari;
                if (kose == 0 && i == 0) c.MoveTo(p); else c.LineTo(p);
            }
        }
        c.ClosePath();
        c.Fill();
    }
}

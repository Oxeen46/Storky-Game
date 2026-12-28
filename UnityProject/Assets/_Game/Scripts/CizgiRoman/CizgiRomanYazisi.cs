using UnityEngine;
using UnityEngine.UIElements;

// Çizgi roman yazısı: balon, köşeli balon, anlatıcı kutusu, ses yazısı, oyunun adı, yer levhası ya da mektup. Balonun şekli yazının boyuna göre çizilir.
public class CizgiRomanYazisi : VisualElement
{
    static readonly Color cizgiRengi = new Color(0.07f, 0.08f, 0.13f);
    const float cizgi = 5f;

    readonly CizgiRomanVerisi.YaziTuru tur;
    readonly Vector2 kuyruk;     // yazının ortasından kuyruğun ucuna

    public CizgiRomanYazisi(CizgiRomanVerisi.Yazi veri, Rect panel)
    {
        tur = veri.tur;
        kuyruk = Vector2.Scale(veri.kuyruk - veri.yer, panel.size);
        pickingMode = PickingMode.Ignore;
        AddToClassList("cr-yazi");
        AddToClassList("cr-" + tur.ToString().ToLowerInvariant());
        style.left = panel.x + veri.yer.x * panel.width;
        style.top = panel.y + veri.yer.y * panel.height;
        style.rotate = new Rotate(veri.egim);

        string metin = Metinler.Al(veri.metin);
        var yazi = new Label(tur == CizgiRomanVerisi.YaziTuru.Anlatici || tur == CizgiRomanVerisi.YaziTuru.Tabela || tur == CizgiRomanVerisi.YaziTuru.Mektup ? metin : metin.ToUpperInvariant()) { pickingMode = PickingMode.Ignore };
        yazi.AddToClassList("cr-metin");
        yazi.style.maxWidth = veri.genislik;
        if (veri.boyut > 0f) yazi.style.fontSize = veri.boyut;
        Add(yazi);
        RegisterCallback<GeometryChangedEvent>(_ => SayfadaTut());
        if (tur != CizgiRomanVerisi.YaziTuru.Konusma && tur != CizgiRomanVerisi.YaziTuru.Bagirma) return;
        generateVisualContent += BalonCiz;
        if (veri.yuz == null) return;
        // Konuşanın yüzü yazının solunda durur, balonun kenarına yarım biner
        AddToClassList("cr-yuzlu");
        var yuz = new VisualElement { pickingMode = PickingMode.Ignore };
        yuz.AddToClassList("cr-yuz");
        yuz.style.backgroundImage = new StyleBackground(veri.yuz);
        Insert(0, yuz);
    }

    // Yerinden bu kadar kaydırır (sayfa birimi); translate ortalamaya ayrılmıştır
    public static void Kaydir(VisualElement yazi, Vector2 pay)
    {
        yazi.style.marginLeft = pay.x;
        yazi.style.marginTop = pay.y;
    }

    // Uzun yazı sayfanın kenarından taşarsa içeri çekilir
    void SayfadaTut()
    {
        const float pay = 16f, en = 1920f, boy = 1080f;
        float w = resolvedStyle.width * 0.5f + pay, h = resolvedStyle.height * 0.5f + pay;
        if (float.IsNaN(w) || w * 2f > en || h * 2f > boy) return;
        float x = Mathf.Clamp(style.left.value.value, w, en - w), y = Mathf.Clamp(style.top.value.value, h, boy - h);
        if (Mathf.Abs(x - style.left.value.value) > 0.5f) style.left = x;
        if (Mathf.Abs(y - style.top.value.value) > 0.5f) style.top = y;
    }

    void BalonCiz(MeshGenerationContext baglam)
    {
        Rect r = contentRect;
        if (r.width < 2f) return;
        r = new Rect(0f, 0f, resolvedStyle.width, resolvedStyle.height);
        var c = baglam.painter2D;
        c.lineJoin = LineJoin.Round;
        c.lineCap = LineCap.Round;
        c.strokeColor = cizgiRengi;
        c.fillColor = Color.white;

        // Önce ikisinin konturu, sonra dolguları: kuyrukla gövdenin arasında çizgi kalmaz
        c.lineWidth = cizgi * 2f;
        Kuyruk(c, r); c.Stroke();
        Govde(c, r); c.Stroke();
        Kuyruk(c, r); c.Fill();
        Govde(c, r); c.Fill();
    }

    void Govde(Painter2D c, Rect r)
    {
        c.BeginPath();
        if (tur == CizgiRomanVerisi.YaziTuru.Bagirma)
        {
            const int uc = 18;
            for (int i = 0; i < uc * 2; i++)
            {
                float a = Mathf.PI * i / uc, b = i % 2 == 0 ? 1.16f + 0.07f * Mathf.Sin(i * 2.7f) : 0.92f;
                var p = r.center + new Vector2(Mathf.Cos(a) * r.width * 0.5f * b, Mathf.Sin(a) * r.height * 0.5f * b);
                if (i == 0) c.MoveTo(p); else c.LineTo(p);
            }
        }
        else
        {
            // Köşeler tek tek noktayla çizilir: Painter2D'nin eğri komutları konturda sivri uç bırakıyor
            float y = Mathf.Min(r.height * 0.48f, 54f);
            const int adim = 10;
            for (int kose = 0; kose < 4; kose++)
            {
                var m = new Vector2(kose == 0 || kose == 3 ? r.xMax - y : r.xMin + y, kose < 2 ? r.yMax - y : r.yMin + y);
                for (int i = 0; i <= adim; i++)
                {
                    float a = (kose + (float)i / adim) * Mathf.PI * 0.5f;
                    var p = m + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * y;
                    if (kose == 0 && i == 0) c.MoveTo(p); else c.LineTo(p);
                }
            }
        }
        c.ClosePath();
    }

    void Kuyruk(Painter2D c, Rect r)
    {
        // Ucu ağza kadar gitmez, yolun %82'sinde durur; hafif kıvrıktır
        Vector2 uc = r.center + kuyruk * 0.82f;
        Vector2 yan = new Vector2(-kuyruk.y, kuyruk.x).normalized * Mathf.Min(24f, r.height * 0.24f);
        Vector2 dip = r.center + new Vector2(Mathf.Clamp(kuyruk.x, -r.width * 0.3f, r.width * 0.3f), Mathf.Clamp(kuyruk.y, -r.height * 0.3f, r.height * 0.3f)) * 0.6f;
        Vector2 orta = (dip + uc) / 2f + yan * 0.5f;
        c.BeginPath();
        c.MoveTo(dip + yan);
        for (int i = 1; i <= 10; i++) c.LineTo(Egri(dip + yan, orta + yan * 0.6f, uc, i / 10f));
        for (int i = 1; i <= 10; i++) c.LineTo(Egri(uc, orta - yan * 0.6f, dip - yan, i / 10f));
        c.ClosePath();
    }

    static Vector2 Egri(Vector2 a, Vector2 b, Vector2 c, float t) => Vector2.Lerp(Vector2.Lerp(a, b, t), Vector2.Lerp(b, c, t), t);
}

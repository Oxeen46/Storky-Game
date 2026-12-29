using UnityEngine;
using UnityEngine.UIElements;

// Büyük haritanın ve mini haritanın ortak çizimleri: Storky'nin oku, kenar oku ve rüzgâr sütunu. İş simgeleri GorevSimgesi'dedir.

// Storky (Safa, Oturum 52: baktığı yön net belli olsun): leylek renklerinde bir ok ucu; ucu kırmızı gaga, arka uçları siyah kanat.
// Ok gövdenin yönünü, arkasındaki ışık konisi kameranın baktığı yönü gösterir. Öğenin sol üst köşesi Storky'nin yeridir.
public class StorkyIsareti : VisualElement
{
    static readonly Color32 koyu = new Color32(18, 21, 33, 255), beyaz = new Color32(255, 255, 255, 255), golge = new Color32(216, 224, 236, 255);
    static readonly Color32 gaga = new Color32(255, 74, 46, 255), kanat = new Color32(43, 47, 62, 255);

    // Yukarı bakan ok, 100 birimlik karede
    static readonly Vector2[] dis = { new Vector2(50, 2), new Vector2(88, 90), new Vector2(50, 71), new Vector2(12, 90) };
    static readonly Vector2[] sol = { new Vector2(50, 2), new Vector2(50, 71), new Vector2(12, 90) };
    static readonly Vector2[] uc = { new Vector2(50, -1), new Vector2(63, 30), new Vector2(50, 36), new Vector2(37, 30) };
    static readonly Vector2[] sagKanat = { new Vector2(88, 90), new Vector2(50, 71), new Vector2(64, 64), new Vector2(79, 70) };
    static readonly Vector2[] solKanat = { new Vector2(12, 90), new Vector2(50, 71), new Vector2(36, 64), new Vector2(21, 70) };

    const float koniAcisi = 34f;        // ortadan kenara (derece)
    const int koniDilimi = 10;

    readonly VisualElement ok, koni;
    readonly float koniBoyu;

    // koniBoyu 0 ise koni çizilmez (açıklama kutusu)
    public StorkyIsareti(float boy, float koniBoyu)
    {
        this.koniBoyu = koniBoyu;
        pickingMode = PickingMode.Ignore;
        style.position = Position.Absolute;
        style.width = style.height = 0f;
        if (koniBoyu > 0f)
        {
            koni = Ortali(koniBoyu * 2f);
            koni.generateVisualContent += KoniCiz;
        }
        ok = Ortali(boy);
        ok.generateVisualContent += OkCiz;
    }

    VisualElement Ortali(float boy)
    {
        var e = new VisualElement { pickingMode = PickingMode.Ignore, usageHints = UsageHints.DynamicTransform };
        e.style.position = Position.Absolute;
        e.style.width = e.style.height = boy;
        e.style.left = e.style.top = -boy * 0.5f;
        Add(e);
        return e;
    }

    // Açılar pusula derecesidir (0 kuzey, 90 doğu)
    public void Yon(float govde, float kamera)
    {
        ok.style.rotate = new Rotate(new Angle(govde, AngleUnit.Degree));
        if (koni != null) koni.style.rotate = new Rotate(new Angle(kamera, AngleUnit.Degree));
    }

    static void OkCiz(MeshGenerationContext baglam)
    {
        float k = baglam.visualElement.resolvedStyle.width / 100f;
        if (float.IsNaN(k) || k <= 0f) return;
        Painter2D c = baglam.painter2D;
        c.lineJoin = LineJoin.Round;
        void Yol(Vector2[] p) { c.BeginPath(); for (int i = 0; i < p.Length; i++) if (i == 0) c.MoveTo(p[i] * k); else c.LineTo(p[i] * k); c.ClosePath(); }
        void Cizgi(Vector2[] p, Color renk, float kalin) { Yol(p); c.strokeColor = renk; c.lineWidth = kalin * k; c.Stroke(); }
        void Dolu(Vector2[] p, Color renk) { Yol(p); c.fillColor = renk; c.Fill(); }

        Cizgi(dis, koyu, 18f);
        Cizgi(dis, beyaz, 6f);
        Dolu(dis, beyaz);
        Dolu(sol, golge);
        Dolu(uc, gaga);
        Dolu(sagKanat, kanat);
        Dolu(solKanat, kanat);
    }

    // Işık: ortada açık, uca doğru sönen dilim
    void KoniCiz(MeshGenerationContext baglam)
    {
        MeshWriteData m = baglam.Allocate(koniDilimi + 2, koniDilimi * 3);
        var orta = new Vector3(koniBoyu, koniBoyu, Vertex.nearZ);
        m.SetNextVertex(new Vertex { position = orta, tint = new Color32(255, 255, 255, 140) });
        for (int i = 0; i <= koniDilimi; i++)
        {
            float a = Mathf.Lerp(-koniAcisi, koniAcisi, i / (float)koniDilimi) * Mathf.Deg2Rad;
            m.SetNextVertex(new Vertex { position = orta + new Vector3(Mathf.Sin(a), -Mathf.Cos(a)) * koniBoyu, tint = new Color32(255, 255, 255, 0) });
        }
        for (ushort i = 1; i <= koniDilimi; i++)
        {
            m.SetNextIndex(0);
            m.SetNextIndex(i);
            m.SetNextIndex((ushort)(i + 1));
        }
    }
}

// Pencerenin kenarına tutunan işaretin yönü: koyu çerçeveli beyaz üçgen, yukarı bakar
public class KenarOku : VisualElement
{
    static readonly Vector2[] ucgen = { new Vector2(50, 18), new Vector2(84, 76), new Vector2(16, 76) };

    public KenarOku(float boy)
    {
        pickingMode = PickingMode.Ignore;
        style.position = Position.Absolute;
        style.width = style.height = boy;
        style.marginLeft = style.marginTop = -boy * 0.5f;
        generateVisualContent += Ciz;
    }

    static void Ciz(MeshGenerationContext baglam)
    {
        float k = baglam.visualElement.resolvedStyle.width / 100f;
        if (float.IsNaN(k) || k <= 0f) return;
        Painter2D c = baglam.painter2D;
        c.lineJoin = LineJoin.Round;
        c.BeginPath();
        for (int i = 0; i < 3; i++) if (i == 0) c.MoveTo(ucgen[i] * k); else c.LineTo(ucgen[i] * k);
        c.ClosePath();
        c.strokeColor = new Color32(18, 21, 33, 255);
        c.lineWidth = 22f * k;
        c.Stroke();
        c.fillColor = Color.white;
        c.Fill();
    }
}

// Rüzgâr sütunu: açık mavi yuvarlakta yukarı iki ok (oyundaki sütun da mavi beyazdır; turuncu işlerle karışmaz)
public class RuzgarIsareti : VisualElement
{
    public RuzgarIsareti(float boy)
    {
        pickingMode = PickingMode.Ignore;
        usageHints = UsageHints.DynamicTransform;
        style.position = Position.Absolute;
        style.width = style.height = boy;
        style.marginLeft = style.marginTop = -boy * 0.5f;
        generateVisualContent += Ciz;
    }

    static void Ciz(MeshGenerationContext baglam)
    {
        float k = baglam.visualElement.resolvedStyle.width / 100f;
        if (float.IsNaN(k) || k <= 0f) return;
        Painter2D c = baglam.painter2D;
        c.lineJoin = LineJoin.Round;
        c.lineCap = LineCap.Round;
        void Daire(float r, Color renk) { c.fillColor = renk; c.BeginPath(); for (int i = 0; i < 28; i++) { float a = i / 28f * Mathf.PI * 2f; Vector2 p = new Vector2(50f + Mathf.Cos(a) * r, 50f + Mathf.Sin(a) * r) * k; if (i == 0) c.MoveTo(p); else c.LineTo(p); } c.ClosePath(); c.Fill(); }
        Daire(49f, new Color32(18, 21, 33, 255));
        Daire(39f, new Color32(150, 224, 255, 255));
        c.strokeColor = new Color32(18, 60, 96, 255);
        c.lineWidth = 11f * k;
        foreach (float y in new[] { 49f, 70f })
        {
            c.BeginPath();
            c.MoveTo(new Vector2(31f, y) * k);
            c.LineTo(new Vector2(50f, y - 19f) * k);
            c.LineTo(new Vector2(69f, y) * k);
            c.Stroke();
        }
    }
}

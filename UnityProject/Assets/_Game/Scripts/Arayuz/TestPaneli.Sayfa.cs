using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

// Test panelinin çizgi roman görüntüleyicisi: bütün sayfalar oyundaki sırasıyla, bütün balonları açık. Sağ ve sol ok sayfa, aşağı ve yukarı ok bölüm değiştirir.
// "Canlı" paneller oyunda oyunun kendisini gösterir; burada koyu bir kutudur. Enter bölümü oyundaki gibi oynatır.
public partial class TestPaneli
{
    // Durum
    bool okunuyor;
    int okunan;
    readonly List<(CizgiRomanVerisi veri, int bolum, int sayfa)> sayfalar = new List<(CizgiRomanVerisi, int, int)>();

    void SayfalariTopla()
    {
        sayfalar.Clear();
        List<CizgiRomanVerisi> l = GorevYonetici.TestSayfalari();
        for (int b = 0; b < l.Count; b++)
            for (int s = 0; s < l[b].sayfalar.Length; s++) sayfalar.Add((l[b], b, s));
    }

    int IlkSayfa(int bolum)
    {
        SayfalariTopla();
        return Mathf.Max(0, sayfalar.FindIndex(s => s.bolum == bolum));
    }

    void SayfaAc(int no)
    {
        SayfalariTopla();
        if (sayfalar.Count == 0) return;
        okunuyor = true;
        okunan = Mathf.Clamp(no, 0, sayfalar.Count - 1);
        SayfaCiz();
    }

    void SayfaGirdisi(Keyboard k, Gamepad kol, bool geri)
    {
        if (geri) { ListeyiKur(); return; }
        if (k != null && k.f6Key.wasPressedThisFrame) { Kapat(); return; }
        if (Yon(k, kol, out int dx, out int dy))
        {
            int yeni = okunan + dx;
            if (dx == 0)
            {
                int bolum = sayfalar[okunan].bolum + dy;
                yeni = sayfalar.FindIndex(s => s.bolum == bolum);
                if (yeni < 0) yeni = okunan;
            }
            okunan = Mathf.Clamp(yeni, 0, sayfalar.Count - 1);
            SayfaCiz();
        }
        else if (k != null && k.enterKey.wasPressedThisFrame || kol != null && kol.buttonSouth.wasPressedThisFrame)
        {
            // Oynatınca panel kapanır, bitince aynı sayfada yeniden açılır
            int donus = okunan;
            CizgiRomanVerisi v = sayfalar[okunan].veri;
            Kapat();
            GorevYonetici.TestOynat(v, () => { Ac(); SayfaAc(donus); });
        }
    }

    void SayfaCiz()
    {
        (CizgiRomanVerisi veri, int bolum, int no) = sayfalar[okunan];
        kok.Clear();
        var ust = Kutu(kok, Color.clear);
        ust.style.flexDirection = FlexDirection.Row;
        ust.style.marginBottom = 12f;
        Yazi(ust, (bolum + 1) + " · " + veri.name + "   sayfa " + (no + 1) + " / " + veri.sayfalar.Length, 30f, sari, true).style.marginRight = 34f;
        Yazi(ust, "toplam " + (okunan + 1) + " / " + sayfalar.Count + "     ← → sayfa     ↑ ↓ bölüm     Enter / A: oyundaki gibi oynat     Esc / B: liste", 20f, gri).style.alignSelf = Align.Center;

        // Sayfa 1920 x 1080'e göredir; kalan yere sığdırılır
        var alan = Kutu(kok, new Color(0.76f, 0.69f, 0.54f));
        alan.style.flexGrow = 1f;
        alan.style.overflow = Overflow.Hidden;
        var sayfa = new VisualElement { pickingMode = PickingMode.Ignore };
        sayfa.AddToClassList("cr-sayfa");
        alan.Add(sayfa);
        alan.RegisterCallback<GeometryChangedEvent>(_ =>
        {
            float en = alan.resolvedStyle.width, boy = alan.resolvedStyle.height, o = Mathf.Min(en / 1920f, boy / 1080f);
            sayfa.style.scale = new Scale(new Vector2(o, o));
            sayfa.style.translate = new Translate((en - 1920f * o) / 2f, (boy - 1080f * o) / 2f);
        });

        CizgiRomanVerisi.Panel[] paneller = veri.sayfalar[no].paneller;
        foreach (CizgiRomanVerisi.Panel p in paneller)
        {
            var kutu = new VisualElement();
            kutu.AddToClassList("cr-panel");
            kutu.style.left = p.yer.x;
            kutu.style.top = p.yer.y;
            kutu.style.width = p.yer.width;
            kutu.style.height = p.yer.height;
            sayfa.Add(kutu);
            var resim = new VisualElement();
            resim.AddToClassList("cr-resim");
            kutu.Add(resim);
            if (p.resim != null) resim.style.backgroundImage = new StyleBackground(p.resim);
            else
            {
                resim.style.backgroundColor = lacivert;
                Yazi(resim, p.canli ? "oyunun o anki görüntüsü" : "RESİM YOK: " + p.ad, 34f, gri);
            }
        }
        foreach (CizgiRomanVerisi.Panel p in paneller)
            foreach (CizgiRomanVerisi.Yazi y in p.yazilar) sayfa.Add(new CizgiRomanYazisi(y, p.yer));
    }
}

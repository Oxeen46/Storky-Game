using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

// Test paneli (Safa, Oturum 51): bütün görevler, sonlar ve mini oyunlar tek tıkla başlar; çizgi romanlar oyundaki sırasıyla gezilir (TestPaneli.Sayfa.cs).
// F6 ya da kolda D-pad yukarı açar. F8'i (kolda D-pad sağ) basılı tutmak sıradaki hedefi geçer; işi GorevYonetici.Test.cs yapar, burada yalnızca göstergesi vardır.
// GorevYonetici'de "testSurumu" kapalıysa hiç kurulmaz: son sürümde yoktur. Yazıları Türkçedir ve metin tablosunda değildir.
[DefaultExecutionOrder(1200)]       // menülerden sonra: kapatan Esc menüyü açmasın
public partial class TestPaneli : MonoBehaviour
{
    // Durum
    public static bool Acik { get; private set; }

    static readonly Color lacivert = new Color(0.07f, 0.08f, 0.13f), krem = new Color(1f, 0.98f, 0.93f), sari = new Color(1f, 0.77f, 0.16f), gri = new Color(0.62f, 0.66f, 0.74f), yesil = new Color(0.42f, 0.85f, 0.5f);

    LeylekGiris giris;
    VisualElement kok, liste, gecis, gecisDolu;
    Label gecisYazi, konusmaDugmesi;
    readonly List<List<(VisualElement oge, Action is_)>> sutunlar = new List<List<(VisualElement, Action)>>();
    int sutun, satir;
    bool tam;                       // konuşma ve sayfalar da oynasın
    bool saklananGiris;
    float gecisSonu;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => Acik = false;

    public static void Kur() => new GameObject("TestPaneli").AddComponent<TestPaneli>();

    void OnEnable() => GorevYonetici.GecSonucu += GecSonucu;

    void OnDisable()
    {
        GorevYonetici.GecSonucu -= GecSonucu;
        Acik = false;
    }

    // Arayüz ilk kullanımda kurulur
    bool Hazirla()
    {
        if (kok != null) return true;
        var ornek = FindAnyObjectByType<CizgiRoman>();
        if (ornek == null) return false;
        UIDocument roman = ornek.GetComponent<UIDocument>();
        giris = FindAnyObjectByType<LeylekGiris>();
        var belge = gameObject.AddComponent<UIDocument>();
        belge.panelSettings = roman.panelSettings;
        belge.sortingOrder = 900;
        VisualElement k = belge.rootVisualElement;
        k.pickingMode = PickingMode.Ignore;
        foreach (StyleSheet s in roman.visualTreeAsset.stylesheets) k.styleSheets.Add(s);

        kok = Kutu(k, new Color(0.04f, 0.06f, 0.11f, 0.97f));
        Yay(kok);
        kok.style.paddingLeft = kok.style.paddingRight = 44f;
        kok.style.paddingTop = 26f;
        kok.style.paddingBottom = 20f;
        kok.style.display = DisplayStyle.None;

        // Sıradaki hedefi geçme göstergesi
        gecis = Kutu(k, new Color(0.04f, 0.06f, 0.11f, 0.85f));
        gecis.pickingMode = PickingMode.Ignore;
        gecis.style.position = Position.Absolute;
        gecis.style.bottom = 28f;
        gecis.style.left = Length.Percent(50f);
        gecis.style.translate = new Translate(Length.Percent(-50f), 0f);
        gecis.style.paddingLeft = gecis.style.paddingRight = 22f;
        gecis.style.paddingTop = gecis.style.paddingBottom = 9f;
        Yuvarla(gecis, 10f);
        gecis.style.overflow = Overflow.Hidden;
        gecisDolu = Kutu(gecis, new Color(1f, 0.77f, 0.16f, 0.45f));
        gecisDolu.style.position = Position.Absolute;
        gecisDolu.style.left = gecisDolu.style.top = gecisDolu.style.bottom = 0f;
        gecisYazi = Yazi(gecis, "", 24f, krem);
        gecis.style.display = DisplayStyle.None;
        return true;
    }

    // Küçük arayüz parçaları
    static VisualElement Kutu(VisualElement ust, Color zemin)
    {
        var v = new VisualElement();
        v.style.backgroundColor = zemin;
        ust.Add(v);
        return v;
    }

    static void Yay(VisualElement v)
    {
        v.style.position = Position.Absolute;
        v.style.left = v.style.top = v.style.right = v.style.bottom = 0f;
    }

    static void Yuvarla(VisualElement v, float r) =>
        v.style.borderTopLeftRadius = v.style.borderTopRightRadius = v.style.borderBottomLeftRadius = v.style.borderBottomRightRadius = r;

    static Label Yazi(VisualElement ust, string metin, float boy, Color renk, bool kalin = false)
    {
        var l = new Label(metin) { pickingMode = PickingMode.Ignore };
        l.style.fontSize = boy;
        l.style.color = renk;
        l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0f;
        l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0f;
        if (kalin) l.style.unityFontStyleAndWeight = FontStyle.Bold;
        ust.Add(l);
        return l;
    }

    Label Dugme(VisualElement ust, string metin, Action is_)
    {
        var l = new Label(metin);
        l.style.fontSize = 21f;
        l.style.color = krem;
        l.style.backgroundColor = new Color(0.13f, 0.17f, 0.27f);
        l.style.marginBottom = 4f;
        l.style.paddingLeft = l.style.paddingRight = 16f;
        l.style.paddingTop = l.style.paddingBottom = 4f;
        l.style.borderLeftWidth = l.style.borderRightWidth = l.style.borderTopWidth = l.style.borderBottomWidth = 2f;
        Yuvarla(l, 9f);
        ust.Add(l);
        int c = sutunlar.Count - 1, s = sutunlar[c].Count;
        sutunlar[c].Add((l, is_));
        l.RegisterCallback<PointerEnterEvent>(_ => Sec(c, s));
        l.RegisterCallback<PointerDownEvent>(_ => is_());
        return l;
    }

    VisualElement Sutun(VisualElement ust, string baslik, float genislik)
    {
        sutunlar.Add(new List<(VisualElement, Action)>());
        var v = Kutu(ust, Color.clear);
        v.style.width = Length.Percent(genislik);
        v.style.paddingRight = 26f;
        Yazi(v, baslik, 28f, sari, true).style.marginBottom = 10f;
        return v;
    }

    // Açma ve kapama
    void Update()
    {
        if (!GorevYonetici.TestAcik) return;
        var k = Keyboard.current;
        var kol = Gamepad.current;
        GecisCiz();
        bool ac = k != null && k.f6Key.wasPressedThisFrame || kol != null && kol.dpad.up.wasPressedThisFrame && !GorevKartlari.Acik;
        if (!Acik)
        {
            if (ac && !AnaMenu.Acik && !AyarlarMenusu.Acik && !HaritaEkrani.Mesgul && !HaritaEkrani.Acik && !HataBildirimi.Mesgul && !GorevKartlari.Acik && !CizgiRoman.Acik && !Diyalog.Acik && !IcMekanGecisi.Mesgul) Ac();
            return;
        }
        Time.timeScale = 0f;
        bool geri = k != null && k.escapeKey.wasPressedThisFrame || kol != null && kol.buttonEast.wasPressedThisFrame;
        if (okunuyor) { SayfaGirdisi(k, kol, geri); return; }
        if (geri || k != null && k.f6Key.wasPressedThisFrame) { Kapat(); return; }
        if (Yon(k, kol, out int dx, out int dy)) Gez(dx, dy);
        if (k != null && (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame) || kol != null && kol.buttonSouth.wasPressedThisFrame)
            sutunlar[sutun][satir].is_();
    }

    static bool Yon(Keyboard k, Gamepad kol, out int dx, out int dy)
    {
        bool Bas(UnityEngine.InputSystem.Controls.ButtonControl a, UnityEngine.InputSystem.Controls.ButtonControl b) => a != null && a.wasPressedThisFrame || b != null && b.wasPressedThisFrame;
        dx = (Bas(k?.rightArrowKey, kol?.dpad.right) || Bas(k?.dKey, kol?.leftStick.right) ? 1 : 0) - (Bas(k?.leftArrowKey, kol?.dpad.left) || Bas(k?.aKey, kol?.leftStick.left) ? 1 : 0);
        dy = (Bas(k?.downArrowKey, kol?.dpad.down) || Bas(k?.sKey, kol?.leftStick.down) ? 1 : 0) - (Bas(k?.upArrowKey, kol?.dpad.up) || Bas(k?.wKey, kol?.leftStick.up) ? 1 : 0);
        return dx != 0 || dy != 0;
    }

    public void Ac()
    {
        if (Acik || !Hazirla()) return;
        Acik = true;
        saklananGiris = giris.etkin;
        giris.etkin = false;
        Time.timeScale = 0f;
        UnityEngine.Cursor.lockState = CursorLockMode.None;
        UnityEngine.Cursor.visible = true;
        kok.style.display = DisplayStyle.Flex;
        ListeyiKur();
    }

    void Kapat()
    {
        if (!Acik) return;
        Acik = okunuyor = false;
        kok.style.display = DisplayStyle.None;
        Time.timeScale = 1f;
        giris.etkin = saklananGiris;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        UnityEngine.Cursor.visible = false;
    }

    // Liste: ana görevler ve sonlar, yan görevler, mini oyunlar ve çizgi romanlar
    void ListeyiKur()
    {
        okunuyor = false;
        kok.Clear();
        sutunlar.Clear();
        var ust = Kutu(kok, Color.clear);
        ust.style.flexDirection = FlexDirection.Row;
        ust.style.marginBottom = 12f;
        Yazi(ust, "TEST PANELİ", 36f, krem, true).style.marginRight = 34f;     // sağ üst köşe F2 bilgisinindir
        Yazi(ust, "F6 / D-pad yukarı: aç, kapat     F8 / D-pad sağ basılı: sıradaki hedefi geç", 21f, gri).style.alignSelf = Align.Center;

        liste = Kutu(kok, Color.clear);
        liste.style.flexDirection = FlexDirection.Row;
        liste.style.flexGrow = 1f;
        void Satirlar(VisualElement v, List<GorevYonetici.TestSatiri> l, int bas = 0, int son = int.MaxValue)
        {
            for (int i = bas; i < Mathf.Min(son, l.Count); i++)
            {
                GorevYonetici.TestSatiri s = l[i];
                Label d = Dugme(v, (s.suruyor ? "▶ " : "") + s.ad, () => { Kapat(); s.baslat(tam); });
                if (s.bitti) d.style.color = yesil;
            }
        }
        List<GorevYonetici.TestSatiri> ana = GorevYonetici.TestAna();
        VisualElement a = Sutun(liste, "Ana görevler ve sonlar", 29f);
        konusmaDugmesi = Dugme(a, "", () => { tam = !tam; KonusmaYaz(); });
        konusmaDugmesi.style.backgroundColor = new Color(0.27f, 0.22f, 0.08f);
        KonusmaYaz();
        Satirlar(a, ana);

        Satirlar(Sutun(liste, "Yan görevler", 26f), GorevYonetici.TestYan(false));

        VisualElement m = Sutun(liste, "Mini oyunlar", 20f);
        Satirlar(m, GorevYonetici.TestYan(true));
        Label not = Yazi(m, "Yeşil olan bitmiştir; yeniden başlatınca bitmemiş hâline döner.\n\nBu panel açık kayda yazar: ana görev seçmek hikâyeyi o göreve alır.", 20f, gri);
        not.style.whiteSpace = WhiteSpace.Normal;
        not.style.marginTop = 18f;

        VisualElement c = Sutun(liste, "Çizgi romanlar", 25f);
        Dugme(c, "Baştan sona hepsine bak", () => SayfaAc(0));
        List<CizgiRomanVerisi> bolumler = GorevYonetici.TestSayfalari();
        for (int i = 0; i < bolumler.Count; i++)
        {
            int no = i;
            Dugme(c, (i + 1) + " · " + bolumler[i].name + "  (" + bolumler[i].sayfalar.Length + ")", () => SayfaAc(IlkSayfa(no))).style.fontSize = 19f;
        }
        Sec(0, 1);
    }

    void KonusmaYaz() => konusmaDugmesi.text = "Konuşma ve çizgi roman: " + (tam ? "OYNA" : "ATLA");

    void Sec(int c, int s)
    {
        if (sutunlar.Count == 0 || okunuyor) return;
        sutun = Mathf.Clamp(c, 0, sutunlar.Count - 1);
        satir = Mathf.Clamp(s, 0, sutunlar[sutun].Count - 1);
        for (int i = 0; i < sutunlar.Count; i++)
            for (int j = 0; j < sutunlar[i].Count; j++)
            {
                VisualElement v = sutunlar[i][j].oge;
                v.style.borderLeftColor = v.style.borderRightColor = v.style.borderTopColor = v.style.borderBottomColor = i == sutun && j == satir ? sari : Color.clear;
            }
    }

    void Gez(int dx, int dy) => Sec(sutun + dx, dy == 0 ? satir : (satir + dy + sutunlar[sutun].Count) % sutunlar[sutun].Count);

    // Hedef geçme göstergesi
    void GecisCiz()
    {
        float oran = GorevYonetici.GecOrani;
        if (oran > 0.15f && !Acik && Hazirla())
        {
            gecis.style.display = DisplayStyle.Flex;
            gecisYazi.text = "TEST: sıradaki hedef geçiliyor";
            gecisDolu.style.width = Length.Percent(oran * 100f);
            gecisSonu = Time.unscaledTime + 0.2f;
        }
        else if (gecis != null && Time.unscaledTime > gecisSonu) gecis.style.display = DisplayStyle.None;
    }

    void GecSonucu(bool gecti)
    {
        if (!Hazirla()) return;
        gecis.style.display = DisplayStyle.Flex;
        gecisDolu.style.width = Length.Percent(gecti ? 100f : 0f);
        gecisYazi.text = gecti ? "TEST: geçildi" : "TEST: burada geçilecek hedef yok";
        gecisSonu = Time.unscaledTime + 1.1f;
    }
}

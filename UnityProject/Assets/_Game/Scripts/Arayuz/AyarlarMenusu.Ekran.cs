using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Ekran = OyunAyarlari.Ekran;
using EkranSecimi = OyunAyarlari.EkranSecimi;

// Ayarların ekran bölümü (Safa, Oturum 51): ekran kipi (tam, çerçevesiz, pencereli) ve çözünürlük.
// Çözünürlük kendi penceresindeki listeden, en-boy oranına göre gruplu seçilir. Her değişiklik hemen denenir ve 10 saniye onay bekler;
// onaylanmazsa, B ya da Esc'ye basılırsa veya menü kapanırsa eski görüntü geri gelir. Yalnızca onaylanan görüntü kaydedilir.
public partial class AyarlarMenusu
{
    // Ayarlar
    const float onaySuresi = 10f;

    // Öğeler
    VisualElement ekranPerdesi, cozunurlukPenceresi, onayPenceresi, onayDolu;
    ScrollView cozunurlukListesi;
    Label onayOzet, onaySayac;
    Button cozunurlukDugme, onayTut, onayGeri;
    Button[] kipDugmeleri;
    readonly List<VisualElement> cozunurlukDugmeleri = new List<VisualElement>();

    // Durum
    bool listeAcik, onayBekliyor;
    float onayKalan;
    EkranSecimi onayOncesi;
    VisualElement pencereDonusu;        // pencere kapanınca odağın döndüğü öğe

    bool PencereAcik => listeAcik || onayBekliyor;

    // Kurulum
    void EkranBagla()
    {
        listeAcik = onayBekliyor = false;
        ekranPerdesi = kok.Q<VisualElement>("ekranPerdesi");
        cozunurlukPenceresi = kok.Q<VisualElement>("cozunurlukPenceresi");
        cozunurlukListesi = kok.Q<ScrollView>("cozunurlukListesi");
        onayPenceresi = kok.Q<VisualElement>("onayPenceresi");
        onayOzet = kok.Q<Label>("onayOzet");
        onaySayac = kok.Q<Label>("onaySayac");
        onayDolu = kok.Q<VisualElement>("onayDolu");
        kok.Q<Label>("cozunurlukBaslik").text = Metinler.Al("grafik.cozunurluk");
        kok.Q<Label>("onayBaslik").text = Metinler.Al("ekran.onay.baslik");
        onayTut = SolDugme("onayTut", "ekran.onay.tut", () => OnayBitir(true));
        onayGeri = SolDugme("onayGeri", "ekran.onay.geri", () => OnayBitir(false));
        // Listenin dışına tıklamak listeyi kapatır
        ekranPerdesi.RegisterCallback<PointerDownEvent>(e => { if (listeAcik && e.target == ekranPerdesi) PencereGeri(); });

        // Ekran kipi: gezerken değil, basınca değişir (her değişiklik onay ister)
        VisualElement kap = Ekle(SatirEkle(Sekme.Goruntu, "grafik.pencere", "pencere"), new VisualElement(), "secenekler");
        kipDugmeleri = new Button[3];
        for (int i = 0; i < kipDugmeleri.Length; i++)
        {
            var kip = (Ekran)i;
            kipDugmeleri[i] = Ekle(kap, new Button { text = Metinler.Al("ekran.kip." + kip) }, "secenek");
            Tikla(kipDugmeleri[i], () => KipSec(kip));
        }
        izgaralar[(int)Sekme.Goruntu].Add(kipDugmeleri);

        kap = Ekle(SatirEkle(Sekme.Goruntu, "grafik.cozunurluk", "cozunurluk"), new VisualElement(), "secenekler");
        cozunurlukDugme = Ekle(kap, new Button(), "secenek");
        Tikla(cozunurlukDugme, ListeAc);
        izgaralar[(int)Sekme.Goruntu].Add(new VisualElement[] { cozunurlukDugme });

        yenileyiciler.Add(() =>
        {
            EkranSecimi e = OyunAyarlari.EkranSimdi;
            for (int i = 0; i < kipDugmeleri.Length; i++) Secili(kipDugmeleri[i], i == (int)e.kip);
            cozunurlukDugme.text = Yazi(e) + "   (" + OyunAyarlari.OranAdi(e.en, e.boy) + ")";
        });
        PencereleriGoster();
    }

    static string Yazi(EkranSecimi e) => e.en + " × " + e.boy;

    void PencereleriGoster()
    {
        Goster(ekranPerdesi, PencereAcik);
        Goster(cozunurlukPenceresi, listeAcik);
        Goster(onayPenceresi, onayBekliyor);
    }

    // Kip değişince çözünürlük: pencereye geçerken ekrandan küçük, pencereden dönerken ekranın kendisi; öbür geçişte aynı kalır
    void KipSec(Ekran kip)
    {
        EkranSecimi e = OyunAyarlari.EkranSimdi;
        if (kip == e.kip) return;
        Vector2Int ekran = OyunAyarlari.EkranBoyu, boy = new Vector2Int(e.en, e.boy);
        if (kip == Ekran.Pencereli) { if (boy.x >= ekran.x || boy.y >= ekran.y) boy = OyunAyarlari.PencereBoyu(); }
        else if (e.kip == Ekran.Pencereli) boy = ekran;
        EkranDene(new EkranSecimi(kip, boy.x, boy.y), kipDugmeleri[(int)kip]);
    }

    // Çözünürlük listesi
    void ListeAc()
    {
        EkranSecimi simdi = OyunAyarlari.EkranSimdi;
        Vector2Int ekran = OyunAyarlari.EkranBoyu;
        cozunurlukListesi.Clear();
        cozunurlukDugmeleri.Clear();
        VisualElement secili = null;
        string oran = null;
        foreach (Vector2Int c in OyunAyarlari.Cozunurlukler())
        {
            string bu = OyunAyarlari.OranAdi(c.x, c.y);
            if (bu != oran) Ekle(cozunurlukListesi.contentContainer, new Label(bu), "cozunurluk-oran");
            oran = bu;
            var secim = new EkranSecimi(simdi.kip, c.x, c.y);
            var d = Ekle(cozunurlukListesi.contentContainer, new Button(), "cozunurluk");
            Ekle(d, new Label(Yazi(secim)) { pickingMode = PickingMode.Ignore }, "cozunurluk-yazi");
            if (c == ekran) Ekle(d, new Label(Metinler.Al("ekran.kendi")) { pickingMode = PickingMode.Ignore }, "cozunurluk-not");
            bool ayni = secim.Ayni(simdi);
            d.EnableInClassList("secili", ayni);
            if (ayni) secili = d;
            Tikla(d, () => CozunurlukSec(secim));
            UzerineGelince(d);
            bool ilk = cozunurlukDugmeleri.Count == 0;      // ilk satırda oranın yazısı da görünsün
            d.RegisterCallback<FocusInEvent>(_ => { if (ilk) cozunurlukListesi.scrollOffset = Vector2.zero; else cozunurlukListesi.ScrollTo(d); });
            cozunurlukDugmeleri.Add(d);
        }
        if (cozunurlukDugmeleri.Count == 0) return;
        pencereDonusu = cozunurlukDugme;
        listeAcik = true;
        PencereleriGoster();
        VisualElement hedef = secili ?? cozunurlukDugmeleri[0];
        kok.schedule.Execute(() => { if (listeAcik) hedef.Focus(); });
    }

    void CozunurlukSec(EkranSecimi secim)
    {
        PencereKapat();
        EkranDene(secim, cozunurlukDugme);
    }

    // Deneme ve onay
    void EkranDene(EkranSecimi yeni, VisualElement donus)
    {
        if (onayBekliyor || yeni.Ayni(OyunAyarlari.EkranSimdi)) return;
        onayOncesi = OyunAyarlari.EkranSimdi;
        OyunAyarlari.EkranUygula(yeni);
        AyarlariYenile();
        pencereDonusu = donus;
        onayKalan = onaySuresi;
        onayOzet.text = Yazi(yeni) + "  ·  " + Metinler.Al("ekran.kip." + yeni.kip);
        onayBekliyor = true;
        OnayYaz();
        PencereleriGoster();
        kok.schedule.Execute(() => { if (onayBekliyor) onayTut.Focus(); });
    }

    // Görüntü değişirken takılan kare süreden yemesin
    void OnayGuncelle()
    {
        if (!onayBekliyor) return;
        onayKalan -= Mathf.Min(Time.unscaledDeltaTime, 0.1f);
        if (onayKalan <= 0f) OnayBitir(false);
        else OnayYaz();
    }

    void OnayYaz()
    {
        string sayac = string.Format(Metinler.Al("ekran.onay.sayac"), Mathf.CeilToInt(onayKalan));
        if (onaySayac.text != sayac) onaySayac.text = sayac;
        onayDolu.style.width = Length.Percent(100f * Mathf.Clamp01(onayKalan / onaySuresi));
    }

    void OnayBitir(bool tut)
    {
        if (!onayBekliyor) return;
        if (tut) OyunAyarlari.EkranKaydet();
        else OyunAyarlari.EkranUygula(onayOncesi);
        PencereKapat();
        AyarlariYenile();
    }

    // B, Esc ve Start: onayda geri alır, listede vazgeçer
    void PencereGeri()
    {
        if (onayBekliyor) OnayBitir(false);
        else PencereKapat();
    }

    void PencereKapat()
    {
        if (!PencereAcik) return;
        listeAcik = onayBekliyor = false;
        PencereleriGoster();
        if (!Acik) return;
        VisualElement hedef = pencereDonusu;
        kok.schedule.Execute(() => { if (Acik && !PencereAcik) hedef?.Focus(); });
    }

    // Gezinme: listede yukarı-aşağı, onayda sağ-sol
    VisualElement PencereKomsu(VisualElement odakli, NavigationMoveEvent.Direction yon)
    {
        if (listeAcik) return SolKomsu(cozunurlukDugmeleri, odakli, yon) ?? (cozunurlukDugmeleri.Contains(odakli) ? null : cozunurlukDugmeleri[0]);
        if (odakli != onayTut && odakli != onayGeri) return onayTut;
        return yon == NavigationMoveEvent.Direction.Right ? onayGeri : yon == NavigationMoveEvent.Direction.Left ? onayTut : null;
    }
}

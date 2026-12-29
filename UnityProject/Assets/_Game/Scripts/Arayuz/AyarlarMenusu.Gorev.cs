using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

// Duraklatma sayfası: sağda açılıp kapanan gruplarla görev listesi, ortada üzerinde durulan görevin özeti (Safa, Oturum 51).
// Görevin kendisi açılmaz. Sayfa açılınca yalnızca takip edilen ya da süren görevin grubu açıktır. Y (klavyede T) üzerinde
// durulan görevi takip eder; başka iş takipteyse onun yerine geçer. Liste GorevYonetici.Liste ve Bitenler'den gelir.
public partial class AyarlarMenusu
{
    enum Grup { Ana, Yan, Biten }

    // Orta: iş kartı ve şapkalar
    Label surenUst, surenDurum, surenAd, surenYer, surenNe, surenNot;
    VisualElement turSatiri, surenSimge, neBlogu, yapBlogu, surenYap, sapkaBolumu, sapkalar;
    Button takipDugmesi;
    TusluYazi takipYazisi;
    GorevYonetici.ListeSatiri gosterilen;       // karttaki iş; kimliği 0 ise serbest gün

    // Sol: işi bırakma ve baştan başlatma iki basışla onaylanır
    Button isiBirak, bastanBasla;
    bool birakOnayi, bastanOnayi;
    VisualElement[] solDugmeler;

    // Sağ: liste
    ScrollView isListesi;
    readonly List<VisualElement> listeDugmeleri = new List<VisualElement>();      // grup başlıkları ve işler, ekrandaki sırayla
    readonly Dictionary<int, GorevYonetici.ListeSatiri> isler = new Dictionary<int, GorevYonetici.ListeSatiri>();
    VisualElement sonSol, sonSag;       // bölme değiştirip dönünce gelinen öğe

    // Kurulum
    void GorevBagla()
    {
        turSatiri = kok.Q<VisualElement>("turSatiri");
        surenSimge = kok.Q<VisualElement>("surenSimge");
        surenUst = kok.Q<Label>("surenUst");
        surenDurum = kok.Q<Label>("surenDurum");
        surenAd = kok.Q<Label>("surenAd");
        surenYer = kok.Q<Label>("surenYer");
        neBlogu = kok.Q<VisualElement>("neBlogu");
        surenNe = kok.Q<Label>("surenNe");
        yapBlogu = kok.Q<VisualElement>("yapBlogu");
        surenYap = kok.Q<VisualElement>("surenYap");
        surenNot = kok.Q<Label>("surenNot");
        sapkaBolumu = kok.Q<VisualElement>("sapkaBolumu");
        sapkalar = kok.Q<VisualElement>("sapkalar");
        isListesi = kok.Q<ScrollView>("isListesi");

        kok.Q<Label>("neBaslik").text = Metinler.Al("kart.blok.ne");
        kok.Q<Label>("yapBaslik").text = Metinler.Al("kart.blok.yap");
        kok.Q<Label>("sapkaYazi").text = Metinler.Al("kart.menu.sapka");
        kok.Q<Label>("isBaslik").text = Metinler.Al("menu.isler");

        isiBirak = SolDugme("isiBirak", null, IsiBirak);
        isiBirak.RegisterCallback<FocusOutEvent>(_ => BirakOnayiVer(false));
        bastanBasla = SolDugme("bastanBasla", null, BastanBasla);
        bastanBasla.RegisterCallback<FocusOutEvent>(_ => BastanOnayiVer(false));
        solDugmeler = new VisualElement[] { devam, isiBirak, bastanBasla, nasilDugme, ayarlarDugme, anaMenuDugme, cikis };
        sonSol = devam;
        // Sol listeye dönülünce kart yeniden süren ya da takip edilen işi gösterir
        solAna.RegisterCallback<FocusInEvent>(e => { sonSol = e.target as VisualElement; KartYaz(BastakiIs()); });

        // Karttaki düğme yalnızca fare içindir; kolda Y, klavyede T aynı işi yapar
        takipDugmesi = kok.Q<Button>("takipDugmesi");
        takipDugmesi.Add(takipYazisi = new TusluYazi());
        Tikla(takipDugmesi, () => TakipDegistir(gosterilen.kimlik));
    }

    void GorevleriYenile()
    {
        SapkalariKur();
        Goster(isiBirak, GorevYonetici.Birakilir);
        BirakOnayiVer(false);
        Goster(bastanBasla, GorevYonetici.BastanBaslar);
        BastanOnayiVer(false);
        ListeyiKur();
        KartYaz(BastakiIs());
        sonSol = devam;
        sonSag = null;
    }

    // Liste
    void ListeyiKur()
    {
        isListesi.Clear();
        isListesi.scrollOffset = Vector2.zero;
        listeDugmeleri.Clear();
        isler.Clear();
        var gruplar = new List<GorevYonetici.ListeSatiri>[] { new List<GorevYonetici.ListeSatiri>(), new List<GorevYonetici.ListeSatiri>(), GorevYonetici.Bitenler() };
        foreach (GorevYonetici.ListeSatiri s in GorevYonetici.Liste())
        {
            isler[s.kimlik] = s;
            if (s.tur == GorevYonetici.IsTuru.Ana) gruplar[(int)Grup.Ana].Add(s);
            else if (s.tur == GorevYonetici.IsTuru.Mini) continue;      // mini oyunlar listede durmaz, haritadadır
            else if (!s.bitti && s.alindi) gruplar[(int)Grup.Yan].Add(s);
        }
        foreach (GorevYonetici.ListeSatiri s in gruplar[(int)Grup.Biten]) isler[s.kimlik] = s;
        for (int g = 0; g < gruplar.Length; g++) GrupKur((Grup)g, gruplar[g]);
    }

    void GrupKur(Grup grup, List<GorevYonetici.ListeSatiri> satirlar)
    {
        if (grup != Grup.Yan && satirlar.Count == 0) return;
        var baslik = new Button();
        baslik.AddToClassList("grup");
        VisualElement ok = Ekle(baslik, new VisualElement(), "grup-ok");
        ok.generateVisualContent += OkCiz;
        ok.pickingMode = PickingMode.Ignore;
        Ekle(baslik, new Label(Metinler.Al("menu.grup." + grup)), "grup-ad");
        Ekle(baslik, new Label(satirlar.Count.ToString()), "grup-sayi");
        ListeyeEkle(isListesi.contentContainer, baslik);
        // Başlığın rengi odakla değişince ok da yeniden çizilir
        baslik.RegisterCallback<FocusInEvent>(_ => ok.MarkDirtyRepaint());
        baslik.RegisterCallback<FocusOutEvent>(_ => ok.MarkDirtyRepaint());

        VisualElement icerik = Ekle(isListesi.contentContainer, new VisualElement(), "grup-icerik");
        if (satirlar.Count == 0) Ekle(icerik, new Label(Metinler.Al("menu.yanBos")), "grup-bos");
        bool acik = false;
        foreach (GorevYonetici.ListeSatiri s in satirlar)
        {
            SatirKur(icerik, s);
            acik |= s.takipte || s.suruyor;
        }
        void Ac(bool a)
        {
            Goster(icerik, a);
            baslik.EnableInClassList("acik", a);
        }
        Ac(acik);
        Tikla(baslik, () => Ac(!baslik.ClassListContains("acik")));
    }

    void SatirKur(VisualElement ust, GorevYonetici.ListeSatiri s)
    {
        var satir = new Button { userData = s.kimlik };
        satir.AddToClassList("is-satiri");
        satir.EnableInClassList("bitmis", s.bitti && s.tur != GorevYonetici.IsTuru.Ana || s.kimlik < 0);
        satir.Add(new GorevSimgesi(IsSimgesi(s.tur), listeSimgeBoyu));
        Ekle(satir, new Label(s.ad), "is-ad");
        Ekle(satir, new VisualElement(), "is-takip");
        Ekle(satir, new VisualElement(), "is-tik").generateVisualContent += TikCiz;
        satir.EnableInClassList("takipte", s.takipte);
        satir.RegisterCallback<FocusInEvent>(_ => KartYaz(s));
        Tikla(satir, () => TakipDegistir(s.kimlik));
        ListeyeEkle(ust, satir);
    }

    void ListeyeEkle(VisualElement ust, Button dugme)
    {
        UzerineGelince(dugme);
        dugme.RegisterCallback<FocusInEvent>(_ =>
        {
            sonSag = dugme;
            isListesi.ScrollTo(dugme);
        });
        ust.Add(dugme);
        listeDugmeleri.Add(dugme);
    }

    static void OkCiz(MeshGenerationContext b)
    {
        float w = b.visualElement.contentRect.width, h = b.visualElement.contentRect.height;
        b.painter2D.fillColor = b.visualElement.resolvedStyle.color;
        b.painter2D.BeginPath();
        b.painter2D.MoveTo(new Vector2(w * 0.22f, h * 0.08f));
        b.painter2D.LineTo(new Vector2(w * 0.86f, h * 0.5f));
        b.painter2D.LineTo(new Vector2(w * 0.22f, h * 0.92f));
        b.painter2D.ClosePath();
        b.painter2D.Fill();
    }

    static void TikCiz(MeshGenerationContext b)
    {
        float w = b.visualElement.contentRect.width, h = b.visualElement.contentRect.height;
        b.painter2D.strokeColor = new Color32(120, 222, 150, 255);
        b.painter2D.lineWidth = 4.5f;
        b.painter2D.lineCap = LineCap.Round;
        b.painter2D.lineJoin = LineJoin.Round;
        b.painter2D.BeginPath();
        b.painter2D.MoveTo(new Vector2(w * 0.12f, h * 0.54f));
        b.painter2D.LineTo(new Vector2(w * 0.4f, h * 0.82f));
        b.painter2D.LineTo(new Vector2(w * 0.9f, h * 0.2f));
        b.painter2D.Stroke();
    }

    // Kart

    // Üzerinde bir iş durulmuyorken: süren iş, yoksa takip edilen, yoksa sıradaki ana görev
    GorevYonetici.ListeSatiri BastakiIs()
    {
        GorevYonetici.ListeSatiri suren = default, takip = default, ana = default;
        foreach (GorevYonetici.ListeSatiri s in isler.Values)
        {
            if (s.suruyor && (suren.kimlik == 0 || s.tur != GorevYonetici.IsTuru.Ana)) suren = s;
            if (s.kimlik == OyunKaydi.Takip) takip = s;     // menü açıkken değişebilir
            if (s.kimlik == GorevYonetici.anaKimlik && !s.bitti) ana = s;
        }
        return suren.kimlik != 0 ? suren : takip.kimlik != 0 ? takip : ana;
    }

    // Panodan alınan iş, alındıktan sonra öteki yan görevler gibi görünür
    static GorevSimgesi.Tur IsSimgesi(GorevYonetici.IsTuru t) => t == GorevYonetici.IsTuru.Pano ? GorevSimgesi.Tur.Acik : GorevSimgesi.Turu(t);

    void KartYaz(GorevYonetici.ListeSatiri s)
    {
        gosterilen = s;
        bool var_ = s.kimlik != 0, ana = s.tur == GorevYonetici.IsTuru.Ana, bitti = s.kimlik < 0 || s.bitti && !ana;
        Goster(turSatiri, var_);
        surenSimge.Clear();
        surenAd.text = var_ ? s.ad : Metinler.Al("kart.menu.bosGun");
        string yer = !var_ || bitti && ana ? "" : ana ? s.alt : s.yer;
        surenYer.text = yer;
        Goster(surenYer, !string.IsNullOrEmpty(yer));
        if (var_)
        {
            surenSimge.Add(new GorevSimgesi(IsSimgesi(s.tur), kartSimgeBoyu));
            surenUst.text = ana ? Metinler.Al("menu.tur.ana") : s.tur == GorevYonetici.IsTuru.Mini ? Metinler.Al("kart.mini.etiket")
                : string.Format(Metinler.Al("kart.yan.tur"), Metinler.Al("yan.ust"), Metinler.Al("kart.menu.grup." + GorevKartlari.Grup(s.tur)));
        }

        string ne = var_ ? Metinler.Bul(s.onek + ".ne") : Metinler.Al("menu.bosGunMetin");
        // Bitmiş işte yalnızca ne olduğu kalır
        string yap = bitti || !var_ ? null : Metinler.Bul(s.onek + ".yap");
        Goster(neBlogu, !string.IsNullOrEmpty(ne));
        Goster(neBlogu[0], var_);
        surenNe.text = ne;
        Goster(yapBlogu, !string.IsNullOrEmpty(yap));
        surenYap.Clear();
        if (!string.IsNullOrEmpty(yap))
            foreach (string m in yap.Split('\n'))
            {
                VisualElement satir = Ekle(surenYap, new VisualElement(), "madde");
                Ekle(satir, new VisualElement(), "madde-nokta");
                Ekle(satir, new Label(m), "madde-yazi");
            }

        bool bekliyor = var_ && !bitti && !s.suruyor && !s.takipEdilir;
        surenNot.text = bekliyor ? Metinler.Al("kart.menu.mesgul") : "";
        Goster(surenNot, bekliyor);
        TakipYenile();
    }

    // Takip
    bool TakipEdilebilir => gosterilen.kimlik > 0 && gosterilen.takipEdilir;

    void TakipKisayolu(Gamepad gamepad, Keyboard klavye)
    {
        if (gamepad != null && gamepad.buttonNorth.wasPressedThisFrame || klavye != null && klavye.tKey.wasPressedThisFrame) TakipDegistir(gosterilen.kimlik);
    }

    void TakipDegistir(int kimlik)
    {
        if (!isler.TryGetValue(kimlik, out GorevYonetici.ListeSatiri s)) return;
        if (!s.takipEdilir) { SesCalar.MenuSesi(SesAdi.Yapilamaz); return; }
        SesCalar.MenuSesi(SesAdi.HaritaIsaret);     // işi haritada işaretler
        GorevYonetici.TakipEt(kimlik);
        TakipYenile();
    }

    // Altın işaretler, karttaki durum ve takip düğmesi
    void TakipYenile()
    {
        int takip = OyunKaydi.Takip;
        foreach (VisualElement e in listeDugmeleri)
            if (e.userData is int k) e.EnableInClassList("takipte", takip != 0 && k == takip);

        bool ana = gosterilen.tur == GorevYonetici.IsTuru.Ana, bitti = gosterilen.kimlik < 0 || gosterilen.bitti && !ana;
        bool takipte = gosterilen.kimlik > 0 && gosterilen.kimlik == takip;
        surenDurum.text = bitti ? Metinler.Al("menu.durum.bitti") : gosterilen.suruyor ? Metinler.Al("menu.durum.suruyor") : takipte ? Metinler.Al("menu.durum.takip") : "";
        Goster(surenDurum, surenDurum.text != "");
        surenDurum.EnableInClassList("bitmis", bitti);
        surenDurum.EnableInClassList("takipte", !bitti && (takipte || gosterilen.suruyor));

        Goster(takipDugmesi, TakipEdilebilir);
        bool kol = LeylekGiris.GamepadKullaniliyor;
        takipYazisi.Yaz("");
        takipYazisi.Yaz((kol ? "{buttonNorth} " : "{key:t} ") + Metinler.Al(takipte ? "kart.menu.birakTakip" : "kart.menu.takip"), ipucuTusBoyu, kol);
    }

    // Gezinme: sol sütun, orta (şapkalar), sağ liste
    VisualElement AnaKomsu(VisualElement odakli, NavigationMoveEvent.Direction yon)
    {
        bool sola = yon == NavigationMoveEvent.Direction.Left, saga = yon == NavigationMoveEvent.Direction.Right;
        if (odakli != null && solAna.Contains(odakli)) return saga ? SeciliSapka() ?? SagGiris() : SolKomsu(solDugmeler, odakli, yon);

        int h = odakli != null ? sapkalar.IndexOf(odakli) : -1;
        if (h >= 0) return sola ? h > 0 ? sapkalar[h - 1] : sonSol : saga ? h < sapkalar.childCount - 1 ? sapkalar[h + 1] : SagGiris() : null;

        if (odakli != null && isListesi.Contains(odakli)) return sola ? SeciliSapka() ?? sonSol : SolKomsu(listeDugmeleri, odakli, yon);
        return devam;
    }

    VisualElement SagGiris()
    {
        if (sonSag != null && Gorunur(sonSag)) return sonSag;
        // İlk girişte takip edilen iş, yoksa ilk başlık
        foreach (VisualElement e in listeDugmeleri) if (e.ClassListContains("takipte") && Gorunur(e)) return e;
        return listeDugmeleri.Count > 0 ? listeDugmeleri[0] : null;
    }

    VisualElement SeciliSapka()
    {
        if (!Gorunur(sapkaBolumu)) return null;
        foreach (VisualElement d in sapkalar.Children())
            if (d.ClassListContains("secili")) return d;
        return sapkalar.childCount > 0 ? sapkalar[0] : null;
    }

    // Şapka seçimi hikâye bitince açılır: kurye şapkası ve sonlardan kazanılanlar
    void SapkalariKur()
    {
        sapkalar.Clear();
        bool acik = OyunKaydi.Son > 0;
        Goster(sapkaBolumu, acik);
        if (!acik) return;
        for (int i = 0; i <= 4; i++)
        {
            if (!OyunKaydi.SapkaVar(i)) continue;
            int no = i;
            var dugme = new Button { text = Metinler.Al("sapka." + i), userData = i };
            dugme.AddToClassList("sapka");
            Secili(dugme, OyunKaydi.Sapka == i);
            Tikla(dugme, () =>
            {
                if (OyunKaydi.Sapka != no) SesCalar.MenuSesi(SesAdi.SapkaTak);
                GorevYonetici.SapkaTak(no);
                foreach (VisualElement d in sapkalar.Children()) Secili(d, (int)d.userData == OyunKaydi.Sapka);
            });
            sapkalar.Add(dugme);
        }
    }

    // İşi bırakma ve baştan başlatma
    void IsiBirak()
    {
        if (!birakOnayi)
        {
            BirakOnayiVer(true);
            return;
        }
        GorevYonetici.Birak();
        GorevdenCik();
    }

    void BastanBasla()
    {
        if (!bastanOnayi)
        {
            BastanOnayiVer(true);
            return;
        }
        GorevYonetici.BastanBaslat();
        GorevdenCik();
    }

    // Onay basışı zıplatmasın diye girdiyi menü kapanışı geri verir
    void GorevdenCik()
    {
        if (GirisBul()) giris.etkin = false;
        saklananGirisEtkin = true;
        Kapat();
    }

    void BastanOnayiVer(bool onay)
    {
        bastanOnayi = onay;
        bastanBasla.text = Metinler.Al(onay ? "kart.menu.bastanOnay" : GorevYonetici.YanSuruyor ? "kart.menu.bastanYan" : "kart.menu.bastan");
        bastanBasla.EnableInClassList("onay", onay);
    }

    void BirakOnayiVer(bool onay)
    {
        birakOnayi = onay;
        isiBirak.text = Metinler.Al(onay ? "kart.menu.birakOnay" : "kart.menu.birak");
        isiBirak.EnableInClassList("onay", onay);
    }
}

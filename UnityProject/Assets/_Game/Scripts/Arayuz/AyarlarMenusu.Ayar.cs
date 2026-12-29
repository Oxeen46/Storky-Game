using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Ayar = OyunAyarlari.Ayar;

// Ayarlar: solda sekmeler, ortada üzerinde durulan sekmenin satırları, sağda seçili ayarın açıklaması (Safa, Oturum 51).
// Satırlar kodla kurulur; ses, kontrol ve kamera değerleri OyunAyarlari.Ayar tablosundadır. Yeni ayar: tabloya eklenir, sekmesine satırı konur.
// Kamera kaydırıcısı oynatılınca o satır dışındaki her şey kaybolur ve kamera canlı değişir (önizleme); A, B, Enter ya da Esc geri getirir.
public partial class AyarlarMenusu
{
    enum Sekme { Goruntu, Ses, Kontroller, Kamera }

    // Sekmeler; izgara gezinme içindir: her satırın odaklanan öğeleri
    Sekme sekme;
    Button[] sekmeDugmeleri;
    ScrollView[] sekmeSayfalari;
    List<VisualElement[]>[] izgaralar;
    VisualElement[] ilkSatirlar;
    VisualElement[] ayarSolu;
    Label sekmeBaslik;
    Button sifirla;
    bool sifirlaOnayi;
    int ayarSutunu;

    // Satırlar: adı ve açıklama kimliği
    readonly Dictionary<VisualElement, (string ad, string kimlik)> ayarSatirlari = new Dictionary<VisualElement, (string, string)>();
    readonly List<Action> yenileyiciler = new List<Action>();       // satırları kayıtlı değere getirir
    Label aciklamaAd, aciklamaMetin, aciklamaOneri;
    VisualElement seciliAyar;

    // FPS sınırı: kaydırıcı sürüklenirken diske her adımda yazılmaz
    SliderInt fpsKaydirici;
    TextField fpsKutu;
    VisualElement fpsSatiri, fpsAyrintiSatiri;
    Label fpsBilgi;
    IVisualElementScheduledItem fpsKayitIslemi;
    bool fpsKayitBekliyor;
    int bekleyenFps;

    // Tuşlar
    Button[,] tusDugmeleri;                 // [işlem, cihaz]

    // Kamera önizlemesi
    VisualElement onizlenen;
    LeylekKamera kamera;

    // Kurulum
    void AyarBagla()
    {
        ayarSatirlari.Clear();
        yenileyiciler.Clear();
        seciliAyar = onizlenen = null;
        sekmeBaslik = kok.Q<Label>("sekmeBaslik");
        aciklamaAd = kok.Q<Label>("aciklamaAd");
        aciklamaMetin = kok.Q<Label>("aciklamaMetin");
        aciklamaOneri = kok.Q<Label>("aciklamaOneri");

        int sayi = Enum.GetValues(typeof(Sekme)).Length;
        sekmeDugmeleri = new Button[sayi];
        sekmeSayfalari = new ScrollView[sayi];
        izgaralar = new List<VisualElement[]>[sayi];
        ilkSatirlar = new VisualElement[sayi];
        ayarSolu = new VisualElement[sayi + 1];
        for (int i = 0; i < sayi; i++)
        {
            var bu = (Sekme)i;
            izgaralar[i] = new List<VisualElement[]>();
            sekmeSayfalari[i] = kok.Q<ScrollView>("ayar" + bu);
            ayarSolu[i] = sekmeDugmeleri[i] = SolDugme("sekme" + bu, "ayar.sekme." + bu, SekmeyeGir);
            sekmeDugmeleri[i].RegisterCallback<FocusInEvent>(_ =>
            {
                if (Acik && sekme != bu) SesCalar.MenuSesi(SesAdi.SekmeDegis);     // gezinme tıkının yerine
                SekmeGoster(bu);
            });
        }
        ayarSolu[sayi] = ayarGeri;

        sifirla = kok.Q<Button>("sifirla");
        Tikla(sifirla, Sifirla);
        sifirla.RegisterCallback<FocusOutEvent>(_ => SifirlaOnayiVer(false));
        ayarSatirlari[sifirla] = ("tuslar.sifirla", "sifirla");
        SifirlaOnayiVer(false);

        GoruntuKur();
        SesKur();
        KontrolleriKur();
        KamerayiKur();
        foreach (List<VisualElement[]> i in izgaralar) i.Add(new VisualElement[] { sifirla });

        // Odaktaki ya da farenin üstündeki ayar anlatılır; kaydırma odağı izler
        ortaAyarlar.RegisterCallback<PointerMoveEvent>(e =>
        {
            VisualElement satir = AyarSatiriBul(e.target as VisualElement);
            if (satir != null && onizlenen == null) AciklamaGoster(satir);
        }, TrickleDown.TrickleDown);
        ortaAyarlar.RegisterCallback<FocusInEvent>(e =>
        {
            VisualElement satir = AyarSatiriBul(e.target as VisualElement);
            if (satir == null) return;
            AciklamaGoster(satir);
            if (satir == sifirla) return;
            // İlk satırda sayfanın başlığı da görünsün
            if (satir == ilkSatirlar[(int)sekme]) sekmeSayfalari[(int)sekme].scrollOffset = Vector2.zero;
            else sekmeSayfalari[(int)sekme].ScrollTo(satir);
        });
        // Önizlemede satırın dışına tıklamak da geri getirir
        kok.RegisterCallback<PointerDownEvent>(e =>
        {
            if (onizlenen != null && !(e.target is VisualElement v && onizlenen.Contains(v))) OnizlemeBitir();
        }, TrickleDown.TrickleDown);
        SekmeGoster(Sekme.Goruntu);
    }

    // Sekmeler
    void SekmeGoster(Sekme yeni)
    {
        sekme = yeni;
        for (int i = 0; i < sekmeDugmeleri.Length; i++)
        {
            Goster(sekmeSayfalari[i], i == (int)yeni);
            sekmeDugmeleri[i].EnableInClassList("acik-sekme", i == (int)yeni);
        }
        sekmeSayfalari[(int)yeni].scrollOffset = Vector2.zero;
        sekmeBaslik.text = Metinler.Al("ayar.sekme." + yeni);
        ayarSutunu = 0;
        AciklamaGoster(ilkSatirlar[(int)yeni]);
    }

    void SekmeyeGir()
    {
        VisualElement[] ilk = izgaralar[(int)sekme][0];
        if (SeciliSecenek(ilk) is VisualElement secili) { secili.Focus(); return; }
        foreach (VisualElement oge in ilk)
            if (Odaklanir(oge)) { oge.Focus(); return; }
    }

    // Satır kurma
    VisualElement SatirEkle(Sekme s, string ad, string kimlik)
    {
        VisualElement satir = Ekle(sekmeSayfalari[(int)s].contentContainer, new VisualElement(), "satir");
        Ekle(satir, new Label(Metinler.Al(ad)), "satir-yazi");
        ayarSatirlari[satir] = (ad, kimlik);
        ilkSatirlar[(int)s] ??= satir;
        return satir;
    }

    Label YaziEkle(Sekme s, string anahtar, string sinif) => Ekle(sekmeSayfalari[(int)s].contentContainer, new Label(anahtar == null ? "" : Metinler.Al(anahtar)), sinif);

    // İki seçenekli satır (ilk seçenek "doğru")
    VisualElement SecimSatiri(Sekme s, string ad, string kimlik, Func<bool> oku, Action<bool> yaz, string dogru = "grafik.acik", string yanlis = "grafik.kapali")
    {
        VisualElement satir = SatirEkle(s, ad, kimlik), kap = Ekle(satir, new VisualElement(), "secenekler");
        var evet = Ekle(kap, new Button { text = Metinler.Al(dogru) }, "secenek");
        var hayir = Ekle(kap, new Button { text = Metinler.Al(yanlis) }, "secenek");
        void Sec(bool deger)
        {
            // Yalnızca Açık–Kapalı satırlarında: çeşit 1 açılış, 0 kapanış
            if (dogru == "grafik.acik" && oku() != deger) SesCalar.MenuSesi(SesAdi.AyarAcKapa, cesit: deger ? 1 : 0);
            yaz(deger);
            AyarlariYenile();
        }
        Tikla(evet, () => Sec(true));
        Tikla(hayir, () => Sec(false));
        // Sağa ya da sola geçince hemen seçilir, ayrıca onay gerekmez (Safa, Oturum 51)
        evet.userData = (Action)(() => Sec(true));
        hayir.userData = (Action)(() => Sec(false));
        yenileyiciler.Add(() =>
        {
            Secili(evet, oku());
            Secili(hayir, !oku());
        });
        izgaralar[(int)s].Add(new VisualElement[] { evet, hayir });
        return satir;
    }

    void SecimSatiri(Sekme s, Ayar a) => SecimSatiri(s, "ayar.ad." + a, a.ToString(), () => OyunAyarlari.Acik(a), v => OyunAyarlari.Ver(a, v ? 1 : 0));

    // Kaydırıcılı satır; onizleme verilirse oynatılınca yalnızca bu satır kalır
    void KaydiriciSatiri(Sekme s, Ayar a, LeylekKamera.Onizleme onizleme = LeylekKamera.Onizleme.Yok)
    {
        VisualElement satir = SatirEkle(s, "ayar.ad." + a, a.ToString()), kap = Ekle(satir, new VisualElement(), "secenekler");
        OyunAyarlari.Tanim t = OyunAyarlari.Bilgi(a);
        var k = Ekle(kap, new SliderInt(t.enAz, t.enCok) { fill = true }, "kaydirici");
        var deger = Ekle(kap, new Label(), "deger");
        void Yaz() => deger.text = OyunAyarlari.Sayi(a).ToString("0.#", System.Globalization.CultureInfo.InvariantCulture) + t.birim;
        k.RegisterValueChangedCallback(e =>
        {
            OyunAyarlari.Ver(a, e.newValue);
            Yaz();
            if (onizleme != LeylekKamera.Onizleme.Yok) OnizlemeBaslat(satir, onizleme);
        });
        if (onizleme != LeylekKamera.Onizleme.Yok)
            k.RegisterCallback<NavigationSubmitEvent>(_ =>
            {
                if (DinlemeEngeli()) return;
                if (onizlenen != null) OnizlemeBitir();
                else OnizlemeBaslat(satir, onizleme);
            });
        yenileyiciler.Add(() =>
        {
            k.SetValueWithoutNotify(OyunAyarlari.Deger(a));
            Yaz();
        });
        izgaralar[(int)s].Add(new VisualElement[] { k });
    }

    void AyarlariYenile()
    {
        if (kok == null) return;
        foreach (Action y in yenileyiciler) y();
    }

    // Görüntü
    void GoruntuKur()
    {
        EkranBagla();
        SecimSatiri(Sekme.Goruntu, "grafik.vsync", "vsync", () => OyunAyarlari.VSync, OyunAyarlari.VSyncSec);

        fpsSatiri = SatirEkle(Sekme.Goruntu, "grafik.fps", "fps");
        VisualElement kap = Ekle(fpsSatiri, new VisualElement(), "secenekler");
        fpsKaydirici = Ekle(kap, new SliderInt(OyunAyarlari.EnAzFps, OyunAyarlari.EnCokFps + 1) { fill = true }, "kaydirici");
        fpsKutu = Ekle(kap, new TextField { isDelayed = true }, "kutu");
        fpsBilgi = YaziEkle(Sekme.Goruntu, null, "bilgi");
        izgaralar[(int)Sekme.Goruntu].Add(new VisualElement[] { fpsKaydirici });

        SecimSatiri(Sekme.Goruntu, "grafik.fpsSayac", "fpsSayac", () => OyunAyarlari.FpsGoster, OyunAyarlari.FpsGosterSec);
        // Ayrıntı satırı yalnızca sayaç açıkken görünür (gizliyken gezintiye girmez)
        fpsAyrintiSatiri = SecimSatiri(Sekme.Goruntu, "grafik.fpsAyrinti", "fpsAyrinti", () => OyunAyarlari.FpsAyrinti, OyunAyarlari.FpsAyrintiSec);

        fpsKaydirici.RegisterValueChangedCallback(e =>
        {
            int fps = e.newValue > OyunAyarlari.EnCokFps ? OyunAyarlari.Sinirsiz : e.newValue;
            FpsYazisiniGuncelle(fps);
            bekleyenFps = fps;
            fpsKayitBekliyor = true;
            fpsKayitIslemi?.Pause();
            fpsKayitIslemi = kok.schedule.Execute(FpsKaydiniBitir).StartingIn(fpsKayitGecikmesiMs);
        });
        // Kaydırıcıda A ya da Enter sayı kutusuna geçer
        fpsKaydirici.RegisterCallback<NavigationSubmitEvent>(_ => fpsKutu.Focus());
        fpsKutu.RegisterValueChangedCallback(e =>
        {
            if (!FpsCoz(e.newValue, out int fps))
            {
                FpsYazisiniGuncelle(OyunAyarlari.FpsSiniri);
                return;
            }
            fpsKayitBekliyor = false;
            fpsKayitIslemi?.Pause();
            OyunAyarlari.FpsSiniriSec(fps);
            AyarlariYenile();
        });
        yenileyiciler.Add(FpsYenile);
    }

    void FpsYenile()
    {
        int fps = fpsKayitBekliyor ? bekleyenFps : OyunAyarlari.FpsSiniri;
        fpsKaydirici.SetValueWithoutNotify(fps == OyunAyarlari.Sinirsiz ? fpsKaydirici.highValue : fps);
        FpsYazisiniGuncelle(fps);
        fpsSatiri.SetEnabled(!OyunAyarlari.VSync);
        fpsBilgi.text = Metinler.Al("grafik.fpsKapali");
        Goster(fpsBilgi, OyunAyarlari.VSync);
        Goster(fpsAyrintiSatiri, OyunAyarlari.FpsGoster);
    }

    // Yazıyı sayıya çevirir; sınırlara oturtur, sayı değilse false
    static bool FpsCoz(string yazi, out int fps)
    {
        fps = OyunAyarlari.Sinirsiz;
        string temiz = yazi == null ? "" : yazi.Trim();
        if (string.Equals(temiz, Metinler.Al("grafik.sinirsiz"), StringComparison.OrdinalIgnoreCase)) return true;
        if (!int.TryParse(temiz, out int sayi)) return false;
        fps = sayi > OyunAyarlari.EnCokFps ? OyunAyarlari.Sinirsiz : Mathf.Max(sayi, OyunAyarlari.EnAzFps);
        return true;
    }

    // Sürükleme bitince ya da kısa gecikmeyle diske yazılır
    void FpsKaydiniBitir()
    {
        fpsKayitIslemi?.Pause();
        if (!fpsKayitBekliyor) return;
        fpsKayitBekliyor = false;
        OyunAyarlari.FpsSiniriSec(bekleyenFps);
    }

    void FpsYazisiniGuncelle(int fps) => fpsKutu.SetValueWithoutNotify(fps == OyunAyarlari.Sinirsiz ? Metinler.Al("grafik.sinirsiz") : fps.ToString());

    // Ses
    void SesKur()
    {
        foreach (Ayar a in new[] { Ayar.SesGenel, Ayar.SesMuzik, Ayar.SesEfekt, Ayar.SesKonusma }) KaydiriciSatiri(Sekme.Ses, a);
        YaziEkle(Sekme.Ses, "ayar.sesBilgi", "bilgi");
    }

    // Kamera
    void KamerayiKur()
    {
        KaydiriciSatiri(Sekme.Kamera, Ayar.KameraUzakligi, LeylekKamera.Onizleme.Duz);
        KaydiriciSatiri(Sekme.Kamera, Ayar.GorusAcisi, LeylekKamera.Onizleme.Duz);
        KaydiriciSatiri(Sekme.Kamera, Ayar.HizGenislemesi, LeylekKamera.Onizleme.Hiz);
        KaydiriciSatiri(Sekme.Kamera, Ayar.YatisKamerasi, LeylekKamera.Onizleme.Yatis);
        SecimSatiri(Sekme.Kamera, Ayar.KameraTitremesi);
        SecimSatiri(Sekme.Kamera, Ayar.MiniHarita);
        SecimSatiri(Sekme.Kamera, Ayar.MiniHaritaDonusu);
    }

    // Oyun duruyor ama kamera çizilmeye devam eder (LeylekKamera). Ana menüde arkada oyun yoktur, önizleme açılmaz
    void OnizlemeBaslat(VisualElement satir, LeylekKamera.Onizleme tur)
    {
        if (onizlenen != null || anaMenuden || !Acik) return;
        if (kamera == null) kamera = FindAnyObjectByType<LeylekKamera>();
        if (kamera == null) return;
        onizlenen = satir;
        satir.AddToClassList("onizlenen");
        kok.AddToClassList("onizleme");
        kamera.onizleme = tur;
    }

    void OnizlemeBitir()
    {
        if (onizlenen == null) return;
        onizlenen.RemoveFromClassList("onizlenen");
        onizlenen = null;
        kok.RemoveFromClassList("onizleme");
        if (kamera != null) kamera.onizleme = LeylekKamera.Onizleme.Yok;
    }

    // Varsayılana dönüş: yalnızca açık sekmenin ayarları; iki basışla onaylanır
    void Sifirla()
    {
        if (!sifirlaOnayi)
        {
            SifirlaOnayiVer(true);
            return;
        }
        SifirlaOnayiVer(false);
        switch (sekme)
        {
            case Sekme.Goruntu:
                fpsKayitBekliyor = false;
                fpsKayitIslemi?.Pause();
                OyunAyarlari.GoruntuyuSifirla();
                EkranDene(OyunAyarlari.EkranVarsayilani, sifirla);
                break;
            case Sekme.Ses: Varsayilan(Ayar.SesGenel, Ayar.SesMuzik, Ayar.SesEfekt, Ayar.SesKonusma); break;
            case Sekme.Kontroller:
                Varsayilan(Ayar.FareHizi, Ayar.CubukHizi, Ayar.KameraTersi, Ayar.BurunTersi, Ayar.Titresim);
                Tuslar.Sifirla();
                break;
            case Sekme.Kamera: Varsayilan(Ayar.KameraUzakligi, Ayar.GorusAcisi, Ayar.HizGenislemesi, Ayar.YatisKamerasi, Ayar.KameraTitremesi, Ayar.MiniHarita, Ayar.MiniHaritaDonusu); break;
        }
        AyarlariYenile();
    }

    static void Varsayilan(params Ayar[] ayarlar)
    {
        foreach (Ayar a in ayarlar) OyunAyarlari.Varsayilan(a);
    }

    void SifirlaOnayiVer(bool onay)
    {
        sifirlaOnayi = onay;
        sifirla.text = Metinler.Al(onay ? "ayar.sifirlaOnay" : "tuslar.sifirla");
        sifirla.EnableInClassList("onay", onay);
    }

    // Kaydırıcı: yön tuşu ve klavye tek tek, sağ çubuk hızlı; sol çubuk yavaş başlar, basılı tutuldukça sağ çubuğun hızına çıkar
    const float cubukEsigi = 0.3f, tusIlkBekleme = 0.45f, tusTekrari = 0.12f, yavasSure = 0.8f, hizlanmaSuresi = 1.5f;
    float kaydirmaKesri, solSuresi, solYonu, tusBekleme;
    int tusYonu;

    SliderInt OdakliKaydirici()
    {
        for (VisualElement o = Odakli; o != null && o != ortaAyarlar; o = o.hierarchy.parent)
            if (o is SliderInt k) return k;
        return null;
    }

    void KaydiriciyiKolla(Gamepad gamepad, Keyboard klavye)
    {
        SliderInt k = OdakliKaydirici();
        int tus = 0;
        float sol = 0f, sagCubuk = 0f;
        if (k != null && k.enabledInHierarchy)
        {
            if (gamepad != null)
            {
                Vector2 l = gamepad.leftStick.ReadValue(), r = gamepad.rightStick.ReadValue();
                if (Mathf.Abs(l.x) > cubukEsigi && Mathf.Abs(l.x) > Mathf.Abs(l.y)) sol = l.x;
                if (Mathf.Abs(r.x) > cubukEsigi && Mathf.Abs(r.x) > Mathf.Abs(r.y)) sagCubuk = r.x;
                tus += (gamepad.dpad.right.isPressed ? 1 : 0) - (gamepad.dpad.left.isPressed ? 1 : 0);
            }
            if (klavye != null) tus += (klavye.rightArrowKey.isPressed ? 1 : 0) - (klavye.leftArrowKey.isPressed ? 1 : 0);
            tus = Math.Sign(tus);
        }
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);

        // Tek tek: her basış 1; basılı tutulunca kısa bir beklemeden sonra yavaşça sürer
        int adim = 0;
        if (tus != tusYonu)
        {
            tusYonu = tus;
            tusBekleme = tusIlkBekleme;
            adim = tus;
        }
        else if (tus != 0 && (tusBekleme -= dt) <= 0f)
        {
            tusBekleme += tusTekrari;
            adim = tus;
        }

        // Çubuklar: ilk itiş hemen bir adımdır; hız kaydırıcının uzunluğuna göredir
        if (sol == 0f || Mathf.Sign(sol) != Mathf.Sign(solYonu))
        {
            solSuresi = 0f;
            if (sol != 0f) adim += Math.Sign(sol);
        }
        else solSuresi += dt;
        solYonu = sol;
        float hiz = 0f;
        if (k != null)
        {
            float aralik = k.highValue - k.lowValue, yavas = Mathf.Max(4f, aralik / 27f), hizli = Mathf.Max(10f, aralik / 2.7f);
            hiz = sagCubuk != 0f ? sagCubuk * hizli : sol * Mathf.Lerp(yavas, hizli, Mathf.InverseLerp(yavasSure, yavasSure + hizlanmaSuresi, solSuresi));
        }
        if (hiz == 0f) kaydirmaKesri = 0f;
        else
        {
            kaydirmaKesri += hiz * dt;
            int tam = (int)kaydirmaKesri;
            kaydirmaKesri -= tam;
            adim += tam;
        }
        if (adim != 0 && k != null) k.value = Mathf.Clamp(k.value + adim, k.lowValue, k.highValue);
    }

    // Gezinme: solda sekmeler; ortada yukarı-aşağı satır, sağ-sol sütun değiştirir. En soldan sekmeye dönülür; kaydırıcıda sağ-sol değeri değiştirir
    VisualElement AyarKomsu(VisualElement odakli, NavigationMoveEvent.Direction yon)
    {
        bool saga = yon == NavigationMoveEvent.Direction.Right, sola = yon == NavigationMoveEvent.Direction.Left;
        if (odakli != null && solAyarlar.Contains(odakli))
        {
            if (!saga) return SolKomsu(ayarSolu, odakli, yon);
            if (odakli != ayarGeri) SekmeyeGir();
            return null;
        }

        if (odakli != null && (odakli == fpsKutu || fpsKutu.Contains(odakli))) odakli = fpsKaydirici;
        List<VisualElement[]> izgara = izgaralar[(int)sekme];
        int satir = -1, sutun = 0;
        for (int r = 0; r < izgara.Count && satir < 0; r++)
            for (int s = 0; s < izgara[r].Length; s++)
            {
                if (odakli == null || odakli != izgara[r][s] && !izgara[r][s].Contains(odakli)) continue;
                satir = r;
                sutun = s;
                break;
            }
        if (satir < 0) return sekmeDugmeleri[(int)sekme];

        if (saga || sola)
        {
            if (izgara[satir][0] is SliderInt) return null;
            for (int s = sutun + (sola ? -1 : 1); s >= 0 && s < izgara[satir].Length; s += sola ? -1 : 1)
            {
                if (!Odaklanir(izgara[satir][s])) continue;
                if (izgara[satir][s].userData is Action sec) sec();
                else if (!SecimMi(izgara[satir][s])) ayarSutunu = s;
                return izgara[satir][s];
            }
            return sola ? sekmeDugmeleri[(int)sekme] : null;
        }

        // Tek seçenekli satırdan geçerken eski sütun unutulmaz
        int acikSayisi = 0;
        foreach (VisualElement oge in izgara[satir]) if (Odaklanir(oge)) acikSayisi++;
        if (acikSayisi > 1 && !SecimMi(izgara[satir][0])) ayarSutunu = sutun;

        int adim = yon == NavigationMoveEvent.Direction.Up ? -1 : 1;
        for (int r = satir + adim; r >= 0 && r < izgara.Count; r += adim)
        {
            VisualElement[] sira = izgara[r];
            if (SeciliSecenek(sira) is VisualElement secili) return secili;
            int istenen = Mathf.Min(ayarSutunu, sira.Length - 1);
            if (Odaklanir(sira[istenen])) return sira[istenen];
            foreach (VisualElement oge in sira) if (Odaklanir(oge)) return oge;
        }
        return null;
    }

    static bool SecimMi(VisualElement oge) => oge.ClassListContains("secenek");

    // Seçenekli satırda o an geçerli olan; başka satırda null
    static VisualElement SeciliSecenek(VisualElement[] sira)
    {
        foreach (VisualElement oge in sira) if (SecimMi(oge) && oge.ClassListContains("secili") && Odaklanir(oge)) return oge;
        return null;
    }

    // Açıklama
    VisualElement AyarSatiriBul(VisualElement oge)
    {
        for (; oge != null && oge != ortaAyarlar; oge = oge.hierarchy.parent)
            if (ayarSatirlari.ContainsKey(oge)) return oge;
        return null;
    }

    void AciklamaGoster(VisualElement satir)
    {
        if (satir == seciliAyar) return;
        seciliAyar?.RemoveFromClassList("ayar-secili");
        seciliAyar = satir;
        satir.AddToClassList("ayar-secili");

        var (ad, kimlik) = ayarSatirlari[satir];
        aciklamaAd.text = Metinler.Al(ad);
        aciklamaMetin.text = Metinler.Al("ayar.aciklama." + kimlik);
        string oneri = Metinler.Bul("ayar.oneri." + kimlik);
        aciklamaOneri.text = oneri;
        Goster(aciklamaOneri, oneri != null);
    }

    // Kontroller: hassasiyet ve yönler, altında tuşlar
    void KontrolleriKur()
    {
        KaydiriciSatiri(Sekme.Kontroller, Ayar.FareHizi);
        KaydiriciSatiri(Sekme.Kontroller, Ayar.CubukHizi);
        SecimSatiri(Sekme.Kontroller, Ayar.KameraTersi);
        SecimSatiri(Sekme.Kontroller, Ayar.BurunTersi);
        SecimSatiri(Sekme.Kontroller, Ayar.Titresim);

        YaziEkle(Sekme.Kontroller, "ayar.grup.tuslar", "ayar-grup");
        VisualElement baslik = Ekle(sekmeSayfalari[(int)Sekme.Kontroller].contentContainer, new VisualElement(), "satir");
        Ekle(baslik, new Label(), "satir-yazi");
        Ekle(baslik, new Label(Metinler.Al("tuslar.klavye")), "sutun-yazi");
        Ekle(baslik, new Label(Metinler.Al("tuslar.gamepad")), "sutun-yazi");

        var islemler = (Tuslar.Islem[])Enum.GetValues(typeof(Tuslar.Islem));
        tusDugmeleri = new Button[islemler.Length, 2];
        foreach (var islem in islemler)
        {
            VisualElement satir = SatirEkle(Sekme.Kontroller, "islem." + islem, "islem." + islem);
            satir.AddToClassList("tus-satiri");
            for (int c = 0; c < 2; c++)
            {
                var cihaz = (Tuslar.Cihaz)c;
                var dugme = Ekle(satir, new Button(), "tus");
                dugme.SetEnabled(Tuslar.Degistirilebilir(islem, cihaz));
                Tikla(dugme, () => DinlemeyeBasla(islem, cihaz));
                tusDugmeleri[(int)islem, c] = dugme;
            }
            izgaralar[(int)Sekme.Kontroller].Add(new VisualElement[] { tusDugmeleri[(int)islem, 0], tusDugmeleri[(int)islem, 1] });
        }
        YaziEkle(Sekme.Kontroller, "tuslar.bilgi", "bilgi");
        TusYazilariniYenile();
    }

    void DinlemeyeBasla(Tuslar.Islem islem, Tuslar.Cihaz cihaz)
    {
        var dugme = tusDugmeleri[(int)islem, (int)cihaz];
        dugme.Clear();
        dugme.AddToClassList("bekliyor");
        dugme.text = Metinler.Al("tuslar.bekle");
        Tuslar.Dinle(islem, cihaz, () =>
        {
            dinlemeBitisKaresi = Time.frameCount;
            TusYazilariniYenile();
            if (Acik) dugme.Focus();
        });
    }

    void TusYazilariniYenile()
    {
        if (tusDugmeleri == null) return;
        for (int i = 0; i < tusDugmeleri.GetLength(0); i++)
            for (int c = 0; c < 2; c++)
                TusuCiz((Tuslar.Islem)i, (Tuslar.Cihaz)c);
    }

    void TusuCiz(Tuslar.Islem islem, Tuslar.Cihaz cihaz)
    {
        Button dugme = tusDugmeleri[(int)islem, (int)cihaz];
        dugme.RemoveFromClassList("bekliyor");
        dugme.text = "";
        dugme.Clear();

        // Kolda yürüme sol çubuktur: değiştirilemez ve Tuslar'da bağlaması yoktur
        bool pad = cihaz == Tuslar.Cihaz.Gamepad;
        string ad = Tuslar.Degistirilebilir(islem, cihaz) ? islem.ToString() : "leftStick";
        foreach (TusSimgesi simge in Tuslar.Simgeler(ad, pad, tusSatiriBoyu)) dugme.Add(simge);

        // Farenin yan tuşları simgeden ayırt edilemez, adı da yazılır
        if (pad) return;
        string yazi = Tuslar.Ad(islem, cihaz);
        if (yazi == Metinler.Al("tus.<Mouse>/forwardButton") || yazi == Metinler.Al("tus.<Mouse>/backButton"))
            Ekle(dugme, new Label(yazi), "tus-ek");
    }
}

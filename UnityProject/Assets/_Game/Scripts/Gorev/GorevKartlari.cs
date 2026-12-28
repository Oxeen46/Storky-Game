using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Cursor = UnityEngine.Cursor;
using Random = UnityEngine.Random;

// Görev kartları (Oturum 49): iş emri, soru, görev tamamlandı, yan görev kartı, pano, mini oyun kartı ve sonucu, son kartı.
// Açıkken zaman ve oyun girdisi durur. Arayüz GorevKart.uxml ve .uss dosyalarındadır; kendi UIDocument'ı ayrı bir nesnede kurulur.
// Kartta UI Toolkit odağı kullanılmaz: seçim, fare, klavye ve gamepad burada okunur.
public class GorevKartlari : MonoBehaviour
{
    public static bool Acik { get; private set; }

    // Bağlantılar
    [SerializeField] VisualTreeAsset kartAgaci;
    [SerializeField] PanelSettings panel;

    // Ayarlar
    [SerializeField] float siralama = 6f;
    [SerializeField, Min(0.01f)] float gecisSuresi = 0.2f;
    [Tooltip("Kart açılınca tuşların sayılmadığı süre (sn); zıplama ya da konuşma basışı kartı geçmesin.")]
    [SerializeField, Min(0f)] float girdiBeklemesi = 0.3f;
    [Tooltip("Kutlama kartlarında aynı bekleme (sn); damga görülsün.")]
    [SerializeField, Min(0f)] float kutlamaBeklemesi = 0.9f;
    [SerializeField, Range(0, 200)] int konfetiSayisi = 80;
    [SerializeField] float isinDonusHizi = 14f;
    [SerializeField, Min(0.01f)] float puanSayimSuresi = 0.8f;

    const int anaToplami = 10, yanToplami = 16, sonToplami = 4;
    const float cubukEsigi = 0.6f, ilkTekrar = 0.35f, sonrakiTekrar = 0.16f;
    const float damgaInisi = 0.18f, sarsintiSuresi = 0.22f, sarsintiGucu = 9f;
    const float konfetiYercekimi = 1100f, konfetiSonHizi = 300f;

    struct Konfeti
    {
        public VisualElement oge;
        public Vector2 yer, hiz;
        public float aci, donus;
        public bool ucuyor;
    }

    // Öğeler
    GameObject nesne;
    VisualElement kok, isinlar, konfetiKatmani;
    VisualElement kartIsEmri, kartSoru, kartTamam, kartYan, kartYanBitti, kartPano, kartMini, kartMiniSonuc, kartSon;
    VisualElement[] kartlar;
    Label isEmriBaslik, isEmriNo, isEmriAd, isEmriAlt, isEmriDamga;
    VisualElement isEmriBloklar;
    Button isEmriBasla, isEmriSonra;
    Label soruBaslik, soruMetin;
    Button soruEvet, soruHayir;
    Label tamamDamga, tamamAd, tamamSure, tamamKalan;
    VisualElement tamamNoktalar;
    Button tamamDevam;
    Label yanTur, yanAd, yanYer;
    VisualElement yanBloklar;
    Button yanGit, yanSonra;
    Label yanBittiDamga, yanBittiAd, yanBittiSure, yanBittiSayacYazi, yanBittiSayac;
    VisualElement yanBittiNoktalar;
    Button yanBittiDevam;
    Label panoBaslik, panoBos, detayAd, detayYer, detayNot;
    VisualElement panoMantar, panoIlanlar, panoDetay, detayBloklar;
    Button panoKapat, detayAl, detayGeri;
    VisualElement miniBant, miniKurallar;
    Label miniEtiket, miniAd, miniYer, miniNe, miniMadalyaBaslik, miniMadalya, miniRekor;
    Button miniOyna, miniSonra;
    Label sonucAd, sonucPuan, sonucBirim, sonucMadalyaAd, sonucSoz, sonucKim, sonucRekor, sonucDamga;
    VisualElement sonucMadalya, sonucSozKutu;
    Button sonucTekrar, sonucBitti;
    Label sonEtiket, sonAd, sonYan, sonSapka, sonNot;
    VisualElement sonSatirlar;
    Button sonDevam;

    // Durum
    LeylekGiris giris;
    bool girisBekliyor, girisOnce;
    int oturum;                     // her açılış ve kapanışta artar; yarıda kalan kart akışı bununla anlar
    int secim = -1, odak, geriDegeri;
    float gecis, gecisHedefi, kilitBitis;
    readonly List<(Button dugme, int deger)> secenekler = new List<(Button, int)>();

    // Canlandırma
    VisualElement kart;
    readonly List<(VisualElement oge, float an)> damgalar = new List<(VisualElement, float)>();
    Konfeti[] konfetiler;
    float konfetiAni = float.PositiveInfinity;
    int konfetiAdedi;
    Label sayimYazisi;
    int sayimHedefi, sayimYazilan;
    float sayimAni;
    Vector2 cubukYonu;
    float tekrarSayaci;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => Acik = false;

    void OnEnable()
    {
        Acik = false;
        Hazir();
    }

    void OnDisable()
    {
        Kapat();
        if (nesne != null) Destroy(nesne);
        nesne = null;
        kok = null;
    }

    bool Hazir()
    {
        if (nesne != null) return kok != null;
        if (kartAgaci == null || panel == null)
        {
            Debug.LogError("GorevKartlari: kart ağacı (GorevKart.uxml) ya da panel bağlı değil.", this);
            return false;
        }
        Kur();
        return kok != null;
    }

    // Çocuk UIDocument üsttekinin paneline girer; bu yüzden ayrı bir kök nesne açılır
    void Kur()
    {
        nesne = new GameObject("GorevKartlariArayuz");
        nesne.SetActive(false);
        var belge = nesne.AddComponent<UIDocument>();
        belge.panelSettings = panel;
        belge.visualTreeAsset = kartAgaci;
        belge.sortingOrder = siralama;
        nesne.SetActive(true);

        VisualElement koku = belge.rootVisualElement;
        koku.pickingMode = PickingMode.Ignore;
        kok = koku.Q<VisualElement>("kok");
        if (kok == null)
        {
            Debug.LogError("GorevKartlari: UXML içinde 'kok' bulunamadı.", this);
            return;
        }
        OgeleriBul();
        DugmeleriBagla();

        isinlar.generateVisualContent += IsinCiz;
        panoMantar.generateVisualContent += MantarCiz;

        konfetiler = new Konfeti[konfetiSayisi];
        for (int i = 0; i < konfetiler.Length; i++)
        {
            VisualElement e = Yeni(konfetiKatmani, "kk-konfeti");
            e.AddToClassList("kk-konfeti-" + i % 5);
            e.pickingMode = PickingMode.Ignore;
            Goster(e, false);
            konfetiler[i].oge = e;
        }
    }

    void OgeleriBul()
    {
        isinlar = kok.Q<VisualElement>("isinlar");
        konfetiKatmani = kok.Q<VisualElement>("konfeti");

        kartIsEmri = kok.Q<VisualElement>("kartIsEmri");
        kartSoru = kok.Q<VisualElement>("kartSoru");
        kartTamam = kok.Q<VisualElement>("kartTamam");
        kartYan = kok.Q<VisualElement>("kartYan");
        kartYanBitti = kok.Q<VisualElement>("kartYanBitti");
        kartPano = kok.Q<VisualElement>("kartPano");
        kartMini = kok.Q<VisualElement>("kartMini");
        kartMiniSonuc = kok.Q<VisualElement>("kartMiniSonuc");
        kartSon = kok.Q<VisualElement>("kartSon");
        kartlar = new[] { kartIsEmri, kartSoru, kartTamam, kartYan, kartYanBitti, kartPano, kartMini, kartMiniSonuc, kartSon };

        isEmriBaslik = kok.Q<Label>("isEmriBaslik");
        isEmriNo = kok.Q<Label>("isEmriNo");
        isEmriAd = kok.Q<Label>("isEmriAd");
        isEmriBloklar = kok.Q<VisualElement>("isEmriBloklar");
        isEmriBasla = kok.Q<Button>("isEmriBasla");
        isEmriSonra = kok.Q<Button>("isEmriSonra");
        isEmriAlt = kok.Q<Label>("isEmriAlt");
        isEmriDamga = kok.Q<Label>("isEmriDamga");

        soruBaslik = kok.Q<Label>("soruBaslik");
        soruMetin = kok.Q<Label>("soruMetin");
        soruEvet = kok.Q<Button>("soruEvet");
        soruHayir = kok.Q<Button>("soruHayir");

        tamamDamga = kok.Q<Label>("tamamDamga");
        tamamAd = kok.Q<Label>("tamamAd");
        tamamSure = kok.Q<Label>("tamamSure");
        tamamNoktalar = kok.Q<VisualElement>("tamamNoktalar");
        tamamKalan = kok.Q<Label>("tamamKalan");
        tamamDevam = kok.Q<Button>("tamamDevam");

        yanTur = kok.Q<Label>("yanTur");
        yanAd = kok.Q<Label>("yanAd");
        yanYer = kok.Q<Label>("yanYer");
        yanBloklar = kok.Q<VisualElement>("yanBloklar");
        yanGit = kok.Q<Button>("yanGit");
        yanSonra = kok.Q<Button>("yanSonra");

        yanBittiDamga = kok.Q<Label>("yanBittiDamga");
        yanBittiAd = kok.Q<Label>("yanBittiAd");
        yanBittiSure = kok.Q<Label>("yanBittiSure");
        yanBittiSayacYazi = kok.Q<Label>("yanBittiSayacYazi");
        yanBittiSayac = kok.Q<Label>("yanBittiSayac");
        yanBittiNoktalar = kok.Q<VisualElement>("yanBittiNoktalar");
        yanBittiDevam = kok.Q<Button>("yanBittiDevam");

        panoBaslik = kok.Q<Label>("panoBaslik");
        panoMantar = kok.Q<VisualElement>("panoMantar");
        panoIlanlar = kok.Q<VisualElement>("panoIlanlar");
        panoBos = kok.Q<Label>("panoBos");
        panoKapat = kok.Q<Button>("panoKapat");
        panoDetay = kok.Q<VisualElement>("panoDetay");
        detayAd = kok.Q<Label>("detayAd");
        detayYer = kok.Q<Label>("detayYer");
        detayNot = kok.Q<Label>("detayNot");
        detayBloklar = kok.Q<VisualElement>("detayBloklar");
        detayAl = kok.Q<Button>("detayAl");
        detayGeri = kok.Q<Button>("detayGeri");

        miniBant = kok.Q<VisualElement>("miniBant");
        miniEtiket = kok.Q<Label>("miniEtiket");
        miniAd = kok.Q<Label>("miniAd");
        miniYer = kok.Q<Label>("miniYer");
        miniNe = kok.Q<Label>("miniNe");
        miniKurallar = kok.Q<VisualElement>("miniKurallar");
        miniMadalyaBaslik = kok.Q<Label>("miniMadalyaBaslik");
        miniMadalya = kok.Q<Label>("miniMadalya");
        miniRekor = kok.Q<Label>("miniRekor");
        miniOyna = kok.Q<Button>("miniOyna");
        miniSonra = kok.Q<Button>("miniSonra");

        sonucAd = kok.Q<Label>("sonucAd");
        sonucPuan = kok.Q<Label>("sonucPuan");
        sonucBirim = kok.Q<Label>("sonucBirim");
        sonucMadalya = kok.Q<VisualElement>("sonucMadalya");
        sonucMadalyaAd = kok.Q<Label>("sonucMadalyaAd");
        sonucSozKutu = kok.Q<VisualElement>("sonucSozKutu");
        sonucSoz = kok.Q<Label>("sonucSoz");
        sonucKim = kok.Q<Label>("sonucKim");
        sonucRekor = kok.Q<Label>("sonucRekor");
        sonucDamga = kok.Q<Label>("sonucDamga");
        sonucTekrar = kok.Q<Button>("sonucTekrar");
        sonucBitti = kok.Q<Button>("sonucBitti");

        sonEtiket = kok.Q<Label>("sonEtiket");
        sonAd = kok.Q<Label>("sonAd");
        sonYan = kok.Q<Label>("sonYan");
        sonSatirlar = kok.Q<VisualElement>("sonSatirlar");
        sonSapka = kok.Q<Label>("sonSapka");
        sonNot = kok.Q<Label>("sonNot");
        sonDevam = kok.Q<Button>("sonDevam");

        sonucMadalya.Q<VisualElement>("sonucYildiz").generateVisualContent += MadalyaYildizi;
    }

    void DugmeleriBagla()
    {
        foreach (Button b in new[] { isEmriBasla, isEmriSonra, soruEvet, soruHayir, tamamDevam, yanGit, yanSonra, yanBittiDevam,
                     panoKapat, detayAl, detayGeri, miniOyna, miniSonra, sonucTekrar, sonucBitti, sonDevam })
            Bagla(b);
    }

    void Bagla(Button b)
    {
        b.focusable = false;
        b.clicked += () => Tikla(b);
        // Yalnızca fare gerçekten oynayınca seçim değişir; kart imlecin altında açılınca ilk seçim korunur
        b.RegisterCallback<PointerMoveEvent>(_ =>
        {
            int i = Sira(b);
            if (i >= 0 && i != odak) Odakla(i);
        });
    }

    // Kartlar
    public IEnumerator IsEmri(int no, bool tekrar, Action<bool> sonuc)
    {
        if (!Hazir()) { sonuc(true); yield break; }
        if (Engel) yield return EngelBekle();

        isEmriBaslik.text = Metinler.Al("kart.isemri.baslik");
        isEmriNo.text = string.Format(Metinler.Al("kart.isemri.no"), no, anaToplami);
        isEmriAd.text = Metinler.Al("gorev." + no + ".ad");
        Bloklar(isEmriBloklar, "gorev." + no, "kart.blok.kaybetme");
        isEmriBasla.text = Metinler.Al("kart.isemri.basla");
        isEmriSonra.text = Metinler.Al("kart.isemri.sonra");
        isEmriAlt.text = Metinler.Al("kart.isemri.alt");
        isEmriDamga.text = Metinler.Al("kart.isemri.damga");
        Goster(isEmriDamga, tekrar);

        int o = Ac(kartIsEmri, girdiBeklemesi);
        if (tekrar) Damgala(isEmriDamga, gecisSuresi);
        Secenekler(0, (isEmriBasla, 1), (isEmriSonra, 0));
        while (o == oturum && secim < 0) yield return null;
        if (o != oturum) yield break;

        bool basla = secim == 1;
        yield return Kapanis(o);
        if (o == oturum) sonuc(basla);
    }

    public IEnumerator Sor(string baslik, string metin, string evet, string hayir, Action<bool> sonuc)
    {
        if (!Hazir()) { sonuc(true); yield break; }
        if (Engel) yield return EngelBekle();

        soruBaslik.text = Metinler.Al(baslik);
        soruMetin.text = Metinler.Al(metin);
        soruEvet.text = Metinler.Al(evet);
        soruHayir.text = Metinler.Al(hayir);

        int o = Ac(kartSoru, girdiBeklemesi);
        Secenekler(0, (soruEvet, 1), (soruHayir, 0));
        while (o == oturum && secim < 0) yield return null;
        if (o != oturum) yield break;

        bool yanit = secim == 1;
        yield return Kapanis(o);
        if (o == oturum) sonuc(yanit);
    }

    public IEnumerator Tamamlandi(int no, float sure, int kalan)
    {
        if (!Hazir()) yield break;
        if (Engel) yield return EngelBekle();

        tamamDamga.text = Metinler.Al("kart.tamam.baslik");
        tamamAd.text = Metinler.Al("gorev." + no + ".ad");
        tamamSure.text = string.Format(Metinler.Al("kart.sure"), SureYazisi(sure));
        tamamKalan.text = kalan <= 0 ? Metinler.Al("kart.tamam.son")
            : kalan == 1 ? Metinler.Al("kart.tamam.kalan1") : string.Format(Metinler.Al("kart.tamam.kalan"), kalan);
        Noktalar(tamamNoktalar, anaToplami, anaToplami - Mathf.Max(0, kalan));
        tamamDevam.text = Metinler.Al("kart.devam");

        int o = Ac(kartTamam, kutlamaBeklemesi);
        Goster(isinlar, true);
        Damgala(tamamDamga, gecisSuresi + 0.1f);
        KonfetiHazirla(konfetiSayisi, gecisSuresi + 0.1f + damgaInisi);
        Secenekler(0, (tamamDevam, 0));
        while (o == oturum && secim < 0) yield return null;
        if (o != oturum) yield break;
        yield return Kapanis(o);
    }

    public IEnumerator YanKart(int no, Action<bool> sonuc)
    {
        if (!Hazir()) { sonuc(true); yield break; }
        if (Engel) yield return EngelBekle();

        string onek = "yan." + no;
        GorevYonetici.ListeSatiri satir = GorevYonetici.Liste().Find(s => s.kimlik == GorevYonetici.yanTabani + no);
        yanTur.text = satir.kimlik == 0 ? Metinler.Al("yan.ust")
            : string.Format(Metinler.Al("kart.yan.tur"), Metinler.Al("yan.ust"), Metinler.Al("kart.menu.grup." + Grup(satir.tur)));
        yanAd.text = Metinler.Al(onek + ".ad");
        yanYer.text = Metinler.Al(onek + ".yer");
        Bloklar(yanBloklar, onek, "kart.blok.kural");
        yanGit.text = Metinler.Al("kart.yan.git");
        yanSonra.text = Metinler.Al("kart.yan.sonra");

        int o = Ac(kartYan, girdiBeklemesi);
        Secenekler(0, (yanGit, 1), (yanSonra, 0));
        while (o == oturum && secim < 0) yield return null;
        if (o != oturum) yield break;

        bool basla = secim == 1;
        yield return Kapanis(o);
        if (o == oturum) sonuc(basla);
    }

    public IEnumerator YanBitti(int no, float sure, int toplam)
    {
        if (!Hazir()) yield break;
        if (Engel) yield return EngelBekle();

        yanBittiDamga.text = Metinler.Al("kart.yan.bitti");
        yanBittiAd.text = Metinler.Al("yan." + no + ".ad");
        yanBittiSure.text = string.Format(Metinler.Al("kart.sure"), SureYazisi(sure));
        yanBittiSayacYazi.text = Metinler.Al("kart.yan.sayac");
        yanBittiSayac.text = string.Format(Metinler.Al("kart.sayac"), toplam, yanToplami);
        Noktalar(yanBittiNoktalar, yanToplami, toplam);
        yanBittiDevam.text = Metinler.Al("kart.devam");

        int o = Ac(kartYanBitti, kutlamaBeklemesi);
        Damgala(yanBittiDamga, gecisSuresi + 0.1f);
        KonfetiHazirla(konfetiSayisi / 2, gecisSuresi + 0.1f + damgaInisi);
        Secenekler(0, (yanBittiDevam, 0));
        while (o == oturum && secim < 0) yield return null;
        if (o != oturum) yield break;
        yield return Kapanis(o);
    }

    public IEnumerator Pano(List<GorevYonetici.ListeSatiri> isler, Action<int> secilen)
    {
        if (!Hazir()) { secilen(0); yield break; }
        if (Engel) yield return EngelBekle();

        panoBaslik.text = Metinler.Al("pano.panosu");
        panoBos.text = Metinler.Al("kart.pano.bos");
        panoKapat.text = Metinler.Al("kart.pano.kapat");
        detayAl.text = Metinler.Al("kart.pano.al");
        detayGeri.text = Metinler.Al("kart.pano.geri");
        var ilanlar = new List<Button>();
        panoIlanlar.Clear();
        for (int i = 0; i < isler.Count; i++) ilanlar.Add(IlanKur(isler[i]));
        Goster(panoBos, isler.Count == 0);
        Goster(panoDetay, false);

        int o = Ac(kartPano, girdiBeklemesi), kimlik = 0, sonIlan = 0;
        while (true)
        {
            // Pano: ilanlar (değer: sıra + 1) ve kapatma
            secenekler.Clear();
            for (int i = 0; i < ilanlar.Count; i++) secenekler.Add((ilanlar[i], i + 1));
            secenekler.Add((panoKapat, 0));
            SecimBekle(0, sonIlan);
            while (o == oturum && secim < 0) yield return null;
            if (o != oturum) yield break;
            if (secim == 0) break;

            // Ayrıntı kâğıdı: ikinci onay
            sonIlan = secim - 1;
            GorevYonetici.ListeSatiri s = isler[sonIlan];
            DetayDoldur(s);
            Goster(panoDetay, true);
            kilitBitis = Time.unscaledTime + 0.15f;
            Secenekler(0, (detayAl, 1), (detayGeri, 0));
            while (o == oturum && secim < 0) yield return null;
            if (o != oturum) yield break;
            if (secim == 1) { kimlik = s.kimlik; break; }
            Goster(panoDetay, false);
            kilitBitis = Time.unscaledTime + 0.15f;
        }
        yield return Kapanis(o);
        if (o == oturum) secilen(kimlik);
    }

    public IEnumerator MiniKart(int oyun, int rekor, Action<bool> sonuc)
    {
        if (!Hazir()) { sonuc(true); yield break; }
        if (Engel) yield return EngelBekle();

        string onek = "mini." + oyun;
        for (int i = 0; i < 4; i++) miniBant.EnableInClassList("kk-mini-" + i, i == oyun);
        miniEtiket.text = Metinler.Al("kart.mini.etiket");
        miniAd.text = Metinler.Al(onek + ".ad");
        miniYer.text = Metinler.Al(onek + ".yer");
        miniNe.text = Metinler.Al(onek + ".ne");
        miniKurallar.Clear();
        string kural = Metinler.Bul(onek + ".kural");
        if (kural != null) Satirlar(miniKurallar, kural, true);
        miniMadalyaBaslik.text = Metinler.Al("kart.mini.madalyalar");
        miniMadalya.text = Metinler.Al(onek + ".madalya");
        miniRekor.text = rekor > 0 ? string.Format(Metinler.Al("kart.mini.rekor"), rekor) : Metinler.Al("kart.mini.rekorYok");
        miniOyna.text = Metinler.Al("kart.mini.oyna");
        miniSonra.text = Metinler.Al("kart.mini.sonra");

        int o = Ac(kartMini, girdiBeklemesi);
        Secenekler(0, (miniOyna, 1), (miniSonra, 0));
        while (o == oturum && secim < 0) yield return null;
        if (o != oturum) yield break;

        bool oyna = secim == 1;
        yield return Kapanis(o);
        if (o == oturum) sonuc(oyna);
    }

    public IEnumerator MiniSonuc(int oyun, int puan, int rekor, bool yeniRekor, int madalya, Action<bool> yeniden)
    {
        if (!Hazir()) { yeniden(false); yield break; }
        if (Engel) yield return EngelBekle();

        madalya = Mathf.Clamp(madalya, 0, 3);
        sonucAd.text = Metinler.Al("mini." + oyun + ".ad");
        sonucPuan.text = "0";
        sonucBirim.text = Metinler.Al("kart.mini.birim." + oyun);
        for (int i = 0; i < 4; i++) sonucMadalya.EnableInClassList("kk-madalya-" + i, i == madalya);
        sonucMadalya.Q<VisualElement>("sonucYildiz").MarkDirtyRepaint();
        sonucMadalyaAd.text = Metinler.Al("kart.mini.madalya." + madalya);

        string soz = Metinler.Bul("mini." + oyun + ".soz." + madalya), kim = Metinler.Bul("mini." + oyun + ".soz." + madalya + ".kim");
        Goster(sonucSozKutu, soz != null);
        sonucSoz.text = soz ?? "";
        Goster(sonucKim, kim != null);
        sonucKim.text = kim != null ? Metinler.Bul(kim) ?? kim : "";     // ad ya da "kisi.x" anahtarı

        sonucRekor.text = string.Format(Metinler.Al("kart.mini.rekor"), rekor);
        sonucDamga.text = Metinler.Al("kart.mini.yeniRekor");
        Goster(sonucDamga, yeniRekor);
        sonucTekrar.text = Metinler.Al("kart.mini.tekrar");
        sonucBitti.text = Metinler.Al("kart.mini.bitti");

        int o = Ac(kartMiniSonuc, kutlamaBeklemesi);
        sayimYazisi = sonucPuan;
        sayimHedefi = puan;
        sayimYazilan = 0;
        sayimAni = Time.unscaledTime + gecisSuresi;
        float inis = gecisSuresi + puanSayimSuresi;
        Damgala(sonucMadalya, inis);
        if (yeniRekor) Damgala(sonucDamga, inis + 0.3f);
        if (madalya > 0 || yeniRekor) KonfetiHazirla(konfetiSayisi * Mathf.Max(1, madalya) / 3, inis + damgaInisi);
        Secenekler(0, (sonucTekrar, 1), (sonucBitti, 0));
        while (o == oturum && secim < 0) yield return null;
        if (o != oturum) yield break;

        bool tekrar = secim == 1;
        yield return Kapanis(o);
        if (o == oturum) yeniden(tekrar);
    }

    public IEnumerator SonKarti(int son, int yanSayisi)
    {
        if (!Hazir()) yield break;
        if (Engel) yield return EngelBekle();

        sonEtiket.text = Metinler.Al("kart.son.etiket");
        sonAd.text = Metinler.Al("son." + son + ".ad");
        sonYan.text = string.Format(Metinler.Al("kart.son.yan"), yanSayisi, yanToplami);
        sonSatirlar.Clear();
        for (int i = 1; i <= sonToplami; i++)
        {
            bool goruldu = i == son || OyunKaydi.SapkaVar(i);
            VisualElement satir = Yeni(sonSatirlar, "kk-son-satir");
            satir.EnableInClassList("kk-son-simdi", i == son);
            satir.EnableInClassList("kk-son-gizli", !goruldu);
            Yazi(satir, Metinler.Al("kart.son.aralik." + i), "kk-son-aralik");
            Yazi(satir, Metinler.Al(goruldu ? "son." + i + ".ad" : "kart.son.bilinmiyor"), "kk-son-ad");
        }
        string sapka = Metinler.Bul("son." + son + ".sapka");
        Goster(sonSapka, sapka != null);
        sonSapka.text = sapka != null ? string.Format(Metinler.Al("kart.son.sapka"), sapka) : "";
        sonNot.text = Metinler.Al("kart.son.not");
        sonDevam.text = Metinler.Al("kart.devam");

        int o = Ac(kartSon, kutlamaBeklemesi + 0.4f);
        Goster(isinlar, true);
        KonfetiHazirla(konfetiSayisi, gecisSuresi + 0.2f);
        Secenekler(0, (sonDevam, 0));
        while (o == oturum && secim < 0) yield return null;
        if (o != oturum) yield break;
        yield return Kapanis(o);
    }

    // Açma ve kapama
    // Her durumda temiz döner: görev sıfırlanırken de çağrılır (o sırada kart akışı durdurulmuş olabilir)
    public void Kapat()
    {
        oturum++;
        if (Acik) Birak();
        GirisiGeriVer();
        Gizle();
    }

    static bool Engel => AyarlarMenusu.Acik || HaritaEkrani.Mesgul || HataBildirimi.Mesgul;

    // Kart menünün üstüne açılmaz; menü oyun girdisini geri verdikten sonra açılır
    IEnumerator EngelBekle()
    {
        while (Engel) yield return null;
        yield return null;
        yield return null;
    }

    int Ac(VisualElement yeni, float bekleme)
    {
        oturum++;
        if (!girisBekliyor)
        {
            if (giris == null) giris = FindAnyObjectByType<LeylekGiris>();
            if (giris != null)
            {
                girisOnce = giris.etkin;
                girisBekliyor = true;
            }
        }
        if (giris != null) giris.etkin = false;

        Acik = true;
        Time.timeScale = 0f;
        InputSystem.PauseHaptics();

        AnimasyonuSifirla();
        foreach (VisualElement k in kartlar) Goster(k, k == yeni);
        kart = yeni;
        if (kok.focusController?.focusedElement is VisualElement f) f.Blur();
        secenekler.Clear();
        secim = -1;
        gecis = 0f;
        gecisHedefi = 1f;
        kok.style.opacity = 0f;
        kok.RemoveFromClassList("kk-gizli");
        kilitBitis = Time.unscaledTime + bekleme;
        return oturum;
    }

    IEnumerator Kapanis(int o)
    {
        gecisHedefi = 0f;
        float bitis = Time.unscaledTime + gecisSuresi;
        while (o == oturum && Time.unscaledTime < bitis) yield return null;
        if (o != oturum) yield break;

        Gizle();
        Birak();
        yield return null;      // onay basışı leyleği zıplatmasın
        if (o == oturum) GirisiGeriVer();
    }

    void Gizle()
    {
        if (kok == null) return;
        AnimasyonuSifirla();
        kok.AddToClassList("kk-gizli");
    }

    void Birak()
    {
        Acik = false;
        InputSystem.ResumeHaptics();
        if (AnaMenu.Acik) return;       // zamanı ve imleci ana menü yönetir
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void GirisiGeriVer()
    {
        if (!girisBekliyor) return;
        girisBekliyor = false;
        if (giris != null) giris.etkin = girisOnce;
    }

    // Seçenekler
    void Secenekler(int geri, params (Button dugme, int deger)[] liste)
    {
        secenekler.Clear();
        secenekler.AddRange(liste);
        SecimBekle(geri, 0);
    }

    void SecimBekle(int geri, int ilk)
    {
        secim = -1;
        geriDegeri = geri;
        Odakla(Mathf.Clamp(ilk, 0, secenekler.Count - 1));
    }

    void Odakla(int sira)
    {
        foreach (var (dugme, _) in secenekler) dugme.RemoveFromClassList("kk-odak");
        odak = sira;
        secenekler[odak].dugme.AddToClassList("kk-odak");
    }

    int Sira(Button b)
    {
        for (int i = 0; i < secenekler.Count; i++)
            if (secenekler[i].dugme == b) return i;
        return -1;
    }

    bool Bekliyor => secim < 0 && gecisHedefi > 0f && Time.unscaledTime >= kilitBitis;

    void Tikla(Button b)
    {
        if (!Acik || !Bekliyor) return;
        int i = Sira(b);
        if (i >= 0) secim = secenekler[i].deger;
    }

    // Girdi
    void Update()
    {
        if (!Acik || kok == null) return;
        Canlandir(Mathf.Min(Time.unscaledDeltaTime, 0.05f));
        if (HataBildirimi.Mesgul) return;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = !LeylekGiris.GamepadKullaniliyor;
        Girdi();
    }

    void Girdi()
    {
        var klavye = Keyboard.current;
        var gamepad = Gamepad.current;

        // Yön (ekranda y aşağı): tuşlar tek basış, sol çubuk tekrarlı
        Vector2 yon = Vector2.zero;
        if (klavye != null)
        {
            if (klavye.upArrowKey.wasPressedThisFrame || klavye.wKey.wasPressedThisFrame) yon = new Vector2(0f, -1f);
            else if (klavye.downArrowKey.wasPressedThisFrame || klavye.sKey.wasPressedThisFrame) yon = new Vector2(0f, 1f);
            else if (klavye.leftArrowKey.wasPressedThisFrame || klavye.aKey.wasPressedThisFrame) yon = new Vector2(-1f, 0f);
            else if (klavye.rightArrowKey.wasPressedThisFrame || klavye.dKey.wasPressedThisFrame) yon = new Vector2(1f, 0f);
        }
        if (gamepad != null && yon == Vector2.zero)
        {
            if (gamepad.dpad.up.wasPressedThisFrame) yon = new Vector2(0f, -1f);
            else if (gamepad.dpad.down.wasPressedThisFrame) yon = new Vector2(0f, 1f);
            else if (gamepad.dpad.left.wasPressedThisFrame) yon = new Vector2(-1f, 0f);
            else if (gamepad.dpad.right.wasPressedThisFrame) yon = new Vector2(1f, 0f);
            else
            {
                Vector2 c = gamepad.leftStick.ReadValue();
                if (c.magnitude < cubukEsigi) { cubukYonu = Vector2.zero; tekrarSayaci = 0f; }
                else
                {
                    Vector2 d = Mathf.Abs(c.x) > Mathf.Abs(c.y) ? new Vector2(Mathf.Sign(c.x), 0f) : new Vector2(0f, -Mathf.Sign(c.y));
                    tekrarSayaci -= Time.unscaledDeltaTime;
                    if (d != cubukYonu || tekrarSayaci <= 0f)
                    {
                        tekrarSayaci = d != cubukYonu ? ilkTekrar : sonrakiTekrar;
                        cubukYonu = d;
                        yon = d;
                    }
                }
            }
        }
        if (!Bekliyor || secenekler.Count == 0) return;
        if (yon != Vector2.zero) Gez(yon);

        bool onay = klavye != null && (klavye.enterKey.wasPressedThisFrame || klavye.numpadEnterKey.wasPressedThisFrame || klavye.spaceKey.wasPressedThisFrame)
                    || gamepad != null && gamepad.buttonSouth.wasPressedThisFrame;
        bool geri = klavye != null && klavye.escapeKey.wasPressedThisFrame || gamepad != null && gamepad.buttonEast.wasPressedThisFrame;
        if (geri) secim = geriDegeri;
        else if (onay) secim = secenekler[odak].deger;
    }

    // Bakılan yöndeki en yakın düğme
    void Gez(Vector2 yon)
    {
        Vector2 bas = secenekler[odak].dugme.worldBound.center;
        int en = -1;
        float enPuan = float.MaxValue;
        for (int i = 0; i < secenekler.Count; i++)
        {
            if (i == odak) continue;
            Vector2 d = secenekler[i].dugme.worldBound.center - bas;
            float ileri = Vector2.Dot(d, yon);
            if (ileri < 8f) continue;
            float puan = ileri + 2f * Mathf.Abs(d.x * yon.y - d.y * yon.x);
            if (puan < enPuan) { enPuan = puan; en = i; }
        }
        if (en >= 0) Odakla(en);
    }

    // Canlandırma: açılış ve kapanış, damga, sarsıntı, ışın, konfeti, puan sayımı
    void AnimasyonuSifirla()
    {
        damgalar.Clear();
        sayimYazisi = null;
        konfetiAni = float.PositiveInfinity;
        if (konfetiler != null)
            for (int i = 0; i < konfetiler.Length; i++)
            {
                konfetiler[i].ucuyor = false;
                Goster(konfetiler[i].oge, false);
            }
        Goster(isinlar, false);
    }

    void Damgala(VisualElement oge, float gecikme)
    {
        oge.style.opacity = 0f;
        damgalar.Add((oge, Time.unscaledTime + gecikme));
    }

    void KonfetiHazirla(int adet, float gecikme)
    {
        konfetiAdedi = Mathf.Min(adet, konfetiler.Length);
        konfetiAni = Time.unscaledTime + gecikme;
    }

    void Canlandir(float dt)
    {
        float simdi = Time.unscaledTime;
        gecis = Mathf.MoveTowards(gecis, gecisHedefi, dt / gecisSuresi);
        float y = 1f - (1f - gecis) * (1f - gecis) * (1f - gecis);
        kok.style.opacity = y;

        Vector2 sarsinti = Vector2.zero;
        for (int i = 0; i < damgalar.Count; i++)
        {
            (VisualElement oge, float an) = damgalar[i];
            float t = simdi - an;
            if (t < 0f) continue;
            float b = 1f + 1.6f * Mathf.Pow(1f - Mathf.Clamp01(t / damgaInisi), 2f);
            oge.style.scale = new Scale(new Vector2(b, b));
            oge.style.opacity = Mathf.Clamp01(t / 0.08f);
            float s = (t - damgaInisi) / sarsintiSuresi;
            if (s > 0f && s < 1f) sarsinti = Random.insideUnitCircle * (sarsintiGucu * (1f - s));
        }

        if (kart != null)
        {
            float boyut = Mathf.Lerp(0.9f, 1f, y);
            kart.style.scale = new Scale(new Vector2(boyut, boyut));
            kart.style.translate = new Translate(sarsinti.x, (1f - y) * 40f + sarsinti.y);
        }
        isinlar.style.rotate = new Rotate(simdi * isinDonusHizi % 360f);

        if (sayimYazisi != null)
        {
            float o = Mathf.Clamp01((simdi - sayimAni) / puanSayimSuresi);
            int deger = Mathf.RoundToInt(sayimHedefi * (1f - (1f - o) * (1f - o)));
            if (deger != sayimYazilan)
            {
                sayimYazilan = deger;
                sayimYazisi.text = deger.ToString();
            }
        }

        KonfetiCiz(dt, simdi);
    }

    void KonfetiCiz(float dt, float simdi)
    {
        float en = kok.resolvedStyle.width, boy = kok.resolvedStyle.height;
        if (float.IsNaN(en) || en < 1f) { en = 1920f; boy = 1080f; }

        if (simdi >= konfetiAni)
        {
            konfetiAni = float.PositiveInfinity;
            for (int i = 0; i < konfetiAdedi; i++)
            {
                ref Konfeti k = ref konfetiler[i];
                k.ucuyor = true;
                k.yer = new Vector2(en * 0.5f + Random.Range(-380f, 380f), boy * 0.45f + Random.Range(-80f, 80f));
                k.hiz = new Vector2(Random.Range(-700f, 700f), Random.Range(-1100f, -300f));
                k.aci = Random.Range(0f, 360f);
                k.donus = Random.Range(-540f, 540f);
                Goster(k.oge, true);
            }
        }

        for (int i = 0; i < konfetiler.Length; i++)
        {
            ref Konfeti k = ref konfetiler[i];
            if (!k.ucuyor) continue;
            k.hiz.x *= Mathf.Exp(-1.2f * dt);
            k.hiz.y = Mathf.Min(k.hiz.y + konfetiYercekimi * dt, konfetiSonHizi);
            k.yer += k.hiz * dt;
            k.aci += k.donus * dt;
            if (k.yer.y > boy + 30f)
            {
                k.ucuyor = false;
                Goster(k.oge, false);
                continue;
            }
            k.oge.style.translate = new Translate(k.yer.x, k.yer.y);
            k.oge.style.rotate = new Rotate(k.aci);
            k.oge.style.scale = new Scale(new Vector2(1f, Mathf.Cos(k.aci * Mathf.Deg2Rad * 2f)));
        }
    }

    // İçerik
    void Bloklar(VisualElement ust, string onek, string kuralBasligi)
    {
        ust.Clear();
        Blok(ust, "kart.blok.ne", Metinler.Bul(onek + ".ne"), "kk-blok-ne", false);
        Blok(ust, "kart.blok.yap", Metinler.Bul(onek + ".yap"), "kk-blok-yap", true);
        Blok(ust, kuralBasligi, Metinler.Bul(onek + ".kural"), "kk-blok-kural", false);
    }

    static void Blok(VisualElement ust, string baslik, string metin, string sinif, bool madde)
    {
        if (string.IsNullOrEmpty(metin)) return;
        VisualElement blok = Yeni(ust, "kk-blok");
        blok.AddToClassList(sinif);
        Yazi(blok, Metinler.Al(baslik), "kk-blok-baslik");
        Satirlar(blok, metin, madde);
    }

    // \n ile ayrılan satırlar; birden çoksa ve istenirse maddeli
    static void Satirlar(VisualElement ust, string metin, bool madde)
    {
        string[] satirlar = metin.Split('\n');
        bool maddeli = madde && satirlar.Length > 1;
        foreach (string s in satirlar)
        {
            if (!maddeli) { Yazi(ust, s, "kk-metin"); continue; }
            VisualElement satir = Yeni(ust, "kk-madde");
            Yeni(satir, "kk-madde-nokta");
            Yazi(satir, s, "kk-metin");
        }
    }

    Button IlanKur(GorevYonetici.ListeSatiri s)
    {
        bool gece = s.tur == GorevYonetici.IsTuru.Gece;
        var ilan = new Button();
        ilan.AddToClassList("kk-ilan");
        ilan.EnableInClassList("kk-ilan-gece", gece);
        ilan.style.rotate = new Rotate((s.kimlik * 37 % 7 - 3) * 0.9f);
        Yeni(ilan, "kk-ilan-golge");
        VisualElement kagit = Yeni(ilan, "kk-ilan-kagit");
        if (gece) Yeni(Yeni(kagit, "kk-ay"), "kk-ay-ic");
        Yazi(kagit, s.ad, "kk-ilan-ad");
        Yazi(kagit, s.yer, "kk-ilan-yer");
        Yazi(kagit, s.alt, "kk-ilan-alt");
        if (gece) Yazi(kagit, Metinler.Al("kart.pano.gece"), "kk-ilan-not");
        Yeni(Yeni(ilan, "kk-igne"), "kk-igne-parlak");
        panoIlanlar.Add(ilan);
        Bagla(ilan);
        return ilan;
    }

    void DetayDoldur(GorevYonetici.ListeSatiri s)
    {
        bool gece = s.tur == GorevYonetici.IsTuru.Gece;
        detayAd.text = s.ad;
        detayYer.text = s.yer;
        detayNot.text = gece ? Metinler.Al("kart.pano.gece") : "";
        Goster(detayNot, gece);
        Bloklar(detayBloklar, gece ? "pano" : "yan." + (s.kimlik - GorevYonetici.yanTabani), "kart.blok.kural");
    }

    static void Noktalar(VisualElement ust, int adet, int dolu)
    {
        ust.Clear();
        for (int i = 0; i < adet; i++) Yeni(ust, "kk-nokta").EnableInClassList("kk-nokta-dolu", i < dolu);
    }

    // İş türünün liste grubu: 0 hikâye, 1 pano, 2 dünya, 3 adalar, 4 mini oyun
    internal static int Grup(GorevYonetici.IsTuru tur) =>
        tur == GorevYonetici.IsTuru.Ana ? 0 : tur == GorevYonetici.IsTuru.Acik ? 2 : tur == GorevYonetici.IsTuru.Ada ? 3 : tur == GorevYonetici.IsTuru.Mini ? 4 : 1;

    static string SureYazisi(float saniye)
    {
        TimeSpan t = TimeSpan.FromSeconds(Mathf.Max(0f, saniye));
        return t.TotalHours >= 1.0 ? $"{(int)t.TotalHours}:{t.Minutes:00}:{t.Seconds:00}" : $"{t.Minutes}:{t.Seconds:00}";
    }

    static VisualElement Yeni(VisualElement ust, string sinif)
    {
        var e = new VisualElement();
        e.AddToClassList(sinif);
        ust.Add(e);
        return e;
    }

    static Label Yazi(VisualElement ust, string metin, string sinif)
    {
        var l = new Label(metin);
        l.AddToClassList(sinif);
        ust.Add(l);
        return l;
    }

    static void Goster(VisualElement oge, bool acik) => oge.style.display = acik ? DisplayStyle.Flex : DisplayStyle.None;

    // Çizimler
    static void IsinCiz(MeshGenerationContext c)
    {
        Rect r = c.visualElement.contentRect;
        Painter2D p = c.painter2D;
        Vector2 m = r.center;
        float yaricap = r.width * 0.5f;
        const int adet = 18;
        for (int kat = 0; kat < 2; kat++)
        {
            p.fillColor = new Color(1f, 0.84f, 0.28f, kat == 0 ? 0.07f : 0.11f);
            float boy = yaricap * (kat == 0 ? 1f : 0.62f), yari = Mathf.PI / adet * (kat == 0 ? 0.5f : 0.28f);
            for (int i = 0; i < adet; i++)
            {
                float a = i * 2f * Mathf.PI / adet;
                p.BeginPath();
                p.MoveTo(m);
                p.LineTo(m + new Vector2(Mathf.Cos(a - yari), Mathf.Sin(a - yari)) * boy);
                p.LineTo(m + new Vector2(Mathf.Cos(a + yari), Mathf.Sin(a + yari)) * boy);
                p.ClosePath();
                p.Fill();
            }
        }
    }

    // Mantarın gözenekleri; her çizimde aynı yerde
    static void MantarCiz(MeshGenerationContext c)
    {
        Rect r = c.visualElement.contentRect;
        if (r.width < 1f || r.height < 1f) return;
        Painter2D p = c.painter2D;
        var rastgele = new System.Random(17);
        for (int ton = 0; ton < 2; ton++)
        {
            p.fillColor = ton == 0 ? new Color(0.42f, 0.27f, 0.14f, 0.32f) : new Color(0.93f, 0.76f, 0.52f, 0.35f);
            for (int i = 0; i < 220; i++)
            {
                var yer = new Vector2((float)rastgele.NextDouble() * (r.width - 16f) + 8f, (float)rastgele.NextDouble() * (r.height - 16f) + 8f);
                p.BeginPath();
                p.Arc(yer, 1.5f + (float)rastgele.NextDouble() * 3f, 0f, 360f);
                p.Fill();
            }
        }
    }

    static void MadalyaYildizi(MeshGenerationContext c)
    {
        Rect r = c.visualElement.contentRect;
        Painter2D p = c.painter2D;
        p.fillColor = new Color(1f, 0.98f, 0.92f, 0.92f);
        Yildiz(p, r.center, r.width * 0.5f);
        p.Fill();
    }

    // Beş kollu yıldız yolu (haritadaki ana görev işareti de kullanır)
    internal static void Yildiz(Painter2D p, Vector2 merkez, float yaricap)
    {
        p.BeginPath();
        for (int i = 0; i < 10; i++)
        {
            float a = -Mathf.PI * 0.5f + i * Mathf.PI / 5f, u = i % 2 == 0 ? yaricap : yaricap * 0.47f;
            Vector2 n = merkez + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * u;
            if (i == 0) p.MoveTo(n); else p.LineTo(n);
        }
        p.ClosePath();
    }
}

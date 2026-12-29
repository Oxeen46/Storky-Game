using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

// Görevin ekrandaki yazıları: sağda hedef, üst ortada süre ve uyarı, dünyadaki hedefin üstünde uzaklığıyla nokta, altta ipucu ve altyazı, solda adres fişi,
// ortada görev adı ve teslimat damgası, konuşma kutusu, kenar kızarması ve siyah perde.
// Ne gösterileceğini GorevYonetici ve Diyalog söyler. Menü, harita ve çizgi roman açıkken gizlenir.
[RequireComponent(typeof(UIDocument))]
[DefaultExecutionOrder(1100)]     // kameradan sonra
public class GorevEkrani : MonoBehaviour
{
    // Ayarlar
    [Tooltip("İşaretin ekran kenarından en az uzaklığı (1080p pikseli).")]
    [SerializeField] float kenarPayi = 90f;
    [SerializeField] float bildirimSuresi = 3.6f;
    public const float tamamSuresi = 5f;

    // Ayarlar: ses
    [Tooltip("Dolarken saat tıkı veren tehlike göstergelerinin yazı anahtarları.")]
    [SerializeField] string[] tikliGostergeler = { "gorev.3.fark", "gorev.gorunme", "gorev.10.isik", "yan.11.h.isabet" };
    [Tooltip("İki tık arası: gösterge boşken ve doluyken (sn).")]
    [SerializeField] Vector2 tikAraligi = new Vector2(0.7f, 0.16f);
    [Tooltip("Sayımın sonunda \"Go!\" sesi veren yazıların anahtarları.")]
    [SerializeField] string[] baslaYazilari = { "mini.basla", "yan.6.h.basla" };

    // Durum: ses
    string sesliHedef, gostergeAnahtari, sesliSoru;
    bool hedefSesi;
    float gostergeOrani, sonTik = float.NegativeInfinity, bildirimSesAni = float.NegativeInfinity;

    // Öğeler
    [Tooltip("Konuşanların yüzleri (Yuz_*). Kaynak/Gorev/GorevKur.cs bağlar.")]
    [SerializeField] Texture2D[] yuzler = { };
    VisualElement kok, hedef, isaret, isaretOk, bildirim, tamam, tamamSerit, ipucu, diyalog, fis, kenar, altyazi, perde, donma, diyalogYuz;
    Label hedefYazi, isaretYazi, bildirimUst, bildirimAd, diyalogMetin, diyalogAd, sureYazi, fisYazi, damga, altyaziAd, altyaziMetin, perdeUst, perdeAlt, tamamAd, tamamYazi;
    VisualElement gosterge, gostergeDolu, puan, emzik, cerceve, cerceveResim, soru;
    Label gostergeYazi, puanUst, puanSayi, emzikYazi, soruSure, soruYazi, buyuk, uyari;
    readonly Label[] dunyaYazilari = new Label[4];
    readonly Vector3?[] dunyaYerleri = new Vector3?[4];
    readonly float[] dunyaBoylari = new float[4];

    // Durum
    bool hedefVar, isaretVar;
    Vector3 hedefKonum;
    const float emzikSuresi = 3f;
    float tamamGecen = float.PositiveInfinity, ipucuGorunum, bildirimZamani = float.NegativeInfinity;
    string ipucuAnahtar, dersAnahtar, cizilenIpucu;
    float donmaGucu;
    bool cizilenGamepad;
    int yazilanMetre = -1, yazilanSure = -1;
    float damgaZamani = float.NegativeInfinity, altyaziBitis, kenarGucu, perdeGucu;
    bool sureVar, gostergeVar, puanVar, cerceveVar, soruVar;
    float emzikZamani = float.NegativeInfinity, buyukZamani = float.NegativeInfinity, buyukSuresi;
    string yazilanPuan, yazilanPuanUst;
    Texture2D kenarDoku;

    void OnEnable()
    {
        kok = GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("kok");
        hedef = kok.Q<VisualElement>("hedef");
        hedefYazi = kok.Q<Label>("hedefYazi");
        isaret = kok.Q<VisualElement>("isaret");
        isaretOk = kok.Q<VisualElement>("isaretOk");
        isaretYazi = kok.Q<Label>("isaretYazi");
        bildirim = kok.Q<VisualElement>("bildirim");
        bildirimUst = kok.Q<Label>("bildirimUst");
        bildirimAd = kok.Q<Label>("bildirimAd");
        tamam = kok.Q<VisualElement>("tamam");
        tamamSerit = kok.Q<VisualElement>("tamamSerit");
        tamamAd = kok.Q<Label>("tamamAd");
        tamamYazi = kok.Q<Label>("tamamYazi");
        Goster(tamam, false);
        sonraki = kok.Q<VisualElement>("sonraki");
        sonrakiAd = kok.Q<Label>("sonrakiAd");
        kok.Q<Label>("sonrakiUst").text = Metinler.Al("sonraki.ust");
        sonraki.Add(sonrakiTus = new TusluYazi());
        SonrakiKapat();
        Goster(sonraki, false);
        ipucu = kok.Q<VisualElement>("ipucu");
        diyalog = kok.Q<VisualElement>("diyalog");
        diyalogMetin = kok.Q<Label>("diyalogMetin");
        diyalogAd = kok.Q<Label>("diyalogAd");
        diyalogTus = kok.Q<VisualElement>("diyalogTus");
        diyalogYuz = kok.Q<VisualElement>("diyalogYuz");
        yazilanYuz = yazilanSoz = null;
        donma = kok.Q<VisualElement>("donma");
        uyari = kok.Q<Label>("uyari");
        diyalog.parent.Add(diyalogAtla = new AtlamaIpucu());
        cizilenDiyalogKol = null;
        fis = kok.Q<VisualElement>("fis");
        fisYazi = kok.Q<Label>("fisYazi");
        kok.Q<Label>("fisUst").text = Metinler.Al("gorev.adres");
        sureYazi = kok.Q<Label>("sure");
        damga = kok.Q<Label>("damga");
        kenar = kok.Q<VisualElement>("kenar");
        altyazi = kok.Q<VisualElement>("altyazi");
        altyaziAd = kok.Q<Label>("altyaziAd");
        altyaziMetin = kok.Q<Label>("altyaziMetin");
        perde = kok.parent.Q<VisualElement>("perde");
        perdeUst = perde.Q<Label>("perdeUst");
        perdeAlt = perde.Q<Label>("perdeAlt");
        gosterge = kok.Q<VisualElement>("gosterge");
        gostergeDolu = kok.Q<VisualElement>("gostergeDolu");
        gostergeYazi = kok.Q<Label>("gostergeYazi");
        puan = kok.Q<VisualElement>("puan");
        puanUst = kok.Q<Label>("puanUst");
        puanSayi = kok.Q<Label>("puanSayi");
        emzik = kok.Q<VisualElement>("emzik");
        emzikYazi = kok.Q<Label>("emzikYazi");
        if (emzik.childCount < 2) emzik.Insert(0, new GorevSimgesi(GorevSimgesi.Tur.Emzik, 66f));
        cerceve = kok.Q<VisualElement>("cerceve");
        cerceveResim = kok.Q<VisualElement>("cerceveResim");
        soru = kok.Q<VisualElement>("soru");
        soruSure = kok.Q<Label>("soruSure");
        soruYazi = kok.Q<Label>("soruYazi");
        buyuk = kok.Q<Label>("buyuk");
        for (int i = 0; i < dunyaYazilari.Length; i++)
        {
            dunyaYazilari[i] = new Label { pickingMode = PickingMode.Ignore };
            dunyaYazilari[i].AddToClassList("gv-dunya-yazi");
            kok.Insert(0, dunyaYazilari[i]);
            Goster(dunyaYazilari[i], false);
        }
        if (kenarDoku == null) kenarDoku = KenarDokusu();
        kenar.style.backgroundImage = new StyleBackground(kenarDoku);
        foreach (VisualElement v in new[] { fis, sureYazi, damga, kenar, altyazi, perde, gosterge, puan, emzik, cerceve, soru, buyuk, donma, uyari }) Goster(v, false);
        Goster(diyalog, false);
        Goster(bildirim, false);
        Goster(ipucu, false);
    }

    // Hedef; yazı boşsa kapanır. konum verilmezse dünyada işaret olmaz.
    public void HedefVer(string anahtar, Vector3? konum, params object[] degerler)
    {
        hedefVar = !string.IsNullOrEmpty(anahtar);
        if (hedefVar) hedefYazi.text = degerler.Length > 0 ? string.Format(Metinler.Al(anahtar), degerler) : Metinler.Al(anahtar);
        isaretVar = hedefVar && konum.HasValue;
        if (isaretVar) hedefKonum = konum.Value;
        // Ses LateUpdate'te: aynı karede sonradan Bildir gelirse çalmaz
        if (hedefVar && anahtar != sesliHedef) { sesliHedef = anahtar; hedefSesi = true; }
    }

    // Az önce verilen hedef yazısı yeni bir hedef sayılmaz
    public void HedefSesiniYut() => hedefSesi = false;

    // İpucu: "{Zipla}|yazı" parçaları \n ile ayrılır; null kapatır
    public void IpucuVer(string anahtar) => ipucuAnahtar = anahtar;

    // Eğitim: oyun donmuşken ekran hafif kararır, ne yapılacağı büyük yazılır. null kapatır
    public void DersVer(string anahtar) => dersAnahtar = anahtar;

    // Kısa uyarı, üst ortada ("He's looking back!"); null kapatır
    public void UyariVer(string anahtar, bool tehlike = false)
    {
        uyariVar = anahtar != null;
        if (!uyariVar) return;
        string metin = Metinler.Al(anahtar);
        if (uyari.text != metin) uyari.text = metin;
        uyari.EnableInClassList("gv-uyari-tehlike", tehlike);
    }
    bool uyariVar;

    public void Bildir(string ustAnahtar, string adAnahtar, params object[] degerler)
    {
        bildirimUst.text = string.Format(Metinler.Al(ustAnahtar), degerler);
        bildirimAd.text = Metinler.Al(adAnahtar);
        SesCalar.Cal(SesAdi.Bildirim);
        bildirimSesAni = Time.unscaledTime;
        // Cümle uzunluğundaki başlık ekranı kaplamasın
        bildirimAd.style.fontSize = Mathf.Clamp(2300f / Mathf.Max(1, bildirimAd.text.Length), 64f, 120f);
        bildirimZamani = Time.time;
    }

    // Görev bitti: üst ortada görevin adı ve büyük yazı. Oyun durmaz; Temizle bunu silmez (serbest güne geçerken de okunur)
    public void TamamVer(string yazi, string ad)
    {
        tamamYazi.text = Metinler.Al(yazi);
        tamamAd.text = Metinler.Al(ad);
        tamamGecen = 0f;
        bildirimZamani = float.NegativeInfinity;
        SesCalar.Cal(yazi == "tamam.ana" ? SesAdi.IsaretTamam : SesAdi.IsaretOdul);
    }

    public void TamamKapat()
    {
        tamamGecen = float.PositiveInfinity;
        SonrakiKapat();
    }

    // Gece görevi bitince eve geçmeden önceki bekleme (sn). Sıradaki görev yazısı eve geçince kaldığı yerden sürer
    public const float eveGecis = 3.8f;

    // Ana görev bitince sağ üstte sıradaki görevin adı; takip tuşuna basılırsa takipEt çalışır (Safa, Oturum 51)
    const float gelisGecikmesi = 0.6f, takipSonrasi = 1.6f;
    const float sonrakiSuresi = 7f + gelisGecikmesi;
    VisualElement sonraki;
    Label sonrakiAd;
    TusluYazi sonrakiTus;
    System.Action takipEt;
    float sonrakiGecen = float.PositiveInfinity;

    public void SonrakiVer(string ad, System.Action takip)
    {
        sonrakiAd.text = Metinler.Al(ad);
        takipEt = takip;
        sonrakiGecen = 0f;
    }

    public void SonrakiKapat()
    {
        sonrakiGecen = float.PositiveInfinity;
        takipEt = null;
    }

    void SonrakiCiz(bool serbest)
    {
        bool acik = serbest && perdeGucu <= 0f && sonrakiGecen < sonrakiSuresi;
        Goster(sonraki, acik);
        if (!acik) return;
        sonrakiGecen += Mathf.Min(Time.deltaTime, 0.05f);
        var klavye = UnityEngine.InputSystem.Keyboard.current;
        var kolu = UnityEngine.InputSystem.Gamepad.current;
        if (takipEt != null && (klavye != null && klavye.tKey.wasPressedThisFrame || kolu != null && kolu.buttonNorth.wasPressedThisFrame))
        {
            takipEt();
            takipEt = null;
            sonrakiGecen = sonrakiSuresi - takipSonrasi;
        }
        bool takipte = takipEt == null;
        sonraki.EnableInClassList("gv-takipte", takipte);
        sonrakiTus.Yaz(takipte ? Metinler.Al("sonraki.takipte") : "{takip}" + Metinler.Al("kart.menu.takip"), 34f);
        if (sonraki.style.top != ust) sonraki.style.top = ust;
        // Tamamlandı yazısından hemen sonra sağdan kayarak gelir
        float gel = 1f - Mathf.Pow(1f - Mathf.Clamp01((sonrakiGecen - gelisGecikmesi) / 0.35f), 3f);
        sonraki.style.translate = new Translate((1f - gel) * 60f, 0f);
        sonraki.style.opacity = Mathf.Min(gel, Mathf.Clamp01((sonrakiSuresi - sonrakiGecen) / 0.5f));
    }

    // Süre (sn); null kapatır. acil: kırmızı
    public void SureVer(float? saniye, bool acil = false)
    {
        sureVar = saniye.HasValue;
        if (!sureVar) return;
        int s = Mathf.Max(0, Mathf.CeilToInt(saniye.Value));
        sureYazi.EnableInClassList("gv-acil", acil);
        if (s == yazilanSure) return;
        if (acil && s > 0) SesCalar.Cal(SesAdi.Sayac, 0.7f);
        if (s == 0 && yazilanSure > 0) SesCalar.Cal(SesAdi.SureBitti);
        yazilanSure = s;
        sureYazi.text = s / 60 + ":" + (s % 60).ToString("00");
    }

    // Adres fişi; null kapatır
    public void AdresVer(string anahtar)
    {
        Goster(fis, anahtar != null);
        if (anahtar != null) fisYazi.text = Metinler.Al(anahtar);
    }

    // Ekrana vurulan damga ("Delivered!")
    public void Damgala(string anahtar)
    {
        damga.text = Metinler.Al(anahtar);
        damgaZamani = Time.time;
    }

    // Uçarken söylenen söz: oyunu durdurmaz
    string altyaziAnahtari;
    public void Altyazi(string ad, string metin, float saniye)
    {
        if (metin != altyaziAnahtari || Time.time > altyaziBitis) Homurtu.Soyle(ad, Metinler.Al(metin));
        altyaziAnahtari = metin;
        altyaziAd.text = Metinler.Al(ad);
        altyaziMetin.text = Metinler.Al(metin);
        altyaziBitis = Time.time + saniye;
    }

    public void AltyaziKapat() => altyaziBitis = 0f;

    // Ekran kenarının kızarması (0-1)
    public void KenarVer(float guc) => kenarGucu = guc;

    // Dünyada bir yerin üstünde duran yazı (Görev 8'in cevapları); yer null ise kapanır
    // boy verilirse (m) yazı dünyadaki bir tabela gibi uzaklıkla küçülür
    public void DunyaYazisi(int no, Vector3? yer, string metin = null, float boy = 0f)
    {
        dunyaYerleri[no] = yer;
        dunyaBoylari[no] = boy;
        if (metin != null) dunyaYazilari[no].text = metin;
    }

    // Dolum göstergesi (0-1): mesafe, güç, yakınlık. oran null ise kapanır
    public void GostergeVer(float? oran, string anahtar = null, bool tehlike = false)
    {
        gostergeVar = oran.HasValue;
        if (!gostergeVar) { sonTik = float.NegativeInfinity; return; }
        gostergeOrani = Mathf.Clamp01(oran.Value);
        gostergeAnahtari = anahtar;
        gostergeDolu.style.width = Length.Percent(Mathf.Clamp01(oran.Value) * 100f);
        gostergeDolu.EnableInClassList("gv-gosterge-dolu--tehlike", tehlike);
        gostergeYazi.text = anahtar != null ? Metinler.Al(anahtar) : "";
    }

    // Sağ üstte puan ya da sayaç ("7", "3 / 5"); metin null ise kapanır
    public void PuanVer(string ustAnahtar, string metin)
    {
        puanVar = metin != null;
        if (!puanVar || metin == yazilanPuan && ustAnahtar == yazilanPuanUst) return;
        yazilanPuan = metin;
        yazilanPuanUst = ustAnahtar;
        puanUst.text = ustAnahtar != null ? Metinler.Al(ustAnahtar) : "";
        puanSayi.text = metin;
    }

    // Emzik alınınca köşede kısa görünür
    public void EmzikVer(int sayi, int toplam)
    {
        emzikYazi.text = sayi + " / " + toplam;
        emzikZamani = Time.time;
        SesCalar.Cal(SesAdi.Parilti);
    }

    // Köşedeki tablo; uyum 0 gri, 1 altın çerçeve. resim null ise kapanır
    public void CerceveVer(Texture resim, float uyum)
    {
        cerceveVar = resim != null;
        if (!cerceveVar) return;
        cerceveResim.style.backgroundImage = resim is RenderTexture r ? new StyleBackground(Background.FromRenderTexture(r)) : new StyleBackground((Texture2D)resim);
        cerceve.style.backgroundColor = Color.Lerp(new Color(0.55f, 0.55f, 0.57f), new Color(1f, 0.78f, 0.2f), uyum);
    }

    int yazilanSoruSuresi = -1;

    // Alt ortada soru, hemen üstünde süresi; metin null ise kapanır
    public void SoruVer(string metin, float saniye, bool acil = false)
    {
        soruVar = metin != null;
        if (!soruVar) { sesliSoru = null; return; }
        if (metin != sesliSoru) { sesliSoru = metin; SesCalar.Cal(SesAdi.SoruGeldi); }
        soruYazi.text = metin;
        int s = Mathf.Max(0, Mathf.CeilToInt(saniye));
        if (s != yazilanSoruSuresi)
        {
            yazilanSoruSuresi = s;
            soruSure.text = s / 60 + ":" + (s % 60).ToString("00");
        }
        soruSure.EnableInClassList("gv-acil", acil);
    }

    // Ortada bir an büyük yazı (3, 2, 1, +50)
    public void Buyuk(string metin, float saniye = 0.9f)
    {
        buyuk.text = metin;
        buyukZamani = Time.unscaledTime;
        buyukSuresi = saniye;
        if (int.TryParse(metin, out _)) SesCalar.Cal(SesAdi.Sayac);   // geri sayım
        else foreach (string anahtar in baslaYazilari)
            if (metin == Metinler.Al(anahtar)) { SesCalar.Cal(SesAdi.SayimBasla); break; }
    }

    // Siyah perde: hemen ya da yumuşak; üstünde iki satır yazı olabilir. Menü dışında her şeyi örter
    public bool PerdeKapali => perdeGucu >= 1f;
    public void PerdeHemen(bool kapali) { AcilaniBirak(); PerdeVer(kapali ? 1f : 0f); }

    public void PerdeYazisi(string ust, string alt)
    {
        perdeUst.text = ust == null ? "" : Metinler.Al(ust);
        perdeAlt.text = alt == null ? "" : Metinler.Al(alt);
    }

    // Perde kapalıyken çağrılır, kendi açılır; bu sırada başka bir perde işi başlarsa ona bırakır
    Coroutine acilan;
    public void PerdeAcil(float saniye)
    {
        PerdeHemen(true);
        acilan = StartCoroutine(Ac());
        System.Collections.IEnumerator Ac()
        {
            for (int i = 0; i < 4; i++) yield return null;
            while (perdeGucu > 0f)
            {
                PerdeVer(Mathf.MoveTowards(perdeGucu, 0f, Mathf.Min(Time.unscaledDeltaTime, 0.05f) / saniye));
                yield return null;
            }
            acilan = null;
        }
    }

    void AcilaniBirak()
    {
        if (acilan != null) StopCoroutine(acilan);
        acilan = null;
    }

    public System.Collections.IEnumerator PerdeKay(bool kapat, float saniye)
    {
        AcilaniBirak();
        while (perdeGucu != (kapat ? 1f : 0f))
        {
            PerdeVer(Mathf.MoveTowards(perdeGucu, kapat ? 1f : 0f, Mathf.Min(Time.unscaledDeltaTime, 0.05f) / saniye));
            yield return null;
        }
    }

    void PerdeVer(float guc)
    {
        perdeGucu = guc;
        Goster(perde, guc > 0f);
        perde.style.opacity = Mathf.SmoothStep(0f, 1f, guc);
    }

    // Her şeyi kapatır (başka kayda geçince)
    public void Temizle()
    {
        HedefVer(null, null);
        sesliHedef = null;
        hedefSesi = false;
        IpucuVer(null);
        DersVer(null);
        UyariVer(null);
        SureVer(null);
        AdresVer(null);
        AltyaziKapat();
        KenarVer(0f);
        PerdeHemen(false);
        PerdeYazisi(null, null);
        GostergeVer(null);
        PuanVer(null, null);
        CerceveVer(null, 0f);
        SoruVer(null, 0f);
        damgaZamani = bildirimZamani = buyukZamani = float.NegativeInfinity;
        for (int i = 0; i < dunyaYerleri.Length; i++) dunyaYerleri[i] = null;
        cokluYerler = null;
    }

    static Texture2D KenarDokusu()
    {
        const int n = 64;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float r = new Vector2(x / (n - 1f) * 2f - 1f, y / (n - 1f) * 2f - 1f).magnitude;
                t.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.SmoothStep(0f, 1f, (r - 0.62f) / 0.65f)));
            }
        t.Apply();
        return t;
    }

    VisualElement diyalogTus;
    AtlamaIpucu diyalogAtla;
    bool? cizilenDiyalogKol;

    // Konuşma altyazısı: gelmemiş harfler saydamdır, satırlar yazılırken kaymaz
    public void DiyalogGoster(string kisi, string ad, string metin, int harf)
    {
        Goster(diyalog, true);
        if (kisi != yazilanYuz)
        {
            yazilanYuz = kisi;
            Texture2D yuz = YuzBul(kisi);
            Goster(diyalogYuz, yuz != null);
            diyalog.EnableInClassList("gv-yuzlu", yuz != null);
            if (yuz != null) diyalogYuz.style.backgroundImage = new StyleBackground(yuz);
        }
        diyalogAd.text = ad;
        // Yazı yalnız yeni harf gelince kurulur (her karede kurmak çöp bırakıyordu)
        harf = Mathf.Min(harf, metin.Length);
        if (harf != yazilanHarf || !ReferenceEquals(metin, yazilanSoz))
        {
            yazilanHarf = harf;
            yazilanSoz = metin;
            diyalogMetin.text = harf >= metin.Length ? metin : metin.Substring(0, harf) + "<alpha=#00>" + metin.Substring(harf);
        }
        bool kol = LeylekGiris.GamepadKullaniliyor;
        if (kol != cizilenDiyalogKol)
        {
            cizilenDiyalogKol = kol;
            diyalogTus.Clear();
            foreach (TusSimgesi tus in Tuslar.Simgeler("ileri", kol, diyalogTusBoyu)) diyalogTus.Add(tus);
        }
        diyalogTus.style.visibility = harf >= metin.Length ? Visibility.Visible : Visibility.Hidden;
    }

    string yazilanYuz, yazilanSoz;
    int yazilanHarf;

    // "kisi.omar" → Yuz_Omar
    Texture2D YuzBul(string kisi)
    {
        if (kisi == null || !kisi.StartsWith("kisi.")) return null;
        string ad = "Yuz_" + kisi.Substring(5);
        foreach (Texture2D t in yuzler) if (t != null && string.Equals(t.name, ad, System.StringComparison.OrdinalIgnoreCase)) return t;
        return null;
    }

    // Daha önce izlenmiş konuşmada her karede çağrılır; tuş basılı tutulup atlanınca doğru döner
    public bool DiyalogAtla() => diyalogAtla.Guncelle(true);

    public void DiyalogKapat()
    {
        if (diyalog != null) Goster(diyalog, false);
        diyalogAtla?.Guncelle(false);
    }

    static void Goster(VisualElement oge, bool acik) => oge.style.display = acik ? DisplayStyle.Flex : DisplayStyle.None;

    // Çizim
    void LateUpdate()
    {
        bool gizli = AnaMenu.Acik || AyarlarMenusu.Acik || HaritaEkrani.Acik || CizgiRoman.Acik || HataBildirimi.Acik || GorevKartlari.Acik && perdeGucu <= 0f;
        Goster(kok, !gizli);
        if (hedefSesi && !gizli && Time.unscaledTime - bildirimSesAni > 0.5f) SesCalar.Cal(SesAdi.HedefYeni);
        hedefSesi = false;
        if (gizli) return;

        // FPS yazısı açıkken sağ üstteki sayaçlar onun altında durur; hedef yazısı sayacın altındadır
        ust = OyunAyarlari.FpsGoster ? 150f : 34f;
        if (puan.style.top != ust) puan.style.top = ust;
        float hedefUst = ust + (puanVar ? 136f : 0f);
        if (hedef.style.top != hedefUst) hedef.style.top = hedefUst;
        if (donma != null)
        {
            donmaGucu = Mathf.MoveTowards(donmaGucu, dersAnahtar != null ? 1f : 0f, Time.unscaledDeltaTime * 5f);
            Goster(donma, donmaGucu > 0f);
            donma.style.opacity = donmaGucu;
        }

        bool serbest = !Diyalog.Acik && !IcMekanGecisi.Mesgul;
        Goster(hedef, hedefVar && serbest && tamamGecen >= tamamSuresi && sonrakiGecen >= sonrakiSuresi);
        IsaretCiz(serbest);
        CokluCiz(serbest);
        IpucuCiz(serbest);
        BildirimCiz(serbest);
        TamamCiz(serbest);
        SonrakiCiz(serbest);
        DigerleriniCiz(serbest);
        GostergeTikla(serbest);
    }

    // Tehlike göstergesi doldukça tık sıklaşır ve incelir
    void GostergeTikla(bool serbest)
    {
        if (!gostergeVar || !serbest || Time.deltaTime <= 0f || gostergeOrani < 0.05f) return;
        if (System.Array.IndexOf(tikliGostergeler, gostergeAnahtari) < 0) return;
        float t = Mathf.InverseLerp(0.05f, 1f, gostergeOrani);
        if (Time.time - sonTik < Mathf.Lerp(tikAraligi.x, tikAraligi.y, t)) return;
        sonTik = Time.time;
        SesCalar.Cal(SesAdi.Gosterge, Mathf.Lerp(0.4f, 1f, t), Mathf.Lerp(1f, 1.25f, t));
    }

    float ust;
    void DigerleriniCiz(bool serbest)
    {
        Goster(sureYazi, sureVar && serbest);
        Goster(gosterge, gostergeVar && serbest);
        Goster(puan, puanVar && serbest);
        Goster(cerceve, cerceveVar && serbest);
        Goster(soru, soruVar && serbest);
        Goster(uyari, uyariVar && serbest);
        float te = Time.time - emzikZamani;
        Goster(emzik, te < emzikSuresi);
        if (te < emzikSuresi)
        {
            emzik.style.opacity = Mathf.Clamp01(Mathf.Min(te / 0.15f, (emzikSuresi - te) / 0.4f));
            float eb = 1f + 0.5f * Mathf.Pow(1f - Mathf.Clamp01(te / 0.25f), 2f);
            emzik.style.scale = new Scale(new Vector2(eb, eb));
        }
        emzik.style.top = ust + (puanVar ? 136f : 0f) + (hedefVar ? 62f : 0f);
        float tb = Time.unscaledTime - buyukZamani;
        bool buyukAcik = serbest && tb < buyukSuresi;
        Goster(buyuk, buyukAcik);
        if (buyukAcik)
        {
            float bb = 1f + 0.5f * Mathf.Pow(1f - Mathf.Clamp01(tb / 0.18f), 2f);
            buyuk.style.scale = new Scale(new Vector2(bb, bb));
            buyuk.style.opacity = Mathf.Clamp01((buyukSuresi - tb) / 0.25f);
        }
        fis.style.visibility = serbest ? Visibility.Visible : Visibility.Hidden;
        Goster(altyazi, serbest && Time.time < altyaziBitis);
        Goster(kenar, kenarGucu > 0.01f);
        if (kenarGucu > 0.01f)
        {
            float g = kenarGucu * (0.8f + 0.2f * Mathf.Sin(Time.time * 18f));
            kenar.style.unityBackgroundImageTintColor = new Color(1f, 0.1f, 0.05f, g);
        }

        // Damga: büyükten küçülerek vurur, biraz durur, söner
        float t = Time.time - damgaZamani;
        Goster(damga, t < 2.4f);
        if (t < 2.4f)
        {
            float b = 1f + 1.6f * Mathf.Pow(1f - Mathf.Clamp01(t / 0.18f), 2f);
            damga.style.scale = new Scale(new Vector2(b, b));
            damga.style.opacity = Mathf.Clamp01(Mathf.Min(t / 0.1f, (2.4f - t) / 0.4f));
        }

        Camera k = Camera.main;
        float en = kok.parent.resolvedStyle.width, boy = kok.parent.resolvedStyle.height;
        for (int i = 0; i < dunyaYazilari.Length; i++)
        {
            Vector3 v = k != null && dunyaYerleri[i].HasValue ? k.WorldToViewportPoint(dunyaYerleri[i].Value) : new Vector3(0f, 0f, -1f);
            bool acik = serbest && v.z > 0f;
            Goster(dunyaYazilari[i], acik);
            if (!acik) continue;
            dunyaYazilari[i].style.translate = new Translate(v.x * en - 150f, (1f - v.y) * boy - 60f);
            float o = dunyaBoylari[i] > 0f ? Mathf.Clamp(dunyaBoylari[i] * boy / (2f * Mathf.Tan(k.fieldOfView * 0.5f * Mathf.Deg2Rad) * v.z) / 104f, 0.2f, 1.5f) : Mathf.Clamp(110f / v.z, 0.45f, 1.5f);
            dunyaYazilari[i].style.scale = new Scale(new Vector2(o, o));
        }
    }

    void IsaretCiz(bool serbest)
    {
        Camera k = Camera.main;
        float en = kok.parent.resolvedStyle.width, boy = kok.parent.resolvedStyle.height;
        bool acik = isaretVar && serbest && k != null && en > 1f && !LeylekHud.IsaretliMi(hedefKonum);      // başının üstünde kendi işareti çiziliyorsa ikincisi konmaz
        Goster(isaret, acik);
        if (!acik) return;

        // Hedef ekranın dışındaysa işaret kenara yapışır ve ok yönü gösterir
        Vector3 v = k.WorldToViewportPoint(hedefKonum);
        var p = new Vector2((v.x - 0.5f) * en, (0.5f - v.y) * boy);
        if (v.z < 0f) p = -p;
        var sinir = new Vector2(en * 0.5f - kenarPayi, boy * 0.5f - kenarPayi);
        float tasma = Mathf.Max(Mathf.Abs(p.x) / sinir.x, Mathf.Abs(p.y) / sinir.y);
        bool disarida = v.z < 0f || tasma > 1f;
        if (disarida) p /= Mathf.Max(tasma, 0.0001f);
        isaret.style.translate = new Translate(en * 0.5f + p.x, boy * 0.5f + p.y);
        Goster(isaretOk, disarida);
        if (disarida) isaretOk.style.rotate = new Rotate(Mathf.Atan2(p.y, p.x) * Mathf.Rad2Deg);

        Transform storky = Canli.Storky;
        int metre = storky != null ? Mathf.RoundToInt(Vector3.Distance(storky.position, hedefKonum)) : 0;
        if (metre == yazilanMetre) return;
        yazilanMetre = metre;
        isaretYazi.text = string.Format(Metinler.Al("gorev.metre"), metre);
    }

    // Aynı anda birden çok yer aynı işaretle gösterilir (Görev 7'nin kapıları). En yakını HedefVer'in işaretidir, ötekiler burada çizilir
    readonly List<VisualElement> cokluIsaretler = new List<VisualElement>();
    List<Vector3> cokluYerler;
    public void CokluIsaret(List<Vector3> yerler) => cokluYerler = yerler;

    void CokluCiz(bool serbest)
    {
        int adet = cokluYerler != null && serbest ? cokluYerler.Count : 0;
        while (cokluIsaretler.Count < adet)
        {
            var i = new VisualElement { pickingMode = PickingMode.Ignore };
            i.AddToClassList("gv-isaret");
            var nokta = new VisualElement { pickingMode = PickingMode.Ignore };
            nokta.AddToClassList("gv-elmas");
            i.Add(nokta);
            kok.Insert(0, i);
            cokluIsaretler.Add(i);
        }
        Camera k = Camera.main;
        float en = kok.parent.resolvedStyle.width, boy = kok.parent.resolvedStyle.height;
        for (int i = 0; i < cokluIsaretler.Count; i++)
        {
            Vector3 v = i < adet && k != null ? k.WorldToViewportPoint(cokluYerler[i]) : Vector3.back;
            bool acik = v.z > 0f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f && !(isaretVar && (cokluYerler[i] - hedefKonum).sqrMagnitude < 1f);
            Goster(cokluIsaretler[i], acik);
            if (acik) cokluIsaretler[i].style.translate = new Translate(v.x * en, (1f - v.y) * boy);
        }
    }

    void IpucuCiz(bool serbest)
    {
        bool gamepad = LeylekGiris.GamepadKullaniliyor;
        string istenen = dersAnahtar ?? ipucuAnahtar;
        if (istenen != null && (ipucuGorunum <= 0f || dersAnahtar != null && istenen != cizilenIpucu || istenen == cizilenIpucu && gamepad != cizilenGamepad)) IpucuKur(istenen, gamepad);
        bool acik = serbest && istenen != null && istenen == cizilenIpucu;
        ipucuGorunum = Mathf.MoveTowards(ipucuGorunum, acik ? 1f : 0f, Time.unscaledDeltaTime * (dersAnahtar != null ? 8f : 4f));
        Goster(ipucu, ipucuGorunum > 0f);
        ipucu.style.opacity = ipucuGorunum;
    }

    const float ipucuTusBoyu = 50f, dersTusBoyu = 84f, diyalogTusBoyu = 36f;

    void IpucuKur(string anahtar, bool gamepad)
    {
        cizilenIpucu = anahtar;
        cizilenGamepad = gamepad;
        ipucu.Clear();
        ipucu.EnableInClassList("gv-ders", dersAnahtar != null);
        float boy = dersAnahtar != null ? dersTusBoyu : ipucuTusBoyu;
        Label son = null;
        foreach (string parca in Metinler.Al(anahtar).Split('\n'))
        {
            int ayrac = parca.IndexOf('|');
            foreach (string ad in parca.Substring(0, ayrac).Split(new[] { '{', '}' }, System.StringSplitOptions.RemoveEmptyEntries))
                foreach (TusSimgesi tus in Tuslar.Simgeler(ad, gamepad, boy)) ipucu.Add(tus);
            son = Yazi(parca.Substring(ayrac + 1), "gv-ipucu-yazi");
        }
        son?.AddToClassList("gv-son");
    }

    Label Yazi(string metin, string sinif)
    {
        var l = new Label(metin) { pickingMode = PickingMode.Ignore };
        l.AddToClassList(sinif);
        ipucu.Add(l);
        return l;
    }

    // Şerit ortadan iki yana açılır, yazı üstüne oturur
    void TamamCiz(bool serbest)
    {
        bool acik = serbest && perdeGucu <= 0f && tamamGecen < tamamSuresi;
        Goster(tamam, acik);
        if (!acik) return;
        tamamGecen += Mathf.Min(Time.deltaTime, 0.05f);
        float t = tamamGecen, ac = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / 0.35f), 3f), yazi = Mathf.Clamp01((t - 0.15f) / 0.3f);
        tamam.style.opacity = Mathf.Clamp01((tamamSuresi - t) / 0.6f);
        tamamSerit.style.scale = new Scale(new Vector2(ac, 1f));
        tamamYazi.style.opacity = yazi;
        float b = 1f + 0.55f * Mathf.Pow(1f - yazi, 3f) + 0.05f * Mathf.Sin(Mathf.Clamp01((t - 0.45f) / 0.35f) * Mathf.PI);
        tamamYazi.style.scale = new Scale(new Vector2(b, b));
        tamamAd.style.opacity = Mathf.Clamp01((t - 0.4f) / 0.3f);
    }

    void BildirimCiz(bool serbest)
    {
        float t = Time.time - bildirimZamani;
        bool acik = serbest && t < bildirimSuresi;
        Goster(bildirim, acik);
        if (!acik) return;
        bildirim.style.opacity = Mathf.Clamp01(Mathf.Min(t / 0.35f, (bildirimSuresi - t) / 0.7f));
        float b = 1f + 0.25f * Mathf.Pow(1f - Mathf.Clamp01(t / 0.35f), 2f);
        bildirim.style.scale = new Scale(new Vector2(b, b));
    }
}

using UnityEngine;
using UnityEngine.UIElements;

// Görevin ekrandaki yazıları: üstte hedef ve süre, dünyadaki hedefin üstünde uzaklığıyla nokta, altta ipucu ve altyazı, solda adres fişi,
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

    // Öğeler
    VisualElement kok, hedef, isaret, isaretOk, bildirim, ipucu, diyalog, fis, kenar, altyazi, perde;
    Label hedefYazi, isaretYazi, bildirimUst, bildirimAd, diyalogMetin, diyalogAd, diyalogTus, sureYazi, fisYazi, damga, altyaziAd, altyaziMetin, perdeUst, perdeAlt;
    readonly Label[] dunyaYazilari = new Label[4];
    readonly Vector3?[] dunyaYerleri = new Vector3?[4];

    // Durum
    bool hedefVar, isaretVar;
    Vector3 hedefKonum;
    float ipucuGorunum, bildirimZamani = float.NegativeInfinity;
    string ipucuAnahtar, cizilenIpucu;
    bool cizilenGamepad;
    int yazilanMetre = -1, yazilanSure = -1;
    float damgaZamani = float.NegativeInfinity, altyaziBitis, kenarGucu, perdeGucu;
    bool sureVar;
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
        ipucu = kok.Q<VisualElement>("ipucu");
        diyalog = kok.Q<VisualElement>("diyalog");
        diyalogMetin = kok.Q<Label>("diyalogMetin");
        diyalogAd = kok.Q<Label>("diyalogAd");
        diyalogTus = kok.Q<Label>("diyalogTus");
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
        for (int i = 0; i < dunyaYazilari.Length; i++)
        {
            dunyaYazilari[i] = new Label { pickingMode = PickingMode.Ignore };
            dunyaYazilari[i].AddToClassList("gv-dunya-yazi");
            kok.Insert(0, dunyaYazilari[i]);
            Goster(dunyaYazilari[i], false);
        }
        if (kenarDoku == null) kenarDoku = KenarDokusu();
        kenar.style.backgroundImage = new StyleBackground(kenarDoku);
        foreach (VisualElement v in new[] { fis, sureYazi, damga, kenar, altyazi, perde }) Goster(v, false);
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
    }

    // İpucu: "{Zipla}|yazı" parçaları \n ile ayrılır; null kapatır
    public void IpucuVer(string anahtar) => ipucuAnahtar = anahtar;

    public void Bildir(string ustAnahtar, string adAnahtar, params object[] degerler)
    {
        bildirimUst.text = string.Format(Metinler.Al(ustAnahtar), degerler);
        bildirimAd.text = Metinler.Al(adAnahtar);
        bildirimZamani = Time.time;
    }

    // Süre (sn); null kapatır. acil: kırmızı
    public void SureVer(float? saniye, bool acil = false)
    {
        sureVar = saniye.HasValue;
        if (!sureVar) return;
        int s = Mathf.Max(0, Mathf.CeilToInt(saniye.Value));
        sureYazi.EnableInClassList("gv-acil", acil);
        if (s == yazilanSure) return;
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
    public void Altyazi(string ad, string metin, float saniye)
    {
        altyaziAd.text = Metinler.Al(ad);
        altyaziMetin.text = Metinler.Al(metin);
        altyaziBitis = Time.time + saniye;
    }

    public void AltyaziKapat() => altyaziBitis = 0f;

    // Ekran kenarının kızarması (0-1)
    public void KenarVer(float guc) => kenarGucu = guc;

    // Dünyada bir yerin üstünde duran yazı (Görev 8'in cevapları); yer null ise kapanır
    public void DunyaYazisi(int no, Vector3? yer, string metin = null)
    {
        dunyaYerleri[no] = yer;
        if (metin != null) dunyaYazilari[no].text = metin;
    }

    // Siyah perde: hemen ya da yumuşak; üstünde iki satır yazı olabilir. Menü dışında her şeyi örter
    public bool PerdeKapali => perdeGucu >= 1f;
    public void PerdeHemen(bool kapali) => PerdeVer(kapali ? 1f : 0f);

    public void PerdeYazisi(string ust, string alt)
    {
        perdeUst.text = ust == null ? "" : Metinler.Al(ust);
        perdeAlt.text = alt == null ? "" : Metinler.Al(alt);
    }

    public System.Collections.IEnumerator PerdeKay(bool kapat, float saniye)
    {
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
        IpucuVer(null);
        SureVer(null);
        AdresVer(null);
        AltyaziKapat();
        KenarVer(0f);
        PerdeHemen(false);
        PerdeYazisi(null, null);
        damgaZamani = bildirimZamani = float.NegativeInfinity;
        for (int i = 0; i < dunyaYerleri.Length; i++) dunyaYerleri[i] = null;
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

    // Konuşma altyazısı: gelmemiş harfler saydamdır, satırlar yazılırken kaymaz
    public void DiyalogGoster(string ad, string metin, int harf)
    {
        Goster(diyalog, true);
        diyalogAd.text = ad;
        diyalogMetin.text = harf >= metin.Length ? metin : metin.Substring(0, harf) + "<alpha=#00>" + metin.Substring(harf);
        diyalogTus.text = Tuslar.Doldur(Metinler.Al(LeylekGiris.GamepadKullaniliyor ? "cr.ipucuGamepad" : "cr.ipucuKlavye"));
        diyalogTus.style.visibility = harf >= metin.Length ? Visibility.Visible : Visibility.Hidden;
    }

    public void DiyalogKapat()
    {
        if (diyalog != null) Goster(diyalog, false);
    }

    static void Goster(VisualElement oge, bool acik) => oge.style.display = acik ? DisplayStyle.Flex : DisplayStyle.None;

    // Çizim
    void LateUpdate()
    {
        bool gizli = AnaMenu.Acik || AyarlarMenusu.Acik || HaritaEkrani.Acik || CizgiRoman.Acik || HataBildirimi.Acik;
        Goster(kok, !gizli);
        if (gizli) return;

        bool serbest = !Diyalog.Acik && !IcMekanGecisi.Mesgul;
        Goster(hedef, hedefVar && serbest);
        IsaretCiz(serbest);
        IpucuCiz(serbest);
        BildirimCiz(serbest);
        DigerleriniCiz(serbest);
    }

    void DigerleriniCiz(bool serbest)
    {
        Goster(sureYazi, sureVar && serbest);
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
            float o = Mathf.Clamp(110f / v.z, 0.45f, 1.5f);
            dunyaYazilari[i].style.scale = new Scale(new Vector2(o, o));
        }
    }

    void IsaretCiz(bool serbest)
    {
        Camera k = Camera.main;
        float en = kok.parent.resolvedStyle.width, boy = kok.parent.resolvedStyle.height;
        bool acik = isaretVar && serbest && k != null && en > 1f;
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

    void IpucuCiz(bool serbest)
    {
        bool gamepad = LeylekGiris.GamepadKullaniliyor;
        if (ipucuAnahtar != null && (ipucuGorunum <= 0f || ipucuAnahtar == cizilenIpucu && gamepad != cizilenGamepad)) IpucuKur(gamepad);
        bool acik = serbest && ipucuAnahtar != null && ipucuAnahtar == cizilenIpucu;
        ipucuGorunum = Mathf.MoveTowards(ipucuGorunum, acik ? 1f : 0f, Time.unscaledDeltaTime * 4f);
        Goster(ipucu, ipucuGorunum > 0f);
        ipucu.style.opacity = ipucuGorunum;
    }

    void IpucuKur(bool gamepad)
    {
        cizilenIpucu = ipucuAnahtar;
        cizilenGamepad = gamepad;
        ipucu.Clear();
        Label son = null;
        foreach (string parca in Metinler.Al(ipucuAnahtar).Split('\n'))
        {
            int ayrac = parca.IndexOf('|');
            foreach (string ad in parca.Substring(0, ayrac).Split(new[] { '{', '}' }, System.StringSplitOptions.RemoveEmptyEntries))
                foreach (string tus in Tuslar.Adlari(ad, gamepad)) Yazi(tus, "gv-tus");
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

using UnityEngine;
using UnityEngine.UIElements;

// Görevin ekrandaki yazıları: üstte hedef, dünyadaki hedefin üstünde uzaklığıyla işaret, altta ipucu, ortada görev adı ve konuşma altyazısı.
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
    VisualElement kok, hedef, isaret, isaretOk, bildirim, ipucu, diyalog;
    Label hedefYazi, isaretYazi, bildirimUst, bildirimAd, diyalogMetin, diyalogAd, diyalogTus;

    // Durum
    bool hedefVar, isaretVar;
    Vector3 hedefKonum;
    float ipucuGorunum, bildirimZamani = float.NegativeInfinity;
    string ipucuAnahtar, cizilenIpucu;
    bool cizilenGamepad;
    int yazilanMetre = -1;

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
        Goster(diyalog, false);
        Goster(bildirim, false);
        Goster(ipucu, false);
    }

    // Hedef; yazı boşsa kapanır. konum verilmezse dünyada işaret olmaz.
    public void HedefVer(string anahtar, Vector3? konum)
    {
        hedefVar = !string.IsNullOrEmpty(anahtar);
        if (hedefVar) hedefYazi.text = Metinler.Al(anahtar);
        isaretVar = hedefVar && konum.HasValue;
        if (isaretVar) hedefKonum = konum.Value;
    }

    // İpucu: "{Zipla}|yazı" parçaları \n ile ayrılır; null kapatır
    public void IpucuVer(string anahtar) => ipucuAnahtar = anahtar;

    public void Bildir(string ustAnahtar, string adAnahtar)
    {
        bildirimUst.text = Metinler.Al(ustAnahtar);
        bildirimAd.text = Metinler.Al(adAnahtar);
        bildirimZamani = Time.time;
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
        if (ipucuAnahtar != null && ipucuGorunum <= 0f || ipucuAnahtar == cizilenIpucu && gamepad != cizilenGamepad) IpucuKur(gamepad);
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

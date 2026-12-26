using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

// Çizgi roman ekranı (docs/ANLATIM.md): oyun durur, kâğıt sayfa gelir; her basışta bir panel açılır, balonlar arkasından gelir.
// Basılı tutunca (B / Esc) bölüm geçilir. Son panel ("canli") kayıtlı görüntü değildir: kâğıtta açılan pencereden oyunun
// kendisi görünür. Kameranın görüntüsü pencereye sığacak kadar küçültülüp kaydırılır, sayfa o panele yaklaşırken büyüyüp
// tam ekran olur; mürekkep görünüşü de bu sırada silinir. Ekran görüntüsü alınmadığı için geçişte hiçbir şey zıplamaz.
[DefaultExecutionOrder(1000)]     // LeylekKamera'dan sonra
[RequireComponent(typeof(UIDocument))]
public class CizgiRoman : MonoBehaviour
{
    enum Asama { Kapali, Kararma, Okuma, Cevirme, Buyume }

    // Bağlantılar
    [SerializeField] Material murekkep;
    [Tooltip("Test tuşlarıyla açılan bölümler: F5, F6, F7 (gamepad: yön tuşu sol, yukarı, sağ).")]
    [SerializeField] CizgiRomanVerisi[] denemeler = { };
    [Tooltip("Son sürümde kapatılır.")]
    [SerializeField] bool testSurumu = true;

    // Süreler (sn)
    [Header("Süreler")]
    [SerializeField, Min(0.01f)] float kararmaSuresi = 0.35f;
    [SerializeField, Min(0.01f)] float panelSuresi = 0.28f;
    [Tooltip("Panel açıldıktan sonra yazılar bu arayla gelir.")]
    [SerializeField, Min(0f)] float yaziAraligi = 0.35f;
    [SerializeField, Min(0.01f)] float yaziSuresi = 0.2f;
    [SerializeField, Min(0.01f)] float cevirmeSuresi = 0.55f;
    [SerializeField, Min(0.01f)] float buyumeSuresi = 1.1f;
    [SerializeField, Min(0.1f)] float gecmeSuresi = 0.7f;
    [Tooltip("Paneldeki ağır kaymanın süresi.")]
    [SerializeField, Min(1f)] float kaymaSuresi = 9f;

    // Durum
    public static bool Acik { get; private set; }

    const float sayfaEni = 1920f, sayfaBoyu = 1080f, resimPayi = 0.06f;

    class PanelOgesi
    {
        public CizgiRomanVerisi.Panel veri;
        public VisualElement kutu, golge, resim, kapak;
        public readonly List<VisualElement> yazilar = new List<VisualElement>();
        public float acilis = -1f;      // açılışından beri geçen süre; eksi ise kapalı
    }

    CizgiRomanVerisi bolum;
    Action bitince;
    Asama asama;
    int sayfaNo, acilan;
    float sure, gecme;
    bool cevrildi, girisAcikti;
    float eskiZaman;
    readonly List<PanelOgesi> paneller = new List<PanelOgesi>();

    // Kamera penceresi
    Camera kamera;
    CizgiRomanMurekkep gorunus;
    LeylekGiris giris;

    // Arayüz öğeleri
    VisualElement kok, sayfa, kararti, ipucu, gecmeDolgu;
    Label ipucuYazi;
    readonly VisualElement[] kagitlar = new VisualElement[4];

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => Acik = false;

    void OnEnable()
    {
        kok = GetComponent<UIDocument>().rootVisualElement.Q<VisualElement>("kok");
        VisualElement kagit = kok.Q<VisualElement>("kagit");
        for (int i = 0; i < kagitlar.Length; i++) kagitlar[i] = Ekle(kagit, new VisualElement(), "cr-kagit");
        sayfa = kok.Q<VisualElement>("sayfa");
        kararti = kok.Q<VisualElement>("kararti");
        ipucu = kok.Q<VisualElement>("ipucu");
        ipucuYazi = kok.Q<Label>("ipucuYazi");
        gecmeDolgu = kok.Q<VisualElement>("gecmeDolgu");
        kok.style.display = DisplayStyle.None;
    }

    void OnDisable()
    {
        if (Acik) Bitir();
    }

    static T Ekle<T>(VisualElement ust, T oge, string sinif) where T : VisualElement
    {
        oge.pickingMode = PickingMode.Ignore;
        oge.AddToClassList(sinif);
        ust.Add(oge);
        return oge;
    }

    // Bölümü açar; bitince oyun kaldığı yerden sürer
    public void Oynat(CizgiRomanVerisi veri, Action bitti = null)
    {
        if (Acik || veri == null || veri.sayfalar.Length == 0) return;
        bolum = veri;
        bitince = bitti;
        Acik = true;
        asama = Asama.Kararma;
        sure = gecme = 0f;
        cevrildi = false;
        paneller.Clear();
        sayfa.Clear();

        kamera = Camera.main;
        gorunus ??= new CizgiRomanMurekkep(murekkep, kamera);
        giris = FindAnyObjectByType<LeylekGiris>();
        girisAcikti = giris != null && giris.etkin;
        if (giris != null) giris.etkin = false;
        eskiZaman = Time.timeScale;
        Time.timeScale = 0f;

        kok.style.display = DisplayStyle.Flex;
        kok.Q<VisualElement>("kagit").style.display = DisplayStyle.None;
        sayfa.style.display = DisplayStyle.None;
        ipucu.style.display = DisplayStyle.None;
        kararti.style.opacity = 0f;
    }

    // Akış
    void Update()
    {
        if (!Acik)
        {
            if (testSurumu) DenemeTuslari();
            return;
        }
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        sure += dt;
        switch (asama)
        {
            case Asama.Kararma: KararmaGuncelle(); break;
            case Asama.Okuma: OkumaGuncelle(dt); break;
            case Asama.Cevirme: CevirmeGuncelle(); break;
        }
        if (Acik) PanelleriOynat(dt);
    }

    void DenemeTuslari()
    {
        if (AnaMenu.Acik || AyarlarMenusu.Acik || HaritaEkrani.Mesgul || HaritaEkrani.Acik || HataBildirimi.Acik || HataBildirimi.Mesgul || IcMekanGecisi.Mesgul) return;
        var k = Keyboard.current;
        var p = Gamepad.current;
        int secilen = k != null && k.f5Key.wasPressedThisFrame || p != null && p.dpad.left.wasPressedThisFrame ? 0
                    : k != null && k.f6Key.wasPressedThisFrame || p != null && p.dpad.up.wasPressedThisFrame ? 1
                    : k != null && k.f7Key.wasPressedThisFrame || p != null && p.dpad.right.wasPressedThisFrame ? 2 : -1;
        if (secilen >= 0 && secilen < denemeler.Length) Oynat(denemeler[secilen]);
    }

    // Ekran kararır, arkasında ilk sayfa kurulur ve açılır
    void KararmaGuncelle()
    {
        kararti.style.opacity = Mathf.Clamp01(sure / kararmaSuresi);
        if (sure < kararmaSuresi) return;
        kok.Q<VisualElement>("kagit").style.display = DisplayStyle.Flex;
        sayfa.style.display = DisplayStyle.Flex;
        ipucu.style.display = DisplayStyle.Flex;
        SayfayiKur(0);
        OkumayaGec();
        PanelAc();
    }

    void OkumayaGec()
    {
        asama = Asama.Okuma;
        sure = 0f;
    }

    void OkumaGuncelle(float dt)
    {
        kararti.style.opacity = Mathf.Max(0f, kararti.resolvedStyle.opacity - dt / kararmaSuresi);
        ipucuYazi.text = Tuslar.Doldur(Metinler.Al(LeylekGiris.GamepadKullaniliyor ? "cr.ipucuGamepad" : "cr.ipucuKlavye"));

        gecme = GecBasili() ? gecme + dt : 0f;
        gecmeDolgu.style.width = Length.Percent(100f * Mathf.Clamp01(gecme / gecmeSuresi));
        if (gecme >= gecmeSuresi) { BolumuGec(); return; }
        if (!IleriBasildi() || sure < 0.1f) return;

        // Oynayan panel varsa önce o tamamlanır; yoksa sıradaki açılır
        PanelOgesi son = paneller[acilan - 1];
        if (son.acilis < PanelToplam(son)) son.acilis = PanelToplam(son);
        else if (acilan < paneller.Count) PanelAc();
        else if (son.veri.canli) BuyumeyeGec();
        else if (sayfaNo + 1 < bolum.sayfalar.Length) { asama = Asama.Cevirme; sure = 0f; }
        else Bitir();
    }

    void PanelAc()
    {
        PanelOgesi p = paneller[acilan++];
        p.acilis = 0f;
        if (p.veri.canli) CanliyiAc();
    }

    float PanelToplam(PanelOgesi p) => panelSuresi + p.yazilar.Count * yaziAraligi;

    // Sayfa sola kayar, yenisi sağdan gelir
    void CevirmeGuncelle()
    {
        float t = sure / cevirmeSuresi;
        if (t >= 0.5f && !cevrildi)
        {
            cevrildi = true;
            SayfayiKur(sayfaNo + 1);
        }
        if (t < 1f) return;
        cevrildi = false;
        OkumayaGec();
        PanelAc();
    }

    // Geçme: son sayfanın bütün panelleri açılmış gelir ve oyuna büyür
    void BolumuGec()
    {
        gecme = 0f;
        gecmeDolgu.style.width = 0f;
        CizgiRomanVerisi.Panel[] sonSayfa = bolum.sayfalar[bolum.sayfalar.Length - 1].paneller;
        if (sonSayfa.Length == 0 || !sonSayfa[sonSayfa.Length - 1].canli) { Bitir(); return; }
        if (sayfaNo != bolum.sayfalar.Length - 1) SayfayiKur(bolum.sayfalar.Length - 1);
        while (acilan < paneller.Count) PanelAc();
        foreach (PanelOgesi p in paneller) p.acilis = Mathf.Max(p.acilis, PanelToplam(p));
        BuyumeyeGec();
    }

    static bool IleriBasildi()
    {
        var k = Keyboard.current;
        var f = Mouse.current;
        var p = Gamepad.current;
        return k != null && (k.spaceKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame) || f != null && f.leftButton.wasPressedThisFrame
               || p != null && p.buttonSouth.wasPressedThisFrame;
    }

    static bool GecBasili()
    {
        var k = Keyboard.current;
        var p = Gamepad.current;
        return k != null && k.escapeKey.isPressed || p != null && p.buttonEast.isPressed;
    }

    // Sayfa ve paneller
    void SayfayiKur(int no)
    {
        sayfaNo = no;
        acilan = 0;
        paneller.Clear();
        sayfa.Clear();
        foreach (CizgiRomanVerisi.Panel v in bolum.sayfalar[no].paneller)
        {
            var p = new PanelOgesi { veri = v };
            p.golge = Ekle(sayfa, new VisualElement(), v.canli ? "cr-golge-canli" : "cr-golge");
            Yerlestir(p.golge, new Rect(v.yer.x + 9f, v.yer.y + 11f, v.yer.width, v.yer.height));
            p.kutu = Ekle(sayfa, new VisualElement(), "cr-panel");
            Yerlestir(p.kutu, v.yer);
            if (v.canli) p.kapak = Ekle(p.kutu, new VisualElement(), "cr-kapak");
            else
            {
                p.resim = Ekle(p.kutu, new VisualElement(), "cr-resim");
                if (v.resim != null) p.resim.style.backgroundImage = new StyleBackground(v.resim);
                else Ekle(p.resim, new Label((paneller.Count + 1).ToString()), "cr-ornek-no");
            }
            paneller.Add(p);
            Goster(p, false);
        }
        // Yazılar bütün panellerin üstündedir; yandaki panele taşabilir
        foreach (PanelOgesi p in paneller)
            foreach (CizgiRomanVerisi.Yazi y in p.veri.yazilar)
            {
                var oge = new CizgiRomanYazisi(y, p.veri.yer);
                sayfa.Add(oge);
                oge.style.visibility = Visibility.Hidden;
                p.yazilar.Add(oge);
            }
    }

    static void Yerlestir(VisualElement oge, Rect r)
    {
        oge.style.left = r.x;
        oge.style.top = r.y;
        oge.style.width = r.width;
        oge.style.height = r.height;
    }

    static void Goster(PanelOgesi p, bool acik)
    {
        p.kutu.style.visibility = acik ? Visibility.Visible : Visibility.Hidden;
        p.golge.style.visibility = p.kutu.style.visibility;
    }

    void PanelleriOynat(float dt)
    {
        foreach (PanelOgesi p in paneller)
        {
            if (p.acilis < 0f) continue;
            bool ilk = p.acilis == 0f;
            p.acilis += dt;
            if (ilk) Goster(p, true);

            // Panel: hafif büyüyerek yerine oturur. Canlı pencerenin çerçevesi oynamaz, kapağı açılır.
            float t = Mathf.Clamp01(p.acilis / panelSuresi);
            if (p.veri.canli) p.kapak.style.opacity = 1f - t;
            else
            {
                float b = Mathf.LerpUnclamped(0.86f, 1f, GeriSekme(t));
                p.kutu.style.scale = p.golge.style.scale = new Scale(new Vector2(b, b));
                p.kutu.style.opacity = p.golge.style.opacity = Mathf.Clamp01(t * 2.5f);
                float k = Mathf.SmoothStep(0f, 1f, p.acilis / kaymaSuresi) - 0.5f;
                p.resim.style.translate = new Translate(Length.Percent(k * 100f * Sinirla(p.veri.kayma.x)), Length.Percent(k * 100f * Sinirla(p.veri.kayma.y)));
            }

            for (int i = 0; i < p.yazilar.Count; i++)
            {
                float y = (p.acilis - panelSuresi - i * yaziAraligi) / yaziSuresi;
                if (y <= 0f) continue;
                p.yazilar[i].style.visibility = Visibility.Visible;
                float o = Mathf.LerpUnclamped(0.6f, 1f, GeriSekme(Mathf.Clamp01(y)));
                p.yazilar[i].style.scale = new Scale(new Vector2(o, o));
                p.yazilar[i].style.opacity = Mathf.Clamp01(y * 2f);
            }
        }
    }

    // Görüntü çerçeveden bu payla taşar; kayma payı geçemez, yoksa kenarda boşluk görünür
    static float Sinirla(float kayma) => Mathf.Clamp(kayma, -resimPayi, resimPayi) / (1f + 2f * resimPayi);

    static float GeriSekme(float t)
    {
        const float s = 1.7f;
        t -= 1f;
        return t * t * ((s + 1f) * t + s) + 1f;
    }

    // Canlı pencere
    void CanliyiAc()
    {
        // Leylek havadaysa oyun durmuş kalır: kontrol yokken uçup gitmesin
        var leylek = giris != null ? giris.GetComponent<LeylekHareket>() : null;
        if (leylek == null || leylek.AnlikDurum == LeylekHareket.Durum.Yerde) Time.timeScale = 1f;
        gorunus.Ac(1f);
    }

    void BuyumeyeGec()
    {
        asama = Asama.Buyume;
        sure = 0f;
        kararti.style.opacity = 0f;
        ipucu.style.display = DisplayStyle.None;
    }

    // Sayfanın ekrandaki yeri; kamera ve kâğıt her karede buna uyar
    void LateUpdate()
    {
        if (!Acik || asama == Asama.Kararma) return;
        float en = kok.resolvedStyle.width, boy = kok.resolvedStyle.height;
        if (float.IsNaN(en) || en < 1f) return;

        float olcek = Mathf.Min(en / sayfaEni, boy / sayfaBoyu);
        var konum = new Vector2((en - sayfaEni * olcek) / 2f, (boy - sayfaBoyu * olcek) / 2f);
        if (asama == Asama.Cevirme)
        {
            float t = Mathf.Clamp01(sure / cevirmeSuresi);
            konum.x += t < 0.5f ? -en * Mathf.Pow(t * 2f, 2.5f) : en * Mathf.Pow(2f - t * 2f, 2.5f);
        }

        PanelOgesi canli = paneller.Count > 0 && paneller[paneller.Count - 1].veri.canli ? paneller[paneller.Count - 1] : null;
        float buyume = 0f;
        if (canli != null && asama == Asama.Buyume)
        {
            // Panel, çerçevesi ekrandan çıkana kadar büyür; sayfanın geri kalanı onunla birlikte ekranın dışına kayar
            buyume = Mathf.SmoothStep(0f, 1f, sure / buyumeSuresi);
            Rect r = canli.veri.yer;
            float son = 1.04f * Mathf.Max(en / r.width, boy / r.height);
            Vector2 orta = Vector2.Lerp(konum + r.center * olcek, new Vector2(en, boy) / 2f, buyume);
            olcek = Mathf.Exp(Mathf.Lerp(Mathf.Log(olcek), Mathf.Log(son), buyume));
            konum = orta - r.center * olcek;
        }
        sayfa.style.translate = new Translate(konum.x, konum.y);
        sayfa.style.scale = new Scale(new Vector2(olcek, olcek));

        bool pencere = canli != null && canli.acilis >= 0f;
        Rect delik = pencere ? new Rect(konum + canli.veri.yer.position * olcek, canli.veri.yer.size * olcek) : new Rect(0f, 0f, 0f, 0f);
        KagidiSer(delik, en, boy);
        if (pencere)
        {
            KamerayiSigdir(delik, en, boy);
            gorunus.Ac(1f - Mathf.SmoothStep(0f, 1f, buyume * 1.6f - 0.6f));
        }
        if (asama == Asama.Buyume && sure >= buyumeSuresi) Bitir();
    }

    // Kâğıt, pencerenin dört yanını kaplar
    void KagidiSer(Rect delik, float en, float boy)
    {
        float sol = Mathf.Clamp(delik.xMin, 0f, en), sag = Mathf.Clamp(delik.xMax, 0f, en);
        float ust = Mathf.Clamp(delik.yMin, 0f, boy), alt = Mathf.Clamp(delik.yMax, 0f, boy);
        Yerlestir(kagitlar[0], new Rect(0f, 0f, en, ust));
        Yerlestir(kagitlar[1], new Rect(0f, alt, en, boy - alt));
        Yerlestir(kagitlar[2], new Rect(0f, ust, sol, alt - ust));
        Yerlestir(kagitlar[3], new Rect(sag, ust, en - sag, alt - ust));
    }

    // Kameranın tam ekran görüntüsünü pencerenin ekrandaki parçasına küçültüp kaydırır; pencere ekranı kaplayınca normale döner
    void KamerayiSigdir(Rect delik, float en, float boy)
    {
        float sol = Mathf.Max(delik.xMin, 0f) / en, sag = Mathf.Min(delik.xMax, en) / en;
        float ust = Mathf.Max(delik.yMin, 0f) / boy, alt = Mathf.Min(delik.yMax, boy) / boy;
        float olcek = Mathf.Clamp(Mathf.Max(sag - sol, alt - ust), 0.05f, 1f);
        var orta = new Vector3(sol + sag - 1f, 1f - ust - alt, 0f);
        kamera.ResetProjectionMatrix();
        kamera.projectionMatrix = Matrix4x4.TRS(orta, Quaternion.identity, new Vector3(olcek, olcek, 1f)) * kamera.projectionMatrix;
    }

    void Bitir()
    {
        Acik = false;
        asama = Asama.Kapali;
        gorunus?.Kapat();
        if (kamera != null) kamera.ResetProjectionMatrix();
        if (kok != null) kok.style.display = DisplayStyle.None;
        sayfa?.Clear();
        paneller.Clear();
        Time.timeScale = eskiZaman;
        if (giris != null) giris.etkin = girisAcikti;
        Action islem = bitince;
        bitince = null;
        islem?.Invoke();
    }
}

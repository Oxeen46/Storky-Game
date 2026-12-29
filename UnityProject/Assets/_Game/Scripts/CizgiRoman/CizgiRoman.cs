using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

// Çizgi roman ekranı (docs/ANLATIM.md). Her basış ya sıradaki balonu ya da sıradaki paneli açar. Daha önce izlenmiş bölüm atlanabilir.
// Yalnızca yeni açılan panel oynar; öncekiler renksizleşip soluklaşır.
// Başta oyun donar, çizgi romana döner ve küçülüp ilk panelin yerine oturur. İlk panel "canli" ise oyunun o anki görüntüsü
// orada donmuş kalır (tek kare kopyalanır, oyun ikinci kez çizilmez); resimliyse resim onun üstünde belirir.
// Sonda tersi olur: son "canli" panel kâğıtta açılan pencereden görünen oyunun kendisidir, büyüyüp ekranı kaplar.
// Verisinde perde yazısı olan bölüm (açılış) oyundan değil siyah ekrandan başlar: yazılar sırayla belirip söner, kâğıt karanlıktan çıkar.
// Kameranın görüntüsü pencereye sığacak kadar küçültülüp kaydırılır, bu yüzden geçişlerde hiçbir şey zıplamaz.
[DefaultExecutionOrder(1000)]     // LeylekKamera'dan sonra
[RequireComponent(typeof(UIDocument))]
public class CizgiRoman : MonoBehaviour
{
    enum Asama { Kapali, Perde, Kuculme, Okuma, Cevirme, Buyume }

    // Bağlantılar
    [SerializeField] Material murekkep;

    // Süreler (sn)
    [Header("Süreler")]
    [Tooltip("Oyunun ilk panele küçülmesi.")]
    [SerializeField, Min(0.01f)] float kuculmeSuresi = 1.1f;
    [Tooltip("İlk panelin resminin oyun görüntüsü üstünde belirmesi.")]
    [SerializeField, Min(0.01f)] float solmaSuresi = 0.45f;
    [SerializeField, Min(0.01f)] float panelSuresi = 0.28f;
    [Tooltip("Aynı basışta gelen yazıların arası.")]
    [SerializeField, Min(0f)] float yaziAraligi = 0.35f;
    [SerializeField, Min(0.01f)] float yaziSuresi = 0.2f;
    [SerializeField, Min(0.01f)] float cevirmeSuresi = 0.55f;
    [SerializeField, Min(0.01f)] float buyumeSuresi = 1.1f;
    [Tooltip("Yeni panelin görüntüsü bu sürede yerine kayar, sonra durur.")]
    [SerializeField, Min(0.1f)] float kaymaSuresi = 1.6f;
    [Tooltip("Yeni panel açılınca öncekilerin solma süresi ve kâğıt renginin örtme payı.")]
    [SerializeField] Vector2 eskiSolma = new Vector2(0.5f, 0.22f);
    [Tooltip("Siyah ekranda bir yazının belirme, durma ve sönme süresi; w: yazılardan önceki ve aralarındaki boşluk.")]
    [SerializeField] Vector4 perdeSureleri = new Vector4(1.4f, 5.6f, 1.2f, 0.7f);
    [Tooltip("Siyah ekranın kâğıda açılması.")]
    [SerializeField, Min(0.01f)] float perdeAcilmasi = 1.2f;

    // Durum
    public static bool Acik { get; private set; }

    const float sayfaEni = 1920f, sayfaBoyu = 1080f, resimPayi = 0.06f;

    class PanelOgesi
    {
        public CizgiRomanVerisi.Panel veri;
        public VisualElement kutu, golge, resim, kapak, solma;
        public float eski;              // 0: yeni panel, 1: solmuş
        public bool oyundan;            // oyun bu panele küçüldü
        public float sure;              // açılma süresi
        public float acilis = -1f;      // açılışından beri geçen süre; eksi ise kapalı
        public readonly List<VisualElement> yazilar = new List<VisualElement>();
        public readonly List<float> gecen = new List<float>();      // yazının açılışından beri geçen süre; eksi: bekliyor
        public int acilanYazi;
    }

    CizgiRomanVerisi bolum;
    Action bitince, sonSayfada;
    Asama asama;
    int sayfaNo, acilan, perdeNo;
    float sure;
    bool cevrildi, pencereAcik, dondur;
    readonly List<PanelOgesi> paneller = new List<PanelOgesi>();

    // Kamera penceresi
    Camera kamera;
    CizgiRomanMurekkep gorunus;
    RenderTexture donmus;       // ilk panelde kalan oyun görüntüsü
    LeylekGiris giris;
    AudioSource muzik;

    // Arayüz öğeleri
    VisualElement ekran, kok, kagit, sayfa, perde;
    VisualElement ipucu, ipucuTus;
    AtlamaIpucu atlama;
    bool? cizilenKol;
    bool atlanir, sonSayfaKuruldu;
    float bekleme;      // sıradaki basış beklenirken geçen süre
    Label perdeYazi;
    readonly VisualElement[] kagitlar = new VisualElement[4];

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => Acik = false;

    void OnEnable()
    {
        ekran = GetComponent<UIDocument>().rootVisualElement;
        kok = ekran.Q<VisualElement>("kok");
        kagit = kok.Q<VisualElement>("kagit");
        for (int i = 0; i < kagitlar.Length; i++) kagitlar[i] = Ekle(kagit, new VisualElement(), "cr-kagit");
        sayfa = kok.Q<VisualElement>("sayfa");
        ipucu = kok.Q<VisualElement>("ipucu");
        ipucuTus = ipucu.Q<VisualElement>("ipucuTus");
        ipucu.Q<Label>("ipucuYazi").text = Metinler.Al("cr.ipucu");
        cizilenKol = null;
        perde = kok.Q<VisualElement>("perde");
        perdeYazi = kok.Q<Label>("perdeYazi");
        kok.Add(atlama = new AtlamaIpucu());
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

    // Görünüşün gölgelendiricisi ve kodu yükleme yazısının arkasında bir kez çalışır (AcilisIsitmasi); güç 0 görüntüyü değiştirmez
    public System.Collections.IEnumerator Isit()
    {
        if (Acik || Camera.main == null) yield break;
        kamera = Camera.main;
        gorunus ??= new CizgiRomanMurekkep(murekkep, kamera);
        var deneme = new RenderTexture(16, 16, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        gorunus.Ac(0f);
        gorunus.Kopyala(deneme, new Rect(0f, 0f, 1f, 1f));
        yield return null;
        yield return null;
        if (!pencereAcik)      // bölüm bu arada penceresini açtıysa görünüş artık onundur
        {
            gorunus.Kopyala(null, default);
            gorunus.Kapat();
        }
        deneme.Release();
        Destroy(deneme);
    }

    // Bölümü açar; bitince oyun kaldığı yerden sürer. sonSayfada: son sayfa kurulurken çağrılır, oyun o sırada görünmez
    // (Storky'yi başka yere koymak için). Tek sayfalık bölümde ilk panel donar donmaz çağrılır.
    public void Oynat(CizgiRomanVerisi veri, Action bitti = null, Action sonSayfada = null)
    {
        if (Acik || veri == null || veri.sayfalar.Length == 0) return;
        bolum = veri;
        bitince = bitti;
        this.sonSayfada = sonSayfada;
        Acik = true;
        bool perdeli = veri.perde.Length > 0;
        asama = perdeli ? Asama.Perde : Asama.Kuculme;
        perdeNo = 0;
        sure = 0f;
        cevrildi = sonSayfaKuruldu = false;
        atlanir = AtlamaIpucu.Izlendi(veri.name);

        kamera = Camera.main;
        gorunus ??= new CizgiRomanMurekkep(murekkep, kamera);
        giris = FindAnyObjectByType<LeylekGiris>();
        if (giris != null) giris.etkin = false;
        Time.timeScale = 0f;

        SayfayiKur(0);
        kok.style.display = DisplayStyle.Flex;
        ipucu.style.display = DisplayStyle.None;
        perde.style.display = perdeli ? DisplayStyle.Flex : DisplayStyle.None;
        perde.style.opacity = 1f;
        perdeYazi.style.opacity = 0f;
        if (perdeli) return;
        MuzikBaslat();
        // İlk panelin çerçevesi açık, içi boştur: oyun oradan görünür
        PanelOgesi ilk = paneller[0];
        ilk.oyundan = true;
        if (ilk.resim != null) { ilk.sure = solmaSuresi; ilk.resim.style.opacity = 0f; }
        Goster(ilk, true);
    }

    static float MuzikSesi => OyunAyarlari.Sayi(OyunAyarlari.Ayar.SesMuzik) / 100f;

    void MuzikBaslat()
    {
        if (bolum.muzik == null) return;
        if (muzik == null) muzik = gameObject.AddComponent<AudioSource>();
        muzik.clip = bolum.muzik;
        muzik.volume = MuzikSesi;
        muzik.Play();
    }

    // Akış
    void Update()
    {
        if (!Acik) return;
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        sure += dt;
        bool atlanabilir = atlanir && asama != Asama.Buyume && !AnaMenu.Acik && !IcMekanGecisi.Mesgul;
        if (atlama.Guncelle(atlanabilir) || AtlamaIpucu.TestGecti && asama != Asama.Buyume)
        {
            Atla();
            return;
        }
        switch (asama)
        {
            case Asama.Perde: PerdeGuncelle(); break;
            case Asama.Kuculme: KuculmeGuncelle(); break;
            case Asama.Okuma: OkumaGuncelle(); break;
            case Asama.Cevirme: CevirmeGuncelle(); break;
        }
        if (Acik) PanelleriOynat(dt);
    }

    // Sayfanın yapacağı iş (Storky'yi yerine koymak) atlanınca da yapılır
    void Atla()
    {
        SonSayfayiBildir();
        Bitir();
    }

    void SonSayfayiBildir()
    {
        if (sonSayfaKuruldu) return;
        sonSayfaKuruldu = true;
        sonSayfada?.Invoke();
    }

    // Siyah ekran: yazılar sırayla belirir ve söner. Menü kapanmadan ve arkada iç mekân yüklenirken başlamaz.
    void PerdeGuncelle()
    {
        if (AnaMenu.Acik || perdeNo == 0 && IcMekanGecisi.Mesgul)
        {
            sure = 0f;
            return;
        }
        if (perdeNo < bolum.perde.Length)
        {
            float t = sure - perdeSureleri.w, son = perdeSureleri.x + perdeSureleri.y + perdeSureleri.z;
            if (t <= 0f) return;
            perdeYazi.text = Metinler.Al(bolum.perde[perdeNo]);
            perdeYazi.style.opacity = Mathf.SmoothStep(0f, 1f, Mathf.Min(t / perdeSureleri.x, (son - t) / perdeSureleri.z));
            if (t < son) return;
            if (++perdeNo == bolum.perde.Length) MuzikBaslat();
            sure = 0f;
            return;
        }
        perdeYazi.style.opacity = 0f;
        perde.style.opacity = 1f - Mathf.SmoothStep(0f, 1f, sure / perdeAcilmasi);
        if (sure < perdeAcilmasi) return;
        perde.style.display = DisplayStyle.None;
        OkumayaGec();
        PanelAc();
    }

    void KuculmeGuncelle()
    {
        if (sure < kuculmeSuresi) return;
        OkumayaGec();
        if (paneller[0].veri.canli) dondur = true;
        PanelAc();
    }

    void OkumayaGec()
    {
        asama = Asama.Okuma;
        sure = 0f;
    }

    void OkumaGuncelle()
    {
        PanelOgesi son = paneller[acilan - 1];
        IpucuCiz(Bitti(son));
        if (!IleriBasildi() || sure < 0.1f) return;
        SesCalar.Cal(SesAdi.Ileri, menu: true);

        // Açılmakta olan şey varsa önce o tamamlanır; sonra sıradaki balon, o da yoksa sıradaki panel gelir
        if (!Bitti(son)) Tamamla(son);
        else if (son.acilanYazi < son.yazilar.Count) YaziAc(son, 0f);
        else if (acilan < paneller.Count) PanelAc();
        else if (OyunPenceresi(son)) BuyumeyeGec();
        else if (sayfaNo + 1 < bolum.sayfalar.Length) { asama = Asama.Cevirme; sure = 0f; SesCalar.Cal(SesAdi.Kagit, menu: true); }
        else Bitir();
    }

    // Tuş, sıradaki basış beklenirken belirir ve hafifçe atar
    const float ipucuGecikmesi = 3f;
    void IpucuCiz(bool bekliyor)
    {
        bool kol = LeylekGiris.GamepadKullaniliyor;
        if (kol != cizilenKol)
        {
            cizilenKol = kol;
            ipucuTus.Clear();
            foreach (TusSimgesi tus in Tuslar.Simgeler("ileri", kol, 62f)) ipucuTus.Add(tus);
        }
        bekleme = bekliyor ? bekleme + Time.unscaledDeltaTime : 0f;
        ipucu.style.display = DisplayStyle.Flex;
        // Simge okumaya zaman bıraktıktan sonra belirir (Safa, Oturum 50)
        float gorunen = bekleme - ipucuGecikmesi;
        ipucu.style.opacity = Mathf.Clamp01(gorunen / 0.35f);
        float b = 1f + 0.05f * Mathf.Max(0f, Mathf.Sin(gorunen * 4.2f));
        ipucuTus.style.scale = new Scale(new Vector2(b, b));
    }

    void PanelAc()
    {
        PanelOgesi p = paneller[acilan++];
        p.acilis = 0f;
        SesCalar.Cal(SesAdi.Belirme, menu: true);
        if (OyunPenceresi(p)) CanliyiAc();
        SesleriCal(p, -1, 0f);
        YaziAc(p, p.sure);
    }

    // Panelin kendi sesleri: panelle ya da belirttiği yazıyla birlikte
    static void SesleriCal(PanelOgesi p, int yazi, float gecikme)
    {
        foreach (CizgiRomanVerisi.PanelSesi s in p.veri.sesler)
            if (s.yazi == yazi) SesCalar.Cal(s.ad, s.duzey, s.perde, gecikme + s.gecikme, menu: true);
    }

    // Sıradaki yazıyı ve onunla birlikte gelenleri açar
    void YaziAc(PanelOgesi p, float gecikme)
    {
        bool ilk = true;
        while (p.acilanYazi < p.yazilar.Count && (ilk || p.veri.yazilar[p.acilanYazi].birlikte))
        {
            SesleriCal(p, p.acilanYazi, gecikme);
            Homurtu.Balon(p.veri.yazilar[p.acilanYazi], gecikme);
            p.gecen[p.acilanYazi++] = -gecikme;
            gecikme += yaziAraligi;
            ilk = false;
        }
    }

    bool Bitti(PanelOgesi p)
    {
        if (p.acilis < p.sure) return false;
        for (int i = 0; i < p.acilanYazi; i++) if (p.gecen[i] < yaziSuresi) return false;
        return true;
    }

    void Tamamla(PanelOgesi p)
    {
        p.acilis = Mathf.Max(p.acilis, p.sure);
        for (int i = 0; i < p.acilanYazi; i++) p.gecen[i] = Mathf.Max(p.gecen[i], yaziSuresi);
    }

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

    // Bölümün son paneli olan canlı panel; ilk sayfanın başındaki canlı panel donmuş görüntüdür
    bool OyunPenceresi(PanelOgesi p) => p.veri.canli && sayfaNo == bolum.sayfalar.Length - 1 && p == paneller[paneller.Count - 1];

    static bool IleriBasildi() => Diyalog.IleriBasildi();

    // Sayfa ve paneller
    void SayfayiKur(int no)
    {
        sayfaNo = no;
        if (no > 0 && no == bolum.sayfalar.Length - 1) SonSayfayiBildir();
        acilan = 0;
        paneller.Clear();
        sayfa.Clear();
        foreach (CizgiRomanVerisi.Panel v in bolum.sayfalar[no].paneller)
        {
            var p = new PanelOgesi { veri = v, sure = panelSuresi };
            p.golge = Ekle(sayfa, new VisualElement(), "cr-golge");
            Yerlestir(p.golge, new Rect(v.yer.x + 9f, v.yer.y + 11f, v.yer.width, v.yer.height));
            p.kutu = Ekle(sayfa, new VisualElement(), "cr-panel");
            Yerlestir(p.kutu, v.yer);
            bool donuk = v.canli && no == 0 && paneller.Count == 0;
            if (v.canli && !donuk) p.kapak = Ekle(p.kutu, new VisualElement(), "cr-kapak");
            else if (!donuk)
            {
                p.resim = Ekle(p.kutu, new VisualElement(), "cr-resim");
                if (v.resim != null) p.resim.style.backgroundImage = new StyleBackground(v.resim);
                else Ekle(p.resim, new Label((paneller.Count + 1).ToString()), "cr-ornek-no");
            }
            if (!v.canli || donuk) p.solma = Ekle(p.kutu, new VisualElement(), "cr-solma");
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
                p.gecen.Add(float.NegativeInfinity);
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
        for (int no = 0; no < paneller.Count; no++)
        {
            PanelOgesi p = paneller[no];
            if (p.acilis < 0f) continue;
            if (p.solma != null && no < acilan - 1 && p.eski < 1f) Soldur(p, dt);
            bool ilk = p.acilis == 0f;
            p.acilis += dt;
            if (ilk) Goster(p, true);

            // Panel: hafif büyüyerek yerine oturur. Canlı pencerenin çerçevesi oynamaz, kapağı açılır.
            float t = Mathf.Clamp01(p.acilis / p.sure);
            if (p.kapak != null) p.kapak.style.opacity = 1f - t;
            else if (p.resim != null)
            {
                if (p.oyundan) p.resim.style.opacity = t;
                else
                {
                    float b = Mathf.LerpUnclamped(0.86f, 1f, GeriSekme(t));
                    p.kutu.style.scale = p.golge.style.scale = new Scale(new Vector2(b, b));
                    p.kutu.style.opacity = p.golge.style.opacity = Mathf.Clamp01(t * 2.5f);
                }
                float k = KaymaYeri(p);
                p.resim.style.translate = new Translate(Length.Percent(k * 100f * Sinirla(p.veri.kayma.x)), Length.Percent(k * 100f * Sinirla(p.veri.kayma.y)));
            }

            for (int i = 0; i < p.yazilar.Count; i++)
            {
                p.gecen[i] += dt;
                float y = p.gecen[i] / yaziSuresi;
                bool mektup = p.veri.yazilar[i].tur == CizgiRomanVerisi.YaziTuru.Mektup;
                if (mektup && p.resim != null) CizgiRomanYazisi.Kaydir(p.yazilar[i], MektupKaymasi(p));
                if (y <= 0f) continue;
                p.yazilar[i].style.visibility = Visibility.Visible;
                float o = mektup ? 1f : Mathf.LerpUnclamped(0.6f, 1f, GeriSekme(Mathf.Clamp01(y)));
                p.yazilar[i].style.scale = new Scale(new Vector2(o, o));
                p.yazilar[i].style.opacity = Mathf.Clamp01(y * 2f) * Mathf.Lerp(1f, 0.72f, p.eski);
            }
        }
    }

    // Eski panel: renkleri kısılır, üstüne ince kâğıt rengi gelir
    void Soldur(PanelOgesi p, float dt)
    {
        p.eski = Mathf.Min(1f, p.eski + dt / Mathf.Max(0.01f, eskiSolma.x));
        p.solma.BringToFront();
        p.solma.style.opacity = eskiSolma.y * p.eski;
        if (p.eski >= 0.3f) p.kutu.AddToClassList("cr-eski");
    }

    // Görüntü çerçeveden bu payla taşar; kayma payı geçemez, yoksa kenarda boşluk görünür
    static float Sinirla(float kayma) => Mathf.Clamp(kayma, -resimPayi, resimPayi) / (1f + 2f * resimPayi);

    // Resmin kayması: -0,5 (panel açılırken) … 0,5 (durduğu yer)
    float KaymaYeri(PanelOgesi p) => Mathf.SmoothStep(0f, 1f, Mathf.Sqrt(Mathf.Clamp01(p.acilis / kaymaSuresi))) - 0.5f;

    // Mektubun yazısı resimle birlikte kayar, kâğıda yapışık durur; resim durunca kendi yerindedir (Safa, Oturum 51)
    Vector2 MektupKaymasi(PanelOgesi p) => Vector2.Scale(new Vector2(Mathf.Clamp(p.veri.kayma.x, -resimPayi, resimPayi), Mathf.Clamp(p.veri.kayma.y, -resimPayi, resimPayi)), p.veri.yer.size) * (KaymaYeri(p) - 0.5f);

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
    }

    void BuyumeyeGec()
    {
        asama = Asama.Buyume;
        sure = 0f;
        ipucu.style.display = DisplayStyle.None;
    }

    // Sayfanın ekrandaki yeri; kamera ve kâğıt her karede buna uyar
    void LateUpdate()
    {
        if (!Acik) return;
        float en = ekran.resolvedStyle.width, boy = ekran.resolvedStyle.height;
        if (float.IsNaN(en) || en < 1f) return;

        float olcek = Mathf.Min(en / sayfaEni, boy / sayfaBoyu);
        var konum = new Vector2((en - sayfaEni * olcek) / 2f, (boy - sayfaBoyu * olcek) / 2f);
        if (asama == Asama.Cevirme)
        {
            float t = Mathf.Clamp01(sure / cevirmeSuresi);
            konum.x += t < 0.5f ? -en * Mathf.Pow(t * 2f, 2.5f) : en * Mathf.Pow(2f - t * 2f, 2.5f);
        }

        PanelOgesi pencere = Pencere();
        float buyume = asama == Asama.Kuculme ? 1f - Mathf.SmoothStep(0f, 1f, sure / kuculmeSuresi)
                     : asama == Asama.Buyume ? Mathf.SmoothStep(0f, 1f, sure / buyumeSuresi) : 0f;
        if (pencere != null && buyume > 0f)
        {
            // Büyüme 1 iken panelin çerçevesi ekranın dışındadır; sayfanın geri kalanı da onunla birlikte kayar
            Rect r = pencere.veri.yer;
            float son = 1.04f * Mathf.Max(en / r.width, boy / r.height);
            Vector2 orta = Vector2.Lerp(konum + r.center * olcek, new Vector2(en, boy) / 2f, buyume);
            olcek = Mathf.Exp(Mathf.Lerp(Mathf.Log(olcek), Mathf.Log(son), buyume));
            konum = orta - r.center * olcek;
        }
        sayfa.style.translate = new Translate(konum.x, konum.y);
        sayfa.style.scale = new Scale(new Vector2(olcek, olcek));

        Rect delik = pencere != null ? new Rect(konum + pencere.veri.yer.position * olcek, pencere.veri.yer.size * olcek) : new Rect(0f, 0f, 0f, 0f);
        KagidiSer(delik, en, boy);
        if (pencere != null)
        {
            KamerayiSigdir(delik, en, boy);
            gorunus.Ac(1f - Mathf.SmoothStep(0f, 1f, buyume * 1.6f - 0.6f));
            pencereAcik = true;
        }
        else PencereyiKapat();
        if (dondur) Dondur(delik, en, boy);
        if (asama == Asama.Buyume && muzik != null) muzik.volume = (1f - buyume) * MuzikSesi;
        if (asama == Asama.Buyume && sure >= buyumeSuresi) Bitir();
    }

    // Oyunun şu an içinden göründüğü panel
    PanelOgesi Pencere()
    {
        PanelOgesi ilk = paneller[0], son = paneller[paneller.Count - 1];
        if (asama == Asama.Kuculme) return ilk;
        if (OyunPenceresi(son) && son.acilis >= 0f) return son;
        return dondur || ilk.oyundan && ilk.resim != null && ilk.acilis < ilk.sure ? ilk : null;
    }

    // Pencereden görünen kareyi kopyalayıp ilk panele resim olarak koyar; sonraki karede pencere kapanır
    void Dondur(Rect delik, float en, float boy)
    {
        dondur = false;
        int w = Screen.width, h = Screen.height;
        int x = Mathf.RoundToInt(delik.x / en * w), y = Mathf.RoundToInt((1f - delik.yMax / boy) * h);
        int pw = Mathf.RoundToInt(delik.width / en * w), ph = Mathf.RoundToInt(delik.height / boy * h);
        DonmusuSil();
        donmus = new RenderTexture(pw, ph, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        // Arayüz kameradan sonra çizildiği için resim bu karede dolmuş olur
        gorunus.Kopyala(donmus, new Rect((float)x / w, (float)y / h, (float)pw / w, (float)ph / h));
        VisualElement resim = new VisualElement();
        Ekle(paneller[0].kutu, resim, "cr-donmus");
        resim.style.backgroundImage = Background.FromRenderTexture(donmus);
        if (bolum.sayfalar.Length == 1) SonSayfayiBildir();
    }

    void DonmusuSil()
    {
        if (donmus == null) return;
        gorunus.Kopyala(null, default);
        donmus.Release();
        Destroy(donmus);
        donmus = null;
    }

    void PencereyiKapat()
    {
        if (!pencereAcik) return;
        pencereAcik = false;
        gorunus.Kapat();
        if (kamera != null) kamera.ResetProjectionMatrix();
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
        AtlamaIpucu.Isaretle(bolum.name);
        SesCalar.KonusmaSus();
        atlama.Guncelle(false);
        Acik = false;
        asama = Asama.Kapali;
        PencereyiKapat();
        dondur = false;
        DonmusuSil();
        if (muzik != null) muzik.Stop();
        if (kok != null) kok.style.display = DisplayStyle.None;
        sayfa?.Clear();
        paneller.Clear();
        // Bölüm bitince oyun her zaman yürür: başlarken bulduğu "durmuş" hâle dönmez (Oturum 50, donma hatası)
        if (!AnaMenu.Acik)
        {
            Time.timeScale = 1f;
            if (giris != null) giris.etkin = true;
        }
        Action islem = bitince;
        bitince = null;
        islem?.Invoke();
    }
}

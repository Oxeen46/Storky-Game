using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

// Mini harita (Safa, Oturum 52): sağ altta yuvarlak; Storky ortadadır, resimler büyük haritanınkilerdir (HaritaEkrani).
// Kuzey yukarıdadır; ayarlardan Storky'nin yönüne göre dönen hâli açılır. Hızlandıkça daha geniş alanı gösterir.
// Kenara yalnızca üç şey tutunur: süren görevin hedefi, takip edilen iş ve kuzey işareti; ötekiler alana girince görünür.
// LeylekHud kurar ve her kare çizer. Maliyet: resim yalnızca kaydırılıp ölçeklenir, hiçbir şey yeniden çizilmez; işler saniyede iki kez yoklanır.
public class MiniHarita
{
    // Ayarlar (1080p pikseli)
    const float cap = 232f, kenarlik = 6f, kenarBoslugu = 36f;
    const float simgeBoyu = 27f, takipBoyu = 32f, ruzgarBoyu = 19f, storkyBoyu = 42f, koniBoyu = 74f;
    const float kuzeyPayi = 2f, tutunmaPayi = 17f, gizlemePayi = 14f;

    // Gösterilen alan: yarıçap (m); yavaşken yakın, bu hızda (m/sn) en geniş
    const float yakinYaricap = 170f, genisYaricap = 430f, genisHiz = 34f, yaricapHizi = 0.9f;
    const float isYoklama = 0.5f;
    static readonly Vector2 solmaAraligi = new Vector2(16f, 38f);       // Storky'ye bu kadar yaklaşan simge solar (piksel)
    const float yukseklikFarki = 25f;       // hedef bu kadar yukarıda ya da aşağıdaysa (m) ok çıkar

    // Görsel ağaç
    readonly VisualElement kok, daire, resimler, isaretler, kuzey, hedef;
    readonly StorkyIsareti storky;
    readonly LeylekKamera kamera;
    readonly List<VisualElement> adaResimleri = new List<VisualElement>();
    readonly Vector2 resimKosesi;           // resmin sol üstü: en batı, en kuzey

    // İşaretler
    class Isaret { public VisualElement oge, fark; public Vector3 yer; public Transform izlenen; public bool tutunur; }
    readonly List<Isaret> isler = new List<Isaret>(), ruzgarlar = new List<Isaret>();
    readonly Isaret hedefIsareti;
    readonly List<GorevYonetici.HaritaIsareti> okunan = new List<GorevYonetici.HaritaIsareti>();
    int isImzasi;
    float sonYoklama = float.NegativeInfinity, yaricap = yakinYaricap;
    bool acik = true;

    // Kurulum: harita verisi yoksa null döner
    public static MiniHarita Kur(VisualElement ebeveyn)
    {
        HaritaEkrani harita = Object.FindAnyObjectByType<HaritaEkrani>(FindObjectsInactive.Include);
        return harita == null || !harita.VeriVar ? null : new MiniHarita(ebeveyn, harita);
    }

    MiniHarita(VisualElement ebeveyn, HaritaEkrani harita)
    {
        kamera = Object.FindAnyObjectByType<LeylekKamera>();
        kok = Oge(ebeveyn);
        kok.name = "miniHarita";
        kok.style.right = kok.style.bottom = kenarBoslugu;
        kok.style.width = kok.style.height = cap;
        kok.style.transformOrigin = new TransformOrigin(Length.Percent(100f), Length.Percent(100f));

        // Çerçeve ve yuvarlak pencere
        Yuvarlak(kok, cap);
        kok.style.backgroundColor = (Color)new Color32(18, 21, 33, 235);
        daire = Oge(kok);
        daire.style.left = daire.style.top = kenarlik;
        daire.style.width = daire.style.height = cap - kenarlik * 2f;
        Yuvarlak(daire, cap);
        daire.style.overflow = Overflow.Hidden;
        daire.style.backgroundColor = HaritaEkrani.DenizRengi;

        resimler = Oge(daire);
        resimler.style.left = resimler.style.top = cap * 0.5f - kenarlik;
        resimler.style.transformOrigin = new TransformOrigin(0f, 0f);
        resimler.usageHints = UsageHints.GroupTransform;
        resimKosesi = harita.ResimleriEkle(resimler, adaResimleri);

        // Çerçeve üstten de geçer: yuvarlak pencerenin tırtıklı kenarını örter
        VisualElement cerceve = Oge(kok);
        cerceve.style.left = cerceve.style.top = 0f;
        cerceve.style.width = cerceve.style.height = cap;
        Yuvarlak(cerceve, cap);
        Kenarlik(cerceve, kenarlik + 2f, new Color32(18, 21, 33, 255));

        // İşaretlerin sıfırı dairenin ortasıdır
        isaretler = Oge(kok);
        isaretler.style.left = isaretler.style.top = cap * 0.5f;
        storky = new StorkyIsareti(storkyBoyu, koniBoyu);
        isaretler.Add(storky);

        hedef = Oge(isaretler);
        hedef.usageHints = UsageHints.DynamicTransform;
        VisualElement elmas = Oge(hedef);
        elmas.style.left = elmas.style.top = -10f;
        elmas.style.width = elmas.style.height = 20f;
        elmas.style.rotate = new Rotate(new Angle(45f, AngleUnit.Degree));
        elmas.style.backgroundColor = (Color)new Color32(255, 214, 72, 255);
        Kenarlik(elmas, 3.5f, new Color32(18, 21, 33, 255));
        hedefIsareti = new Isaret { oge = hedef, tutunur = true, fark = FarkOku(hedef) };

        // Kuzey
        kuzey = Oge(isaretler);
        kuzey.usageHints = UsageHints.DynamicTransform;
        var harf = new Label("N") { pickingMode = PickingMode.Ignore };
        harf.style.position = Position.Absolute;
        harf.style.left = harf.style.top = -13f;
        harf.style.width = harf.style.height = 26f;
        harf.style.marginLeft = harf.style.marginRight = harf.style.marginTop = harf.style.marginBottom = 0f;
        harf.style.paddingLeft = harf.style.paddingRight = harf.style.paddingTop = harf.style.paddingBottom = 0f;
        harf.style.unityTextAlign = TextAnchor.MiddleCenter;
        harf.style.unityFontStyleAndWeight = FontStyle.Bold;
        harf.style.fontSize = 17f;
        harf.style.color = (Color)new Color32(255, 247, 230, 255);
        harf.style.backgroundColor = (Color)new Color32(18, 21, 33, 255);
        Yuvarlak(harf, 26f);
        kuzey.Add(harf);
    }

    static VisualElement Oge(VisualElement ebeveyn)
    {
        var e = new VisualElement { pickingMode = PickingMode.Ignore };
        e.style.position = Position.Absolute;
        ebeveyn.Add(e);
        return e;
    }

    static void Yuvarlak(VisualElement e, float boy) =>
        e.style.borderTopLeftRadius = e.style.borderTopRightRadius = e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = boy * 0.5f;

    static void Kenarlik(VisualElement e, float kalin, Color renk)
    {
        e.style.borderTopWidth = e.style.borderBottomWidth = e.style.borderLeftWidth = e.style.borderRightWidth = kalin;
        e.style.borderTopColor = e.style.borderBottomColor = e.style.borderLeftColor = e.style.borderRightColor = renk;
    }

    // Yükseklik oku: hedef çok yukarıdaysa üstte yukarı, çok aşağıdaysa altta aşağı bakar
    static VisualElement FarkOku(VisualElement ebeveyn)
    {
        VisualElement e = Oge(ebeveyn);
        e.style.width = e.style.height = 0f;
        e.style.left = -8f;
        e.style.borderLeftWidth = e.style.borderRightWidth = 8f;
        e.style.borderLeftColor = e.style.borderRightColor = Color.clear;
        e.style.display = DisplayStyle.None;
        return e;
    }

    static void FarkCiz(VisualElement e, float fark, float yaricap)
    {
        bool var = Mathf.Abs(fark) > yukseklikFarki;
        Goster(e, var);
        if (!var) return;
        bool yukari = fark > 0f;
        e.style.borderBottomWidth = yukari ? 10f : 0f;
        e.style.borderTopWidth = yukari ? 0f : 10f;
        e.style.borderBottomColor = e.style.borderTopColor = Color.white;
        e.style.top = yukari ? -yaricap - 11f : yaricap + 1f;
    }

    static void Goster(VisualElement e, bool gorunur)
    {
        DisplayStyle d = gorunur ? DisplayStyle.Flex : DisplayStyle.None;
        if (e.style.display != d) e.style.display = d;
    }

    // Çizim: LeylekHud her karenin sonunda çağırır
    public void Ciz(LeylekHareket leylek, float panelOlcek)
    {
        bool gorunur = OyunAyarlari.Acik(OyunAyarlari.Ayar.MiniHarita) && !IcMekanGecisi.Iceride && !GorevKartlari.Acik && !kamera.Sahnede
            && !(GorevYonetici.Aktif != null && GorevYonetici.Aktif.MiniOynaniyor);     // mini oyunun kendi alanı haritada yoktur
        if (gorunur != acik)
        {
            acik = gorunur;
            Goster(kok, acik);
        }
        if (!acik) return;
        kok.style.scale = new Scale(new Vector2(panelOlcek, panelOlcek));

        if (Time.unscaledTime - sonYoklama > isYoklama)
        {
            sonYoklama = Time.unscaledTime;
            IsleriYokla();
            RuzgarlariYokla();
        }

        // Gösterilen alan hızla açılır
        float istenen = Mathf.Lerp(yakinYaricap, genisYaricap, Mathf.InverseLerp(6f, genisHiz, leylek.Hiz));
        yaricap = Mathf.Lerp(yaricap, istenen, 1f - Mathf.Exp(-yaricapHizi * Time.deltaTime));
        float ic = cap * 0.5f - kenarlik, olcek = ic / yaricap;

        // Resim: Storky ortada kalacak biçimde kayar, dönen haritada Storky'nin çevresinde döner
        Vector3 p = leylek.transform.position;
        float govde = leylek.transform.eulerAngles.y, bakis = kamera.transform.eulerAngles.y;
        float donus = OyunAyarlari.Acik(OyunAyarlari.Ayar.MiniHaritaDonusu) ? bakis : 0f;
        Vector2 kose = Cevir(new Vector2(resimKosesi.x - p.x, p.z - resimKosesi.y) * olcek, donus);
        resimler.style.translate = new Translate(kose.x, kose.y);
        resimler.style.scale = new Scale(new Vector2(olcek, olcek));
        resimler.style.rotate = new Rotate(new Angle(-donus, AngleUnit.Degree));
        storky.Yon(govde - donus, bakis - donus);

        Vector2 k = Cevir(new Vector2(0f, -(cap * 0.5f - kuzeyPayi)), donus);
        kuzey.style.translate = new Translate(k.x, k.y);

        // İşaretler
        foreach (Isaret i in ruzgarlar) Koy(i, p, olcek, donus);
        foreach (Isaret i in isler) Koy(i, p, olcek, donus);
        bool hedefVar = GorevYonetici.HaritaHedefi(out hedefIsareti.yer);
        // Hedef takip edilen işin kendisiyse onun simgesi yeter
        foreach (Isaret i in isler) if (i.tutunur && (i.yer - hedefIsareti.yer).sqrMagnitude < HaritaEkrani.AyniYer * HaritaEkrani.AyniYer) hedefVar = false;
        if (hedefVar) Koy(hedefIsareti, p, olcek, donus);
        else Goster(hedef, false);
    }

    // Ekran yönünde (y aşağı) noktayı haritanın dönüşü kadar geri çevirir
    static Vector2 Cevir(Vector2 v, float derece)
    {
        if (derece == 0f) return v;
        float a = -derece * Mathf.Deg2Rad, s = Mathf.Sin(a), c = Mathf.Cos(a);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    void Koy(Isaret i, Vector3 leylek, float olcek, float donus)
    {
        if (i.izlenen != null) i.yer = i.izlenen.position;
        Vector2 e = Cevir(new Vector2(i.yer.x - leylek.x, leylek.z - i.yer.z) * olcek, donus);
        float uzak = e.magnitude, sinir = cap * 0.5f - (i.tutunur ? tutunmaPayi : gizlemePayi);
        bool disarida = uzak > sinir;
        Goster(i.oge, i.tutunur || !disarida);
        if (disarida && !i.tutunur) return;
        if (disarida) e *= sinir / uzak;
        i.oge.style.translate = new Translate(e.x, e.y);
        // Storky'nin dibindeki simge soluklaşıp küçülür, oku örtmez; yanındayken işareti zaten dünyada görünür
        float yakinlik = Mathf.InverseLerp(solmaAraligi.x, solmaAraligi.y, uzak);
        i.oge.style.opacity = Mathf.Lerp(0.25f, 1f, yakinlik);
        i.oge.style.scale = new Scale(Vector2.one * Mathf.Lerp(0.65f, 1f, yakinlik));
        if (i.fark != null) FarkCiz(i.fark, i.yer.y - leylek.y, takipBoyu * 0.5f);
    }

    // İşler: liste değişmedikçe öğeler yeniden kurulmaz
    void IsleriYokla()
    {
        GorevYonetici.HaritaIsaretleri(okunan);
        int imza = okunan.Count;
        foreach (GorevYonetici.HaritaIsareti i in okunan) imza = System.HashCode.Combine(imza, i.yer, i.tur, i.takipte, i.emzik);
        if (imza == isImzasi) return;
        isImzasi = imza;

        foreach (Isaret i in isler) i.oge.RemoveFromHierarchy();
        isler.Clear();
        foreach (GorevYonetici.HaritaIsareti i in okunan)
        {
            VisualElement e = Oge(isaretler);
            e.usageHints = UsageHints.DynamicTransform;
            float boy = i.takipte ? takipBoyu : simgeBoyu;
            if (i.takipte)
            {
                VisualElement halka = Oge(e);
                halka.style.left = halka.style.top = -boy * 0.5f - 5f;
                halka.style.width = halka.style.height = boy + 10f;
                halka.style.backgroundColor = (Color)new Color32(255, 196, 40, 255);
                Yuvarlak(halka, boy + 10f);
            }
            var simge = new GorevSimgesi(i.emzik ? GorevSimgesi.Tur.Emzik : GorevSimgesi.Turu(i.tur), boy);
            simge.style.position = Position.Absolute;
            simge.style.left = simge.style.top = -boy * 0.5f;
            e.Add(simge);
            isler.Add(new Isaret { oge = e, yer = i.yer, tutunur = i.takipte, fark = i.takipte ? FarkOku(e) : null });
        }
        // Takip edilen, hedef, kuzey ve Storky üstte kalır
        foreach (Isaret i in isler) if (i.tutunur) i.oge.BringToFront();
        kuzey.BringToFront();
        hedef.BringToFront();
        storky.BringToFront();
    }

    // Rüzgâr sütunları bölge sahneleriyle gelip gidebilir
    void RuzgarlariYokla()
    {
        if (ruzgarlar.Count > 0 && ruzgarlar.TrueForAll(r => r.izlenen != null)) return;
        foreach (Isaret r in ruzgarlar) r.oge.RemoveFromHierarchy();
        ruzgarlar.Clear();
        foreach (Termik t in Object.FindObjectsByType<Termik>(FindObjectsSortMode.None))
        {
            var e = new RuzgarIsareti(ruzgarBoyu);
            isaretler.Insert(0, e);
            ruzgarlar.Add(new Isaret { oge = e, izlenen = t.transform });
        }
    }
}

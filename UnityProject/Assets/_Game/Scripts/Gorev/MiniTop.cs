using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Big Kick (Windmill Knoll): denizin üstünde kapalı bir sahada beş penaltı. Storky kendi uçuşuyla topa bir kez değer;
// golün kaç sayılacağı değme hızına bağlıdır. Kalede büyütülmüş bir insan vardır, Omar kenardan konuşur.
// Topun zemin, kale ve duvarla teması fiziktir (kale katman 2: Storky içinden geçer); Storky'nin ve kalecinin teması burada hesaplanır.
// Görünmez duvar ve tavan Storky'yi de topu da içeride tutar. Ölçüler merkeze göredir: y = 0 çim, kale +z ucunda.
public class MiniTop : MiniOyun
{
    // Ayarlar: saha
    [Header("Saha")]
    [SerializeField] Vector3 merkezYeri = new Vector3(2350f, 12f, 1480f);
    [SerializeField] float yariEn = 30f, yariBoy = 45f, tavanYuksekligi = 35f;
    [SerializeField] float citYuksekligi = 1.2f, citAraligi = 6f;
    [Tooltip("Duvara ve tavana bu kadar yakınken Storky yanmaz, seker (m).")]
    [SerializeField] float duvarPayi = 3f;

    // Ayarlar: kale (Kale01: 14 × 7 × 3)
    [Header("Kale")]
    [SerializeField] float kaleCizgisi = 32f;
    [SerializeField] float kaleYariEn = 7.22f, kaleYuksekligi = 7.22f, kaleDerinligi = 3f;

    // Ayarlar: atışlar
    [Header("Penaltı")]
    [SerializeField] int atisSayisi = 5;
    [Tooltip("Penaltı noktasının kale çizgisine uzaklığı (m).")]
    [SerializeField] float penaltiMesafesi = 22f;
    [Tooltip("Storky'nin topun ne kadar gerisinde başladığı (m).")]
    [SerializeField] float kosuMesafesi = 20f;
    [Tooltip("Topa değmek için süre (sn).")]
    [SerializeField] float atisSuresi = 12f;
    [SerializeField] float sonucSuresi = 1.6f;
    [Tooltip("Vuruştan sonra topun sonucu en çok bu kadar beklenir (sn).")]
    [SerializeField] float vurusSonrasiSure = 6f;
    [Tooltip("Top bu hızın altına inince durmuş sayılır (m/s).")]
    [SerializeField] float durmaHizi = 1f;

    // Ayarlar: top ve vuruş
    [Header("Top ve vuruş")]
    [SerializeField] float topYaricapi = 1.7f;
    [SerializeField] float topYercekimi = 9f, topSurtunmesi = 0.3f, sekme = 0.65f;
    [Tooltip("Storky'nin merkezi topun merkezine bu kadar yaklaşınca değmiş sayılır (m).")]
    [SerializeField] float vurusUzakligi = 2.7f;
    [SerializeField] float hizCarpani = 1.25f, enSertVurus = 50f;
    [Tooltip("Bunun altındaki hızda top havalanmaz, zayıf yuvarlanır (m/s).")]
    [SerializeField] float zayifHizi = 12f;
    [Tooltip("2 ve 3 gol sayılan en düşük değme hızları (m/s).")]
    [SerializeField] Vector2 golEsikleri = new Vector2(22f, 30f);
    [Tooltip("Topun yanından değince en büyük yana sapma (derece).")]
    [SerializeField] float yanSapma = 40f;
    [Tooltip("Topun altından ya da üstünden değince en büyük dikey sapma (derece).")]
    [SerializeField] float dikSapma = 30f;
    [SerializeField] float temelYukselme = 6f;
    [SerializeField] Vector2 yukselmeSiniri = new Vector2(-5f, 30f);
    [Tooltip("Uçuşun dalış ya da tırmanış açısının topa geçen oranı.")]
    [SerializeField, Range(0f, 1f)] float ucusAcisiPayi = 0.4f;
    [Tooltip("Vuruş kaleye bu açıdan yakınsa (derece) kaleye doğru düzeltilir.")]
    [SerializeField] float yardimAcisi = 12f;
    [SerializeField, Range(0f, 1f)] float yardimOrani = 0.35f;
    [Tooltip("Topa bu kadar yakınken Storky yanmaz (m).")]
    [SerializeField] float korumaUzakligi = 8f;

    // Ayarlar: kaleci
    [Header("Kaleci")]
    [SerializeField] string kaleciKalibi = "Halk012";
    [SerializeField] float kaleciOlcegi = 1.7f;
    [Tooltip("Kalıbın büyütülmeden önceki boyu (m).")]
    [SerializeField] float kaleciBoyu = 1.7f;
    [Tooltip("Kale çizgisinin ne kadar önünde durur (m).")]
    [SerializeField] float kaleciOnu = 1f;
    [SerializeField] float tepkiSuresi = 0.25f, dalisSuresi = 0.35f;
    [Tooltip("Yana atlayışta gövde ortasının gittiği uzaklık (m).")]
    [SerializeField] float dalisYani = 4.2f;
    [Tooltip("Alçak ve yüksek atlayışta gövde ortasının yüksekliği (m).")]
    [SerializeField] float alcakDalis = 1f, yuksekDalis = 4.2f;
    [SerializeField] float alcakYatis = 80f, yuksekYatis = 50f;
    [Tooltip("Gövde çizgisinin çevresinde topa uzanabildiği pay ve başının üstüne uzanan el boyu (m).")]
    [SerializeField] float kolErisimi = 0.6f, elUzantisi = 0.5f;
    [Tooltip("Vuruş anında Storky bu hızdaysa top kalecinin elinden kayar (m/s).")]
    [SerializeField] float kurtarmaHizSiniri = 30f;
    [Tooltip("Vuruştan önce kalecinin sağa sola salınımı (m).")]
    [SerializeField] float kaleciSalinimi = 0.7f;

    // Ayarlar: Omar
    [Header("Omar")]
    [Tooltip("Omar'ın durduğu yer (x, z), merkeze göre.")]
    [SerializeField] Vector2 omarYeri = new Vector2(-13f, 8f);

    // Sabitler
    const float cimPayi = 1.5f, duvarKalinligi = 2f;
    static readonly int idRenk = Shader.PropertyToID("_Renk");
    static readonly Color cim = new Color(0.27f, 0.55f, 0.17f), acikCim = new Color(0.34f, 0.64f, 0.21f), golgeRengi = new Color(0.07f, 0.20f, 0.06f);
    static readonly Color cizgiRengi = new Color(0.95f, 0.95f, 0.90f), kenarRengi = new Color(0.90f, 0.25f, 0.18f), toprak = new Color(0.45f, 0.31f, 0.20f);
    static readonly string[] hedefAnahtarlari = { "mini.3.hedef", "mini.3.hiz1", "mini.3.hiz2", "mini.3.hiz3" };

    enum Sonuc { Gol, Kurtaris, Iska }

    // Parçalar
    readonly List<Mesh> meshler = new List<Mesh>();
    PhysicsMaterial topFizigi;
    Rigidbody rb;
    Transform top, topGorseli, topGolgesi, storkyGolgesi, kaleci;
    Koylu kaleciKisi;
    LeylekNpc omar;
    LeylekStamina stamina;
    MaterialPropertyBlock boya;
    Vector3 gorselOlcegi;

    // Durum: oyun ve atış
    Vector3 merkez, donusYeri, oncekiStorky;
    float donusYonu, atisKalan, sonucBekleme, vurusGecen, vurusHizi, vurusNabzi;
    int atis, gosterilenHiz, golSozu, kurtarisSozu, iskaSozu;
    bool kuruldu, oynaniyor, vuruldu, kaleciDegdi, eskiSinirsiz;

    // Durum: kaleci
    Vector3 kaleciOrta, dalisCikisi, dalisHedefi;
    float kaleciYatis, dalisHedefYatisi, dalisBasi;

    // Kurulum
    public override void Kur()
    {
        donusYeri = leylek.transform.position;
        donusYonu = leylek.Yaw;
        stamina = leylek.GetComponent<LeylekStamina>();
        eskiSinirsiz = stamina.sinirsiz;
        kuruldu = true;
        boya = new MaterialPropertyBlock();

        merkez = merkezYeri;
        for (int i = 0; i < 10 && !AlanBos(merkez); i++) merkez.z += 40f;

        SahaKur();
        CizgileriCiz();
        CitKur();
        DuvarKur();
        KaleKur();
        TopKur();
        KaleciKur();
        OmarKur();
        topGolgesi = GolgeKur("TopGolgesi");
        storkyGolgesi = GolgeKur("StorkyGolgesi");
        Physics.SyncTransforms();

        stamina.sinirsiz = true;
        leylek.Yandi += Yandim;
        atis = 0;
        YeniAtis();
        giris.yalnizBakis = true;       // geri sayımda yerinde bekler
        GolgeleriGuncelle();
        ekran.PuanVer("mini.3.sayac", Puan.ToString());
    }

    public override void Basla()
    {
        oynaniyor = true;
        giris.yalnizBakis = false;
        oncekiStorky = leylek.Merkez;
        OmarSoyle("mini.3.omar.basla");
    }

    public override void Topla()
    {
        if (!kuruldu) return;
        kuruldu = oynaniyor = false;
        if (leylek != null)
        {
            leylek.Yandi -= Yandim;
            leylek.yanmaz = false;
        }
        if (giris != null) giris.yalnizBakis = false;
        if (stamina != null) stamina.sinirsiz = eskiSinirsiz;
        if (ekran != null)
        {
            ekran.HedefVer(null, null);
            ekran.IpucuVer(null);
            ekran.PuanVer(null, null);
            ekran.SureVer(null);
        }
        // yarıda bırakıldıysa saha kaybolur: Storky geldiği yere döner
        if (leylek != null && gameObject.scene.isLoaded && !SahaDisinda(leylek.transform.position - merkez))
        {
            leylek.Yerlestir(donusYeri, donusYonu);
            if (kamera != null) kamera.IsinlanmayaUy(donusYonu);
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        foreach (Mesh m in meshler) if (m != null) Destroy(m);
        meshler.Clear();
        if (topFizigi != null) Destroy(topFizigi);
    }

    bool AlanBos(Vector3 m)
    {
        for (float x = -yariEn - 8f; x <= yariEn + 8f; x += 9.5f)
            for (float z = -yariBoy - 8f; z <= yariBoy + 8f; z += 10.6f)
                if (Zemin(m.x + x, m.z + z).y > m.y - 6f) return false;
        return true;
    }

    bool SahaDisinda(Vector3 p) => Mathf.Abs(p.x) > yariEn + 1f || Mathf.Abs(p.z) > yariBoy + 1f || p.y > tavanYuksekligi + 2f || p.y < -3f;

    // Saha: düz çim, altı yüzen ada gibi
    void SahaKur()
    {
        var kose = new List<Vector3>();
        var ucgen = new List<int>();
        float x = yariEn + cimPayi, z = yariBoy + cimPayi;
        Serit(kose, ucgen, -x, x, -z, z, 0f);
        Parca("Cim", kose, ucgen, cim);

        kose.Clear();
        ucgen.Clear();
        Vector3[] kenar = { new Vector3(-x, 0f, -z), new Vector3(x, 0f, -z), new Vector3(x, 0f, z), new Vector3(-x, 0f, z) };
        Vector3 etek = Vector3.down * 1.5f, dip = Vector3.down * 12f;
        for (int i = 0; i < kenar.Length; i++)
        {
            Vector3 a = kenar[i], b = kenar[(i + 1) % kenar.Length], disari = a + b;
            Yuz(kose, ucgen, a, b, b + etek, a + etek, disari);
            Ucgen(kose, ucgen, a + etek, b + etek, dip, disari + Vector3.down * 40f);
        }
        Parca("AltGovde", kose, ucgen, toprak);
    }

    void CizgileriCiz()
    {
        const float y = 0.06f, kalinlik = 0.4f, seritEni = 8f;
        var kose = new List<Vector3>();
        var ucgen = new List<int>();
        float hx = yariEn - cimPayi, hz = yariBoy - cimPayi;

        // biçilmiş çim şeritleri
        for (float z = -hz; z < hz; z += seritEni * 2f)
            Serit(kose, ucgen, -hx, hx, z, Mathf.Min(z + seritEni, hz), 0.03f);
        Parca("CimSeritleri", kose, ucgen, acikCim);

        kose.Clear();
        ucgen.Clear();
        Cerceve(kose, ucgen, hx, -hz, hz, kalinlik, y);
        Serit(kose, ucgen, -hx, hx, kaleCizgisi - kalinlik * 0.5f, kaleCizgisi + kalinlik * 0.5f, y);   // kale çizgisi
        Cerceve(kose, ucgen, 13f, kaleCizgisi - penaltiMesafesi - 5f, kaleCizgisi, kalinlik, y);         // ceza alanı
        Cerceve(kose, ucgen, 9f, kaleCizgisi - 6f, kaleCizgisi, kalinlik, y);                            // kale alanı

        // penaltı noktasının çevresi
        const int n = 32;
        const float daire = 2.4f;
        var nokta = new Vector3(0f, y, kaleCizgisi - penaltiMesafesi);
        for (int i = 0; i < n; i++)
        {
            Vector3 a = Quaternion.Euler(0f, i * 360f / n, 0f) * Vector3.forward, b = Quaternion.Euler(0f, (i + 1) * 360f / n, 0f) * Vector3.forward;
            Yuz(kose, ucgen, nokta + a * daire, nokta + a * (daire + kalinlik), nokta + b * (daire + kalinlik), nokta + b * daire, Vector3.up);
        }
        Parca("Cizgiler", kose, ucgen, cizgiRengi);
    }

    static void Cerceve(List<Vector3> kose, List<int> ucgen, float x, float z0, float z1, float kalinlik, float y)
    {
        Serit(kose, ucgen, -x, x, z0, z0 + kalinlik, y);
        Serit(kose, ucgen, -x, x, z1 - kalinlik, z1, y);
        Serit(kose, ucgen, -x, -x + kalinlik, z0, z1, y);
        Serit(kose, ucgen, x - kalinlik, x, z0, z1, y);
    }

    // Sınır: görünmez duvarın yerini gösteren alçak çit ve bayraklar
    void CitKur()
    {
        var direkler = new List<Vector3>();
        var direkUcgen = new List<int>();
        var tirabzan = new List<Vector3>();
        var tirabzanUcgen = new List<int>();
        var direk = new Vector3(0.3f, citYuksekligi, 0.3f);
        float aralik = Mathf.Max(1f, citAraligi);

        for (int s = -1; s <= 1; s += 2)
        {
            for (float x = -yariEn; x <= yariEn + 0.1f; x += aralik) KutuEkle(direkler, direkUcgen, new Vector3(x, citYuksekligi * 0.5f, s * yariBoy), direk);
            for (float z = -yariBoy; z <= yariBoy + 0.1f; z += aralik) KutuEkle(direkler, direkUcgen, new Vector3(s * yariEn, citYuksekligi * 0.5f, z), direk);
            for (int kat = 1; kat <= 2; kat++)
            {
                float y = citYuksekligi * (kat * 0.45f);
                KutuEkle(tirabzan, tirabzanUcgen, new Vector3(0f, y, s * yariBoy), new Vector3(yariEn * 2f, 0.12f, 0.12f));
                KutuEkle(tirabzan, tirabzanUcgen, new Vector3(s * yariEn, y, 0f), new Vector3(0.12f, 0.12f, yariBoy * 2f));
            }
        }
        Parca("CitDirekleri", direkler, direkUcgen, kenarRengi);
        Parca("CitTirabzani", tirabzan, tirabzanUcgen, cizgiRengi);

        for (int sx = -1; sx <= 1; sx += 2)
            for (int sz = -1; sz <= 1; sz++)
                MiniDart.CarpismaKapat(koy("BayrakDirek01", merkez + new Vector3(sx * (yariEn + 0.8f), 0f, sz * (yariBoy + 0.8f)), 0f));
    }

    // Zemin, görünmez duvarlar ve tavan: Storky de top da çarpar
    void DuvarKur()
    {
        var g = new GameObject("SahaCarpismasi");
        g.transform.SetParent(transform, false);
        g.transform.SetPositionAndRotation(merkez, Quaternion.identity);
        float d = duvarKalinligi, en = (yariEn + d) * 2f, boy = (yariBoy + d) * 2f, h = tavanYuksekligi;
        Kutu(g, new Vector3(0f, -d * 0.5f, 0f), new Vector3(en, d, boy));
        Kutu(g, new Vector3(0f, h + d * 0.5f, 0f), new Vector3(en, d, boy));
        for (int s = -1; s <= 1; s += 2)
        {
            Kutu(g, new Vector3(s * (yariEn + d * 0.5f), h * 0.5f, 0f), new Vector3(d, h, boy));
            Kutu(g, new Vector3(0f, h * 0.5f, s * (yariBoy + d * 0.5f)), new Vector3(en, h, d));
        }
    }

    // Kale: model görünür; direk, üst direk ve file çarpışması yalnızca top içindir
    void KaleKur()
    {
        MiniDart.CarpismaKapat(koy("Kale01", merkez + new Vector3(0f, 0f, kaleCizgisi), 180f));

        var g = new GameObject("KaleCarpismasi") { layer = 2 };
        g.transform.SetParent(transform, false);
        g.transform.SetPositionAndRotation(merkez, Quaternion.identity);
        float h = kaleYuksekligi, w = kaleYariEn, z = kaleCizgisi, d = kaleDerinligi;
        Direk(g, new Vector3(-w, h * 0.5f, z), h + 0.5f, 1);
        Direk(g, new Vector3(w, h * 0.5f, z), h + 0.5f, 1);
        Direk(g, new Vector3(0f, h, z), w * 2f + 0.5f, 0);
        Kutu(g, new Vector3(0f, h * 0.5f, z + d + 0.1f), new Vector3(w * 2f + 0.3f, h + 0.2f, 0.3f));
        Kutu(g, new Vector3(-w - 0.15f, h * 0.5f, z + d * 0.5f), new Vector3(0.3f, h, d));
        Kutu(g, new Vector3(w + 0.15f, h * 0.5f, z + d * 0.5f), new Vector3(0.3f, h, d));
        Kutu(g, new Vector3(0f, h + 0.15f, z + d * 0.5f + 0.1f), new Vector3(w * 2f + 0.3f, 0.3f, d - 0.2f));
    }

    static void Direk(GameObject g, Vector3 orta, float boy, int eksen)
    {
        var c = g.AddComponent<CapsuleCollider>();
        c.center = orta;
        c.radius = 0.25f;
        c.height = boy;
        c.direction = eksen;
    }

    static void Kutu(GameObject g, Vector3 orta, Vector3 boyut)
    {
        var c = g.AddComponent<BoxCollider>();
        c.center = orta;
        c.size = boyut;
    }

    void TopKur()
    {
        var g = new GameObject("TopGovdesi") { layer = 2 };
        g.transform.SetParent(transform, false);
        g.transform.SetPositionAndRotation(PenaltiNoktasi(), Quaternion.identity);
        top = g.transform;

        topFizigi = new PhysicsMaterial("DevTop") { bounciness = sekme, dynamicFriction = 0.4f, staticFriction = 0.4f, bounceCombine = PhysicsMaterialCombine.Maximum };
        var c = g.AddComponent<SphereCollider>();
        c.radius = topYaricapi;
        c.sharedMaterial = topFizigi;

        rb = g.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.useGravity = false;
        rb.linearDamping = 0.1f;
        rb.angularDamping = 0.5f;
        rb.maxAngularVelocity = 30f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        GameObject gorsel = koy("DevTop01", top.position, 0f);
        MiniDart.CarpismaKapat(gorsel);
        topGorseli = gorsel.transform;
        topGorseli.SetParent(top, true);
        topGorseli.localPosition = Vector3.zero;
        gorselOlcegi = topGorseli.localScale;
    }

    Vector3 PenaltiNoktasi() => merkez + new Vector3(0f, topYaricapi, kaleCizgisi - penaltiMesafesi);

    // Kaleci: büyütülmüş insan; atlayışı kodla canlandırılır, Storky'ye katı değildir
    void KaleciKur()
    {
        GameObject g = koy(kaleciKalibi, merkez + new Vector3(0f, 0f, kaleCizgisi - kaleciOnu), 180f);
        MiniDart.CarpismaKapat(g);
        kaleci = g.transform;
        kaleci.localScale *= kaleciOlcegi;
        kaleciKisi = g.GetComponent<Koylu>();
        if (kaleciKisi == null) return;
        kaleciKisi.gorunmeMesafesi = 900f;
        kaleciKisi.sohbetEsi = null;
        kaleciKisi.selamVerir = false;
        kaleciKisi.araHareketler = new string[0];
        kaleciKisi.DurusVer("Bekleme");
        kaleciKisi.UcanYap();
    }

    void OmarKur()
    {
        var yer = new Vector3(omarYeri.x, 0f, omarYeri.y);
        Vector3 bak = PenaltiNoktasi() - merkez - yer;
        GameObject g = koy("Omar01", merkez + yer, Mathf.Atan2(bak.x, bak.z) * Mathf.Rad2Deg);
        MiniDart.CarpismaKapat(g);
        omar = g.GetComponent<LeylekNpc>();
        if (omar == null) return;
        omar.gorunmeMesafesi = 900f;
        omar.sohbetEsi = null;
    }

    // Çim düz renk olduğundan topun ve Storky'nin yüksekliği gölgeden okunur
    Transform GolgeKur(string ad)
    {
        const int n = 24;
        var kose = new List<Vector3>();
        var ucgen = new List<int>();
        for (int i = 0; i < n; i++)
            Ucgen(kose, ucgen, Vector3.zero, Quaternion.Euler(0f, i * 360f / n, 0f) * Vector3.forward, Quaternion.Euler(0f, (i + 1) * 360f / n, 0f) * Vector3.forward, Vector3.up);
        return Parca(ad, kose, ucgen, golgeRengi).transform;
    }

    // Mesh yardımcıları
    static void Ucgen(List<Vector3> kose, List<int> ucgen, Vector3 a, Vector3 b, Vector3 c, Vector3 yuz)
    {
        if (Vector3.Dot(Vector3.Cross(b - a, c - a), yuz) < 0f) (b, c) = (c, b);
        int n = kose.Count;
        kose.Add(a);
        kose.Add(b);
        kose.Add(c);
        ucgen.Add(n);
        ucgen.Add(n + 1);
        ucgen.Add(n + 2);
    }

    static void Yuz(List<Vector3> kose, List<int> ucgen, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 yon)
    {
        Ucgen(kose, ucgen, a, b, c, yon);
        Ucgen(kose, ucgen, a, c, d, yon);
    }

    static void Serit(List<Vector3> kose, List<int> ucgen, float x0, float x1, float z0, float z1, float y) =>
        Yuz(kose, ucgen, new Vector3(x0, y, z0), new Vector3(x1, y, z0), new Vector3(x1, y, z1), new Vector3(x0, y, z1), Vector3.up);

    static void KutuEkle(List<Vector3> kose, List<int> ucgen, Vector3 orta, Vector3 boyut)
    {
        Vector3 yari = boyut * 0.5f;
        for (int eksen = 0; eksen < 3; eksen++)
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 n = Vector3.zero, a = Vector3.zero, b = Vector3.zero;
                int u = (eksen + 1) % 3, v = (eksen + 2) % 3;
                n[eksen] = s;
                a[u] = yari[u];
                b[v] = yari[v];
                Vector3 c = orta + n * yari[eksen];
                Yuz(kose, ucgen, c - a - b, c + a - b, c + a + b, c - a + b, n);
            }
    }

    GameObject Parca(string ad, List<Vector3> kose, List<int> ucgen, Color renk)
    {
        var m = new Mesh { name = ad };
        m.SetVertices(kose);
        m.SetTriangles(ucgen, 0);
        m.RecalculateBounds();
        meshler.Add(m);

        var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
        g.transform.SetParent(transform, false);
        g.transform.SetPositionAndRotation(merkez, Quaternion.identity);
        g.GetComponent<MeshFilter>().sharedMesh = m;
        var r = g.GetComponent<MeshRenderer>();
        r.sharedMaterial = halkaMalzemesi;
        r.shadowCastingMode = ShadowCastingMode.Off;
        boya.SetColor(idRenk, renk);
        r.SetPropertyBlock(boya);
        return g;
    }

    // Atış: top noktaya, kaleci ortaya, Storky koşu yerine
    void YeniAtis()
    {
        atis++;
        vuruldu = kaleciDegdi = false;
        sonucBekleme = 0f;
        atisKalan = atisSuresi;

        Vector3 nokta = PenaltiNoktasi();
        rb.linearVelocity = rb.angularVelocity = Vector3.zero;
        rb.position = nokta;
        top.SetPositionAndRotation(nokta, Quaternion.identity);

        kaleciOrta = new Vector3(0f, KaleciYariBoy, kaleCizgisi - kaleciOnu);
        kaleciYatis = 0f;
        KaleciYerlestir();

        leylek.Yerlestir(merkez + new Vector3(0f, 0f, kaleCizgisi - penaltiMesafesi - kosuMesafesi), 0f);
        kamera.SahnedenCik(true);
        kamera.IsinlanmayaUy(0f);
        giris.ZiplamaTuket();           // önceki atıştan kalan basış hemen zıplatmasın
        oncekiStorky = leylek.Merkez;

        HedefYaz(0);
        ekran.SureVer(atisKalan);
    }

    void HedefYaz(int hizKademesi)
    {
        gosterilenHiz = hizKademesi;
        ekran.HedefVer(hedefAnahtarlari[hizKademesi], rb.position + Vector3.up * (topYaricapi + 1f), atis, atisSayisi);
    }

    // Akış (LeylekHareket'ten sonra, kameradan önce)
    void LateUpdate()
    {
        if (!kuruldu) return;
        float dt = Time.deltaTime;
        if (dt > 0f)
        {
            KaleciGuncelle();
            if (oynaniyor) Oyna(dt);
            YanmazAyarla();
            oncekiStorky = leylek.Merkez;
            vurusNabzi = Mathf.MoveTowards(vurusNabzi, 0f, 5f * dt);
            topGorseli.localScale = gorselOlcegi * (1f + 0.14f * vurusNabzi);
            GolgeleriGuncelle();
        }
        // uçuş ipuçları (GorevYonetici) oyun sırasında görünmesin
        ekran.IpucuVer(!Bitti && atis == 1 && !vuruldu ? "mini.3.ipucu" : null);
    }

    void Oyna(float dt)
    {
        if (sonucBekleme > 0f)
        {
            sonucBekleme -= dt;
            if (sonucBekleme > 0f) return;
            if (atis < atisSayisi) YeniAtis();
            else Bit();
            return;
        }
        if (SahaDisinda(leylek.transform.position - merkez)) { Sonuclandir(Sonuc.Iska); return; }

        if (!vuruldu)
        {
            atisKalan -= dt;
            ekran.SureVer(Mathf.Max(0f, atisKalan), atisKalan <= 4f);
            if (atisKalan <= 0f) { Sonuclandir(Sonuc.Iska); return; }
            VurusDenetle();
            if (!vuruldu) HizGoster();
            return;
        }

        vurusGecen += dt;
        Vector3 p = rb.position - merkez;
        bool disarida = p.y < -3f || p.z > kaleCizgisi + kaleDerinligi + 1f
            || p.z > kaleCizgisi + topYaricapi && (Mathf.Abs(p.x) >= kaleYariEn || p.y >= kaleYuksekligi);
        bool durdu = vurusGecen > 0.6f && rb.linearVelocity.sqrMagnitude < durmaHizi * durmaHizi;
        if (disarida || durdu || vurusGecen >= vurusSonrasiSure) Sonuclandir(kaleciDegdi ? Sonuc.Kurtaris : Sonuc.Iska);
    }

    void Bit()
    {
        oynaniyor = false;
        Bitti = true;
        ekran.HedefVer(null, null);
        ekran.SureVer(null);
    }

    // Duvar, tavan ve top yakınında ya da top vurulduktan sonra çarpınca seker; onun dışında kapaklanabilir
    void YanmazAyarla()
    {
        Vector3 p = leylek.Merkez - merkez;
        bool duvarda = Mathf.Abs(p.x) > yariEn - duvarPayi || Mathf.Abs(p.z) > yariBoy - duvarPayi || p.y > tavanYuksekligi - duvarPayi;
        bool topta = (leylek.Merkez - rb.position).sqrMagnitude < korumaUzakligi * korumaUzakligi;
        leylek.yanmaz = duvarda || topta || vuruldu || sonucBekleme > 0f || Bitti;
    }

    void Yandim()
    {
        if (oynaniyor && !vuruldu) Sonuclandir(Sonuc.Iska);
    }

    // Vuruştan önce: topa doğru uçarken o anki hız kaç gol eder
    void HizGoster()
    {
        int kademe = 0;
        LeylekHareket.Durum d = leylek.AnlikDurum;
        if (d == LeylekHareket.Durum.Ucus || d == LeylekHareket.Durum.Kalkis)
        {
            Vector3 topa = rb.position - leylek.Merkez;
            topa.y = 0f;
            if (Vector3.Dot(Quaternion.Euler(0f, leylek.Yaw, 0f) * Vector3.forward, topa) > 0f) kademe = GolDegeri(Mathf.Abs(leylek.Hiz));
        }
        if (kademe != gosterilenHiz) HedefYaz(kademe);
    }

    int GolDegeri(float hiz) => hiz >= golEsikleri.y ? 3 : hiz >= golEsikleri.x ? 2 : 1;

    // Vuruş: Storky'nin bu karede aldığı yol topa değdi mi
    void VurusDenetle()
    {
        if (leylek.AnlikDurum == LeylekHareket.Durum.Kapaklanma) return;
        Vector3 simdi = leylek.Merkez, yol = simdi - oncekiStorky, topYeri = rb.position;
        float yolKare = yol.sqrMagnitude;
        if (yolKare < 1e-6f || yolKare > 25f) return;        // duruyor ya da ışınlandı
        if (Vector3.Dot(yol, topYeri - oncekiStorky) <= 0f) return;     // uzaklaşıyor
        float t = Mathf.Clamp01(Vector3.Dot(topYeri - oncekiStorky, yol) / yolKare);
        if ((topYeri - (oncekiStorky + yol * t)).sqrMagnitude > vurusUzakligi * vurusUzakligi) return;

        float hiz = Mathf.Abs(leylek.Hiz);
        if (hiz < 1f) return;
        Vector3 yon = yol.normalized;
        // uçuş çizgisinin topun merkezine göre kaçığı: kare hızından bağımsız
        Vur(yon, Vector3.ProjectOnPlane(topYeri - simdi, yon), hiz);
    }

    // Topun yönü: uçuş yönü ve topun neresinden değildiği; kaleye yakınsa hafif yardım
    void Vur(Vector3 ucusYonu, Vector3 kacik, float hiz)
    {
        Vector3 duz = new Vector3(ucusYonu.x, 0f, ucusYonu.z);
        duz = duz.sqrMagnitude > 1e-4f ? duz.normalized : Quaternion.Euler(0f, leylek.Yaw, 0f) * Vector3.forward;
        var sag = new Vector3(duz.z, 0f, -duz.x);
        float yan = Mathf.Clamp(Vector3.Dot(kacik, sag) / vurusUzakligi, -1f, 1f);
        float alt = Mathf.Clamp(kacik.y / vurusUzakligi, -1f, 1f);

        Vector3 p = rb.position - merkez;
        float aci = Mathf.Atan2(duz.x, duz.z) * Mathf.Rad2Deg + yan * yanSapma;
        float fark = Mathf.DeltaAngle(aci, Mathf.Atan2(-p.x, kaleCizgisi - p.z) * Mathf.Rad2Deg);
        if (Mathf.Abs(fark) <= yardimAcisi) aci += fark * yardimOrani;

        float yukselme = 0f;
        if (hiz >= zayifHizi)
        {
            float ucusAcisi = Mathf.Asin(Mathf.Clamp(ucusYonu.y, -1f, 1f)) * Mathf.Rad2Deg;
            yukselme = Mathf.Clamp(temelYukselme + alt * dikSapma + ucusAcisi * ucusAcisiPayi, yukselmeSiniri.x, yukselmeSiniri.y);
        }

        float guc = Mathf.Min(hiz * hizCarpani, enSertVurus);
        rb.linearVelocity = Quaternion.Euler(-yukselme, aci, 0f) * Vector3.forward * guc;
        rb.angularVelocity = Vector3.Cross(Vector3.up, Quaternion.Euler(0f, aci, 0f) * Vector3.forward) * (guc / topYaricapi);

        vuruldu = true;
        vurusHizi = hiz;
        vurusGecen = 0f;
        vurusNabzi = Mathf.InverseLerp(4f, 30f, guc);
        KaleciAtla();
        ekran.HedefVer(hedefAnahtarlari[0], null, atis, atisSayisi);
        ekran.SureVer(null);
    }

    void Sonuclandir(Sonuc sonuc)
    {
        if (!oynaniyor || sonucBekleme > 0f) return;
        sonucBekleme = sonucSuresi;
        ekran.SureVer(null);

        if (sonuc == Sonuc.Gol)
        {
            int gol = GolDegeri(vurusHizi);
            Puan += gol;
            ekran.PuanVer("mini.3.sayac", Puan.ToString());
            ekran.Buyuk(string.Format(Metinler.Al("mini.3.gol"), gol), sonucSuresi);
            if (omar != null) omar.Oynat("Sevinc");
            if (kaleciKisi != null) kaleciKisi.Oynat("EtrafaBakma");
            OmarSoyle(gol == 3 ? "mini.3.omar.gol3" : golSozu++ % 2 == 0 ? "mini.3.omar.gol1" : "mini.3.omar.gol2");
        }
        else if (sonuc == Sonuc.Kurtaris)
        {
            ekran.Buyuk(Metinler.Al("mini.3.kurtaris"), sonucSuresi);
            if (omar != null) omar.Oynat("GagaTakirdatma");
            if (kaleciKisi != null) kaleciKisi.Oynat("Selam");
            OmarSoyle(kurtarisSozu++ % 2 == 0 ? "mini.3.omar.kurtaris1" : "mini.3.omar.kurtaris2");
        }
        else
        {
            ekran.Buyuk(Metinler.Al("mini.3.iska"), sonucSuresi);
            if (omar != null) omar.Oynat("Donakalma");
            OmarSoyle(iskaSozu++ % 2 == 0 ? "mini.3.omar.iska1" : "mini.3.omar.iska2");
        }
    }

    void OmarSoyle(string anahtar) => ekran.Altyazi("kisi.omar", anahtar, 3f);

    // Kaleci: vuruşta rastgele bir yana (sol, orta, sağ) alçak ya da yüksek atlar
    float KaleciYariBoy => kaleciBoyu * kaleciOlcegi * 0.5f;

    void KaleciAtla()
    {
        int yon = Random.Range(-1, 2);
        bool yuksek = Random.value < 0.5f;
        // ortada: alçakta çömelir, yüksekte zıplar
        float y = yuksek ? yuksekDalis : yon == 0 ? KaleciYariBoy - 0.4f : alcakDalis;
        dalisCikisi = kaleciOrta;
        dalisHedefi = new Vector3(yon * dalisYani, y, kaleciOrta.z);
        dalisHedefYatisi = yon * (yuksek ? yuksekYatis : alcakYatis);
        dalisBasi = Time.time + tepkiSuresi;
    }

    void KaleciGuncelle()
    {
        if (vuruldu)
        {
            float k = Mathf.Clamp01((Time.time - dalisBasi) / Mathf.Max(0.01f, dalisSuresi));
            k *= 2f - k;
            kaleciOrta = Vector3.Lerp(dalisCikisi, dalisHedefi, k);
            kaleciYatis = dalisHedefYatisi * k;
        }
        else if (oynaniyor && sonucBekleme <= 0f)
            kaleciOrta = new Vector3(Mathf.Sin(Time.time * 1.7f) * kaleciSalinimi, KaleciYariBoy + Mathf.Abs(Mathf.Sin(Time.time * 5f)) * 0.12f, kaleCizgisi - kaleciOnu);
        KaleciYerlestir();
    }

    // Kalıbın kökü ayaklarındadır; gövde ortası çevresinde yana yatırılır (+: +x yanına)
    void KaleciYerlestir()
    {
        Quaternion egim = Quaternion.AngleAxis(-kaleciYatis, Vector3.forward);
        kaleci.SetPositionAndRotation(merkez + kaleciOrta - egim * Vector3.up * KaleciYariBoy, egim * Quaternion.Euler(0f, 180f, 0f));
    }

    // Ayaktan ele uzanan çizgiye yeterince yaklaşan top: yavaşsa kurtarılır, çok hızlıysa elinden kayar
    void KaleciTemasi(Vector3 p)
    {
        Vector3 eksen = Quaternion.AngleAxis(-kaleciYatis, Vector3.forward) * Vector3.up;
        Vector3 a = kaleciOrta - eksen * KaleciYariBoy, ab = eksen * (KaleciYariBoy * 2f + elUzantisi);
        float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / ab.sqrMagnitude), erisim = topYaricapi + kolErisimi;
        if ((p - a - ab * t).sqrMagnitude > erisim * erisim) return;

        kaleciDegdi = true;
        Vector3 v = rb.linearVelocity;
        if (vurusHizi >= kurtarmaHizSiniri)
        {
            rb.linearVelocity = v * 0.85f;
            return;
        }
        float yana = p.x >= kaleciOrta.x ? 4f : -4f;
        rb.linearVelocity = new Vector3(v.x * 0.3f + yana, Mathf.Abs(v.y) * 0.3f + 3f, -Mathf.Max(4f, Mathf.Abs(v.z) * 0.3f));
        Sonuclandir(Sonuc.Kurtaris);
    }

    // Top fiziği: yer çekimi, yuvarlanma sürtünmesi, gol ve kaleci
    void FixedUpdate()
    {
        if (!kuruldu || rb == null) return;
        Vector3 p = rb.position - merkez, v = rb.linearVelocity;
        rb.AddForce(Vector3.down * topYercekimi, ForceMode.Acceleration);
        if (p.y < topYaricapi + 0.2f) rb.AddForce(new Vector3(-v.x, 0f, -v.z) * topSurtunmesi, ForceMode.Acceleration);
        if (!oynaniyor || !vuruldu || sonucBekleme > 0f) return;

        if (p.z > kaleCizgisi + 0.2f && p.z < kaleCizgisi + kaleDerinligi + 0.5f && Mathf.Abs(p.x) < kaleYariEn && p.y < kaleYuksekligi) Sonuclandir(Sonuc.Gol);
        else if (!kaleciDegdi) KaleciTemasi(p);
    }

    // Gölgeler
    void GolgeleriGuncelle()
    {
        Golge(topGolgesi, top.position, topYaricapi);
        Golge(storkyGolgesi, leylek.Merkez, 0.7f);
    }

    static void Golge(Transform golge, Vector3 yer, float r)
    {
        // ~(1 << 2): top ve kale gölge almaz
        if (!Physics.Raycast(yer, Vector3.down, out RaycastHit h, 40f, ~(1 << 2), QueryTriggerInteraction.Ignore))
        {
            golge.localScale = Vector3.zero;
            return;
        }
        golge.SetPositionAndRotation(h.point + h.normal * 0.1f, Quaternion.FromToRotation(Vector3.up, h.normal));
        golge.localScale = Vector3.one * (r * Mathf.Lerp(1f, 0.55f, h.distance / 20f));
    }
}

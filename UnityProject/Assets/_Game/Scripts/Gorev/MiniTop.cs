using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Big Kick (Windmill Knoll): denizin üstünde kenarları kıvrık bir saha, dev plaj topu ve kalede Omar. Storky gövdesiyle vurur.
// Topun zemin, kale ve duvarla teması fiziktir (katman 2: Storky'nin taraması ve kamera onu görmez); Storky'nin ve Omar'ın vuruşu burada hesaplanır.
// Arena ölçüleri merkeze göredir: y = 0 çim, kale +z ucunda.
public class MiniTop : MiniOyun, LeylekHareket.ISurucu
{
    // Saha
    [Header("Saha")]
    [SerializeField] Vector3 merkezYeri = new Vector3(2350f, 12f, 1480f);
    [SerializeField] float yariEn = 30f;
    [SerializeField] float yariBoy = 45f;
    [Tooltip("Kenarda kıvrılan bölümün genişliği ve yüksekliği (m).")]
    [SerializeField] float egimGenisligi = 9f;
    [SerializeField] float egimYuksekligi = 8f;
    [Tooltip("Düz bölümün köşe yarıçapı (m).")]
    [SerializeField] float koseYaricapi = 6f;

    // Kale (Kale01: 14 × 7 × 3)
    [Header("Kale")]
    [SerializeField] float kaleCizgisi = 32f;
    [SerializeField] float kaleYariEn = 7.22f;
    [SerializeField] float kaleYuksekligi = 7.22f;
    [SerializeField] float kaleDerinligi = 3f;

    // Top ve vuruş
    [Header("Top ve vuruş")]
    [SerializeField] float topYaricapi = 1.7f;
    [SerializeField] float topYercekimi = 6.5f;
    [SerializeField] float topSurtunmesi = 0.3f;
    [SerializeField] float sekme = 0.65f;
    [SerializeField] float vurusUzakligi = 3.4f;
    [SerializeField] float vurusBekleme = 0.35f;
    [SerializeField] float vurusCarpani = 1.2f;
    [SerializeField] float enSertVurus = 36f;
    [SerializeField, Range(0f, 1f)] float kaleYardimi = 0.22f;
    [SerializeField] float sikismaSuresi = 6f;

    // Omar
    [Header("Omar")]
    [SerializeField] float omarHizi = 4.5f;
    [SerializeField] float omarHizArtisi = 1f;
    [SerializeField] float omarEnCokHiz = 9f;
    [Tooltip("Omar kaç golde bir hızlanır.")]
    [SerializeField] int hizlanmaGolu = 2;
    [Tooltip("Topu izlemekteki gecikme (sn).")]
    [SerializeField] float omarGecikmesi = 0.35f;
    [SerializeField] float omarErisimi = 1f;
    [SerializeField] float omarEnYuksek = 0.8f;

    // Oyun
    [Header("Oyun")]
    [SerializeField] float sure = 90f;
    [SerializeField] float baslamaHizi = 13f;
    [Tooltip("Sahadan bu kadar uzaklaşan Storky ortaya döndürülür (m).")]
    [SerializeField] float donusUzakligi = 60f;

    // Sabitler
    const float omarOnu = 1f, golBeklemesi = 1.8f, ipucuSuresi = 10f;
    static readonly int idRenk = Shader.PropertyToID("_Renk");
    static readonly Color cim = new Color(0.27f, 0.55f, 0.17f), acikCim = new Color(0.34f, 0.64f, 0.21f), koyuCim = new Color(0.20f, 0.45f, 0.15f);
    static readonly Color cizgiRengi = new Color(0.95f, 0.95f, 0.90f), kenarRengi = new Color(0.90f, 0.25f, 0.18f), toprak = new Color(0.45f, 0.31f, 0.20f);
    static readonly Color golgeRengi = new Color(0.07f, 0.20f, 0.06f);

    // Parçalar
    readonly List<Mesh> meshler = new List<Mesh>();
    PhysicsMaterial topFizigi;
    Rigidbody rb;
    Transform top, topGorseli, topGolgesi, storkyGolgesi, omarYeri;
    LeylekNpc omar;
    LeylekStamina stamina;
    MaterialPropertyBlock boya;
    Vector3 gorselOlcegi;

    // Durum
    Vector3 merkez, baslangic, donusYeri, oncekiStorky;
    float donusYonu, kalan, oynananSure, sonVurus = -10f, sonDokunus, sonKurtaris = -10f, golBekleme, vurusNabzi;
    float omarX, omarY, izlenenX, izlenenY;
    int golSozu, kurtarisSozu;
    bool kuruldu, oynaniyor, donuyor, eskiSinirsiz;
    string puanYazisi = "0";

    // Kurulum
    public override void Kur()
    {
        donusYeri = leylek.transform.position;
        donusYonu = leylek.Yaw;
        boya = new MaterialPropertyBlock();
        kalan = sure;

        merkez = merkezYeri;
        for (int i = 0; i < 10 && !AlanBos(merkez); i++) merkez.z += 40f;

        SahaKur();
        CizgileriCiz();
        KaleKur();
        DuvarKur();
        TopKur();
        OmarKur();
        topGolgesi = GolgeKur("TopGolgesi");
        storkyGolgesi = GolgeKur("StorkyGolgesi");
        Physics.SyncTransforms();

        stamina = leylek.GetComponent<LeylekStamina>();
        eskiSinirsiz = stamina.sinirsiz;
        stamina.sinirsiz = true;
        leylek.yanmaz = true;
        baslangic = merkez + new Vector3(0f, 4.5f, -24f);
        leylek.HavayaKoy(baslangic, 0f, baslamaHizi);
        leylek.surucu = this;
        kamera.IsinlanmayaUy(0f);
        oncekiStorky = leylek.Merkez;
        kuruldu = true;

        GolgeleriGuncelle();
        ekran.PuanVer("mini.3.sayac", "");
        ekran.PuanVer("mini.3.sayac", puanYazisi);
        ekran.SureVer(kalan);
    }

    public override void Basla()
    {
        oynaniyor = true;
        sonDokunus = Time.time;
        if (ReferenceEquals(leylek.surucu, this)) leylek.surucu = null;
    }

    public override void Topla()
    {
        if (!kuruldu) return;
        kuruldu = oynaniyor = donuyor = false;
        if (leylek != null)
        {
            if (ReferenceEquals(leylek.surucu, this)) leylek.surucu = null;
            leylek.yanmaz = false;
        }
        if (stamina != null) stamina.sinirsiz = eskiSinirsiz;
        if (ekran != null)
        {
            ekran.HedefVer(null, null);
            ekran.IpucuVer(null);
            ekran.PuanVer(null, null);
            ekran.SureVer(null);
        }
        // yarıda bırakıldıysa saha kaybolur: Storky geldiği yere döner
        if (leylek != null && gameObject.scene.isLoaded && new Vector2(leylek.transform.position.x - merkez.x, leylek.transform.position.z - merkez.z).magnitude < 200f)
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

    // Saha: düz orta, yukarı kıvrılan kenar, dudak, altı yüzen ada gibi. Çarpışma tek mesh'tir
    void SahaKur()
    {
        const int basamak = 6;
        const float dudak = 1.2f;
        var kose = new List<Vector3>();
        var ucgen = new List<int>();
        var carpismaKose = new List<Vector3>();
        var carpismaUcgen = new List<int>();

        var ic = Halka(0f, 0f);
        for (int i = 0; i < ic.Count; i++) Ucgen(kose, ucgen, Vector3.zero, ic[i], ic[(i + 1) % ic.Count], Vector3.up);
        Ekle(carpismaKose, carpismaUcgen, kose, ucgen);
        Parca("Cim", kose, ucgen, cim);

        kose.Clear();
        ucgen.Clear();
        var once = ic;
        for (int b = 1; b <= basamak; b++)
        {
            float t = (float)b / basamak;
            var simdi = Halka(egimGenisligi * t, egimYuksekligi * t * t);
            Bagla(kose, ucgen, once, simdi, Vector3.up);
            once = simdi;
        }
        Ekle(carpismaKose, carpismaUcgen, kose, ucgen);
        Parca("Kenar", kose, ucgen, koyuCim);

        kose.Clear();
        ucgen.Clear();
        var dis = Halka(egimGenisligi + dudak, egimYuksekligi);
        Bagla(kose, ucgen, once, dis, Vector3.up);
        Ekle(carpismaKose, carpismaUcgen, kose, ucgen);
        Parca("Dudak", kose, ucgen, kenarRengi);

        kose.Clear();
        ucgen.Clear();
        var alt = Halka(egimGenisligi + dudak, -1.5f);
        var dip = new Vector3(0f, -12f, 0f);
        for (int i = 0; i < dis.Count; i++)
        {
            int j = (i + 1) % dis.Count;
            var disari = new Vector3(dis[i].x + dis[j].x, 0f, dis[i].z + dis[j].z);
            Ucgen(kose, ucgen, dis[i], dis[j], alt[j], disari);
            Ucgen(kose, ucgen, dis[i], alt[j], alt[i], disari);
            Ucgen(kose, ucgen, alt[i], alt[j], dip, disari + Vector3.down * 40f);
        }
        Parca("AltGovde", kose, ucgen, toprak);

        var g = new GameObject("SahaCarpismasi");
        g.transform.SetParent(transform, false);
        g.transform.SetPositionAndRotation(merkez, Quaternion.identity);
        g.AddComponent<MeshCollider>().sharedMesh = MeshYap("SahaCarpismasi", carpismaKose, carpismaUcgen);
    }

    // Düz bölümden d kadar dışarıdaki yuvarlak köşeli dikdörtgen (hepsinde aynı sayıda nokta)
    List<Vector3> Halka(float d, float y)
    {
        const int yayParcasi = 8, duzParca = 6;
        float cx = yariEn - egimGenisligi - koseYaricapi, cz = yariBoy - egimGenisligi - koseYaricapi, r = koseYaricapi + d;
        var l = new List<Vector3>();
        for (int k = 0; k < 4; k++)
        {
            Vector3 orta = KoseOrtasi(k, cx, cz);
            for (int i = 0; i <= yayParcasi; i++) l.Add(YayNoktasi(orta, k * 90f + 90f * i / yayParcasi, r, y));
            Vector3 bas = l[l.Count - 1], son = YayNoktasi(KoseOrtasi((k + 1) % 4, cx, cz), k * 90f + 90f, r, y);
            for (int i = 1; i < duzParca; i++) l.Add(Vector3.Lerp(bas, son, (float)i / duzParca));
        }
        return l;
    }

    static Vector3 KoseOrtasi(int k, float cx, float cz) => new Vector3(k < 2 ? cx : -cx, 0f, k == 0 || k == 3 ? cz : -cz);
    static Vector3 YayNoktasi(Vector3 orta, float derece, float r, float y) =>
        orta + new Vector3(Mathf.Sin(derece * Mathf.Deg2Rad) * r, y, Mathf.Cos(derece * Mathf.Deg2Rad) * r);

    // Düz bölümün dışına uzaklık (içeride eksi)
    float KenaraUzaklik(Vector3 p)
    {
        float qx = Mathf.Abs(p.x) - (yariEn - egimGenisligi - koseYaricapi), qz = Mathf.Abs(p.z) - (yariBoy - egimGenisligi - koseYaricapi);
        return new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qz, 0f)).magnitude + Mathf.Min(Mathf.Max(qx, qz), 0f) - koseYaricapi;
    }

    void CizgileriCiz()
    {
        const float y = 0.06f, kalinlik = 0.4f, seritEni = 8f;
        var kose = new List<Vector3>();
        var ucgen = new List<int>();

        // biçilmiş çim şeritleri
        float hx = yariEn - egimGenisligi, hz = yariBoy - egimGenisligi;
        for (float z0 = -hz; z0 < hz; z0 += seritEni * 2f)
            for (float z = z0; z < Mathf.Min(z0 + seritEni, hz); z += 1f)
            {
                float z1 = Mathf.Min(z + 1f, Mathf.Min(z0 + seritEni, hz)), a = SahaYariEni(z, hx, hz), b = SahaYariEni(z1, hx, hz);
                Dortgen(kose, ucgen, new Vector3(-a, 0.03f, z), new Vector3(a, 0.03f, z), new Vector3(b, 0.03f, z1), new Vector3(-b, 0.03f, z1));
            }
        Parca("CimSeritleri", kose, ucgen, acikCim);

        kose.Clear();
        ucgen.Clear();
        Bagla(kose, ucgen, Halka(-kalinlik, y), Halka(0f, y), Vector3.up);
        Serit(kose, ucgen, -hx, hx, -kalinlik * 0.5f, kalinlik * 0.5f, y);                        // orta çizgi
        Serit(kose, ucgen, -kaleYariEn, kaleYariEn, kaleCizgisi - kalinlik * 0.5f, kaleCizgisi + kalinlik * 0.5f, y);
        const float cezaEni = 12f, cezaBoyu = 11f;
        Serit(kose, ucgen, -cezaEni, cezaEni, kaleCizgisi - cezaBoyu, kaleCizgisi - cezaBoyu + kalinlik, y);
        Serit(kose, ucgen, -cezaEni, -cezaEni + kalinlik, kaleCizgisi - cezaBoyu, kaleCizgisi, y);
        Serit(kose, ucgen, cezaEni - kalinlik, cezaEni, kaleCizgisi - cezaBoyu, kaleCizgisi, y);
        const int n = 48;
        const float daire = 8f;
        for (int i = 0; i < n; i++)
        {
            Quaternion a = Quaternion.Euler(0f, i * 360f / n, 0f), b = Quaternion.Euler(0f, (i + 1) * 360f / n, 0f);
            Vector3 ust = Vector3.up * y, ileri = Vector3.forward;
            Dortgen(kose, ucgen, a * ileri * daire + ust, a * ileri * (daire + kalinlik) + ust, b * ileri * (daire + kalinlik) + ust, b * ileri * daire + ust);
        }
        Parca("Cizgiler", kose, ucgen, cizgiRengi);
    }

    float SahaYariEni(float z, float hx, float hz)
    {
        float tasma = Mathf.Clamp(Mathf.Abs(z) - (hz - koseYaricapi), 0f, koseYaricapi);
        return hx - koseYaricapi + Mathf.Sqrt(koseYaricapi * koseYaricapi - tasma * tasma);
    }

    // Kale: model görünür; direk, üst direk ve file çarpışması yalnızca top içindir
    void KaleKur()
    {
        CarpismaKapat(koy("Kale01", merkez + new Vector3(0f, 0f, kaleCizgisi), 180f));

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

    // Top sahadan çıkmasın: görünmez duvar ve tavan (katman 2, Storky geçer)
    void DuvarKur()
    {
        const float tavan = 30f;
        var kose = new List<Vector3>();
        var ucgen = new List<int>();
        var alt = Halka(egimGenisligi, egimYuksekligi);
        var ust = Halka(egimGenisligi, tavan);
        for (int i = 0; i < alt.Count; i++)
        {
            int j = (i + 1) % alt.Count;
            var iceri = new Vector3(-alt[i].x - alt[j].x, 0f, -alt[i].z - alt[j].z);
            Ucgen(kose, ucgen, alt[i], alt[j], ust[j], iceri);
            Ucgen(kose, ucgen, alt[i], ust[j], ust[i], iceri);
        }
        var g = new GameObject("TopDuvari") { layer = 2 };
        g.transform.SetParent(transform, false);
        g.transform.SetPositionAndRotation(merkez, Quaternion.identity);
        g.AddComponent<MeshCollider>().sharedMesh = MeshYap("TopDuvari", kose, ucgen);
        Kutu(g, new Vector3(0f, tavan + 0.5f, 0f), new Vector3(yariEn * 2f + 4f, 1f, yariBoy * 2f + 4f));
    }

    void TopKur()
    {
        var g = new GameObject("TopGovdesi") { layer = 2 };
        g.transform.SetParent(transform, false);
        g.transform.SetPositionAndRotation(merkez + Vector3.up * topYaricapi, Quaternion.identity);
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
        CarpismaKapat(gorsel);
        topGorseli = gorsel.transform;
        topGorseli.SetParent(top, true);
        topGorseli.localPosition = Vector3.zero;
        gorselOlcegi = topGorseli.localScale;
    }

    void OmarKur()
    {
        GameObject g = koy("Omar01", merkez + new Vector3(0f, 0f, kaleCizgisi - omarOnu), 180f);
        CarpismaKapat(g);
        omarYeri = g.transform;
        omar = g.GetComponent<LeylekNpc>();
        if (omar == null) return;
        omar.gorunmeMesafesi = 900f;
        omar.sohbetEsi = null;
        omar.UcanYap();
    }

    void Start()
    {
        if (omar != null) omar.TavirDegistir(LeylekNpc.Tavir.Ucus);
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

    static void Dortgen(List<Vector3> kose, List<int> ucgen, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        Ucgen(kose, ucgen, a, b, c, Vector3.up);
        Ucgen(kose, ucgen, a, c, d, Vector3.up);
    }

    static void Serit(List<Vector3> kose, List<int> ucgen, float x0, float x1, float z0, float z1, float y) =>
        Dortgen(kose, ucgen, new Vector3(x0, y, z0), new Vector3(x1, y, z0), new Vector3(x1, y, z1), new Vector3(x0, y, z1));

    static void Bagla(List<Vector3> kose, List<int> ucgen, List<Vector3> a, List<Vector3> b, Vector3 yuz)
    {
        for (int i = 0; i < a.Count; i++)
        {
            int j = (i + 1) % a.Count;
            Ucgen(kose, ucgen, a[i], a[j], b[j], yuz);
            Ucgen(kose, ucgen, a[i], b[j], b[i], yuz);
        }
    }

    static void Ekle(List<Vector3> kose, List<int> ucgen, List<Vector3> ekKose, List<int> ekUcgen)
    {
        int n = kose.Count;
        kose.AddRange(ekKose);
        foreach (int i in ekUcgen) ucgen.Add(n + i);
    }

    Mesh MeshYap(string ad, List<Vector3> kose, List<int> ucgen)
    {
        var m = new Mesh { name = ad };
        m.SetVertices(kose);
        m.SetTriangles(ucgen, 0);
        m.RecalculateBounds();
        meshler.Add(m);
        return m;
    }

    GameObject Parca(string ad, List<Vector3> kose, List<int> ucgen, Color renk)
    {
        var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
        g.transform.SetParent(transform, false);
        g.transform.SetPositionAndRotation(merkez, Quaternion.identity);
        g.GetComponent<MeshFilter>().sharedMesh = MeshYap(ad, kose, ucgen);
        var r = g.GetComponent<MeshRenderer>();
        r.sharedMaterial = halkaMalzemesi;
        r.shadowCastingMode = ShadowCastingMode.Off;
        boya.SetColor(idRenk, renk);
        r.SetPropertyBlock(boya);
        return g;
    }

    static void CarpismaKapat(GameObject g)
    {
        foreach (Collider c in g.GetComponentsInChildren<Collider>()) c.enabled = false;
    }

    // Sürüş: geri sayımda yerinde tutar; sahadan çok uzaklaşınca ortaya çevirir
    public void Sur(float dt, ref Vector3 konum, ref float yaw, ref float pitch, ref float yatis, ref float hiz)
    {
        pitch = 0f;
        if (!donuyor)
        {
            konum = baslangic;
            yaw = 0f;
            yatis = 0f;
            hiz = baslamaHizi;
            return;
        }
        Vector3 d = merkez - konum;
        float hedefYon = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, fark = Mathf.DeltaAngle(yaw, hedefYon);
        yaw = Mathf.MoveTowardsAngle(yaw, hedefYon, 110f * dt);
        yatis = Mathf.MoveTowards(yatis, Mathf.Clamp(fark, -35f, 35f), 120f * dt);
        hiz = Mathf.MoveTowards(hiz, 18f, 14f * dt);
        konum += Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * (hiz * dt);
        konum.y = Mathf.MoveTowards(konum.y, merkez.y + 8f, 12f * dt);
    }

    // Top fiziği: yer çekimi, yuvarlanma sürtünmesi, Omar ve gol
    void FixedUpdate()
    {
        if (!kuruldu) return;
        Vector3 p = rb.position - merkez, v = rb.linearVelocity;
        rb.AddForce(Vector3.down * topYercekimi, ForceMode.Acceleration);
        if (p.y < topYaricapi + 0.2f) rb.AddForce(new Vector3(-v.x, 0f, -v.z) * topSurtunmesi, ForceMode.Acceleration);
        if (!oynaniyor || golBekleme > 0f) return;

        if (p.z > kaleCizgisi + 0.3f && p.z < kaleCizgisi + kaleDerinligi + 0.5f && Mathf.Abs(p.x) < kaleYariEn && p.y < kaleYuksekligi) Gol();
        else OmarCarpmasi(p, v);
    }

    void OmarCarpmasi(Vector3 p, Vector3 v)
    {
        var govde = new Vector3(omarX, omarY + 0.7f, kaleCizgisi - omarOnu);
        Vector3 fark = p - govde;
        float uzak = fark.magnitude;
        if (uzak > topYaricapi + omarErisimi || uzak < 0.01f || p.z >= kaleCizgisi) return;
        Vector3 n = fark / uzak;
        float yaklasma = Vector3.Dot(v, n);
        if (yaklasma >= 0f) return;

        bool sut = v.z > 4f;
        v -= n * (1.7f * yaklasma);
        v.z = Mathf.Min(v.z, -5f);      // topu kaleden uzaklaştırır
        rb.linearVelocity = v;
        sonDokunus = Time.time;
        if (sut && Time.time - sonKurtaris > 1.5f) Kurtaris();
    }

    // Akış (LeylekHareket'ten sonra, kameradan önce)
    void LateUpdate()
    {
        if (!kuruldu) return;
        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        if (dt > 0f)
        {
            OmarGuncelle(dt);
            if (oynaniyor) Oyna(dt);
            oncekiStorky = leylek.Merkez;
            vurusNabzi = Mathf.MoveTowards(vurusNabzi, 0f, 5f * dt);
            topGorseli.localScale = gorselOlcegi * (1f + 0.14f * vurusNabzi);
            GolgeleriGuncelle();
        }
        EkranGuncelle();
    }

    void Oyna(float dt)
    {
        oynananSure += dt;
        kalan = Mathf.Max(0f, kalan - Time.deltaTime);
        if (kalan <= 0f) { Bit(); return; }

        SahaDisiDenetle();
        if (golBekleme > 0f)
        {
            golBekleme -= dt;
            if (golBekleme <= 0f) TopOrtaya();
            return;
        }
        VurusDenetle(dt);
        SikismaDenetle();
    }

    void Bit()
    {
        oynaniyor = false;
        if (donuyor && ReferenceEquals(leylek.surucu, this)) leylek.surucu = null;
        donuyor = false;
        Bitti = true;
        ekran.SureVer(0f, true);
        ekran.HedefVer(null, null);
        ekran.Buyuk(Metinler.Al("mini.3.sure"), 1.1f);
    }

    // Vuruş: Storky'nin bu karede aldığı yol topa yaklaştıysa, hızına ve topa göre yerine göre itilir
    void VurusDenetle(float dt)
    {
        if (Time.time - sonVurus < vurusBekleme) return;
        Vector3 simdi = leylek.Merkez, yol = simdi - oncekiStorky;
        if (yol.sqrMagnitude > 25f) return;     // ışınlanma
        Vector3 topYeri = rb.position;
        float t = Mathf.Clamp01(Vector3.Dot(topYeri - oncekiStorky, yol) / Mathf.Max(0.0001f, yol.sqrMagnitude));
        Vector3 fark = topYeri - (oncekiStorky + yol * t);
        float uzak = fark.magnitude;
        if (uzak > vurusUzakligi) return;

        Vector3 storkyHizi = yol / dt, n = uzak > 0.05f ? fark / uzak : Quaternion.Euler(0f, leylek.Yaw, 0f) * Vector3.forward;
        if (Vector3.Dot(storkyHizi - rb.linearVelocity, n) < 0.3f) return;     // birbirinden uzaklaşıyorlar
        Vur(n, storkyHizi, topYeri - merkez);
    }

    void Vur(Vector3 n, Vector3 storkyHizi, Vector3 topYeri)
    {
        float s = storkyHizi.magnitude;
        Vector3 yon = s > 0.5f ? n * 0.6f + storkyHizi / s * 0.4f : n;
        Vector3 duz = new Vector3(yon.x, 0f, yon.z).normalized;
        Vector3 kaleye = new Vector3(-topYeri.x, 0f, kaleCizgisi + kaleDerinligi * 0.5f - topYeri.z).normalized;
        duz = Vector3.Lerp(duz, kaleye, kaleYardimi).normalized;

        float guc = Mathf.Clamp(s * vurusCarpani + 2.5f, 5f, enSertVurus);
        // yavaş yürüyerek dokunuş yuvarlar; burun yukarıdayken vurmak aşırtır
        float yukari = leylek.AnlikDurum == LeylekHareket.Durum.Yerde ? 0.04f
            : Mathf.Lerp(0.05f, 0.2f, Mathf.InverseLerp(6f, 30f, s)) + Mathf.Clamp(yon.y, 0f, 0.5f) * 0.5f + Mathf.Clamp01(leylek.Pitch / 50f) * 0.4f;

        rb.linearVelocity = duz * guc + Vector3.up * (guc * Mathf.Min(yukari, 0.55f));
        rb.angularVelocity = Vector3.Cross(Vector3.up, duz) * (guc / topYaricapi);
        sonVurus = sonDokunus = Time.time;
        vurusNabzi = Mathf.InverseLerp(4f, 24f, guc);
        if (s > 16f) ekran.Buyuk(Metinler.Al("mini.3.vurus"), 0.55f);
    }

    void Gol()
    {
        Puan++;
        puanYazisi = Puan.ToString();
        golBekleme = golBeklemesi;
        rb.linearVelocity *= 0.25f;
        ekran.Buyuk(Metinler.Al("mini.3.gol"), 1.4f);
        if (omar != null) omar.Oynat("Donakalma");
        bool hizlandi = hizlanmaGolu > 0 && Puan % hizlanmaGolu == 0 && omarHizi + (Puan / hizlanmaGolu - 1) * omarHizArtisi < omarEnCokHiz;
        ekran.Altyazi("kisi.omar", hizlandi ? "mini.3.omar.hizli" : golSozu++ % 2 == 0 ? "mini.3.omar.gol1" : "mini.3.omar.gol2", 3f);
    }

    void Kurtaris()
    {
        sonKurtaris = Time.time;
        ekran.Buyuk(Metinler.Al("mini.3.kurtaris"), 0.9f);
        if (omar != null) omar.Oynat("GagaTakirdatma");
        ekran.Altyazi("kisi.omar", kurtarisSozu++ % 2 == 0 ? "mini.3.omar.kurtaris1" : "mini.3.omar.kurtaris2", 2.5f);
    }

    void TopOrtaya()
    {
        golBekleme = 0f;
        Vector3 yer = merkez + Vector3.up * (topYaricapi + 4f);
        rb.linearVelocity = rb.angularVelocity = Vector3.zero;
        rb.position = yer;
        top.position = yer;
        sonDokunus = Time.time;
    }

    // Kenarda ya da kalenin yanında dokunulmadan kalan, sahadan taşan top ortaya döner
    void SikismaDenetle()
    {
        Vector3 p = rb.position - merkez;
        if (p.y < -3f || KenaraUzaklik(p) > egimGenisligi + 1f) { TopOrtaya(); return; }
        bool kenarda = KenaraUzaklik(p) > -3f || p.z > kaleCizgisi - 1f && Mathf.Abs(p.x) > kaleYariEn;
        if (kenarda && Time.time - sonDokunus > sikismaSuresi && rb.linearVelocity.sqrMagnitude < 16f) TopOrtaya();
    }

    void SahaDisiDenetle()
    {
        Vector3 p = leylek.transform.position - merkez;
        if (!donuyor)
        {
            float disarida = new Vector2(Mathf.Max(0f, Mathf.Abs(p.x) - yariEn), Mathf.Max(0f, Mathf.Abs(p.z) - yariBoy)).magnitude;
            if (disarida <= donusUzakligi) return;
            donuyor = true;
            leylek.surucu = this;
            ekran.Buyuk(Metinler.Al("mini.3.geri"), 1.2f);
        }
        else if (Mathf.Abs(p.x) < yariEn - egimGenisligi && Mathf.Abs(p.z) < yariBoy - egimGenisligi)
        {
            donuyor = false;
            if (ReferenceEquals(leylek.surucu, this)) leylek.surucu = null;
        }
    }

    // Kaleci: topu gecikmeyle izler, gol sayısıyla hızlanır
    void OmarGuncelle(float dt)
    {
        Vector3 p = rb.position - merkez;
        float k = 1f - Mathf.Exp(-dt / Mathf.Max(0.01f, omarGecikmesi));
        float sinir = kaleYariEn - 1f;
        izlenenX = Mathf.Lerp(izlenenX, Mathf.Clamp(p.x, -sinir, sinir), k);
        izlenenY = Mathf.Lerp(izlenenY, Mathf.Clamp(p.y - topYaricapi, 0f, omarEnYuksek), k);

        float hiz = Mathf.Min(omarEnCokHiz, omarHizi + omarHizArtisi * (hizlanmaGolu > 0 ? Puan / hizlanmaGolu : 0));
        if (!oynaniyor || golBekleme > 0f) hiz = 0f;
        float x = Mathf.MoveTowards(omarX, izlenenX, hiz * dt), yanHiz = (x - omarX) / dt;
        omarX = x;
        omarY = Mathf.MoveTowards(omarY, izlenenY, hiz * 0.5f * dt);
        omarYeri.SetPositionAndRotation(merkez + new Vector3(omarX, omarY + 0.1f + Mathf.Sin(Time.time * 4f) * 0.08f, kaleCizgisi - omarOnu), Quaternion.Euler(0f, 180f, yanHiz * 3f));
    }

    void GolgeleriGuncelle()
    {
        Golge(topGolgesi, top.position, topYaricapi);
        Golge(storkyGolgesi, leylek.Merkez, 0.7f);
    }

    static void Golge(Transform golge, Vector3 yer, float r)
    {
        // ~(1 << 2): top ve duvarlar gölge almaz
        if (!Physics.Raycast(yer, Vector3.down, out RaycastHit h, 40f, ~(1 << 2), QueryTriggerInteraction.Ignore))
        {
            golge.localScale = Vector3.zero;
            return;
        }
        golge.SetPositionAndRotation(h.point + h.normal * 0.1f, Quaternion.FromToRotation(Vector3.up, h.normal));
        golge.localScale = Vector3.one * (r * Mathf.Lerp(1f, 0.55f, h.distance / 20f));
    }

    void EkranGuncelle()
    {
        // uçuş ipuçları (GorevYonetici) oyun sırasında görünmesin
        ekran.IpucuVer(!Bitti && oynananSure < ipucuSuresi ? "mini.3.ipucu" : null);
        if (Bitti) return;
        ekran.PuanVer("mini.3.sayac", puanYazisi);
        ekran.SureVer(kalan, oynaniyor && kalan <= 10f);
        ekran.HedefVer("mini.3.hedef", top.position + Vector3.up * (topYaricapi + 1f));
    }
}

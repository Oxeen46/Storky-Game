using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Big Kick (Windmill Knoll): denizin üstünde kapalı bir sahada on penaltı, süre yok. Her atış sahanın en gerisinde, havada başlar;
// Storky kendi uçuşuyla topa bir kez değer. Puan = değme hızının kademesi (1-3) × topun kaleye girdiği bölge (1-3) (Oturum 52).
// Bu oyunda yanma yoktur: Storky çimden seker. Topun biraz ilerisindeki görünmez duvar yalnızca Storky'yi durdurur, top geçer.
// Kaleci tekerlekli bir makettir: iki direk arasında yerden, yavaşça gidip gelir (Safa, Oturum 51). Omar kenardan konuşur.
// Topun zemin, kale ve duvarla teması fiziktir (kale katman 2: Storky içinden geçer); Storky'nin ve kalecinin teması burada hesaplanır.
// Sahanın görünmez duvarları ve tavanı Storky'yi de topu da içeride tutar. Ölçüler merkeze göredir: y = 0 çim, kale +z ucunda.
public class MiniTop : MiniOyun, LeylekHareket.ISurucu
{
    // Ayarlar: saha
    [Header("Saha")]
    [SerializeField] Vector3 merkezYeri = new Vector3(2350f, 12f, 1480f);
    [SerializeField] float yariEn = 30f, yariBoy = 45f, tavanYuksekligi = 35f;
    [SerializeField] float citYuksekligi = 1.2f, citAraligi = 6f;

    // Ayarlar: kale (Kale01: 21,7 × 7,2 × 3; genişliği Oturum 51'de 1,5 kat büyüdü)
    [Header("Kale")]
    [SerializeField] float kaleCizgisi = 32f;
    [SerializeField] float kaleYariEn = 10.83f, kaleYuksekligi = 7.22f, kaleDerinligi = 3f;
    [SerializeField] float direkYaricapi = 0.25f;

    // Ayarlar: puan bölgeleri (kale ağzında; 90'lar × 3, direk ve üst direk dibi × 2, kalanı × 1)
    [Header("Puan bölgeleri")]
    [Tooltip("Üst köşedeki × 3 karesinin kenarı (m).")]
    [SerializeField] float koseKenari = 1.7f;
    [Tooltip("× 2 şeritlerinin genişliği, direk kalınlığının katı olarak.")]
    [SerializeField] float seritKati = 2f;
    [Tooltip("Top bir bölgeye en az bu kadar taşarsa o bölge sayılır (m).")]
    [SerializeField] float bolgePayi = 0.2f;
    [Tooltip("Bölge yüzeylerinin doluluğu (1 opak).")]
    [SerializeField, Range(0f, 1f)] float bolgeDolulugu = 0.45f;
    [SerializeField] Color koseRengi = new Color(1f, 0.78f, 0.12f), seritRengi = new Color(1f, 0.42f, 0.06f);

    // Ayarlar: atışlar
    [Header("Penaltı")]
    [SerializeField] int atisSayisi = 10;
    [Tooltip("Penaltı noktasının kale çizgisine uzaklığı (m).")]
    [SerializeField] float penaltiMesafesi = 33f;
    [Tooltip("Storky'nin başladığı yerin arka duvara uzaklığı (m); kamera arkaya sığsın.")]
    [SerializeField] float baslangicPayi = 6f;
    [SerializeField] float baslangicYuksekligi = 7f, baslangicHizi = 10f;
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
    [Tooltip("Hız kademesi 2 ve 3 sayılan en düşük değme hızları (m/s).")]
    [SerializeField] Vector2 golEsikleri = new Vector2(22f, 30f);
    [Tooltip("Topun yanından değince en büyük yana sapma (derece).")]
    [SerializeField] float yanSapma = 40f;
    [Tooltip("Topun altından ya da üstünden değince en büyük dikey sapma (derece).")]
    [SerializeField] float dikSapma = 30f;
    [SerializeField] float temelYukselme = 9f;
    [SerializeField] Vector2 yukselmeSiniri = new Vector2(-5f, 30f);
    [Tooltip("Uçuşun dalış ya da tırmanış açısının topa geçen oranı.")]
    [SerializeField, Range(0f, 1f)] float ucusAcisiPayi = 0.4f;
    [Tooltip("Vuruş kaleye bu açıdan yakınsa (derece) kaleye doğru düzeltilir.")]
    [SerializeField] float yardimAcisi = 12f;
    [SerializeField, Range(0f, 1f)] float yardimOrani = 0.35f;

    // Ayarlar: yerden sekme (yükseklikler ayak noktasının çime uzaklığıdır)
    [Header("Yerden sekme")]
    [Tooltip("Uçan Storky bunun altına inmez (m). Frendeyken konabilir.")]
    [SerializeField] float yerPayi = 0.45f;
    [Tooltip("Bundan hızlı alçalırken yere değecekse seker; daha yumuşaksa çimin üstünde kayar (m/s).")]
    [SerializeField] float sekmeDususHizi = 5f;
    [Tooltip("Sekince burnun kalktığı açı (derece).")]
    [SerializeField] float sekmeBurnu = 25f;
    [SerializeField] float sekmeHizOrani = 0.92f, sekmeSonrasiEnAzHiz = 10f;

    // Ayarlar: yalnızca Storky'yi durduran görünmez duvar
    [Header("Görünmez duvar")]
    [Tooltip("Duvarın topun ne kadar ilerisinde olduğu (m).")]
    [SerializeField] float duvarIleri = 3f;
    [Tooltip("Duvara dayanan Storky'nin indiği hız (m/s; stall hızının üstünde kalmalı) ve yavaşlama ivmesi (m/s²).")]
    [SerializeField] float duvarHizi = 5f, duvarFreni = 60f;
    [Tooltip("Duvara dayanan Storky en az bu yüksekliğe süzülür (m).")]
    [SerializeField] float duvarYuksekligi = 2f;

    // Ayarlar: vuruştan sonra topu izleyen kamera
    [Header("İzleme kamerası")]
    [Tooltip("Penaltı noktasına göre kamera yeri.")]
    [SerializeField] Vector3 izlemeYeri = new Vector3(0f, 11f, -17f);
    [Tooltip("Kale çizgisinin ortasına göre bakılan nokta.")]
    [SerializeField] Vector3 izlemeHedefi = new Vector3(0f, 2.5f, -4f);
    [SerializeField] float izlemeGorusAcisi = 48f;

    // Ayarlar: kaleci maketi
    [Header("Kaleci maketi")]
    [SerializeField] float maketOlcegi = 1.2f;
    [Tooltip("Direkten direğe gidiş hızı (m/s).")]
    [SerializeField] float maketHizi = 3.2f;
    [Tooltip("Kale çizgisinin ne kadar önünde yürür (m).")]
    [SerializeField] float maketOnu = 0.6f;
    [Tooltip("Maketin gövdesi: yarı en ve boy (m, büyütülmeden önce).")]
    [SerializeField] Vector2 maketGovdesi = new Vector2(1f, 4.5f);
    [Tooltip("Maketin kolları: yarı en, alt ve üst yükseklik (m, büyütülmeden önce).")]
    [SerializeField] Vector3 maketKollari = new Vector3(2.2f, 2.7f, 3.45f);

    // Ayarlar: Omar
    [Header("Omar")]
    [Tooltip("Omar'ın durduğu yer (x, z), merkeze göre.")]
    [SerializeField] Vector2 omarYeri = new Vector2(-21f, 14f);

    // Sabitler
    const float cimPayi = 1.5f, duvarKalinligi = 2f;
    static readonly int idRenk = Shader.PropertyToID("_Renk"), idSolma = Shader.PropertyToID("_Solma");
    static readonly Color cim = new Color(0.27f, 0.55f, 0.17f), acikCim = new Color(0.34f, 0.64f, 0.21f), golgeRengi = new Color(0.07f, 0.20f, 0.06f);
    static readonly Color cizgiRengi = new Color(0.95f, 0.95f, 0.90f), kenarRengi = new Color(0.90f, 0.25f, 0.18f), toprak = new Color(0.45f, 0.31f, 0.20f);
    static readonly string[] hedefAnahtarlari = { "mini.3.hedef", "mini.3.hiz1", "mini.3.hiz2", "mini.3.hiz3" };

    enum Sonuc { Gol, Kurtaris, Iska }
    // Storky'yi oyunun sürdüğü anlar: geri sayımda tutma, yerden sekme (tek kare), görünmez duvarda yavaşlama
    enum Surus { Tut, Sek, Yavasla }

    // Parçalar
    readonly List<Mesh> meshler = new List<Mesh>();
    PhysicsMaterial topFizigi;
    Rigidbody rb;
    Transform top, topGorseli, topGolgesi, storkyGolgesi, maket;
    LeylekNpc omar;
    LeylekStamina stamina;
    MaterialPropertyBlock boya;
    Vector3 gorselOlcegi;

    // Durum: oyun ve atış
    Vector3 merkez, donusYeri, oncekiStorky;
    float donusYonu, sonucBekleme, vurusGecen, vurusHizi, vurusNabzi;
    int atis, gosterilenHiz, vurusBolgesi, golSozu, kurtarisSozu, iskaSozu;
    bool kuruldu, oynaniyor, vuruldu, kaleciDegdi, eskiSinirsiz;
    Surus surus;

    // Durum: kaleci maketi
    float maketX, maketYonu = 1f, sallanma, sallanmaHizi;

    // Durum: ses
    const float sekmeEnAzHizi = 2f, sekmeTamHizi = 25f, maketDurusu = 0.25f;
    AudioSource tekerSesi;
    GameObject kaleCarpismasi;
    float maketDonusu;
    bool golOldu, agDegdi;

    // Çarpışma olayı topun kendi nesnesine gelir
    class TopTemasi : MonoBehaviour
    {
        public System.Action<Collision> carpti;
        void OnCollisionEnter(Collision c) => carpti?.Invoke(c);
    }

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
        BolgeleriCiz();
        TopKur();
        MaketKur();
        OmarKur();
        topGolgesi = GolgeKur("TopGolgesi");
        storkyGolgesi = GolgeKur("StorkyGolgesi");
        Physics.SyncTransforms();

        stamina.sinirsiz = true;
        leylek.yanmaz = true;       // çit, tavan, zemin: hiçbir çarpma yakmaz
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
        giris.ZiplamaTuket();
        SurucuyuBirak();
        oncekiStorky = leylek.Merkez;
        OmarSoyle("mini.3.omar.basla");
    }

    public override void Topla()
    {
        if (!kuruldu) return;
        kuruldu = oynaniyor = false;
        SesCalar.Sustur(tekerSesi);
        SurucuyuBirak();
        if (leylek != null) leylek.yanmaz = false;
        if (kamera != null) kamera.SahnedenCik(true);
        if (giris != null) giris.yalnizBakis = false;
        if (stamina != null) stamina.sinirsiz = eskiSinirsiz;
        if (ekran != null)
        {
            ekran.HedefVer(null, null);
            ekran.IpucuVer(null);
            ekran.PuanVer(null, null);
            for (int i = 0; i < 4; i++) ekran.DunyaYazisi(i, null);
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
        Cerceve(kose, ucgen, 19.5f, kaleCizgisi - penaltiMesafesi - 5f, kaleCizgisi, kalinlik, y);         // ceza alanı
        Cerceve(kose, ucgen, 13.5f, kaleCizgisi - 6f, kaleCizgisi, kalinlik, y);                            // kale alanı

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

        var g = kaleCarpismasi = new GameObject("KaleCarpismasi") { layer = 2 };
        g.transform.SetParent(transform, false);
        g.transform.SetPositionAndRotation(merkez, Quaternion.identity);
        float h = kaleYuksekligi, w = kaleYariEn, z = kaleCizgisi, d = kaleDerinligi;
        Direk(g, new Vector3(-w, h * 0.5f, z), h + 0.5f, 1, direkYaricapi);
        Direk(g, new Vector3(w, h * 0.5f, z), h + 0.5f, 1, direkYaricapi);
        Direk(g, new Vector3(0f, h, z), w * 2f + 0.5f, 0, direkYaricapi);
        Kutu(g, new Vector3(0f, h * 0.5f, z + d + 0.1f), new Vector3(w * 2f + 0.3f, h + 0.2f, 0.3f));
        Kutu(g, new Vector3(-w - 0.15f, h * 0.5f, z + d * 0.5f), new Vector3(0.3f, h, d));
        Kutu(g, new Vector3(w + 0.15f, h * 0.5f, z + d * 0.5f), new Vector3(0.3f, h, d));
        Kutu(g, new Vector3(0f, h + 0.15f, z + d * 0.5f + 0.1f), new Vector3(w * 2f + 0.3f, 0.3f, d - 0.2f));
    }

    static void Direk(GameObject g, Vector3 orta, float boy, int eksen, float yaricap)
    {
        var c = g.AddComponent<CapsuleCollider>();
        c.center = orta;
        c.radius = yaricap;
        c.height = boy;
        c.direction = eksen;
    }

    static void Kutu(GameObject g, Vector3 orta, Vector3 boyut)
    {
        var c = g.AddComponent<BoxCollider>();
        c.center = orta;
        c.size = boyut;
    }

    // Puan bölgeleri: kale ağzında ince, seyrek dolu yüzeyler; üst üste binmez (şeritler 90'ın bittiği yerden başlar)
    float AgizYariEni => kaleYariEn - direkYaricapi;
    float AgizYuksekligi => kaleYuksekligi - direkYaricapi;
    float SeritEni => direkYaricapi * 2f * seritKati;

    void BolgeleriCiz()
    {
        float w = AgizYariEni, h = AgizYuksekligi, s = SeritEni, k = koseKenari;
        var kose = new List<Vector3>();
        var ucgen = new List<int>();
        for (int yon = -1; yon <= 1; yon += 2) DikYuz(kose, ucgen, yon * (w - k), yon * w, h - k, h);
        Parca("KoseBolgeleri", kose, ucgen, koseRengi, bolgeDolulugu);

        kose.Clear();
        ucgen.Clear();
        for (int yon = -1; yon <= 1; yon += 2) DikYuz(kose, ucgen, yon * (w - s), yon * w, 0.03f, h - k);
        DikYuz(kose, ucgen, -(w - k), w - k, h - s, h);
        Parca("SeritBolgeleri", kose, ucgen, seritRengi, bolgeDolulugu);
    }

    // Kale çizgisinde dik duran, sahaya bakan dörtgen
    void DikYuz(List<Vector3> kose, List<int> ucgen, float x0, float x1, float y0, float y1) =>
        Yuz(kose, ucgen, new Vector3(x0, y0, kaleCizgisi), new Vector3(x1, y0, kaleCizgisi), new Vector3(x1, y1, kaleCizgisi), new Vector3(x0, y1, kaleCizgisi), Vector3.back);

    void BolgeYazilari()
    {
        float w = AgizYariEni, h = AgizYuksekligi, k = koseKenari;
        for (int i = 0; i < 4; i++)
        {
            bool koseMi = i < 2;
            float x = (i % 2 == 0 ? -1f : 1f) * (w - (koseMi ? k : SeritEni) * 0.5f);
            float y = koseMi ? h - k * 0.5f : (h - k) * 0.5f;
            ekran.DunyaYazisi(i, merkez + new Vector3(x, y, kaleCizgisi), Metinler.Al(koseMi ? "mini.3.x3" : "mini.3.x2"), koseMi ? 2f : 1.5f);
        }
    }

    // Topun kale çizgisinde kapladığı daire hangi bölgeye değiyor: 3, 2 ya da 1
    int Bolge(Vector3 p, Vector3 v)
    {
        // gol, çizgiyi biraz geçince anlaşılır: çizgideki yere geri gidilir
        if (v.z > 0.1f) p -= v * (Mathf.Max(0f, p.z - kaleCizgisi) / v.z);
        float w = AgizYariEni, h = AgizYuksekligi, s = SeritEni, k = koseKenari;
        var daire = new Vector2(Mathf.Abs(p.x), p.y);      // iki yan aynıdır
        float r = topYaricapi - bolgePayi;
        if (Degiyor(daire, r, new Vector2(w - k, h - k), new Vector2(w, h))) return 3;
        bool serit = Degiyor(daire, r, new Vector2(w - s, 0f), new Vector2(w, h - k)) || Degiyor(daire, r, new Vector2(0f, h - s), new Vector2(w - k, h));
        return serit ? 2 : 1;
    }

    static bool Degiyor(Vector2 o, float r, Vector2 enAz, Vector2 enCok) => (o - Vector2.Max(enAz, Vector2.Min(enCok, o))).sqrMagnitude <= r * r;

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
        g.AddComponent<TopTemasi>().carpti = TopCarpti;

        GameObject gorsel = koy("DevTop01", top.position, 0f);
        MiniDart.CarpismaKapat(gorsel);
        topGorseli = gorsel.transform;
        topGorseli.SetParent(top, true);
        topGorseli.localPosition = Vector3.zero;
        gorselOlcegi = topGorseli.localScale;
    }

    Vector3 PenaltiNoktasi() => merkez + new Vector3(0f, topYaricapi, kaleCizgisi - penaltiMesafesi);

    // Kaleci: tekerlekli tahta maket; Storky'ye katı değildir
    void MaketKur()
    {
        GameObject g = koy("KaleciMaket01", merkez + new Vector3(0f, 0f, kaleCizgisi - maketOnu), 180f);
        MiniDart.CarpismaKapat(g);
        maket = g.transform;
        maket.localScale *= maketOlcegi;
        maketX = -MaketSiniri;
        tekerSesi = SesCalar.Dongu(SesAdi.MaketTeker, maket, 90f);
    }

    // Topun zemine, duvara, direğe ve ağa değmesi
    void TopCarpti(Collision c)
    {
        if (!kuruldu || !vuruldu) return;
        float hiz = c.relativeVelocity.magnitude;
        if (hiz < sekmeEnAzHizi) return;
        Vector3 yer = rb.position;
        bool kale = c.collider.gameObject == kaleCarpismasi;
        if (kale && c.collider is CapsuleCollider) { SesCalar.CalYer(SesAdi.DirekVurus, yer, 160f); SesCalar.Cal(SesAdi.SeyirciOoo, 0.8f, gecikme: 0.15f); }
        else if (kale && golOldu)
        {
            if (!agDegdi) SesCalar.CalYer(SesAdi.KaleAgi, yer, 160f);
            agDegdi = true;
        }
        else SesCalar.CalYer(SesAdi.TopSekme, yer, 90f, Mathf.Lerp(0.3f, 1f, Mathf.InverseLerp(sekmeEnAzHizi, sekmeTamHizi, hiz)));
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

    GameObject Parca(string ad, List<Vector3> kose, List<int> ucgen, Color renk, float doluluk = 1f)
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
        boya.SetFloat(idSolma, doluluk);
        r.SetPropertyBlock(boya);
        return g;
    }

    // Atış: top noktaya, Storky sahanın gerisinde havaya; maket yürümeyi hiç kesmez
    void YeniAtis()
    {
        atis++;
        vuruldu = kaleciDegdi = golOldu = agDegdi = false;
        sonucBekleme = 0f;

        Vector3 nokta = PenaltiNoktasi();
        rb.linearVelocity = rb.angularVelocity = Vector3.zero;
        rb.position = nokta;
        top.SetPositionAndRotation(nokta, Quaternion.identity);

        leylek.HavayaKoy(merkez + new Vector3(0f, baslangicYuksekligi, baslangicPayi - yariBoy), 0f, baslangicHizi);
        if (oynaniyor) SurucuyuBirak();
        else Surdur(Surus.Tut);         // geri sayımda havada bekler
        kamera.SahnedenCik(true);
        kamera.IsinlanmayaUy(0f);
        giris.ZiplamaTuket();           // önceki atıştan kalan basış hemen kanat çırptırmasın
        oncekiStorky = leylek.Merkez;

        HedefYaz(0);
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
            MaketGuncelle(dt);
            if (oynaniyor) Oyna(dt);
            SinirlariUygula(dt);        // vuruş denetiminden sonra: bu karede alınan yol kesilmeden bakılır
            BolgeYazilari();
            oncekiStorky = leylek.Merkez;
            vurusNabzi = Mathf.MoveTowards(vurusNabzi, 0f, 5f * dt);
            topGorseli.localScale = gorselOlcegi * (1f + 0.14f * vurusNabzi);
            GolgeleriGuncelle();
            SesCalar.Ayarla(tekerSesi, SesAdi.MaketTeker, oynaniyor && maketDonusu <= 0f ? 1f : 0f, 1f, 12f);
        }
        else SesCalar.Sustur(tekerSesi);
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
    }

    // Görünmez duvar ve yerden sekme (LeylekHareket'in o karedeki hareketinden sonra)
    float DuvarZ => kaleCizgisi - penaltiMesafesi + duvarIleri;

    void SinirlariUygula(float dt)
    {
        LeylekHareket.Durum d = leylek.AnlikDurum;
        Vector3 yer = leylek.transform.position - merkez;

        // duvar yalnızca Storky'ye: konumu kesilir, ileri bakıyorsa yumuşakça yavaşlar ve duvar boyunca kayar
        if (yer.z > DuvarZ)
        {
            yer.z = DuvarZ;
            leylek.transform.position = merkez + yer;
            if (d == LeylekHareket.Durum.Ucus && leylek.surucu == null && Mathf.Cos(leylek.Yaw * Mathf.Deg2Rad) > 0f) Surdur(Surus.Yavasla);
        }
        if (d != LeylekHareket.Durum.Ucus || leylek.surucu != null) return;

        // sert alçalışta yere değmeden önce seker; yumuşak alçalışta çimin üstünde tutulur (frendeyken konabilir)
        float dikey = leylek.DikeyHiz;
        if (dikey < -sekmeDususHizi && yer.y + dikey * 2f * Mathf.Min(dt, 0.05f) < yerPayi)
        {
            Surdur(Surus.Sek);
            SesCalar.CalYer(SesAdi.TopSekme, leylek.Merkez, 60f, 0.6f);
        }
        else if (yer.y < yerPayi && !leylek.Frenliyor)
        {
            yer.y = yerPayi;
            leylek.transform.position = merkez + yer;
        }
    }

    void Surdur(Surus yeni)
    {
        surus = yeni;
        leylek.surucu = this;
    }

    void SurucuyuBirak()
    {
        if (leylek != null && ReferenceEquals(leylek.surucu, this)) leylek.surucu = null;
    }

    public void Sur(float dt, ref Vector3 konum, ref float yaw, ref float pitch, ref float yatis, ref float hiz)
    {
        if (surus == Surus.Tut)
        {
            pitch = yatis = 0f;
            hiz = baslangicHizi;
            return;
        }

        if (surus == Surus.Sek)
        {
            pitch = Mathf.Max(pitch, sekmeBurnu);
            hiz = Mathf.Max(hiz * sekmeHizOrani, sekmeSonrasiEnAzHiz);
            konum = IcerideTut(konum + Quaternion.Euler(-pitch, yaw, 0f) * Vector3.forward * (hiz * dt));
            SurucuyuBirak();        // tek kare: uçuş yukarı bakan burunla sürer
            return;
        }

        // duvarda: çubuk yine döndürür; duvardan uzağa dönünce uçuş geri verilir
        KendiDonusu(dt, ref yaw, ref yatis);
        pitch = Mathf.MoveTowards(pitch, 0f, 90f * dt);
        hiz = Mathf.MoveTowards(hiz, duvarHizi, duvarFreni * dt);
        Vector3 ileri = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
        konum += ileri * (hiz * dt);
        konum.y = Mathf.MoveTowards(konum.y, Mathf.Max(konum.y, merkez.y + duvarYuksekligi), 3f * dt);
        konum = IcerideTut(konum);
        if (!vuruldu && !Bitti && ileri.z <= 0f) SurucuyuBirak();
    }

    // Sürülen Storky sahadan ve görünmez duvardan taşmaz, çimin altına inmez
    Vector3 IcerideTut(Vector3 konum)
    {
        Vector3 p = konum - merkez;
        p.x = Mathf.Clamp(p.x, 1f - yariEn, yariEn - 1f);
        p.y = Mathf.Clamp(p.y, yerPayi, tavanYuksekligi - 1.5f);
        p.z = Mathf.Clamp(p.z, 1f - yariBoy, DuvarZ);
        return merkez + p;
    }

    // Vuruştan önce: topa doğru uçarken o anki hız hangi kademede
    void HizGoster()
    {
        int kademe = 0;
        LeylekHareket.Durum d = leylek.AnlikDurum;
        if (d == LeylekHareket.Durum.Ucus || d == LeylekHareket.Durum.Kalkis)
        {
            Vector3 topa = rb.position - leylek.Merkez;
            topa.y = 0f;
            if (Vector3.Dot(Quaternion.Euler(0f, leylek.Yaw, 0f) * Vector3.forward, topa) > 0f) kademe = HizKademesi(Mathf.Abs(leylek.Hiz));
        }
        if (kademe == gosterilenHiz) return;
        HedefYaz(kademe);
        ekran.HedefSesiniYut();      // hız yazısı yeni hedef değildir
    }

    int HizKademesi(float hiz) => hiz >= golEsikleri.y ? 3 : hiz >= golEsikleri.x ? 2 : 1;

    // Vuruş: Storky'nin bu karede aldığı yol topa değdi mi
    void VurusDenetle()
    {
        Vector3 simdi = leylek.Merkez, yol = simdi - oncekiStorky, topYeri = rb.position;
        float yolKare = yol.sqrMagnitude;
        if (yolKare < 1e-6f || yolKare > 25f) return;        // duruyor ya da ışınlandı
        if (Vector3.Dot(yol, topYeri - oncekiStorky) <= 0f) return;     // uzaklaşıyor
        if (yol.z <= 0f) return;    // duvardan dönerken topa önden değmek atışı yakmaz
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

        // çeşit: 0-1 zayıf, 2-3 orta, 4-5 güçlü (ekrandaki 1, 2, 3 hız kademeleri)
        SesCalar.Cal(SesAdi.TopVurus, cesit: (HizKademesi(hiz) - 1) * 2 + Random.Range(0, 2));

        // kamera Storky'den ayrılır, topun kaleye gidişini gösterir
        Vector3 nokta = PenaltiNoktasi();
        kamera.SahneyeGec(nokta + izlemeYeri, merkez + new Vector3(0f, 0f, kaleCizgisi) + izlemeHedefi, izlemeGorusAcisi);

        vuruldu = true;
        vurusHizi = hiz;
        vurusGecen = 0f;
        vurusNabzi = Mathf.InverseLerp(4f, 30f, guc);
        ekran.HedefVer(hedefAnahtarlari[0], null, atis, atisSayisi);
        ekran.HedefSesiniYut();
    }

    void Sonuclandir(Sonuc sonuc)
    {
        if (!oynaniyor || sonucBekleme > 0f) return;
        sonucBekleme = sonucSuresi;

        if (sonuc == Sonuc.Gol)
        {
            int kazanc = HizKademesi(vurusHizi) * vurusBolgesi;
            golOldu = true;
            SesCalar.Cal(SesAdi.SeyirciAlkis, kazanc >= 6 ? 1f : 0.75f, gecikme: 0.2f);
            Puan += kazanc;
            ekran.PuanVer("mini.3.sayac", Puan.ToString());
            string yazi = vurusBolgesi == 3 ? "mini.3.kose" : vurusBolgesi == 2 ? "mini.3.serit" : "mini.3.gol";
            ekran.Buyuk(string.Format(Metinler.Al(yazi), kazanc), sonucSuresi);
            if (omar != null) omar.Oynat("Sevinc");
            OmarSoyle(vurusBolgesi == 3 ? "mini.3.omar.kose" : kazanc >= 6 ? "mini.3.omar.gol3" : golSozu++ % 2 == 0 ? "mini.3.omar.gol1" : "mini.3.omar.gol2");
        }
        else if (sonuc == Sonuc.Kurtaris)
        {
            SesCalar.Cal(SesAdi.Olmadi, gecikme: 0.3f);      // maket sesinin ardından
            ekran.Buyuk(Metinler.Al("mini.3.kurtaris"), sonucSuresi);
            if (omar != null) omar.Oynat("Donakalma");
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

    // Kaleci maketi: kızağın ucu direğe değince geri döner; top çarpınca geriye yaslanıp sallanır
    float MaketSiniri => kaleYariEn - 1.55f * maketOlcegi - 0.3f;

    void MaketGuncelle(float dt)
    {
        maketX += maketYonu * maketHizi * dt;
        maketDonusu -= dt;
        if (Mathf.Abs(maketX) >= MaketSiniri)
        {
            maketDonusu = maketDurusu;
            maketYonu = -Mathf.Sign(maketX);
            maketX = Mathf.Clamp(maketX, -MaketSiniri, MaketSiniri);
        }
        sallanmaHizi += (-90f * sallanma - 5f * sallanmaHizi) * dt;
        sallanma += sallanmaHizi * dt;
        maket.SetPositionAndRotation(merkez + new Vector3(maketX, 0f, kaleCizgisi - maketOnu), Quaternion.Euler(0f, 180f, 0f) * Quaternion.Euler(sallanma, 0f, 0f));
    }

    // Top maketin gövdesine ya da kollarına değerse geri seker
    void MaketTemasi(Vector3 p)
    {
        float s = maketOlcegi, z = kaleCizgisi - maketOnu;
        float uzak = Mathf.Min(KutuyaUzaklik(p, new Vector3(maketX - maketGovdesi.x * s, 0f, z), new Vector3(maketX + maketGovdesi.x * s, maketGovdesi.y * s, z)),
            KutuyaUzaklik(p, new Vector3(maketX - maketKollari.x * s, maketKollari.y * s, z), new Vector3(maketX + maketKollari.x * s, maketKollari.z * s, z)));
        if (uzak > topYaricapi) return;

        kaleciDegdi = true;
        SesCalar.CalYer(SesAdi.MaketVurus, rb.position, 160f);
        Vector3 v = rb.linearVelocity;
        sallanmaHizi = -Mathf.Clamp(v.magnitude * 3.5f, 40f, 150f);
        rb.linearVelocity = new Vector3(v.x * 0.4f + (p.x >= maketX ? 3f : -3f), Mathf.Abs(v.y) * 0.3f + 3f, -Mathf.Max(5f, Mathf.Abs(v.z) * 0.4f));
        Sonuclandir(Sonuc.Kurtaris);
    }

    static float KutuyaUzaklik(Vector3 p, Vector3 enAz, Vector3 enCok) => Vector3.Distance(p, Vector3.Max(enAz, Vector3.Min(enCok, p)));

    // Top fiziği: yer çekimi, yuvarlanma sürtünmesi, gol ve kaleci
    void FixedUpdate()
    {
        if (!kuruldu || rb == null) return;
        Vector3 p = rb.position - merkez, v = rb.linearVelocity;
        rb.AddForce(Vector3.down * topYercekimi, ForceMode.Acceleration);
        if (p.y < topYaricapi + 0.2f) rb.AddForce(new Vector3(-v.x, 0f, -v.z) * topSurtunmesi, ForceMode.Acceleration);
        if (!oynaniyor || !vuruldu || sonucBekleme > 0f) return;

        if (p.z > kaleCizgisi + 0.2f && p.z < kaleCizgisi + kaleDerinligi + 0.5f && Mathf.Abs(p.x) < kaleYariEn && p.y < kaleYuksekligi)
        {
            vurusBolgesi = Bolge(p, v);
            Sonuclandir(Sonuc.Gol);
        }
        else if (!kaleciDegdi) MaketTemasi(p);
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

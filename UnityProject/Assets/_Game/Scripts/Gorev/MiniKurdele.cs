using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Ribbon Snake (Sunny Lagoon): eski telefonlardaki yılan oyunu. Storky kare alanda, sabit yükseklikte oyunun kendi dönüşüyle uçar (surucu);
// R2 hızlandırır. Arkasındaki kurdele her elmada uzar; beş elmada bir 4 saniyelik altın elma (3 puan) çıkar. Kurdeleye ya da kenara değince oyun biter.
// Dönüş bu oyunda biraz daha hassastır; kenar uyarısı yalnızca sınıra yakın ve dışarı doğru uçarken yumuşakça belirir.
public class MiniKurdele : MiniOyun, LeylekHareket.ISurucu
{
    // Alan
    [Header("Alan")]
    [SerializeField] Vector3 merkezYeri = new Vector3(592f, 0f, -1010f);
    [SerializeField] Vector3 adaYeri = new Vector3(592f, 0f, -692f);
    [SerializeField] float ucusYuksekligi = 14f;
    [Tooltip("Kare alanın yarı kenarı (m).")]
    [SerializeField] float yariKenar = 35f;
    [Tooltip("Bu yarıçapta denizden yüksek yüzey olmamalı; varsa alan adadan uzaklaştırılır.")]
    [SerializeField] float bosYaricap = 75f;
    [SerializeField] int kenarSamandirasi = 7;

    // Uçuş
    [Header("Uçuş")]
    [SerializeField] float baslangicHizi = 15f;
    [SerializeField] float elmaHizArtisi = 0.3f;
    [SerializeField] float enCokHiz = 22f;
    [Tooltip("R2 basılıyken hız çarpanı ve o hıza geçiş (çarpan/sn).")]
    [SerializeField] float itmeCarpani = 1.55f, itmeGecisi = 2.2f;
    [Tooltip("Dönüş hassasiyeti: oyunun kendi dönüşünün (çubuk ve Air Roll) katı; yalnızca bu oyunda.")]
    [SerializeField] float donusCarpani = 1.25f;

    // Sınır uyarısı
    [Header("Sınır uyarısı")]
    [Tooltip("Uyarının başladığı ve tam güce çıktığı sınıra uzaklık (m).")]
    [SerializeField] Vector2 uyariMesafesi = new Vector2(6f, 2f);
    [Tooltip("En güçlü hâlinde ekran kızarması ve sınır çizgisinin kırmızıya kayması (0-1).")]
    [SerializeField, Range(0f, 1f)] float uyariKizarmasi = 0.4f, uyariRengi = 0.7f;
    [Tooltip("Uyarının belirme ve kaybolma hızı (1/sn).")]
    [SerializeField] float uyariBelirme = 2.5f, uyariSonme = 5f;

    // Kurdele ve elma
    [Header("Kurdele ve elma")]
    [SerializeField] float ilkUzunluk = 18f;
    [SerializeField] float elmaUzamasi = 14f;
    [SerializeField] float kurdeleEni = 2.4f;
    [Tooltip("Başın bu kadar arkası çarpma sayılmaz (m).")]
    [SerializeField] float basBosluk = 9f;
    [SerializeField] float carpmaUzakligi = 1.35f;
    [SerializeField] float elmaAlmaUzakligi = 2.8f;
    [SerializeField] float elmaBoyu = 1.5f;
    [Tooltip("Kaç elmada bir altın elma çıkar, kaç saniye durur, kaç puandır.")]
    [SerializeField] int altinAraligi = 5;
    [SerializeField] float altinSuresi = 4f;
    [SerializeField] int altinPuani = 3;

    // Kamera
    [Header("Kamera")]
    [SerializeField] float kameraEgimi = 46f;
    [SerializeField] float kameraUzakligi = 40f;
    [SerializeField] float kameraGorusu = 56f;
    [SerializeField] float kameraYumusakligi = 3.5f;
    [Tooltip("Tepeden seçilsin diye Storky'nin görünüşü bu kadar büyür.")]
    [SerializeField] float storkyBoyu = 2f;
    [Tooltip("Kameranın baktığı yerin alan ortasına kayma oranı.")]
    [SerializeField, Range(0f, 1f)] float merkezAgirligi = 0.18f;

    // Sabitler
    const int kapasite = 4096;
    const float ornekAraligi = 0.5f, cizimBasi = 1f, seritBoyu = 1.5f, govdeYuksekligi = 0.55f, denizEsigi = 1.5f, ipucuSuresi = 9f;
    static readonly int idRenk = Shader.PropertyToID("_Renk");
    static readonly Color kirmizi = new Color(0.90f, 0.12f, 0.10f), sari = new Color(1f, 0.72f, 0.05f);
    static readonly Color halkaRengi = new Color(1f, 0.55f, 0.10f), haleRengi = new Color(1f, 0.85f, 0.25f), altinRengi = new Color(1f, 0.78f, 0.12f);

    // Yol (baş geçmişi) ve o anki kurdele
    readonly Vector3[] iz = new Vector3[kapasite];
    readonly float[] izMesafe = new float[kapasite];
    int son = -1, adet;
    float toplamYol, uzunluk, hedefUzunluk;
    readonly List<Vector3> serit = new List<Vector3>(1024);
    readonly List<float> yay = new List<float>(1024);

    // Çizim
    Mesh kurdeleMesh, sinirMesh, haleMesh;
    readonly MeshRenderer[] sinirlar = new MeshRenderer[4];
    readonly List<Vector3> kose = new List<Vector3>(8192);
    readonly List<int> ucgenKirmizi = new List<int>(16384), ucgenSari = new List<int>(16384);
    MeshRenderer haleCizici, altinHalesi;
    MaterialPropertyBlock boya;

    // Durum
    Transform model;
    Vector3 modelOlcegi;
    Vector3 merkez, tutulan, elmaYeri, bakilan, donusYeri;
    Transform elma, altin;
    Vector3 altinYeri;
    float altinBitis = -1f, itme = 1f;
    int elmaSayisi;
    float donusYonu, kameraYaw, hiz, oynananSure, carpmaAni;
    bool kuruldu, oynaniyor, carpti;
    string puanYazisi = "0";
    AudioSource ipSesi;
    float ipHedefi, uyari;

    // Kurulum
    public override void Kur()
    {
        donusYeri = leylek.transform.position;
        donusYonu = leylek.Yaw;
        boya = new MaterialPropertyBlock();

        merkez = merkezYeri;
        Vector3 uzaga = merkezYeri - adaYeri;
        uzaga.y = 0f;
        uzaga.Normalize();
        for (int i = 0; i < 12 && !DenizBos(merkez); i++) merkez += uzaga * 40f;
        merkez.y = ucusYuksekligi;

        SinirKur();
        KurdeleKur();

        Vector3 baslangic = merkez - Vector3.forward * (yariKenar * 0.6f);
        for (float d = 30f; d >= 0f; d -= ornekAraligi) NoktaEkle(baslangic - Vector3.forward * d);
        uzunluk = hedefUzunluk = ilkUzunluk;
        hiz = baslangicHizi;
        tutulan = baslangic;

        giris.dikeyKapali = true;
        leylek.HavayaKoy(baslangic, 0f, hiz);
        leylek.surucu = this;
        kuruldu = true;
        ipSesi = SesCalar.Dongu(SesAdi.IpUyari, transform);

        model = leylek.GetComponentInChildren<Animator>().transform;
        modelOlcegi = model.localScale;
        model.localScale = modelOlcegi * storkyBoyu;

        SeritTopla();
        ElmaKur();
        KurdeleCiz();
        kameraYaw = 0f;
        KameraGuncelle(0f, true);
        ekran.PuanVer("mini.2.sayac", "");
        ekran.PuanVer("mini.2.sayac", puanYazisi);
    }

    public override void Basla() => oynaniyor = true;

    public override void Topla()
    {
        if (!kuruldu) return;
        kuruldu = oynaniyor = false;
        SesCalar.Sustur(ipSesi);
        if (model != null) model.localScale = modelOlcegi;
        if (leylek != null && ReferenceEquals(leylek.surucu, this)) leylek.surucu = null;
        if (giris != null) giris.dikeyKapali = false;
        if (kamera != null) kamera.SahnedenCik(true);
        if (ekran != null)
        {
            ekran.HedefVer(null, null);
            ekran.IpucuVer(null);
            ekran.PuanVer(null, null);
            ekran.KenarVer(0f);
        }
        // yarıda bırakıldıysa Storky açık denizin üstünde kalmasın: geldiği yere döner
        if (leylek != null && gameObject.scene.isLoaded && Yatay(leylek.transform.position - merkez) < 200f)
        {
            leylek.Yerlestir(donusYeri, donusYonu);
            if (kamera != null) kamera.IsinlanmayaUy(donusYonu);
        }
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        if (kurdeleMesh != null) Destroy(kurdeleMesh);
        if (sinirMesh != null) Destroy(sinirMesh);
        if (haleMesh != null) Destroy(haleMesh);
    }

    bool DenizBos(Vector3 m)
    {
        for (int halka = 0; halka <= 4; halka++)
        {
            int n = halka == 0 ? 1 : halka * 8;
            for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2f / n, u = bosYaricap * halka / 4f;
                if (Zemin(m.x + Mathf.Sin(a) * u, m.z + Mathf.Cos(a) * u).y > denizEsigi) return false;
            }
        }
        return true;
    }

    // Alan sınırı: havada yanan kare, denizde şamandıra sırası
    void SinirKur()
    {
        const float kalinlik = 0.55f;
        sinirMesh = Kutu();
        for (int k = 0; k < 4; k++)
        {
            Quaternion yon = Quaternion.Euler(0f, k * 90f, 0f);
            Vector3 orta = merkez + yon * Vector3.forward * yariKenar;
            sinirlar[k] = Parca("Sinir", sinirMesh, orta + Vector3.up * govdeYuksekligi, yon);
            sinirlar[k].transform.localScale = new Vector3(yariKenar * 2f + kalinlik, kalinlik, kalinlik);
            Boya(sinirlar[k], halkaRengi, 0);
            for (int i = 0; i < kenarSamandirasi; i++)
            {
                Vector3 p = orta + yon * Vector3.right * Mathf.Lerp(-yariKenar, yariKenar, i / (float)kenarSamandirasi);
                p.y = 0.1f;
                CarpismaKapat(koy(i % 2 == 0 ? "SamandiraKirmizi01" : "SamandiraSari01", p, k * 90f));
            }
        }
    }

    // Birim küp (çarpışmasız)
    static Mesh Kutu()
    {
        var k = new Vector3[8];
        for (int i = 0; i < 8; i++) k[i] = new Vector3((i & 1) - 0.5f, (i >> 1 & 1) - 0.5f, (i >> 2 & 1) - 0.5f);
        var m = new Mesh { name = "Kutu", vertices = k };
        m.triangles = new[] { 0, 2, 3, 0, 3, 1, 4, 5, 7, 4, 7, 6, 0, 4, 6, 0, 6, 2, 1, 3, 7, 1, 7, 5, 2, 6, 7, 2, 7, 3, 0, 1, 5, 0, 5, 4 };
        m.RecalculateBounds();
        return m;
    }

    // Kenara uzaklık: içeride artı
    float KenaraUzaklik(Vector3 p) => yariKenar - Mathf.Max(Mathf.Abs(p.x - merkez.x), Mathf.Abs(p.z - merkez.z));

    void KurdeleKur()
    {
        kurdeleMesh = new Mesh { name = "Kurdele" };
        kurdeleMesh.MarkDynamic();
        MeshRenderer r = Parca("Kurdele", kurdeleMesh, Vector3.zero, Quaternion.identity);
        r.sharedMaterials = new[] { halkaMalzemesi, halkaMalzemesi };
        Boya(r, kirmizi, 0);
        Boya(r, sari, 1);
    }

    void ElmaKur()
    {
        elmaYeri = merkez + new Vector3(0f, govdeYuksekligi, yariKenar * 0.35f);
        GameObject g = koy("DevElma01", elmaYeri, 0f);
        CarpismaKapat(g);
        elma = g.transform;
        elma.localScale *= elmaBoyu;
        haleMesh = MatematikParkuru.HalkaKur(2.4f, 0.2f);
        haleCizici = Parca("ElmaHalesi", haleMesh, elmaYeri, Quaternion.Euler(90f, 0f, 0f));

        // Altın elma: aynı model, parlayan altın renkte; sırası gelince açılır
        g = koy("DevElma01", elmaYeri, 0f);
        CarpismaKapat(g);
        altin = g.transform;
        altin.localScale *= elmaBoyu * 1.15f;
        foreach (MeshRenderer r in g.GetComponentsInChildren<MeshRenderer>())
        {
            var hepsi = new Material[r.sharedMaterials.Length];
            for (int i = 0; i < hepsi.Length; i++) hepsi[i] = halkaMalzemesi;
            r.sharedMaterials = hepsi;
            boya.SetColor(idRenk, altinRengi);
            r.SetPropertyBlock(boya);
        }
        altinHalesi = Parca("AltinHalesi", haleMesh, elmaYeri, Quaternion.Euler(90f, 0f, 0f));
        AltinKapat();
    }

    MeshRenderer Parca(string ad, Mesh mesh, Vector3 konum, Quaternion yon)
    {
        var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
        g.transform.SetParent(transform, false);
        g.transform.SetPositionAndRotation(konum, yon);
        g.GetComponent<MeshFilter>().sharedMesh = mesh;
        var r = g.GetComponent<MeshRenderer>();
        r.sharedMaterial = halkaMalzemesi;
        r.shadowCastingMode = ShadowCastingMode.Off;
        return r;
    }

    void Boya(MeshRenderer r, Color renk, int sira)
    {
        boya.SetColor(idRenk, renk);
        r.SetPropertyBlock(boya, sira);
    }

    static void CarpismaKapat(GameObject g)
    {
        foreach (Collider c in g.GetComponentsInChildren<Collider>()) c.enabled = false;
    }

    // Sürüş: geri sayımda ve kazadan sonra yerinde tutulur
    public void Sur(float dt, ref Vector3 konum, ref float yaw, ref float pitch, ref float yatis, ref float ucusHizi)
    {
        float yatisHedefi = 0f;
        ucusHizi = hiz;
        pitch = 0f;
        if (oynaniyor)
        {
            float oncekiYaw = yaw;
            KendiDonusu(dt, ref yaw, ref yatis);
            yaw = oncekiYaw + (yaw - oncekiYaw) * donusCarpani;
            itme = Mathf.MoveTowards(itme, giris.Itme ? itmeCarpani : 1f, itmeGecisi * dt);
            ucusHizi = hiz * itme;
            konum += Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * (ucusHizi * dt);
            konum.y = merkez.y;
            return;
        }
        {
            konum = tutulan;
            if (carpti) yatisHedefi = Mathf.Sin(Time.time * 14f) * 35f * Mathf.Clamp01(1f - (Time.time - carpmaAni));
        }
        konum.y = merkez.y;
        yatis = Mathf.MoveTowards(yatis, yatisHedefi, 220f * dt);
    }

    // Akış (LeylekHareket'ten sonra, kameradan önce)
    void LateUpdate()
    {
        if (!kuruldu) return;
        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        if (dt > 0f)
        {
            if (oynaniyor) Oyna(dt);
            else SeritTopla();
            KurdeleCiz();
            ElmaCanlandir(dt);
        }
        KameraGuncelle(dt, false);
        EkranGuncelle();
        if (Time.deltaTime > 0f) SesCalar.Ayarla(ipSesi, SesAdi.IpUyari, oynaniyor ? ipHedefi : 0f);
        else SesCalar.Sustur(ipSesi);
    }

    void Oyna(float dt)
    {
        oynananSure += dt;
        Vector3 bas = leylek.transform.position;
        if (Yatay(bas - iz[son]) >= ornekAraligi) NoktaEkle(bas);
        // uzarken kuyruk yerinde kalır; kurdele birden uzayıp Storky'nin üstünde belirmez
        uzunluk = Mathf.MoveTowards(uzunluk, hedefUzunluk, hiz * itme * dt);
        SeritTopla();

        if (Yatay(bas - elmaYeri) < elmaAlmaUzakligi) ElmaAlindi(false);
        if (AltinVar && Yatay(bas - altinYeri) < elmaAlmaUzakligi) ElmaAlindi(true);
        if (altinBitis > 0f && oynananSure >= altinBitis) AltinKapat();

        if (KenaraUzaklik(bas) < 0.8f) Bit("mini.2.sinir");
        else if (KurdeleUzakligi(bas, basBosluk) < carpmaUzakligi) Bit("mini.2.kurdele");
    }

    void Bit(string neden)
    {
        oynaniyor = false;
        carpti = true;
        carpmaAni = Time.time;
        tutulan = leylek.transform.position;
        SesCalar.Cal(neden == "mini.2.kurdele" ? SesAdi.KurdeleDegme : SesAdi.Carpma);
        Bitti = true;
        ekran.Buyuk(Metinler.Al(neden), 1.4f);
        ekran.HedefVer(null, null);
        ekran.KenarVer(0.9f);
    }

    // Elma
    bool AltinVar => altinBitis > 0f;

    void ElmaAlindi(bool altinMi)
    {
        elmaSayisi++;
        SesCalar.Cal(SesAdi.ElmaIsirik);
        if (altinMi) SesCalar.Cal(SesAdi.Parilti);
        else SesCalar.Cal(SesAdi.Topla, perde: HalkaYolu.ArtArdaPerde());
        Puan += altinMi ? altinPuani : 1;
        puanYazisi = Puan.ToString();
        hiz = Mathf.Min(baslangicHizi + elmaSayisi * elmaHizArtisi, enCokHiz);
        hedefUzunluk = Mathf.Min(ilkUzunluk + elmaSayisi * elmaUzamasi, (kapasite - 8) * ornekAraligi);
        if (altinMi)
        {
            ekran.Buyuk(Metinler.Al("mini.2.altin"), 1f);
            AltinKapat();
            return;
        }
        ElmaTasi();
        if (elmaSayisi % altinAraligi == 0 && !AltinVar) AltinCikar();
        else ekran.Buyuk("+1", 0.5f);
    }

    void ElmaTasi() => elmaYeri = BosYer(22f) + Vector3.up * govdeYuksekligi;

    // Altın elma uzakta çıkar: yetişmek için hızlanmak gerekir
    void AltinCikar()
    {
        altinYeri = BosYer(38f) + Vector3.up * govdeYuksekligi;
        altinBitis = oynananSure + altinSuresi;
        altin.gameObject.SetActive(true);
        altinHalesi.gameObject.SetActive(true);
        ekran.Buyuk(Metinler.Al("mini.2.altinCikti"), 1f);
    }

    void AltinKapat()
    {
        altinBitis = -1f;
        altin.gameObject.SetActive(false);
        altinHalesi.gameObject.SetActive(false);
    }

    // Kurdelenin üstünde, Storky'nin dibinde ve öteki elmada çıkmaz; uygun yer bulunamazsa denenenlerin en iyisi
    Vector3 BosYer(float uzaklik)
    {
        Vector3 bas = leylek.transform.position, enIyi = merkez;
        float enIyiDeger = -1f, yari = yariKenar - 5f;
        for (int i = 0; i < 80 && enIyiDeger < 1f; i++)
        {
            Vector3 p = merkez + new Vector3(Random.Range(-yari, yari), 0f, Random.Range(-yari, yari));
            float deger = Mathf.Min(KurdeleUzakligi(p, 0f) / 5f, Yatay(p - bas) / uzaklik, Yatay(p - elmaYeri) / 9f);
            if (deger <= enIyiDeger) continue;
            enIyiDeger = deger;
            enIyi = p;
        }
        return enIyi;
    }

    void ElmaCanlandir(float dt)
    {
        elma.position = elmaYeri + Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.25f);
        elma.Rotate(0f, 90f * dt, 0f, Space.World);
        float nabiz = Mathf.Sin(Time.time * 5f);
        haleCizici.transform.position = elmaYeri - Vector3.up * 1.1f;
        haleCizici.transform.localScale = Vector3.one * (1f + 0.15f * nabiz);
        Boya(haleCizici, haleRengi * (1.2f + 0.3f * nabiz), 0);
        if (!AltinVar) return;

        // süre azaldıkça halkası daralır, son saniyede yanıp söner
        float kalan = Mathf.Clamp01((altinBitis - oynananSure) / altinSuresi);
        altin.position = altinYeri + Vector3.up * (0.3f + Mathf.Sin(Time.time * 5f) * 0.3f);
        altin.Rotate(0f, 220f * dt, 0f, Space.World);
        altin.gameObject.SetActive(kalan > 0.25f || Mathf.Repeat(Time.time * 8f, 1f) > 0.35f);
        altinHalesi.transform.position = altinYeri - Vector3.up * 1.1f;
        altinHalesi.transform.localScale = Vector3.one * (0.6f + 1.6f * kalan);
        Boya(altinHalesi, altinRengi * 1.6f, 0);
    }

    // Kurdele
    void NoktaEkle(Vector3 p)
    {
        if (adet > 0) toplamYol += Vector3.Distance(p, iz[son]);
        son = (son + 1) % kapasite;
        iz[son] = p;
        izMesafe[son] = toplamYol;
        adet = Mathf.Min(adet + 1, kapasite);
    }

    // Baştan geriye, o anki uzunluk kadar
    void SeritTopla()
    {
        serit.Clear();
        yay.Clear();
        Vector3 once = leylek.transform.position;
        float gecen = 0f;
        serit.Add(once);
        yay.Add(0f);
        for (int i = 0; i < adet && gecen < uzunluk; i++)
        {
            Vector3 p = iz[(son - i + kapasite) % kapasite];
            float d = Vector3.Distance(once, p);
            if (d < 0.01f) continue;
            if (gecen + d > uzunluk)
            {
                p = Vector3.Lerp(once, p, (uzunluk - gecen) / d);
                d = uzunluk - gecen;
            }
            gecen += d;
            serit.Add(p);
            yay.Add(gecen);
            once = p;
        }
    }

    // Noktanın kurdeleye yatay uzaklığı; baştan enAzYay metrelik bölüm sayılmaz
    float KurdeleUzakligi(Vector3 p, float enAzYay)
    {
        float enAz = float.MaxValue;
        var q = new Vector2(p.x, p.z);
        for (int i = 0; i + 1 < serit.Count; i++)
        {
            if (yay[i] < enAzYay) continue;
            var a = new Vector2(serit[i].x, serit[i].z);
            Vector2 d = new Vector2(serit[i + 1].x, serit[i + 1].z) - a;
            float t = Mathf.Clamp01(Vector2.Dot(q - a, d) / Mathf.Max(0.0001f, d.sqrMagnitude));
            enAz = Mathf.Min(enAz, (q - a - d * t).sqrMagnitude);
        }
        return enAz == float.MaxValue ? enAz : Mathf.Sqrt(enAz);
    }

    // Yatık, geniş bir bant (yukarıdan okunsun) ve iki kenarında ince kıvrım; sarı-kırmızı parçalar yolun üstünde sabit durur
    void KurdeleCiz()
    {
        kose.Clear();
        ucgenKirmizi.Clear();
        ucgenSari.Clear();
        float basYolu = toplamYol + Vector3.Distance(serit[0], iz[son]);
        for (int i = 0; i + 1 < serit.Count; i++)
        {
            float a0 = yay[i], a1 = yay[i + 1];
            if (a1 <= cizimBasi) continue;
            Vector3 p0 = serit[i], p1 = serit[i + 1], yan0 = Yan(i), yan1 = Yan(i + 1);
            if (a0 < cizimBasi)
            {
                p0 = Vector3.Lerp(p0, p1, (cizimBasi - a0) / (a1 - a0));
                a0 = cizimBasi;
            }
            List<int> u = ((int)((basYolu - (a0 + a1) * 0.5f) / seritBoyu) & 1) == 0 ? ucgenKirmizi : ucgenSari;

            Kesit(p0, yan0, a0, basYolu - a0, out Vector3 sol0, out Vector3 sag0);
            Kesit(p1, yan1, a1, basYolu - a1, out Vector3 sol1, out Vector3 sag1);
            IkiYuzlu(u, sol0, sag0, sag1, sol1);
            Vector3 kivrim = Vector3.up * 0.45f;
            IkiYuzlu(u, sol0, sol0 + kivrim, sol1 + kivrim, sol1);
            IkiYuzlu(u, sag0, sag0 + kivrim, sag1 + kivrim, sag1);
        }
        kurdeleMesh.Clear();
        kurdeleMesh.SetVertices(kose);
        kurdeleMesh.subMeshCount = 2;
        kurdeleMesh.SetTriangles(ucgenKirmizi, 0);
        kurdeleMesh.SetTriangles(ucgenSari, 1);
    }

    // Noktadaki yan yön: iki komşunun ortalaması, dönüşte parçalar arası açılmasın
    Vector3 Yan(int i)
    {
        Vector3 yon = serit[Mathf.Min(i + 1, serit.Count - 1)] - serit[Mathf.Max(i - 1, 0)];
        var yan = new Vector3(-yon.z, 0f, yon.x);
        return yan.sqrMagnitude < 1e-6f ? Vector3.right : yan.normalized;
    }

    void Kesit(Vector3 p, Vector3 yan, float a, float yol, out Vector3 sol, out Vector3 sag)
    {
        // başta ve kuyrukta incelir, boyunca hafif dalgalanır
        float en = kurdeleEni * Mathf.Clamp01(0.3f + (a - cizimBasi) / 3f) * Mathf.Clamp01(0.3f + (uzunluk - a) / 3f);
        float egim = Mathf.Sin(yol * 0.55f + Time.time * 4f) * 0.22f;
        Vector3 orta = p + Vector3.up * (govdeYuksekligi + Mathf.Sin(yol * 0.7f + Time.time * 5f) * 0.18f);
        Vector3 yari = (yan + Vector3.up * egim) * (en * 0.5f);
        sol = orta - yari;
        sag = orta + yari;
    }

    void IkiYuzlu(List<int> u, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        int n = kose.Count;
        kose.Add(a);
        kose.Add(b);
        kose.Add(c);
        kose.Add(d);
        u.Add(n); u.Add(n + 1); u.Add(n + 2);
        u.Add(n); u.Add(n + 2); u.Add(n + 3);
        u.Add(n); u.Add(n + 2); u.Add(n + 1);
        u.Add(n); u.Add(n + 3); u.Add(n + 2);
    }

    // Kamera: arkadan ve yukarıdan yumuşak takip
    void KameraGuncelle(float dt, bool hemen)
    {
        kameraYaw = Mathf.LerpAngle(kameraYaw, leylek.Yaw, hemen ? 1f : 1f - Mathf.Exp(-kameraYumusakligi * dt));
        Vector3 ileri = Quaternion.Euler(0f, kameraYaw, 0f) * Vector3.forward;
        Vector3 hedef = Vector3.Lerp(leylek.transform.position + ileri * 6f, merkez, merkezAgirligi);
        bakilan = Vector3.Lerp(bakilan, hedef, hemen ? 1f : 1f - Mathf.Exp(-6f * dt));
        Quaternion yon = Quaternion.Euler(kameraEgimi, kameraYaw, 0f);
        kamera.SahneyiTasi(bakilan - yon * Vector3.forward * kameraUzakligi, yon, kameraGorusu + (itme - 1f) * 12f, true);
    }

    // Ekran ve sınır uyarısı
    void EkranGuncelle()
    {
        // uçuş ipuçları (GorevYonetici) oyun sırasında görünmesin
        ekran.IpucuVer(!Bitti && oynananSure < ipucuSuresi ? "mini.2.ipucu" : null);
        if (Bitti) return;
        ekran.PuanVer("mini.2.sayac", puanYazisi);
        ekran.HedefVer(AltinVar ? "mini.2.hedefAltin" : "mini.2.hedef", (AltinVar ? altinYeri : elmaYeri) + Vector3.up * 2f);

        // sınıra yaklaşıp ona doğru uçarken ekran hafifçe kızarır ve sınır yumuşakça kırmızıya döner; içe dönünce söner
        Vector3 fark = leylek.transform.position - merkez;
        Vector3 ileri = Quaternion.Euler(0f, leylek.Yaw, 0f) * Vector3.forward;
        float tehlikeX = KenarTehlikesi(fark.x, ileri.x), tehlikeZ = KenarTehlikesi(fark.z, ileri.z);    // iki kenar ayrı: köşede de doğru
        float tehlike = Mathf.Max(tehlikeX, tehlikeZ);
        uyari = Mathf.MoveTowards(uyari, oynaniyor ? tehlike : 0f, (tehlike > uyari ? uyariBelirme : uyariSonme) * Time.deltaTime);
        ekran.KenarVer(oynaniyor ? uyari * uyariKizarmasi : 0f);
        ipHedefi = uyari;
        if (ipSesi != null && tehlike > 0f)     // sınırın olduğu kulak, Storky'nin yönüne göre
        {
            Vector3 disari = tehlikeX > tehlikeZ ? new Vector3(Mathf.Sign(fark.x), 0f, 0f) : new Vector3(0f, 0f, Mathf.Sign(fark.z));
            ipSesi.panStereo = Vector3.Dot(Quaternion.Euler(0f, leylek.Yaw, 0f) * Vector3.right, disari) >= 0f ? 0.7f : -0.7f;
        }
        Color renk = Color.Lerp(halkaRengi, kirmizi, uyari * uyariRengi) * 1.15f;
        foreach (MeshRenderer s in sinirlar) Boya(s, renk, 0);
    }

    // Bir eksendeki kenar: yakınlık × o kenara doğru yönelme (kenardan uzaklaşırken 0)
    float KenarTehlikesi(float fark, float ileri) =>
        Mathf.InverseLerp(uyariMesafesi.x, uyariMesafesi.y, yariKenar - Mathf.Abs(fark)) * Mathf.Clamp01(ileri * Mathf.Sign(fark) * 2f);

    static float Yatay(Vector3 v) => new Vector2(v.x, v.z).magnitude;
}

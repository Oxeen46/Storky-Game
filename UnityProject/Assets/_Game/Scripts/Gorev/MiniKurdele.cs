using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Ribbon Snake (Sunny Lagoon): eski telefonlardaki yılan oyunu. Storky sabit yükseklikte uçar (surucu), yalnızca döner;
// arkasındaki kurdele her elmada uzar. Kurdeleye ya da alan halkasına değince oyun biter, puan alınan elmadır.
public class MiniKurdele : MiniOyun, LeylekHareket.ISurucu
{
    // Alan
    [Header("Alan")]
    [SerializeField] Vector3 merkezYeri = new Vector3(592f, 0f, -1010f);
    [SerializeField] Vector3 adaYeri = new Vector3(592f, 0f, -692f);
    [SerializeField] float ucusYuksekligi = 14f;
    [SerializeField] float alanYaricapi = 55f;
    [Tooltip("Bu yarıçapta denizden yüksek yüzey olmamalı; varsa alan adadan uzaklaştırılır.")]
    [SerializeField] float bosYaricap = 75f;
    [SerializeField] int samandiraSayisi = 24;

    // Uçuş
    [Header("Uçuş")]
    [SerializeField] float baslangicHizi = 17f;
    [SerializeField] float elmaHizArtisi = 0.36f;
    [SerializeField] float enCokHiz = 26f;
    [Tooltip("Q/E ile keskin dönüş (derece/sn).")]
    [SerializeField] float keskinDonus = 150f;
    [Tooltip("A/D ile geniş dönüş (derece/sn).")]
    [SerializeField] float genisDonus = 65f;

    // Kurdele ve elma
    [Header("Kurdele ve elma")]
    [SerializeField] float ilkUzunluk = 18f;
    [SerializeField] float elmaUzamasi = 9f;
    [SerializeField] float kurdeleEni = 1.6f;
    [Tooltip("Başın bu kadar arkası çarpma sayılmaz (m).")]
    [SerializeField] float basBosluk = 6f;
    [SerializeField] float carpmaUzakligi = 0.8f;
    [SerializeField] float elmaAlmaUzakligi = 2.8f;
    [SerializeField] float elmaBoyu = 1.5f;

    // Kamera
    [Header("Kamera")]
    [SerializeField] float kameraEgimi = 55f;
    [SerializeField] float kameraUzakligi = 55f;
    [SerializeField] float kameraGorusu = 55f;
    [SerializeField] float kameraYumusakligi = 3.5f;
    [Tooltip("Tepeden seçilsin diye Storky'nin görünüşü bu kadar büyür.")]
    [SerializeField] float storkyBoyu = 2.4f;
    [Tooltip("Kameranın baktığı yerin alan ortasına kayma oranı.")]
    [SerializeField, Range(0f, 1f)] float merkezAgirligi = 0.3f;

    // Sabitler
    const int kapasite = 4096;
    const float ornekAraligi = 0.5f, cizimBasi = 1f, seritBoyu = 1.5f, govdeYuksekligi = 0.55f, denizEsigi = 1.5f, ipucuSuresi = 9f;
    static readonly int idRenk = Shader.PropertyToID("_Renk");
    static readonly Color kirmizi = new Color(0.90f, 0.12f, 0.10f), sari = new Color(1f, 0.72f, 0.05f);
    static readonly Color halkaRengi = new Color(1f, 0.55f, 0.10f), haleRengi = new Color(1f, 0.85f, 0.25f);

    // Yol (baş geçmişi) ve o anki kurdele
    readonly Vector3[] iz = new Vector3[kapasite];
    readonly float[] izMesafe = new float[kapasite];
    int son = -1, adet;
    float toplamYol, uzunluk, hedefUzunluk;
    readonly List<Vector3> serit = new List<Vector3>(1024);
    readonly List<float> yay = new List<float>(1024);

    // Çizim
    Mesh kurdeleMesh, sinirMesh, haleMesh;
    readonly List<Vector3> kose = new List<Vector3>(8192);
    readonly List<int> ucgenKirmizi = new List<int>(16384), ucgenSari = new List<int>(16384);
    MeshRenderer sinirCizici, haleCizici;
    MaterialPropertyBlock boya;

    // Durum
    Transform model;
    Vector3 modelOlcegi;
    Vector3 merkez, tutulan, elmaYeri, bakilan, donusYeri;
    Transform elma;
    float donusYonu, kameraYaw, hiz, oynananSure, carpmaAni;
    bool kuruldu, oynaniyor, carpti;
    string puanYazisi = "0";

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

        Vector3 baslangic = merkez - Vector3.forward * (alanYaricapi * 0.45f);
        for (float d = 30f; d >= 0f; d -= ornekAraligi) NoktaEkle(baslangic - Vector3.forward * d);
        uzunluk = hedefUzunluk = ilkUzunluk;
        hiz = baslangicHizi;
        tutulan = baslangic;

        giris.dikeyKapali = true;
        leylek.HavayaKoy(baslangic, 0f, hiz);
        leylek.surucu = this;
        kuruldu = true;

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

    // Alan sınırı: havada yanan halka, denizde şamandıra çemberi
    void SinirKur()
    {
        sinirMesh = MatematikParkuru.HalkaKur(alanYaricapi, 0.4f);
        sinirCizici = Parca("Sinir", sinirMesh, merkez + Vector3.up * govdeYuksekligi, Quaternion.Euler(90f, 0f, 0f));
        Boya(sinirCizici, halkaRengi, 0);

        for (int i = 0; i < samandiraSayisi; i++)
        {
            float a = i * 360f / samandiraSayisi;
            Vector3 p = merkez + Quaternion.Euler(0f, a, 0f) * Vector3.forward * alanYaricapi;
            p.y = 0.1f;
            CarpismaKapat(koy(i % 2 == 0 ? "SamandiraKirmizi01" : "SamandiraSari01", p, a));
        }
    }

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
        elmaYeri = merkez + new Vector3(0f, govdeYuksekligi, alanYaricapi * 0.3f);
        GameObject g = koy("DevElma01", elmaYeri, 0f);
        CarpismaKapat(g);
        elma = g.transform;
        elma.localScale *= elmaBoyu;
        haleMesh = MatematikParkuru.HalkaKur(2.4f, 0.2f);
        haleCizici = Parca("ElmaHalesi", haleMesh, elmaYeri, Quaternion.Euler(90f, 0f, 0f));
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
            float donus;
            if (giris.RollSol != giris.RollSag)
            {
                donus = giris.RollSag ? keskinDonus : -keskinDonus;
                yatisHedefi = giris.RollSag ? 45f : -45f;
            }
            else
            {
                donus = giris.Hareket.x * genisDonus;
                yatisHedefi = giris.Hareket.x * 22f;
            }
            yaw += donus * dt;
            konum += Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * (hiz * dt);
        }
        else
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
    }

    void Oyna(float dt)
    {
        oynananSure += dt;
        Vector3 bas = leylek.transform.position;
        if (Yatay(bas - iz[son]) >= ornekAraligi) NoktaEkle(bas);
        // uzarken kuyruk yerinde kalır; kurdele birden uzayıp Storky'nin üstünde belirmez
        uzunluk = Mathf.MoveTowards(uzunluk, hedefUzunluk, hiz * dt);
        SeritTopla();

        if (Yatay(bas - elmaYeri) < elmaAlmaUzakligi) ElmaAlindi();

        if (Yatay(bas - merkez) > alanYaricapi - 0.6f) Bit("mini.2.sinir");
        else if (KurdeleUzakligi(bas, basBosluk) < carpmaUzakligi) Bit("mini.2.kurdele");
    }

    void Bit(string neden)
    {
        oynaniyor = false;
        carpti = true;
        carpmaAni = Time.time;
        tutulan = leylek.transform.position;
        Bitti = true;
        ekran.Buyuk(Metinler.Al(neden), 1.4f);
        ekran.HedefVer(null, null);
        ekran.KenarVer(0.9f);
    }

    // Elma
    void ElmaAlindi()
    {
        Puan++;
        puanYazisi = Puan.ToString();
        hiz = Mathf.Min(baslangicHizi + Puan * elmaHizArtisi, enCokHiz);
        hedefUzunluk = Mathf.Min(ilkUzunluk + Puan * elmaUzamasi, (kapasite - 8) * ornekAraligi);
        if (Puan % 5 == 0) ekran.Buyuk(string.Format(Metinler.Al("mini.2.seri"), Puan), 1.1f);
        else ekran.Buyuk("+1", 0.5f);
        ElmaTasi();
    }

    // Kurdelenin üstünde ve Storky'nin dibinde çıkmaz; uygun yer bulunamazsa denenenlerin en iyisi
    void ElmaTasi()
    {
        Vector3 bas = leylek.transform.position, enIyi = merkez;
        float enIyiDeger = -1f;
        for (int i = 0; i < 60 && enIyiDeger < 1f; i++)
        {
            Vector2 r = Random.insideUnitCircle * (alanYaricapi - 8f);
            Vector3 p = merkez + new Vector3(r.x, 0f, r.y);
            float deger = Mathf.Min(KurdeleUzakligi(p, 0f) / 5f, Yatay(p - bas) / 22f);
            if (deger <= enIyiDeger) continue;
            enIyiDeger = deger;
            enIyi = p;
        }
        elmaYeri = enIyi + Vector3.up * govdeYuksekligi;
    }

    void ElmaCanlandir(float dt)
    {
        elma.position = elmaYeri + Vector3.up * (Mathf.Sin(Time.time * 3f) * 0.25f);
        elma.Rotate(0f, 90f * dt, 0f, Space.World);
        float nabiz = Mathf.Sin(Time.time * 5f);
        haleCizici.transform.position = elmaYeri - Vector3.up * 1.1f;
        haleCizici.transform.localScale = Vector3.one * (1f + 0.15f * nabiz);
        Boya(haleCizici, haleRengi * (1.2f + 0.3f * nabiz), 0);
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

    // Dikey şerit ve üstünde ince bir bant (yukarıdan okunsun); sarı-kırmızı parçalar yolun üstünde sabit durur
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
            Vector3 p0 = serit[i], p1 = serit[i + 1];
            if (a0 < cizimBasi)
            {
                p0 = Vector3.Lerp(p0, p1, (cizimBasi - a0) / (a1 - a0));
                a0 = cizimBasi;
            }
            Vector3 yon = p1 - p0;
            var yan = new Vector3(-yon.z, 0f, yon.x);
            if (yan.sqrMagnitude < 1e-6f) continue;
            yan.Normalize();
            List<int> u = ((int)((basYolu - (a0 + a1) * 0.5f) / seritBoyu) & 1) == 0 ? ucgenKirmizi : ucgenSari;

            Kesit(p0, yan, a0, basYolu - a0, out Vector3 alt0, out Vector3 ust0);
            Kesit(p1, yan, a1, basYolu - a1, out Vector3 alt1, out Vector3 ust1);
            IkiYuzlu(u, alt0, ust0, ust1, alt1);
            Vector3 kalinlik = yan * 0.25f;
            IkiYuzlu(u, ust0 - kalinlik, ust0 + kalinlik, ust1 + kalinlik, ust1 - kalinlik);
        }
        kurdeleMesh.Clear();
        kurdeleMesh.SetVertices(kose);
        kurdeleMesh.subMeshCount = 2;
        kurdeleMesh.SetTriangles(ucgenKirmizi, 0);
        kurdeleMesh.SetTriangles(ucgenSari, 1);
    }

    void Kesit(Vector3 p, Vector3 yan, float a, float yol, out Vector3 alt, out Vector3 ust)
    {
        // başta ve kuyrukta incelir, boyunca hafif dalgalanır
        float en = kurdeleEni * Mathf.Clamp01(0.3f + (a - cizimBasi) / 3f) * Mathf.Clamp01(0.3f + (uzunluk - a) / 3f);
        Vector3 orta = p + Vector3.up * (govdeYuksekligi + Mathf.Sin(yol * 0.7f + Time.time * 5f) * 0.18f) + yan * (Mathf.Sin(yol * 0.45f + Time.time * 3f) * 0.12f);
        alt = orta - Vector3.up * (en * 0.5f);
        ust = orta + Vector3.up * (en * 0.5f);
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
        kamera.SahneyiTasi(bakilan - yon * Vector3.forward * kameraUzakligi, yon, kameraGorusu, true);
    }

    // Ekran ve sınır uyarısı
    void EkranGuncelle()
    {
        // uçuş ipuçları (GorevYonetici) oyun sırasında görünmesin
        ekran.IpucuVer(!Bitti && oynananSure < ipucuSuresi ? "mini.2.ipucu" : null);
        if (Bitti) return;
        ekran.PuanVer("mini.2.sayac", puanYazisi);
        ekran.HedefVer("mini.2.hedef", elmaYeri + Vector3.up * 2f);

        Vector3 disari = leylek.transform.position - merkez;
        disari.y = 0f;
        float uzak = disari.magnitude;
        float yonelme = uzak > 1f ? Mathf.Clamp01(Vector3.Dot(Quaternion.Euler(0f, leylek.Yaw, 0f) * Vector3.forward, disari / uzak) * 2f) : 0f;
        float tehlike = Mathf.InverseLerp(alanYaricapi - 16f, alanYaricapi - 3f, uzak) * yonelme;
        ekran.KenarVer(oynaniyor ? tehlike * 0.8f : 0f);
        Color renk = Color.Lerp(halkaRengi, kirmizi, tehlike);
        Boya(sinirCizici, renk * (1.15f + 0.2f * Mathf.Sin(Time.time * (3f + 9f * tehlike))), 0);
    }

    static float Yatay(Vector3 v) => new Vector2(v.x, v.z).magnitude;
}

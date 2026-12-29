using System.Collections.Generic;
using UnityEngine;

// Bullseye: yerdeki dev dart tahtalarına konma (Rookstone Fort). Tahtanın yeri oyun kurulurken ışınla bulunur (açık ve düz zemin);
// uygun yer yoksa tahta balonlarla havada durur. İki tahta dönüşümlü kullanılır: üstüne konulan, Storky uzaklaşana kadar yerinde kalır.
// Her başarılı konuşta sıradaki tahta: ilk ikisi büyük, sonra küçülür; altıncıdan itibaren yarı boy ve altı, üstelik gezer.
// Uçarak gelip tahtanın dışına konmak yanmadır.
public class MiniDart : MiniOyun
{
    // Ayarlar: alan
    [Header("Alan")]
    [Tooltip("Storky'nin başladığı yer (x, z): Pip'in bayrağının yanı.")]
    [SerializeField] Vector2 baslangic = new Vector2(-1752f, 962f);
    [SerializeField] Vector2 merkez = new Vector2(-1750f, 1020f);
    [SerializeField] float alanYaricapi = 240f, izgaraAraligi = 20f;
    [Tooltip("Sıradaki tahtanın en yakın ve en uzak yeri (m).")]
    [SerializeField] Vector2 uzaklik = new Vector2(60f, 120f);
    [SerializeField] float ilkEnUzak = 90f, enFazlaYukseklikFarki = 30f;
    [Tooltip("Tahtanın çevresinde düz ve boş olması gereken yarıçap (m).")]
    [SerializeField] float bosYaricap = 12f;
    [Tooltip("Tahta, duran kişilere en az bu kadar uzağa konur (tahta alanının kenarından, m).")]
    [SerializeField] float kisiPayi = 2f;
    [SerializeField] float enFazlaEngebe = 1.3f, enDikZemin = 14f, enAlcakZemin = 3f;
    [Tooltip("Havada asılı tahtanın altındaki en yüksek yüzeyden yüksekliği (m).")]
    [SerializeField] float havaPayi = 8f;
    [Tooltip("Alanın yarıçapından bu kadar daha uzaklaşılınca oyun iptal olur (m).")]
    [SerializeField] float uzaklikPayi = 120f;

    // Ayarlar: oyun
    [Header("Oyun")]
    [SerializeField] float sure = 90f, yanmaCezasi = 3f, yanmaBeklemesi = 0.9f;
    [Tooltip("Sırayla tahtaların yarıçapı (m): her başarılı konuşta bir sonraki; sonuncuda kalır.")]
    [SerializeField] float[] boylar = { 10f, 10f, 7.5f, 7.5f, 7.5f, 5f, 4.6f, 4.2f, 3.95f, 3.75f };
    [Tooltip("Bu kadar başarılı konuştan sonraki tahtalar gezer (5: altıncı tahtadan itibaren).")]
    [SerializeField] int hareketBaslar = 5;
    [Tooltip("10 m'lik tahtada bölgelerin yarıçapı: tam orta, orta halka, dış.")]
    [SerializeField] Vector3 bolgeler = new Vector3(2f, 5f, 10f);
    [SerializeField] int ortaPuani = 50, halkaPuani = 25, disPuani = 10;
    [SerializeField] Vector2 genlik = new Vector2(3f, 6f);
    [SerializeField] float salinimSuresi = 9f;

    // Sabitler
    const float modelYaricapi = 10f, tablaKalinligi = 0.5f;
    const int maske = ~(1 << 2), suKatmani = 4, isikSayisi = 6, balonSayisi = 6;
    static readonly Vector2[] sabitAdaylar =
    {
        new Vector2(-1750f, 1012f), new Vector2(-1790f, 1060f), new Vector2(-1700f, 1040f), new Vector2(-1820f, 990f), new Vector2(-1720f, 930f),
        new Vector2(-1690f, 980f), new Vector2(-1780f, 1090f), new Vector2(-1840f, 1050f), new Vector2(-1760f, 930f), new Vector2(-1660f, 1050f),
    };
    static readonly string[] balonKaliplari = { "BalonKirmizi01", "BalonSari01", "BalonMavi01" };

    class Tahta
    {
        public Transform kok, tabla, balonlar;
        public readonly Transform[] balon = new Transform[balonSayisi];
        public float yaricap;
    }

    // Sahne
    readonly Tahta[] tahtalar = new Tahta[2];
    readonly List<Vector3> noktalar = new List<Vector3>(), secilebilir = new List<Vector3>();
    readonly Transform[] isiklar = new Transform[isikSayisi];
    Transform isik, kenarHalkasi;
    Mesh tablaAgi, isikAgi, kenarAgi;

    // Durum
    int simdiki = -1, sonTahta = -1, konma;
    float kalan, donusKalan, salinimT, salinimGenligi, sonUyari;
    bool basladi, uctu, yanmaBekliyor, hareketli;
    Vector3 tahtaMerkezi, salinimEkseni, baslangicYeri;

    // Alandan çok uzaklaşıldı mı (kabuk oyunu iptal eder)
    public override bool Uzakta => leylek != null && Yatay(leylek.transform.position - new Vector3(merkez.x, 0f, merkez.y)) > alanYaricapi + uzaklikPayi;

    // Kurulum
    public override void Kur()
    {
        NoktalariBul();                 // tahtalar konmadan: ışınlar kendi tahtamıza çarpmasın
        baslangicYeri = BaslangicYeri();
        tablaAgi = Silindir(modelYaricapi + 0.15f, tablaKalinligi, 32);
        for (int i = 0; i < tahtalar.Length; i++) tahtalar[i] = TahtaKur(i);
        IsikKur();
        YeniTahta(baslangicYeri, ilkEnUzak);

        float yaw = Yaw(tahtaMerkezi - baslangicYeri);
        leylek.Yerlestir(baslangicYeri, yaw);
        kamera.SahnedenCik(true);
        kamera.IsinlanmayaUy(yaw);
        giris.yalnizBakis = true;       // geri sayımda yerinde bekler

        leylek.Kondu += Konuldu;
        leylek.Yandi += Yandim;
        kalan = sure;
        ekran.SureVer(kalan);
        PuanYaz();
    }

    public override void Basla()
    {
        basladi = true;
        uctu = false;
        giris.yalnizBakis = false;
    }

    public override void Topla()
    {
        if (leylek != null)
        {
            leylek.Kondu -= Konuldu;
            leylek.Yandi -= Yandim;
        }
        if (giris != null) giris.yalnizBakis = false;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        KisileriGeriAc();
        if (tablaAgi != null) Destroy(tablaAgi);
        if (isikAgi != null) Destroy(isikAgi);
        if (kenarAgi != null) Destroy(kenarAgi);
    }

    // Her karede: süre, yanmadan dönüş, gezen tahta, eski tahta, ışık sütunu
    void Update()
    {
        IsikOynat();
        if (simdiki >= 0) KisileriGizle();
        if (!basladi || Bitti) return;
        float dt = Time.deltaTime;
        kalan -= dt;
        ekran.SureVer(Mathf.Max(0f, kalan), kalan <= 10f);
        if (kalan <= 0f)
        {
            Bitti = true;
            ekran.HedefVer(null, null);
            ekran.Buyuk(Metinler.Al("mini.0.bitti"), 1.2f);
            return;
        }
        if (yanmaBekliyor && (donusKalan -= dt) <= 0f) GeriKoy();

        Tahta t = tahtalar[simdiki];
        if (hareketli && dt > 0f)
        {
            salinimT += dt;
            t.kok.position = tahtaMerkezi + salinimEkseni * (salinimGenligi * Mathf.Sin(salinimT * 2f * Mathf.PI / salinimSuresi));
            HedefYaz();
        }

        LeylekHareket.Durum d = leylek.AnlikDurum;
        if (d == LeylekHareket.Durum.Ucus || d == LeylekHareket.Durum.Kalkis) uctu = true;
        else if (d == LeylekHareket.Durum.Yerde && !uctu && Time.time >= sonUyari && Ustunde(t, leylek.transform.position))
        {
            sonUyari = Time.time + 6f;
            ekran.Altyazi("kisi.pip", "mini.0.yuru", 3f);
        }

        if (sonTahta >= 0 && !yanmaBekliyor)
        {
            Tahta eski = tahtalar[sonTahta];
            if (eski.kok.gameObject.activeSelf && Yatay(leylek.transform.position - eski.kok.position) > eski.yaricap + 4f)
                eski.kok.gameObject.SetActive(false);
        }
    }

    // İlk inişe kadar fren ipucu; öteki uçuş ipuçları oyun sırasında susar (ekrandan önce, her karede)
    void LateUpdate() => ekran.IpucuVer(!Bitti && konma == 0 && uctu ? "mini.0.ipucu" : null);

    // Konma: ayağın ilk değdiği halka sayılır. Uçarak gelip tahtanın dışına konmak yanmadır; son tahtaya dönmek ne puan ne ceza.
    // Yürüyerek inmek, yerden zıplamak ve kalkıştan önceki yer sayılmaz
    void Konuldu()
    {
        if (!basladi || Bitti || yanmaBekliyor) return;
        bool ucarakGeldi = uctu;
        uctu = false;
        if (!ucarakGeldi) return;

        Tahta t = tahtalar[simdiki];
        Vector3 p = leylek.transform.position;
        if (Tahtada(t, p))
        {
            float d = Yatay(p - t.kok.position), olcek = t.yaricap / modelYaricapi;
            int kazanc = d <= bolgeler.x * olcek ? ortaPuani : d <= bolgeler.y * olcek ? halkaPuani : disPuani;
            SesCalar.Cal(SesAdi.DartKonma, cesit: d <= bolgeler.x * olcek ? 2 : d <= bolgeler.y * olcek ? 1 : 0);
            SesCalar.Cal(SesAdi.Topla, perde: HalkaYolu.ArtArdaPerde(), gecikme: 0.2f);     // saplanma sesinin ardından
            Puan += kazanc;
            konma++;
            ekran.Buyuk("+" + kazanc);
            PuanYaz();
            sonTahta = simdiki;
            YeniTahta(p, uzaklik.y);
            return;
        }
        if (sonTahta >= 0 && tahtalar[sonTahta].kok.gameObject.activeSelf && Tahtada(tahtalar[sonTahta], p)) return;
        leylek.Carpildi(false);     // takla atar; Yandi olayı Yandim'i çağırır
        Yandim();                   // olay gelmese de ceza işler, iki kez işlemez
    }

    bool Tahtada(Tahta t, Vector3 p) => Yatay(p - t.kok.position) <= bolgeler.z * t.yaricap / modelYaricapi + 0.2f
        && Mathf.Abs(p.y - (t.kok.position.y + tablaKalinligi)) <= 1.2f;

    // Yanma: puan yok, süre düşer; kısa süre sonra son tahtadan devam
    void Yandim()
    {
        if (!basladi || Bitti || yanmaBekliyor) return;
        yanmaBekliyor = true;
        HalkaYolu.ArtArdaSifirla();
        SesCalar.Cal(SesAdi.Olmadi);
        donusKalan = yanmaBeklemesi;
        kalan -= yanmaCezasi;
        ekran.Buyuk(string.Format(Metinler.Al("mini.0.yandi"), yanmaCezasi));
    }

    void GeriKoy()
    {
        yanmaBekliyor = false;
        uctu = false;
        Vector3 yer = baslangicYeri;
        if (sonTahta >= 0)
        {
            Tahta t = tahtalar[sonTahta];
            t.kok.gameObject.SetActive(true);
            yer = t.kok.position + Vector3.up * tablaKalinligi;
        }
        Physics.SyncTransforms();
        float yaw = Yaw(tahtaMerkezi - yer);
        leylek.Yerlestir(yer, yaw);
        kamera.SahnedenCik(true);
        kamera.IsinlanmayaUy(yaw);
    }

    void PuanYaz() => ekran.PuanVer("mini.0.puan", Puan.ToString());
    void HedefYaz() => ekran.HedefVer("mini.0.hedef", tahtalar[simdiki].kok.position + Vector3.up * 2f);

    bool Ustunde(Tahta t, Vector3 p) => Yatay(p - t.kok.position) < t.yaricap && Mathf.Abs(p.y - (t.kok.position.y + tablaKalinligi)) < 0.8f;

    // Yeni tahta: öteki nesne kullanılır, üstünde durulan yerinde kalır
    void YeniTahta(Vector3 nereden, float enUzak)
    {
        simdiki = simdiki == 0 ? 1 : 0;
        Tahta t = tahtalar[simdiki];
        t.yaricap = boylar[Mathf.Min(konma, boylar.Length - 1)];
        bool havada = !NoktaSec(nereden, enUzak, out Vector3 yer);
        if (havada) yer = HavaNoktasi(nereden, enUzak);

        float olcek = t.yaricap / modelYaricapi;
        t.kok.position = tahtaMerkezi = yer;
        t.tabla.localScale = new Vector3(olcek, 1f, olcek);
        t.balonlar.gameObject.SetActive(havada);
        for (int i = 0; i < balonSayisi; i++)
            t.balon[i].localPosition = Quaternion.Euler(0f, i * 360f / balonSayisi, 0f) * Vector3.forward * (t.yaricap * 0.7f) + Vector3.down * 2.4f;
        t.kok.gameObject.SetActive(true);
        if (basladi) SesCalar.CalYer(SesAdi.TahtaBelirme, yer, 160f);    // ilk tahta siyah ekranda kurulur

        hareketli = konma >= hareketBaslar;
        salinimT = 0f;
        salinimGenligi = Mathf.Max(genlik.x, Mathf.Min(Random.Range(genlik.x, genlik.y), bosYaricap - t.yaricap));
        salinimEkseni = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward;
        Physics.SyncTransforms();

        kenarHalkasi.localScale = new Vector3(olcek, olcek, 1f);
        HedefYaz();
        IsikOynat();
    }

    bool NoktaSec(Vector3 nereden, float enUzak, out Vector3 yer)
    {
        secilebilir.Clear();
        foreach (Vector3 n in noktalar)
        {
            float d = Yatay(n - nereden);
            if (d >= uzaklik.x && d <= enUzak && Mathf.Abs(n.y - nereden.y) <= enFazlaYukseklikFarki) secilebilir.Add(n);
        }
        yer = secilebilir.Count > 0 ? secilebilir[Random.Range(0, secilebilir.Count)] : default;
        return secilebilir.Count > 0;
    }

    // Uygun düz yer yoksa: karanın üstünde, altındaki her şeyden yüksekte
    Vector3 HavaNoktasi(Vector3 nereden, float enUzak)
    {
        var orta = new Vector3(merkez.x, nereden.y, merkez.y);
        for (int i = 0; i < 24; i++)
        {
            Vector3 p = nereden + Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * Vector3.forward * Random.Range(uzaklik.x, enUzak);
            if (Yatay(p - orta) <= alanYaricapi && !Termik.Icinde(p.x, p.z, bosYaricap) && Zemin(p.x, p.z).y > enAlcakZemin) return Asili(p);
        }
        Vector3 yon = orta - nereden;
        yon.y = 0f;
        yon = yon.sqrMagnitude > 1f ? yon.normalized : Vector3.forward;
        return Asili(nereden + yon * uzaklik.x);
    }

    Vector3 Asili(Vector3 p)
    {
        float tepe = Mathf.Max(0f, Zemin(p.x, p.z).y);
        for (int i = 0; i < 8; i++)
        {
            Vector3 q = p + Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * bosYaricap;
            tepe = Mathf.Max(tepe, Zemin(q.x, q.z).y);
        }
        return new Vector3(p.x, tepe + havaPayi, p.z);
    }

    // Konulacak yerler: sabit adaylar ve alanı tarayan ızgara; hepsi aynı denetimden geçer
    void NoktalariBul()
    {
        noktalar.Clear();
        foreach (Vector2 a in sabitAdaylar)
            if (Uygun(a.x, a.y, out Vector3 yer)) noktalar.Add(yer);
        for (float x = -alanYaricapi; x <= alanYaricapi; x += izgaraAraligi)
            for (float z = -alanYaricapi; z <= alanYaricapi; z += izgaraAraligi)
                if (x * x + z * z <= alanYaricapi * alanYaricapi
                    && Uygun(merkez.x + x + Random.Range(-4f, 4f), merkez.y + z + Random.Range(-4f, 4f), out Vector3 yer)) noktalar.Add(yer);
    }

    bool Uygun(float x, float z, out Vector3 yer)
    {
        yer = default;
        if (Termik.Icinde(x, z, bosYaricap)) return false;     // yükselten hava tahtaya kondurmaz
        if (!DuzZemin(x, z, out float enUst)) return false;
        float enAlt = enUst;
        for (int i = 0; i < 16; i++)
        {
            float a = i * Mathf.PI / 8f, r = (i & 1) == 0 ? bosYaricap : bosYaricap * 0.55f;
            if (!DuzZemin(x + Mathf.Cos(a) * r, z + Mathf.Sin(a) * r, out float y)) return false;
            enUst = Mathf.Max(enUst, y);
            enAlt = Mathf.Min(enAlt, y);
        }
        if (enUst - enAlt > enFazlaEngebe) return false;
        if (Physics.CheckBox(new Vector3(x, enUst + 4.8f, z), new Vector3(bosYaricap, 4f, bosYaricap), Quaternion.identity, maske, QueryTriggerInteraction.Ignore)) return false;
        if (AgacTaci.Icinde(new Vector3(x, enUst + 3f, z), bosYaricap)) return false;
        yer = new Vector3(x, enUst - 0.1f, z);
        return !KisiVar(yer, bosYaricap + kisiPayi);
    }

    // Yakınında duran biri var mı
    static bool KisiVar(Vector3 yer, float yaricap)
    {
        foreach (Canli c in CanliYonetici.Hepsi)
        {
            if (c == null || c.Ucan) continue;
            Vector3 d = c.transform.position - yer;
            if (d.x * d.x + d.z * d.z < yaricap * yaricap && Mathf.Abs(d.y) < 5f) return true;
        }
        return false;
    }

    // Gezerken tahtanın içine giren kişi, tahta gidene kadar gizlenir
    readonly List<Canli> gizlenen = new List<Canli>();
    float gizlemeZamani;

    void KisileriGizle()
    {
        if (Time.time < gizlemeZamani) return;
        gizlemeZamani = Time.time + 0.25f;
        for (int i = gizlenen.Count - 1; i >= 0; i--)
        {
            if (gizlenen[i] != null && TahtadaMi(gizlenen[i])) continue;
            if (gizlenen[i] != null) gizlenen[i].gameObject.SetActive(true);
            gizlenen.RemoveAt(i);
        }
        int once = gizlenen.Count;
        foreach (Canli c in CanliYonetici.Hepsi)
            if (c != null && !c.Ucan && c.gameObject.activeInHierarchy && TahtadaMi(c)) gizlenen.Add(c);
        for (int i = once; i < gizlenen.Count; i++) gizlenen[i].gameObject.SetActive(false);
    }

    bool TahtadaMi(Canli c)
    {
        foreach (Tahta t in tahtalar)
        {
            if (t == null || !t.kok.gameObject.activeSelf) continue;
            Vector3 d = c.transform.position - t.kok.position;
            if (d.x * d.x + d.z * d.z < (t.yaricap + 1f) * (t.yaricap + 1f) && Mathf.Abs(d.y) < 4f) return true;
        }
        return false;
    }

    void KisileriGeriAc()
    {
        foreach (Canli c in gizlenen) if (c != null) c.gameObject.SetActive(true);
        gizlenen.Clear();
    }

    bool DuzZemin(float x, float z, out float y)
    {
        y = 0f;
        if (!Physics.Raycast(new Vector3(x, 300f, z), Vector3.down, out RaycastHit h, 320f, maske, QueryTriggerInteraction.Ignore)) return false;
        y = h.point.y;
        return h.collider.gameObject.layer != suKatmani && y > enAlcakZemin && h.normal.y >= Mathf.Cos(enDikZemin * Mathf.Deg2Rad);
    }

    // Bayrağın yanında boş bir yer
    Vector3 BaslangicYeri()
    {
        Vector3 bayrak = Zemin(baslangic.x, baslangic.y);
        for (int i = 0; i < 8; i++)
        {
            Vector3 o = Quaternion.Euler(0f, i * 45f, 0f) * Vector3.forward * 3.5f;
            Vector3 p = Zemin(bayrak.x + o.x, bayrak.z + o.z, bayrak.y);
            if (Mathf.Abs(p.y - bayrak.y) < 1f && !Physics.CheckCapsule(p + Vector3.up * 0.5f, p + Vector3.up * 1.1f, 0.35f, maske, QueryTriggerInteraction.Ignore)) return p;
        }
        return bayrak;
    }

    // Tahta: ölçeklenen tabla (model ve düz silindir çarpıştırıcı) ile altındaki balonlar
    Tahta TahtaKur(int no)
    {
        var t = new Tahta { kok = Bos("Tahta" + no, transform) };
        t.tabla = Bos("Tabla", t.kok);
        t.balonlar = Bos("Balonlar", t.kok);

        GameObject model = koy("DartTahtasi01", t.tabla.position, 0f);
        Bounds b = Kapsam(model);
        model.transform.position += t.tabla.position - new Vector3(b.center.x, b.min.y, b.center.z);
        model.transform.SetParent(t.tabla, true);
        CarpismaKapat(model);
        t.tabla.gameObject.AddComponent<MeshCollider>().sharedMesh = tablaAgi;

        for (int i = 0; i < balonSayisi; i++)
        {
            t.balon[i] = Bos("Balon", t.balonlar);
            GameObject g = koy(balonKaliplari[i % balonKaliplari.Length], t.balon[i].position, i * 60f);
            Bounds k = Kapsam(g);
            g.transform.position += t.balon[i].position - k.center;
            g.transform.SetParent(t.balon[i], true);
            t.balon[i].localScale = Vector3.one * (3.6f / Mathf.Max(0.05f, k.size.y));
            CarpismaKapat(g);
        }
        t.kok.gameObject.SetActive(false);
        return t;
    }

    // Işık sütunu: yukarı akan yatay halkalar ve tahtanın kenarında parlak bir halka
    void IsikKur()
    {
        isik = Bos("Isik", transform);
        isikAgi = MatematikParkuru.HalkaKur(1.8f, 0.14f);
        kenarAgi = MatematikParkuru.HalkaKur(modelYaricapi + 0.3f, 0.22f);
        var renk = new MaterialPropertyBlock();
        renk.SetColor("_Renk", new Color(1f, 0.78f, 0.18f) * 1.3f);
        for (int i = 0; i < isikSayisi; i++) isiklar[i] = HalkaKoy(isikAgi, renk);
        kenarHalkasi = HalkaKoy(kenarAgi, renk);
        kenarHalkasi.localPosition = Vector3.up * (tablaKalinligi + 0.1f);
    }

    Transform HalkaKoy(Mesh ag, MaterialPropertyBlock renk)
    {
        var g = new GameObject("Halka", typeof(MeshFilter), typeof(MeshRenderer));
        g.transform.SetParent(isik, false);
        g.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        g.GetComponent<MeshFilter>().sharedMesh = ag;
        var r = g.GetComponent<MeshRenderer>();
        r.sharedMaterial = halkaMalzemesi;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.SetPropertyBlock(renk);
        return g.transform;
    }

    void IsikOynat()
    {
        if (simdiki < 0 || isik == null) return;
        isik.position = tahtalar[simdiki].kok.position;
        for (int i = 0; i < isikSayisi; i++)
        {
            float y = Mathf.Repeat(Time.time * 5f + i * 4f, isikSayisi * 4f);
            isiklar[i].localPosition = Vector3.up * (1.5f + y);
            isiklar[i].localScale = Vector3.one * Mathf.Lerp(1f, 0.25f, y / (isikSayisi * 4f));
        }
    }

    // Yardımcılar (MiniKoridor da kullanır)
    internal static Bounds Kapsam(GameObject g)
    {
        Renderer[] r = g.GetComponentsInChildren<Renderer>();
        if (r.Length == 0) return new Bounds(g.transform.position, Vector3.one);
        Bounds b = r[0].bounds;
        for (int i = 1; i < r.Length; i++) b.Encapsulate(r[i].bounds);
        return b;
    }

    internal static void CarpismaKapat(GameObject g)
    {
        foreach (Collider c in g.GetComponentsInChildren<Collider>()) c.enabled = false;
    }

    static Transform Bos(string ad, Transform ust)
    {
        Transform t = new GameObject(ad).transform;
        t.SetParent(ust, false);
        t.rotation = Quaternion.identity;
        return t;
    }

    static float Yatay(Vector3 v) => new Vector2(v.x, v.z).magnitude;
    static float Yaw(Vector3 yon) => Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg;

    // Düz silindir: üstü tabanından "boy" kadar yukarıda
    static Mesh Silindir(float r, float boy, int dilim)
    {
        var kose = new Vector3[dilim * 2 + 2];
        var ucgen = new int[dilim * 12];
        int altOrta = dilim * 2, ustOrta = altOrta + 1;
        kose[ustOrta] = Vector3.up * boy;
        for (int i = 0; i < dilim; i++)
        {
            float a = i * Mathf.PI * 2f / dilim;
            kose[i] = new Vector3(Mathf.Cos(a) * r, 0f, Mathf.Sin(a) * r);
            kose[dilim + i] = kose[i] + Vector3.up * boy;
            int j = (i + 1) % dilim, k = i * 12;
            ucgen[k] = ustOrta; ucgen[k + 1] = dilim + j; ucgen[k + 2] = dilim + i;
            ucgen[k + 3] = altOrta; ucgen[k + 4] = i; ucgen[k + 5] = j;
            ucgen[k + 6] = i; ucgen[k + 7] = dilim + i; ucgen[k + 8] = dilim + j;
            ucgen[k + 9] = i; ucgen[k + 10] = dilim + j; ucgen[k + 11] = j;
        }
        var ag = new Mesh { name = "DartTablasi", vertices = kose, triangles = ucgen };
        ag.RecalculateNormals();
        ag.RecalculateBounds();
        return ag;
    }
}

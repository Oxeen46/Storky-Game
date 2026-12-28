using System.Buffers;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;

// Kameranın yakınındaki çimenli üçgenlere 3D çim ve çiçek çizer (Oturum 28).
// Arazi parçasına içe aktarılırken takılır (ModelIceAktarici); çimin yeri ve rengi palet hücresinden okunur.
// Yerler arka planda hesaplanır: hücre, görünmesine 100 m'den fazla varken sıraya girer; uçarken yalnız hazır veri ekran kartına gider
// (Oturum 45). Uzaklaşan hücrelerin tamponu bırakılır; geri gelince aynı tohumla aynı çim kurulur.
[RequireComponent(typeof(MeshFilter))]
public class CimCizici : MonoBehaviour
{
    // Ayarlar
    [Header("Görünüm")]
    public Material materyal;
    [Tooltip("Metrekareye düşen çim öbeği")] public float siklik = 9f;
    [Tooltip("Metrekareye düşen çiçek (yalnızca çiçekli lekelerde)")] public float cicekSikligi = 0.5f;
    [Tooltip("Bu eğimden dik yere çim konmaz (normalin y'si)")] public float enAzDuzluk = 0.78f;

    [Header("Mesafe")]
    public float tamMesafe = 35f;
    public float bitisMesafesi = 95f;
    public float siklikOrani = 1f;

    [Header("Engel haritası")]
    [Tooltip("Editörde önceden hesaplanır (Storky/Dunya/Cim engellerini hesapla); boşsa oyunda ışın atılır")] public TextAsset engelVerisi;

    // Sabitler
    public const float hucreBoyu = 16f;
    public const int engelIzgara = 64;                 // hücre başına 64x64 nokta
    public const float engelAdimi = hucreBoyu / engelIzgara;   // 0,25 m
    public const int engelSurum = 1;
    public const float ustIsin = 14f;
    public const string araziOnEki = "Arazi_";
    const int karedeYuklenecek = 8;    // bütün parçaların toplamı
    const float hazirlikPayi = 110f;   // bitişe bu kadar kala arka planda hesaplanır
    const float yuklemePayi = 12f;     // bitişe bu kadar kala ekran kartına gider (orada sıklık 0'dır, belirmesi görünmez)
    const float tazelemeAdimi = 6f;    // kamera bu kadar gidince yakın hücre listesi yenilenir
    const int enCokIsci = 2;
    const int tamponAdimi = 512;       // tampon boyları buna yuvarlanır ki biri ötekinin yerine kullanılabilsin
    const float yakinModel = 10f;      // bundan uzakta yaprak tek üçgendir
    const float birakmaPayi = 160f;    // bitişten bu kadar uzaklaşan hücrenin tamponu bırakılır
    const float leylekEtkisi = 0.9f;

    // Veri
    [StructLayout(LayoutKind.Sequential)]
    struct Yer { public Vector3 konum; public uint paket; }

    class Hucre
    {
        public readonly List<int> ucgenler = new List<int>();
        public CimCizici parca;
        public Bounds sinir;
        public Vector2Int anahtar;
        public float uzak;
        public volatile int hal;            // aşağıdaki haller; Hazir'a arka plan geçirir
        public bool cizilir;                // tamponu ekran kartında
        public bool listede;
        public Yer[] cimYeri, cicekYeri;    // ödünç diziler; yüklenince geri verilir
        public GraphicsBuffer cim, cicek;
        public int cimSayisi, cicekSayisi;
        public MaterialPropertyBlock cimBlok, cicekBlok;
    }

    readonly Dictionary<Vector2Int, Hucre> hucreler = new Dictionary<Vector2Int, Hucre>();
    readonly List<Hucre> yakinHucreler = new List<Hucre>();
    Vector3 listeYeri;
    bool listeVar;
    Vector3[] koseler;
    int[] indeksler;
    byte[] satirlar, sutunlar;
    Bounds parcaSiniri;
    bool parcaVar;

    // Bütün parçaların ortağı: çim modelleri bir kez kurulur; kamera ve görüş alanı karede bir kez okunur
    static Mesh cimMesh, cimMeshUzak, cicekMesh;
    static Transform leylek;
    static Camera kamera;
    static Vector3 kameraYeri;
    static readonly Plane[] gorusAlani = new Plane[6];
    static int hazirKare = -1;
    static readonly int yerlerId = Shader.PropertyToID("_Yerler"), sayiId = Shader.PropertyToID("_YerSayisi"),
        mesafeId = Shader.PropertyToID("_CimMesafe"), leylekId = Shader.PropertyToID("_LeylekYeri"), boslukId = Shader.PropertyToID("_CimBosluk");

    // Arka plan hesabı ve tampon havuzu (ortak)
    const int bos = 0, sirada = 1, hazir = 2;
    sealed class Yakinlik : IComparer<Hucre> { public int Compare(Hucre a, Hucre b) => a.uzak.CompareTo(b.uzak); }
    static readonly Yakinlik yakinOnce = new Yakinlik();
    static readonly Queue<Hucre> kuyruk = new Queue<Hucre>();
    static readonly WaitCallback isciIsi = _ => IsciCalis();
    static int isciSayisi, yuklemeHakki, acikParca;
    [System.ThreadStatic] static List<Yer> gecici;
    static readonly Dictionary<int, Stack<GraphicsBuffer>> tamponHavuzu = new Dictionary<int, Stack<GraphicsBuffer>>();

    // Önceden hesaplanmış engel haritası: hücre anahtarı -> 4096 bit (1 = engel var)
    Dictionary<Vector2Int, ulong[]> engelHaritasi;
    static readonly ulong[] tamKapali = MakeTamKapali();
    bool engelUyarisiVerildi;

    // Yerdeki bir eşyanın çevresinde çim çıkmasın; yarıçap 0 kapatır
    public static void BoslukVer(Vector3 yer, float yaricap) => Shader.SetGlobalVector(boslukId, new Vector4(yer.x, yer.y, yer.z, yaricap));

    public int CizilenUcgen { get; private set; }

    static ulong[] MakeTamKapali()
    {
        var a = new ulong[engelIzgara * engelIzgara / 64];
        for (int i = 0; i < a.Length; i++) a[i] = ulong.MaxValue;
        return a;
    }

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void OrtaklariSifirla()
    {
        leylek = null;
        kamera = null;
        hazirKare = -1;
        acikParca = 0;
        lock (kuyruk) kuyruk.Clear();
    }

    void OnEnable()
    {
        acikParca++;
        listeVar = false;
        if (hucreler.Count > 0) return;     // iç mekândan dönüş: hücreler zaten ayrılmış
        Mesh m = GetComponent<MeshFilter>().sharedMesh;
        if (materyal == null || m == null || !m.isReadable)
        {
            Debug.LogError("CimCizici: materyal yok ya da mesh okunamıyor.", this);
            enabled = false;
            return;
        }
        if (cimMesh == null)
        {
            cimMesh = CimMeshKur(false);
            cimMeshUzak = CimMeshKur(true);
            cicekMesh = CicekMeshKur();
        }
        engelHaritasi = engelVerisi != null ? EngelVerisiOku(engelVerisi.bytes) : null;
        HucrelereAyir(m);
    }

    // Dosya biçimi: int sürüm, int kayıt sayısı; her kayıt: int x, int y, byte durum (0 = 512 bayt maske izler, 1 = hücre tamamen kapalı)
    static Dictionary<Vector2Int, ulong[]> EngelVerisiOku(byte[] veri)
    {
        var sonuc = new Dictionary<Vector2Int, ulong[]>();
        if (veri == null || veri.Length < 8 || System.BitConverter.ToInt32(veri, 0) != engelSurum)
        {
            Debug.LogWarning("CimCizici: engel verisi okunamadı ya da sürümü eski; ışın yöntemine dönülüyor.");
            return null;
        }
        int sayi = System.BitConverter.ToInt32(veri, 4), konum = 8;
        for (int i = 0; i < sayi; i++)
        {
            var anahtar = new Vector2Int(System.BitConverter.ToInt32(veri, konum), System.BitConverter.ToInt32(veri, konum + 4));
            byte durum = veri[konum + 8];
            konum += 9;
            if (durum == 1) { sonuc[anahtar] = tamKapali; continue; }
            var maske = new ulong[engelIzgara * engelIzgara / 64];
            System.Buffer.BlockCopy(veri, konum, maske, 0, maske.Length * 8);
            konum += maske.Length * 8;
            sonuc[anahtar] = maske;
        }
        return sonuc;
    }

    bool HaritadaEngelli(Vector3 p)
    {
        var anahtar = new Vector2Int(Mathf.FloorToInt(p.x / hucreBoyu), Mathf.FloorToInt(p.z / hucreBoyu));
        if (!engelHaritasi.TryGetValue(anahtar, out ulong[] maske)) return false;
        int ix = Mathf.Clamp((int)((p.x - anahtar.x * hucreBoyu) / engelAdimi), 0, engelIzgara - 1);
        int iz = Mathf.Clamp((int)((p.z - anahtar.y * hucreBoyu) / engelAdimi), 0, engelIzgara - 1);
        int bit = iz * engelIzgara + ix;
        return ((maske[bit >> 6] >> (bit & 63)) & 1UL) != 0;
    }

    // Editör: bu parçanın çim üçgenlerinin dokunduğu hücreler ve her birinin yükseklik aralığı (x = en alçak, y = en yüksek).
    // Hücre ayırma mantığı HucrelereAyir'dir; oyun durumu etkilenmez. Mesh okunamıyorsa false.
    public bool EngelKapsaminiTopla(Dictionary<Vector2Int, Vector2> kapsam)
    {
        Mesh m = GetComponent<MeshFilter>().sharedMesh;
        if (m == null || !m.isReadable) return false;
        var eskiHucreler = new Dictionary<Vector2Int, Hucre>(hucreler);
        hucreler.Clear();
        try
        {
            HucrelereAyir(m);
            foreach (Hucre h in hucreler.Values)
                foreach (int t in h.ucgenler)
                {
                    Vector3 a = koseler[indeksler[t * 3]], b = koseler[indeksler[t * 3 + 1]], c = koseler[indeksler[t * 3 + 2]];
                    Vector3 mn = Vector3.Min(a, Vector3.Min(b, c)), mx = Vector3.Max(a, Vector3.Max(b, c));
                    int x0 = Mathf.FloorToInt(mn.x / hucreBoyu), x1 = Mathf.FloorToInt(mx.x / hucreBoyu);
                    int z0 = Mathf.FloorToInt(mn.z / hucreBoyu), z1 = Mathf.FloorToInt(mx.z / hucreBoyu);
                    for (int x = x0; x <= x1; x++)
                        for (int z = z0; z <= z1; z++)
                        {
                            var k = new Vector2Int(x, z);
                            kapsam[k] = kapsam.TryGetValue(k, out Vector2 y) ? new Vector2(Mathf.Min(y.x, mn.y), Mathf.Max(y.y, mx.y)) : new Vector2(mn.y, mx.y);
                        }
                }
        }
        finally
        {
            hucreler.Clear();
            foreach (var cift in eskiHucreler) hucreler[cift.Key] = cift.Value;
            koseler = null; indeksler = null; satirlar = sutunlar = null;
            parcaVar = false;
        }
        return true;
    }

    void OnDisable()
    {
        foreach (Hucre h in hucreler.Values) { Birak(h); h.listede = false; }
        yakinHucreler.Clear();
        acikParca = Mathf.Max(0, acikParca - 1);
        if (acikParca == 0) HavuzuBosalt();
    }

    void HucrelereAyir(Mesh m)
    {
        koseler = m.vertices;
        for (int i = 0; i < koseler.Length; i++) koseler[i] = transform.TransformPoint(koseler[i]);
        indeksler = m.triangles;
        Vector2[] uv = m.uv;
        int adet = indeksler.Length / 3;
        satirlar = new byte[adet];
        sutunlar = new byte[adet];

        for (int t = 0; t < adet; t++)
        {
            Vector2 u = uv[indeksler[t * 3]];
            int satir = Mathf.Clamp((int)((1f - u.y) * 16f), 0, 15), sutun = Mathf.Clamp((int)(u.x * 16f), 0, 15);
            if (satir != 0 && satir != 12) continue;   // yalnızca çimen ve çiçekli çayır
            Vector3 a = koseler[indeksler[t * 3]], b = koseler[indeksler[t * 3 + 1]], c = koseler[indeksler[t * 3 + 2]];
            if (Vector3.Cross(b - a, c - a).normalized.y < enAzDuzluk) continue;
            satirlar[t] = (byte)satir;
            sutunlar[t] = (byte)sutun;

            Vector3 o = (a + b + c) / 3f;
            var anahtar = new Vector2Int(Mathf.FloorToInt(o.x / hucreBoyu), Mathf.FloorToInt(o.z / hucreBoyu));
            if (!hucreler.TryGetValue(anahtar, out Hucre h)) hucreler[anahtar] = h = new Hucre { parca = this, sinir = new Bounds(a, Vector3.zero), anahtar = anahtar };
            h.ucgenler.Add(t);
            h.sinir.Encapsulate(a); h.sinir.Encapsulate(b); h.sinir.Encapsulate(c);
        }
        foreach (Hucre h in hucreler.Values) { h.sinir.Expand(new Vector3(1f, 1.5f, 1f)); parcaSiniri = parcaVar ? Birlestir(parcaSiniri, h.sinir) : h.sinir; parcaVar = true; }
    }

    // Arka plan: sıradaki hücreleri hesaplar; yalnız C# verisine dokunur
    static void SirayaKoy(Hucre h)
    {
        h.hal = sirada;
        lock (kuyruk)
        {
            kuyruk.Enqueue(h);
            if (isciSayisi >= enCokIsci) return;
            isciSayisi++;
        }
        ThreadPool.QueueUserWorkItem(isciIsi);
    }

    static void IsciCalis()
    {
        while (true)
        {
            Hucre h;
            lock (kuyruk)
            {
                if (kuyruk.Count == 0) { isciSayisi--; return; }
                h = kuyruk.Dequeue();
            }
            try { h.parca.Hesapla(h); }
            catch (System.Exception e)
            {
                h.cimSayisi = h.cicekSayisi = 0;
                Debug.LogException(e);
            }
            h.hal = hazir;
        }
    }

    // Bir hücrenin çim ve çiçek yerleri (her açılışta aynı)
    void Hesapla(Hucre h)
    {
        var r = new System.Random(h.anahtar.x * 73856093 ^ h.anahtar.y * 19349663);
        Serp(h, r, siklik, false);
        h.cimSayisi = Ayir(ref h.cimYeri);
        Serp(h, r, cicekSikligi, true);
        h.cicekSayisi = Ayir(ref h.cicekYeri);
    }

    static int Ayir(ref Yer[] dizi)
    {
        if (gecici.Count == 0) return 0;
        dizi = ArrayPool<Yer>.Shared.Rent(gecici.Count);
        gecici.CopyTo(dizi);
        return gecici.Count;
    }

    // Ekran kartı
    static void Yukle(Hucre h)
    {
        h.cizilir = true;
        Yaz(h.cimSayisi, ref h.cimYeri, ref h.cim, ref h.cimBlok);
        Yaz(h.cicekSayisi, ref h.cicekYeri, ref h.cicek, ref h.cicekBlok);
    }

    static void Yaz(int sayi, ref Yer[] dizi, ref GraphicsBuffer tampon, ref MaterialPropertyBlock blok)
    {
        if (sayi == 0) return;
        int boy = (sayi + tamponAdimi - 1) / tamponAdimi * tamponAdimi;
        tampon = tamponHavuzu.TryGetValue(boy, out Stack<GraphicsBuffer> bostakiler) && bostakiler.Count > 0
            ? bostakiler.Pop() : new GraphicsBuffer(GraphicsBuffer.Target.Structured, boy, 16);
        tampon.SetData(dizi, 0, 0, sayi);
        ArrayPool<Yer>.Shared.Return(dizi);
        dizi = null;
        if (blok == null) blok = new MaterialPropertyBlock();
        blok.SetBuffer(yerlerId, tampon);
    }

    // Hesabı süren hücreye dokunulmaz; bitince ya kullanılır ya da sonraki turda bırakılır
    static void Birak(Hucre h)
    {
        if (h.hal != hazir) return;
        HavuzaKoy(ref h.cim);
        HavuzaKoy(ref h.cicek);
        if (h.cimYeri != null) { ArrayPool<Yer>.Shared.Return(h.cimYeri); h.cimYeri = null; }
        if (h.cicekYeri != null) { ArrayPool<Yer>.Shared.Return(h.cicekYeri); h.cicekYeri = null; }
        h.cimSayisi = h.cicekSayisi = 0;
        h.cizilir = false;
        h.hal = bos;
    }

    static void HavuzaKoy(ref GraphicsBuffer tampon)
    {
        if (tampon == null) return;
        if (!tamponHavuzu.TryGetValue(tampon.count, out Stack<GraphicsBuffer> bostakiler)) tamponHavuzu[tampon.count] = bostakiler = new Stack<GraphicsBuffer>();
        bostakiler.Push(tampon);
        tampon = null;
    }

    static void HavuzuBosalt()
    {
        foreach (Stack<GraphicsBuffer> bostakiler in tamponHavuzu.Values)
            while (bostakiler.Count > 0) bostakiler.Pop().Release();
    }

    static Bounds Birlestir(Bounds a, Bounds b) { a.Encapsulate(b); return a; }

    void Serp(Hucre h, System.Random r, float yogunluk, bool cicek)
    {
        if (gecici == null) gecici = new List<Yer>(4096);
        gecici.Clear();
        foreach (int t in h.ucgenler)
        {
            Vector3 a = koseler[indeksler[t * 3]], b = koseler[indeksler[t * 3 + 1]], c = koseler[indeksler[t * 3 + 2]];
            Vector3 n = Vector3.Cross(b - a, c - a).normalized;
            float beklenen = Vector3.Cross(b - a, c - a).magnitude * 0.5f * yogunluk * (cicek && satirlar[t] == 12 ? 2f : 1f);
            int adet = (int)beklenen + (r.NextDouble() < beklenen - (int)beklenen ? 1 : 0);
            for (int i = 0; i < adet; i++)
            {
                float u = (float)r.NextDouble(), v = (float)r.NextDouble();
                if (u + v > 1f) { u = 1f - u; v = 1f - v; }
                Vector3 p = a + (b - a) * u + (c - a) * v;
                uint rast = (uint)r.Next(256) | ((uint)(n.x * 127.5f + 127.5f) << 8) | ((uint)(n.z * 127.5f + 127.5f) << 16);
                uint satir = satirlar[t], sutun = sutunlar[t];
                if (cicek)
                {
                    float leke = Mathf.PerlinNoise(p.x * 0.045f + 31f, p.z * 0.045f + 7f);
                    if (satir != 12 && leke < 0.58f) continue;
                    satir = 12;
                    float tur = Mathf.PerlinNoise(p.x * 0.11f + 90f, p.z * 0.11f + 50f);
                    sutun = tur < 0.4f ? 0u : tur < 0.52f ? 3u : tur < 0.63f ? 5u : 7u;
                }
                // ev, yol ve ağaç gövdesinin altına girmesin
                if (engelHaritasi != null)
                {
                    if (HaritadaEngelli(p)) continue;
                }
                else
                {
                    // geri düşüş: harita hesaplanmamış parça için eski ışın yöntemi
                    if (!engelUyarisiVerildi) { engelUyarisiVerildi = true; Debug.LogWarning("CimCizici: engel verisi yok, ışın atılıyor (Storky/Dunya/Cim engellerini hesapla).", this); }
                    if (Physics.Raycast(p + Vector3.up * ustIsin, Vector3.down, out RaycastHit hit, ustIsin + 0.3f, ~0, QueryTriggerInteraction.Ignore) && !hit.collider.name.StartsWith(araziOnEki)) continue;
                }
                gecici.Add(new Yer { konum = p, paket = satir | (sutun << 4) | (rast << 8) });
            }
        }
        // sıra karıştırılır: uzakta ilk N tane çizilince seyrelme eşit dağılır
        for (int i = gecici.Count - 1; i > 0; i--) { int j = r.Next(i + 1); (gecici[i], gecici[j]) = (gecici[j], gecici[i]); }
    }

    // Çizim
    void KareHazirla()
    {
        hazirKare = Time.frameCount;
        yuklemeHakki = AnaMenu.Acik ? int.MaxValue : karedeYuklenecek;     // menünün arkasında takılma görünmez
        kamera = Camera.main;
        if (kamera == null) return;
        kameraYeri = kamera.transform.position;
        GeometryUtility.CalculateFrustumPlanes(kamera, gorusAlani);
        if (leylek == null)
        {
            var hareket = FindAnyObjectByType<LeylekHareket>();
            if (hareket != null) leylek = hareket.transform;
        }
        Shader.SetGlobalVector(mesafeId, new Vector4(tamMesafe, bitisMesafesi, 0f, 0f));
        Vector3 l = leylek != null ? leylek.position : Vector3.zero;
        Shader.SetGlobalVector(leylekId, new Vector4(l.x, l.y, l.z, leylek != null ? leylekEtkisi : 0f));
    }

    void LateUpdate()
    {
        if (hazirKare != Time.frameCount) KareHazirla();
        Camera k = kamera;
        if (k == null) return;
        float tam = tamMesafe, bitis = bitisMesafesi, oran = siklikOrani;
        Vector3 kam = kameraYeri;
        CizilenUcgen = 0;
        if (!listeVar || (kam - listeYeri).sqrMagnitude > tazelemeAdimi * tazelemeAdimi) ListeyiTazele(kam, bitis);
        foreach (Hucre h in yakinHucreler)
        {
            float uzak = Mathf.Sqrt(h.sinir.SqrDistance(kam));
            if (uzak > bitis + yuklemePayi) continue;
            if (h.hal == bos)
            {
                // engel haritası olmayan parça ışın atar, bu ana iş parçacığında olur
                if (engelHaritasi != null) { SirayaKoy(h); continue; }
                if (yuklemeHakki <= 0) continue;
                Hesapla(h);
                h.hal = hazir;
            }
            if (h.hal != hazir) continue;
            if (!h.cizilir)
            {
                if (yuklemeHakki <= 0) continue;
                yuklemeHakki--;
                Yukle(h);
            }
            if (uzak > bitis) continue;
            if (!GeometryUtility.TestPlanesAABB(gorusAlani, h.sinir)) continue;   // kameranın arkasında kalan çizilmez
            float yogun = Mathf.Clamp01((bitis - uzak) / (bitis - tam)) * oran;
            Ciz(h.cimBlok, uzak > yakinModel ? cimMeshUzak : cimMesh, h.cimSayisi, yogun, oran, h.sinir, k);
            Ciz(h.cicekBlok, cicekMesh, h.cicekSayisi, yogun, oran, h.sinir, k);
        }
    }

    // Yakındaki hücreler (yakından uzağa); yaklaşanlar arka plana verilir, uzaklaşanlar bırakılır
    void ListeyiTazele(Vector3 kam, float bitis)
    {
        listeVar = true;
        listeYeri = kam;
        foreach (Hucre h in yakinHucreler) h.uzak = Mathf.Sqrt(h.sinir.SqrDistance(kam));
        int kalan = 0;
        for (int i = 0; i < yakinHucreler.Count; i++)
        {
            Hucre h = yakinHucreler[i];
            // hesabı süren hücre listede kalır, bitince bırakılır
            if (h.uzak > bitis + birakmaPayi) Birak(h);
            if (h.uzak > bitis + birakmaPayi && h.hal == bos) h.listede = false;
            else yakinHucreler[kalan++] = h;
        }
        yakinHucreler.RemoveRange(kalan, yakinHucreler.Count - kalan);
        if (!parcaVar || Mathf.Sqrt(parcaSiniri.SqrDistance(kam)) > bitis + birakmaPayi) return;
        foreach (Hucre h in hucreler.Values)
        {
            if (h.listede) continue;
            h.uzak = Mathf.Sqrt(h.sinir.SqrDistance(kam));
            if (h.uzak > bitis + hazirlikPayi) continue;
            h.listede = true;
            yakinHucreler.Add(h);
        }
        yakinHucreler.Sort(yakinOnce);
        if (engelHaritasi != null) foreach (Hucre h in yakinHucreler) if (h.hal == bos) SirayaKoy(h);
    }

    void Ciz(MaterialPropertyBlock blok, Mesh mesh, int sayi, float yogun, float oran, Bounds sinir, Camera k)
    {
        int n = Mathf.CeilToInt(sayi * yogun);
        if (n == 0) return;
        blok.SetFloat(sayiId, Mathf.Max(1f, sayi * oran));
        var p = new RenderParams(materyal) { worldBounds = sinir, matProps = blok, shadowCastingMode = ShadowCastingMode.Off, receiveShadows = true, camera = k };
        Graphics.RenderMeshPrimitives(p, mesh, 0, n);
        CizilenUcgen += n * (int)(mesh.GetIndexCount(0) / 3);
    }

    // Modeller: altı yapraklı öbek ve beş yapraklı çiçek
    static Mesh CimMeshKur(bool uzak)
    {
        var v = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>();
        var r = new System.Random(5);
        for (int i = 0; i < 6; i++)
        {
            float aci = i * 1.0472f + (float)r.NextDouble() * 0.6f, boy = 0.15f + (float)r.NextDouble() * 0.13f, en = 0.020f + (float)r.NextDouble() * 0.010f;
            var disa = new Vector3(Mathf.Cos(aci), 0f, Mathf.Sin(aci));
            var yan = new Vector3(-disa.z, 0f, disa.x) * en;
            Vector3 dip = disa * (0.03f + (float)r.NextDouble() * 0.10f);
            Vector3 orta = dip + disa * boy * 0.18f + Vector3.up * boy * 0.55f, uc = dip + disa * boy * 0.55f + Vector3.up * boy;
            int b = v.Count;
            if (uzak)
            {
                v.Add(dip - yan * 1.15f); v.Add(dip + yan * 1.15f); v.Add(uc);
                u.Add(Vector2.zero); u.Add(Vector2.zero); u.Add(new Vector2(0f, 1f));
                t.AddRange(new[] { b, b + 2, b + 1 });
                continue;
            }
            v.Add(dip - yan); v.Add(dip + yan); v.Add(orta - yan * 0.8f); v.Add(orta + yan * 0.8f); v.Add(uc);
            u.Add(Vector2.zero); u.Add(Vector2.zero); u.Add(new Vector2(0f, 0.55f)); u.Add(new Vector2(0f, 0.55f)); u.Add(new Vector2(0f, 1f));
            t.AddRange(new[] { b, b + 2, b + 1, b + 1, b + 2, b + 3, b + 2, b + 4, b + 3 });
        }
        return MeshYap("CimObegi", v, u, t);
    }

    static Mesh CicekMeshKur()
    {
        var v = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>();
        // sap
        const float boy = 0.36f;
        v.Add(new Vector3(-0.012f, 0f, 0f)); v.Add(new Vector3(0.012f, 0f, 0f)); v.Add(new Vector3(0f, boy, 0f));
        u.Add(Vector2.zero); u.Add(Vector2.zero); u.Add(new Vector2(0f, 1f));
        t.AddRange(new[] { 0, 2, 1 });
        // taç
        int o = v.Count;
        v.Add(new Vector3(0f, boy - 0.015f, 0f)); u.Add(Vector2.one);
        for (int i = 0; i < 10; i++)
        {
            float a = i * Mathf.PI / 5f, r = i % 2 == 0 ? 0.085f : 0.04f;
            v.Add(new Vector3(Mathf.Cos(a) * r, boy + (i % 2 == 0 ? 0.025f : 0f), Mathf.Sin(a) * r)); u.Add(Vector2.one);
            t.AddRange(new[] { o, o + 1 + (i + 1) % 10, o + 1 + i });
        }
        return MeshYap("Cicek", v, u, t);
    }

    static Mesh MeshYap(string ad, List<Vector3> v, List<Vector2> u, List<int> t)
    {
        var m = new Mesh { name = ad };
        m.SetVertices(v); m.SetUVs(0, u); m.SetTriangles(t, 0);
        m.UploadMeshData(true);
        m.hideFlags = HideFlags.DontSave;
        return m;
    }
}

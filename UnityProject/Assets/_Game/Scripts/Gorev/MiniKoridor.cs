using System.Collections.Generic;
using UnityEngine;

// Roll With It: kanyon koridoru (Safa, Oturum 51: baştan yapıldı). Denizin ortasında kapalı bir halka kanyon vardır; oyuncu tur görmez, yalnızca mesafe.
// Engeller önde, görünmeyen uzaklıkta dizilir: baştaki alıştırma sırasından sonra düzenler karışık ve aynalı gelir, her oyun ve her geçiş farklıdır.
// Storky sabit yükseklikte, oyunun kendi dönüşü ve kendi kamerasıyla serbestçe uçar. İlerledikçe hızlanır, engeller sıklaşır, geçişler daralır, sallar hızlanır.
// Engele çarpmak da iki yandaki bayraklı ipi geçmek de yanmaktır. Puan, parkur boyunca gidilen yoldur (m).
// Orta çizginin formülü Kaynak/Blender/GorevEsya.py "koridor_orta" ile AYNIDIR: biri değişirse öbürü de değişir, kanyon yeniden üretilir.
public class MiniKoridor : MiniOyun, LeylekHareket.ISurucu
{
    // Ayarlar: yer ve hız
    [Header("Parkur")]
    [Tooltip("Halkanın ortası (deniz üstünde) ve uçuş yüksekliği (m).")]
    [SerializeField] Vector3 merkez = new Vector3(-4150f, 0f, -1200f);
    [SerializeField] float yukseklik = 9f;
    [Tooltip("Orta çizgiden bayraklı ipe uzaklık; geçen yanar. İpe bu kadar kala uyarı çıkar (m).")]
    [SerializeField] float koridorYari = 14.5f, kenarUyarisi = 3.5f;
    [Tooltip("Storky başlangıç kapısının bu kadar gerisinde bekler; ilk engel kapıdan bu kadar sonradır (m).")]
    [SerializeField] float baslangicPayi = 45f, ilkEngel = 85f;
    [Tooltip("Engeller bu kadar ileriye kadar dizilir; başlangıç kapısı bu kadar geride kalınca kaldırılır (m).")]
    [SerializeField] float dizilisUfku = 700f, kapiGizlenir = 90f;

    [Header("Hız")]
    [Tooltip("Hız yolla artar: v² = başlangıç² + 2 · ivme · yol (m/s, m/s²). 22'den 45'e yaklaşık 2000. metrede.")]
    [SerializeField] float hizBasi = 22f, hizSonu = 45f, ivme = 0.385f;

    // Ayarlar: dizilişin adaleti
    [Header("Engeller")]
    [Tooltip("İki sıra arası en az süre: başta ve en hızlıyken (sn).")]
    [SerializeField] Vector2 ritim = new Vector2(1.45f, 0.75f);
    [Tooltip("Görüp karar verme süresi (sn) ve yana geçişte sayılan dönüş hızı: başta ve en hızlıyken (derece/sn).")]
    [SerializeField] float tepkiSuresi = 0.45f;
    [SerializeField] Vector2 sayilanDonus = new Vector2(42f, 90f);
    [Tooltip("Düzenler arasındaki nefes payı (sn) ve geniş boşluklara fazladan sütun konmaya başlanan yol (m).")]
    [SerializeField] float nefes = 0.6f, fazladanBaslar = 350f;
    [Tooltip("Ortasına sütun konacak boşluk genişliği: başta ve daralma bitince (m).")]
    [SerializeField] Vector2 fazladanBosluk = new Vector2(14.5f, 12f);

    [Header("Daralma")]
    [Tooltip("Geçişler bu yol aralığında daralır (m).")]
    [SerializeField] Vector2 daralmaYolu = new Vector2(400f, 2200f);
    [Tooltip("En sonda duvarların geçide doğru fazladan uzadığı ve kemer geçidinin iki yandan daraldığı pay (m).")]
    [SerializeField] float duvarDaralmasi = 2f, kemerDaralmasi = 1.2f;

    [Header("Hareketli engel")]
    [Tooltip("Bu yoldan sonra tek duran kalın sütunların yerine bu oranda sal gelir; o salın gezme payı (m).")]
    [SerializeField] float salCogalir = 500f;
    [SerializeField, Range(0f, 1f)] float salOrani = 0.65f;
    [SerializeField] float ekSalGenligi = 5f;
    [Tooltip("Salın yana en yüksek hızı: başta ve sonda (m/s), bu hızlanmanın yol aralığı (m).")]
    [SerializeField] Vector2 salHizi = new Vector2(5.5f, 9.5f);
    [SerializeField] Vector2 salHizlanma = new Vector2(800f, 2500f);

    [Header("Çarpışma")]
    [Tooltip("Çarpışmada Storky'nin yarıçapı (m); kanat uçları sayılmaz.")]
    [SerializeField] float govde = 0.65f;
    [Tooltip("Sıyırmalar bağışlanır: çarpışma gövdeden bu kadar içeriden sayılır (m). Geçilebilirlik hesabı bunu saymaz.")]
    [SerializeField] float bagis = 0.25f;

    [Header("Ses")]
    [Tooltip("Engelin bu kadar yakınından geçince vuuş duyulur (gövdeyle engel arası, m).")]
    [SerializeField] float yakinGecis = 1.5f;
    [Tooltip("Hız sesi her bu kadar metrede bir, yarım ses yukarıdan çalar.")]
    [SerializeField, Min(1f)] float hizKademesiYolu = 250f;

    // Engeller: yarı en ve yarı derinlik uçuş yüksekliğinde görünen ölçülerdir (GorevEsya.py modelleri)
    public enum Tur { Sutun, KalinSutun, Duvar, Kemer, Sal }
    static readonly string[] kaliplar = { "KoridorSutun01", "KoridorSutun02", "KoridorDuvar01", "KoridorKemer01", "KoridorSal01" };
    static readonly float[] yariEn = { 2.4f, 4.2f, 24f, 5.5f, 4.2f }, yariDerin = { 2.4f, 4.2f, 1.7f, 1.8f, 0.35f };
    const float carpmaAdimi = 0.4f;         // hızlıyken ince engel iki kare arasından kaçmasın (m)

    public struct Parca
    {
        public Tur tur;
        public float x, yon, genlik;        // yana yer (sağ artı), duvarın gittiği yan, salın gidip geldiği pay (m)
        public float dar, hizi;             // kemer geçidinin daralma payı (m), salın en yüksek yan hızı (m/s)
        public Parca Ayna() { Parca p = this; p.x = -x; p.yon = -yon; return p; }
    }

    static Parca S(float x) => new Parca { tur = Tur.Sutun, x = x };
    static Parca B(float x) => new Parca { tur = Tur.KalinSutun, x = x };
    static Parca Sol(float x) => new Parca { tur = Tur.Duvar, x = x, yon = -1f };       // soldan x'e kadar kapalı
    static Parca Sag(float x) => new Parca { tur = Tur.Duvar, x = x, yon = 1f };        // sağdan x'e kadar kapalı
    static Parca K(float x) => new Parca { tur = Tur.Kemer, x = x };                    // yalnızca x'teki geçit açık
    static Parca L(float x, float genlik) => new Parca { tur = Tur.Sal, x = x, genlik = genlik };
    static Parca[] Sr(params Parca[] p) => p;

    // Elle dizilmiş düzenler: her satır koridoru kesen bir engel sırası
    static readonly Parca[][][] duzenler =
    {
        new[] { Sr(B(0f)), Sr(S(-7f), S(7f)), Sr(B(-6f)), Sr(B(6f)) },                                                              // 0 ısınma
        new[] { Sr(Sol(-2f)), Sr(Sag(2f)), Sr(Sol(-1f)) },                                                                          // 1 geniş kapılar
        new[] { Sr(K(0f)), Sr(S(-8f), S(8f)), Sr(K(5f)) },                                                                          // 2 kemerler
        new[] { Sr(S(-9f), S(2f)), Sr(S(-3f), S(9f)), Sr(S(-11f), S(0f), S(11f)) },                                                 // 3 sütun ormanı
        new[] { Sr(L(0f, 6f)), Sr(S(-10f), S(10f)), Sr(L(0f, 8f)) },                                                                // 4 gezen sallar
        new[] { Sr(Sol(3f)), Sr(Sag(-3f)), Sr(Sol(4f)), Sr(Sag(-4f)) },                                                             // 5 derin slalom
        new[] { Sr(Sol(-5f), Sag(5f)), Sr(Sol(0f), Sag(9.5f)), Sr(Sol(-9.5f), Sag(0f)) },                                           // 6 dar geçitler
        new[] { Sr(K(-5f)), Sr(K(4f)), Sr(K(-2f)), Sr(K(7f)) },                                                                     // 7 kemer zinciri
        new[] { Sr(B(-7f), S(4f)), Sr(S(-11f), S(-1f), B(9f)), Sr(S(-6f), S(5f)), Sr(B(0f)) },                                      // 8 sık orman
        new[] { Sr(L(-3f, 7f)), Sr(L(3f, 7f)), Sr(S(-11f), L(4f, 5f)), Sr(L(0f, 9f)) },                                             // 9 sal geçidi
        new[] { Sr(Sol(2f)), Sr(K(-4f)), Sr(B(-3f), S(9f)), Sr(L(0f, 8f)), Sr(Sag(-3f)) },                                          // 10 hepsi bir arada
        new[] { Sr(Sag(-6f)), Sr(Sol(6f)), Sr(Sag(-5f)) },                                                                          // 11 keskin makas
        new[] { Sr(L(-4f, 6f)), Sr(Sol(3f)), Sr(L(4f, 6f)), Sr(Sag(-3f)) },                                                         // 12 sal ve duvar
    };
    // Baştaki alıştırma sırası; bitince karışık havuzdan çekilir (keskin ve hareketli düzenler havuzda iki kez)
    static readonly int[] akis = { 0, 1, 5, 4, 7, 3, 11, 6, 12 };
    static readonly int[] havuzDuzenleri = { 3, 4, 5, 5, 6, 7, 8, 9, 9, 10, 11, 11, 12, 12 };

    public class Sira
    {
        public float s, derin;                                          // parkur boyunca yeri ve yarı derinliği (m)
        public readonly List<Parca> parcalar = new List<Parca>();
        public readonly List<Vector2> bosluklar = new List<Vector2>();  // geçilebilen aralıklar (yana, m)
        public readonly List<Transform> nesneler = new List<Transform>();
    }

    // Sahne
    readonly Stack<Transform>[] havuz = new Stack<Transform>[5];
    readonly List<Sira> siralar = new List<Sira>();
    GameObject kapiNesnesi;
    Vector3 kemerOlcegi = Vector3.one;

    // Durum
    bool kuruldu, basladi, carpti;
    int duzen, satir;                       // sıradaki düzen ve onun satırı
    int secilen, aynaYonu = 1;              // şu an dizilen düzen ve aynalı mı
    float yol, enIleri, yan, gecen, dusmeHizi, geriHizi, kizarma, puanZamani, donusYaw;
    Vector3 donusYeri;
    Sira son;
    AudioSource ipSesi;
    float ipHedefi;
    int hizKademesi;

    // ---- Orta çizgi
    const int durakSayisi = 1200;
    static Vector3[] durak;
    static float uzunluk;
    public static float Uzunluk { get { CizgiKur(); return uzunluk; } }

    static Vector3 Orta(float t)
    {
        float r = 360f + 30f * Mathf.Sin(2f * t + 0.6f) + 44f * Mathf.Sin(3f * t + 2.1f) + 22f * Mathf.Sin(5f * t + 0.4f);
        return new Vector3(r * Mathf.Sin(t), 0f, r * Mathf.Cos(t));
    }

    // Eşit aralıklı duraklar
    static void CizgiKur()
    {
        if (durak != null) return;
        const int n = 12000;
        var u = new float[n + 1];
        Vector3 once = Orta(0f);
        for (int i = 1; i <= n; i++)
        {
            Vector3 p = Orta(Mathf.PI * 2f * i / n);
            u[i] = u[i - 1] + Vector3.Distance(p, once);
            once = p;
        }
        uzunluk = u[n];
        var d = new Vector3[durakSayisi + 1];
        for (int k = 0, j = 0; k <= durakSayisi; k++)
        {
            float s = uzunluk * k / durakSayisi;
            while (j < n - 1 && u[j + 1] < s) j++;
            d[k] = Orta(Mathf.PI * 2f * (j + Mathf.InverseLerp(u[j], u[j + 1], s)) / n);
        }
        durak = d;
    }

    // Parkurun s'inci metresi: merkeze göre yer ve ileri yön
    public static void Nokta(float s, out Vector3 p, out Vector3 ileri)
    {
        CizgiKur();
        float k = Mathf.Repeat(s / uzunluk, 1f) * durakSayisi;
        int i = Mathf.Min((int)k, durakSayisi - 1);
        p = Vector3.Lerp(durak[i], durak[i + 1], k - i);
        Vector3 a = durak[i + 1] - durak[i], b = durak[(i + 1) % durakSayisi + 1] - durak[(i + 1) % durakSayisi];
        ileri = Vector3.Lerp(a, b, k - i).normalized;
    }

    static Vector3 Sagi(Vector3 ileri) => new Vector3(ileri.z, 0f, -ileri.x);

    // Verilen yerin parkurdaki karşılığı: yakın olduğu bilinen s'ten başlar
    public static float Izdusum(Vector3 yerel, float s, out float yan)
    {
        Vector3 p, f;
        for (int i = 0; i < 4; i++)
        {
            Nokta(s, out p, out f);
            s += Vector3.Dot(yerel - p, f);
        }
        Nokta(s, out p, out f);
        yan = Vector3.Dot(yerel - p, Sagi(f));
        return s;
    }

    public float Hiz(float s) => Mathf.Min(hizSonu, Mathf.Sqrt(hizBasi * hizBasi + 2f * ivme * Mathf.Max(0f, s)));

    // ---- Kurulum
    public override void Kur()
    {
        donusYeri = leylek.transform.position;
        donusYaw = leylek.Yaw;

        for (int i = 1; i <= 12; i++)
            foreach (MeshRenderer r in Koy("KanyonParkuru" + i.ToString("00"), merkez, 0f).GetComponentsInChildren<MeshRenderer>())
                r.forceMeshLod = 0;     // parçaların birleşme yerleri uzakta da kapalı kalsın
        Nokta(0f, out Vector3 kapi, out Vector3 yon);
        kapiNesnesi = Koy("KoridorKapi01", merkez + kapi, Aci(yon));
        for (int i = 0; i < havuz.Length; i++) havuz[i] = new Stack<Transform>();
        Doldur();

        yol = enIleri = -baslangicPayi;
        Nokta(yol, out Vector3 bas, out yon);
        leylek.HavayaKoy(merkez + bas + Vector3.up * yukseklik, Aci(yon), hizBasi);
        leylek.surucu = this;
        OyunKaydi.KonumVer(donusYeri, donusYaw);    // oyun burada kapanırsa kayıt denizin ortasında kalmasın
        giris.ziplamaKapali = true;
        kamera.SahnedenCik(true);
        kamera.IsinlanmayaUy(Aci(yon));
        kuruldu = true;
        ipSesi = SesCalar.Dongu(SesAdi.IpUyari, transform);
        ekran.HedefVer("mini.1.hedef", null);
        PuanYaz();
    }

    public override void Basla() => basladi = true;

    public override void Topla()
    {
        if (giris != null) giris.ziplamaKapali = false;
        if (leylek != null && ReferenceEquals(leylek.surucu, this)) leylek.surucu = null;
        if (!kuruldu) return;
        kuruldu = false;
        SesCalar.Sustur(ipSesi);
        if (ekran != null) { ekran.UyariVer(null); ekran.KenarVer(0f); }
        // yarıda bırakıldıysa Storky hâlâ denizin üstündedir: bayrağa döner
        if (leylek == null || !gameObject.scene.isLoaded) return;
        Vector3 d = leylek.transform.position - merkez;
        if (Mathf.Abs(d.x) > 600f || Mathf.Abs(d.z) > 600f) return;
        leylek.Yerlestir(donusYeri, donusYaw);
        if (kamera != null) kamera.IsinlanmayaUy(donusYaw);
    }

    // ---- Uçuş: LeylekHareket her karede çağırır
    public void Sur(float dt, ref Vector3 konum, ref float yaw, ref float pitch, ref float yatis, ref float hiz)
    {
        pitch = 0f;
        gecen += basladi ? dt : 0f;
        SallariGezdir();
        if (!basladi) { hiz = hizBasi; return; }
        if (carpti) { Dus(dt, ref konum, yaw, ref pitch, ref yatis); return; }

        hiz = Hiz(enIleri);
        KendiDonusu(dt, ref yaw, ref yatis);
        konum += Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * (hiz * dt);
        konum.y = merkez.y + yukseklik;
        float oncekiYol = yol, oncekiYan = yan;
        yol = Izdusum(konum - merkez, yol, out yan);
        enIleri = Mathf.Max(enIleri, yol);
        Puan = Mathf.Max(0, (int)enIleri);
        if (Time.time >= puanZamani) PuanYaz();
        if (kapiNesnesi.activeSelf && enIleri > kapiGizlenir) kapiNesnesi.SetActive(false);   // kapı bir daha görünmesin: tur belli olmaz
        Doldur();

        if (Mathf.Abs(yan) > koridorYari - 0.5f) { Yan("mini.1.disari"); return; }
        if (CarpanVar(oncekiYol, oncekiYan, yol, yan)) { Yan("mini.1.carpti"); return; }
        YakinGecisDinle(oncekiYol, yol);
        int kademe = (int)(Puan / hizKademesiYolu);
        if (kademe > hizKademesi)
        {
            hizKademesi = kademe;
            SesCalar.Cal(SesAdi.HizArtisi, perde: Mathf.Pow(2f, Mathf.Min(kademe - 1, 12) / 12f));
        }

        // Uyarılar: ipe yaklaşınca ve ters yöne dönünce
        Nokta(yol, out _, out Vector3 ileri);
        float kenar = Mathf.InverseLerp(koridorYari - kenarUyarisi, koridorYari - 0.5f, Mathf.Abs(yan));
        bool ters = Mathf.Abs(Mathf.DeltaAngle(yaw, Aci(ileri))) > 110f;
        ekran.UyariVer(kenar > 0f ? "mini.1.kenar" : ters ? "mini.1.ters" : null, true);
        ekran.KenarVer(kenar * 0.7f);
        ipHedefi = kenar;
        if (ipSesi != null && kenar > 0f) ipSesi.panStereo = Mathf.Sign(yan) * 0.7f;
    }

    // Engel sırasının hizasından geçildiği kare: en yakın parça payın içindeyse, onun olduğu kulakta
    void YakinGecisDinle(float once, float simdi)
    {
        float enYakin = yakinGecis, taraf = 0f;
        foreach (Sira r in siralar)
        {
            if (r.s > simdi) break;
            if (r.s <= once) continue;
            foreach (Parca p in r.parcalar)
            {
                float dx = yan - Yeri(p, gecen), en = yariEn[(int)p.tur] - p.dar, pay, yon;
                if (p.tur == Tur.Duvar) { pay = -dx * p.yon - govde; yon = p.yon; }
                else if (p.tur == Tur.Kemer) { pay = en - govde - Mathf.Abs(dx); yon = Mathf.Sign(dx); }
                else { pay = Mathf.Abs(dx) - en - govde; yon = -Mathf.Sign(dx); }
                if (pay <= enYakin) { enYakin = pay; taraf = yon; }
            }
        }
        if (taraf != 0f) SesCalar.Cal(SesAdi.EngelGecis, yon: taraf);
    }

    // Tuş ipucu ilk saniyelerde; öteki uçuş ipuçları oyun sırasında susar (ekrandan önce, her karede)
    void LateUpdate()
    {
        ekran.IpucuVer(!Bitti && gecen < 7f ? "mini.1.ipucu" : null);
        if (Time.deltaTime > 0f) SesCalar.Ayarla(ipSesi, SesAdi.IpUyari, Bitti ? 0f : ipHedefi);
        else SesCalar.Sustur(ipSesi);
    }

    // Sersem düşüş: yatış düze gelir, Storky geri sekip suya iner
    void Dus(float dt, ref Vector3 konum, float yaw, ref float pitch, ref float yatis)
    {
        yatis = Mathf.MoveTowards(yatis, 0f, 300f * dt);
        pitch = -35f;
        geriHizi = Mathf.MoveTowards(geriHizi, 0f, 14f * dt);
        dusmeHizi += 11f * dt;
        konum -= Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * (geriHizi * dt);
        konum.y = Mathf.Max(merkez.y + 0.6f, konum.y - dusmeHizi * dt);
        kizarma = Mathf.MoveTowards(kizarma, 0f, dt);
        ekran.KenarVer(kizarma);
    }

    void Yan(string yazi)
    {
        carpti = Bitti = true;
        SesCalar.Cal(SesAdi.Carpma);      // leylek kapaklanmaz, StorkySesleri duymaz
        kizarma = 0.8f;
        geriHizi = 7f;
        ekran.UyariVer(null);
        ekran.HedefVer(null, null);
        ekran.Buyuk(string.Format(Metinler.Al(yazi), Puan), 1.5f);
        PuanYaz();
    }

    void PuanYaz()
    {
        puanZamani = Time.time + 0.1f;
        ekran.PuanVer("mini.1.mesafe", string.Format(Metinler.Al("mini.1.metre"), Puan));
    }

    // ---- Çarpışma: parkurun kendi ölçüsünde (s, yan); kanyonun ve engellerin çarpışması kapalıdır, kamera zıplamaz
    // İki kare arasındaki yol küçük adımlarla taranır
    bool CarpanVar(float s0, float x0, float s1, float x1)
    {
        int adim = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(s1 - s0) / carpmaAdimi));
        for (int i = 1; i <= adim; i++)
            if (CarpanVar(Mathf.Lerp(s0, s1, i / (float)adim), Mathf.Lerp(x0, x1, i / (float)adim))) return true;
        return false;
    }

    bool CarpanVar(float s, float x)
    {
        foreach (Sira r in siralar)
        {
            float ds = s - r.s;
            if (ds < -8f) break;
            if (ds > 8f) continue;
            foreach (Parca p in r.parcalar) if (Degiyor(p, ds, x - Yeri(p, gecen), govde - bagis)) return true;
        }
        return false;
    }

    // yaricap: Storky'nin sayılan yarıçapı (çarpışmada bağışlamalı, diziliş hesabında tam gövde)
    bool Degiyor(Parca p, float ds, float dx, float yaricap)
    {
        float derin = yariDerin[(int)p.tur] + yaricap, en = yariEn[(int)p.tur] - p.dar;
        switch (p.tur)
        {
            case Tur.Duvar: return Mathf.Abs(ds) < derin && dx * p.yon > -yaricap;
            case Tur.Kemer: return Mathf.Abs(ds) < derin && Mathf.Abs(dx) > en - yaricap;
            case Tur.Sal: return Mathf.Abs(ds) < derin && Mathf.Abs(dx) < en + yaricap;
            default: return dx * dx + ds * ds < (en + yaricap) * (en + yaricap);
        }
    }

    // Salın o anki yeri; ötekiler durur
    static float Yeri(Parca p, float zaman) => p.genlik > 0f ? p.x + p.genlik * Mathf.Sin(zaman * p.hizi / p.genlik + p.x) : p.x;

    // ---- Diziliş: görünmeyen uzaklığa kadar hazır durur, geride kalan kaldırılır
    void Doldur()
    {
        while (siralar.Count > 0 && siralar[0].s < yol - 45f)
        {
            Sira r = siralar[0];
            siralar.RemoveAt(0);
            for (int i = 0; i < r.nesneler.Count; i++) { r.nesneler[i].gameObject.SetActive(false); havuz[(int)r.parcalar[i].tur].Push(r.nesneler[i]); }
        }
        while (son == null || son.s < yol + Mathf.Min(dizilisUfku, Uzunluk - 220f))
        {
            son = SiradakiSira(son, ref duzen, ref satir);
            siralar.Add(son);
            foreach (Parca p in son.parcalar)
            {
                Transform t = havuz[(int)p.tur].Count > 0 ? havuz[(int)p.tur].Pop() : EngelKur(p.tur);
                son.nesneler.Add(t);
                Yerlestir(t, p, son.s, 0f);
                t.gameObject.SetActive(true);
            }
        }
    }

    // Yeni düzene geçiş: önce alıştırma sırası, sonra havuzdan bir öncekinden farklı rastgele düzen; her biri rastgele aynalı
    void DuzenSec(int duzenNo)
    {
        if (duzenNo < akis.Length) secilen = akis[duzenNo];
        else
        {
            int yeni = secilen;
            while (yeni == secilen) yeni = havuzDuzenleri[Random.Range(0, havuzDuzenleri.Length)];
            secilen = yeni;
        }
        aynaYonu = Random.value < 0.5f ? -1 : 1;
    }

    // Düzenden sıradaki satır: önceki satırın her boşluğundan yetişilecek kadar ileriye konur
    public Sira SiradakiSira(Sira once, ref int duzenNo, ref int satirNo)
    {
        if (satirNo == 0) DuzenSec(duzenNo);
        Parca[][] duzeni = duzenler[secilen];
        float oncekiS = once != null ? once.s : 0f, hiz = Hiz(oncekiS), zor = Mathf.InverseLerp(hizBasi, hizSonu, hiz);
        float daralma = Mathf.InverseLerp(daralmaYolu.x, daralmaYolu.y, oncekiS);

        var r = new Sira();
        foreach (Parca taban in duzeni[satirNo])
        {
            Parca p = aynaYonu < 0 ? taban.Ayna() : taban;
            // tek duran kalın sütunun yerine bazen gezen sal
            if (p.tur == Tur.KalinSutun && duzeni[satirNo].Length == 1 && oncekiS > salCogalir && Random.value < salOrani) p = L(p.x, ekSalGenligi);
            if (p.tur == Tur.Duvar) p.x -= p.yon * duvarDaralmasi * daralma;
            if (p.tur == Tur.Kemer) p.dar = kemerDaralmasi * daralma;
            if (p.tur == Tur.Sal) p.hizi = Mathf.Lerp(salHizi.x, salHizi.y, Mathf.InverseLerp(salHizlanma.x, salHizlanma.y, oncekiS));
            r.parcalar.Add(p);
            r.derin = Mathf.Max(r.derin, yariDerin[(int)p.tur]);
        }
        Bosluklar(r, 0f);
        bool ilkSatir = satirNo == 0;
        if (++satirNo >= duzeni.Length) { satirNo = 0; duzenNo++; }
        if (once == null) { r.s = ilkEngel; return r; }

        // ilerledikçe geniş boşlukların ortasına bir sütun daha
        bool salli = r.parcalar.Exists(p => p.tur == Tur.Sal);
        if (oncekiS > fazladanBaslar && !salli)
        {
            float genis = Mathf.Lerp(fazladanBosluk.x, fazladanBosluk.y, daralma);
            for (int i = 0; i < r.bosluklar.Count; i++)
            {
                Vector2 b = r.bosluklar[i];
                if (b.y - b.x < genis) continue;
                r.parcalar.Add(S((b.x + b.y) * 0.5f));
                r.derin = Mathf.Max(r.derin, yariDerin[(int)Tur.Sutun]);
                Bosluklar(r, 0f);
                break;
            }
        }

        // en kötü durumda yana ne kadar gitmek gerekir: her boşluğun ortasından yeni boşlukların en yakınına.
        // Sallı sırada salın iki uçta ve ortada olduğu durumların en kötüsü alınır
        float gerek = 0f;
        for (int kayma = salli ? -1 : 0; kayma <= (salli ? 1 : 0); kayma++)
        {
            if (salli) Bosluklar(r, kayma);
            foreach (Vector2 a in once.bosluklar)
            {
                float x = (a.x + a.y) * 0.5f, enYakin = 99f;
                foreach (Vector2 b in r.bosluklar) enYakin = Mathf.Min(enYakin, x < b.x ? b.x - x + 1.5f : x > b.y ? x - b.y + 1.5f : 0f);
                gerek = Mathf.Max(gerek, enYakin);
            }
        }
        if (salli) Bosluklar(r, 0f);

        float donus = Mathf.Lerp(sayilanDonus.x, sayilanDonus.y, zor) * Mathf.Deg2Rad;
        float sure = Mathf.Max(Mathf.Lerp(ritim.x, ritim.y, zor), tepkiSuresi + 2f * Mathf.Sqrt(gerek / (hiz * donus)));
        if (ilkSatir) sure += nefes * Mathf.Lerp(1f, 0.25f, zor);
        r.s = once.s + once.derin + r.derin + hiz * sure;
        return r;
    }

    // Satırın geçilebilen aralıkları. kayma: sallar ortada (0) ya da gezme payının ucunda (-1, 1) sayılır
    void Bosluklar(Sira r, float kayma)
    {
        const float adim = 0.25f;
        r.bosluklar.Clear();
        float sinir = koridorYari - 0.5f, bas = float.NaN;
        for (float x = -sinir; x <= sinir + adim; x += adim)
        {
            bool dolu = x > sinir;
            foreach (Parca p in r.parcalar) dolu |= Degiyor(p, 0f, x - p.x - kayma * p.genlik, govde);
            if (!dolu && float.IsNaN(bas)) bas = x;
            if (!dolu || float.IsNaN(bas)) continue;
            if (x - bas > 2.5f) r.bosluklar.Add(new Vector2(bas, x - adim));
            bas = float.NaN;
        }
    }

    // ---- Nesneler
    GameObject Koy(string kalip, Vector3 yer, float yaw)
    {
        GameObject g = koy(kalip, yer, yaw);
        MiniDart.CarpismaKapat(g);
        return g;
    }

    Transform EngelKur(Tur tur)
    {
        GameObject g = Koy(kaliplar[(int)tur], merkez, 0f);
        foreach (MeshRenderer r in g.GetComponentsInChildren<MeshRenderer>()) r.meshLodSelectionBias = -2f;
        if (tur == Tur.Kemer) kemerOlcegi = g.transform.localScale;
        return g.transform;
    }

    // Duvarın gövdesi kendi +x yönüne uzanır; sola giden duvar arkasını döner. Daralan kemer yana doğru küçültülür
    void Yerlestir(Transform t, Parca p, float s, float zaman)
    {
        Nokta(s, out Vector3 orta, out Vector3 ileri);
        float sallanma = p.tur == Tur.Sal ? 0.12f * Mathf.Sin(zaman * 1.7f + p.x) : 0f;
        if (p.tur == Tur.Kemer) t.localScale = Vector3.Scale(kemerOlcegi, new Vector3(1f - p.dar / yariEn[(int)Tur.Kemer], 1f, 1f));
        t.SetPositionAndRotation(merkez + orta + Sagi(ileri) * Yeri(p, zaman) + Vector3.up * sallanma, Quaternion.Euler(0f, Aci(ileri) + (p.yon < 0f ? 180f : 0f), sallanma * 14f));
    }

    void SallariGezdir()
    {
        foreach (Sira r in siralar)
        {
            if (r.s > yol + 400f) break;
            for (int i = 0; i < r.parcalar.Count; i++) if (r.parcalar[i].genlik > 0f) Yerlestir(r.nesneler[i], r.parcalar[i], r.s, gecen);
        }
    }

    static float Aci(Vector3 yon) => Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg;
}

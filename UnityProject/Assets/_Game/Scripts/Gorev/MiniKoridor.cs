using System.Collections.Generic;
using UnityEngine;

// Roll With It: kanyonda engellerden kaçma (Twisty Canyon). Yükseklik sabittir; sağa sola oyunun kendi dönüşüyle (Air Roll dahil) serbestçe uçulur.
// Akan parkur: Storky denizin üstünde sabit bir yerde durur, yalnızca yana kayar (surucu); engeller, duvarlar ve zemin havuzdan gelip güneyden kuzeye geçer.
// "Sağ / sol" hep oyuncunun gördüğü yöndür; Storky güneye baktığı için dünyada x ters işlenir.
public class MiniKoridor : MiniOyun, LeylekHareket.ISurucu
{
    // Ayarlar: parkur ve hız
    [Header("Parkur")]
    [Tooltip("Storky'nin durduğu yer; yükseklik altındaki yere göre gerekirse artar.")]
    [SerializeField] Vector3 parkur = new Vector3(-3600f, 60f, -1000f);
    [Tooltip("Kanyon beş göze bölünür: engeller gözlere konur, Storky aralarında serbesttir (m).")]
    [SerializeField] float gozEni = 11f;
    [Tooltip("Burnun ileriden en çok sapması ve çubuk bırakılınca ileriye dönüş hızı (derece, derece/sn).")]
    [SerializeField] float enCokSapma = 62f, duzelmeHizi = 65f;
    [SerializeField] float ufuk = 240f, ilkEngel = 75f;

    [Header("Hız")]
    [SerializeField] float hizBasi = 20f, hizSonu = 38f, hizArtisi = 0.3f;

    // Ayarlar: adalet
    [Header("Engeller")]
    [Tooltip("Bir sıra geçilince sıradakine en az süre (sn) ve yana gidilecek her metre için eklenen yol (m).")]
    [SerializeField] float tepkiSuresi = 0.95f, yanaYolPayi = 1.4f;
    [SerializeField] float suruBaslangici = 20f;
    [Range(0f, 1f)] [SerializeField] float suruOlasiligi = 0.3f;
    [Tooltip("Sürü yan göze, Storky'ye bu kadar süre kala geçmeye başlar ve bitirir (sn).")]
    [SerializeField] Vector2 suruGecisi = new Vector2(2.2f, 1.4f);
    [SerializeField] float kusOlcegi = 3f;

    // Ayarlar: kamera
    [Header("Kamera")]
    [SerializeField] float kameraGeride = 10.5f, kameraYukarida = 4.6f, kameraEgimi = 12f, kameraGorusu = 62f, hizGorusu = 12f, kameraYumusakligi = 7f;
    [Tooltip("Kameranın yana kaymayı ve burnun dönüşünü ne kadar izlediği.")]
    [Range(0f, 1f)] [SerializeField] float kameraTakibi = 0.92f, kameraDonusu = 0.45f;

    // Engel türleri: kaya, kemer, sıcak balon, sürü. Yarı ölçüler çarpışma içindir (Storky dahil, biraz hoşgörülü)
    const int gozSayisi = 5, tumGozler = (1 << gozSayisi) - 1;
    const int kaya = 0, kemer = 1, balon = 2, suru = 3, turSayisi = 4;
    static readonly string[] engelKaliplari = { "KanyonKayaEngel01", "KanyonKemerEngel01", "SicakBalonEngel01" };
    static readonly Vector3[] engelBoyu = { new Vector3(10.6f, 22f, 7f), new Vector3(11.4f, 22f, 4f), new Vector3(8.6f, 11.4f, 8.6f) };
    static readonly float[] engelAlcak = { -4f, -4f, -1.9f, 0f };
    static readonly float[] yariEn = { 5.1f, 5.5f, 4.3f, 4.6f };
    static readonly float[] yariBoy = { 3.4f, 2.2f, 3.4f, 2.6f };
    static readonly int[] onHazirlik = { 14, 14, 14, 3 };
    static readonly Vector3[] kusYerleri = { new Vector3(0f, 0f, 1.6f), new Vector3(-3.4f, 1.8f, 0f), new Vector3(3.4f, 1.4f, -0.4f), new Vector3(-2f, -2.2f, -1.4f), new Vector3(2.2f, -1.9f, -1f) };

    class Engel
    {
        public Transform t;
        public int tur;
        public float x, basX, sonX;     // oyuncunun gördüğü yana kayma (m)
    }

    class Sira
    {
        public float yol;               // parkur boyunca yeri (m)
        public int sayi;
        public readonly Engel[] engeller = new Engel[gozSayisi];
    }

    struct Parca
    {
        public Transform t;
        public float yol, x, y;
    }

    // Sahne
    readonly Stack<Engel>[] havuz = new Stack<Engel>[turSayisi];
    readonly List<Sira> siralar = new List<Sira>();
    readonly Stack<Sira> bosSiralar = new Stack<Sira>();
    Parca[] parcalar;
    float duvarDevri, zeminDevri;
    int duvarSayisi;

    // Durum
    bool kuruldu, basladi, carpti;
    int acik = 1 << gozSayisi / 2;      // son sıranın boş gözleri (bit 0 en sol)
    float yanX, sapma, kameraX, kameraSapma;     // oyuncunun gördüğü yana yer (m) ve burnun ileriden sapması (derece, sağ artı)
    float yol, tempo, gecen, sonYol, sonYari, yukseklik, geri, dusme, dusmeHizi, kizarma, puanZamani;
    float donusYaw;
    Vector3 donusYeri;

    // Kurulum
    public override void Kur()
    {
        donusYeri = leylek.transform.position;
        donusYaw = leylek.Yaw;
        tempo = hizBasi;
        yukseklik = parkur.y;
        for (float z = -ufuk; z <= 40f; z += 20f)
            for (int i = 0; i < gozSayisi; i++)
                yukseklik = Mathf.Max(yukseklik, Zemin(parkur.x + GozX(i), parkur.z - z).y + 30f);

        ManzaraKur();
        for (int tur = 0; tur < turSayisi; tur++)
        {
            havuz[tur] = new Stack<Engel>();
            for (int i = 0; i < onHazirlik[tur]; i++) Birak(EngelKur(tur));
        }
        SiralariDoldur();

        var yer = new Vector3(parkur.x, yukseklik, parkur.z);
        leylek.HavayaKoy(yer, 180f, hizBasi);
        leylek.surucu = this;
        OyunKaydi.KonumVer(donusYeri, donusYaw);    // oyun burada kapanırsa kayıt denizin ortasında kalmasın
        giris.ziplamaKapali = true;
        kuruldu = true;
        Diz();
        KameraVer(1f);
        ekran.HedefVer("mini.1.hedef", null);
        PuanYaz();
    }

    public override void Basla() => basladi = true;

    public override void Topla()
    {
        if (giris != null) giris.ziplamaKapali = false;
        if (kamera != null) kamera.SahnedenCik(true);
        if (leylek == null) return;
        if (ReferenceEquals(leylek.surucu, this)) leylek.surucu = null;
        // yarıda bırakıldıysa Storky hâlâ denizin üstündedir: bayrağa döner
        Vector3 p = leylek.transform.position;
        if (!kuruldu || !gameObject.scene.isLoaded || Mathf.Abs(p.x - parkur.x) > 60f || Mathf.Abs(p.z - parkur.z) > 60f) return;
        kuruldu = false;
        leylek.Yerlestir(donusYeri, donusYaw);
        if (kamera != null) kamera.IsinlanmayaUy(donusYaw);
    }

    // Her karede (LeylekHareket çağırır): girdi, akış, çarpışma, Storky ve kamera
    public void Sur(float dt, ref Vector3 konum, ref float yaw, ref float pitch, ref float yatis, ref float hiz)
    {
        if (basladi && !carpti)
        {
            gecen += dt;
            tempo = Mathf.Min(hizSonu, tempo + hizArtisi * dt);
            KendiDonusu(dt, ref sapma, ref yatis);
            // çubuk bırakılınca burun kendiliğinden ileriye döner; kanyonun dışına bakılamaz
            if (Mathf.Abs(giris.Hareket.x) < 0.1f) sapma = Mathf.MoveTowards(sapma, 0f, duzelmeHizi * dt);
            sapma = Mathf.Clamp(sapma, -enCokSapma, enCokSapma);
            float onceki = yol, kenar = gozEni * gozSayisi * 0.5f - 2f;
            yol += tempo * Mathf.Cos(sapma * Mathf.Deg2Rad) * dt;
            yanX += tempo * Mathf.Sin(sapma * Mathf.Deg2Rad) * dt;
            // duvar yakmaz: Storky boyunca kayar, burnu ileriye döner
            if (Mathf.Abs(yanX) > kenar)
            {
                yanX = Mathf.Clamp(yanX, -kenar, kenar);
                if (sapma * yanX > 0f) sapma = Mathf.MoveTowards(sapma, 0f, 260f * dt);
            }
            SiralariDoldur();
            Diz();
            Puan = (int)yol;
            if (Time.time >= puanZamani) PuanYaz();
            Denetle(onceki);
        }

        pitch = 0f;
        if (carpti)
        {
            // sersem dönüş: yatış düze gelir, Storky geri sekip düşer
            yatis = Mathf.MoveTowards(yatis, 0f, 300f * dt);
            sapma = Mathf.MoveTowards(sapma, 0f, 120f * dt);
            geri = Mathf.MoveTowards(geri, 3f, 14f * dt);
            dusmeHizi += 11f * dt;
            dusme += dusmeHizi * dt;
            pitch = -35f;
            kizarma = Mathf.MoveTowards(kizarma, 0f, dt);
            ekran.KenarVer(kizarma);
        }
        yaw = 180f + sapma;
        hiz = tempo;
        konum = new Vector3(parkur.x - yanX, yukseklik - dusme, parkur.z + geri);
        KameraVer(1f - Mathf.Exp(-kameraYumusakligi * dt));
    }

    // Tuş ipucu ilk saniyelerde; öteki uçuş ipuçları oyun sırasında susar (ekrandan önce, her karede)
    void LateUpdate() => ekran.IpucuVer(!Bitti && gecen < 7f ? "mini.1.ipucu" : null);

    // Kamera arkadan izler, dönüşe biraz katılır, hızlandıkça görüş açılır
    void KameraVer(float oran)
    {
        kameraX = Mathf.Lerp(kameraX, yanX * kameraTakibi, oran);
        kameraSapma = Mathf.Lerp(kameraSapma, sapma * kameraDonusu, oran);
        Quaternion yon = Quaternion.Euler(0f, 180f + kameraSapma, 0f);
        Vector3 yer = new Vector3(parkur.x - kameraX, yukseklik + kameraYukarida, parkur.z) - yon * Vector3.forward * kameraGeride;
        kamera.SahneyiTasi(yer, yon * Quaternion.Euler(kameraEgimi, 0f, 0f), kameraGorusu + hizGorusu * Mathf.InverseLerp(hizBasi, hizSonu, tempo), true);
    }

    // Gözün ortası: oyuncunun gördüğü yana yer
    float GozX(int goz) => (goz - (gozSayisi - 1) * 0.5f) * gozEni;

    void PuanYaz()
    {
        puanZamani = Time.time + 0.1f;
        ekran.PuanVer("mini.1.mesafe", string.Format(Metinler.Al("mini.1.metre"), Puan));
    }

    // Çarpışma: bu karede Storky'nin hizasından geçen engellerden biri onun önünde mi
    void Denetle(float onceki)
    {
        foreach (Sira s in siralar)
        {
            float once = s.yol - onceki, simdi = s.yol - yol;
            for (int i = 0; i < s.sayi; i++)
            {
                Engel e = s.engeller[i];
                if (simdi < yariBoy[e.tur] && once > -yariBoy[e.tur] && Mathf.Abs(yanX - e.x) < yariEn[e.tur]) { Carp(); return; }
            }
        }
    }

    void Carp()
    {
        carpti = Bitti = true;
        kizarma = 0.8f;
        dusmeHizi = 0f;
        ekran.HedefVer(null, null);
        ekran.Buyuk(string.Format(Metinler.Al("mini.1.carpti"), Puan), 1.5f);
        PuanYaz();
    }

    // Akış: geçen sıralar havuza döner, ufka kadar yenisi eklenir
    void SiralariDoldur()
    {
        while (siralar.Count > 0 && siralar[0].yol - yol < -30f)
        {
            Sira s = siralar[0];
            siralar.RemoveAt(0);
            for (int i = 0; i < s.sayi; i++) Birak(s.engeller[i]);
            s.sayi = 0;
            bosSiralar.Push(s);
        }
        while (siralar.Count == 0 || sonYol - yol < ufuk) SiraEkle();
    }

    // Yeni sıra: en az bir göz boş; önceki sıranın her boş gözünden yetişilecek kadar ara bırakılır
    void SiraEkle()
    {
        float zorluk = Mathf.InverseLerp(hizBasi, hizSonu, tempo);
        int kapali = 0;
        for (int deneme = 0; deneme < 5; deneme++)
        {
            // 2-3 kapalı gözle başlar, sonunda 3-4
            int sayi = 2 + (Random.value < Mathf.Lerp(0.35f, 1f, zorluk) ? 1 : 0) + (Random.value < Mathf.Lerp(0f, 0.55f, zorluk) ? 1 : 0);
            kapali = 0;
            while (sayi > 0)
            {
                int b = 1 << Random.Range(0, gozSayisi);
                if ((kapali & b) != 0) continue;
                kapali |= b;
                sayi--;
            }
            if ((kapali & acik) == acik || Random.value < 0.3f) break;    // çoğunlukla oyuncuyu kıpırdatır
        }
        int yeniAcik = tumGozler & ~kapali;

        // en kötü durumda kaç göz yana gitmek gerekir
        int gerek = 0;
        for (int a = 0; a < gozSayisi; a++)
        {
            if ((acik & 1 << a) == 0) continue;
            int enYakin = gozSayisi;
            for (int b = 0; b < gozSayisi; b++)
                if ((yeniAcik & 1 << b) != 0) enYakin = Mathf.Min(enYakin, Mathf.Abs(a - b));
            gerek = Mathf.Max(gerek, enYakin);
        }
        float sureAraligi = tepkiSuresi + Random.Range(0.1f, 0.9f) * Mathf.Lerp(1f, 0.25f, zorluk);

        // sürü: boş bir komşu gözde görünür, sonra kapatacağı göze geçer
        int suruGozu = -1, suruBasi = -1;
        if (gecen >= suruBaslangici && havuz[suru].Count > 0 && Random.value < suruOlasiligi)
        {
            int ilk = Random.Range(0, gozSayisi);
            for (int i = 0; i < gozSayisi && suruGozu < 0; i++)
            {
                int a = (ilk + i) % gozSayisi;
                if ((kapali & 1 << a) == 0) continue;
                if (a > 0 && (yeniAcik & 1 << (a - 1)) != 0) { suruGozu = a; suruBasi = a - 1; }
                else if (a < gozSayisi - 1 && (yeniAcik & 1 << (a + 1)) != 0) { suruGozu = a; suruBasi = a + 1; }
            }
        }

        Sira s = bosSiralar.Count > 0 ? bosSiralar.Pop() : new Sira();
        float yari = 0f;
        for (int a = 0; a < gozSayisi; a++)
        {
            if ((kapali & 1 << a) == 0) continue;
            int tur = a == suruGozu ? suru : Random.Range(kaya, suru);
            Engel e = havuz[tur].Count > 0 ? havuz[tur].Pop() : EngelKur(tur);
            e.sonX = GozX(a);
            e.basX = a == suruGozu ? GozX(suruBasi) : e.sonX;
            e.x = e.basX;
            e.t.gameObject.SetActive(true);
            s.engeller[s.sayi++] = e;
            yari = Mathf.Max(yari, yariBoy[tur]);
        }

        // ara, sıra Storky'ye vardığı andaki hıza göre
        float varisHizi = Mathf.Min(hizSonu, tempo + hizArtisi * (Mathf.Max(0f, sonYol - yol) + 40f) / tempo);
        s.yol = siralar.Count == 0 && sonYol <= 0f ? ilkEngel : sonYol + sonYari + yari + varisHizi * sureAraligi + gerek * gozEni * yanaYolPayi;
        sonYol = s.yol;
        sonYari = yari;
        acik = yeniAcik;
        siralar.Add(s);
    }

    // Parkurdaki her şeyin o anki yeri
    void Diz()
    {
        foreach (Sira s in siralar)
        {
            float d = s.yol - yol;
            for (int i = 0; i < s.sayi; i++)
            {
                Engel e = s.engeller[i];
                if (e.tur == suru) e.x = Mathf.Lerp(e.basX, e.sonX, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(suruGecisi.x, suruGecisi.y, d / tempo)));
                // geçilen engel kameranın içinden geçmesin
                float asagi = d < -yariBoy[e.tur] - 1.5f ? 2000f : 0f;
                e.t.position = new Vector3(parkur.x - e.x, yukseklik + engelAlcak[e.tur] - asagi, parkur.z - d);
            }
        }
        for (int i = 0; i < parcalar.Length; i++)
        {
            if (parcalar[i].yol - yol < -45f) parcalar[i].yol += i < duvarSayisi ? duvarDevri : zeminDevri;
            parcalar[i].t.position = new Vector3(parkur.x + parcalar[i].x, parcalar[i].y, parkur.z - (parcalar[i].yol - yol));
        }
    }

    // İki yanda kanyon duvarı, altta parça parça zemin
    void ManzaraKur()
    {
        const float duvarAraligi = 22f, zeminAraligi = 28f;
        float duvarUzakligi = gozEni * gozSayisi * 0.5f + 11f;
        int duvar = Mathf.CeilToInt((ufuk + 70f) / duvarAraligi), zemin = Mathf.CeilToInt((ufuk + 70f) / zeminAraligi);
        duvarSayisi = duvar * 2;
        duvarDevri = duvar * duvarAraligi;
        zeminDevri = zemin * zeminAraligi;
        parcalar = new Parca[duvarSayisi + zemin];
        for (int i = 0; i < duvarSayisi; i++)
        {
            float boy = Random.Range(34f, 52f), yan = i % 2 == 0 ? -1f : 1f;
            Transform t = Sigdir("KanyonKayasi0" + Random.Range(1, 5), new Vector3(Random.Range(17f, 21f), boy, Random.Range(25f, 30f)), Random.Range(0, 4) * 90f);
            parcalar[i] = new Parca { t = t, yol = -40f + (i / 2) * duvarAraligi, x = yan * (duvarUzakligi + Random.Range(0f, 4f)), y = yukseklik - 22f + boy * 0.5f };
        }
        for (int i = 0; i < zemin; i++)
        {
            Transform t = Sigdir("KanyonKayasi0" + (1 + i % 4), new Vector3(gozEni * gozSayisi + 26f, 6f, 36f), Random.Range(0, 4) * 90f);
            parcalar[duvarSayisi + i] = new Parca { t = t, yol = -40f + i * zeminAraligi, x = Random.Range(-3f, 3f), y = yukseklik - 18f - (i % 2) * 0.4f };
        }
    }

    // Engel havuzu. Sürü hiç kapatılmaz (her açılışta bütün canlılar yeniden taranır), uzağa bırakılır
    Engel EngelKur(int tur)
    {
        if (tur != suru) return new Engel { tur = tur, t = Sigdir(engelKaliplari[tur], engelBoyu[tur], 0f) };

        Transform kok = new GameObject("Suru").transform;
        kok.SetParent(transform, false);
        kok.SetPositionAndRotation(new Vector3(parkur.x, yukseklik, parkur.z - ufuk), Quaternion.identity);
        for (int i = 0; i < kusYerleri.Length; i++)
        {
            GameObject g = koy(i % 2 == 0 ? "Marti01" : "Marti02", kok.position + kusYerleri[i], 0f);
            g.transform.SetParent(kok, true);
            g.transform.localScale *= kusOlcegi;
            MiniDart.CarpismaKapat(g);
            if (!g.TryGetComponent(out Koylu kus)) continue;
            kus.gorunmeMesafesi = 600f;
            kus.bakmaMesafesi = 0f;
            kus.UcanYap();
            kus.DurusVer("KanatCirpma");
        }
        return new Engel { tur = tur, t = kok };
    }

    void Birak(Engel e)
    {
        if (e.tur == suru) e.t.position = new Vector3(parkur.x, -2000f, parkur.z);
        else e.t.gameObject.SetActive(false);
        havuz[e.tur].Push(e);
    }

    // Kalıbı ortasından tutan ve istenen ölçüye esneten kap
    Transform Sigdir(string kalip, Vector3 boyut, float yaw)
    {
        Transform kok = new GameObject(kalip + "Kap").transform;
        kok.SetParent(transform, false);
        kok.rotation = Quaternion.identity;
        GameObject g = koy(kalip, kok.position, yaw);
        Bounds b = MiniDart.Kapsam(g);
        g.transform.position += kok.position - b.center;
        g.transform.SetParent(kok, true);
        kok.localScale = new Vector3(boyut.x / Mathf.Max(0.05f, b.size.x), boyut.y / Mathf.Max(0.05f, b.size.y), boyut.z / Mathf.Max(0.05f, b.size.z));
        MiniDart.CarpismaKapat(g);
        return kok;
    }
}

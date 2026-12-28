using System.Collections.Generic;
using UnityEngine;

// Roll With It: üç koridorda Air Roll ile kaçma (Twisty Canyon). Akan parkur: Storky denizin üstünde sabit bir yerde durur,
// yalnızca koridor değiştirir (surucu); engeller, duvarlar ve zemin havuzdan gelip güneyden kuzeye geçer.
// "Sağ / sol" hep oyuncunun gördüğü yöndür; Storky güneye baktığı için dünyada x ters işlenir.
public class MiniKoridor : MiniOyun, LeylekHareket.ISurucu
{
    // Ayarlar: parkur ve hız
    [Header("Parkur")]
    [Tooltip("Storky'nin durduğu yer; yükseklik altındaki yere göre gerekirse artar.")]
    [SerializeField] Vector3 parkur = new Vector3(-3600f, 60f, -1000f);
    [SerializeField] float seritAraligi = 14f, gecisSuresi = 0.28f;
    [SerializeField] float ufuk = 240f, ilkEngel = 75f;

    [Header("Hız")]
    [SerializeField] float hizBasi = 18f, hizSonu = 42f, hizArtisi = 0.4f;

    // Ayarlar: adalet
    [Header("Engeller")]
    [Tooltip("Bir sıra geçilince sıradakine en az süre (sn); iki koridor geçmek gerekiyorsa ikincisi.")]
    [SerializeField] float tepkiSuresi = 0.75f, ikiSeritSuresi = 1.1f;
    [SerializeField] float suruBaslangici = 20f;
    [Range(0f, 1f)] [SerializeField] float suruOlasiligi = 0.3f;
    [Tooltip("Sürü yan koridora, Storky'ye bu kadar süre kala geçmeye başlar ve bitirir (sn).")]
    [SerializeField] Vector2 suruGecisi = new Vector2(2.2f, 1.4f);
    [SerializeField] float kusOlcegi = 3f;

    // Ayarlar: kamera
    [Header("Kamera")]
    [SerializeField] float kameraGeride = 11f, kameraYukarida = 5.5f, kameraEgimi = 14f, kameraGorusu = 68f;
    [Range(0f, 1f)] [SerializeField] float kameraTakibi = 0.7f;

    // Engel türleri: kaya, kemer, sıcak balon, sürü. Yarı ölçüler çarpışma içindir (Storky dahil, biraz hoşgörülü)
    const int kaya = 0, kemer = 1, balon = 2, suru = 3, turSayisi = 4;
    static readonly string[] engelKaliplari = { "KanyonKayaEngel01", "KanyonKemerEngel01", "SicakBalonEngel01" };
    static readonly Vector3[] engelBoyu = { new Vector3(12.5f, 22f, 7f), new Vector3(13.6f, 22f, 4f), new Vector3(9f, 12f, 9f) };
    static readonly float[] engelAlcak = { -4f, -4f, -1.9f, 0f };
    static readonly float[] yariEn = { 6.4f, 6.8f, 4.6f, 5f };
    static readonly float[] yariBoy = { 3.4f, 2.2f, 3.4f, 2.6f };
    static readonly int[] onHazirlik = { 10, 10, 10, 3 };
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
        public readonly Engel[] engeller = new Engel[3];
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
    bool kuruldu, basladi, carpti, oncekiSol, oncekiSag;
    int serit, acik = 2;                // serit: -1 sol, 0 orta, 1 sağ; acik: son sıranın boş koridorları (bit 0 sol)
    float seritX, yol, tempo, gecen, sonYol, sonYari, yukseklik, geri, dusme, dusmeHizi, kizarma, puanZamani;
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
            for (int i = -1; i <= 1; i++)
                yukseklik = Mathf.Max(yukseklik, Zemin(parkur.x + i * seritAraligi, parkur.z - z).y + 30f);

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
        KameraVer();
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
        bool sol = giris.RollSol, sag = giris.RollSag;
        if (basladi && !carpti)
        {
            if (sol && !oncekiSol) serit = Mathf.Max(-1, serit - 1);
            if (sag && !oncekiSag) serit = Mathf.Min(1, serit + 1);
            gecen += dt;
            tempo = Mathf.Min(hizSonu, tempo + hizArtisi * dt);
            float onceki = yol;
            yol += tempo * dt;
            seritX = Mathf.MoveTowards(seritX, serit * seritAraligi, seritAraligi / gecisSuresi * dt);
            yatis = Mathf.MoveTowards(yatis, serit * 360f, 360f / gecisSuresi * dt);    // her koridor tam bir varil dönüşü
            SiralariDoldur();
            Diz();
            Puan = (int)yol;
            if (Time.time >= puanZamani) PuanYaz();
            Denetle(onceki);
        }
        oncekiSol = sol;
        oncekiSag = sag;

        pitch = 0f;
        if (carpti)
        {
            // sersem dönüş: yatış düze gelir, Storky geri sekip düşer
            yatis = Mathf.MoveTowards(yatis, 0f, 900f * dt);
            geri = Mathf.MoveTowards(geri, 3f, 14f * dt);
            dusmeHizi += 11f * dt;
            dusme += dusmeHizi * dt;
            pitch = -35f;
            kizarma = Mathf.MoveTowards(kizarma, 0f, dt);
            ekran.KenarVer(kizarma);
        }
        yaw = 180f;
        hiz = tempo;
        konum = new Vector3(parkur.x - seritX, yukseklik - dusme, parkur.z + geri);
        KameraVer();
    }

    // Tuş ipucu ilk saniyelerde; öteki uçuş ipuçları oyun sırasında susar (ekrandan önce, her karede)
    void LateUpdate() => ekran.IpucuVer(!Bitti && gecen < 7f ? "mini.1.ipucu" : null);

    void KameraVer()
    {
        var yer = new Vector3(parkur.x - seritX * kameraTakibi, yukseklik + kameraYukarida, parkur.z + kameraGeride);
        kamera.SahneyiTasi(yer, Quaternion.Euler(kameraEgimi, 180f, 0f), kameraGorusu, true);
    }

    void PuanYaz()
    {
        puanZamani = Time.time + 0.1f;
        ekran.PuanVer("mini.1.mesafe", string.Format(Metinler.Al("mini.1.metre"), Puan));
    }

    // Çarpışma: bu karede Storky'nin hizasından geçen engellerden biri onun koridorunda mı
    void Denetle(float onceki)
    {
        foreach (Sira s in siralar)
        {
            float once = s.yol - onceki, simdi = s.yol - yol;
            for (int i = 0; i < s.sayi; i++)
            {
                Engel e = s.engeller[i];
                if (simdi < yariBoy[e.tur] && once > -yariBoy[e.tur] && Mathf.Abs(seritX - e.x) < yariEn[e.tur]) { Carp(); return; }
            }
        }
    }

    void Carp()
    {
        carpti = Bitti = true;
        kizarma = 0.8f;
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

    // Yeni sıra: en az bir koridor boş; önceki sıranın her boş koridorundan yetişilecek kadar ara bırakılır
    void SiraEkle()
    {
        float zorluk = Mathf.InverseLerp(hizBasi, hizSonu, tempo);
        int kapali = 0;
        for (int deneme = 0; deneme < 4; deneme++)
        {
            int a = Random.Range(0, 3);
            kapali = 1 << a;
            if (Random.value < Mathf.Lerp(0.3f, 0.75f, zorluk)) kapali |= 1 << (a + Random.Range(1, 3)) % 3;
            if ((kapali & acik) != 0 || Random.value < 0.25f) break;    // çoğunlukla oyuncuyu kıpırdatır
        }
        int yeniAcik = 7 & ~kapali;

        // en kötü durumda kaç koridor geçmek gerekir
        int gerek = 0;
        for (int a = 0; a < 3; a++)
        {
            if ((acik & 1 << a) == 0) continue;
            int enYakin = 2;
            for (int b = 0; b < 3; b++)
                if ((yeniAcik & 1 << b) != 0) enYakin = Mathf.Min(enYakin, Mathf.Abs(a - b));
            gerek = Mathf.Max(gerek, enYakin);
        }
        float sureAraligi = (gerek >= 2 ? ikiSeritSuresi : tepkiSuresi) + Random.Range(0.1f, 0.9f) * Mathf.Lerp(1f, 0.3f, zorluk);

        // sürü: boş bir komşu koridorda görünür, sonra kapatacağı koridora geçer
        int suruSeridi = -1, suruBasi = -1;
        if (gecen >= suruBaslangici && havuz[suru].Count > 0 && Random.value < suruOlasiligi)
        {
            int ilk = Random.Range(0, 3);
            for (int i = 0; i < 3 && suruSeridi < 0; i++)
            {
                int a = (ilk + i) % 3;
                if ((kapali & 1 << a) == 0) continue;
                if (a > 0 && (yeniAcik & 1 << (a - 1)) != 0) { suruSeridi = a; suruBasi = a - 1; }
                else if (a < 2 && (yeniAcik & 1 << (a + 1)) != 0) { suruSeridi = a; suruBasi = a + 1; }
            }
        }

        Sira s = bosSiralar.Count > 0 ? bosSiralar.Pop() : new Sira();
        float yari = 0f;
        for (int a = 0; a < 3; a++)
        {
            if ((kapali & 1 << a) == 0) continue;
            int tur = a == suruSeridi ? suru : Random.Range(kaya, suru);
            Engel e = havuz[tur].Count > 0 ? havuz[tur].Pop() : EngelKur(tur);
            e.sonX = (a - 1) * seritAraligi;
            e.basX = a == suruSeridi ? (suruBasi - 1) * seritAraligi : e.sonX;
            e.x = e.basX;
            e.t.gameObject.SetActive(true);
            s.engeller[s.sayi++] = e;
            yari = Mathf.Max(yari, yariBoy[tur]);
        }

        // ara, sıra Storky'ye vardığı andaki hıza göre
        float varisHizi = Mathf.Min(hizSonu, tempo + hizArtisi * (Mathf.Max(0f, sonYol - yol) + 40f) / tempo);
        s.yol = siralar.Count == 0 && sonYol <= 0f ? ilkEngel : sonYol + sonYari + yari + varisHizi * sureAraligi;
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
        const float duvarAraligi = 22f, zeminAraligi = 28f, duvarUzakligi = 35f;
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
            Transform t = Sigdir("KanyonKayasi0" + (1 + i % 4), new Vector3(66f, 6f, 36f), Random.Range(0, 4) * 90f);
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

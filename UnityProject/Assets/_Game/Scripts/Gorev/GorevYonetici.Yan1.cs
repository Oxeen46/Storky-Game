using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Yan görev 1-6: Percy's Perfect Perch, Wake-Up Call, Not a Single Flap, Five Ducklings, Runaway Post (pano) ve Omar's Dare (açık dünya)
public partial class GorevYonetici
{
    // Ayarlar: yan görev 1-3
    [Header("Yan görev 1-3")]
    [SerializeField] Vector3 yanPercyEvi = new Vector3(-3396f, 56f, 182f);
    [SerializeField] float yanTunemeSuresi = 3f;
    [SerializeField] Vector3 yanMeydan = new Vector3(-2807f, 13f, -76f);
    [SerializeField] Vector3 yanHorozYeri = new Vector3(-2803f, 13.5f, -82f);
    [SerializeField] float yanUyandirmaHizi = 16f, yanUyandirmaUzakligi = 6f, yanUyandirmaSuresi = 120f;
    [SerializeField] Vector3 yanAlderYeri = new Vector3(-2514f, 32.6f, 26f);
    [SerializeField] Vector3 yanFener = new Vector3(-1924f, 2f, 72f);
    [SerializeField] float yanSutunCapi = 40f, yanSutunBoyu = 120f;

    // Ayarlar: yan görev 4-6
    [Header("Yan görev 4-6")]
    [SerializeField] Vector3 yanAnneYeri = new Vector3(-2274f, 0.35f, 317.5f);
    [SerializeField] float yanYavruYuksekligi = 6f, yanYavruHizi = 13f, yanKopmaHizi = 17f, yanKopmaSuresi = 1f;
    [SerializeField] Vector3 yanLimanYeri = new Vector3(-2415f, 0f, -380f);
    [Tooltip("Güvercin hızı (m/s): sakin, kaçarken, yorgunken.")]
    [SerializeField] Vector3 yanGuvercinHizlari = new Vector3(9f, 15f, 7f);
    [SerializeField] float yanYakalamaUzakligi = 4.5f, yanYakalamaSuresi = 1f, yanBelirmeUzakligi = 130f;
    [SerializeField] float yanOmarHizi = 15.5f;

    // Durum
    Vector3? yanPercyCatisi;        // Percy'nin taşındığı alçak çatı (bir kez aranır)
    bool yanYarista;                // Omar rakip olarak uçuyor; avluda bekleyeni gizlenir

    // Kayıt
    void YanlariEkle1(List<Is> l)
    {
        l.Add(new Is { no = 1, tur = IsTuru.Pano, kisi = "Percy01", acilis = 2, tanis = YanPercyTanis, oyun = YanPercy, kalici = YanPercyKalici });
        l.Add(new Is { no = 2, tur = IsTuru.Pano, kisi = "Horoz01", yer = yanHorozYeri, yon = 20f, ad = "kisi.horoz", acilis = 2, tanis = YanHorozTanis, oyun = YanHoroz });
        l.Add(new Is { no = 3, tur = IsTuru.Pano, kisi = "SivilLeylek01", yer = yanAlderYeri, yon = 90f, ad = "kisi.alder", acilis = 4, tanis = YanAlderTanis, oyun = YanAlder, kalici = YanAlderKalici });
        l.Add(new Is { no = 4, tur = IsTuru.Pano, kisi = "Ordek02", ad = "kisi.anneOrdek", acilis = 1, tanis = YanOrdekTanis, oyun = YanOrdek, kalici = YanOrdekKalici });
        l.Add(new Is { no = 5, tur = IsTuru.Pano, kisi = "Guvercin01", ad = "kisi.postaci", acilis = 3, tanis = YanPostaTanis, oyun = YanPosta, kalici = YanPostaKalici });

        Transform o = Yer("AvluOmar");
        var omar = new Is { no = 6, tur = IsTuru.Acik, kisi = "Omar01", yer = o.position + o.right * 2.5f, yon = o.eulerAngles.y, acilis = 3, tanis = YanOmarTanis, oyun = YanOmar };
        l.Add(omar);

        // Bekleyen Omar ortada durmaz: ana görevde avluda zaten bir Omar varken, biten görevden kalan Omar gidene kadar ve yarış bittikten sonra
        var ikiz = gameObject.AddComponent<YanKisiYeri>();
        ikiz.bul = () => omar.nesne != null ? omar.nesne.transform : null;
        ikiz.etkin = () => yanYarista && !serbestGun || suren != omar && (omar.Bitti || !serbestGun || KalanVar("Omar01"));
        ikiz.hedef = asil => asil + Vector3.down * 300f;
    }

    // Ortak: kuş evleri ve yüzeyler

    static float YanYon(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
    static Vector3 YanAci(float derece) => Quaternion.Euler(0f, derece, 0f) * Vector3.forward;

    // Çarpıştırıcının ait olduğu kuş evi (yoksa null)
    static Transform YanEvKoku(Transform t)
    {
        Transform ev = null;
        for (; t != null; t = t.parent)
            if (t.name.StartsWith("KusEvi")) ev = t;
        return ev;
    }

    // Çevredeki kuş evleri, yakından uzağa
    List<(Transform ev, Bounds b)> YanEvler(Vector3 merkez, float yaricap)
    {
        var l = new List<(Transform ev, Bounds b)>();
        var gorulen = new HashSet<Transform>();
        foreach (Collider c in Physics.OverlapSphere(merkez, yaricap, ~(1 << 2), QueryTriggerInteraction.Ignore))
        {
            Transform ev = YanEvKoku(c.transform);
            if (ev == null || !gorulen.Add(ev) || ev.IsChildOf(transform)) continue;
            Renderer[] r = ev.GetComponentsInChildren<Renderer>();
            if (r.Length == 0) continue;
            Bounds b = r[0].bounds;
            for (int i = 1; i < r.Length; i++) b.Encapsulate(r[i].bounds);
            l.Add((ev, b));
        }
        l.Sort((x, y) => Yatay(x.b.center - merkez).CompareTo(Yatay(y.b.center - merkez)));
        return l;
    }

    // En üstteki yüzey verilen eve mi ait (ev null ise her yüzey sayılır)
    static bool YanCati(Transform ev, float x, float z, out RaycastHit h) =>
        Physics.Raycast(new Vector3(x, 400f, z), Vector3.down, out h, 450f, ~(1 << 2), QueryTriggerInteraction.Ignore)
        && (ev == null || h.collider.transform.IsChildOf(ev));

    // Verilen yükseklikten aşağıdaki zemin ya da su yüzü
    static float YanYuzey(float x, float z, float ustten) =>
        Physics.Raycast(new Vector3(x, ustten, z), Vector3.down, out RaycastHit h, ustten + 20f, ~(1 << 2), QueryTriggerInteraction.Ignore) ? Mathf.Max(0f, h.point.y) : 0f;

    // ---- Yan 1: Percy's Perfect Perch ----

    IEnumerator YanPercyTanis(Canli percy) => Konus(false, (null, "yan.1.a1"), (percy, "yan.1.s1"), (null, "yan.1.s2"), (percy, "yan.1.s3"));

    IEnumerator YanPercy(Canli percy)
    {
        Vector3[] tunekler = YanTunekler();
        float[] yaricaplar = { 2.5f, 1.8f, 0.9f };
        string[] hedefler = { "yan.1.h.teras", "yan.1.h.sirt", "yan.1.h.direk" };
        for (int i = 0; i < tunekler.Length; i++)
        {
            float sure = 0f;
            int nota = 0;
            while (sure < yanTunemeSuresi)
            {
                if (!Serbest) { yield return null; continue; }
                Vector3 d = leylek.transform.position - tunekler[i];
                if (Yerde && Yatay(d) < yaricaplar[i] && Mathf.Abs(d.y) < 1.3f) sure += Time.deltaTime;
                else
                {
                    if (sure > 0.5f) ekran.Bildir("yan.1.ad", "yan.1.h.kaydi");
                    sure = 0f;
                }
                // Üçüncü nota yerine bitişteki bildirim sesi duyulur
                if (sure <= 0f) nota = 0;
                else if (nota < 2 && sure >= yanTunemeSuresi * (nota + 1) / 3f) SesCalar.Cal(SesAdi.Isabet, cesit: nota++);
                HedefGoster(hedefler[i], tunekler[i], 1.5f, yaricaplar[i], i + 1);
                if (Gec()) { TestYerde(tunekler[i]); break; }
                ekran.GostergeVer(sure > 0f ? sure / yanTunemeSuresi : (float?)null, "yan.1.h.dur");
                yield return null;
            }
            ekran.GostergeVer(null);
            HedefKapat();
            ekran.Bildir("yan.1.ad", "yan.1.h.tamam");
        }
        yield return KonusmayaGit(percy, "yan.1.h.don");
        yield return Konus(false, (null, "yan.1.s4"), (percy, "yan.1.s5"), (null, "yan.1.s6"), (percy, "yan.1.s7"));
    }

    // Üç tünek: geniş teras, eğik çatının sırtı ve ince direk (direği görev koyar)
    Vector3[] YanTunekler()
    {
        var evler = YanEvler(yanPercyEvi, 80f);
        int n = evler.Count;
        var teras = new Vector3[n];
        var sirt = new Vector3[n];
        var tepe = new Vector3[n];
        var terasPuani = new float[n];
        var sirtY = new float[n];
        for (int e = 0; e < n; e++)
        {
            (Transform ev, Bounds b) = evler[e];
            terasPuani[e] = sirtY[e] = float.MinValue;
            tepe[e] = new Vector3(b.center.x, b.min.y, b.center.z);
            for (float x = b.min.x + 0.3f; x < b.max.x; x += 0.6f)
                for (float z = b.min.z + 0.3f; z < b.max.z; z += 0.6f)
                {
                    if (!YanCati(ev, x, z, out RaycastHit h) || h.normal.y < 0.65f) continue;
                    Vector3 p = h.point;
                    if (p.y < b.min.y + 1.5f) continue;
                    if (p.y > tepe[e].y) tepe[e] = p;

                    // Düzlük: 1 ve 2 m çevresinde aynı yükseklikteki nokta sayısı
                    int duz = 0;
                    for (int k = 0; k < 16; k++)
                    {
                        Vector3 q = p + YanAci(k * 45f) * (k < 8 ? 1f : 2f);
                        if (YanCati(ev, q.x, q.z, out RaycastHit h2) && Mathf.Abs(h2.point.y - p.y) < 0.2f) duz++;
                    }
                    float puan = duz * 1000f + p.y;
                    if (duz >= 6 && puan > terasPuani[e]) { terasPuani[e] = puan; teras[e] = p; }

                    if (p.y > sirtY[e] && (YanSirtMi(ev, p, ev.right, ev.forward) || YanSirtMi(ev, p, ev.forward, ev.right))) { sirtY[e] = p.y; sirt[e] = p; }
                }
        }

        // Teras en düz evde, sırt başka bir evde; bulunmazsa en yüksek noktalar
        int t = -1, s = -1;
        for (int e = 0; e < n; e++) if (terasPuani[e] > float.MinValue && (t < 0 || terasPuani[e] > terasPuani[t])) t = e;
        for (int e = 0; e < n; e++) if (e != t && sirtY[e] > float.MinValue && (s < 0 || sirtY[e] > sirtY[s])) s = e;
        Vector3 birinci = t >= 0 ? teras[t] : n > 0 ? tepe[0] : Ust(yanPercyEvi.x, yanPercyEvi.z);
        Vector3 ikinci = s >= 0 ? sirt[s] : Vector3.zero;
        if (s < 0)
        {
            for (int e = 0; e < n; e++) if (e != t && (s < 0 || tepe[e].y - evler[e].b.min.y > tepe[s].y - evler[s].b.min.y)) s = e;
            ikinci = s >= 0 ? tepe[s] : Ust(yanPercyEvi.x + 8f, yanPercyEvi.z);
        }
        return new[] { birinci, ikinci, YanDirek(birinci) };
    }

    // Eksen boyunca iki yanı da alçalan, öbür eksende düz kalan nokta
    static bool YanSirtMi(Transform ev, Vector3 p, Vector3 yamac, Vector3 boy)
    {
        yamac = Duz(yamac).normalized * 0.9f;
        boy = Duz(boy).normalized * 0.6f;
        for (int k = -1; k <= 1; k += 2)
        {
            Vector3 a = p + yamac * k, c = p + boy * k;
            if (!YanCati(ev, a.x, a.z, out RaycastHit h) || p.y - h.point.y < 0.12f) return false;
            if (!YanCati(ev, c.x, c.z, out RaycastHit h2) || Mathf.Abs(h2.point.y - p.y) > 0.15f) return false;
        }
        return true;
    }

    // Açık düz yere bayrak direği; tepesine leyleğin durabileceği görünmez küçük tabla
    Vector3 YanDirek(Vector3 yedek)
    {
        Vector3 yer = Zemin(yedek + Vector3.right * 6f);
        bool bulundu = false;
        for (float r = 7f; r <= 34f && !bulundu; r += 3f)
            for (int a = 0; a < 360 && !bulundu; a += 30)
            {
                Vector3 p = yanPercyEvi + YanAci(a) * r;
                if (!Physics.Raycast(new Vector3(p.x, 400f, p.z), Vector3.down, out RaycastHit h, 450f, ~(1 << 2), QueryTriggerInteraction.Ignore)) continue;
                if (h.normal.y < 0.95f || Mathf.Abs(h.point.y - yanPercyEvi.y) > 12f || YanEvKoku(h.collider.transform) != null) continue;
                if (Physics.CheckCapsule(h.point + Vector3.up * 1.4f, h.point + Vector3.up * 6f, 1.2f, ~(1 << 2), QueryTriggerInteraction.Ignore)) continue;
                yer = h.point;
                bulundu = true;
            }
        float tepe = yer.y + 5f;
        foreach (Renderer r in Koy("BayrakDirek01", yer, 0f).GetComponentsInChildren<Renderer>()) tepe = Mathf.Max(tepe, r.bounds.max.y);
        var tabla = new GameObject("YanTunek");
        tabla.transform.SetParent(gecici, false);
        tabla.transform.position = new Vector3(yer.x, tepe - 0.04f, yer.z);
        tabla.AddComponent<BoxCollider>().size = new Vector3(0.8f, 0.12f, 0.8f);
        return new Vector3(yer.x, tepe + 0.02f, yer.z);
    }

    // Percy cesaretini toplar: alçak bir çatıya taşınır
    void YanPercyKalici()
    {
        var k = new GameObject("PercyYeri").AddComponent<YanKisiYeri>();
        k.transform.SetParent(kalicilar, false);
        k.bul = () =>
        {
            GameObject g = SahnedeBul("Percy01");
            return g != null ? g.transform : null;
        };
        k.hedef = asil => yanPercyCatisi ??= YanAlcakCati(asil);
    }

    // Yakındaki evlerde ayakta durulabilen en alçak çatı noktası; yoksa olduğu yer
    Vector3 YanAlcakCati(Vector3 asil)
    {
        Vector3 secilen = asil;
        float enAlcak = float.MaxValue;
        foreach ((Transform ev, Bounds b) in YanEvler(asil, 40f))
            for (float x = b.min.x + 0.3f; x < b.max.x; x += 0.6f)
                for (float z = b.min.z + 0.3f; z < b.max.z; z += 0.6f)
                {
                    if (!YanCati(ev, x, z, out RaycastHit h) || h.normal.y < 0.9f) continue;
                    float boy = h.point.y - b.min.y;
                    if (boy < 1.5f || boy >= enAlcak || Yatay(h.point - asil) < 3f) continue;
                    bool genis = true;
                    for (int k = 0; k < 4 && genis; k++)
                    {
                        Vector3 q = h.point + YanAci(k * 90f) * 0.5f;
                        genis = YanCati(ev, q.x, q.z, out RaycastHit h2) && Mathf.Abs(h2.point.y - h.point.y) < 0.2f;
                    }
                    if (!genis) continue;
                    enAlcak = boy;
                    secilen = h.point;
                }
        return secilen;
    }

    // ---- Yan 2: Wake-Up Call ----

    IEnumerator YanHorozTanis(Canli horoz) => Konus(false, (null, "yan.2.a1"), (horoz, "yan.2.s1"), (null, "yan.2.s2"), (horoz, "yan.2.s3"), (null, "yan.2.s4"), (horoz, "yan.2.s5"));

    IEnumerator YanHoroz(Canli horoz)
    {
        const int adet = 6, yazi = 4;
        var evler = new List<(Transform ev, Bounds b)>();
        foreach ((Transform ev, Bounds b) aday in YanEvler(yanMeydan, 110f))
        {
            if (evler.Count >= adet) break;
            if (evler.TrueForAll(e => Yatay(e.b.center - aday.b.center) > 9f)) evler.Add(aday);
        }
        // Ev bulunamazsa meydanın çevresindeki en üst yüzeyler sayılır
        for (int i = evler.Count; i < adet; i++)
        {
            Vector3 p = yanMeydan + YanAci(i * 60f) * 35f;
            evler.Add((null, new Bounds(Ust(p.x, p.z), Vector3.one * 5f)));
        }

        var tepeler = new Vector3[adet];
        var uyandi = new bool[adet];
        var yazilan = new bool[adet];
        var titredi = new bool[adet];       // yavaş geçişte camı bir kez titrer
        for (int i = 0; i < adet; i++)
        {
            Bounds b = evler[i].b;
            tepeler[i] = YanCati(evler[i].ev, b.center.x, b.center.z, out RaycastHit h) ? h.point : new Vector3(b.center.x, b.max.y, b.center.z);
        }

        string[] kuslar = { "Serce01", "Calikusu01", "Kizilgerdan01" };
        string zzz = Metinler.Al("yan.2.h.zzz");
        float kalan = yanUyandirmaSuresi;
        int uyanan = 0;
        SurenSes horultu = SurenSes.Kur(gecici, tepeler[0], SesAdi.Horlama, 45f, 0f);     // en yakın uyuyan evden
        ekran.PuanVer("yan.2.h.sayac", "0 / " + adet);
        while (uyanan < adet)
        {
            if (!Serbest) { yield return null; continue; }
            if (Gec()) break;
            if (!Yaniyor) kalan -= Time.deltaTime;
            if (kalan <= 0f)
            {
                kalan = yanUyandirmaSuresi;
                ekran.Bildir("yan.2.ad", "yan.2.h.sure");
            }

            Vector3 s = leylek.Merkez;
            bool hizli = !Yerde && leylek.Hiz >= yanUyandirmaHizi;
            for (int i = 0; i < adet; i++)
            {
                if (uyandi[i]) continue;
                if (evler[i].b.SqrDistance(s) > yanUyandirmaUzakligi * yanUyandirmaUzakligi)
                {
                    titredi[i] = false;
                    continue;
                }
                if (!hizli)
                {
                    if (!Yerde && !titredi[i]) SesCalar.CalYer(SesAdi.CamTitremesi, evler[i].b.center, 45f, 0.35f, gecikme: 0.05f);
                    titredi[i] |= !Yerde;
                    continue;
                }
                SesCalar.CalYer(SesAdi.CamTitremesi, evler[i].b.center, 45f, gecikme: 0.05f);
                SesCalar.CalYer(SesAdi.HorlamaKesildi, evler[i].b.center, 60f);
                uyandi[i] = true;
                uyanan++;
                ekran.PuanVer("yan.2.h.sayac", uyanan + " / " + adet);
                Koy(kuslar[i % kuslar.Length], tepeler[i], YanYon(s - tepeler[i]));
                var isik = new GameObject("YanIsik").AddComponent<Light>();
                isik.transform.SetParent(gecici, false);
                isik.transform.position = evler[i].b.center + Duz(s - evler[i].b.center).normalized * evler[i].b.extents.x;
                isik.color = new Color(1f, 0.78f, 0.4f);
                isik.range = 9f;
                isik.intensity = 4f;
                SesCalar.CalYer(SesAdi.IsikAc, isik.transform.position, 45f);
                SesCalar.CalYer(SesAdi.PerdeAc, isik.transform.position, 45f, gecikme: 0.2f);
                if (uyanan < adet) ekran.Altyazi("kisi.komsu", "yan.2.h.komsu" + (uyanan % 3 + 1), 2.5f);
            }

            // En yakın dört uyuyan evin üstünde "Zzz"
            for (int i = 0; i < adet; i++) yazilan[i] = false;
            int enYakin = -1;
            for (int k = 0; k < yazi; k++)
            {
                int m = -1;
                for (int i = 0; i < adet; i++)
                    if (!uyandi[i] && !yazilan[i] && (m < 0 || (tepeler[i] - s).sqrMagnitude < (tepeler[m] - s).sqrMagnitude)) m = i;
                if (m >= 0) yazilan[m] = true;
                if (k == 0) enYakin = m;
                ekran.DunyaYazisi(k, m >= 0 ? tepeler[m] + Vector3.up * 1.2f : (Vector3?)null, zzz);
            }
            if (enYakin >= 0) horultu.transform.position = tepeler[enYakin];
            horultu.duzey = enYakin >= 0 ? 1f : 0f;
            if (enYakin >= 0) HedefGoster("yan.2.h.uyandir", tepeler[enYakin], 3f);
            ekran.SureVer(kalan, kalan < 20f);
            yield return null;
        }

        HedefKapat();
        ekran.SureVer(null);
        ekran.PuanVer(null, null);
        for (int k = 0; k < yazi; k++) ekran.DunyaYazisi(k, null);
        horultu.duzey = 0f;
        ekran.Altyazi("kisi.komsu", "yan.2.s6", 2.8f);
        yield return new WaitForSeconds(3f);
        ekran.Altyazi("kisi.storky", "yan.2.s7", 2.4f);
        yield return new WaitForSeconds(2.6f);
        ekran.Altyazi("kisi.komsu", "yan.2.s8", 2.8f);
        yield return new WaitForSeconds(3f);
        SesCalar.Cal(SesAdi.HorozFisilti);
    }

    // ---- Yan 3: Not a Single Flap ----

    IEnumerator YanAlderTanis(Canli alder) => Konus(false, (null, "yan.3.a1"), (alder, "yan.3.s1"), (null, "yan.3.s2"), (alder, "yan.3.s3"));

    IEnumerator YanAlder(Canli alder)
    {
        const int adet = 4;
        Vector3 kule = Yer("KuleKonma").position;
        var sutunlar = new Vector3[adet];
        for (int i = 0; i < adet; i++)
        {
            Vector3 p = Vector3.Lerp(kule, yanFener, (i + 1f) / (adet + 1f));
            sutunlar[i] = new Vector3(p.x, Mathf.Max(0f, Ust(p.x, p.z).y), p.z);
            var sutun = new GameObject("YanSutun");
            sutun.transform.SetParent(gecici, false);
            sutun.transform.position = sutunlar[i];
            var termik = sutun.AddComponent<Termik>();
            termik.cap = yanSutunCapi;
            termik.yukseklik = yanSutunBoyu;
        }
        GameObject g = SahnedeBul("Karabatak01");
        Canli cormac = g != null ? g.GetComponent<Canli>() : null;
        Vector3 kapi = cormac != null ? cormac.transform.position : yanFener;

        bool hazir = false, havada = false;
        int gecilen = 0, son = -1, sayi = 0;
        float yerde = 0f, sonDonus = Time.time;
        ekran.PuanVer("yan.3.h.sayac", "0 / " + adet);
        while (true)
        {
            if (!Serbest) { yield return null; continue; }
            if (Gec()) { TestYerde(Zemin(kapi + Vector3.forward * 3f)); break; }
            Vector3 p = leylek.transform.position;
            LeylekHareket.Durum d = leylek.AnlikDurum;
            giris.ziplamaKapali = giris.itmeKapali = havada;

            if (!havada)
            {
                // Kulenin tepesinden kalkış; kenardan yürüyüp düşenin kanadı açılır
                if (Yerde) hazir = Yatay(p - kule) < 14f && p.y > kule.y - 2f;
                if (hazir && (d == LeylekHareket.Durum.Ucus || d == LeylekHareket.Durum.Kalkis)) havada = true;
                else if (hazir && d == LeylekHareket.Durum.Havada && p.y < kule.y - 1.2f)
                {
                    leylek.HavayaKoy(p, leylek.Yaw, 11f);
                    havada = true;
                }
                if (hazir) HedefGoster("yan.3.h.atla", sutunlar[0] + Vector3.up * 45f, 0f);
                else HedefGoster("yan.3.h.kule", kule, 2f, 5f);
                yield return null;
                continue;
            }

            for (int i = 0; i < adet; i++)
            {
                if (leylek.TermikOrani <= 0f || Yatay(p - sutunlar[i]) > yanSutunCapi * 0.5f + 2f) continue;
                if ((gecilen & 1 << i) != 0) continue;
                gecilen |= 1 << i;
                son = i;
                ekran.PuanVer("yan.3.h.sayac", ++sayi + " / " + adet);
            }
            int siradaki = 0;
            while (siradaki < adet && (gecilen & 1 << siradaki) != 0) siradaki++;
            if (siradaki < adet) HedefGoster("yan.3.h.sutun", sutunlar[siradaki] + Vector3.up * 45f, 0f);
            else HedefGoster("yan.3.h.in", kapi, 2f, 9f);

            bool fenerde = Yatay(p - kapi) < 14f && Mathf.Abs(p.y - kapi.y) < 4f;
            if (Yerde && fenerde && siradaki >= adet) break;
            yerde = Yerde ? yerde + Time.deltaTime : 0f;
            bool suda = d == LeylekHareket.Durum.Kapaklanma || leylek.SonSuTemasi > sonDonus && Time.time - leylek.SonSuTemasi < 0.2f;
            if (suda || yerde > 0.4f)
            {
                yerde = 0f;
                sonDonus = Time.time;
                ekran.Bildir("yan.3.ad", suda ? "yan.3.h.dustu" : fenerde ? "yan.3.h.eksik" : "yan.3.h.indi");
                if (son < 0)
                {
                    float yon = YanYon(sutunlar[0] - kule);
                    leylek.Yerlestir(kule, yon);
                    kamera.IsinlanmayaUy(yon);
                    havada = false;
                }
                else
                {
                    Vector3 tepe = sutunlar[son] + Vector3.up * (yanSutunBoyu * 0.7f);
                    float yon = YanYon((siradaki < adet ? sutunlar[siradaki] : kapi) - tepe);
                    leylek.HavayaKoy(tepe, yon, 12f);
                    kamera.IsinlanmayaUy(yon);
                }
            }
            yield return null;
        }

        giris.ziplamaKapali = giris.itmeKapali = false;
        HedefKapat();
        ekran.PuanVer(null, null);
        if (cormac == null) yield break;
        yield return KonusmayaGit(cormac, "yan.3.h.cormac");
        yield return Konus(false, (cormac, "yan.3.s4"), (null, "yan.3.s5"), (cormac, "yan.3.s6"), (null, "yan.3.s7"), (cormac, "yan.3.s8"));
    }

    // Alder kulenin dibinde iki genç kuryeye ders verir
    void YanAlderKalici()
    {
        Vector3 alder = Zemin(yanAlderYeri);
        for (int i = 0; i < 2; i++)
        {
            Vector3 p = Zemin(alder + YanAci(90f + (i == 0 ? -28f : 28f)) * 2.8f);
            KaliciKoy(i == 0 ? "SivilLeylek02" : "SivilLeylek03", p, YanYon(alder - p));
        }
    }

    // ---- Yan 4: Five Ducklings ----

    IEnumerator YanOrdekTanis(Canli anne) => Konus(false, (null, "yan.4.a1"), (anne, "yan.4.s1"), (null, "yan.4.s2"), (anne, "yan.4.s3"));

    IEnumerator YanOrdek(Canli anne)
    {
        const int adet = 5;
        Vector3 ev = anne.transform.position;
        YanIskele(ev, out Vector3 iskele, out _);

        var yavrular = new Transform[adet];
        var hareketler = new YanYavruHareket[adet];
        float[] acilar = { 20f, 95f, 170f, 245f, 320f }, uzakliklar = { 35f, 55f, 75f, 95f, 60f };
        for (int i = 0; i < adet; i++)
        {
            Vector3 p = ev + YanAci(acilar[i]) * uzakliklar[i];
            for (int deneme = 0; deneme < 14; deneme++)
            {
                p = ev + YanAci(acilar[i] + deneme * 17f) * uzakliklar[i];
                p.y = YanYuzey(p.x, p.z, 200f);
                if (p.y > 0.3f && Mathf.Abs(p.y - ev.y) < 5f) break;        // suda beklemez
            }
            yavrular[i] = YanYavru(p, acilar[i] + 180f);
            hareketler[i] = yavrular[i].gameObject.AddComponent<YanYavruHareket>();
            hareketler[i].Kur(() => Koy("OrdekKanadi01", Vector3.zero, 0f).transform, i * 0.37f);
        }

        var durum = new int[adet];          // 0 bekliyor, 1 peşinde, 2 iskelede
        var sira = new List<int>(adet);
        var iz = new Vector3[128];
        int bas = 0, dolu = 0, evde = 0;
        float hizli = 0f, sonrakiVik = 0f;
        string vak = Metinler.Al("yan.4.h.vak");
        ekran.PuanVer("yan.4.h.sayac", "0 / " + adet);
        while (evde < adet)
        {
            if (!Serbest) { yield return null; continue; }
            if (Gec()) break;
            Vector3 s = leylek.transform.position;
            if (dolu == 0 || Yatay(s - iz[bas]) > 0.5f)
            {
                bas = (bas + 1) % iz.Length;
                iz[bas] = s;
                if (dolu < iz.Length) dolu++;
            }

            // Alçak ve yavaş geçilen yavru peşe takılır; çok hızlanınca sonuncusu kopar
            for (int i = 0; i < adet; i++)
            {
                Vector3 d = s - yavrular[i].position;
                if (durum[i] != 0 || leylek.Hiz > yanYavruHizi || Yatay(d) > 5f || d.y < -1.5f || d.y > yanYavruYuksekligi) continue;
                durum[i] = 1;
                sira.Add(i);
                SesCalar.Cal(SesAdi.Topla);
                ekran.Altyazi("kisi.ordekYavrusu", "yan.4.h.vak", 1.2f);
            }
            hizli = sira.Count > 0 && !Yerde && leylek.Hiz > yanKopmaHizi ? hizli + Time.deltaTime : 0f;
            if (hizli > yanKopmaSuresi)
            {
                hizli = 0f;
                durum[sira[sira.Count - 1]] = 0;
                hareketler[sira[sira.Count - 1]].Git(YanInis(yavrular[sira[sira.Count - 1]].position), false);
                sira.RemoveAt(sira.Count - 1);
                ekran.Bildir("yan.4.ad", "yan.4.h.koptu");
            }

            for (int k = 0; k < sira.Count; k++) hareketler[sira[k]].Git(YanIzde(iz, bas, dolu, s, (k + 1) * 1.3f), !Yerde);
            for (int k = sira.Count - 1; k >= 0; k--)
            {
                if (Yatay(yavrular[sira[k]].position - iskele) > 8f) continue;
                durum[sira[k]] = 2;
                sira.RemoveAt(k);
                ekran.PuanVer("yan.4.h.sayac", ++evde + " / " + adet);
            }

            // Sesini duyduğun yavru: en yakın bekleyenin üstünde yazı
            int yakin = -1;
            float enYakin = 120f * 120f;
            for (int i = 0; i < adet; i++)
            {
                if (durum[i] == 2) hareketler[i].Git(YanYuva(iskele, i), false);
                if (durum[i] != 0) continue;
                float u = (yavrular[i].position - s).sqrMagnitude;
                if (u < enYakin) { enYakin = u; yakin = i; }
            }
            if (yakin >= 0 && Time.time >= sonrakiVik)
            {
                sonrakiVik = Time.time + Random.Range(1.4f, 2.6f);
                SesCalar.CalYer(SesAdi.OrdekYavrusu, yavrular[yakin].position, 120f);
            }
            ekran.DunyaYazisi(0, yakin >= 0 ? yavrular[yakin].position + Vector3.up * 1.4f : (Vector3?)null, vak);

            if (sira.Count > 0) HedefGoster("yan.4.h.getir", iskele, 1.5f, 8f);
            else
            {
                ekran.HedefVer("yan.4.h.bul", null);
                konmaIsareti.Goster(iskele, 8f);
            }
            yield return null;
        }

        HedefKapat();
        ekran.DunyaYazisi(0, null);
        ekran.PuanVer(null, null);
        for (int i = 0; i < adet; i++)
        {
            hareketler[i].Kon(YanYuva(iskele, i), Quaternion.LookRotation(Duz(ev - iskele) + Vector3.forward * 0.01f));
        }
        Vector3 altinci = YanYuva(iskele, adet);
        YanYavru(altinci, YanYon(ev - iskele));

        yield return KonusmayaGit(anne, "yan.4.h.anne");
        Vector3 hedef = altinci + Vector3.up * 0.2f;
        var cekim = new Diyalog.Cekim(KameraYeri(hedef, hedef + Duz(ev - iskele).normalized * 1.8f + Vector3.up * 0.8f), hedef, 35f);
        yield return Konus(false, new[]
        {
            new Diyalog.Satir(anne, null, KisiAdi(anne), "yan.4.s4"),
            new Diyalog.Satir(null, anne, "kisi.storky", "yan.4.s5"),
            new Diyalog.Satir(anne, null, "kisi.yavru", "yan.4.s6", cekim),
            new Diyalog.Satir(anne, null, KisiAdi(anne), "yan.4.s7"),
        });
    }

    // Annenin yakınında, suyun kıyısında kuru ve düz bir yer (iskele halkası) ve yanındaki su
    void YanIskele(Vector3 anne, out Vector3 iskele, out Vector3 su)
    {
        foreach (float r in new[] { 7f, 10f, 13f, 17f, 22f })
            for (int a = 0; a < 360; a += 30)
            {
                Vector3 p = anne + YanAci(a) * r;
                if (!Physics.Raycast(new Vector3(p.x, anne.y + 8f, p.z), Vector3.down, out RaycastHit h, 20f, ~(1 << 2), QueryTriggerInteraction.Ignore)) continue;
                if (h.collider.gameObject.layer == leylek.suKatmani || h.point.y < 0.1f || h.normal.y < 0.9f || Mathf.Abs(h.point.y - anne.y) > 1.5f) continue;
                for (int b = 0; b < 360; b += 45)
                {
                    Vector3 q = h.point + YanAci(b) * 4f;
                    bool dolu = Physics.Raycast(new Vector3(q.x, anne.y + 8f, q.z), Vector3.down, out RaycastHit k, 30f, ~(1 << 2), QueryTriggerInteraction.Ignore);
                    if (dolu && k.collider.gameObject.layer != leylek.suKatmani && k.point.y > 0f) continue;
                    iskele = h.point;
                    su = new Vector3(q.x, dolu ? Mathf.Max(0f, k.point.y) : 0f, q.z);
                    return;
                }
            }
        iskele = Zemin(anne + Vector3.forward * 7f);
        su = new Vector3(iskele.x + 4f, YanYuzey(iskele.x + 4f, iskele.z, iskele.y + 3f), iskele.z);
    }

    // İskelede sıra: iki sıra, üçer yavru
    static Vector3 YanYuva(Vector3 iskele, int i)
    {
        Vector3 p = iskele + new Vector3((i % 3 - 1) * 0.8f, 0f, (i / 3) * 0.8f - 0.4f);
        p.y = YanYuzey(p.x, p.z, iskele.y + 2f);
        return p;
    }

    Transform YanYavru(Vector3 yer, float yon)
    {
        GameObject g = Koy("OrdekYavrusu01", yer, yon);
        // Yüzey ışınları yavrunun kendisine çarpmasın
        foreach (Collider c in g.GetComponentsInChildren<Collider>()) c.enabled = false;
        return g.transform;
    }

    // Leyleğin izinde, ondan verilen yol kadar gerideki nokta
    static Vector3 YanIzde(Vector3[] iz, int bas, int dolu, Vector3 ilk, float uzak)
    {
        Vector3 once = ilk;
        for (int k = 0; k < dolu; k++)
        {
            Vector3 p = iz[(bas - k + iz.Length) % iz.Length];
            float d = Yatay(p - once);
            if (d >= uzak) return Vector3.Lerp(once, p, uzak / d);
            uzak -= d;
            once = p;
        }
        return once;
    }

    // Kopan yavru altındaki zemine iner
    static Vector3 YanInis(Vector3 p) => new Vector3(p.x, YanYuzey(p.x, p.z, p.y + 1f), p.z);

    void YanOrdekKalici()
    {
        YanIskele(yanAnneYeri, out Vector3 iskele, out Vector3 su);
        var k = new GameObject("YanYavrular").AddComponent<YanYavrular>();
        k.transform.SetParent(kalicilar, false);
        k.yavrular = new Transform[6];
        k.yuvalar = new Vector3[6];
        k.su = su;
        for (int i = 0; i < 6; i++)
        {
            k.yuvalar[i] = YanYuva(iskele, i);
            Transform y = YanYavru(k.yuvalar[i], YanYon(su - iskele));
            y.SetParent(kalicilar, true);
            k.yavrular[i] = y;
        }
    }

    // ---- Yan 5: Runaway Post ----

    IEnumerator YanPostaTanis(Canli mudur) => Konus(false, (null, "yan.5.a1"), (mudur, "yan.5.s1"), (null, "yan.5.s2"), (mudur, "yan.5.s3"));

    IEnumerator YanPosta(Canli mudur)
    {
        Transform m = mudur.transform;
        for (int no = 0; no < 3; no++)
        {
            Vector3[] yol = YanPostaYolu(no);
            var g = Koy("Guvercin01", yol[0], 0f).AddComponent<YanGuvercin>();
            g.yol = yol;
            g.hiz = yanGuvercinHizlari.x;
            g.kacisHizi = yanGuvercinHizlari.y;
            g.yorgunHizi = yanGuvercinHizlari.z;
            g.kovalayan = leylek.transform;
            float yakin = 0f;
            int nota = 0;
            while (yakin < yanYakalamaSuresi)
            {
                if (!Serbest) { yield return null; continue; }
                if (Gec()) break;
                float d = Vector3.Distance(leylek.Merkez, g.transform.position);
                yakin = d < yanYakalamaUzakligi ? yakin + Time.deltaTime : Mathf.Max(0f, yakin - 2f * Time.deltaTime);
                if (yakin <= 0f) nota = 0;
                else if (nota < 3 && yakin >= yanYakalamaSuresi * (nota + 1) / 3f) SesCalar.Cal(SesAdi.Isabet, cesit: nota++);
                if (d > yanBelirmeUzakligi) g.Yaklas(leylek.transform.position);
                HedefGoster("yan.5.h.kovala", g.transform.position, 0.8f, 0f, no + 1);
                ekran.GostergeVer(yakin > 0f ? yakin / yanYakalamaSuresi : (float?)null, "yan.5.h.tut");
                yield return null;
            }
            ekran.GostergeVer(null);
            HedefKapat();
            ekran.Altyazi("kisi.guvercin", "yan.5.h.yakalandi" + (no + 1), 2.8f);
            SesCalar.Cal(SesAdi.Kagit, gecikme: 0.25f);       // mektup; son notadan sonra
            Vector3 yer = Zemin(m.position + m.forward * 0.6f + m.right * (no == 0 ? -1.1f : no == 1 ? 1.1f : 2f));
            g.EveDon(yer, m.eulerAngles.y);
        }
        yield return KonusmayaGit(mudur, "yan.5.h.don");
        yield return Konus(false, (null, "yan.5.s4"), (mudur, "yan.5.s5"));
    }

    // 0: meydanın çatıları üstünde alçak tur, 1: dik tırmanış ve uzun iniş, 2: liman açığında suyun üstünde keskin dönüşler
    Vector3[] YanPostaYolu(int no)
    {
        if (no == 0)
        {
            var alcak = new Vector3[14];
            for (int i = 0; i < alcak.Length; i++)
            {
                Vector3 p = yanMeydan + YanAci(i * 360f / alcak.Length) * (i % 2 == 0 ? 39f : 32f);
                alcak[i] = new Vector3(p.x, Mathf.Max(yanMeydan.y + 4f, Ust(p.x, p.z).y + 1.5f), p.z);
            }
            return YanYolYukselt(alcak, 1.2f);
        }
        if (no == 1)
        {
            float[] boylar = { 7f, 22f, 40f, 55f, 47f, 36f, 25f, 14f };
            var dik = new Vector3[boylar.Length];
            for (int i = 0; i < dik.Length; i++)
            {
                Vector3 p = yanMeydan + new Vector3(10f, 0f, 35f) + YanAci(i * 45f) * 45f;
                dik[i] = new Vector3(p.x, Mathf.Max(yanMeydan.y + boylar[i], Ust(p.x, p.z).y + 3f), p.z);
            }
            return YanYolYukselt(dik, 2f);
        }
        Vector3 orta = YanAcikSu(yanLimanYeri, 45f);
        var su = new Vector3[8];
        for (int i = 0; i < su.Length; i++)
        {
            Vector3 p = orta + YanAci(i * 45f) * (i % 2 == 0 ? 40f : 21f);
            su[i] = new Vector3(p.x, Mathf.Max(0f, Ust(p.x, p.z).y) + 2.5f, p.z);
        }
        return su;
    }

    // Kapalı yolun iki nokta arası çatıya girmesin
    static Vector3[] YanYolYukselt(Vector3[] yol, float pay)
    {
        for (int i = 0; i < yol.Length; i++)
        {
            int j = (i + 1) % yol.Length;
            for (float f = 0.33f; f < 0.9f; f += 0.33f)
            {
                Vector3 p = Vector3.Lerp(yol[i], yol[j], f);
                float fark = Ust(p.x, p.z).y + pay - p.y;
                if (fark <= 0f) continue;
                yol[i].y += fark;
                yol[j].y += fark;
            }
        }
        return yol;
    }

    // Verilen yere en yakın, çevresi tümüyle su olan nokta
    static Vector3 YanAcikSu(Vector3 merkez, float yaricap)
    {
        for (float r = 60f; r <= 210f; r += 30f)
            for (int a = 0; a < 360; a += 45)
            {
                Vector3 c = merkez + YanAci(a) * r;
                bool su = Ust(c.x, c.z).y < 0.4f;
                for (int b = 0; b < 360 && su; b += 45)
                {
                    Vector3 q = c + YanAci(b) * yaricap;
                    su = Ust(q.x, q.z).y < 0.4f;
                }
                if (su) return c;
            }
        return merkez + Vector3.back * 140f;
    }

    // Mektup taşıyan üç güvercin meydanın üstünde uçar
    void YanPostaKalici()
    {
        for (int k = 0; k < 3; k++)
        {
            var yol = new Vector3[8];
            for (int i = 0; i < yol.Length; i++)
                yol[i] = yanMeydan + YanAci(i * 45f) * (16f + k * 4f) + Vector3.up * (18f + k * 2.5f);
            var g = KaliciKoy("Guvercin01", yol[0], 0f).AddComponent<YanGuvercin>();
            g.yol = yol;
            g.u = k * 2.7f;
            g.hiz = 6f + k;
        }
    }

    // ---- Yan 6: Omar's Dare ----

    IEnumerator YanOmarTanis(Canli omar)
    {
        yanYarista = false;
        return Konus(false, (null, "yan.6.a1"), (omar, "yan.6.s1"), (null, "yan.6.s2"), (omar, "yan.6.s3"));
    }

    IEnumerator YanOmar(Canli veren)
    {
        Transform avlu = Yer("AvluKonma");
        Vector3 bas = Zemin(avlu.position + avlu.right * 3f), bitis = Zemin(avlu.position - avlu.right * 3.2f);
        Vector3[] yol = YanYarisYolu(bas, bitis);
        float yon = YanYon(yanFener - avlu.position);
        GameObject rakipNesne = null;
        bool kazandi = false;
        while (!kazandi)
        {
            yanYarista = true;
            yield return Kararma(() =>
            {
                if (rakipNesne != null) Destroy(rakipNesne);
                StorkyKoy("AvluKonma");
                leylek.Yerlestir(avlu.position, yon);
                kamera.IsinlanmayaUy(yon);
                rakipNesne = Koy("Omar01", bas, yon);
            });
            giris.etkin = false;
            for (int i = 3; i > 0; i--)
            {
                ekran.Buyuk(i.ToString());
                yield return new WaitForSeconds(1f);
            }
            ekran.Buyuk(Metinler.Al("yan.6.h.basla"));
            giris.etkin = true;

            var rakip = rakipNesne.AddComponent<RakipUcus>();
            rakip.yol = yol;
            rakip.hizlar = Vector3.one * yanOmarHizi;
            // Fenerin çevresi: sıradaki noktaya, feneri dıştan dolanarak varılır; hangi yandan başlanacağı oyuncunundur
            Vector3 gidis = Duz(yanFener - avlu.position).normalized;
            int gecilen = 0;
            float taraf = 0f;
            bool dondu = false;
            while (true)
            {
                MuzikCalar.Iste(MuzikCalar.Parca.Telas);
                if (!Serbest) { yield return null; continue; }
                Vector3 p = leylek.transform.position;
                Vector3 FenerNoktasi(int i, float t) => yanFener + Quaternion.Euler(0f, t * (-90f + 90f * i), 0f) * gidis * fenerYaricapi + Vector3.up * 26f;
                if (!dondu)
                {
                    // İlk nokta hangi yandaysa dönüş o yöne sürer
                    if (gecilen == 0)
                        for (int t = -1; t <= 1; t += 2) if (Yatay(p - FenerNoktasi(0, t)) < fenerPayi) { taraf = t; gecilen = 1; ekran.Damgala("yan.6.h.nokta1"); break; }
                    if (gecilen > 0 && gecilen < 3 && Yatay(p - FenerNoktasi(gecilen, taraf)) < fenerPayi) { gecilen++; if (gecilen < 3) ekran.Damgala("yan.6.h.nokta2"); }
                }
                if (!dondu && gecilen == 3)
                {
                    dondu = true;
                    ekran.Bildir("yan.6.ad", "yan.6.h.dondun");
                }
                if (dondu && Yerde && Yatay(p - avlu.position) < 8f) { kazandi = true; break; }
                if (Gec()) { TestYerde(avlu.position); kazandi = true; break; }
                if (rakip.Kondu) break;
                if (dondu) HedefGoster("yan.6.h.avlu", avlu.position, 2f, 8f);
                else HedefGoster("yan.6.h.fener", FenerNoktasi(gecilen, gecilen > 0 ? taraf : Yatay(p - FenerNoktasi(0, 1f)) < Yatay(p - FenerNoktasi(0, -1f)) ? 1f : -1f), 0f, 0f, gecilen + 1);
                yield return null;
            }
            HedefKapat();

            // Uzakta ya da havadayken bitti: konuşma avluda
            if (!Yerde || Vector3.Distance(leylek.transform.position, bitis) > 14f) yield return Kararma(() => StorkyKoy("AvluKonma"));
            Destroy(rakip);
            var npc = rakipNesne.GetComponent<LeylekNpc>();
            rakipNesne.transform.SetPositionAndRotation(bitis, Quaternion.Euler(0f, YanYon(leylek.transform.position - bitis), 0f));
            npc.TavirDegistir(LeylekNpc.Tavir.Bekleme);
            if (kazandi) yield return Konus(false, (null, "yan.6.s4"), (npc, "yan.6.s5"));
            else
            {
                yield return Konus(false, (npc, "yan.6.s6"), (npc, "yan.6.h.rovans"));
                yield return Basarisiz("yan.6.h.kaybettin", null);
            }
        }
    }

    // Fenerin çevresindeki üç geçiş noktasının fenere uzaklığı ve geçilmiş sayılma payı (m): yan, arka, öteki yan
    const float fenerYaricapi = 36f, fenerPayi = 24f;

    // Omar'ın yolu: avludan fenere, çevresinden dönüp geri; altındaki yüzeyin üstünde kalır
    Vector3[] YanYarisYolu(Vector3 bas, Vector3 bitis)
    {
        Vector3 ileri = Duz(yanFener - bas).normalized, yan = Vector3.Cross(Vector3.up, ileri);
        float uzunluk = Yatay(yanFener - bas), boy = bas.y + 18f;
        var l = new List<Vector3> { bas, bas + ileri * 20f + Vector3.up * 10f };
        void Ekle(Vector3 p) => l.Add(new Vector3(p.x, Mathf.Max(boy, Ust(p.x, p.z).y + 14f), p.z));
        const int parca = 5;
        for (int i = 1; i < parca; i++) Ekle(bas + ileri * (uzunluk * i / parca) + yan * 14f);
        Ekle(yanFener + yan * fenerYaricapi);
        Ekle(yanFener + ileri * fenerYaricapi);
        Ekle(yanFener - yan * fenerYaricapi);
        for (int i = parca - 1; i > 0; i--) Ekle(bas + ileri * (uzunluk * i / parca) - yan * 14f);
        l.Add(bitis + ileri * 22f + Vector3.up * 9f);
        l.Add(bitis);
        return l.ToArray();
    }
}

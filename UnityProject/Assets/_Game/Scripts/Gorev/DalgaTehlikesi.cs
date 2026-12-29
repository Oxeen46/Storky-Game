using System.Collections.Generic;
using UnityEngine;

// Dalgalar (KARARLAR "Dalgalar"): açık denizin üstünde alçaktan uçarken önde deniz kabarır; önce köpüklü bir şişme (uyarı), sonra yüksek bir sırt.
// Dört tür vardır: uzun sırt, ortası açık çift tepe, çapraz gelen ve arka arkaya üç küçük dalga. Birkaçı aynı anda yaşayabilir (Safa, Oturum 52).
// Uyarı, Storky'nin o tepenin üstüne tırmanabileceği kadar sürer: geçilemeyen dalga çıkmaz. Değen, duvara çarpmış gibi savrulup denize düşer.
// Yükseklik sınırının üstünde uçan görmez. Fırtınada (Görev 5) sık, geniş ve çok yüksektir. Nesnenin kendi çizicisi yalnızca malzemeyi taşır.
[RequireComponent(typeof(MeshRenderer))]
public class DalgaTehlikesi : MonoBehaviour
{
    // Ayarlar
    [System.Serializable]
    public struct Ayar
    {
        [Tooltip("İki dalga arasındaki süre (sn).")]
        public Vector2 aralik;
        [Tooltip("Tepenin denizden yüksekliği (m).")]
        public Vector2 boy;
        [Tooltip("Sırtın genişliği ve kalınlığı (m).")]
        public float en, kalinlik;
        [Tooltip("Bundan alçakta uçana dalga gelir (m).")]
        public float sinir;
    }
    [SerializeField] Ayar sakin = new Ayar { aralik = new Vector2(9f, 16f), boy = new Vector2(12f, 18f), en = 92f, kalinlik = 27f, sinir = 34f };
    [SerializeField] Ayar firtinada = new Ayar { aralik = new Vector2(1.5f, 3.0f), boy = new Vector2(33f, 54f), en = 170f, kalinlik = 46f, sinir = 68f };
    [Tooltip("Dalganın hızı (m/s).")]
    [SerializeField] float dalgaHizi = 10f;
    [Tooltip("En kısa ve en uzun uyarı (sn). Aradaki süre tepeye tırmanmaya yetecek kadardır.")]
    [SerializeField] Vector2 uyariSuresi = new Vector2(1.6f, 6.5f);
    [Tooltip("Uyarı süresi hesaplanırken Storky'nin tırmanma hızı (m/s).")]
    [SerializeField] float sayilanTirmanma = 8f;
    [Tooltip("Yükselme, durma ve inme süresi (sn).")]
    [SerializeField] Vector3 evreler = new Vector3(0.7f, 1.6f, 1.4f);
    [Tooltip("Türlerin payı: uzun sırt, çift tepe, çapraz, üçlü.")]
    [SerializeField] Vector4 turPaylari = new Vector4(0.34f, 0.24f, 0.26f, 0.16f);
    [Tooltip("Fırtınada yanda, yolun dışında kabaran ek dalga olasılığı.")]
    [SerializeField, Range(0f, 1f)] float yanDalga = 0.45f;
    [Tooltip("Dalganın çıkacağı denizin en az derinliği (m).")]
    [SerializeField] float derinlik = 5f;

    const float uyariBoyu = 0.14f;
    const int enCok = 12;

    // Durum
    class Dalga
    {
        public Transform yer;
        public MeshRenderer cizici;
        public MeshFilter filtre;
        public bool cift, kirildi, duyuldu;
        public float gecen, uyari, tepe, en, kalinlik;
        public bool Canli => !float.IsPositiveInfinity(gecen);      // boştaki dalganın süresi sonsuzdur (Kapat)
    }
    [System.NonSerialized] public bool etkin, firtina;
    readonly List<Dalga> dalgalar = new List<Dalga>();
    LeylekHareket leylek;
    float sonraki;
    Vector3 oncekiYer;
    Mesh sirtOrgusu, ciftOrgusu;

    void Awake()
    {
        leylek = FindAnyObjectByType<LeylekHareket>();
        GetComponent<MeshRenderer>().enabled = false;
        sirtOrgusu = OrguKur(false);
        ciftOrgusu = OrguKur(true);
        sonraki = sakin.aralik.x;
    }

    void OnDestroy()
    {
        Destroy(sirtOrgusu);
        Destroy(ciftOrgusu);
    }

    public void Sifirla()
    {
        etkin = firtina = false;
        foreach (Dalga d in dalgalar) Kapat(d);
        sonraki = sakin.aralik.x;
    }

    static void Kapat(Dalga d)
    {
        d.gecen = float.PositiveInfinity;
        d.cizici.enabled = false;
    }

    void Update()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;
        Vector3 yer = leylek.transform.position, v = (yer - oncekiYer) / dt;
        oncekiYer = yer;
        foreach (Dalga d in dalgalar) if (d.Canli) Ilerlet(d, dt, yer);
        Ayar a = firtina ? firtinada : sakin;
        if (etkin && leylek.AnlikDurum == LeylekHareket.Durum.Ucus && yer.y < a.sinir && v.sqrMagnitude < 4000f && (sonraki -= dt) <= 0f) Kaldir(a, yer, v);
    }

    // Sıradaki dalga: Storky'nin birazdan geçeceği yerde yükselir
    void Kaldir(Ayar a, Vector3 yer, Vector3 v)
    {
        v.y = 0f;
        if (v.magnitude < 4f) return;
        float zar = Random.value * (turPaylari.x + turPaylari.y + turPaylari.z + turPaylari.w), isaret = Random.value < 0.5f ? -1f : 1f, boy = Random.Range(a.boy.x, a.boy.y);
        bool oldu;
        if ((zar -= turPaylari.x) < 0f) oldu = Dik(a, yer, v, boy, 1.25f, Random.Range(-14f, 14f), 0f, 0f, false);
        else if ((zar -= turPaylari.y) < 0f) oldu = Dik(a, yer, v, boy, 1.35f, Random.Range(-10f, 10f), isaret * Random.Range(0.1f, 0.3f), 0f, true);
        else if ((zar -= turPaylari.z) < 0f) oldu = Dik(a, yer, v, boy, 1f, isaret * Random.Range(32f, 58f), 0f, 0f, false);
        else
        {
            float aci = Random.Range(-18f, 18f);
            oldu = false;
            for (int i = 0; i < 3; i++) oldu |= Dik(a, yer, v, boy * (0.5f + 0.08f * i), 0.9f, aci, 0f, i * 1.5f, false);
        }
        // Fırtınada deniz yalnızca yolun üstünde kabarmaz
        if (oldu && firtina && Random.value < yanDalga)
            Dik(a, yer + Vector3.Cross(Vector3.up, v.normalized) * (isaret * a.en * Random.Range(0.95f, 1.3f)) + v * Random.Range(0f, 2f), v, Random.Range(a.boy.x, a.boy.y), 1f, Random.Range(-40f, 40f), 0f, 0f, Random.value < 0.3f);
        sonraki = oldu ? Random.Range(a.aralik.x, a.aralik.y) : 0.6f;
    }

    // Tek dalga. aci: Storky'nin tam karşısından sapma; kayma: yana kayma (yarı genişliğin oranı); gecikme: varışa eklenen süre
    bool Dik(Ayar a, Vector3 yer, Vector3 v, float tepe, float enPayi, float aci, float kayma, float gecikme, bool cift)
    {
        float uyari = Mathf.Clamp((tepe + 5f - yer.y) / sayilanTirmanma - evreler.x * 0.5f, uyariSuresi.x, uyariSuresi.y), varis = uyari + evreler.x + evreler.y * 0.4f + gecikme, en = a.en * enPayi;
        Quaternion yon = Quaternion.LookRotation(-v) * Quaternion.Euler(0f, aci, 0f);
        Vector3 ileri = yon * Vector3.forward, yan = yon * Vector3.right, son = yer + v * varis + yan * (kayma * en * 0.5f), p = son - ileri * (dalgaHizi * (varis - gecikme));
        p.y = 0f;
        // Sığ yerde, kıyıda ve adacıkta çıkmaz: yolunun başına, varışına ve sonuna bakılır
        for (int j = 0; j < 3; j++)
            for (int i = -2; i <= 2; i++)
            {
                Vector3 n = p + ileri * (dalgaHizi * j * 0.5f * (uyari + evreler.x + evreler.y + evreler.z)) + yan * (i * en * 0.27f);
                if (Physics.Raycast(new Vector3(n.x, 90f, n.z), Vector3.down, 90f + derinlik, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore)) return false;
            }
        Dalga d = Bos();
        if (d == null) return false;
        d.yer.SetPositionAndRotation(p, yon);
        d.cift = cift;
        d.filtre.sharedMesh = cift ? ciftOrgusu : sirtOrgusu;
        d.tepe = tepe;
        d.en = en;
        d.kalinlik = a.kalinlik * Mathf.Lerp(0.7f, 1f, Mathf.InverseLerp(a.boy.x * 0.5f, a.boy.y, tepe));
        d.uyari = uyari;
        d.gecen = -gecikme;
        d.kirildi = d.duyuldu = false;
        return true;
    }

    Dalga Bos()
    {
        foreach (Dalga d in dalgalar) if (!d.Canli) return d;
        if (dalgalar.Count >= enCok) return null;
        var g = new GameObject("Dalga", typeof(MeshFilter), typeof(MeshRenderer));
        g.transform.SetParent(transform.parent, false);
        var yeni = new Dalga { yer = g.transform, filtre = g.GetComponent<MeshFilter>(), cizici = g.GetComponent<MeshRenderer>() };
        yeni.cizici.sharedMaterial = GetComponent<MeshRenderer>().sharedMaterial;
        yeni.cizici.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        Kapat(yeni);
        dalgalar.Add(yeni);
        return yeni;
    }

    void Ilerlet(Dalga d, float dt, Vector3 yer)
    {
        d.gecen += dt;
        float t = d.gecen, k;
        if (t < 0f) return;
        if (!d.duyuldu)
        {
            // Hızlı uçarken dalga uzakta doğar; uyarı yine de duyulsun
            d.duyuldu = d.cizici.enabled = true;
            SesCalar.CalYer(SesAdi.DalgaYaklasma, d.yer.position, Mathf.Max(90f, SesCalar.Uzaklik(d.yer.position) * 2f));
        }
        if (t < d.uyari) k = uyariBoyu * Mathf.SmoothStep(0f, 1f, t / d.uyari * 2f) * (1f + 0.25f * Mathf.Sin(t * 14f));
        else if ((t -= d.uyari) < evreler.x) k = Mathf.Lerp(uyariBoyu, 1f, Mathf.SmoothStep(0f, 1f, t / evreler.x));
        else if ((t -= evreler.x) < evreler.y) k = 1f;
        else if ((t -= evreler.y) < evreler.z) { k = 1f - Mathf.SmoothStep(0f, 1f, t / evreler.z); Kir(d); }
        else { Kapat(d); return; }
        d.yer.position += d.yer.forward * (dalgaHizi * dt);
        float y = d.tepe * k;
        d.yer.localScale = new Vector3(d.en * 0.5f, Mathf.Max(0.02f, y), d.kalinlik * 0.5f);

        // Temas: dalganın yüzü duvar gibidir
        if (leylek.AnlikDurum != LeylekHareket.Durum.Ucus) return;
        Vector3 f = Quaternion.Inverse(d.yer.rotation) * (yer - d.yer.position);
        float x = f.x / (d.en * 0.5f), z = f.z / (d.kalinlik * 0.5f);
        if (Mathf.Abs(x) < 1f && Mathf.Abs(z) < 1f && f.y < Yukseklik(x, z, d.cift) * y - 0.4f) { Kir(d); leylek.Carpildi(false, d.yer.forward); }
    }

    // Dalga inerken ya da Storky'ye çarpınca bir kez
    static void Kir(Dalga d)
    {
        if (d.kirildi) return;
        d.kirildi = true;
        SesCalar.CalYer(SesAdi.DalgaKirilma, d.yer.position, Mathf.Max(120f, SesCalar.Uzaklik(d.yer.position) * 1.6f));
    }

    // Biçim: öne yatık sırt, iki ucu alçalır. Çift tepenin ortası neredeyse deniz düzeyindedir
    static float Yukseklik(float x, float z, bool cift)
    {
        float a = Mathf.Abs(x), uc = 1f - Mathf.Pow(a, cift ? 5f : 3.2f);
        if (cift) uc *= Mathf.Lerp(0.05f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.17f, 0.46f, a)));
        float sirt = Mathf.Exp(-Mathf.Pow((z - 0.12f) / (z > 0.12f ? 0.34f : 0.5f), 2f));
        return uc * sirt * (0.9f + 0.1f * Mathf.Sin(x * 11f));
    }

    static Mesh OrguKur(bool cift)
    {
        const int nx = 40, nz = 14;
        var kose = new List<Vector3>();
        var uv = new List<Vector2>();
        var ucgen = new List<int>();
        Vector3 Nokta(int i, int j)
        {
            float x = i * 2f / nx - 1f, z = j * 2f / nz - 1f;
            float h = Yukseklik(x, z, cift);
            // Kenarlar denizin altında kalır: kıyısı düz çizgi değil, dalganın kendi biçimidir
            return new Vector3(x * (1f + 0.05f * Mathf.Sin(j * 1.9f)), h * (1.12f + 0.07f * Mathf.Sin(i * 2.3f + j)) - 0.13f - 0.05f * Mathf.Sin(i * 1.3f + j * 2.1f), z + h * h * 0.42f);
        }
        void Ucgen(Vector3 a, Vector3 b, Vector3 c)
        {
            foreach (Vector3 p in new[] { a, b, c }) { ucgen.Add(kose.Count); kose.Add(p); uv.Add(new Vector2(p.x * 0.5f + 0.5f, Mathf.Clamp01(p.y))); }
        }
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < nz; j++)
            {
                Vector3 a = Nokta(i, j), b = Nokta(i, j + 1), c = Nokta(i + 1, j), d = Nokta(i + 1, j + 1);
                Ucgen(a, b, c);
                Ucgen(c, b, d);
            }
        var m = new Mesh { name = cift ? "DalgaCift" : "Dalga" };
        m.SetVertices(kose);
        m.SetUVs(0, uv);
        m.SetTriangles(ucgen, 0);
        m.RecalculateBounds();
        return m;
    }
}

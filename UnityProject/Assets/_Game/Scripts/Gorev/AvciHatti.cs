using System.Collections.Generic;
using UnityEngine;

// Görev 10'un tehlikesi (KARARLAR "Avcı tasarımı"): iki ada arasındaki düz hat boyunca gidip gelen tekneler, göğü tarayan projektörler.
// Işık Storky'yi yakalayınca birkaç saniye ondan yavaş dönerek peşinden gelir; ışıkta kaldıkça gösterge dolar, çıkınca yavaşça boşalır.
// Dolarsa vurulur ve mevcut kaza kuralıyla son adacıktan sürer. Işık gerçek ışık değildir, ucuz bir konidir.
public class AvciHatti : MonoBehaviour
{
    // Ayarlar
    [Tooltip("Işıkta kalınabilen süre (sn).")]
    [SerializeField] float sabir = 2.4f;
    [Tooltip("Hüzmenin boyu (m) ve yarı açısı (derece).")]
    [SerializeField] float huzmeBoyu = 300f;
    [SerializeField, Range(1f, 40f)] float huzmeAcisi = 22.9f;      // 8° idi; ağzı 3 kat genişledi (Safa, Oturum 51)
    [Tooltip("Projektörün teknedeki yeri (m).")]
    [SerializeField] Vector3 lamba = new Vector3(0f, 4.2f, -0.4f);
    [Tooltip("Yakalayınca takip süresi (sn) ve ışığın Storky'nin yanındaki hızı (m/s); oyuncudan yavaştır.")]
    [SerializeField] float takipSuresi = 2.6f, takipHizi = 12f;
    [Tooltip("Işıktan çıkınca göstergenin saniyede boşalma payı.")]
    [SerializeField] float bosalma = 0.5f;
    [Tooltip("Teknenin en yüksek hızı (m/s) ve uçlarda dönüşü (derece/sn).")]
    [SerializeField] float tekneHizi = 8f, tekneDonusu = 24f;
    [Tooltip("Vurulduktan sonra korunulan süre (sn).")]
    [SerializeField] float korunma = 4f;

    // Durum
    static readonly int idUyari = Shader.PropertyToID("_Uyari"), idParlama = Shader.PropertyToID("_Parlama");
    class Tekne
    {
        public Transform govde, huzme;
        public MeshRenderer cizici;
        public int desen;
        public float faz, uyari, yon, takip, dinlenme, yari, evre;      // yari: hat üstünde gidip geldiği yolun yarısı
        public Vector3 orta;
        public SurenSes motor;
    }
    readonly List<Tekne> tekneler = new List<Tekne>();
    LeylekHareket leylek;
    Renderer[] govde;
    MaterialPropertyBlock degerler;
    Mesh koni;
    Vector3 hatYonu;
    float isikta, korunmaBitis, beyaz;
    Vector3 yakalayan;              // en son gören projektör
    const float sesMenzili = 600f;  // ışığın boyundan uzun: uzaktaki tekne de duyulur

    const float motorMenzili = 220f;
    const int duyulanTekne = 4;
    float sonrakiMotor;

    // 0 güvende, 1 vurulmak üzere
    public float Tehlike => Mathf.Clamp01(isikta / sabir);
    public System.Action vuruldu;

    void Awake()
    {
        leylek = FindAnyObjectByType<LeylekHareket>();
        degerler = new MaterialPropertyBlock();
    }

    void OnDestroy()
    {
        Parlat(0f);
        if (koni != null) Destroy(koni);
    }

    // Kurulum: hat iki adanın arasındaki doğrudur. Yer: x, hattın yanına uzaklık (z), gidiş gelişin yarısı ve taramanın ortası (derece)
    public void Kur(GameObject tekneKalibi, Material malzeme, Vector3 hatBasi, Vector3 hatSonu, Vector4[] yerler)
    {
        hatYonu = new Vector3(hatSonu.x - hatBasi.x, 0f, hatSonu.z - hatBasi.z).normalized;
        koni = KoniKur();
        govde = leylek.GetComponentsInChildren<Renderer>(true);
        for (int i = 0; i < yerler.Length; i++)
        {
            Vector4 y = yerler[i];
            var t = new Tekne { desen = i % 3, faz = i * 1.7f, yon = y.w, yari = y.z, evre = i * 2.1f };
            t.orta = new Vector3(y.x, 0f, hatBasi.z + (y.x - hatBasi.x) * hatYonu.z / hatYonu.x + y.y);
            t.govde = Instantiate(tekneKalibi, t.orta, Quaternion.LookRotation(hatYonu), transform).transform;
            Yuzdur(t, 0f);
            var h = new GameObject("Huzme", typeof(MeshFilter), typeof(MeshRenderer));
            h.transform.SetParent(transform, false);
            h.transform.position = t.govde.TransformPoint(lamba);
            float r = Mathf.Tan(huzmeAcisi * Mathf.Deg2Rad) * huzmeBoyu;
            h.transform.localScale = new Vector3(r, r, huzmeBoyu);
            h.GetComponent<MeshFilter>().sharedMesh = koni;
            t.cizici = h.GetComponent<MeshRenderer>();
            t.cizici.sharedMaterial = malzeme;
            t.cizici.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            t.huzme = h.transform;
            t.motor = SurenSes.Kur(transform, t.govde.position, SesAdi.TekneMotoru, motorMenzili, 0f);
            tekneler.Add(t);
        }
    }

    // Tekne hat boyunca gidip gelir; uçlarda yavaşlar ve döner
    void Yuzdur(Tekne t, float dt)
    {
        float a = Time.time * tekneHizi / t.yari + t.evre;
        Quaternion yon = Quaternion.LookRotation(Mathf.Cos(a) >= 0f ? hatYonu : -hatYonu);
        t.govde.SetPositionAndRotation(t.orta + hatYonu * (t.yari * Mathf.Sin(a)), dt > 0f ? Quaternion.RotateTowards(t.govde.rotation, yon, tekneDonusu * dt) : yon);
        if (t.huzme != null) t.huzme.position = t.govde.TransformPoint(lamba);
        if (t.motor != null) t.motor.transform.position = t.govde.position;
    }

    // Tarama
    void Update()
    {
        float dt = Time.deltaTime, zaman = Time.time;
        if (dt <= 0f) return;
        if (zaman >= sonrakiMotor) { sonrakiMotor = zaman + 0.5f; MotorlariSec(); }
        Vector3 kus = leylek.transform.position + Vector3.up * 0.7f;
        bool ucuyor = leylek.AnlikDurum == LeylekHareket.Durum.Ucus || leylek.AnlikDurum == LeylekHareket.Durum.Kalkis;
        bool goruldu = false;
        foreach (Tekne t in tekneler)
        {
            Yuzdur(t, dt);
            float a = zaman * 0.32f + t.faz, yon, dik;
            if (t.desen == 0) { yon = 75f * Mathf.Sin(a); dik = 38f + 12f * Mathf.Sin(a * 0.6f); }             // sağa sola
            else if (t.desen == 1) { yon = 25f * Mathf.Sin(a * 0.5f); dik = 46f + 34f * Mathf.Sin(a * 1.1f); }  // aşağı yukarı
            else { yon = 60f * Mathf.Sin(a); dik = 48f + 26f * Mathf.Cos(a); }                                    // daire
            Quaternion tarama = Quaternion.Euler(-dik, t.yon + yon, 0f);
            Vector3 d = kus - t.huzme.position;
            t.dinlenme -= dt;
            if (t.takip > 0f)
            {
                // Peşinden: açısal hız, Storky'nin uzaklığında takipHizi kadar yol alır
                t.takip -= dt;
                t.huzme.rotation = Quaternion.RotateTowards(t.huzme.rotation, Quaternion.LookRotation(d), takipHizi / Mathf.Max(20f, d.magnitude) * Mathf.Rad2Deg * dt);
                if (t.takip <= 0f) t.dinlenme = 3f;
            }
            else t.huzme.rotation = Quaternion.RotateTowards(t.huzme.rotation, tarama, 26f * dt);

            bool icinde = ucuyor && zaman > korunmaBitis && d.sqrMagnitude < huzmeBoyu * huzmeBoyu && Vector3.Angle(t.huzme.forward, d) < huzmeAcisi * 1.12f
                          && !Physics.Raycast(kus, -d.normalized, d.magnitude - 8f, leylek.carpismaKatmanlari, QueryTriggerInteraction.Ignore);
            if (icinde)
            {
                yakalayan = t.huzme.position;
                if (!goruldu && isikta <= 0f) SesCalar.CalYer(SesAdi.ProjektorAc, yakalayan, sesMenzili);     // gösterge boşken yeni yakalama
            }
            goruldu |= icinde;
            if (icinde && t.takip <= 0f && t.dinlenme <= 0f) t.takip = takipSuresi;
            t.uyari = Mathf.MoveTowards(t.uyari, icinde ? 1f : 0f, dt * 6f);
            degerler.Clear();
            degerler.SetFloat(idUyari, t.uyari);
            t.cizici.SetPropertyBlock(degerler);
        }
        isikta = goruldu ? isikta + dt : Mathf.Max(0f, isikta - dt * sabir * bosalma);
        beyaz = Mathf.MoveTowards(beyaz, goruldu ? 0.55f + 0.25f * Mathf.Sin(zaman * 26f) : 0f, dt * 8f);
        Parlat(beyaz);
        if (isikta < sabir) return;
        isikta = 0f;
        korunmaBitis = zaman + korunma;
        SesCalar.CalYer(SesAdi.AvciAtis, yakalayan, sesMenzili);
        leylek.Carpildi(false);
        vuruldu?.Invoke();
    }

    // Yalnızca en yakın birkaç teknenin motoru duyulur
    void MotorlariSec()
    {
        foreach (Tekne t in tekneler)
        {
            float u = SesCalar.Uzaklik(t.motor.transform.position);
            int yakin = 0;
            foreach (Tekne o in tekneler) if (SesCalar.Uzaklik(o.motor.transform.position) < u) yakin++;
            t.motor.duzey = yakin < duyulanTekne ? 1f : 0f;
        }
    }

    void Parlat(float guc) => Parlat(govde, degerler, guc);

    // Işıkta kalan Storky beyaz parlar (Görev 3'ün kuryesi de kullanır)
    public static void Parlat(Renderer[] govde, MaterialPropertyBlock degerler, float guc)
    {
        if (govde == null) return;
        foreach (Renderer r in govde)
        {
            if (r == null) continue;
            if (guc <= 0f) { r.SetPropertyBlock(null); continue; }
            degerler.Clear();
            degerler.SetFloat(idParlama, guc);
            r.SetPropertyBlock(degerler);
        }
    }

    // Birim koni: ucu başlangıçta, ağzı z = 1'de
    public static Mesh KoniKur()
    {
        const int dilim = 28;
        var kose = new List<Vector3>();
        var uv = new List<Vector2>();
        var ucgen = new List<int>();
        for (int i = 0; i <= dilim; i++)
        {
            float a = i * Mathf.PI * 2f / dilim;
            for (int j = 0; j < 2; j++)
            {
                float r = j == 0 ? 0.03f : 1f;
                kose.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, j));
                uv.Add(new Vector2((float)i / dilim, j));
            }
            if (i == dilim) break;
            int n = i * 2;
            ucgen.AddRange(new[] { n, n + 1, n + 2, n + 2, n + 1, n + 3 });
        }
        var m = new Mesh { name = "Huzme" };
        m.SetVertices(kose);
        m.SetUVs(0, uv);
        m.SetTriangles(ucgen, 0);
        m.RecalculateNormals();
        m.RecalculateBounds();
        return m;
    }
}

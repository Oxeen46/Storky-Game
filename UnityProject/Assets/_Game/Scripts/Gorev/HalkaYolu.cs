using System;
using System.Collections.Generic;
using UnityEngine;

// Sırayla geçilen havadaki halkalar: eğitim parkuru, konser, yarış. Görev kurar. Hepsi diktir ve yolun gidişine bakar (Safa, Oturum 50):
// sıradaki parlak altın, sonrakiler soluk; aralarındaki oklar yolu gösterir. Geçilen halka yeşil parlar ve söner.
public class HalkaYolu : MonoBehaviour
{
    [Serializable]
    public struct Halka
    {
        public Vector3 yer;
        [Tooltip("Geçiş yönü (0 kuzey, 90 doğu).")]
        public float yon;
        public float yaricap;
        public Halka(Vector3 yer, float yon, float yaricap = 5f) { this.yer = yer; this.yon = yon; this.yaricap = yaricap; }
    }

    // Ayarlar (görev verir)
    public Halka[] halkalar = { };
    public Material malzeme;
    [Tooltip("Aynı anda görünen halka sayısı.")]
    public int gorunen = 3;
    [Tooltip("Kaçırılan halka geçilmiş sayılır mı (konser); değilse aynı halka beklenir.")]
    public bool kacanGecer;
    [Tooltip("Halkalar arasında yol gösteren oklar.")]
    public bool oklar = true;

    // Durum
    static readonly int idRenk = Shader.PropertyToID("_Renk"), idSolma = Shader.PropertyToID("_Solma");
    static readonly Color simdiki = new Color(1.25f, 0.74f, 0.10f), sonraki = new Color(0.62f, 0.72f, 0.84f), dogru = new Color(0.30f, 0.95f, 0.42f), yanlis = new Color(1f, 0.25f, 0.20f);
    public int No { get; private set; }
    public int Gecilen { get; private set; }
    public bool Bitti => No >= halkalar.Length;
    public Vector3 Siradaki => halkalar[Mathf.Min(No, halkalar.Length - 1)].yer;
    // sıra, geçildi mi (kaçırılınca false)
    public Action<int, bool> gecildi;

    LeylekHareket leylek;
    MeshRenderer[] ciziciler;
    readonly List<(MeshRenderer cizici, int bolum, float sira)> okCizicileri = new List<(MeshRenderer, int, float)>();
    Mesh okOrgusu;
    float[] parlama;
    bool[] iyi;
    MaterialPropertyBlock degerler;
    Vector3 onceki;

    void Start()
    {
        leylek = FindAnyObjectByType<LeylekHareket>();
        degerler = new MaterialPropertyBlock();
        ciziciler = new MeshRenderer[halkalar.Length];
        parlama = new float[halkalar.Length];
        iyi = new bool[halkalar.Length];
        for (int i = 0; i < halkalar.Length; i++)
        {
            Halka h = halkalar[i];
            var g = new GameObject("Halka" + i, typeof(MeshFilter), typeof(MeshRenderer));
            g.transform.SetParent(transform, false);
            g.transform.SetPositionAndRotation(h.yer, Quaternion.Euler(0f, h.yon, 0f));
            g.GetComponent<MeshFilter>().sharedMesh = MatematikParkuru.HalkaKur(h.yaricap, Mathf.Clamp(h.yaricap * 0.11f, 0.3f, 0.95f));
            ciziciler[i] = g.GetComponent<MeshRenderer>();
            ciziciler[i].sharedMaterial = malzeme;
            ciziciler[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        onceki = leylek.Merkez;
        if (oklar) OklariKur();
    }

    // Oklar: önceki halkadan sıradakine, yolun biraz altında; yüzleri arkadan gelen Storky'ye dönüktür
    void OklariKur()
    {
        const float ara = 11f;
        okOrgusu = OkKur();
        for (int i = 0; i < halkalar.Length; i++)
        {
            Vector3 a = i == 0 ? halkalar[0].yer - Quaternion.Euler(0f, halkalar[0].yon, 0f) * Vector3.forward * 45f : halkalar[i - 1].yer, d = halkalar[i].yer - a;
            float r = halkalar[i].yaricap;
            int adet = Mathf.FloorToInt((d.magnitude - ara) / ara);
            for (int j = 1; j <= adet; j++)
            {
                var g = new GameObject("Ok", typeof(MeshFilter), typeof(MeshRenderer));
                g.transform.SetParent(transform, false);
                g.transform.SetPositionAndRotation(a + d * (j / (adet + 1f)) + Vector3.down * (r * 0.42f), Quaternion.LookRotation(d) * Quaternion.Euler(-38f, 0f, 0f));
                g.transform.localScale = Vector3.one * Mathf.Clamp(r * 0.3f, 0.9f, 2.4f);
                g.GetComponent<MeshFilter>().sharedMesh = okOrgusu;
                var c = g.GetComponent<MeshRenderer>();
                c.sharedMaterial = malzeme;
                c.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                c.enabled = false;
                okCizicileri.Add((c, i, j / (float)adet));
            }
        }
    }

    // İleriyi (+z) gösteren kalın açılı ok, iki yüzlü
    static Mesh OkKur()
    {
        var m = new Mesh { name = "YolOku" };
        m.vertices = new[] { new Vector3(-1f, 0f, -0.75f), new Vector3(0f, 0f, 0.45f), new Vector3(1f, 0f, -0.75f), new Vector3(-1f, 0f, -0.1f), new Vector3(0f, 0f, 1.1f), new Vector3(1f, 0f, -0.1f) };
        m.uv = new Vector2[6];
        m.triangles = new[] { 0, 3, 4, 0, 4, 1, 1, 4, 5, 1, 5, 2, 0, 4, 3, 0, 1, 4, 1, 5, 4, 1, 2, 5 };
        m.RecalculateBounds();
        return m;
    }

    void OnDestroy()
    {
        if (okOrgusu != null) Destroy(okOrgusu);
        if (ciziciler == null) return;
        foreach (MeshRenderer r in ciziciler) if (r != null) Destroy(r.GetComponent<MeshFilter>().sharedMesh);
    }

    // Baştan başlatır (yarış yeniden, süre bitti)
    public void Sifirla(int no = 0)
    {
        No = no;
        Gecilen = no;
        for (int i = 0; parlama != null && i < parlama.Length; i++) parlama[i] = 0f;
    }

    // Test: bütün halkalar geçilmiş sayılır
    public void TestBitir() => No = Gecilen = halkalar.Length;

    void Update()
    {
        Vector3 yer = leylek.Merkez, eski = onceki;
        onceki = yer;
        if (!Bitti && Time.deltaTime > 0f && (yer - eski).sqrMagnitude < 900f) Denetle(eski, yer);
        Ciz();
    }

    void Denetle(Vector3 eski, Vector3 yer)
    {
        Halka h = halkalar[No];
        Vector3 yon = Quaternion.Euler(0f, h.yon, 0f) * Vector3.forward;
        float a = Vector3.Dot(eski - h.yer, yon), b = Vector3.Dot(yer - h.yer, yon);
        if (a > 0f == b > 0f) return;                                   // düzlemi geçmedi
        Vector3 p = Vector3.Lerp(eski, yer, a / (a - b));
        float uzak = Vector3.Distance(p, h.yer);
        bool icinden = uzak < h.yaricap + 0.6f;
        if (icinden) Gec(true);
        else if (kacanGecer && a < 0f && uzak < 60f) Gec(false);
    }

    void Gec(bool oldu)
    {
        int no = No;
        parlama[no] = 1f;
        iyi[no] = oldu;
        if (oldu) SesCalar.Cal(SesAdi.Topla, perde: ArtArdaPerde());
        else { ArtArdaSifirla(); SesCalar.Cal(SesAdi.Olmadi); }
        if (oldu) Gecilen++;
        if (oldu || kacanGecer) No++;
        gecildi?.Invoke(no, oldu);
    }

    // Art arda toplamada perde do re mi sol la diye yükselir (halkalar ve mini oyunlar ortak kullanır)
    static readonly float[] artArdaPerdeleri = { 1f, 1.122f, 1.26f, 1.498f, 1.682f };
    const float artArdaArasi = 2.5f;
    static int artArdaSayisi;
    static float sonAlis;

    public static float ArtArdaPerde()
    {
        if (Time.time < sonAlis || Time.time - sonAlis > artArdaArasi) artArdaSayisi = 0;
        sonAlis = Time.time;
        float perde = artArdaPerdeleri[Mathf.Min(artArdaSayisi, artArdaPerdeleri.Length - 1)];
        artArdaSayisi++;
        return perde;
    }

    public static void ArtArdaSifirla() => artArdaSayisi = 0;

    void Ciz()
    {
        for (int i = 0; i < ciziciler.Length; i++)
        {
            parlama[i] = Mathf.MoveTowards(parlama[i], 0f, Time.deltaTime * 1.6f);
            bool acik = i >= No && i < No + gorunen || parlama[i] > 0f;
            if (ciziciler[i].enabled != acik) ciziciler[i].enabled = acik;
            if (!acik) continue;
            Color c = i == No ? simdiki * (1f + 0.25f * Mathf.Sin(Time.time * 5f)) : sonraki;
            if (parlama[i] > 0f) c = Color.Lerp(c, (iyi[i] ? dogru : yanlis) * 1.4f, parlama[i]);
            degerler.SetColor(idRenk, c);
            degerler.SetFloat(idSolma, i <= No ? 1f : 0.45f);
            ciziciler[i].SetPropertyBlock(degerler);
        }
        // Sıradakine giden oklar altın ve akar, ondan sonraki bölüm soluktur
        foreach (var (cizici, bolum, sira) in okCizicileri)
        {
            bool acik = bolum == No || bolum == No + 1;
            if (cizici.enabled != acik) cizici.enabled = acik;
            if (!acik) continue;
            float dalga = Mathf.Repeat(Time.time * 1.1f - sira, 1f);
            degerler.SetColor(idRenk, bolum == No ? simdiki * (0.75f + 0.75f * (1f - dalga) * (1f - dalga)) : sonraki);
            degerler.SetFloat(idSolma, bolum == No ? 1f : 0.3f);
            cizici.SetPropertyBlock(degerler);
        }
    }
}

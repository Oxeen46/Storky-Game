using System;
using UnityEngine;

// Sırayla geçilen havadaki halkalar: eğitim parkuru, konser, yarış. Görev kurar; geçilen halka yeşil parlar ve söner, sıradaki sarı, sonrakiler soluktur.
// yatis doluysa halkadan o yana yatmış (Air Roll) geçmek gerekir; halka o yana eğik durur ve basıktır.
public class HalkaYolu : MonoBehaviour
{
    [Serializable]
    public struct Halka
    {
        public Vector3 yer;
        [Tooltip("Geçiş yönü (0 kuzey, 90 doğu).")]
        public float yon;
        public float yaricap;
        [Tooltip("0: serbest. +1 sağa, -1 sola yatarak geçilir. 2: hangi yana olursa.")]
        public int yatis;
        public Halka(Vector3 yer, float yon, float yaricap = 5f, int yatis = 0) { this.yer = yer; this.yon = yon; this.yaricap = yaricap; this.yatis = yatis; }
    }

    // Ayarlar (görev verir)
    public Halka[] halkalar = { };
    public Material malzeme;
    [Tooltip("Aynı anda görünen halka sayısı.")]
    public int gorunen = 3;
    [Tooltip("Kaçırılan halka geçilmiş sayılır mı (konser); değilse aynı halka beklenir.")]
    public bool kacanGecer;
    [Tooltip("Yatış gereken halkada en az yatış (derece).")]
    public float enAzYatis = 25f;

    // Durum
    static readonly int idRenk = Shader.PropertyToID("_Renk");
    static readonly Color simdiki = new Color(1f, 0.70f, 0.16f), sonraki = new Color(0.45f, 0.62f, 0.80f), dogru = new Color(0.30f, 0.95f, 0.42f), yanlis = new Color(1f, 0.25f, 0.20f);
    public int No { get; private set; }
    public int Gecilen { get; private set; }
    public bool Bitti => No >= halkalar.Length;
    public Vector3 Siradaki => halkalar[Mathf.Min(No, halkalar.Length - 1)].yer;
    // sıra, geçildi mi (kaçırılınca ya da yatmadan geçince false)
    public Action<int, bool> gecildi;

    LeylekHareket leylek;
    MeshRenderer[] ciziciler;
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
            float yatik = h.yatis == 0 ? 0f : h.yatis == 2 ? -45f : -45f * h.yatis;
            g.transform.SetPositionAndRotation(h.yer, Quaternion.Euler(0f, h.yon, yatik));
            if (h.yatis != 0) g.transform.localScale = new Vector3(1f, 0.42f, 1f);
            g.GetComponent<MeshFilter>().sharedMesh = MatematikParkuru.HalkaKur(h.yaricap, Mathf.Clamp(h.yaricap * 0.075f, 0.25f, 0.6f));
            ciziciler[i] = g.GetComponent<MeshRenderer>();
            ciziciler[i].sharedMaterial = malzeme;
            ciziciler[i].shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        onceki = leylek.Merkez;
    }

    void OnDestroy()
    {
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
        if (icinden)
        {
            bool yatik = h.yatis == 0 || (h.yatis == 2 ? Mathf.Abs(leylek.Yatis) : leylek.Yatis * h.yatis) > enAzYatis;
            Gec(yatik);
        }
        else if (kacanGecer && a < 0f && uzak < 60f) Gec(false);
    }

    void Gec(bool oldu)
    {
        int no = No;
        parlama[no] = 1f;
        iyi[no] = oldu;
        if (oldu) Gecilen++;
        if (oldu || kacanGecer) No++;
        gecildi?.Invoke(no, oldu);
    }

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
            ciziciler[i].SetPropertyBlock(degerler);
        }
    }
}

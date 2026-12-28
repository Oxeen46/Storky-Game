using System;
using System.Collections.Generic;
using UnityEngine;

// Görev 9: havada yan yana iki halka; doğru cevabın halkasından geçilir. Yanlış halkanın cezası yoktur, yalnızca doğru sayılmaz.
// Soru ekranın alt ortasında, cevaplar halkaların üstünde görünür (GorevEkrani). Sıradaki halkalar önceden soluk görünür.
public class MatematikParkuru : MonoBehaviour
{
    [Serializable]
    public struct Soru
    {
        public Vector3 yer;
        [Tooltip("Uçuş yönü (0 kuzey, 90 doğu).")]
        public float yon;
        public string soru, sol, sag;
        public bool dogruSolda;
    }

    // Ayarlar (GorevYonetici verir)
    public Soru[] sorular;
    public float yaricap = 7f, aralik = 19f;
    public Material malzeme;

    // Durum
    static readonly int idRenk = Shader.PropertyToID("_Renk");
    static readonly Color simdiki = new Color(1f, 0.70f, 0.16f), sonrakiRenk = new Color(0.45f, 0.62f, 0.80f), dogruRenk = new Color(0.30f, 0.95f, 0.42f), yanlisRenk = new Color(1f, 0.25f, 0.20f);
    public int No { get; private set; }
    public bool Bitti => No >= sorular.Length;
    public int Dogru { get; private set; }
    public Action<bool> gecildi;

    LeylekHareket leylek;
    readonly List<MeshRenderer> halkalar = new List<MeshRenderer>();
    MaterialPropertyBlock degerler;
    Mesh halka;
    Vector3 onceki;

    void Start()
    {
        leylek = FindAnyObjectByType<LeylekHareket>();
        degerler = new MaterialPropertyBlock();
        halka = HalkaKur(yaricap, 0.55f);
        for (int i = 0; i < sorular.Length; i++)
            for (int j = 0; j < 2; j++)
            {
                var g = new GameObject("Halka", typeof(MeshFilter), typeof(MeshRenderer));
                g.transform.SetParent(transform, false);
                g.transform.SetPositionAndRotation(Merkez(i, j == 0), Quaternion.Euler(0f, sorular[i].yon, 0f));
                g.GetComponent<MeshFilter>().sharedMesh = halka;
                var r = g.GetComponent<MeshRenderer>();
                r.sharedMaterial = malzeme;
                r.enabled = false;
                halkalar.Add(r);
            }
        onceki = leylek.transform.position;
        Boya();
    }

    void OnDestroy() => Destroy(halka);

    public Vector3 Merkez(int i, bool sol) => sorular[i].yer + Quaternion.Euler(0f, sorular[i].yon, 0f) * Vector3.right * (aralik * (sol ? -0.5f : 0.5f));

    void Update()
    {
        Vector3 p = leylek.transform.position + Vector3.up * 0.6f, o = onceki;
        onceki = p;
        if (Bitti || Time.deltaTime <= 0f || (p - o).sqrMagnitude > 400f) return;
        Quaternion ters = Quaternion.Inverse(Quaternion.Euler(0f, sorular[No].yon, 0f));
        Vector3 a = ters * (o - sorular[No].yer), b = ters * (p - sorular[No].yer);
        if (a.z < 0f == b.z < 0f) return;
        Vector3 k = Vector3.Lerp(a, b, a.z / (a.z - b.z));
        bool sol = k.x < 0f;
        if (new Vector2(k.x - (sol ? -0.5f : 0.5f) * aralik, k.y).magnitude > yaricap) return;
        bool dogru = sol == sorular[No].dogruSolda;
        if (dogru) Dogru++;
        Renk(halkalar[No * 2 + (sol ? 0 : 1)], dogru ? dogruRenk : yanlisRenk);
        halkalar[No * 2 + (sol ? 1 : 0)].enabled = false;
        No++;
        Boya();
        gecildi?.Invoke(dogru);
    }

    // Test: kalan sorular doğru sayılır
    public void TestBitir()
    {
        No = Dogru = sorular.Length;
        foreach (MeshRenderer r in halkalar) r.enabled = false;
    }

    void Boya()
    {
        for (int i = No; i < Mathf.Min(No + 2, sorular.Length); i++)
            for (int j = 0; j < 2; j++)
            {
                halkalar[i * 2 + j].enabled = true;
                Renk(halkalar[i * 2 + j], i == No ? simdiki : sonrakiRenk);
            }
        for (int i = 0; i < (No - 1) * 2; i++) halkalar[i].enabled = false;
    }

    void Renk(MeshRenderer r, Color c)
    {
        degerler.SetColor(idRenk, c);
        r.SetPropertyBlock(degerler);
    }

    public static Mesh HalkaKur(float r, float et)
    {
        const int n = 36, m = 6;
        var kose = new Vector3[(n + 1) * (m + 1)];
        var uv = new Vector2[kose.Length];
        var ucgen = new List<int>();
        for (int i = 0; i <= n; i++)
            for (int j = 0; j <= m; j++)
            {
                float a = i * Mathf.PI * 2f / n, b = j * Mathf.PI * 2f / m;
                float d = r + Mathf.Cos(b) * et;
                int k = i * (m + 1) + j;
                kose[k] = new Vector3(Mathf.Cos(a) * d, Mathf.Sin(a) * d, Mathf.Sin(b) * et);
                uv[k] = new Vector2((float)i / n, (float)j / m);
                if (i < n && j < m) ucgen.AddRange(new[] { k, k + m + 1, k + 1, k + 1, k + m + 1, k + m + 2 });
            }
        var o = new Mesh { name = "ParkurHalkasi", vertices = kose, uv = uv, triangles = ucgen.ToArray() };
        o.RecalculateBounds();
        return o;
    }
}

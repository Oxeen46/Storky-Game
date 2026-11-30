using System.Collections.Generic;
using UnityEngine;

// Deniz yüzeyi ızgarası: ortada sık ve eşit hücreler, dışa doğru büyüyen hücreler.
// Mesh bir kez kurulur; kameraya göre taşınmayı Storky/Su shader'ı yapar (ızgara adımına oturarak).
// Bu yüzden her kamera (oyun ve Scene görünümü) denizi kendi altında görür.
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class DenizIzgara : MonoBehaviour
{
    // Izgara ölçüleri
    [Tooltip("Ortadaki hücrenin boyu (m). Su materyalindeki ızgara adımıyla aynı olmalı.")]
    public float hucreBoyu = 5f;
    [Tooltip("Sık bölgenin yarı genişliği (m).")]
    public float sikYariGenislik = 300f;
    [Tooltip("Denizin kameradan uzandığı mesafe (m).")]
    public float uzaklik = 6500f;
    [Tooltip("Sık bölgenin dışında kalan halka sayısı (her yönde).")]
    public int disHalkaSayisi = 28;

    Mesh mesh;

    // Yaşam döngüsü
    void OnEnable() => Kur();
    void OnValidate() { if (isActiveAndEnabled) Kur(); }

    void OnDisable()
    {
        if (mesh == null) return;
        if (Application.isPlaying) Destroy(mesh); else DestroyImmediate(mesh);
        mesh = null;
    }

    // Mesh kurulumu
    void Kur()
    {
        float[] eksen = EksenNoktalari();
        int n = eksen.Length;

        var koseler = new Vector3[n * n];
        for (int z = 0; z < n; z++)
            for (int x = 0; x < n; x++)
                koseler[z * n + x] = new Vector3(eksen[x], 0f, eksen[z]);

        var ucgenler = new int[(n - 1) * (n - 1) * 6];
        int i = 0;
        for (int z = 0; z < n - 1; z++)
        {
            for (int x = 0; x < n - 1; x++)
            {
                int a = z * n + x, b = a + 1, c = a + n, d = c + 1;
                // köşegen yönü dama tahtası gibi değişir; faset deseni düzenli görünmez
                if (((x + z) & 1) == 0)
                {
                    ucgenler[i++] = a; ucgenler[i++] = c; ucgenler[i++] = d;
                    ucgenler[i++] = a; ucgenler[i++] = d; ucgenler[i++] = b;
                }
                else
                {
                    ucgenler[i++] = a; ucgenler[i++] = c; ucgenler[i++] = b;
                    ucgenler[i++] = b; ucgenler[i++] = c; ucgenler[i++] = d;
                }
            }
        }

        if (mesh == null)
        {
            mesh = new Mesh { name = "DenizIzgara", hideFlags = HideFlags.DontSave };
            mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        }
        mesh.Clear();
        mesh.vertices = koseler;
        mesh.triangles = ucgenler;
        // ızgara shader'da kameraya taşındığı için sınır kutusu bütün dünyayı kaplar
        mesh.bounds = new Bounds(Vector3.zero, new Vector3(40000f, 50f, 40000f));
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

    // Bir eksendeki nokta konumları: ortada eşit aralık, dışarıda büyüyen aralık
    float[] EksenNoktalari()
    {
        var liste = new List<float>();
        int sikAdet = Mathf.Max(1, Mathf.RoundToInt(sikYariGenislik / hucreBoyu));
        float sikSon = sikAdet * hucreBoyu;

        // dış halkalar: hücre boyu sabit oranla büyür, son nokta uzaklığa denk gelir
        float oran = OranBul(hucreBoyu, uzaklik - sikSon, disHalkaSayisi);
        var dis = new List<float>();
        float konum = sikSon, adim = hucreBoyu;
        for (int k = 0; k < disHalkaSayisi; k++)
        {
            adim *= oran;
            konum += adim;
            dis.Add(konum);
        }

        for (int k = dis.Count - 1; k >= 0; k--) liste.Add(-dis[k]);
        for (int k = -sikAdet; k <= sikAdet; k++) liste.Add(k * hucreBoyu);
        foreach (float d in dis) liste.Add(d);
        return liste.ToArray();
    }

    // adim * (r + r^2 + ... + r^n) = mesafe denklemini çözen oran
    static float OranBul(float adim, float mesafe, int n)
    {
        float alt = 1.0001f, ust = 3f;
        for (int k = 0; k < 60; k++)
        {
            float r = (alt + ust) * 0.5f;
            float toplam = 0f, us = 1f;
            for (int j = 0; j < n; j++) { us *= r; toplam += us; }
            if (adim * toplam > mesafe) ust = r; else alt = r;
        }
        return (alt + ust) * 0.5f;
    }
}

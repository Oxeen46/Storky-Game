using System.Collections.Generic;
using UnityEngine;

// Keşif adalarının koddan kurulan küçük örgüleri (elmas, kutu, nota, kuş). uv hep sıfırdır: halka malzemesinin
// şeridi görünmez, düz renkli ve köşeli gölgeli kalır.
public static class AdaSekil
{
    // Saklananlar
    static readonly int idRenk = Shader.PropertyToID("_Renk");
    static Mesh elmas, kutu, nota;
    static readonly Mesh[] kus = new Mesh[4];

    // Örgüler
    public static Mesh Elmas
    {
        get
        {
            if (elmas != null) return elmas;
            var v = new List<Vector3>();
            ElmasEkle(v, Vector3.zero, Vector3.one * 0.5f);
            return elmas = Kur("AdaElmas", v);
        }
    }

    public static Mesh Kutu
    {
        get
        {
            if (kutu != null) return kutu;
            var v = new List<Vector3>();
            KutuEkle(v, Vector3.zero, Vector3.one * 0.5f);
            return kutu = Kur("AdaKutu", v);
        }
    }

    public static Mesh Nota
    {
        get
        {
            if (nota != null) return nota;
            var v = new List<Vector3>();
            ElmasEkle(v, Vector3.zero, new Vector3(0.28f, 0.2f, 0.16f));
            KutuEkle(v, new Vector3(0.24f, 0.45f, 0f), new Vector3(0.035f, 0.45f, 0.035f));
            CiftYuz(v, new Vector3(0.27f, 0.9f, 0f), new Vector3(0.62f, 0.62f, 0f), new Vector3(0.27f, 0.66f, 0f));
            return nota = Kur("AdaNota", v);
        }
    }

    // Kuşun kanat kareleri: 0 yukarı, 1 düz, 2 aşağı, 3 kapalı
    public static Mesh Kus(int kare)
    {
        if (kus[kare] != null) return kus[kare];
        var v = new List<Vector3>();
        ElmasEkle(v, Vector3.zero, new Vector3(0.13f, 0.12f, 0.26f));
        ElmasEkle(v, new Vector3(0f, 0.11f, 0.22f), Vector3.one * 0.09f);
        CiftYuz(v, new Vector3(-0.03f, 0.11f, 0.29f), new Vector3(0.03f, 0.11f, 0.29f), new Vector3(0f, 0.09f, 0.39f));
        CiftYuz(v, new Vector3(0f, 0f, -0.2f), new Vector3(-0.12f, 0.03f, -0.44f), new Vector3(0.12f, 0.03f, -0.44f));
        for (int s = -1; s <= 1; s += 2)
        {
            Vector3 uc = kare == 3 ? new Vector3(s * 0.16f, 0.06f, -0.36f) : new Vector3(s * 0.52f, kare == 0 ? 0.3f : kare == 1 ? 0.06f : -0.2f, -0.08f);
            CiftYuz(v, new Vector3(s * 0.08f, 0.04f, 0.12f), uc, new Vector3(s * 0.08f, 0.04f, -0.14f));
        }
        return kus[kare] = Kur("AdaKus" + kare, v);
    }

    // Çizim
    public static MeshRenderer Ciz(Transform ust, string ad, Mesh orgu, Material malzeme, Color renk)
    {
        var g = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
        g.transform.SetParent(ust, false);
        g.GetComponent<MeshFilter>().sharedMesh = orgu;
        var r = g.GetComponent<MeshRenderer>();
        r.sharedMaterial = malzeme;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        Renk(r, renk);
        return r;
    }

    public static void Renk(Renderer r, Color renk)
    {
        var b = new MaterialPropertyBlock();
        b.SetColor(idRenk, renk);
        r.SetPropertyBlock(b);
    }

    // Kurucular: her üçgen kendi köşelerini taşır
    static Mesh Kur(string ad, List<Vector3> v)
    {
        var ucgen = new int[v.Count];
        for (int i = 0; i < ucgen.Length; i++) ucgen[i] = i;
        var m = new Mesh { name = ad };
        m.SetVertices(v);
        m.uv = new Vector2[v.Count];
        m.triangles = ucgen;
        m.RecalculateBounds();
        return m;
    }

    static void CiftYuz(List<Vector3> v, Vector3 a, Vector3 b, Vector3 c)
    {
        v.Add(a); v.Add(b); v.Add(c);
        v.Add(a); v.Add(c); v.Add(b);
    }

    // Yüzü merkezden dışarı bakacak biçimde ekler
    static void Disa(List<Vector3> v, Vector3 a, Vector3 b, Vector3 c, Vector3 merkez)
    {
        if (Vector3.Dot(Vector3.Cross(b - a, c - a), (a + b + c) / 3f - merkez) < 0f) (b, c) = (c, b);
        v.Add(a); v.Add(b); v.Add(c);
    }

    static void ElmasEkle(List<Vector3> v, Vector3 m, Vector3 r)
    {
        for (int x = -1; x <= 1; x += 2)
            for (int y = -1; y <= 1; y += 2)
                for (int z = -1; z <= 1; z += 2)
                    Disa(v, m + new Vector3(x * r.x, 0f, 0f), m + new Vector3(0f, y * r.y, 0f), m + new Vector3(0f, 0f, z * r.z), m);
    }

    static void KutuEkle(List<Vector3> v, Vector3 m, Vector3 r)
    {
        for (int eksen = 0; eksen < 3; eksen++)
            for (int yon = -1; yon <= 1; yon += 2)
            {
                Vector3 n = Vector3.zero, a = Vector3.zero, b = Vector3.zero;
                n[eksen] = yon * r[eksen];
                a[(eksen + 1) % 3] = r[(eksen + 1) % 3];
                b[(eksen + 2) % 3] = r[(eksen + 2) % 3];
                Disa(v, m + n - a - b, m + n + a - b, m + n + a + b, m);
                Disa(v, m + n - a - b, m + n + a + b, m + n - a + b, m);
            }
    }
}

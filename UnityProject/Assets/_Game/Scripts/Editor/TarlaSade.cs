using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Storky.Editor
{
    // Bugday blogunun uzaktaki hali (Oturum 41): binlerce basak yerine ustu alcak piramitlerle kapli tek kutle.
    // Duz ust kullanilmaz: basaklar gunes yonunden parlak, karsidan koyu gorunur; piramit yuzleri ayni isigi verir.
    // Kutle blogun disini aynen kaplar; renkler blogun kendi basak renkleridir. YerlesimPrefabKurucu cagirir.
    public static class TarlaSade
    {
        // Ayarlar
        public const string onEk = "TarlaBugday";
        public const float mesafe = 160f;           // bundan yakinda basaklar cizilir
        public const string klasor = "Assets/_Game/Models/Dogal/TarlaSade";
        const float dipOrani = 0.68f;               // piramitlerin dibi, blok boyunun orani
        const float piramitEni = 1.5f;
        const int palet = 16;
        const int basakRengi = 2;

        // Prefab'a sade kademeyi ekler; carpisma uretildikten sonra cagrilir
        public static void Ekle(GameObject kok, string ad)
        {
            MeshRenderer asil = kok.GetComponentInChildren<MeshRenderer>(true);
            var nesne = new GameObject("Sade", typeof(MeshFilter), typeof(MeshRenderer));
            nesne.transform.SetParent(asil.transform, false);
            nesne.GetComponent<MeshFilter>().sharedMesh = Uret(asil.GetComponent<MeshFilter>().sharedMesh, ad);
            var sade = nesne.GetComponent<MeshRenderer>();
            sade.sharedMaterial = asil.sharedMaterial;
            sade.shadowCastingMode = ShadowCastingMode.Off;
            DekorGizleme.Kur(kok, mesafe, sade);
        }

        // Kutu: alt yuz yok, ust yuz uzun kenara dik seritler
        static Mesh Uret(Mesh asil, string ad)
        {
            Bounds b = asil.bounds;
            RenkleriBul(asil, out Vector2 govde, out Vector2[] basak);
            float dip = Mathf.Lerp(b.min.y, b.max.y, dipOrani);
            Vector3 a = b.min, c = new Vector3(b.max.x, dip, b.max.z);

            var v = new List<Vector3>();
            var uv = new List<Vector2>();
            var t = new List<int>();
            void Yuz(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector2 renk)
            {
                int i = v.Count;
                v.AddRange(new[] { p0, p1, p2, p3 });
                uv.AddRange(new[] { renk, renk, renk, renk });
                t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 });
            }
            Yuz(new Vector3(a.x, a.y, a.z), new Vector3(a.x, c.y, a.z), new Vector3(c.x, c.y, a.z), new Vector3(c.x, a.y, a.z), govde);
            Yuz(new Vector3(c.x, a.y, c.z), new Vector3(c.x, c.y, c.z), new Vector3(a.x, c.y, c.z), new Vector3(a.x, a.y, c.z), govde);
            Yuz(new Vector3(a.x, a.y, c.z), new Vector3(a.x, c.y, c.z), new Vector3(a.x, c.y, a.z), new Vector3(a.x, a.y, a.z), govde);
            Yuz(new Vector3(c.x, a.y, a.z), new Vector3(c.x, c.y, a.z), new Vector3(c.x, c.y, c.z), new Vector3(c.x, a.y, c.z), govde);
            int nx = Mathf.Max(1, Mathf.RoundToInt(b.size.x / piramitEni)), nz = Mathf.Max(1, Mathf.RoundToInt(b.size.z / piramitEni));
            for (int i = 0; i < nx * nz; i++)
            {
                int ix = i % nx, iz = i / nx;
                float x0 = Mathf.Lerp(a.x, c.x, (float)ix / nx), x1 = Mathf.Lerp(a.x, c.x, (ix + 1f) / nx);
                float z0 = Mathf.Lerp(a.z, c.z, (float)iz / nz), z1 = Mathf.Lerp(a.z, c.z, (iz + 1f) / nz);
                Vector3 tepe = new Vector3((x0 + x1) / 2f, b.max.y, (z0 + z1) / 2f);
                var kose = new[] { new Vector3(x0, dip, z0), new Vector3(x0, dip, z1), new Vector3(x1, dip, z1), new Vector3(x1, dip, z0) };
                Vector2 renk = basak[(ix + iz) % basak.Length];
                for (int k = 0; k < 4; k++)
                {
                    int n = v.Count;
                    v.AddRange(new[] { kose[k], kose[(k + 1) % 4], tepe });
                    uv.AddRange(new[] { renk, renk, renk });
                    t.AddRange(new[] { n, n + 1, n + 2 });
                }
            }

            string yol = klasor + "/" + ad + "_Sade.asset";
            var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(yol);
            bool yeni = mesh == null;
            if (yeni) mesh = new Mesh();
            mesh.Clear();
            mesh.name = ad + "_Sade";
            mesh.SetVertices(v);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(t, 0);
            mesh.RecalculateNormals();
            if (yeni) AssetDatabase.CreateAsset(mesh, yol);
            else EditorUtility.SetDirty(mesh);
            return mesh;
        }

        // Buyuk yuzlerin en genis rengi govde; kalan (basak) yuzlerin en genis renkleri piramitler
        static void RenkleriBul(Mesh m, out Vector2 govde, out Vector2[] basak)
        {
            Vector3[] v = m.vertices;
            Vector2[] uv = m.uv;
            int[] t = m.triangles;
            var buyuk = new float[palet * palet];
            var kucuk = new float[palet * palet];
            for (int i = 0; i < t.Length; i += 3)
            {
                float alan = Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]).magnitude * 0.5f;
                int hucre = (int)(uv[t[i]].y * palet) * palet + (int)(uv[t[i]].x * palet);
                if (alan >= 0.5f) buyuk[hucre] += alan; else kucuk[hucre] += alan;
            }
            govde = Merkez(EnBuyuk(buyuk));
            basak = new Vector2[basakRengi];
            for (int i = 0; i < basakRengi; i++)
            {
                int hucre = EnBuyuk(kucuk);
                basak[i] = Merkez(hucre);
                kucuk[hucre] = 0f;
            }
        }

        static int EnBuyuk(float[] d)
        {
            int en = 0;
            for (int i = 1; i < d.Length; i++) if (d[i] > d[en]) en = i;
            return en;
        }

        static Vector2 Merkez(int hucre) => new Vector2((hucre % palet + 0.5f) / palet, (hucre / palet + 0.5f) / palet);
    }
}

using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Storky.Editor
{
    // Bugday blogunun uzaktaki hali (Oturum 41): binlerce basak yerine ustu iki renk seritli tek kutle.
    // Kutle blogun disini aynen kaplar; renkler blogun kendi basak renkleridir. YerlesimPrefabKurucu cagirir.
    public static class TarlaSade
    {
        // Ayarlar
        public const string onEk = "TarlaBugday";
        public const float mesafe = 130f;           // bundan yakinda basaklar cizilir
        public const string klasor = "Assets/_Game/Models/Dogal/TarlaSade";
        const float ustOrani = 0.86f;               // kutlenin ustu basaklarin ortalama boyunda
        const float seritEni = 1.2f;
        const int palet = 16;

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
            RenkleriBul(asil, out Vector2 govde, out Vector2 basakAcik, out Vector2 basakKoyu);
            float ust = Mathf.Lerp(b.min.y, b.max.y, ustOrani);
            Vector3 a = new Vector3(b.min.x, b.min.y, b.min.z), c = new Vector3(b.max.x, ust, b.max.z);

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
            int serit = Mathf.Max(1, Mathf.RoundToInt(b.size.z / seritEni));
            for (int i = 0; i < serit; i++)
            {
                float z0 = Mathf.Lerp(a.z, c.z, (float)i / serit), z1 = Mathf.Lerp(a.z, c.z, (i + 1f) / serit);
                Yuz(new Vector3(a.x, c.y, z0), new Vector3(a.x, c.y, z1), new Vector3(c.x, c.y, z1), new Vector3(c.x, c.y, z0), i % 2 == 0 ? basakAcik : basakKoyu);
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

        // Buyuk yuzlerin en genis rengi govde; kalan (basak) yuzlerin en genis iki rengi ust seritler
        static void RenkleriBul(Mesh m, out Vector2 govde, out Vector2 basak1, out Vector2 basak2)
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
            int ilk = EnBuyuk(kucuk);
            basak1 = Merkez(ilk);
            kucuk[ilk] = 0f;
            basak2 = Merkez(EnBuyuk(kucuk));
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

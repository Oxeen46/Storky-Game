using System.Collections.Generic;
using UnityEngine;

namespace Storky.Editor
{
    // Cam hücreli (palet satır 11, sütun 13-15) üçgenlerin uv'sine cam panelinin içindeki yeri işler:
    // hücrenin içinde u = soldan sağa, v = alttan üste. Hücre değişmediği için paletten okunan renk aynı kalır.
    // Dunya.shader bununla camı üstten alta geçişli ve çapraz parıltılı çizer (Oturum 37).
    public static class CamUv
    {
        // Palet
        const int izgara = 16;
        const int camSatiri = 11;
        const int ilkCamSutunu = 13;

        // Eşikler (m)
        const float duzlemPayi = 0.05f;
        const float icPayi = 0.03f;

        class Panel
        {
            public Vector3 normal, sag;
            public float uzaklik, x0 = float.MaxValue, x1 = float.MinValue, y0 = float.MaxValue, y1 = float.MinValue;
            public readonly HashSet<int> koseler = new HashSet<int>();
            public Panel ust;
            public float Alan => (x1 - x0) * (y1 - y0);
        }

        // Giriş
        public static void Isle(Mesh mesh)
        {
            if (mesh == null) return;
            Vector2[] uv = mesh.uv;
            if (uv == null || uv.Length == 0) return;

            var camKose = new bool[uv.Length];
            bool var_ = false;
            for (int i = 0; i < uv.Length; i++)
                if (CamMi(uv[i])) { camKose[i] = true; var_ = true; }
            if (!var_) return;

            Vector3[] p = mesh.vertices, n = mesh.normals;
            List<Panel> paneller = PanelleriBul(UcgenleriAl(mesh), camKose, p, n);

            // küçük parıltı levhaları: aynı düzlemde daha büyük bir camın içindeyse onun parçası sayılır
            foreach (Panel a in paneller)
                foreach (Panel b in paneller)
                    if (a != b && b.Alan > a.Alan * 1.5f && Icinde(a, b) && (a.ust == null || b.Alan > a.ust.Alan)) a.ust = b;

            foreach (Panel panel in paneller)
            {
                Panel q = panel.ust ?? panel;
                foreach (int i in panel.koseler)
                {
                    float s = Mathf.InverseLerp(q.x0, q.x1, Vector3.Dot(p[i], q.sag));
                    float t = Mathf.InverseLerp(q.y0, q.y1, p[i].y);
                    int sutun = panel.ust != null ? ilkCamSutunu : Mathf.Min(izgara - 1, (int)(uv[i].x * izgara));
                    uv[i] = new Vector2((sutun + 0.1f + 0.8f * s) / izgara, (izgara - 1 - camSatiri + 0.1f + 0.8f * t) / izgara);
                }
            }
            mesh.uv = uv;
        }

        // Yardımcılar
        static bool CamMi(Vector2 u)
        {
            return (int)((1f - u.y) * izgara) == camSatiri && (int)(u.x * izgara) >= ilkCamSutunu;
        }

        static List<int> UcgenleriAl(Mesh mesh)
        {
            var hepsi = new List<int>();
            for (int i = 0; i < mesh.subMeshCount; i++) hepsi.AddRange(mesh.GetTriangles(i));
            return hepsi;
        }

        static bool Icinde(Panel a, Panel b)
        {
            return Vector3.Dot(a.normal, b.normal) > 0.99f && Mathf.Abs(a.uzaklik - b.uzaklik) < duzlemPayi
                && a.x0 > b.x0 - icPayi && a.x1 < b.x1 + icPayi && a.y0 > b.y0 - icPayi && a.y1 < b.y1 + icPayi;
        }

        // Köşeleri aynı yerde ve yönleri yakın olan cam üçgenleri tek panelde toplanır
        static List<Panel> PanelleriBul(List<int> ucgen, bool[] camKose, Vector3[] p, Vector3[] n)
        {
            var kok = new Dictionary<int, int>();
            int Bul(int i) { while (kok[i] != i) i = kok[i] = kok[kok[i]]; return i; }
            var yer = new Dictionary<(int, int, int, int, int, int), int>();
            var camUcgenler = new List<int>();

            for (int k = 0; k < ucgen.Count; k += 3)
            {
                if (!camKose[ucgen[k]] || !camKose[ucgen[k + 1]] || !camKose[ucgen[k + 2]]) continue;
                camUcgenler.Add(k);
                int ilk = -1;
                for (int j = 0; j < 3; j++)
                {
                    int i = ucgen[k + j];
                    if (!kok.ContainsKey(i)) kok[i] = i;
                    var anahtar = (Mathf.RoundToInt(p[i].x * 200f), Mathf.RoundToInt(p[i].y * 200f), Mathf.RoundToInt(p[i].z * 200f),
                                   Mathf.RoundToInt(n[i].x * 4f), Mathf.RoundToInt(n[i].y * 4f), Mathf.RoundToInt(n[i].z * 4f));
                    if (yer.TryGetValue(anahtar, out int es)) kok[Bul(i)] = Bul(es); else yer[anahtar] = i;
                    if (ilk < 0) ilk = i; else kok[Bul(i)] = Bul(ilk);
                }
            }

            var paneller = new Dictionary<int, Panel>();
            foreach (int k in camUcgenler)
            {
                int r = Bul(ucgen[k]);
                if (!paneller.TryGetValue(r, out Panel panel))
                {
                    Vector3 yon = n[ucgen[k]];
                    Vector3 sag = Vector3.Cross(yon, Vector3.up);
                    sag = sag.sqrMagnitude < 1e-4f ? Vector3.right : sag.normalized;
                    panel = paneller[r] = new Panel { normal = yon, sag = sag, uzaklik = Vector3.Dot(yon, p[ucgen[k]]) };
                }
                for (int j = 0; j < 3; j++)
                {
                    int i = ucgen[k + j];
                    panel.koseler.Add(i);
                    float x = Vector3.Dot(p[i], panel.sag);
                    panel.x0 = Mathf.Min(panel.x0, x); panel.x1 = Mathf.Max(panel.x1, x);
                    panel.y0 = Mathf.Min(panel.y0, p[i].y); panel.y1 = Mathf.Max(panel.y1, p[i].y);
                }
            }
            return new List<Panel>(paneller.Values);
        }
    }
}

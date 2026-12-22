using System.Collections.Generic;
using System.Linq;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Storky.Editor
{
    // Merdiven standardı (Safa, Oturum 39; MODEL_STANDARDI bölüm 10): basamaklar görünüşte kalır, çarpışmada üstlerine
    // düz bir rampa konur. Rampa modelin yüzeyinden ölçülür: iki yatay eksende ışın dizileri, art arda yükselen
    // basamakları bulur; aynı yükseklikteki komşu diziler tek merdivende toplanır. Rampa basamak burunlarından geçer.
    public static class MerdivenRampasi
    {
        // ==================== Ayarlar ====================

        public static readonly HashSet<string> merdivenliler = new HashSet<string>
        { "Basamak01", "Basamak02", "RihtimMerdiven01", "BelediyeBinasi02", "DenizFeneri01", "KalkisKulesi01", "KazikliKusEvi01", "KazikliKusEvi02", "FabrikaIc", "LifeguardTower01", "CanKulesi02" };

        const float adim = 0.03f, dilimAraligi = 0.1f;
        const float enAzBasamak = 0.05f, enCokBasamak = 0.36f;   // m, tek basamağın yüksekliği
        const float enUzunDuzluk = 0.95f;                        // bundan uzun düzlük sahanlıktır
        const float enAzGenislik = 0.45f, kalinlik = 0.12f;
        const float enDikRampa = 46f;                            // derece; dik olan el merdivenidir, rampa almaz

        public struct Rapor { public string model; public int eksen, yon, basamak; public float genislik, basamakYuksekligi, egim, alt, ust; public Vector3 altNokta, ustNokta; }
        public static readonly List<Rapor> sonuclar = new List<Rapor>();

        class Dizi { public float v; public List<Vector2> burun; public float ustSonu; }   // burun: basamak ön kenarı (u, y)

        // ==================== Üretim ====================

        public static List<Mesh> Uret(Mesh gorunus, string model)
        {
            var cikti = new List<Mesh>();
            sonuclar.RemoveAll(r => r.model == model);
            Scene sahne = EditorSceneManager.NewPreviewScene();
            try
            {
                var g = new GameObject("olcu"); SceneManager.MoveGameObjectToScene(g, sahne);
                g.AddComponent<MeshCollider>().sharedMesh = gorunus;
                PhysicsScene fizik = sahne.GetPhysicsScene(); fizik.Simulate(0.001f);
                foreach (int eksen in new[] { 0, 2 })
                    foreach (int yon in new[] { 1, -1 })
                        foreach (List<Dizi> kume in Kumele(Diziler(fizik, gorunus.bounds, eksen, yon), yon))
                        {
                            Mesh m = Rampa(kume, eksen, yon, model); if (m != null) cikti.Add(m);
                        }
            }
            finally { EditorSceneManager.ClosePreviewScene(sahne); Object.DestroyImmediate(gorunus); }
            return cikti;
        }

        // ==================== Basamak arama ====================

        static List<Dizi> Diziler(PhysicsScene fizik, Bounds k, int eksen, int yon)
        {
            var L = new List<Dizi>(); int yan = 2 - eksen;
            int n = Mathf.CeilToInt(k.size[eksen] / adim);
            for (float v = k.min[yan] + 0.05f; v < k.max[yan]; v += dilimAraligi)
            {
                var kolon = new List<float>[n];
                for (int i = 0; i < n; i++)
                {
                    var o = new Vector3(); o[eksen] = U(k, eksen, yon, i); o[yan] = v; o.y = k.max.y + 1f;
                    // bir mesh tek ışında yalnız ilk yüzeyi verir: altındaki katlar için ışın yüzeyin altından yeniden atılır
                    kolon[i] = new List<float>();
                    for (int kat = 0; kat < 24 && fizik.Raycast(o, Vector3.down, out RaycastHit h, k.size.y + 2f, ~0, QueryTriggerInteraction.Ignore); kat++)
                    {
                        if (h.normal.y > 0.95f) kolon[i].Add(h.point.y);
                        o.y = h.point.y - 0.01f;
                    }
                }
                var ulasilan = new HashSet<(int, int)>();
                for (int i = 0; i < n; i++)
                    foreach (float y0 in kolon[i])
                    {
                        if (ulasilan.Contains((i, Mathf.RoundToInt(y0 * 50f)))) continue;
                        // ilk örnek: basamağın ön kenarı (öncesinde aynı yükseklik yok)
                        if (i > 0 && kolon[i - 1].Any(q => Mathf.Abs(q - y0) < 0.02f)) continue;
                        var burun = new List<Vector2> { new Vector2(U(k, eksen, yon, i), y0) }; float y = y0; int bas = i, son = i;
                        for (int j = i + 1; j < n; j++)
                        {
                            float en = float.NegativeInfinity; foreach (float q in kolon[j]) if (q > y - 0.02f && q < y + enCokBasamak && q > en) en = q;
                            // açık basamaklı merdivende iki basamak arasında küçük boşluk olabilir
                            if (float.IsNegativeInfinity(en)) { if ((j - son) * adim > 0.15f) break; continue; }
                            if (en - y > enAzBasamak) { burun.Add(new Vector2(U(k, eksen, yon, j), en)); bas = j; }
                            else if ((j - bas) * adim > enUzunDuzluk) break;
                            y = en; son = j; ulasilan.Add((j, Mathf.RoundToInt(en * 50f)));
                        }
                        if (burun.Count >= 4) L.Add(new Dizi { v = v, burun = burun, ustSonu = U(k, eksen, yon, son) });
                    }
            }
            // basamağın altında kalan kat ortadan başlayan ikinci bir dizi verir: aynı yerde biten uzunu varsa düşer
            return L.Where(d => !L.Any(e => e != d && Mathf.Approximately(e.v, d.v) && e.burun.Count > d.burun.Count
                && d.burun.Skip(1).All(p => e.burun.Any(q => Vector2.Distance(p, q) < 0.08f)))).ToList();
        }

        static float U(Bounds k, int eksen, int yon, int i) => yon > 0 ? k.min[eksen] + 0.01f + i * adim : k.max[eksen] - 0.01f - i * adim;

        // Yan yana, aynı yerde başlayıp biten diziler tek merdivendir
        static List<List<Dizi>> Kumele(List<Dizi> diziler, int yon)
        {
            var kumeler = new List<List<Dizi>>();
            foreach (Dizi d in diziler.OrderBy(q => q.v))
            {
                List<Dizi> uyan = kumeler.FirstOrDefault(c =>
                {
                    Dizi s = c[c.Count - 1];
                    // sütun tabanı ya da saksı bir "basamak" daha gösterebilir: ortak basamaklar aynıysa aynı merdivendir
                    int ortak = Mathf.Min(s.burun.Count, d.burun.Count);
                    return d.v - s.v > 0.01f && d.v - s.v < dilimAraligi * 3.5f && Mathf.Abs(s.burun.Count - d.burun.Count) <= 2
                        && Enumerable.Range(0, ortak).All(i => Vector2.Distance(s.burun[i], d.burun[i]) < 0.12f);
                });
                if (uyan != null) uyan.Add(d); else kumeler.Add(new List<Dizi> { d });
            }
            return kumeler.Where(c => c[c.Count - 1].v - c[0].v >= enAzGenislik).ToList();
        }

        // ==================== Rampa ====================

        static Mesh Rampa(List<Dizi> kume, int eksen, int yon, string model)
        {
            // en sık görülen basamak sayısı alınır: köşesi dönen kademeli kaidede kenar sütunları daha az basamak görür
            int sik = kume.GroupBy(q => q.burun.Count).OrderByDescending(q => q.Count()).ThenBy(q => q.Key).First().Key;
            kume = kume.Where(q => q.burun.Count >= sik).ToList();
            List<Vector2> b = kume.First(q => q.burun.Count == sik).burun; int m = b.Count - 1;
            float yuk = (b[m].y - b[0].y) / m, gen = Mathf.Abs(b[m].x - b[0].x) / m;
            float egim = Mathf.Atan2(yuk, gen) * Mathf.Rad2Deg; if (gen < 0.1f || egim > enDikRampa) return null;
            // burunların hepsini örten doğru: ilk ve son burundan geçer, taşan varsa o kadar yükselir
            float tasma = 0f; for (int i = 1; i < m; i++) tasma = Mathf.Max(tasma, b[i].y - Mathf.Lerp(b[0].y, b[m].y, Mathf.Abs(b[i].x - b[0].x) / Mathf.Abs(b[m].x - b[0].x)));
            tasma = Mathf.Min(tasma, 0.04f);
            // altta bir basamak daha iner: zeminden pürüzsüz başlar
            var alt = new Vector2(b[0].x - yon * gen, b[0].y - yuk + tasma); var ust = new Vector2(b[m].x, b[m].y + (tasma > 0.01f ? 0.005f : 0f));
            float v0 = kume[0].v - dilimAraligi * 0.5f, v1 = kume[kume.Count - 1].v + dilimAraligi * 0.5f;
            Vector3 N(Vector2 q, float v, float in_) { var p = new Vector3(); p[eksen] = q.x; p[2 - eksen] = v; p.y = q.y - in_; return p; }
            var nok = new List<Vector3>(); foreach (float v in new[] { v0, v1 }) foreach (float h in new[] { 0f, kalinlik }) { nok.Add(N(alt, v, h)); nok.Add(N(ust, v, h)); }
            // son basamağın düzlüğü de katı olur: üst kat ya da kapı önüyle arada boşluk kalmaz
            float duz = Mathf.Min(kume.Min(q => Mathf.Abs(q.ustSonu - b[m].x)), 1.2f);
            if (duz > 0.05f) foreach (float v in new[] { v0, v1 }) foreach (float h in new[] { 0f, kalinlik }) nok.Add(N(new Vector2(b[m].x + yon * duz, ust.y), v, h));
            sonuclar.Add(new Rapor { model = model, eksen = eksen, yon = yon, basamak = b.Count, genislik = v1 - v0, basamakYuksekligi = yuk, egim = egim, alt = alt.y, ust = ust.y, altNokta = N(alt, (v0 + v1) / 2f, 0f), ustNokta = N(ust, (v0 + v1) / 2f, 0f) });
            return CarpismaUretici.Kabuk(nok);
        }
    }
}

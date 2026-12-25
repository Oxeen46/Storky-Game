using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Storky.Editor
{
    // Yürüyen kişinin turunu düzenleme sırasında arar (CanliDizici çağırır): 0,5 m ızgarada en kısa yol; taş zemini çimene,
    // duvardan uzak yeri duvar dibine yeğler. Sonra yolu düzler, köşeleri yuvarlar, yüksekliği zeminden okur.
    // Tur satırı: [x, z] geçiş, [x, z, sn] durak, [x, z, -sn] kapı.
    public static class CanliYolu
    {
        // Ayarlar
        const float adim = 0.5f, govde = 0.27f, enCokBasamak = 0.34f, enCokEgim = 0.75f;
        const float cimBedeli = 2.6f, duvarBedeli = 0.7f, engelYaricapi = 0.75f, suSiniri = 0.35f;
        const int enCokHucre = 60000;

        class Hucre { public bool acik; public float y, bedel; }

        static readonly Dictionary<(int, int), Hucre> hucreler = new Dictionary<(int, int), Hucre>();
        static readonly Dictionary<string, MeshCollider> gorunen = new Dictionary<string, MeshCollider>();
        static readonly RaycastHit[] vurus = new RaycastHit[24];
        static readonly Collider[] degen = new Collider[24];
        static List<Vector3> kisiler;
        static GameObject gecici;
        static MeshRenderer[] araziler;
        static Texture2D palet;

        // Oturum: geçici zemin çarpışmaları iş bitince silinir
        public static void Basla(List<Vector3> duranlar)
        {
            kisiler = duranlar;
            hucreler.Clear();
            gorunen.Clear();
            gecici = new GameObject("GeciciZemin");
            araziler = GameObject.Find("Arazi").GetComponentsInChildren<MeshRenderer>(true).Where(r => r.name.StartsWith("Arazi_") && !r.name.EndsWith("_Carpisma")).ToArray();
            palet = new Texture2D(2, 2);
            palet.LoadImage(File.ReadAllBytes(Path.Combine(Application.dataPath, "_Game/Textures/Palet_Dunya.png")));
        }

        public static void Bitir()
        {
            Object.DestroyImmediate(gecici);
            Object.DestroyImmediate(palet);
            hucreler.Clear();
            gorunen.Clear();
        }

        // Kapalı tur; art arda iki kapının arası yürünmez
        public static Yuruyen.Nokta[] Tur(JArray satirlar, string ad, StringBuilder rapor)
        {
            var cikti = new List<Yuruyen.Nokta>();
            float toplam = 0f, cim = 0f;
            int n = satirlar.Count;
            for (int i = 0; i < n; i++)
            {
                Vector2 a = CanliDizici.V2(satirlar[i]), b = CanliDizici.V2(satirlar[(i + 1) % n]);
                float da = Dur(satirlar[i]), db = Dur(satirlar[(i + 1) % n]);
                float ya = YerY(a);
                cikti.Add(new Yuruyen.Nokta { yer = new Vector3(a.x, ya, a.y), dur = da });
                if (da < 0f && db < 0f) continue;
                var yol = Ara(a, b, ya, out string neden);
                if (yol == null)
                {
                    rapor.AppendLine($"YOL YOK: {ad} ({a.x},{a.y}) -> ({b.x},{b.y}) {neden}");
                    return null;
                }
                yol = Yuvarla(Duzle(yol));
                var ince = Seyrelt(Yukselt(yol));
                for (int k = 1; k < ince.Count; k++)
                {
                    float m = Vector3.Distance(ince[k - 1], ince[k]);
                    toplam += m;
                    if (Bak(ince[k].x, ince[k].z, ince[k].y).bedel >= cimBedeli) cim += m;
                    if (k < ince.Count - 1) cikti.Add(new Yuruyen.Nokta { yer = ince[k] });
                }
            }
            rapor.AppendLine($"{ad} yurur: {toplam:F0} m, {cikti.Count} nokta, cimde {cim:F0} m");
            return cikti.ToArray();
        }

        // Sokak ağı (SokakAgiUretici): iki nokta arası yürünür yol, yarım metrede bir nokta; yoksa null
        internal static List<Vector3> Yol(Vector3 a, Vector3 b)
        {
            var yol = Ara(new Vector2(a.x, a.z), new Vector2(b.x, b.z), a.y, out _, b.y);
            return yol == null ? null : Yukselt(Yuvarla(Duzle(yol)));
        }

        // Noktada durulabilir mi ve zemini (bedel: taş 1, çimen daha çok, duvar dibi ek)
        internal static bool Acik(Vector3 p, out float y, out float bedel)
        {
            var h = Bak(p.x, p.z, p.y);
            y = h.y;
            bedel = h.bedel;
            return h.acik;
        }

        internal static bool Taslik(float bedel) => bedel < cimBedeli;
        internal static bool GovdeSigar(Vector3 p) => !Dolu(p, govde);
        internal static List<Vector3> Incelt(List<Vector3> yol) => yol.Count < 3 ? yol : Seyrelt(yol);
        internal static bool ZeminY(Vector3 p, out float y) => Zemin(p.x, p.z, p.y + 1f, 2.4f, out y, out _);

        static float Dur(JToken t) => ((JArray)t).Count > 2 ? (float)t[2] : 0f;

        // Izgara
        static (int, int) Anahtar(float x, float z) => (Mathf.RoundToInt(x / adim), Mathf.RoundToInt(z / adim));

        internal static float YerY(Vector2 p)
        {
            // Kapı ve durak: gökten inen ışında çatı çıkabilir; araziden 1,5 m yukarıdan bakılır
            float arazi = -100f;
            int n = Physics.RaycastNonAlloc(new Vector3(p.x, 400f, p.y), Vector3.down, vurus, 800f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
                if (Arazi(vurus[i].collider) && vurus[i].point.y > arazi) arazi = vurus[i].point.y;
            return Zemin(p.x, p.y, arazi + 1.1f, 2f, out float y, out _) ? y : arazi;
        }

        static bool Arazi(Collider c) => c.name.StartsWith("Arazi_") || c.name.StartsWith("Yol_");

        static bool Zemin(float x, float z, float ustten, float boy, out float y, out Collider c)
        {
            y = 0f;
            c = null;
            int n = Physics.RaycastNonAlloc(new Vector3(x, ustten, z), Vector3.down, vurus, boy, ~0, QueryTriggerInteraction.Ignore);
            float en = float.MaxValue;
            for (int i = 0; i < n; i++)
                if (vurus[i].distance < en && !Leylek(vurus[i].collider)) { en = vurus[i].distance; y = vurus[i].point.y; c = vurus[i].collider; }
            return c != null;
        }

        static bool Leylek(Collider c) => c.GetComponentInParent<LeylekHareket>() != null;

        static Hucre Bak(float x, float z, float yakinY)
        {
            var a = Anahtar(x, z);
            if (hucreler.TryGetValue(a, out var h)) return h;
            h = new Hucre();
            hucreler[a] = h;
            x = a.Item1 * adim;
            z = a.Item2 * adim;
            if (!Zemin(x, z, yakinY + 1.1f, 2.4f, out h.y, out var zemin) || h.y < suSiniri) return h;
            Vector3 p = new Vector3(x, h.y, z);
            foreach (var k in kisiler)
                if (Mathf.Abs(k.y - h.y) < 1.5f && (new Vector2(k.x - x, k.z - z)).sqrMagnitude < engelYaricapi * engelYaricapi) return h;
            if (Dolu(p, govde)) return h;
            h.acik = true;
            h.bedel = Cim(p, zemin) ? cimBedeli : 1f;
            if (Dolu(p, 0.75f)) h.bedel += duvarBedeli;
            return h;
        }

        static bool Dolu(Vector3 p, float r)
        {
            int n = Physics.OverlapCapsuleNonAlloc(p + Vector3.up * (enCokBasamak + 0.04f + r), p + Vector3.up * 1.5f, r, degen, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) if (!Arazi(degen[i]) && !Leylek(degen[i])) return true;
            return false;
        }

        // Zemin çimen mi: arazinin görünen parçasının palet rengine bakılır
        static bool Cim(Vector3 p, Collider zemin)
        {
            if (!zemin.name.StartsWith("Arazi_")) return false;
            string ad = zemin.name.Replace("_Carpisma", "");
            if (!gorunen.TryGetValue(ad, out var mc))
            {
                var r = araziler.FirstOrDefault(a => a.name == ad);
                if (r != null)
                {
                    var g = new GameObject(ad);
                    g.transform.SetParent(gecici.transform, false);
                    g.transform.SetPositionAndRotation(r.transform.position, r.transform.rotation);
                    g.transform.localScale = r.transform.lossyScale;
                    g.layer = 31;
                    mc = g.AddComponent<MeshCollider>();
                    mc.sharedMesh = r.GetComponent<MeshFilter>().sharedMesh;
                    Physics.SyncTransforms();
                }
                gorunen[ad] = mc;
            }
            if (mc == null || !mc.Raycast(new Ray(p + Vector3.up * 3f, Vector3.down), out var h, 6f)) return true;
            Color c = palet.GetPixelBilinear(h.textureCoord.x, h.textureCoord.y);
            return c.g > c.r * 1.06f && c.g > c.b * 1.1f;
        }

        // En kısa yol (A*)
        static List<Vector3> Ara(Vector2 a, Vector2 b, float ya, out string neden, float yb = float.NaN)
        {
            neden = null;
            if (float.IsNaN(yb)) yb = YerY(b);
            // Bina çarpışması içi boş kabuktur: kapının iki yanındaki hücreler de denenir, içeride kalanın yolu çıkmaz
            var baslar = AcikYakin(a, ya);
            var sonlar = AcikYakin(b, yb);
            if (baslar.Count == 0 || sonlar.Count == 0) { neden = baslar.Count == 0 ? "basi kapali" : "sonu kapali"; return null; }

            var varis = (int.MaxValue, 0);
            var acik = new SortedSet<(float f, int x, int z)>();
            var g = new Dictionary<(int, int), float>();
            var gelen = new Dictionary<(int, int), (int, int)>();
            var bitti = new HashSet<(int, int)>();
            float H((int x, int z) k) => new Vector2(k.x * adim - b.x, k.z * adim - b.y).magnitude;
            foreach (var k in baslar)
            {
                g[k.Key] = k.Value;
                acik.Add((k.Value + H(k.Key), k.Key.Item1, k.Key.Item2));
            }
            while (acik.Count > 0 && bitti.Count < enCokHucre)
            {
                var en = acik.Min;
                acik.Remove(en);
                var k = (en.x, en.z);
                if (!bitti.Add(k)) continue;
                if (k == varis)
                {
                    var yol = new List<Vector3> { new Vector3(b.x, yb, b.y) };
                    var i = gelen[k];
                    while (true)
                    {
                        yol.Add(new Vector3(i.Item1 * adim, hucreler[i].y, i.Item2 * adim));
                        if (!gelen.TryGetValue(i, out i)) break;
                    }
                    yol.Add(new Vector3(a.x, ya, a.y));
                    yol.Reverse();
                    return yol;
                }
                if (sonlar.TryGetValue(k, out float kalan))
                {
                    float t = g[k] + kalan;
                    if (!g.TryGetValue(varis, out float eskiVaris) || t < eskiVaris)
                    {
                        g[varis] = t;
                        gelen[varis] = k;
                        acik.Add((t, varis.Item1, varis.Item2));
                    }
                }
                var bu = hucreler[k];
                for (int dx = -1; dx <= 1; dx++)
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        if (dx == 0 && dz == 0) continue;
                        var q = (k.Item1 + dx, k.Item2 + dz);
                        if (bitti.Contains(q)) continue;
                        var h = Bak(q.Item1 * adim, q.Item2 * adim, bu.y);
                        float m = (dx != 0 && dz != 0 ? 1.4142f : 1f) * adim;
                        if (!h.acik || Mathf.Abs(h.y - bu.y) > Mathf.Max(enCokBasamak, enCokEgim * m)) continue;
                        float yeni = g[k] + m * (h.bedel + bu.bedel) * 0.5f;
                        if (g.TryGetValue(q, out float eski) && eski <= yeni) continue;
                        g[q] = yeni;
                        gelen[q] = k;
                        acik.Add((yeni + H(q), q.Item1, q.Item2));
                    }
            }
            neden = $"bulunamadi ({bitti.Count} hucre)";
            return null;
        }

        // Noktanın 2 m yakınındaki açık hücreler ve oraya varma bedeli
        static Dictionary<(int, int), float> AcikYakin(Vector2 p, float y)
        {
            var o = Anahtar(p.x, p.y);
            var c = new Dictionary<(int, int), float>();
            for (int dx = -4; dx <= 4; dx++)
                for (int dz = -4; dz <= 4; dz++)
                {
                    var q = (o.Item1 + dx, o.Item2 + dz);
                    float d = new Vector2(q.Item1 * adim - p.x, q.Item2 * adim - p.y).magnitude;
                    if (d <= 2f && Bak(q.Item1 * adim, q.Item2 * adim, y).acik) c[q] = d * 4f;
                }
            return c;
        }

        // Düzleme: aradaki hücrelere uğramadan gidilebiliyorsa ve daha kötü zemine girmiyorsa kestirmeden gider
        static List<Vector3> Duzle(List<Vector3> yol)
        {
            var c = new List<Vector3> { yol[0] };
            int i = 0;
            while (i < yol.Count - 1)
            {
                int j = Mathf.Min(yol.Count - 1, i + 60);
                for (; j > i + 1; j--) if (Gecer(yol, i, j)) break;
                c.Add(yol[j]);
                i = j;
            }
            return c;
        }

        static bool Gecer(List<Vector3> yol, int i, int j)
        {
            float tavan = 0f;
            for (int k = i; k <= j; k++) tavan = Mathf.Max(tavan, Bak(yol[k].x, yol[k].z, yol[k].y).bedel);
            float m = Vector2.Distance(new Vector2(yol[i].x, yol[i].z), new Vector2(yol[j].x, yol[j].z));
            float y = yol[i].y;
            int n = Mathf.CeilToInt(m / 0.2f);
            for (int k = 1; k < n; k++)
            {
                Vector3 p = Vector3.Lerp(yol[i], yol[j], k / (float)n);
                var h = Bak(p.x, p.z, y);
                if (!h.acik || h.bedel > tavan + 0.01f || Mathf.Abs(h.y - y) > enCokBasamak) return false;
                y = h.y;
            }
            return true;
        }

        // Köşeleri yumuşatır (köşeden en çok 1 m önce döner)
        static List<Vector3> Yuvarla(List<Vector3> yol)
        {
            var c = new List<Vector3> { yol[0] };
            for (int i = 1; i < yol.Count - 1; i++)
            {
                Vector3 a = yol[i - 1], b = yol[i], d = yol[i + 1];
                float r = Mathf.Min(1f, Vector3.Distance(a, b) * 0.45f, Vector3.Distance(b, d) * 0.45f);
                Vector3 g = b + (a - b).normalized * r, k = b + (d - b).normalized * r;
                for (int t = 0; t <= 4; t++)
                {
                    float u = t / 4f;
                    c.Add(Vector3.Lerp(Vector3.Lerp(g, b, u), Vector3.Lerp(b, k, u), u));
                }
            }
            c.Add(yol[yol.Count - 1]);
            return c;
        }

        // Yarım metrede bir zemine oturtur
        static List<Vector3> Yukselt(List<Vector3> yol)
        {
            var c = new List<Vector3>();
            float y = yol[0].y;
            for (int i = 0; i < yol.Count; i++)
            {
                int n = i == 0 ? 1 : Mathf.Max(1, Mathf.CeilToInt(Vector3.Distance(yol[i - 1], yol[i]) / 0.5f));
                for (int k = 1; k <= n; k++)
                {
                    Vector3 p = i == 0 ? yol[0] : Vector3.Lerp(yol[i - 1], yol[i], k / (float)n);
                    if (Zemin(p.x, p.z, y + 1f, 2.4f, out float yy, out _)) y = yy;
                    c.Add(new Vector3(p.x, y, p.z));
                }
            }
            return c;
        }

        // Düz giden noktaları atar (3 cm şaşma)
        static List<Vector3> Seyrelt(List<Vector3> yol)
        {
            var kalan = new bool[yol.Count];
            kalan[0] = kalan[yol.Count - 1] = true;
            void Bol(int a, int b)
            {
                float en = 0.03f;
                int k = -1;
                for (int i = a + 1; i < b; i++)
                {
                    Vector3 v = yol[b] - yol[a];
                    float t = v.sqrMagnitude < 1e-6f ? 0f : Mathf.Clamp01(Vector3.Dot(yol[i] - yol[a], v) / v.sqrMagnitude);
                    float d = Vector3.Distance(yol[i], yol[a] + v * t);
                    if (d > en) { en = d; k = i; }
                }
                if (k < 0) return;
                kalan[k] = true;
                Bol(a, k);
                Bol(k, b);
            }
            Bol(0, yol.Count - 1);
            return yol.Where((_, i) => kalan[i]).ToList();
        }
    }
}

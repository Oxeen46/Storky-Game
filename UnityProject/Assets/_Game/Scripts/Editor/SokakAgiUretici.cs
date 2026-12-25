using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace Storky.Editor
{
    // Sokak ağını hazırlar (Oturum 46): yolların üstüne düğüm dizer, ev kapılarını ve meydanları bağlar, aralarındaki yürünür
    // çizgileri CanliYolu ile bir kez arar ve SokakAgi.asset'e yazar. CanliDizici, duran kişiler yerleşince çağırır
    // (duran kişi engeldir). Her kenarın gidiş ve geliş şeridi ayrıdır; şerit, yer elverdiği kadar yolun sağından gider.
    public static class SokakAgiUretici
    {
        // Ayarlar
        internal const string agYolu = "Assets/_Game/Veri/SokakAgi.asset";
        static readonly string[] adaAdlari = { "Villamar", "Featherby Isle" };
        const float dugumArasi = 30f, enYakinKesik = 5f, birlesme = 3f, kapiAramasi = 60f;
        const float durakArasi = 12f, durakKomsu = 17.5f;
        const float seritPayi = 0.2f, enCokSerit = 1.2f, suSiniri = 0.35f;

        class D { public Vector3 yer; public SokakAgi.Tur tur; public int ada, mahalle = -1; public float bos; }
        class K { public int a, b; public float bedel; public List<Vector3> ileri, geri; }
        class Yol { public string ad; public Vector2[] n; public float en; public Rect kutu; public List<(float s, bool sabit)> kesik = new List<(float, bool)>(); }

        static List<D> dugumler;
        static List<K> kenarlar;
        static HashSet<(int, int)> bagli;
        static List<string> mahalleler, alanlar;
        static StringBuilder rapor;

        // CanliYolu.Basla ile Bitir arasında çağrılır
        internal static SokakAgi Kur(StringBuilder r)
        {
            rapor = r;
            dugumler = new List<D>(); kenarlar = new List<K>(); bagli = new HashSet<(int, int)>();
            mahalleler = new List<string>(); alanlar = new List<string>();
            var veri = JObject.Parse(File.ReadAllText(Path.GetFullPath(Path.Combine(Application.dataPath, "../../Kaynak/Dunya/Yerlesim_Uretilen.json"))));
            for (int i = 0; i < adaAdlari.Length; i++) Ada((JObject)veri["adalar"].First(a => (string)a["ad"] == adaAdlari[i]), i);
            Denetle();
            return Yaz();
        }

        // ==================== Bir ada ====================

        static void Ada(JObject ada, int no)
        {
            int ilk = dugumler.Count, ilkKenar = kenarlar.Count;
            var yollar = ada["yollar"].Select(y =>
            {
                var n = y["noktalar"].Select(p => new Vector2((float)p[0], (float)p[1])).ToArray();
                float x0 = n.Min(p => p.x), x1 = n.Max(p => p.x), z0 = n.Min(p => p.y), z1 = n.Max(p => p.y);
                return new Yol { ad = (string)y["ad"], n = n, en = y["genislik"] != null ? (float)y["genislik"] : 3f, kutu = Rect.MinMaxRect(x0 - 8f, z0 - 8f, x1 + 8f, z1 + 8f) };
            }).Where(y => y.n.Length > 1).ToList();
            var evler = ada["evler"].Select(e => (p: new Vector2((float)e["kapiX"], (float)e["kapiZ"]), mah: (string)e["bolge"])).ToList();

            // Kesikler: uçlar, kavşaklar, kapıların karşısı
            foreach (var y in yollar) { y.kesik.Add((0f, true)); y.kesik.Add((Boy(y), true)); }
            for (int i = 0; i < yollar.Count; i++)
                for (int j = 0; j < yollar.Count; j++)
                {
                    if (i == j || !yollar[i].kutu.Overlaps(yollar[j].kutu)) continue;
                    if (i < j) Kavsaklar(yollar[i], yollar[j]);
                    foreach (var uc in new[] { yollar[j].n[0], yollar[j].n[yollar[j].n.Length - 1] })
                        if (Izdusum(yollar[i], uc, out float s) < yollar[i].en * 0.5f + 3f) yollar[i].kesik.Add((s, true));
                }
            foreach (var e in evler)
            {
                Yol en = null; float enS = 0f, enD = kapiAramasi;
                foreach (var y in yollar) { float d = Izdusum(y, e.p, out float s); if (d < enD) { enD = d; en = y; enS = s; } }
                if (en != null) en.kesik.Add((enS, false));
            }

            // Yol düğümleri ve aralarındaki kenarlar
            foreach (var y in yollar)
            {
                int once = -1;
                float onceS = 0f;
                foreach (float s in Kesikler(y))
                {
                    int d = DugumKoy(Nokta(y, s), no);
                    if (d < 0) continue;
                    if (once >= 0 && once != d && !Bagla(once, d, 2.5f)) rapor.AppendLine($"   AG: {y.ad} {onceS:F0}-{s:F0} m arasi gecilmiyor");
                    once = d;
                    onceS = s;
                }
            }
            int yolSay = dugumler.Count - ilk;

            // Meydan ve rıhtım: ızgarada duraklar; park: içinden geçen yolun düğümleri durak olur
            foreach (var alan in ada["alanlar"])
            {
                string tur = (string)alan["tur"];
                if (tur != "meydan" && tur != "rihtim" && tur != "park") continue;
                var cokgen = alan["noktalar"].Select(p => new Vector2((float)p[0], (float)p[1])).ToArray();
                int alanNo = alanlar.Count, sayi = 0;
                if (tur == "park")
                {
                    for (int i = ilk; i < ilk + yolSay; i++)
                        if (dugumler[i].tur == SokakAgi.Tur.Yol && Icinde(new Vector2(dugumler[i].yer.x, dugumler[i].yer.z), cokgen)) { dugumler[i].tur = SokakAgi.Tur.Durak; dugumler[i].mahalle = alanNo; sayi++; }
                }
                else
                {
                    int bas = dugumler.Count;
                    float x0 = cokgen.Min(p => p.x), x1 = cokgen.Max(p => p.x), z0 = cokgen.Min(p => p.y), z1 = cokgen.Max(p => p.y);
                    for (float x = x0 + durakArasi * 0.5f; x < x1; x += durakArasi)
                        for (float z = z0 + durakArasi * 0.5f; z < z1; z += durakArasi)
                        {
                            var p = new Vector2(x, z);
                            if (!Icinde(p, cokgen) || !Yapistir(p, out Vector3 yer, true)) continue;
                            if (Enumerable.Range(bas, dugumler.Count - bas).Any(i => Uzak(dugumler[i].yer, yer) < 6f)) continue;
                            dugumler.Add(new D { yer = yer, tur = SokakAgi.Tur.Durak, ada = no, mahalle = alanNo, bos = Bosluk(yer) });
                            sayi++;
                        }
                    for (int i = bas; i < dugumler.Count; i++)
                    {
                        for (int j = i + 1; j < dugumler.Count; j++) if (Uzak(dugumler[i].yer, dugumler[j].yer) < durakKomsu) Bagla(i, j, 1.4f);
                        foreach (int j in Enumerable.Range(ilk, yolSay).Where(q => Uzak(dugumler[q].yer, dugumler[i].yer) < durakKomsu).OrderBy(q => Uzak(dugumler[q].yer, dugumler[i].yer)).Take(2).ToList()) Bagla(i, j, 1.5f);
                    }
                }
                if (sayi >= 2) alanlar.Add((string)alan["ad"]);
                else for (int i = ilk; i < dugumler.Count; i++) if (dugumler[i].tur == SokakAgi.Tur.Durak && dugumler[i].mahalle == alanNo) { dugumler[i].tur = SokakAgi.Tur.Yol; dugumler[i].mahalle = -1; }
            }

            // Kapılar: en yakın yol düğümüne
            int kapisiz = 0, yolDugumu = dugumler.Count;
            foreach (var e in evler)
            {
                if (!mahalleler.Contains(e.mah)) mahalleler.Add(e.mah);
                var yer = new Vector3(e.p.x, CanliYolu.YerY(e.p), e.p.y);
                int d = dugumler.Count;
                dugumler.Add(new D { yer = yer, tur = SokakAgi.Tur.Kapi, ada = no, mahalle = mahalleler.IndexOf(e.mah) });
                if (!Enumerable.Range(ilk, yolDugumu - ilk).OrderBy(i => Uzak(dugumler[i].yer, yer)).Take(5).ToList().Any(i => Bagla(i, d, 4f))) kapisiz++;
            }
            for (int i = ilk; i < yolDugumu; i++)
                if (dugumler[i].tur == SokakAgi.Tur.Yol)
                    dugumler[i].mahalle = dugumler.Skip(yolDugumu).OrderBy(q => Uzak(q.yer, dugumler[i].yer)).First().mahalle;

            // Kopuk parçalar ana parçaya bağlanır
            for (int tur = 0; tur < 40; tur++)
            {
                var par = Parcalar(ilk);
                int ana = par.GroupBy(q => q).OrderByDescending(q => q.Count()).First().Key;
                bool oldu = false;
                foreach (var g in Enumerable.Range(0, par.Length).Where(i => par[i] != ana && dugumler[ilk + i].tur != SokakAgi.Tur.Kapi).GroupBy(i => par[i]))
                {
                    var ciftler = g.SelectMany(i => Enumerable.Range(0, par.Length).Where(j => par[j] == ana && dugumler[ilk + j].tur != SokakAgi.Tur.Kapi && Uzak(dugumler[ilk + i].yer, dugumler[ilk + j].yer) < 45f).Select(j => (i, j)))
                        .OrderBy(c => Uzak(dugumler[ilk + c.i].yer, dugumler[ilk + c.j].yer)).Take(4).ToList();
                    if (ciftler.Any(c => Bagla(ilk + c.i, ilk + c.j, 3f))) { oldu = true; break; }
                }
                if (!oldu) break;
            }

            // Ana parçada olmayan atılır
            var son = Parcalar(ilk);
            int enBuyuk = son.GroupBy(q => q).OrderByDescending(q => q.Count()).First().Key;
            var yeni = new int[dugumler.Count];
            var kalan = new List<D>();
            for (int i = 0; i < dugumler.Count; i++)
            {
                bool tut = i < ilk || son[i - ilk] == enBuyuk;
                yeni[i] = tut ? kalan.Count : -1;
                if (tut) kalan.Add(dugumler[i]);
            }
            int atilan = dugumler.Count - kalan.Count;
            kenarlar = kenarlar.Where(k => yeni[k.a] >= 0 && yeni[k.b] >= 0).ToList();
            foreach (var k in kenarlar) { k.a = yeni[k.a]; k.b = yeni[k.b]; }
            dugumler = kalan;
            bagli = new HashSet<(int, int)>(kenarlar.Select(k => (Mathf.Min(k.a, k.b), Mathf.Max(k.a, k.b))));
            int kapi = dugumler.Skip(ilk).Count(d => d.tur == SokakAgi.Tur.Kapi);
            rapor.AppendLine($"AG {adaAdlari[no]}: {dugumler.Count - ilk} dugum ({kapi}/{evler.Count} kapi, {dugumler.Skip(ilk).Count(d => d.tur == SokakAgi.Tur.Durak)} durak), {kenarlar.Count - ilkKenar} kenar, kopuk atilan {atilan}, yolsuz kapi {kapisiz}");
        }

        // ==================== Yol geometrisi ====================

        static float Uzak(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;
        static float Boy(Yol y) { float t = 0f; for (int i = 1; i < y.n.Length; i++) t += Vector2.Distance(y.n[i - 1], y.n[i]); return t; }

        static Vector2 Nokta(Yol y, float s)
        {
            for (int i = 1; i < y.n.Length; i++)
            {
                float m = Vector2.Distance(y.n[i - 1], y.n[i]);
                if (s <= m || i == y.n.Length - 1) return Vector2.Lerp(y.n[i - 1], y.n[i], m < 1e-4f ? 0f : s / m);
                s -= m;
            }
            return y.n[0];
        }

        static float Izdusum(Yol y, Vector2 p, out float s)
        {
            float en = float.MaxValue, t = 0f;
            s = 0f;
            for (int i = 1; i < y.n.Length; i++)
            {
                Vector2 a = y.n[i - 1], v = y.n[i] - a;
                float m = v.magnitude;
                float u = m < 1e-4f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, v) / (m * m)), d = Vector2.Distance(p, a + v * u);
                if (d < en) { en = d; s = t + u * m; }
                t += m;
            }
            return en;
        }

        static void Kavsaklar(Yol a, Yol b)
        {
            float sa = 0f;
            for (int i = 1; i < a.n.Length; i++)
            {
                Vector2 p = a.n[i - 1], r = a.n[i] - p;
                float sb = 0f;
                for (int j = 1; j < b.n.Length; j++)
                {
                    Vector2 q = b.n[j - 1], v = b.n[j] - q, f = q - p;
                    float payda = r.x * v.y - r.y * v.x;
                    if (Mathf.Abs(payda) > 1e-6f)
                    {
                        float t = (f.x * v.y - f.y * v.x) / payda, u = (f.x * r.y - f.y * r.x) / payda;
                        if (t >= 0f && t <= 1f && u >= 0f && u <= 1f) { a.kesik.Add((sa + t * r.magnitude, true)); b.kesik.Add((sb + u * v.magnitude, true)); }
                    }
                    sb += v.magnitude;
                }
                sa += r.magnitude;
            }
        }

        // Sıralı kesikler: çok yakınlar birleşir (kavşak ve uç kalır), uzun aralıklar doldurulur
        static List<float> Kesikler(Yol y)
        {
            var c = new List<(float s, bool sabit)>();
            foreach (var k in y.kesik.OrderBy(k => k.s))
            {
                if (c.Count == 0 || k.s - c[c.Count - 1].s > (k.sabit && c[c.Count - 1].sabit ? birlesme : enYakinKesik)) c.Add(k);
                else if (k.sabit && !c[c.Count - 1].sabit) c[c.Count - 1] = k;
            }
            var son = new List<float>();
            for (int i = 0; i < c.Count; i++)
            {
                if (i > 0)
                {
                    float ara = c[i].s - c[i - 1].s;
                    int n = Mathf.CeilToInt(ara / dugumArasi);
                    for (int k = 1; k < n; k++) son.Add(c[i - 1].s + ara * k / n);
                }
                son.Add(c[i].s);
            }
            return son;
        }

        static bool Icinde(Vector2 p, Vector2[] c)
        {
            bool ic = false;
            for (int a = 0, b = c.Length - 1; a < c.Length; b = a++)
                if (c[a].y > p.y != c[b].y > p.y && p.x < (c[b].x - c[a].x) * (p.y - c[a].y) / (c[b].y - c[a].y) + c[a].x) ic = !ic;
            return ic;
        }

        // ==================== Düğüm ve kenar ====================

        // Noktanın 3 m çevresindeki en uygun açık yer
        static bool Yapistir(Vector2 p, out Vector3 yer, bool tas = false)
        {
            float y0 = CanliYolu.YerY(p), en = float.MaxValue;
            yer = default;
            for (float dx = -3f; dx <= 3f; dx += 0.5f)
                for (float dz = -3f; dz <= 3f; dz += 0.5f)
                {
                    float d = Mathf.Sqrt(dx * dx + dz * dz);
                    if (d > 3f) continue;
                    var q = new Vector3(Mathf.Round((p.x + dx) * 2f) * 0.5f, y0, Mathf.Round((p.y + dz) * 2f) * 0.5f);
                    if (!CanliYolu.Acik(q, out float y, out float bedel) || Mathf.Abs(y - y0) > 1.2f || (tas && !CanliYolu.Taslik(bedel))) continue;
                    float puan = d * 0.5f + bedel;
                    if (puan < en) { en = puan; yer = new Vector3(q.x, y, q.z); }
                }
            return en < float.MaxValue;
        }

        static int DugumKoy(Vector2 p, int ada)
        {
            if (!Yapistir(p, out Vector3 yer)) return -1;
            for (int i = 0; i < dugumler.Count; i++)
                if (dugumler[i].ada == ada && Uzak(dugumler[i].yer, yer) < birlesme && Mathf.Abs(dugumler[i].yer.y - yer.y) < 1f) return i;
            dugumler.Add(new D { yer = yer, tur = SokakAgi.Tur.Yol, ada = ada, bos = Bosluk(yer) });
            return dugumler.Count - 1;
        }

        // Çevresi bu kadar boş (m): kavşakta şeritler bu kadar açılabilir
        static float Bosluk(Vector3 p)
        {
            CanliYolu.Acik(p, out _, out float bedel);
            bool tas = CanliYolu.Taslik(bedel);
            float bos = 0f;
            for (float r = 0.4f; r <= enCokSerit + 0.01f; r += 0.4f)
            {
                for (int i = 0; i < 12; i++)
                {
                    Vector3 q = p + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * (r + seritPayi);
                    if (!CanliYolu.Acik(q, out float y, out float b) || Mathf.Abs(y - p.y) > 0.4f || (tas && !CanliYolu.Taslik(b))) return bos;
                }
                bos = r;
            }
            return bos;
        }

        static bool Bagla(int a, int b, float enCokOran)
        {
            var cift = (Mathf.Min(a, b), Mathf.Max(a, b));
            if (a == b || bagli.Contains(cift)) return true;
            var yol = CanliYolu.Yol(dugumler[a].yer, dugumler[b].yer);
            if (yol == null || yol.Count < 2) return false;
            float boy = 0f, bedel = 0f;
            for (int i = 1; i < yol.Count; i++)
            {
                float m = Vector3.Distance(yol[i - 1], yol[i]);
                boy += m;
                bedel += m * (CanliYolu.Acik(yol[i], out _, out float b2) && CanliYolu.Taslik(b2) ? 1f : 1.6f);
            }
            if (boy > Uzak(dugumler[a].yer, dugumler[b].yer) * enCokOran + 6f) return false;
            bagli.Add(cift);
            var ters = Enumerable.Reverse(yol).ToList();
            kenarlar.Add(new K { a = a, b = b, bedel = Mathf.Max(bedel, boy), ileri = Serit(yol, dugumler[a].bos, dugumler[b].bos), geri = Serit(ters, dugumler[b].bos, dugumler[a].bos) });
            return true;
        }

        // Yolun sağındaki şerit: yanındaki boşluk kadar açılır, uçlarda kavşağın boşluğuna uyar
        static List<Vector3> Serit(List<Vector3> yol, float basBos, float sonBos)
        {
            int n = yol.Count;
            var bosluk = new float[n];
            var sag = new Vector3[n];
            var uzunluk = new float[n];
            for (int i = 0; i < n; i++)
            {
                if (i > 0) uzunluk[i] = uzunluk[i - 1] + Vector3.Distance(yol[i - 1], yol[i]);
                Vector3 t = yol[Mathf.Min(n - 1, i + 1)] - yol[Mathf.Max(0, i - 1)];
                t.y = 0f;
                sag[i] = Vector3.Cross(Vector3.up, t.normalized);
                CanliYolu.Acik(yol[i], out _, out float bedel);
                bool tas = CanliYolu.Taslik(bedel);
                for (float r = 0.35f; r <= enCokSerit + seritPayi + 0.01f; r += 0.35f)
                {
                    if (!CanliYolu.Acik(yol[i] + sag[i] * r, out float y, out float b) || Mathf.Abs(y - yol[i].y) > 0.35f || (tas && !CanliYolu.Taslik(b))) break;
                    bosluk[i] = Mathf.Max(0f, r - seritPayi);
                }
            }
            const int pencere = 4;
            var enAz = new float[n];
            for (int i = 0; i < n; i++) { enAz[i] = float.MaxValue; for (int j = Mathf.Max(0, i - pencere); j <= Mathf.Min(n - 1, i + pencere); j++) enAz[i] = Mathf.Min(enAz[i], bosluk[j]); }
            var serit = new List<Vector3>();
            for (int i = 0; i < n; i++)
            {
                float t = 0f; int k = 0;
                for (int j = Mathf.Max(0, i - pencere); j <= Mathf.Min(n - 1, i + pencere); j++) { t += enAz[j]; k++; }
                float yana = Mathf.Min(t / k, basBos + uzunluk[i] * 0.35f, sonBos + (uzunluk[n - 1] - uzunluk[i]) * 0.35f);
                Vector3 p = yol[i] + sag[i] * yana;
                if (yana > 0.02f && CanliYolu.ZeminY(new Vector3(p.x, yol[i].y, p.z), out float y) && Mathf.Abs(y - yol[i].y) < 0.4f)
                {
                    p.y = y;
                    if (!CanliYolu.GovdeSigar(p)) p = yol[i];
                }
                else p = yol[i];
                // Köşe dibinde gövde duvara değiyorsa biraz yana alınır
                if (i > 2 && i < n - 3 && !CanliYolu.GovdeSigar(p))
                    foreach (float k2 in new[] { -0.15f, 0.15f, -0.3f, 0.3f, -0.45f, 0.45f })
                    {
                        Vector3 q = p + sag[i] * k2;
                        if (!CanliYolu.ZeminY(q, out float qy) || Mathf.Abs(qy - p.y) > 0.25f) continue;
                        q.y = qy;
                        if (CanliYolu.GovdeSigar(q)) { p = q; break; }
                    }
                // Dar dönüşte şerit geriye katlanmasın
                if (serit.Count > 0)
                {
                    Vector3 v = p - serit[serit.Count - 1], yon = yol[Mathf.Min(n - 1, i + 1)] - yol[Mathf.Max(0, i - 1)];
                    if (v.sqrMagnitude < 0.0025f || Vector3.Dot(v, yon) <= 0f) { if (i < n - 1) continue; }
                }
                serit.Add(p);
            }
            return CanliYolu.Incelt(serit);
        }

        static int[] Parcalar(int ilk)
        {
            var ust = Enumerable.Range(0, dugumler.Count - ilk).ToArray();
            int Kok(int i) { while (ust[i] != i) i = ust[i] = ust[ust[i]]; return i; }
            foreach (var k in kenarlar) if (k.a >= ilk) ust[Kok(k.a - ilk)] = Kok(k.b - ilk);
            return ust.Select((_, i) => Kok(i)).ToArray();
        }

        // ==================== Denetim ve yazma ====================

        static void Denetle()
        {
            int nokta = 0, duvar = 0, su = 0, havada = 0;
            float boy = 0f;
            var ornek = new List<string>();
            foreach (var k in kenarlar)
                foreach (var s in new[] { k.ileri, k.geri })
                    for (int i = 1; i < s.Count; i++)
                    {
                        float m = Vector3.Distance(s[i - 1], s[i]);
                        boy += m;
                        int n = Mathf.Max(1, Mathf.CeilToInt(m / 0.5f));
                        for (int j = 0; j < n; j++)
                        {
                            Vector3 p = Vector3.Lerp(s[i - 1], s[i], (j + 0.5f) / n);
                            bool kapida = Uzak(p, dugumler[k.b].yer) < 1.6f && dugumler[k.b].tur == SokakAgi.Tur.Kapi || Uzak(p, dugumler[k.a].yer) < 1.6f && dugumler[k.a].tur == SokakAgi.Tur.Kapi;
                            nokta++;
                            if (p.y < suSiniri) su++;
                            if (!CanliYolu.ZeminY(p, out float y) || Mathf.Abs(y - p.y) > 0.25f) havada++;
                            if (!kapida && !CanliYolu.GovdeSigar(p)) { duvar++; if (ornek.Count < 8) ornek.Add($"({p.x:F1}, {p.y:F1}, {p.z:F1})"); }
                        }
                    }
            rapor.AppendLine($"AG denetimi: {boy / 1000f:F1} km serit, {nokta} nokta, duvara giren {duvar}, suda {su}, zeminden ayrik {havada} {string.Join(" ", ornek)}");
        }

        static SokakAgi Yaz()
        {
            var ag = AssetDatabase.LoadAssetAtPath<SokakAgi>(agYolu);
            if (ag == null) { ag = ScriptableObject.CreateInstance<SokakAgi>(); AssetDatabase.CreateAsset(ag, agYolu); }
            var noktalar = new List<Vector3>();
            ag.mahalleler = mahalleler.ToArray();
            ag.alanlar = alanlar.ToArray();
            ag.dugumler = dugumler.Select(d => new SokakAgi.Dugum { yer = d.yer, tur = d.tur, ada = (byte)d.ada, mahalle = (short)d.mahalle }).ToArray();
            ag.kenarlar = kenarlar.Select(k =>
            {
                var c = new SokakAgi.Kenar { a = k.a, b = k.b, bedel = k.bedel, ileriBas = noktalar.Count, ileriSay = k.ileri.Count };
                noktalar.AddRange(k.ileri);
                c.geriBas = noktalar.Count; c.geriSay = k.geri.Count;
                noktalar.AddRange(k.geri);
                return c;
            }).ToArray();
            ag.noktalar = noktalar.ToArray();
            EditorUtility.SetDirty(ag);
            AssetDatabase.SaveAssetIfDirty(ag);
            return ag;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;

namespace Storky.Editor
{
    // Çarpışma ölçümü (Oturum 36, DuzeltmePlani "A"): prefab'ın görünüşü ile çarpışması üstten ve dört yandan
    // ışınla karşılaştırılır. Sonuç metre ve yüzde olarak verilir; çarpışma vitrini şüphelileri bununla öne alır.
    public static class CarpismaOlcum
    {
        // Ayarlar
        const string prefabKlasoru = "Assets/_Game/Prefabs/Yerlesim";
        const int izgara = 24;
        static readonly Vector3 deneyYeri = new Vector3(0f, 5000f, 0f);
        static readonly string[] anaAdalar = { "Featherby Isle", "Villamar" };

        // Çarpışması bilerek olmayanlar: çiçek, ot, ekin, sığ süs (KARARLAR, MODEL_STANDARDI bölüm 10)
        static readonly string[] bitkiler =
        {
            "CicekObek", "Kamis", "Bugday", "Aycicegi", "Tarla", "Nilufer", "Lavanta", "BahceCali", "Cali0", "KuruCali", "Agav",
            "DenizKabugu", "LahanaSirasi", "KabakSirasi", "DomatesSirasi", "AsmaSirasi", "CimenObek", "Begonvil",
        };

        public class Sonuc
        {
            public string aile, model; public int adet, collider, icbukey, ucgen;
            public Vector3 boyut;
            public float ustFark, ustEnCok, ustEksik, ustFazla;    // m, m, %, %
            public float ustBatma;                                 // m: çarpışma görünüşün altında kalıyor (leylek gömülür)
            public float yanFark, yanEksik, yanFazla;              // m, %, %
            public bool carpismaVar;
            // Büyüklüğe göre tek puan: 0 iyi, büyüdükçe şüpheli
            public float Puan => !carpismaVar ? 100f : ustFark * 20f + yanFark * 10f + ustEksik * 0.5f + ustFazla * 0.5f + yanEksik * 0.25f + yanFazla * 0.25f;
        }

        // ==================== Model listesi ====================

        public static bool Bitki(string model) => bitkiler.Any(b => model.StartsWith(b, StringComparison.Ordinal));
        public static string Aile(string model) { int i = model.IndexOf('_'); return i > 0 ? model.Substring(0, i) : model; }

        // iki ana adada kullanılan modeller: aile → (en çok kullanılan model, toplam adet)
        public static List<(string aile, string model, int adet)> Aileler()
        {
            var say = new Dictionary<string, int>();
            foreach (string ada in anaAdalar)
                foreach (var grup in (JObject)YerlesimPrefabKurucu.PlanAl()["adalar"][ada])
                    foreach (JToken s in grup.Value) { string m = (string)s[0]; say[m] = say.TryGetValue(m, out int n) ? n + 1 : 1; }
            return say.Where(k => !Bitki(k.Key)).GroupBy(k => Aile(k.Key))
                .Select(g => (g.Key, g.OrderByDescending(k => k.Value).First().Key, g.Sum(k => k.Value)))
                .OrderBy(k => k.Item1, StringComparer.Ordinal).ToList();
        }

        public static GameObject PrefabAl(string model) => AssetDatabase.LoadAssetAtPath<GameObject>(prefabKlasoru + "/" + model + ".prefab");

        // ==================== Ölçüm ====================

        public static List<Sonuc> HepsiniOlc()
        {
            var sonuc = new List<Sonuc>();
            var liste = Aileler();
            try
            {
                for (int i = 0; i < liste.Count; i++)
                {
                    if (i % 10 == 0) EditorUtility.DisplayProgressBar("Çarpışma ölçülüyor", liste[i].model, i / (float)liste.Count);
                    var s = Olc(liste[i].model); if (s == null) continue;
                    s.aile = liste[i].aile; s.adet = liste[i].adet; sonuc.Add(s);
                }
            }
            finally { EditorUtility.ClearProgressBar(); }
            return sonuc.OrderByDescending(s => s.Puan).ToList();
        }

        public static Sonuc Olc(string model)
        {
            GameObject prefab = PrefabAl(model); if (prefab == null) return null;
            GameObject o = UnityEngine.Object.Instantiate(prefab, deneyYeri, Quaternion.identity);
            o.hideFlags = HideFlags.HideAndDontSave;
            try
            {
                var carp = o.GetComponentsInChildren<Collider>().Where(c => c.enabled && !c.isTrigger).ToList();
                var s = new Sonuc { model = model, collider = carp.Count, carpismaVar = carp.Count > 0 };
                foreach (var c in carp) if (c is MeshCollider mc && !mc.convex) { s.icbukey++; if (mc.sharedMesh) s.ucgen += (int)(Enumerable.Range(0, mc.sharedMesh.subMeshCount).Sum(k => (long)mc.sharedMesh.GetIndexCount(k)) / 3); }

                // görünüş: geçici MeshCollider
                var gor = new List<Collider>(); Bounds kutu = default; bool var_ = false;
                foreach (var f in o.GetComponentsInChildren<MeshFilter>())
                {
                    var r = f.GetComponent<MeshRenderer>(); if (r == null || !r.enabled || f.sharedMesh == null) continue;
                    var g = new GameObject("g"); g.transform.SetParent(f.transform, false);
                    var mc = g.AddComponent<MeshCollider>(); mc.sharedMesh = f.sharedMesh; gor.Add(mc);
                    if (!var_) { kutu = r.bounds; var_ = true; } else kutu.Encapsulate(r.bounds);
                }
                if (!var_) return null;
                s.boyut = kutu.size;
                if (!s.carpismaVar) return s;
                foreach (var c in carp) kutu.Encapsulate(c.bounds);
                Physics.SyncTransforms();

                Yonler(kutu, gor, carp, s);
                return s;
            }
            finally { UnityEngine.Object.DestroyImmediate(o); }
        }

        // Prefab kaydedilmeden önce: görünüş mesh'i ile aday çarpışma parçaları
        public static Sonuc Karsilastir(Mesh tam, List<(Mesh mesh, bool disbukey)> parcalar)
        {
            var o = new GameObject("o") { hideFlags = HideFlags.HideAndDontSave }; o.transform.position = deneyYeri;
            try
            {
                var a = o.AddComponent<MeshCollider>(); a.sharedMesh = tam; Bounds k = a.bounds;
                var g = new List<Collider> { a }; var c = new List<Collider>();
                foreach (var (mesh, disbukey) in parcalar)
                {
                    if (mesh == null) continue;
                    var m = o.AddComponent<MeshCollider>(); m.convex = disbukey; m.sharedMesh = mesh; c.Add(m); k.Encapsulate(m.bounds);
                }
                Physics.SyncTransforms();
                var s = new Sonuc { boyut = a.bounds.size, collider = c.Count, carpismaVar = c.Count > 0 }; Yonler(k, g, c, s); return s;
            }
            finally { UnityEngine.Object.DestroyImmediate(o); }
        }

        static void Yonler(Bounds k, List<Collider> gor, List<Collider> carp, Sonuc s)
        {
            Yon(k, Vector3.down, gor, carp, out s.ustFark, out s.ustEnCok, out s.ustEksik, out s.ustFazla, out s.ustBatma);
            foreach (var yon in new[] { Vector3.forward, Vector3.back, Vector3.left, Vector3.right })
            {
                Yon(k, yon, gor, carp, out float f, out _, out float e, out float z, out _);
                s.yanFark = Mathf.Max(s.yanFark, f); s.yanEksik = Mathf.Max(s.yanEksik, e); s.yanFazla = Mathf.Max(s.yanFazla, z);
            }
        }

        // Bir yönden derinlik haritası: iki yüzeyin farkı (yüzde 90'lık ve en çok), yalnız görünüşte / yalnız çarpışmada kalan alan
        static void Yon(Bounds k, Vector3 yon, List<Collider> gor, List<Collider> carp, out float fark, out float enCok, out float eksik, out float fazla, out float batma)
        {
            Vector3 u = Mathf.Abs(yon.y) > 0.5f ? Vector3.right : Vector3.up, v = Vector3.Cross(yon, u);
            float eu = Mathf.Abs(Vector3.Dot(k.extents, Mutlak(u))), ev = Mathf.Abs(Vector3.Dot(k.extents, Mutlak(v))), ed = Mathf.Abs(Vector3.Dot(k.extents, Mutlak(yon))) + 1f;
            var farklar = new List<float>(); var batan = new List<float>(); int ikisi = 0, yalnizG = 0, yalnizC = 0;
            for (int i = 0; i < izgara; i++) for (int j = 0; j < izgara; j++)
            {
                float a = ((i + 0.5f) / izgara * 2f - 1f) * eu, b = ((j + 0.5f) / izgara * 2f - 1f) * ev;
                var isin = new Ray(k.center + u * a + v * b - yon * ed, yon);
                float g = IlkVurus(gor, isin, ed * 2f), c = IlkVurus(carp, isin, ed * 2f);
                if (g < 0f && c < 0f) continue;
                if (c < 0f) yalnizG++; else if (g < 0f) yalnizC++; else { ikisi++; farklar.Add(Mathf.Abs(g - c)); batan.Add(Mathf.Max(0f, c - g)); }
            }
            farklar.Sort(); batan.Sort(); batma = batan.Count > 0 ? batan[Mathf.Min(batan.Count - 1, (int)(batan.Count * 0.9f))] : 0f;
            fark = farklar.Count > 0 ? farklar[Mathf.Min(farklar.Count - 1, (int)(farklar.Count * 0.9f))] : 0f;
            enCok = farklar.Count > 0 ? farklar[farklar.Count - 1] : 0f;
            float t = Mathf.Max(1, ikisi + yalnizG + yalnizC); eksik = 100f * yalnizG / t; fazla = 100f * yalnizC / t;
        }

        static Vector3 Mutlak(Vector3 v) => new Vector3(Mathf.Abs(v.x), Mathf.Abs(v.y), Mathf.Abs(v.z));
        static float IlkVurus(List<Collider> L, Ray r, float uz)
        {
            float en = -1f;
            foreach (var c in L) if (c.Raycast(r, out RaycastHit h, uz) && (en < 0f || h.distance < en)) en = h.distance;
            return en;
        }

        // ==================== CSV ====================

        public static string Klasor()
        {
            string k = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Others", "Storky-Others", "Carpisma");
            Directory.CreateDirectory(k); return k;
        }

        // Prefab kurulumunun sınıf listesi: model → sınıf, parça, sınırı geçti mi. Kısmî kurulum yalnız kendi satırlarını yeniler.
        const string sinifDosyasi = "Siniflar.csv";
        public static Dictionary<string, string[]> SinifOku()
        {
            string d = Path.Combine(Klasor(), sinifDosyasi);
            return File.Exists(d) ? File.ReadAllLines(d).Skip(1).Select(l => l.Split(';')).ToDictionary(l => l[0]) : new Dictionary<string, string[]>();
        }

        public static void SinifYaz(List<CarpismaUretici.Kayit> L)
        {
            var ci = CultureInfo.InvariantCulture; string F(float f) => f.ToString("0.00", ci);
            var hepsi = SinifOku();
            foreach (var k in L)
            {
                Sonuc o = k.olcum ?? new Sonuc();
                hepsi[k.model] = new[] { k.model, k.sinif.ToString(), k.parca.ToString(), k.icbukey ? "icbukey" + k.aday : "", k.gecti ? "gecti" : "KALDI", k.neden.Replace(';', ','), F(o.ustFark), F(o.ustEksik), F(o.ustFazla), F(o.yanFark), F(o.yanEksik), F(o.yanFazla) };
            }
            File.WriteAllLines(Path.Combine(Klasor(), sinifDosyasi), new[] { "model;sinif;parca;icbukey;sonuc;neden;ustFark;ustEksik;ustFazla;yanFark;yanEksik;yanFazla" }
                .Concat(hepsi.OrderBy(k => k.Key, StringComparer.Ordinal).Select(k => string.Join(";", k.Value))), new UTF8Encoding(true));
        }

        public static string CsvYaz(List<Sonuc> L, string ad)
        {
            var ci = CultureInfo.InvariantCulture; string F(float f) => f.ToString("0.00", ci);
            var sb = new StringBuilder("aile;model;adet;puan;collider;icbukey;ucgen;gen;yuk;der;ustFark;ustEnCok;ustEksik;ustFazla;yanFark;yanEksik;yanFazla\n");
            foreach (var s in L)
                sb.AppendLine(string.Join(";", s.aile, s.model, s.adet, F(s.Puan), s.collider, s.icbukey, s.ucgen, F(s.boyut.x), F(s.boyut.y), F(s.boyut.z),
                    F(s.ustFark), F(s.ustEnCok), F(s.ustEksik), F(s.ustFazla), F(s.yanFark), F(s.yanEksik), F(s.yanFazla)));
            string dosya = Path.Combine(Klasor(), ad); File.WriteAllText(dosya, sb.ToString(), new UTF8Encoding(true)); return dosya;
        }
    }
}

using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Storky.Editor
{
    // Dünya denetimi (Oturum 36, DuzeltmePlani "A"): 38 bölge sahnesini tarar, sorunlu yerleri listeler.
    // Maddeler: havada duran eşya, havada kalan bina köşesi, iç içe geçmiş nesne, yol üstündeki eşya,
    // sıkışma aralığı (0,2–1 m), çarpışmasız büyük eşya, duvara değmeyen duvar eşyası, ucu boşa çıkan yol.
    // Rapor pencerede listelenir (Git: sahne kamerası oraya gider) ve Others/Storky-Others/Denetim/ altına CSV yazılır.
    public class DunyaDenetim : EditorWindow
    {
        // Eşikler
        const float havadaEsik = 0.25f;        // tabanla zemin arası
        const float koseEsik = 0.4f;           // bina köşesi ile zemin arası
        const float icIceEsik = 0.25f;         // iç içe geçme derinliği
        const float sikismaEn = 0.2f, sikismaEnCok = 1f;
        const float sikismaBoy = 0.6f;         // bundan alçak eşya leyleği sıkıştırmaz
        const float buyukEsya = 0.71f;         // 70 cm ve altı eşya bilerek çarpışmasızdır
        const float duvarArama = 0.6f;
        const float yolPayi = 0.2f;            // yol kenarından içeri bu kadar girerse "yolda"
        const float yolUcuBos = 15f;           // yol ucunun yakınında bina yoksa

        static readonly string[] carpismasizKalir = { "CicekObek", "Kamis", "Bugday", "Aycicegi", "Tarla", "Nilufer", "Lavanta", "BahceCali", "Cali0", "KuruCali", "Agav", "DenizKabugu", "Cim", "LahanaSirasi", "KabakSirasi", "DuvarFeneri", "SulamaKabi", "EkmekSepeti", "PiknikSepeti", "SebzeSepeti", "KiyiTasi02", "CamasirIpi", "Bavul", "Battaniye" };
        static readonly string[] yoldaSerbest = { "Kopru", "Basamak", "Kaldirim", "Rihtim", "Iskele", "YuruyusYolu", "Pergola", "Kemer" };
        static readonly string[] duvarEsyasi = { "DuvarFeneri", "DuvarCesmesi" };

        // Rapor
        class Madde { public string tur, bolge, ad, not; public Vector3 yer; public Bounds kutu; }
        static List<Madde> maddeler = new List<Madde>();
        static string sonDosya, sonOzet;
        Vector2 kaydirma;
        string filtre = "";

        class Esya
        {
            public string bolge, tur, model; public Transform t; public Bounds kutu; public bool kutuVar;
            public Collider[] carp; public HashSet<Collider> carpKume;
        }

        // ==================== Pencere ====================

        [MenuItem("Storky/Dunya/Denetim")]
        static void Ac() { GetWindow<DunyaDenetim>("Dunya denetimi"); }

        void OnGUI()
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Tara", GUILayout.Width(80))) { sonOzet = Tara(); GUIUtility.ExitGUI(); }
                filtre = EditorGUILayout.TextField("Filtre", filtre);
            }
            if (!string.IsNullOrEmpty(sonOzet)) EditorGUILayout.HelpBox(sonOzet + (sonDosya != null ? "\nCSV: " + sonDosya : ""), MessageType.None);

            kaydirma = EditorGUILayout.BeginScrollView(kaydirma);
            int gosterilen = 0;
            foreach (var m in maddeler)
            {
                if (filtre.Length > 0 && !(m.tur + " " + m.bolge + " " + m.ad).ToLowerInvariant().Contains(filtre.ToLowerInvariant())) continue;
                if (++gosterilen > 500) { EditorGUILayout.LabelField("... ilk 500 gösteriliyor; filtre kullan"); break; }
                using (new EditorGUILayout.HorizontalScope())
                {
                    EditorGUILayout.LabelField(m.tur, GUILayout.Width(150));
                    EditorGUILayout.LabelField(m.bolge, GUILayout.Width(140));
                    EditorGUILayout.LabelField(m.ad + "  " + m.not);
                    if (GUILayout.Button("Git", GUILayout.Width(40))) Git(m);
                }
            }
            EditorGUILayout.EndScrollView();
        }

        static void Git(Madde m)
        {
            var sv = SceneView.lastActiveSceneView; if (sv == null) return;
            var k = m.kutu; k.Expand(6f); sv.Frame(k, false);
        }

        // ==================== Tarama ====================

        public static string Tara()
        {
            if (Application.isPlaying) return "Play modunda taranmaz.";
            maddeler.Clear(); kesitler.Clear();

            // bölge sahneleri açık olmalı
            var esyalar = new List<Esya>();
            int sahne = 0;
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (!s.isLoaded || !s.path.Contains("/Bolgeler/")) continue;
                sahne++;
                foreach (GameObject kok in s.GetRootGameObjects())
                    foreach (Transform tur in kok.transform)
                        foreach (Transform ust in tur)
                            esyalar.Add(EsyaKur(kok.name, tur.name, ust));
            }
            if (sahne == 0) return "Bölge sahneleri kapalı: önce Storky/Dunya/Butun bolgeleri ac.";

            Physics.SyncTransforms();
            var sure = System.Diagnostics.Stopwatch.StartNew();
            var sahibi = new Dictionary<Collider, Esya>();
            foreach (var e in esyalar) foreach (var c in e.carp) sahibi[c] = e;

            try
            {
                for (int i = 0; i < esyalar.Count; i++)
                {
                    if (i % 500 == 0 && EditorUtility.DisplayCancelableProgressBar("Dunya denetimi", esyalar[i].bolge, i / (float)esyalar.Count)) break;
                    var e = esyalar[i]; if (!e.kutuVar) continue;
                    Havada(e);
                    BinaKosesi(e);
                    CarpismasizBuyuk(e);
                    DuvarEsyasi(e);
                    IcIceVeSikisma(e, sahibi);
                }
                YolKontrolu(esyalar);
            }
            finally { EditorUtility.ClearProgressBar(); }

            maddeler = maddeler.OrderBy(m => m.tur).ThenBy(m => m.bolge).ToList();
            sonDosya = CsvYaz();
            var say = maddeler.GroupBy(m => m.tur).Select(g => g.Key + ": " + g.Count());
            string ozet = sahne + " sahne, " + esyalar.Count + " eşya, " + maddeler.Count + " madde (" + sure.Elapsed.TotalSeconds.ToString("0") + " sn)\n" + string.Join(" · ", say);
            Debug.Log("Dunya denetimi: " + ozet);
            return ozet;
        }

        static Esya EsyaKur(string bolge, string tur, Transform ust)
        {
            var e = new Esya { bolge = bolge, tur = tur, t = ust, model = ModelAdi(ust.name.StartsWith("Egim") && ust.childCount > 0 ? ust.GetChild(0).name : ust.name) };
            foreach (var r in ust.GetComponentsInChildren<Renderer>())
            {
                if (r is ParticleSystemRenderer) continue;
                if (!e.kutuVar) { e.kutu = r.bounds; e.kutuVar = true; } else e.kutu.Encapsulate(r.bounds);
            }
            e.carp = ust.GetComponentsInChildren<Collider>().Where(c => c.enabled && !c.isTrigger).ToArray();
            e.carpKume = new HashSet<Collider>(e.carp);
            return e;
        }

        static string ModelAdi(string ad) { int i = ad.IndexOfAny(new[] { ' ', '(' }); return i > 0 ? ad.Substring(0, i) : ad; }
        static bool Iceren(string model, string[] liste) { foreach (var l in liste) if (model.StartsWith(l) || model.Contains(l)) return true; return false; }
        // ayak ya da kazık üstünde duran, köşesinin altı bilerek boş yapılar
        static readonly string[] ayakliYapi = { "Boru", "Rihtim", "Iskele", "Kopru", "PipeBridge", "Conveyor", "YuruyusYolu", "Kazikli", "SurDuvari", "KaleKapisi", "DegirmenKanat" };

        static bool Bina(Esya e) => e.tur == "Evler" || e.tur == "Yapilar";

        static void Ekle(string tur, Esya e, string not, Vector3? yer = null)
        {
            maddeler.Add(new Madde { tur = tur, bolge = e.bolge, ad = e.model, not = not, yer = yer ?? e.kutu.center, kutu = e.kutu });
        }

        // aşağı ışın: kendisi dışında ilk katı yüzey
        static bool ZemineUzaklik(Vector3 p, Esya kendi, out float d)
        {
            d = 0f;
            var vuruslar = Physics.RaycastAll(p + Vector3.up * 0.5f, Vector3.down, 60f, ~0, QueryTriggerInteraction.Ignore);
            float en = float.MaxValue;
            foreach (var h in vuruslar) if (!kendi.carpKume.Contains(h.collider) && h.distance < en) en = h.distance;
            if (en == float.MaxValue) return false;
            d = en - 0.5f; return true;
        }

        // masa ile sandalyesi, tezgâh ile malı: birlikte duran takım sıkışma sayılmaz (EsyaKurallari.mjs ile aynı liste)
        static readonly string[][] takimlar =
        {
            new[] { "Masa01", "Sandalye0", "Tabure01", "Sezlong01", "Pergola01", "KafeMasasi", "Cardak01", "PiknikSepeti", "SallananSandalye01", "KafeMasasi01", "Semsiye01", "HasirSemsiye01" },
            new[] { "MeyveTezgahi", "BalikTezgahi", "CicekTezgahi", "PazarCardagi", "MeyveKasasi", "SebzeSepeti", "EkmekSepeti", "UnCuvali", "PeynirYigini", "BalikKasasi", "BalikKovasi", "KarpuzYigini", "KabakYigini", "ZeytinKupu", "CicekKasasi", "MeyveArabasi" },
        };
        // yan yana dizilen rıhtım, iskele ve yol parçaları: aralarına ve yanaşan tekneye olan boşluk bilerek var
        static bool Kit(string ad) => ad.StartsWith("Rihtim") || ad.StartsWith("Iskele") || ad.StartsWith("YuruyusYolu") || ad.StartsWith("Basamak");
        static bool AyniTakim(string a, string b) => takimlar.Any(t => t.Any(a.StartsWith) && t.Any(b.StartsWith));

        // ==================== Maddeler ====================

        static void Havada(Esya e)
        {
            if (Bina(e) || e.tur == "Tekneler" || e.tur == "Deniz" || e.model.StartsWith("Nilufer") || Iceren(e.model, duvarEsyasi)) return;
            var alt = new Vector3(e.kutu.center.x, e.kutu.min.y + 0.02f, e.kutu.center.z);
            if (ZemineUzaklik(alt, e, out float d) && d > havadaEsik) Ekle("Havada eşya", e, d.ToString("0.00") + " m");
        }

        static void BinaKosesi(Esya e)
        {
            if (!Bina(e) || Iceren(e.model, ayakliYapi)) return;
            var k = e.kutu; float enCok = 0f;
            foreach (var (x, z) in new[] { (k.min.x, k.min.z), (k.min.x, k.max.z), (k.max.x, k.min.z), (k.max.x, k.max.z) })
            {
                // köşeyi biraz içeri al: kutu köşesi çoğu binada boşluktur
                var p = new Vector3(Mathf.Lerp(x, k.center.x, 0.15f), k.min.y + 0.05f, Mathf.Lerp(z, k.center.z, 0.15f));
                if (ZemineUzaklik(p, e, out float d)) enCok = Mathf.Max(enCok, d);
            }
            if (enCok > koseEsik) Ekle("Havada bina köşesi", e, enCok.ToString("0.00") + " m");
        }

        static void CarpismasizBuyuk(Esya e)
        {
            if (e.carp.Length > 0 || Iceren(e.model, carpismasizKalir)) return;
            var s = e.kutu.size;
            if (Mathf.Max(s.x, s.y, s.z) > buyukEsya) Ekle("Çarpışmasız eşya", e, "boy " + Mathf.Max(s.x, s.y, s.z).ToString("0.0") + " m");
        }

        static void DuvarEsyasi(Esya e)
        {
            if (!Iceren(e.model, duvarEsyasi)) return;
            var o = e.kutu.center;
            foreach (var yon in new[] { -e.t.forward, e.t.forward, e.t.right, -e.t.right })
                foreach (var h in Physics.RaycastAll(o, yon, duvarArama + e.kutu.extents.z, ~0, QueryTriggerInteraction.Ignore))
                    if (!e.carpKume.Contains(h.collider)) return;
            Ekle("Duvara değmeyen", e, "");
        }

        // iç içe geçme ve dar aralık: çarpışması olan, boyu leyleği durduracak eşyalar arasında
        static void IcIceVeSikisma(Esya e, Dictionary<Collider, Esya> sahibi)
        {
            if (e.carp.Length == 0 || e.kutu.size.y < sikismaBoy) return;
            var ara = e.kutu; ara.Expand(new Vector3(sikismaEnCok * 2f, 0f, sikismaEnCok * 2f));
            var gorulen = new HashSet<Esya>();
            foreach (var c in Physics.OverlapBox(ara.center, ara.extents, Quaternion.identity, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!sahibi.TryGetValue(c, out Esya o) || o == e || gorulen.Contains(o)) continue;
                gorulen.Add(o);
                if (o.kutu.size.y < sikismaBoy) continue;
                if (o.GetHashCode() < e.GetHashCode()) continue;   // her çift bir kez
                if (o.model == e.model && o.tur == "Citler") continue;   // uç uca çit
                if (e.tur == "Citler" && o.tur == "Citler") continue;
                if (AyniTakim(e.model, o.model) || Kit(e.model) || Kit(o.model)) continue;

                float derin = 0f, aralik = float.MaxValue;
                foreach (var a in e.carp) foreach (var b in o.carp)
                {
                    if (Physics.ComputePenetration(a, a.transform.position, a.transform.rotation, b, b.transform.position, b.transform.rotation, out _, out float d))
                        derin = Mathf.Max(derin, d);
                    else aralik = Mathf.Min(aralik, Aralik(a, b));
                }
                if (Bina(e) && Bina(o)) derin = Mathf.Max(derin, SutunOrtusme(e, o));
                bool onemli = Bina(e) || Bina(o) || e.tur == "Agaclar" || o.tur == "Agaclar";
                bool ayakli = Iceren(e.model, ayakliYapi) || Iceren(o.model, ayakliYapi);   // rıhtım, iskele, boru parçaları bilerek birbirine girer
                if (derin > icIceEsik && onemli && !ayakli) Ekle("İç içe", e, "+ " + o.model + " (" + o.bolge + ") " + derin.ToString("0.00") + " m");
                else if (derin == 0f && aralik >= sikismaEn && aralik <= sikismaEnCok)
                    Ekle("Sıkışma aralığı", e, "+ " + o.model + " " + aralik.ToString("0.00") + " m");
            }
        }

        // iki bina: üstten ışınla ortak alan. Dışbükey olmayan iki mesh'i Unity ölçemez. Sonuç: ortak alanın kısa kenarı (m)
        static float SutunOrtusme(Esya a, Esya b)
        {
            Vector3 alt = Vector3.Max(a.kutu.min, b.kutu.min), ust = Vector3.Min(a.kutu.max, b.kutu.max);
            if (alt.x >= ust.x || alt.z >= ust.z || alt.y >= ust.y) return 0f;
            const int n = 10; int ortak = 0; float tepe = Mathf.Max(a.kutu.max.y, b.kutu.max.y) + 1f;
            for (int i = 0; i < n; i++) for (int j = 0; j < n; j++)
            {
                var r = new Ray(new Vector3(Mathf.Lerp(alt.x, ust.x, (i + 0.5f) / n), tepe, Mathf.Lerp(alt.z, ust.z, (j + 0.5f) / n)), Vector3.down);
                if (a.carp.Any(c => c.Raycast(r, out _, 60f)) && b.carp.Any(c => c.Raycast(r, out _, 60f))) ortak++;
            }
            return ortak / (float)(n * n) * Mathf.Min(ust.x - alt.x, ust.z - alt.z);
        }

        // iki collider arası yatay boşluk, yalnız leyleğin gövdesinin geçtiği yükseklikte (saçak ve taç sıkıştırmaz).
        // Dışbükey olmayan mesh'te gerçek üçgenlerle ölçülür; kutu yaklaşımı dönük evlerde yanlış sonuç veriyordu (Oturum 39)
        const float bantAlt = 0.2f, bantUst = 1.9f;
        static readonly Dictionary<Collider, List<(Vector2 a, Vector2 b)>> kesitler = new Dictionary<Collider, List<(Vector2, Vector2)>>();

        static float Aralik(Collider a, Collider b)
        {
            float zemin = Mathf.Max(a.bounds.min.y, b.bounds.min.y);
            if (Mathf.Min(a.bounds.max.y, b.bounds.max.y) < zemin + bantAlt) return float.MaxValue;
            var A = Kesit(a); var B = Kesit(b); float en = float.MaxValue;
            foreach (var p in A) foreach (var q in B) en = Mathf.Min(en, ParcaUzak(p.a, p.b, q.a, q.b));
            return en;
        }

        // collider'ın ayağından 0,2–1,9 m yukarıdaki dış çizgisi (yatay düzlemde parçalar)
        static List<(Vector2 a, Vector2 b)> Kesit(Collider c)
        {
            if (kesitler.TryGetValue(c, out var L)) return L;
            kesitler[c] = L = new List<(Vector2, Vector2)>();
            Mesh m = c is MeshCollider mc ? mc.sharedMesh : null;
            if (m == null)
            {
                var k = c.bounds; Vector2 p = new Vector2(k.min.x, k.min.z), q = new Vector2(k.max.x, k.min.z), r = new Vector2(k.max.x, k.max.z), s = new Vector2(k.min.x, k.max.z);
                L.Add((p, q)); L.Add((q, r)); L.Add((r, s)); L.Add((s, p)); return L;
            }
            Transform kok = c.transform; while (kok.parent != null && kok.parent.parent != null) kok = kok.parent;
            float ayak = kok.position.y; var T = c.transform.localToWorldMatrix; var V = m.vertices.Select(v => T.MultiplyPoint3x4(v)).ToArray(); var U = m.triangles;
            foreach (float yuk in new[] { 0.25f, 0.8f, 1.4f, bantUst })
                for (int i = 0; i < U.Length; i += 3)
                {
                    Vector2 ilk = default; int n = 0;
                    for (int j = 0; j < 3; j++)
                    {
                        Vector3 p = V[U[i + j]], q = V[U[i + (j + 1) % 3]]; float y = ayak + yuk;
                        if (p.y > y == q.y > y) continue;
                        Vector3 o = Vector3.Lerp(p, q, (y - p.y) / (q.y - p.y)); var o2 = new Vector2(o.x, o.z);
                        if (n++ == 0) ilk = o2; else L.Add((ilk, o2));
                    }
                }
            return L;
        }

        static float ParcaUzak(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
        {
            float Yon(Vector2 p, Vector2 q, Vector2 r) => (q.x - p.x) * (r.y - p.y) - (q.y - p.y) * (r.x - p.x);
            if (Yon(a, b, c) * Yon(a, b, d) < 0f && Yon(c, d, a) * Yon(c, d, b) < 0f) return 0f;
            float N(Vector2 p, Vector2 q, Vector2 r) { Vector2 e = r - q; float L = e.sqrMagnitude; return Vector2.Distance(p, q + e * (L > 0f ? Mathf.Clamp01(Vector2.Dot(p - q, e) / L) : 0f)); }
            return Mathf.Min(Mathf.Min(N(a, c, d), N(b, c, d)), Mathf.Min(N(c, a, b), N(d, a, b)));
        }

        // ==================== Yollar ====================

        static void YolKontrolu(List<Esya> esyalar)
        {
            string yol = Path.GetFullPath(Path.Combine(Application.dataPath, "../../Kaynak/Dunya/Yerlesim_Uretilen.json"));
            if (!File.Exists(yol)) { Debug.LogWarning("Denetim: Yerlesim_Uretilen.json yok, yol kontrolü atlandı."); return; }
            var veri = JObject.Parse(File.ReadAllText(yol));
            var yollar = new List<(string ad, float gen, List<Vector2> n)>();
            var alanlar = new List<List<Vector2>>();
            var yapilar = new List<Vector2>();
            foreach (var ada in veri["adalar"])
            {
                foreach (var y in ada["yollar"])
                {
                    var n = (y["noktalar"] as JArray)?.Select(p => new Vector2((float)p[0], (float)p[1])).ToList();
                    if (n != null && n.Count > 1) yollar.Add(((string)y["ad"], y["genislik"]?.Type == JTokenType.Null ? 2f : (float)(y["genislik"] ?? 2f), n));
                }
                foreach (var a in ada["alanlar"])
                {
                    var n = (a["noktalar"] as JArray)?.Select(p => new Vector2((float)p[0], (float)p[1])).ToList();
                    if (n != null && n.Count > 2) alanlar.Add(n);
                }
                foreach (var k in new[] { "evler", "yapilar" })
                    foreach (var b in ada[k] ?? new JArray()) if (b["x"] != null) yapilar.Add(new Vector2((float)b["x"], (float)b["z"]));
            }

            // yol üstündeki eşya
            foreach (var e in esyalar)
            {
                if (!e.kutuVar || Bina(e) || e.tur == "Tekneler" || Iceren(e.model, yoldaSerbest) || Iceren(e.model, carpismasizKalir)) continue;
                var p = new Vector2(e.kutu.center.x, e.kutu.center.z);
                foreach (var y in yollar)
                {
                    float d = CizgiUzak(p, y.n);
                    if (d < y.gen / 2f - yolPayi) { Ekle("Yolda eşya", e, y.ad + " ortadan " + d.ToString("0.0") + " m"); break; }
                }
            }

            // ucu boşa çıkan yol: ucu başka yola, bir alana ya da bir binaya varmıyor
            foreach (var y in yollar)
                foreach (var u in new[] { y.n[0], y.n[y.n.Count - 1] })
                {
                    bool bagli = yollar.Any(o => o.ad != y.ad && CizgiUzak(u, o.n) < o.gen / 2f + 1.5f)
                        || alanlar.Any(a => Icinde(u, a) || SinirUzak(u, a) < 2f)
                        || yapilar.Any(b => Vector2.Distance(b, u) < yolUcuBos);
                    if (bagli) continue;
                    var yer = new Vector3(u.x, 0f, u.y);
                    maddeler.Add(new Madde { tur = "Ucu boş yol", bolge = "", ad = y.ad, not = "", yer = yer, kutu = new Bounds(yer, Vector3.one * 10f) });
                }
        }

        static float CizgiUzak(Vector2 p, List<Vector2> n)
        {
            float en = float.MaxValue;
            for (int i = 0; i < n.Count - 1; i++)
            {
                Vector2 a = n[i], ab = n[i + 1] - a; float L = ab.sqrMagnitude;
                float t = L > 0f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / L) : 0f;
                en = Mathf.Min(en, Vector2.Distance(p, a + ab * t));
            }
            return en;
        }
        static float SinirUzak(Vector2 p, List<Vector2> P) => CizgiUzak(p, P.Append(P[0]).ToList());
        static bool Icinde(Vector2 p, List<Vector2> P)
        {
            bool ic = false;
            for (int i = 0, j = P.Count - 1; i < P.Count; j = i++)
                if ((P[i].y > p.y) != (P[j].y > p.y) && p.x < (P[j].x - P[i].x) * (p.y - P[i].y) / (P[j].y - P[i].y) + P[i].x) ic = !ic;
            return ic;
        }

        // ==================== CSV ====================

        static string CsvYaz()
        {
            string klasor = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments), "Others", "Storky-Others", "Denetim");
            Directory.CreateDirectory(klasor);
            string dosya = Path.Combine(klasor, "Denetim_" + System.DateTime.Now.ToString("yyyy-MM-dd_HHmm") + ".csv");
            var sb = new StringBuilder("tur;bolge;model;not;x;y;z\n");
            var ci = CultureInfo.InvariantCulture;
            foreach (var m in maddeler)
                sb.Append(m.tur).Append(';').Append(m.bolge).Append(';').Append(m.ad).Append(';').Append(m.not.Replace(';', ',')).Append(';')
                  .Append(m.yer.x.ToString("0.0", ci)).Append(';').Append(m.yer.y.ToString("0.0", ci)).Append(';').Append(m.yer.z.ToString("0.0", ci)).Append('\n');
            File.WriteAllText(dosya, sb.ToString(), new UTF8Encoding(true));
            return dosya;
        }
    }
}

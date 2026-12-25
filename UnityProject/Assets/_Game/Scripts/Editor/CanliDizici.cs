using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

namespace Storky.Editor
{
    // Kişileri Kaynak/Dunya/CanliYerlesim.json'a göre Canlilar sahnesine dizer (fabrikadakileri FabrikaIc sahnesine).
    // Sahne her seferinde baştan kurulur; elle yapılan değişiklik silinir. Bütün bölge sahneleri açık olmalı.
    // Sabit kişi bir eşyaya (capa) göre yazılır: dünya yeniden dizilince eşyayı izler. Yürüyenin yolu CanliYolu ile aranır.
    public static class CanliDizici
    {
        // Yollar
        const string sahneYolu = "Assets/_Game/Scenes/Canlilar.unity";
        const string fabrikaYolu = "Assets/_Game/Scenes/IcMekan/FabrikaIc.unity";
        const string kisiKlasoru = "Assets/_Game/Prefabs/Karakterler/", esyaKlasoru = "Assets/_Game/Prefabs/Yerlesim/";
        internal static string PlanYolu => Path.GetFullPath(Path.Combine(Application.dataPath, "../../Kaynak/Dunya/CanliYerlesim.json"));
        const string fabrikaKoku = "Canlilar";

        // Kalabalık (CanliKalabalik.mjs üretir) aynı biçimdedir; elle yazılan plana eklenir
        static string KalabalikYolu => Path.GetFullPath(Path.Combine(Application.dataPath, "../../Kaynak/Dunya/CanliKalabalik.json"));

        // Çapa bu kadar yakında aranır (m)
        const float capaMesafesi = 3f;

        static StringBuilder rapor;
        static int yuruyenSayisi;
        static Dictionary<string, List<Transform>> esyalar;

        // Menü
        [MenuItem("Storky/Dunya/Canlilari diz")]
        static void Menu() => Debug.Log(Diz());

        public static string Diz()
        {
            if (Application.isPlaying) return "Play modunda calismaz";
            rapor = new StringBuilder();
            var plan = PlanOku();
            Physics.SyncTransforms();
            duranlar.Clear();
            yuruyenSayisi = 0;
            EsyalariTopla("/Bolgeler/");

            Scene sahne = SahneAc();
            foreach (var g in sahne.GetRootGameObjects()) Object.DestroyImmediate(g);
            var kok = new GameObject("Canlilar");
            SceneManager.MoveGameObjectToScene(kok, sahne);
            kok.AddComponent<CanliYonetici>();

            var kisiler = new Dictionary<string, Canli>();
            foreach (JObject bolge in plan["bolgeler"])
            {
                var grup = new GameObject((string)bolge["ad"]).transform;
                grup.SetParent(kok.transform, false);
                foreach (JObject k in bolge["sabit"] ?? new JArray()) Sabit(k, grup, kisiler);
                foreach (JObject k in bolge["sohbet"] ?? new JArray()) Toplanan(k, grup, kisiler);
            }
            SohbetBagla(plan["bolgeler"].SelectMany(b => b["sabit"] ?? new JArray()), kisiler);

            var engeller = kisiler.Values.Select(c => c.transform.position).ToList();
            CanliYolu.Basla(engeller);
            try
            {
                foreach (JObject bolge in plan["bolgeler"])
                    foreach (JObject k in bolge["yuruyen"] ?? new JArray()) Yuruyen(k, kok.transform.Find((string)bolge["ad"]), kisiler);
            }
            finally { CanliYolu.Bitir(); }

            var gok = new GameObject("Gokyuzu").transform;
            gok.SetParent(kok.transform, false);
            foreach (JObject k in plan["gokyuzu"]) Ucan(k, gok, kisiler);

            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            BuildListesi();
            rapor.Insert(0, "Kisi: " + kisiler.Count + ", kalabalik yuruyen " + yuruyenSayisi + "\n");
            return rapor.ToString();
        }

        // Fabrikanın içindekiler kendi sahnesinde durur (dışarısı o sırada kapalıdır)
        [MenuItem("Storky/Dunya/Fabrikadaki canlilari diz")]
        static void FabrikaMenu() => Debug.Log(Fabrika());

        public static string Fabrika()
        {
            if (Application.isPlaying) return "Play modunda calismaz";
            rapor = new StringBuilder();
            var plan = JObject.Parse(File.ReadAllText(PlanYolu));
            Scene sahne = SceneManager.GetSceneByPath(fabrikaYolu);
            bool acikti = sahne.isLoaded;
            if (!acikti) sahne = EditorSceneManager.OpenScene(fabrikaYolu, OpenSceneMode.Additive);
            foreach (var g in sahne.GetRootGameObjects()) if (g.name == fabrikaKoku) Object.DestroyImmediate(g);
            var kok = new GameObject(fabrikaKoku);
            SceneManager.MoveGameObjectToScene(kok, sahne);
            kok.AddComponent<CanliYonetici>();
            var kisiler = new Dictionary<string, Canli>();
            Physics.SyncTransforms();
            EsyalariTopla(fabrikaYolu);
            foreach (JObject k in plan["fabrika"]) Sabit(k, kok.transform, kisiler);
            SohbetBagla(plan["fabrika"], kisiler);
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            if (!acikti) EditorSceneManager.CloseScene(sahne, true);
            return "Fabrika: " + kisiler.Count + "\n" + rapor;
        }

        static JObject PlanOku()
        {
            var plan = JObject.Parse(File.ReadAllText(PlanYolu));
            if (!File.Exists(KalabalikYolu)) return plan;
            var ek = JObject.Parse(File.ReadAllText(KalabalikYolu));
            foreach (var b in ek["bolgeler"]) ((JArray)plan["bolgeler"]).Add(b);
            foreach (var b in ek["gokyuzu"]) ((JArray)plan["gokyuzu"]).Add(b);
            return plan;
        }

        // Sabit kişi. "secenek": ilk yer uymazsa (eşya yok, bir şeyin içinde) sırayla denenen öbür yerler
        static void Sabit(JObject k, Transform grup, Dictionary<string, Canli> kisiler)
        {
            string ad = (string)k["ad"];
            Canli c = Koy(ad, grup, kisiler);
            if (c == null) return;
            if (!(k["secenek"] is JArray secenek)) { Yerlestir(k, c, grup); return; }
            for (int i = -1; i < secenek.Count; i++)
            {
                var kk = (JObject)k.DeepClone();
                if (i >= 0) kk.Merge(secenek[i], new JsonMergeSettings { MergeArrayHandling = MergeArrayHandling.Replace });
                int once = rapor.Length, cocuk = grup.childCount;
                if (Yerlestir(kk, c, grup)) return;
                rapor.Length = once;
                while (grup.childCount > cocuk) Object.DestroyImmediate(grup.GetChild(grup.childCount - 1).gameObject);
                if (c.TryGetComponent(out ElAyak e) && e.esya == null) Object.DestroyImmediate(e);
            }
            rapor.AppendLine("YER YOK: " + ad);
            Kaldir(ad, c, kisiler);
        }

        static void Kaldir(string ad, Canli c, Dictionary<string, Canli> kisiler)
        {
            kisiler.Remove(ad);
            Object.DestroyImmediate(c.gameObject);
        }

        // Ayakta sohbet eden iki üç kişi: "yerler" listesinden ilk boş ve düz yer
        static void Toplanan(JObject k, Transform grup, Dictionary<string, Canli> kisiler)
        {
            string[] adlar = Dizi(k["adlar"]);
            float r = F(k, "ara", 0.55f) * (adlar.Length > 2 ? 1.25f : 1f);
            foreach (var y in k["yerler"])
            {
                Vector2 m = V2(y);
                float ilk = F2(y, 2), orta = CanliYolu.YerY(m);
                var yer = adlar.Select((_, i) => { float a = (ilk + 360f * i / adlar.Length) * Mathf.Deg2Rad; return new Vector2(m.x + Mathf.Sin(a) * r, m.y + Mathf.Cos(a) * r); }).ToArray();
                if (!yer.All(p => Bos(p, orta))) continue;
                var kisi = new Canli[adlar.Length];
                for (int i = 0; i < adlar.Length; i++)
                {
                    var c = kisi[i] = Koy(adlar[i], grup, kisiler);
                    if (c == null) return;
                    c.transform.SetPositionAndRotation(new Vector3(yer[i].x, CanliYolu.YerY(yer[i]), yer[i].y), Quaternion.Euler(0f, ilk + 360f * i / adlar.Length + 180f, 0f));
                    if (c is Koylu ko)
                    {
                        ko.durus = "Bekleme";
                        ko.araHareketler = new string[0];
                        if (i % 2 == 1 && ko.GetComponent<Animator>().isHuman) ko.konusmaKlibi = "Anlatma";
                    }
                }
                for (int i = 0; i < kisi.Length; i++) kisi[i].sohbetEsi = kisi[i == 0 ? 1 : 0];
                Physics.SyncTransforms();
                rapor.AppendLine(string.Join(" + ", adlar) + " sohbet eder");
                return;
            }
            rapor.AppendLine("YER YOK: " + string.Join(" + ", adlar));
        }

        // Ayakta durulacak yer: sudan yüksek, düz, çevresi açık ve kimse yok
        static bool Bos(Vector2 p, float yakinY)
        {
            float y = CanliYolu.YerY(p);
            if (y < 0.4f || Mathf.Abs(y - yakinY) > 0.18f) return false;
            Vector3 v = new Vector3(p.x, y, p.y);
            if (duranlar.Any(d => (d - v).sqrMagnitude < 1.2f)) return false;
            return !Physics.CheckCapsule(v + Vector3.up * 0.75f, v + Vector3.up * 1.4f, 0.33f, ~0, QueryTriggerInteraction.Ignore);
        }

        static readonly List<Vector3> duranlar = new List<Vector3>();

        // Uymayan yerde false döner
        static bool Yerlestir(JObject k, Canli c, Transform grup)
        {
            string ad = (string)k["ad"];

            // Çapanın ekseninde yer ve yön; çapa yoksa dünya ekseni
            Vector3 merkez = Vector3.zero;
            Quaternion eksen = Quaternion.identity;
            float olcek = 1f;
            string capaAdi = (string)k["capa"];
            Transform capa = capaAdi == null ? null : CapaBul(capaAdi, V2(k["yakin"]));
            if (capaAdi != null && capa == null) { rapor.AppendLine("CAPA YOK: " + ad + " / " + capaAdi); return false; }
            if (capa != null)
            {
                merkez = capa.position;
                eksen = Quaternion.Euler(0f, capa.eulerAngles.y, 0f);
                olcek = capa.lossyScale.y;
            }
            Vector2 y = V2(k["yer"]);
            Vector3 yer = merkez + eksen * new Vector3(y.x, 0f, y.y) * olcek;
            Quaternion yon = eksen * Quaternion.Euler(0f, F(k, "don", 0f), 0f);

            // Zemin: verilmişse (içeride) o, yoksa ışınla
            float zemin;
            if (k["y"] != null) zemin = F(k, "y", 0f);
            else if (k["yuzey"] != null) zemin = merkez.y + F(k, "yuzey", 0f) * olcek;
            else if (capa != null) zemin = F(k, "oturma", -1f) >= 0f ? merkez.y : ZeminBul(yer, merkez.y + 1.6f * olcek, capa);
            else if (k["ustY"] != null) zemin = ZeminBul(yer, F(k, "ustY", 400f), null);
            else zemin = CanliYolu.YerY(new Vector2(yer.x, yer.z));

            // Ayağının altındaki ya da oturduğu eşya
            float oturma = F(k, "oturma", -1f) * (oturmaVar(k) ? olcek : 1f);
            Transform koltuk = capa;
            if (k["altlik"] is JArray a)
            {
                float ao = (float)a[1];
                var esya = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(esyaKlasoru + (string)a[0] + ".prefab"), grup);
                esya.transform.SetPositionAndRotation(new Vector3(yer.x, zemin, yer.z), yon * Quaternion.Euler(0f, a.Count > 2 ? (float)a[2] : 0f, 0f));
                esya.transform.localScale = Vector3.one * ao;
                if (a.Count > 3 && (bool)a[3])   // ters cevrilmis: duz tabani ustte kalir
                {
                    float boy = esya.GetComponentsInChildren<Renderer>().Max(r => r.bounds.max.y) - zemin;
                    esya.transform.SetPositionAndRotation(esya.transform.position + Vector3.up * boy, esya.transform.rotation * Quaternion.Euler(0f, 0f, 180f));
                }
                koltuk = esya.transform;
                GameObjectUtility.SetStaticEditorFlags(esya, 0);
                float ust = esya.GetComponentsInChildren<Renderer>().Max(r => r.bounds.max.y) - zemin;
                if (oturmaVar(k)) oturma = ust;
                else zemin += ust;
            }

            // Duruş ve davranış
            string klip;
            if (c is Koylu koylu)
            {
                klip = (string)k["durus"] ?? "Bekleme";
                koylu.durus = klip;
                koylu.araHareketler = Dizi(k["ara"]);
                koylu.konusur = B(k, "konusur");
                koylu.uyuyor = B(k, "uyuyor");
                koylu.selamVerir = B(k, "selam");
                if (k["konusma"] != null) koylu.konusmaKlibi = (string)k["konusma"];
            }
            else
            {
                var npc = (LeylekNpc)c;
                string tavir = (string)k["durus"] ?? "Bekleme";
                npc.tavir = (LeylekNpc.Tavir)System.Enum.Parse(typeof(LeylekNpc.Tavir), tavir);
                if (k["ara"] != null) npc.araHareketler = Dizi(k["ara"]);
                klip = tavir;
            }
            if (k["bakma"] != null) c.bakmaMesafesi = F(k, "bakma", 5f);

            // Oturan: kalçası koltuğa gelir, ayakları yere uzanır
            Vector3 kokYeri = new Vector3(yer.x, zemin, yer.z);
            if (oturmaVar(k))
            {
                var (kalca, alt, baldir) = KalcaOlc(ad, klip);
                kokYeri = new Vector3(yer.x, zemin + oturma - alt, yer.z) - yon * new Vector3(kalca.x, 0f, kalca.y);
                float bosluk = kokYeri.y - zemin;
                bool yatar = klip == "Yatma";
                // Baldır koltuğun ön kenarının dışında kalır: içeride kalıyorsa kişi öne kayar
                if (koltuk != null && !yatar && baldir > 0f)
                {
                    float kenar = OnKenar(koltuk, new Vector3(yer.x, zemin + oturma, yer.z), yon * Vector3.forward);
                    float kay = Mathf.Clamp(kenar + 0.015f - baldir, 0f, 0.35f);
                    kokYeri += yon * Vector3.forward * kay;
                    rapor.AppendLine($"   kenar {kenar:F2} baldir {baldir:F2} kayma {kay:F2}");
                }
                if (c is Koylu && !yatar)
                {
                    float indir = k["ayak"] != null ? F(k, "ayak", 0f) : bosluk;
                    if (Mathf.Abs(indir) > 0.015f && c.GetComponentsInChildren<Transform>().Any(t => t.name == "AltBacak_R")) Uzuv(c).ayakIndir = indir;
                }
                if (k["bel"] != null) Uzuv(c).belKalkisi = F(k, "bel", 0f);
                rapor.AppendLine($"{ad} oturur: koltuk {oturma:F2} kok +{bosluk:F2}");
            }
            else rapor.AppendLine($"{ad} y {zemin:F2}");
            kokYeri.y += F(k, "yukselt", 0f);
            c.transform.SetPositionAndRotation(kokYeri, yon);
            bool icinde = Carpan(c, capa);
            if (icinde && k["secenek"] != null) return false;
            if (k["secenek"] != null && kokYeri.y < 0.4f) return false;
            duranlar.Add(kokYeri);
            return true;

            bool oturmaVar(JObject o) => o["oturma"] != null;
        }

        static ElAyak Uzuv(Canli c) => c.TryGetComponent(out ElAyak e) ? e : c.gameObject.AddComponent<ElAyak>();

        // Sohbet eşleri birbirini görür
        static void SohbetBagla(IEnumerable<JToken> satirlar, Dictionary<string, Canli> kisiler)
        {
            foreach (JObject k in satirlar)
            {
                string es = (string)k["sohbet"];
                if (es == null) continue;
                if (kisiler.TryGetValue((string)k["ad"], out Canli a) && kisiler.TryGetValue(es, out Canli b)) a.sohbetEsi = b;
                else rapor.AppendLine("SOHBET ESI YOK: " + k["ad"]);
            }
        }

        // Yürüyen: kapı ve durak listesinden kapalı tur
        static void Yuruyen(JObject k, Transform grup, Dictionary<string, Canli> kisiler)
        {
            string ad = (string)k["ad"];
            Canli c = Koy(ad, grup, kisiler);
            if (c == null) return;
            float hiz = F(k, "hiz", 1.15f);
            // "turlar": yolu bulunan ilk tur
            Yuruyen.Nokta[] yol = null;
            int once = rapor.Length;
            foreach (var tur in k["turlar"] ?? new JArray(k["tur"]))
            {
                yol = CanliYolu.Tur((JArray)tur, ad, rapor);
                if (yol != null) break;
            }
            if (yol == null) { Kaldir(ad, c, kisiler); return; }
            if (k["turlar"] != null) { rapor.Length = once; yuruyenSayisi++; }
            if (c is Koylu kosan) kosan.kosar = B(k, "kosar");
            var y = c.gameObject.AddComponent<Yuruyen>();
            y.hiz = hiz;
            y.yol = yol;
            c.transform.position = yol[0].yer;
            if (c is LeylekNpc npc) npc.araHareketler = new string[0];
        }

        // Gökyüzündeki sürü: "adlar" sırayla kullanılır, "sayi" kadar kuş; dizilis "V" (leylek, kaz) ya da dağınık
        static void Ucan(JObject k, Transform grup, Dictionary<string, Canli> kisiler)
        {
            string[] adlar = k["adlar"] != null ? Dizi(k["adlar"]) : new[] { (string)k["ad"] };
            int sayi = (int)F(k, "sayi", adlar.Length);
            var zar = new System.Random(sayi * 31 + (int)(F(k, "faz", 0f) * 1000f));
            float R() => (float)zar.NextDouble() * 2f - 1f;
            float ara = F(k, "ara", 3f);
            for (int i = 0; i < sayi; i++)
            {
                int sira = (i + 1) / 2;
                Vector3 sapma = i == 0 ? Vector3.zero : (string)k["dizilis"] == "V"
                    ? new Vector3((i % 2 == 0 ? 1 : -1) * sira * ara, R() * 0.4f, -sira * ara * 0.9f)
                    : new Vector3(R() * ara * 1.6f, R() * ara * 0.6f, -i * ara * 0.7f + R() * ara);
                Ucan(k, adlar[i % adlar.Length], sapma, grup, kisiler);
            }
        }

        static void Ucan(JObject k, string ad, Vector3 sapma, Transform grup, Dictionary<string, Canli> kisiler)
        {
            Canli c = Koy(ad, grup, kisiler, true);
            if (c == null) return;
            c.gorunmeMesafesi = F(k, "gorunme", 450f);
            c.bakmaMesafesi = 0f;
            var g = c.gameObject.AddComponent<GokTuru>();
            var m = (JArray)k["merkez"];
            g.merkez = new Vector3((float)m[0], (float)m[1], (float)m[2]);
            g.yaricap = V2(k["yaricap"]);
            g.hiz = F(k, "hiz", 9f);
            g.dalga = F(k, "dalga", 6f);
            g.faz = F(k, "faz", 0f);
            g.ters = B(k, "ters");
            g.sapma = sapma;
            if (c is LeylekNpc npc)
            {
                npc.tavir = LeylekNpc.Tavir.Ucus;
                npc.araHareketler = new string[0];
                g.cirpma = "Itme";
                g.suzulme = "Ucus";
            }
            else if (c is Koylu kus) kus.durus = "Suzulme";
            c.transform.position = g.merkez;
        }

        // Kişi prefab'ı
        static Canli Koy(string ad, Transform grup, Dictionary<string, Canli> kisiler, bool suru = false)
        {
            var pf = AssetDatabase.LoadAssetAtPath<GameObject>(kisiKlasoru + ad + ".prefab");
            if (pf == null) { rapor.AppendLine("PREFAB YOK: " + ad); return null; }
            var g = (GameObject)PrefabUtility.InstantiatePrefab(pf, grup);
            var c = g.GetComponent<Canli>();
            if (c == null) { rapor.AppendLine("CANLI BILESENI YOK: " + ad); return null; }
            if (suru) { int n = 1; string ilk = ad; while (kisiler.ContainsKey(ad)) ad = ilk + "#" + ++n; }
            if (kisiler.ContainsKey(ad)) rapor.AppendLine("IKI KEZ: " + ad);
            kisiler[ad] = c;
            return c;
        }

        // Eşya arama
        static void EsyalariTopla(string yol)
        {
            esyalar = new Dictionary<string, List<Transform>>();
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (!s.isLoaded || !s.path.Contains(yol)) continue;
                foreach (var g in s.GetRootGameObjects())
                    foreach (Transform t in g.GetComponentsInChildren<Transform>(true))
                    {
                        if (!PrefabUtility.IsOutermostPrefabInstanceRoot(t.gameObject)) continue;
                        string ad = t.name.Split(' ')[0];
                        if (!esyalar.TryGetValue(ad, out var l)) esyalar[ad] = l = new List<Transform>();
                        l.Add(t);
                    }
            }
        }

        static Transform CapaBul(string ad, Vector2 yer)
        {
            if (!esyalar.TryGetValue(ad, out var l)) return null;
            float Uzak(Transform t) => Vector2.Distance(new Vector2(t.position.x, t.position.z), yer);
            var en = l.OrderBy(Uzak).First();
            return Uzak(en) <= capaMesafesi ? en : null;
        }

        // Zemin: yukarıdan inen ışının ilk değdiği yer; çapanın kendisi sayılmaz
        static float ZeminBul(Vector3 yer, float ustY, Transform capa)
        {
            var vuruslar = Physics.RaycastAll(new Vector3(yer.x, ustY, yer.z), Vector3.down, 900f, ~0, QueryTriggerInteraction.Ignore)
                .Where(h => capa == null || !h.collider.transform.IsChildOf(capa)).OrderBy(h => h.distance).ToArray();
            if (vuruslar.Length > 0) return vuruslar[0].point.y;
            rapor.AppendLine("ZEMIN YOK: " + yer);
            return yer.y;
        }

        // Kişi bir şeyin içinde mi (çapası sayılmaz)
        static bool Carpan(Canli c, Transform capa)
        {
            bool var = false;
            Vector3 p = c.transform.position;
            foreach (var h in Physics.OverlapCapsule(p + Vector3.up * 0.55f, p + Vector3.up * 1.2f, 0.2f, ~0, QueryTriggerInteraction.Ignore))
                if ((capa == null || !h.transform.IsChildOf(capa)) && !h.transform.IsChildOf(c.transform))
                {
                    var = true;
                    rapor.AppendLine("   ICINDE: " + c.name + " / " + h.name + " (" + h.transform.root.name + ", " + (h.transform.parent ? h.transform.parent.name : "") + ")");
                }
            return var;
        }

        // Koltuğun ön kenarı: önden koltuğa doğru, oturma yüzeyinin hemen altından giden ışın (m, oturma noktasından öne)
        static float OnKenar(Transform capa, Vector3 yer, Vector3 ileri)
        {
            var gecici = new List<MeshCollider>();
            try
            {
                foreach (var f in capa.GetComponentsInChildren<MeshFilter>())
                {
                    if (f.sharedMesh == null) continue;
                    var m = new GameObject("GeciciKoltuk").AddComponent<MeshCollider>();
                    m.transform.SetPositionAndRotation(f.transform.position, f.transform.rotation);
                    m.transform.localScale = f.transform.lossyScale;
                    m.sharedMesh = f.sharedMesh;
                    gecici.Add(m);
                }
                Physics.SyncTransforms();
                const float uzak = 0.55f;
                float en = 0f;
                foreach (float alt in new[] { 0.03f, 0.06f, 0.10f })
                    foreach (float yan in new[] { -0.09f, 0.09f })
                        foreach (var m in gecici)
                            if (m.Raycast(new Ray(yer + ileri * uzak + Vector3.Cross(Vector3.up, ileri) * yan - Vector3.up * alt, -ileri), out var h, uzak)) en = Mathf.Max(en, uzak - h.distance);
                return en;
            }
            finally { foreach (var m in gecici) Object.DestroyImmediate(m.gameObject); }
        }

        // Oturma pozunda kalçanın yeri (yerel x, z) ve altının yüksekliği; kişi ölçeği dahildir
        // baldir: kalçadan baldırın arkasına kadar öne uzaklık (insanda; kuşta 0)
        static readonly Dictionary<string, (Vector2, float, float)> olculer = new Dictionary<string, (Vector2, float, float)>();
        static (Vector2 kalca, float alt, float baldir) KalcaOlc(string ad, string klipAdi)
        {
            string anahtar = ad + "/" + klipAdi;
            if (olculer.TryGetValue(anahtar, out var o)) return o;
            var g = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(kisiKlasoru + ad + ".prefab"));
            PlayableGraph graf = default;
            var ag = new Mesh();
            try
            {
                g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                var anim = g.GetComponent<Animator>();
                anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                var klip = anim.runtimeAnimatorController.animationClips.First(k => k.name == klipAdi);
                AnimationPlayableUtilities.PlayClip(anim, klip, out graf);
                graf.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                graf.Evaluate(0f);
                g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                Vector3 kalca = g.GetComponentsInChildren<Transform>().First(t => t.name == "Kalca").position;
                // Yalnız gövdeye bağlı köşeler sayılır: bacak ve ayak kalçanın altına gelebilir
                float en = 0.12f * g.transform.localScale.y, alt = float.MaxValue;
                foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>())
                {
                    r.BakeMesh(ag, true);
                    var koseler = ag.vertices;
                    var agirlik = r.sharedMesh.boneWeights;
                    var kemikler = r.bones;
                    for (int i = 0; i < koseler.Length; i++)
                    {
                        string kemik = kemikler[agirlik[i].boneIndex0].name;
                        if (kemik != "Kalca" && !kemik.StartsWith("Omurga") && !kemik.StartsWith("UstBacak")) continue;
                        Vector3 p = r.transform.TransformPoint(koseler[i]);
                        if (Mathf.Abs(p.x - kalca.x) < en && Mathf.Abs(p.z - kalca.z) < en) alt = Mathf.Min(alt, p.y);
                    }
                }
                float baldir = 0f;
                if (anim.isHuman)
                {
                    baldir = float.MaxValue;
                    for (int i = 0; i < 6; i++)
                    {
                        graf.GetRootPlayable(0).SetTime(klip.length * i / 6f);
                        graf.Evaluate(0f);
                        g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                        foreach (var t in g.GetComponentsInChildren<Transform>())
                            if (t.name.StartsWith("AltBacak_") || t.name.StartsWith("Ayak_")) baldir = Mathf.Min(baldir, t.position.z - kalca.z);
                    }
                    baldir -= 0.055f * g.transform.localScale.y;
                }
                return olculer[anahtar] = (new Vector2(kalca.x, kalca.z), alt, baldir);
            }
            finally
            {
                if (graf.IsValid()) graf.Destroy();
                Object.DestroyImmediate(ag);
                Object.DestroyImmediate(g);
            }
        }

        // Sahne ve build listesi
        static Scene SahneAc()
        {
            Scene s = SceneManager.GetSceneByPath(sahneYolu);
            if (s.isLoaded) return s;
            if (File.Exists(sahneYolu)) return EditorSceneManager.OpenScene(sahneYolu, OpenSceneMode.Additive);
            s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            EditorSceneManager.SaveScene(s, sahneYolu);
            return s;
        }

        static void BuildListesi()
        {
            if (EditorBuildSettings.scenes.Any(s => s.path == sahneYolu)) return;
            EditorBuildSettings.scenes = EditorBuildSettings.scenes.Append(new EditorBuildSettingsScene(sahneYolu, true)).ToArray();
        }

        // JSON okuma
        internal static Vector2 V2(JToken t) => new Vector2((float)t[0], (float)t[1]);
        static float F(JObject o, string ad, float yedek) => o[ad] != null ? (float)o[ad] : yedek;
        static float F2(JToken t, int i) => ((JArray)t).Count > i ? (float)t[i] : 0f;
        static bool B(JObject o, string ad) => o[ad] != null && (bool)o[ad];
        static string[] Dizi(JToken t) => t == null ? new string[0] : t.Select(v => (string)v).ToArray();
    }
}

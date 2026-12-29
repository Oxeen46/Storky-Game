// Çizgi roman panellerini oyunun kendi sahnelerinden çeker. Play açıkken:
// bash Kaynak/Oyna.sh dene Kaynak/CizgiRoman/PanelCekimi.cs PanelCekimi.Yap 60 '["Acilis_2,Acilis_3","<çıktı klasörü>"]'
// Panelin en-boy oranı bölüm verisinden okunur (önce BolumKur çalışır). Her panel bir çekimdir: set açılır, kopya karakterler pozlanır, kamera konur, mürekkep görünüşüyle PNG yazılır. Kopyalar sonunda silinir.
// Çıktı klasörüne ayrıca bütün karelerin küçük toplu görüntüsü (toplu.png) yazılır.
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading.Tasks;
using UnityEditor; using UnityEngine; using UnityEngine.Rendering; using UnityEngine.SceneManagement; using Object = UnityEngine.Object;

public static class PanelCekimi
{
    const string karakterler = "Assets/_Game/Prefabs/Karakterler/", modeller = "Assets/_Game/Models/";
    static readonly List<GameObject> gecici = new List<GameObject>();
    static readonly List<Texture2D> kareler = new List<Texture2D>();
    static Camera kam; static LeylekHareket leylek; static string klasor; static bool icerisi;
    static Dictionary<string, AnimationClip> klipLeylek, klipInsan;

    // Yardımcılar
    static async Task Bekle(float s) { float t = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - t < s) await Task.Yield(); }
    static Dictionary<string, AnimationClip> Klipler(string ad) => AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/_Game/Animasyon/" + ad + ".controller").animationClips.GroupBy(c => c.name).ToDictionary(g => g.Key, g => g.First());
    static Transform Kemik(GameObject g, string ad) => g.GetComponentsInChildren<Transform>(true).First(t => t.name == ad);
    static Transform Bul(string ad, Vector3 yakin) => Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Where(t => t.name.StartsWith(ad)).OrderBy(t => (t.position - yakin).sqrMagnitude).FirstOrDefault();
    static void Egil(GameObject g, string kemik, Vector3 dunyaEkseni, float derece) => Kemik(g, kemik).Rotate(g.transform.TransformDirection(dunyaEkseni), derece, Space.World);

    static GameObject Koy(string yol, Vector3 yer, float yon, bool storky = false)
    {
        var kutu = new GameObject("Gecici"); kutu.SetActive(false); gecici.Add(kutu);
        var kaynak = storky ? leylek.GetComponent<LeylekModel>().modelKalibi : AssetDatabase.LoadAssetAtPath<GameObject>(yol);
        var g = Object.Instantiate(kaynak, kutu.transform);
        foreach (var m in g.GetComponentsInChildren<MonoBehaviour>(true)) Object.DestroyImmediate(m);
        foreach (var a in g.GetComponentsInChildren<Animator>(true)) a.enabled = false;
        foreach (var c in g.GetComponentsInChildren<Collider>(true)) c.enabled = false;
        foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>(true)) r.updateWhenOffscreen = true;
        if (icerisi) foreach (var r in g.GetComponentsInChildren<Renderer>(true)) r.materials = r.sharedMaterials.Select(m => { var k = new Material(m); if (k.HasProperty("_IcMekan")) { k.SetFloat("_IcMekan", 1); k.EnableKeyword("_IC_MEKAN"); } return k; }).ToArray();
        g.transform.SetPositionAndRotation(yer, Quaternion.Euler(0, yon, 0)); kutu.SetActive(true);
        return g;
    }
    static GameObject Kisi(string ad, Vector3 yer, float yon, string klip, float t) { var g = Koy(karakterler + ad + ".prefab", yer, yon); Pozla(g, klip, t); return g; }
    static GameObject Storky(Vector3 yer, float yon, string klip, float t, bool sapka = false, bool kundak = false)
    {
        var g = Koy(null, yer, yon, true); Pozla(g, klip, t);
        Kemik(g, "Sapka").gameObject.SetActive(sapka); Kemik(g, "Kundak").gameObject.SetActive(kundak); Kemik(g, "AltinTuy").gameObject.SetActive(false);
        return g;
    }
    static void Pozla(GameObject g, string klip, float t)
    {
        var y = g.transform.position; var d = g.transform.rotation;
        // Donakalma klibi bacağı kırık gibi havada bırakır; panelde onun yerine irkilmiş duruş kurulur
        bool irkil = klip == "Donakalma"; if (irkil) klip = "Bekleme";
        (g.GetComponentsInChildren<Transform>(true).Any(x => x.name == "GagaAlt") ? klipLeylek : klipInsan)[klip].SampleAnimation(g, t);
        g.transform.SetPositionAndRotation(y, d);
        if (irkil && g.GetComponentsInChildren<Transform>(true).Any(x => x.name == "Boyun1")) { Egil(g, "Boyun1", Vector3.right, -10); Egil(g, "Bas", Vector3.right, 4); GagaAc(g, 10); }
    }
    // Patron şapkalı Storky (Leylek Model'deki kalıplar ve ölçüler); süs: 1 monokl, 2 altın tüy, 3 üç tüy, 4 kâğıt leylek
    static GameObject PatronStorky(Vector3 yer, float yon, string klip, float t, int sus)
    {
        var g = Koy(null, yer, yon, true); var m = leylek.GetComponent<LeylekModel>(); Vector3 Al(string ad) => (Vector3)typeof(LeylekModel).GetField(ad, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Static).GetValue(m);
        foreach (var k in new[] { m.patronKalibi, m.patronSusleri[sus - 1] }) { var e = Object.Instantiate(k, g.transform); e.transform.localPosition = Al("sapkaYeri"); e.transform.localRotation = Quaternion.Euler(Al("sapkaEgimi")); e.transform.SetParent(Kemik(g, "Bas"), true); e.name = "PatronEsya"; if (icerisi) foreach (var r in e.GetComponentsInChildren<Renderer>()) r.materials = r.sharedMaterials.Select(x => { var y = new Material(x); if (y.HasProperty("_IcMekan")) { y.SetFloat("_IcMekan", 1); y.EnableKeyword("_IC_MEKAN"); } return y; }).ToArray(); }
        Pozla(g, klip, t); foreach (var ad in new[] { "Sapka", "Kundak", "AltinTuy" }) Kemik(g, ad).gameObject.SetActive(false); return g;
    }
    static void GagaAc(GameObject g, float derece = 22) => Kemik(g, "GagaAlt").Rotate(g.transform.right, derece, Space.World);
    static void AgizAc(GameObject g, float kat) { var a = Kemik(g, "Agiz"); var y = Quaternion.Inverse(a.rotation) * g.transform.up; a.localScale = Vector3.one + (Mathf.Abs(y.x) > 0.7f ? Vector3.right : Mathf.Abs(y.y) > 0.7f ? Vector3.up : Vector3.forward) * kat; }
    static void KapakIndir(GameObject g, float derece)
    {
        var eski = g.GetComponentsInChildren<Transform>(true).Select(k => (k, k.localPosition, k.localRotation, k.localScale)).ToArray(); klipInsan["Bekleme"].SampleAnimation(g, 0);
        var eksen = new[] { "GozKapak_L", "GozKapak_R" }.Select(ad => Kemik(g, ad)).Select(k => (k, Quaternion.Inverse(k.rotation) * Vector3.Cross(g.transform.up, k.up).normalized)).ToArray();
        foreach (var (k, p, r, o) in eski) { k.localPosition = p; k.localRotation = r; k.localScale = o; }
        foreach (var (k, e) in eksen) k.localRotation *= Quaternion.AngleAxis(derece, e);
    }
    // Uyuma klibinde kapanan göz kapağı ayaktaki yerine döner
    static void GozAc(GameObject g)
    {
        var eski = g.GetComponentsInChildren<Transform>(true).Where(k => !k.name.StartsWith("GozKapa")).Select(k => (k, k.localPosition, k.localRotation, k.localScale)).ToArray();
        klipInsan["Bekleme"].SampleAnimation(g, 0); foreach (var (k, p, r, o) in eski) { k.localPosition = p; k.localRotation = r; k.localScale = o; }
    }
    // Kırpma klibi bütün gövdeyi sıfırlar; göz kapağı dışındaki kemikler geri konur
    static void GozKis(GameObject g, float t)
    {
        var eski = g.GetComponentsInChildren<Transform>(true).Where(k => !k.name.StartsWith("GozKapagi")).Select(k => (k, k.localPosition, k.localRotation, k.localScale)).ToArray();
        klipLeylek["GozKirpma"].SampleAnimation(g, klipLeylek["GozKirpma"].length * t);
        foreach (var (k, p, r, o) in eski) { k.localPosition = p; k.localRotation = r; k.localScale = o; }
    }
    // Yorgan: battaniye modeli gövdenin üstüne serilir (kabarma: yüksekliği ve yarı eni, boy yönünde sabit)
    static void Yorgan(Vector3 yer, float yon, float olcek, float kabarma, float yariEn, bool kubbe = false)
    {
        var g = Esya("Battaniye01", yer, Quaternion.Euler(0, yon, 0), olcek);
        foreach (var f in g.GetComponentsInChildren<MeshFilter>())
        {
            // Modeller okunamaz içe aktarılır; editör kopyası okunur
            var m = new Mesh { indexFormat = f.sharedMesh.indexFormat }; Vector3[] k; using (var kaynak = MeshUtility.AcquireReadOnlyMeshData(f.sharedMesh))
            {
                var v = kaynak[0]; var a = new Unity.Collections.NativeArray<Vector3>(v.vertexCount, Unity.Collections.Allocator.Temp); v.GetVertices(a); k = a.ToArray(); m.vertices = k;
                if (v.HasVertexAttribute(VertexAttribute.TexCoord0)) { var u = new Unity.Collections.NativeArray<Vector2>(v.vertexCount, Unity.Collections.Allocator.Temp); v.GetUVs(0, u); m.uv = u.ToArray(); }
                if (v.HasVertexAttribute(VertexAttribute.Color)) { var c = new Unity.Collections.NativeArray<Color>(v.vertexCount, Unity.Collections.Allocator.Temp); v.GetColors(c); m.colors = c.ToArray(); }
                m.subMeshCount = v.subMeshCount; for (int j = 0; j < v.subMeshCount; j++) { var n = new Unity.Collections.NativeArray<int>(v.GetSubMesh(j).indexCount, Unity.Collections.Allocator.Temp); v.GetIndices(n, j); m.SetIndices(Kumas(k, n.ToArray()), MeshTopology.Triangles, j); }
            }
            for (int i = 0; i < k.Length; i++) { var w = f.transform.TransformPoint(k[i]); var yerel = g.transform.InverseTransformPoint(w) * olcek; float r = kubbe ? Mathf.Sqrt(yerel.x * yerel.x + yerel.z * yerel.z) : Mathf.Abs(yerel.z); w.y += kabarma * Mathf.SmoothStep(1, 0, r / yariEn) - (r > yariEn ? (r - yariEn) * 0.6f : 0); k[i] = f.transform.InverseTransformPoint(w); }
            m.vertices = k; m.RecalculateNormals(); m.RecalculateBounds(); f.sharedMesh = m;
        }
    }
    // Battaniyenin yalnız kumaşı kalır: püsküller ve katlı köşe kabartılınca bozulur (en çok üçgenli birleşik parça)
    static int[] Kumas(Vector3[] k, int[] n)
    {
        var no = new Dictionary<Vector3Int, int>(); var p = new List<int>(); var w = new int[k.Length]; int Kok(int i) { while (p[i] != i) i = p[i]; return i; }
        for (int i = 0; i < k.Length; i++) { var q = Vector3Int.RoundToInt(k[i] * 2000); if (!no.TryGetValue(q, out var j)) { j = p.Count; p.Add(j); no[q] = j; } w[i] = j; }
        for (int i = 0; i < n.Length; i += 3) { p[Kok(w[n[i]])] = Kok(w[n[i + 1]]); p[Kok(w[n[i + 1]])] = Kok(w[n[i + 2]]); }
        return Enumerable.Range(0, n.Length / 3).GroupBy(i => Kok(w[n[i * 3]])).OrderByDescending(g => g.Count()).First().SelectMany(i => new[] { n[i * 3], n[i * 3 + 1], n[i * 3 + 2] }).ToArray();
    }
    static GameObject Esya(string ad, Vector3 yer, Quaternion yon, float olcek = 1)
    {
        var g = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets(ad + " t:Model")[0]))); gecici.Add(g); g.transform.SetPositionAndRotation(yer, yon); g.transform.localScale *= olcek;
        var m = AssetDatabase.LoadAssetAtPath<Material>(icerisi ? "Assets/_Game/Materials/IcMekan.mat" : "Assets/_Game/Materials/Dunya.mat"); foreach (var r in g.GetComponentsInChildren<Renderer>()) r.sharedMaterial = m;
        return g;
    }
    // Gagada duran şapka: Storky'nin kopyasında yalnız şapka çizilir
    static void SapkaTut(GameObject kim, Vector3 kayma)
    {
        var s = Storky(kim.transform.position, kim.transform.eulerAngles.y, "Bekleme", 0, true); foreach (var r in s.GetComponentsInChildren<Renderer>(true)) r.enabled = r.name == "Sapka";
        s.transform.position += Kemik(kim, "Soket_Gaga").position - Kemik(s, "Soket_Bas").position + kayma;
    }
    static void Lamba(Vector3 yer, Color renk, float guc, float menzil)
    {
        var g = new GameObject("GeciciLamba"); gecici.Add(g); g.transform.position = yer; var l = g.AddComponent<Light>(); l.type = LightType.Point; l.color = renk; l.intensity = guc; l.range = menzil; l.shadows = LightShadows.None;
    }

    static async Task Cek(string ad, Vector3 yer, Vector3 hedef, float fov, float yatis = 0, float bekle = 0.6f)
    {
        kam.transform.position = yer; kam.transform.rotation = Quaternion.LookRotation(hedef - yer) * Quaternion.Euler(0, 0, yatis); kam.fieldOfView = fov; kam.ResetAspect();
        await Bekle(bekle);
        var ruzgar = Object.FindObjectsByType<Renderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Where(r => (r.name == "RuzgarSeritleri" || r.name == "Duvar" && r.GetComponentInParent<Termik>() != null) && r.enabled).ToArray(); foreach (var r in ruzgar) r.enabled = false;
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Materials/CizgiRoman.mat"); if (mat == null) mat = new Material(Shader.Find("Storky/CizgiRoman"));
        var murekkep = new CizgiRomanMurekkep(mat, kam);
        var olcu = AssetDatabase.FindAssets("t:CizgiRomanVerisi").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<CizgiRomanVerisi>).SelectMany(v => v.sayfalar).SelectMany(x => x.paneller).Where(p => p.ad == ad).Select(p => p.yer).DefaultIfEmpty(ad.StartsWith("Yuz_") ? new Rect(0, 0, 256, 256) : ad.StartsWith("Tablo0") || ad.StartsWith("Foto0") ? new Rect(0, 0, 524, 324) : new Rect(0, 0, 1800, 500)).First(); float kat = Mathf.Min(1.6f, 2048f / olcu.width);
        int w = Mathf.RoundToInt(olcu.width * kat / 4) * 4, h = Mathf.RoundToInt(olcu.height * kat / 4) * 4;
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 1 };
        kam.targetTexture = rt; kam.aspect = (float)w / h; murekkep.Ac(1); kam.Render(); murekkep.Kapat(); foreach (var r in ruzgar) r.enabled = true;
        RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = null;
        kam.targetTexture = null; kam.ResetAspect(); Object.Destroy(rt);
        File.WriteAllBytes(klasor + ad + ".png", t.EncodeToPNG()); kareler.Add(t);
    }

    // Sahne düzeni: merkez ve kameranın durduğu yön verilir; yerler ekrana göre yazılır (sağ, kameraya doğru, yukarı)
    static Vector3 orta; static float yon;
    static void Kur(Vector3 merkez, float kameraYonu) { orta = merkez; yon = kameraYonu; }
    static Vector3 P(float sag, float on, float yuk = 0) => orta + Quaternion.Euler(0, yon, 0) * new Vector3(-sag, yuk, on);
    // Bakış: 0 kameraya, 90 ekranın sağına, -90 soluna, 180 arkası dönük
    static float B(float bak) => yon - bak;
    static Vector3 Gokte(float yukari, float yan) => Quaternion.Euler(-yukari, yon + 180 + yan, 0) * Vector3.forward;
    static Vector3 Zemin(Vector3 v) => Physics.Raycast(new Vector3(v.x, v.y + 6, v.z), Vector3.down, out var h, 60, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.point : v;
    // Önü açık, arkasında duvar olan kamera yönü (kapı önleri)
    static float AcikYon(Vector3 hedef, float mesafe, float yuk)
    {
        float iyi = 0, puan = -1; Physics.SyncTransforms();
        for (float a = 0; a < 360; a += 10)
        {
            var d = Quaternion.Euler(0, a, 0) * Vector3.forward; var h = hedef + Vector3.up; if (Physics.Raycast(h, (d * mesafe + Vector3.up * yuk).normalized, mesafe + 1, ~(1 << 2), QueryTriggerInteraction.Ignore)) continue;
            float p = 1; foreach (var y in new[] { -25f, 0f, 25f }) if (Physics.Raycast(h, Quaternion.Euler(0, a + 180 + y, 0) * Vector3.forward, out var v, 6, ~(1 << 2), QueryTriggerInteraction.Ignore)) p += 6 - v.distance;
            if (p > puan) { puan = p; iyi = a; }
        }
        return iyi;
    }
    // Sıcak ışık: karakterlere nokta ışık, dış mekâna gece lambası
    static void Fener(Vector3 yer, float guc = 1, float menzil = 8)
    {
        Lamba(yer, lambaRengi, 2.2f * guc, menzil); if (icerisi) return; var g = new GameObject("GeciciFener"); gecici.Add(g); g.transform.position = yer; var l = g.AddComponent<GeceLambasi>(); l.guc = guc; l.menzil = menzil;
    }
    static readonly List<GameObject> saklanan = new List<GameObject>();
    static void Sakla(string ad, Vector3 yakin) { var t = Bul(ad, yakin); if (t != null && (t.position - yakin).magnitude < 8 && t.gameObject.activeSelf) { t.gameObject.SetActive(false); saklanan.Add(t.gameObject); } }
    static GameObject KundakKoy(Vector3 yer, float bakis, float olcek = 1, int tur = 1) => Esya("BantKundagi0" + tur, yer, Quaternion.Euler(0, bakis, 0), olcek);
    static readonly Color altin = new Color(1f, 0.76f, 0.16f), kaskRengi = new Color(1f, 0.80f, 0.10f), su = new Color(0.55f, 0.82f, 1f), mor = new Color(0.72f, 0.36f, 1f), yosun = new Color(0.16f, 0.42f, 0.20f);
    // Belediye başkanının kapısı açık: içerinin sıcak ışığı kapı boşluğunu doldurur
    static void AcikKapi()
    {
        var q = Quaternion.Euler(0, yon, 0);
        if (!Physics.Raycast(P(0.05f, 2, 1), -(q * Vector3.forward), out var v, 6)) return;
        float on = 2 - v.distance + 0.05f;
        Isik(PrimitiveType.Cube, P(0.03f, on, 1.02f), new Vector3(0.90f, 1.96f, 0.02f), new Color(1f, 0.84f, 0.48f)).transform.rotation = q;
    }

    static GameObject AltinKundak(Vector3 yer, float bakis, float olcek = 1)
    {
        var k = KundakKoy(yer, bakis, olcek); var b = k.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((p, q) => { p.Encapsulate(q); return p; });
        var o = new Vector3(b.center.x, b.max.y, b.center.z); foreach (var a in new[] { -1f, 1f }) Isik(PrimitiveType.Sphere, o + Quaternion.Euler(0, bakis, 0) * new Vector3(0.075f * a, 0.02f, 0) * olcek, new Vector3(0.14f, 0.07f, 0.06f) * olcek, altin).transform.rotation = Quaternion.Euler(0, bakis, a * 24); Isik(PrimitiveType.Sphere, o + Vector3.up * 0.015f * olcek, Vector3.one * 0.06f * olcek, new Color(0.93f, 0.60f, 0.08f));
        return k;
    }
    static void Kask(Vector3 yer, Quaternion d, float olcek = 1)
    {
        Isik(PrimitiveType.Sphere, yer, new Vector3(0.26f, 0.24f, 0.30f) * olcek, kaskRengi).transform.rotation = d; Isik(PrimitiveType.Cylinder, yer - d * Vector3.up * 0.03f * olcek, new Vector3(0.34f, 0.012f, 0.40f) * olcek, kaskRengi * 0.92f).transform.rotation = d;
    }
    // Omar'ın kaskı modeline dikilidir (palet hücreleri 10.11 ve 4.4). yalnizKask: yalnız kask kalır; değilse kask çıkar
    static Mesh KaskAyir(Mesh kaynak, bool yalnizKask)
    {
        using var veri = MeshUtility.AcquireReadOnlyMeshData(kaynak); var v = veri[0]; int adet = v.vertexCount;
        var u = new Unity.Collections.NativeArray<Vector2>(adet, Unity.Collections.Allocator.Temp); v.GetUVs(0, u);
        bool Kaskta(int i) { int x = (int)(u[i].x * 16), y = (int)((1 - u[i].y) * 16); return x == 10 && y == 11 || x == 4 && y == 4; }
        var m = new Mesh { name = kaynak.name + "_Kask" }; m.SetVertexBufferParams(adet, kaynak.GetVertexAttributes());
        for (int s = 0; s < v.vertexBufferCount; s++) m.SetVertexBufferData(v.GetVertexData<byte>(s), 0, 0, v.GetVertexBufferStride(s) * adet, s, UpdateRenderFlags);
        m.bindposes = kaynak.bindposes; m.subMeshCount = v.subMeshCount;
        for (int j = 0; j < v.subMeshCount; j++)
        {
            var n = new Unity.Collections.NativeArray<int>(v.GetSubMesh(j).indexCount, Unity.Collections.Allocator.Temp); v.GetIndices(n, j);
            var kalan = new List<int>(); for (int i = 0; i < n.Length; i += 3) if ((Kaskta(n[i]) && Kaskta(n[i + 1]) && Kaskta(n[i + 2])) == yalnizKask) { kalan.Add(n[i]); kalan.Add(n[i + 1]); kalan.Add(n[i + 2]); }
            m.SetTriangles(kalan, j);
        }
        m.bounds = kaynak.bounds; return m;
    }
    const MeshUpdateFlags UpdateRenderFlags = MeshUpdateFlags.Default;
    static GameObject KasksizOmar(Vector3 yer, float bakis, string klip, float t)
    {
        var g = Kisi("Omar01", yer, bakis, klip, t); foreach (var r in g.GetComponentsInChildren<SkinnedMeshRenderer>(true)) r.sharedMesh = KaskAyir(r.sharedMesh, false); return g;
    }
    // Omar'ın kaskı tek başına; yer kaskın ortasıdır
    static void OmarKaski(Vector3 yer, Quaternion d, float olcek)
    {
        var o = Kisi("Omar01", yer, 0, "Bekleme", 0).GetComponentInChildren<SkinnedMeshRenderer>(true); o.enabled = false;
        var g = new GameObject("GeciciKask", typeof(MeshFilter), typeof(MeshRenderer)); gecici.Add(g); g.GetComponent<MeshFilter>().sharedMesh = KaskAyir(o.sharedMesh, true); g.GetComponent<MeshRenderer>().sharedMaterials = o.sharedMaterials;
        g.transform.localScale = Vector3.one * olcek; g.transform.rotation = d; g.transform.position = yer - d * new Vector3(0, 1.065f, 0.07f) * olcek;
    }
    static void Sac(int n, Vector3 orta, Vector3 yayilma, float boy, Color renk, int tohum = 3)
    {
        var r = new System.Random(tohum); float F() => (float)r.NextDouble() * 2 - 1;
        for (int i = 0; i < n; i++) { var g = Isik(PrimitiveType.Sphere, orta + Quaternion.Euler(0, yon, 0) * Vector3.Scale(new Vector3(F(), F(), F()), yayilma), Vector3.one * boy * (0.6f + 0.5f * Mathf.Abs(F())), renk); g.transform.localScale = Vector3.Scale(g.transform.localScale, new Vector3(0.7f, 1.4f, 0.7f)); }
    }
    static void Sus(Vector3[] cizgi, float kalin, Color renk) { for (int i = 1; i < cizgi.Length; i++) { var v = cizgi[i] - cizgi[i - 1]; Isik(PrimitiveType.Cube, (cizgi[i] + cizgi[i - 1]) / 2, new Vector3(kalin, kalin, v.magnitude + kalin * 0.6f), renk).transform.rotation = Quaternion.LookRotation(v); } }
    // Gagada kundak (Storky dışındaki leylekler)
    static void Gagada(GameObject g) { var k = KundakKoy(Vector3.zero, g.transform.eulerAngles.y, 0.85f); var b = k.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((p, q) => { p.Encapsulate(q); return p; }); k.transform.position = Kemik(g, "Soket_Gaga").position + g.transform.forward * 0.02f - new Vector3(b.center.x, b.max.y - 0.03f, b.center.z); }
    // Kucağında kundak tutan insan: kollar öne kapanır
    static GameObject Kucak(string ad, Vector3 yer, float bakis, bool altinli)
    {
        var g = Kisi(ad, yer, bakis, "Bekleme", 0.4f); foreach (var (k, y) in new[] { ("L", 1f), ("R", -1f) }) { Egil(g, "UstKol_" + k, Vector3.right, -34); Egil(g, "AltKol_" + k, Vector3.right, -62); Egil(g, "AltKol_" + k, Vector3.up, 34 * y); }
        var o = (Kemik(g, "El_L").position + Kemik(g, "El_R").position) / 2; var n = altinli ? AltinKundak(o, bakis + 70) : KundakKoy(o, bakis + 70); var kay = -Vector3.up * 0.10f + g.transform.forward * -0.02f; n.transform.position += kay; if (altinli) foreach (var x in gecici.Skip(gecici.Count - 3)) if (x != n) x.transform.position += kay; return g;
    }
    // Yalnız tüy: Storky'nin kopyasından
    static void Tuy(Vector3 yer, Quaternion d, float olcek, Color renk)
    {
        var s = Storky(yer, 0, "Bekleme", 0); var t = Kemik(s, "AltinTuy"); t.gameObject.SetActive(true); foreach (var r in s.GetComponentsInChildren<Renderer>(true)) r.enabled = r.transform == t || r.transform.IsChildOf(t);
        s.transform.localScale = Vector3.one * olcek; s.transform.rotation = d; var c = t.GetComponentsInChildren<Renderer>(true).First(); var m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.SetColor("_BaseColor", renk); c.material = m; s.transform.position += yer - c.bounds.center;
    }
    // Yakın çekim için büyük beyaz tüy: kıvrık omurga, çentikli kenar, sap
    static void BuyukTuy(Vector3 yer, Quaternion d, float boy)
    {
        const int n = 26; var k = new List<Vector3>(); var u = new List<int>(); Vector3 Omurga(float t) => new Vector3(0.13f * Mathf.Sin(t * 2.4f), t - 0.5f, 0);
        for (int i = 0; i <= n; i++) { float t = i / (float)n, w = 0.17f * Mathf.Pow(Mathf.Max(0, Mathf.Sin(Mathf.PI * Mathf.Pow(t, 0.72f))), 0.7f); var o = Omurga(t); float c = i % 7 == 5 ? 0.55f : 1; k.Add(o + Vector3.left * w * c - Vector3.up * 0.04f); k.Add(o); k.Add(o + Vector3.right * w * (i % 9 == 4 ? 0.5f : 1) - Vector3.up * 0.04f); if (i < n) for (int s = 0; s < 2; s++) { int a = i * 3 + s; u.AddRange(new[] { a, a + 3, a + 1, a + 1, a + 3, a + 4, a, a + 1, a + 3, a + 1, a + 4, a + 3 }); } }
        var m = new Mesh(); m.SetVertices(k); m.SetTriangles(u, 0); m.RecalculateBounds(); m.RecalculateNormals(); var g = Isik(PrimitiveType.Quad, yer, Vector3.one * boy, Color.white); g.GetComponent<MeshFilter>().sharedMesh = m; g.transform.rotation = d;
        Sus(Enumerable.Range(-2, 15).Select(i => yer + d * (Omurga(i / 13f) + Vector3.back * 0.006f) * boy).ToArray(), 0.012f * boy, new Color(0.72f, 0.78f, 0.88f));
    }
    static void Firtina()
    {
        Zaman(GunSaati.Vakit.Gece, Gokte(35, 60)); var a = Object.FindAnyObjectByType<Atmosfer>(); var eski = (a.gokTepe, a.gokUfuk, a.gokAlt); a.gokTepe = new Color(0.05f, 0.07f, 0.12f); a.gokUfuk = new Color(0.20f, 0.25f, 0.34f); a.gokAlt = new Color(0.12f, 0.16f, 0.24f); a.Uygula();
        var kapat = geceyiKapat; geceyiKapat = () => { (a.gokTepe, a.gokUfuk, a.gokAlt) = eski; kapat(); geceyiKapat = null; };
    }
    static void Yagmur(Vector3 yer, Vector3 hedef, int n = 220)
    {
        var d = Quaternion.LookRotation(hedef - yer); var r = new System.Random(8); var egik = d * Quaternion.Euler(0, 0, 14);
        for (int i = 0; i < n; i++) { float z = 2 + 26 * (float)r.NextDouble(); Isik(PrimitiveType.Cube, yer + d * new Vector3(((float)r.NextDouble() - 0.5f) * z * 1.9f, ((float)r.NextDouble() - 0.5f) * z * 1.1f, z), new Vector3(0.0022f * z, 0.10f * z * (0.6f + 0.6f * (float)r.NextDouble()), 0.0022f * z), new Color(0.72f, 0.84f, 0.96f)).transform.rotation = egik; }
    }
    static void Dalga(Vector3 yer, float bakis, Vector3 olcu)
    {
        var k = Object.FindAnyObjectByType<DalgaTehlikesi>(FindObjectsInactive.Include); var g = new GameObject("GeciciDalga", typeof(MeshFilter), typeof(MeshRenderer)); gecici.Add(g);
        g.GetComponent<MeshFilter>().sharedMesh = k.GetComponent<MeshFilter>().sharedMesh; g.GetComponent<Renderer>().sharedMaterial = k.GetComponent<Renderer>().sharedMaterial; g.transform.SetPositionAndRotation(yer, Quaternion.Euler(0, bakis, 0)); g.transform.localScale = olcu;
    }
    static void Halka(Vector3 merkez, Vector3 bakis, float r, Color renk) { var d = Quaternion.LookRotation(bakis); Sus(Enumerable.Range(0, 33).Select(i => merkez + d * new Vector3(Mathf.Cos(i * Mathf.PI / 16), Mathf.Sin(i * Mathf.PI / 16), 0) * r).ToArray(), r * 0.11f, renk); }

    // Setler
    static async Task Kapidan(string sahne)
    {
        IcMekanGecisi.Aktif.KapidanGec(Object.FindObjectsByType<KapiGecisi>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(k => k.icSahne == sahne));
        await Bekle(0.5f); while (IcMekanGecisi.Mesgul) await Task.Yield();
        icerisi = true; Gizle();
    }
    // Fabrika kapısının dünyadaki yeri ve dışarı yönü; kuleyi gören en yakın açık yer
    static (Vector3 yer, Vector3 disa) FabrikaKapisi()
    {
        var k = Object.FindObjectsByType<KapiGecisi>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(x => x.icSahne == "FabrikaIc"); var d = k.transform.forward; d.y = 0; return (k.transform.position, d.normalized);
    }
    static Vector3 Yer(Vector3 v) => Physics.Raycast(v + Vector3.up * 1.4f, Vector3.down, out var h, 30, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.point : v;
    static Vector3 KuleyeBakis(Vector3 kule)
    {
        // Avluda, hem duranların hem arkalarındaki kameranın kuleyi gördüğü ilk yer
        for (float r = 0; r < 60; r += 4) for (int i = 0; i < (r == 0 ? 1 : 12); i++)
        {
            var o = Yer(avlu + Quaternion.Euler(0, i * 30, 0) * Vector3.forward * r + Vector3.up); var d = kule - o; d.y = 0; d.Normalize(); var kam = o - d * 6.2f + Vector3.up * 1.15f; var tepe = kule + Vector3.up * 11f;
            if (Mathf.Abs(Yer(kam).y - o.y) > 0.6f || Physics.CheckSphere(kam, 0.5f, ~(1 << 2), QueryTriggerInteraction.Ignore)) continue;
            if (!Physics.Linecast(kam, tepe, out var h, ~(1 << 2), QueryTriggerInteraction.Ignore) || Vector3.Distance(h.point, tepe) < 16f) { Debug.Log("KuleyeBakis " + o); return o; }
        }
        Debug.Log("KuleyeBakis bulunamadi"); return Yer(avlu);
    }
    static async Task Disari() { if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon(); icerisi = false; await Bekle(0.5f); Gizle(); }
    static async Task Git(Vector3 yer) { leylek.Yerlestir(yer, 0); Gizle(); kam.transform.position = yer; await Bekle(1.5f); }
    static void Gizle() { leylek.enabled = false; foreach (var r in leylek.GetComponentsInChildren<Renderer>(true)) r.enabled = false; }

    // Gece: oyunun kendi gece ışığı (GunSaati); ayın yönü çekime göre verilir
    static Action geceyiKapat;
    static void Gece(Vector3 ayYonu) { Zaman(GunSaati.Vakit.Gece, ayYonu); }
    static void Zaman(GunSaati.Vakit v, Vector3? isikYonu = null)
    {
        GunSaati.Gec(v); var a = Object.FindAnyObjectByType<Atmosfer>(); var eski = a.gunes.transform.rotation;
        if (isikYonu.HasValue) { a.gunes.transform.rotation = Quaternion.LookRotation(-isikYonu.Value); a.Uygula(); }
        geceyiKapat = () => { a.gunes.transform.rotation = eski; GunSaati.Gec(GunSaati.Vakit.Gunduz); a.Uygula(); geceyiKapat = null; };
    }
    // İçeri girmeden çağrılır: yalnız pencereden görünen gök kararır, odanın ışığı kalır
    static void GeceGok()
    {
        var (u, o, z) = (RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor, RenderSettings.ambientGroundColor); Gece(Vector3.up);
        (RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor, RenderSettings.ambientGroundColor) = (u, o, z);
    }
    static GameObject Isik(PrimitiveType tur, Vector3 yer, Vector3 boy, Color renk)
    {
        var g = GameObject.CreatePrimitive(tur); Object.DestroyImmediate(g.GetComponent<Collider>()); g.transform.position = yer; g.transform.localScale = boy; gecici.Add(g);
        var m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.SetColor("_BaseColor", renk); g.GetComponent<Renderer>().material = m; g.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
        return g;
    }
    static void Yildizlar(Vector3 orta, Vector3 yon, int n = 90)
    {
        var r = new System.Random(5);
        for (int i = 0; i < n; i++) { var d = Quaternion.LookRotation(yon) * Quaternion.Euler(-(float)r.NextDouble() * 45 - 3, (float)r.NextDouble() * 110 - 55, 0) * Vector3.forward; Isik(PrimitiveType.Sphere, orta + d * 1500, Vector3.one * (5f + 6f * (float)r.NextDouble()), new Color(0.85f, 0.92f, 1f)); }
    }

    // Çekimler. Çocuk odası, ev ve fabrika kareleri kendi setlerinde sırayla çekilir (CocukOdasi, Ev, Fabrika)
    static readonly Vector3 bank = new Vector3(-4.5f, 200, 12.2f), kutular = new Vector3(14.2f, 200, 9.9f), avlu = new Vector3(-2478, 8.2f, 249), fabrika = new Vector3(-2620, 8, 380), storkyEvi = new Vector3(-2932, 5.6f, 472);
    static readonly Color ayRengi = new Color(1f, 0.96f, 0.82f), lambaRengi = new Color(1f, 0.80f, 0.58f);
    static void Ay(Vector3 yer, Vector3 yon, float yukari, float yan, float cap) => Isik(PrimitiveType.Sphere, yer + Quaternion.LookRotation(new Vector3(yon.x, 0, yon.z)) * Quaternion.Euler(-yukari, yan, 0) * Vector3.forward * 1300, Vector3.one * cap, ayRengi);

    static readonly Dictionary<string, Func<Task>> cekimler = new Dictionary<string, Func<Task>>
    {
        ["Acilis_Dunya"] = async () =>
        {
            // İki ada birlikte: sis ve harita kenarı bu çekimde kapanır, uzak ayrıntı açılır
            var a = Object.FindAnyObjectByType<Atmosfer>(); var eski = (a.sisYogunlugu, a.kenarYogunlugu, a.sisBaslangici, QualitySettings.lodBias, kam.farClipPlane, a.gunes.transform.rotation);
            try
            {
                var yer = new Vector3(60, 3500, -3500); a.gunes.transform.rotation = Quaternion.Euler(38, 12, 0); kam.transform.position = yer; a.sisYogunlugu = 0.00001f; a.sisBaslangici = 4500; a.kenarYogunlugu = 0; a.Uygula(); QualitySettings.lodBias = 12; kam.farClipPlane = 16000;
                Gizle(); await Cek("Acilis_Dunya", yer, new Vector3(60, 0, -60), 53, bekle: 2.5f);
            }
            finally { (a.sisYogunlugu, a.kenarYogunlugu, a.sisBaslangici) = (eski.Item1, eski.Item2, eski.Item3); a.Uygula(); QualitySettings.lodBias = eski.Item4; kam.farClipPlane = eski.Item5; a.gunes.transform.rotation = eski.Item6; }
        },
        ["Acilis_Sabah"] = async () =>
        {
            var yer = storkyEvi + new Vector3(-95, 46, -120); var hedef = storkyEvi + new Vector3(60, 2, 10); await Git(yer); Zaman(GunSaati.Vakit.Safak, new Vector3(0.75f, 0.42f, -0.35f).normalized);
            await Cek("Acilis_Sabah", yer, hedef, 52, bekle: 2f);
        },
        ["Acilis_01"] = async () =>
        {
            var bel = Bul("BelediyeBinasi02", new Vector3(2100, 0, 0)).position; var yer = bel + new Vector3(-215, 24, -95); var hedef = bel + new Vector3(-40, 14, 0); var yon = (hedef - yer).normalized;
            await Git(yer); await Bekle(1.5f); Gece(Quaternion.LookRotation(yon) * Quaternion.Euler(-17, 19, 0) * Vector3.forward);
            await Cek("Acilis_01", yer, hedef + Vector3.up * 6, 36);
        },
        ["Acilis_02"] = async () =>
        {
            var ev = Bul("VillaEv02_Pembe", new Vector3(2795, 18, -119)); var on = ev.forward; var yer = ev.position + on * 21 + ev.right * 7 + Vector3.up * 3.2f; var hedef = ev.position + Vector3.up * 4.2f;
            await Git(yer); Gece((on * 0.5f + ev.right * 0.6f + Vector3.up * 0.6f).normalized); await Cek("Acilis_02", yer, hedef, 34);
        },
        ["Acilis_03"] = async () => await CocukOdasi("Acilis_03"),
        ["Acilis_04"] = async () => await CocukOdasi("Acilis_04"),
        ["Acilis_05"] = async () => await CocukOdasi("Acilis_05"),
        ["Acilis_06"] = async () => await CocukOdasi("Acilis_06"),
        ["Acilis_07"] = async () => await CocukOdasi("Acilis_07"),
        ["Acilis_08"] = async () => await CocukOdasi("Acilis_08"),
        ["Acilis_09"] = async () => await CocukOdasi("Acilis_09"),
        ["Acilis_10"] = async () => await CocukOdasi("Acilis_10"),
        ["Son4_01"] = async () => await CocukOdasi("Son4_01"),
        ["Son4_02"] = async () => await CocukOdasi("Son4_02"),
        ["Son4_03"] = async () =>
        {
            var kule = Bul("CanKulesi", new Vector3(2100, 0, 200)).position; var yon = new Vector3(-0.8f, 0, 0.6f).normalized; var yer = kule - yon * 60 + Vector3.up * 34;
            await Git(yer); var ay = Quaternion.LookRotation(yon) * Quaternion.Euler(-11, 13, 0) * Vector3.forward; Gece(ay);
            var s = PatronStorky(yer + ay * 6.4f + Vector3.down * 0.55f, Quaternion.LookRotation(yon).eulerAngles.y + 78, "Suzulme", 0.4f, 4); s.transform.rotation *= Quaternion.Euler(0, 0, -14);
            await Cek("Son4_03", yer, yer + yon * 50 + Vector3.up * 4, 36);
        },
        ["Emzik_01"] = async () =>
        {
            var yer = fabrika + new Vector3(-48, 26, -92); var hedef = fabrika + new Vector3(6, 6, 0); await Git(yer); Gece((Quaternion.LookRotation(hedef - yer) * Quaternion.Euler(-13, 20, 0) * Vector3.forward).normalized); await Cek("Emzik_01", yer, hedef + Vector3.up * 8, 42, bekle: 2f);
        },
        ["Emzik_02"] = async () =>
        {
            GeceGok(); await Bekle(0.3f); await Fabrika(); Kur(kutular, 270); Yigin(P(1.35f, -0.4f)); Yigin(P(-1.45f, -0.7f)); var e = Kisi("Edna01", P(0, 0), B(10), "Bekleme", 0.4f); GozKis(e, 0.5f); Egil(e, "Boyun1", Vector3.right, 8); Egil(e, "Bas", Vector3.right, 2); Egil(e, "Bas", Vector3.forward, 20); GagaAc(e, 16); KundakKoy(P(0.62f, 0.25f), B(20), 1.0f, 2);
            await Cek("Emzik_02", P(0.1f, 2.0f, 0.95f), P(0.05f, 0, 0.72f), 44); await Disari();
        },
        ["Emzik_03"] = async () =>
        {
            Kur(Zemin(avlu), 132); await Git(P(0, 4, 2)); Gece(Gokte(30, 140)); var e = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Yerlesim/Emzik01.prefab"), P(-0.05f, 0.70f, 0.22f), Quaternion.Euler(0, B(24), 0)); gecici.Add(e); foreach (var m in e.GetComponentsInChildren<MonoBehaviour>()) m.enabled = false; foreach (var c in e.GetComponentsInChildren<Collider>()) c.enabled = false;
            var b = e.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((p, q) => { p.Encapsulate(q); return p; }); e.transform.localScale *= 0.42f / Mathf.Max(b.size.x, b.size.y, b.size.z); var s = Storky(P(0.10f, -0.55f), B(6), "Bekleme", 0.3f, true); Egil(s, "Boyun1", Vector3.right, 26); Egil(s, "Bas", Vector3.right, 22); Fener(P(-0.5f, 1.3f, 1.2f), 0.9f);
            await Cek("Emzik_03", P(0.05f, 2.5f, 0.80f), P(0.02f, 0, 0.56f), 42);
        },
        ["Acilis_11"] = async () =>
        {
            var kule = Bul("CanKulesi", new Vector3(2100, 0, 200)).position; var yon = new Vector3(-0.8f, 0, 0.6f).normalized; var yer = kule - yon * 60 + Vector3.up * 34;
            await Git(yer); var ay = Quaternion.LookRotation(yon) * Quaternion.Euler(-13, -6, 0) * Vector3.forward; Gece(ay);
            var s = Storky(yer + ay * 5.4f + Vector3.down * 0.62f, Quaternion.LookRotation(yon).eulerAngles.y - 90, "Suzulme", 0.4f, false, true); s.transform.rotation *= Quaternion.Euler(0, 0, 14);
            await Cek("Acilis_11", yer, yer + yon * 50 + Vector3.up * 4, 38);
        },
        ["Acilis_12"] = async () =>
        {
            var hedef = Bul("DenizFeneri", new Vector3(-2300, 0, 0)).position; var yer = new Vector3(-1450, 24, hedef.z - 60); var yon = (hedef - yer).normalized;
            await Git(yer); Gece(Quaternion.LookRotation(yon) * Quaternion.Euler(-14, 13, 0) * Vector3.forward);
            var s = Storky(yer + yon * 4.6f + Vector3.down * 1.25f + Vector3.Cross(Vector3.up, yon) * -0.7f, Quaternion.LookRotation(yon).eulerAngles.y + 14, "Suzulme", 0.5f, false, true); s.transform.rotation *= Quaternion.Euler(0, 0, -12);
            await Cek("Acilis_12", yer, yer + yon * 50 + Vector3.up * 1f, 44);
        },
        ["Acilis_13"] = async () =>
        {
            var yer = fabrika + new Vector3(34, 9, -62); var hedef = fabrika + new Vector3(4, 13, 10);
            await Git(yer); Gece(new Vector3(0.5f, 0.5f, -0.6f).normalized); await Cek("Acilis_13", yer, hedef, 46, bekle: 2f);
        },
        ["Acilis_14"] = async () =>
        {
            GeceGok(); await Bekle(0.3f); await Fabrika();
            foreach (var (x, z, y, ad) in new[] { (2.2f, 2.5f, 180f, "LeylekIsci01"), (5.4f, 2.5f, 180f, "LeylekIsci03"), (8.8f, 2.5f, 180f, "LeylekIsci04"), (3.8f, -0.5f, 0f, "LeylekIsci06") }) Kisi(ad, new Vector3(x, 200, z), y, "Calisma", x % 1.9f);
            await Cek("Acilis_14", new Vector3(12.6f, 202.5f, 4.2f), new Vector3(3.4f, 200.7f, 0.9f), 48); await Disari();
        },
        ["Acilis_15"] = async () =>
        {
            var kule = Bul("KalkisKulesi01 (", new Vector3(-2525, 32, 32)).position; var yer = kule + new Vector3(24, 3, 30); await Git(yer); var hedef = kule + Vector3.up * 21; var ileri = (hedef - yer).normalized; var sag = Vector3.Cross(Vector3.up, ileri).normalized; var yukari = Vector3.Cross(ileri, sag);
            Gece(Quaternion.LookRotation(ileri) * Quaternion.Euler(-4, -19, 0) * Vector3.forward);
            int n = 0; foreach (var (x, y, z, yon) in new[] { (-1.55f, -0.75f, 3.9f, 150f), (1.5f, -0.95f, 3.6f, 215f), (-4.6f, 0.4f, 9.5f, 150f), (4.9f, 0.2f, 10f, 215f), (-5.6f, 2.6f, 17f, 160f), (6.8f, 3.4f, 18f, 205f), (1.4f, -2.2f, 14f, 190f), (-9f, 0.6f, 26f, 150f), (11f, 0.4f, 28f, 220f), (-1.5f, -1.2f, 22f, 175f) }) { var s = Storky(yer + ileri * z + sag * x + yukari * y, yon, "KanatVurus", 0.07f * ++n % 0.55f, true, true); s.transform.rotation *= Quaternion.Euler(-18, 0, x > 0 ? -12 : 12); }
            await Cek("Acilis_15", yer, hedef, 50);
        },
        ["Acilis_16"] = async () =>
        {
            var cit = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(x => x.name.StartsWith("CitAhsap01") && x.GetComponentInChildren<Renderer>() != null).OrderBy(x => (x.position - storkyEvi - new Vector3(-8, 0, 1)).sqrMagnitude).First(); var ust = cit.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((p, q) => { p.Encapsulate(q); return p; }); var h = new Vector3(ust.center.x, ust.max.y - 0.03f, ust.center.z);
            var yer = h + new Vector3(-1.35f, 0.62f, 1.15f); await Git(yer); var g = Koy(karakterler + "Horoz01.prefab", h, 300);
            await Cek("Acilis_16", yer, h + new Vector3(0.75f, 0.62f, 0.05f), 52);
        },
        ["Acilis_17"] = async () => await Ev("Acilis_17"),
        ["Acilis_18"] = async () => await Ev("Acilis_18"),
        ["Acilis_19"] = async () => await Ev("Acilis_19"),
        ["Acilis_20"] = async () => await Ev("Acilis_20"),
        ["Acilis_21"] = async () => await Ev("Acilis_21"),
        ["Acilis_22"] = async () => await Ev("Acilis_22"),
        ["Acilis_23"] = async () => await Ev("Acilis_23"),
        ["Acilis_24"] = async () => await Ev("Acilis_24"),
        // Gece ve Görev 3
        ["Gece_01"] = async () =>
        {
            Kur(Zemin(avlu), 132); await Git(P(0, 4, 2)); Gece(Gokte(16, 14)); Storky(P(1.0f, 0), B(168), "Bekleme", 0.3f, true); Fener(P(-1.5f, 1, 2.2f), 0.7f, 9);
            await Cek("Gece_01", P(-0.4f, 2.9f, 1.15f), P(0.6f, -20, 3.4f), 44);
        },
        ["Gece_02"] = async () =>
        {
            Kur(Zemin(avlu), 132); await Git(P(0, 4, 2)); Gece(Gokte(30, 130)); KundakKoy(P(-0.42f, 0), B(60), 1.25f); var s = Storky(P(0.62f, 0), B(-82), "Bekleme", 0.3f, true); Egil(s, "Boyun1", Vector3.right, 34); Egil(s, "Bas", Vector3.right, 20); Fener(P(0, 1.2f, 1.6f), 0.9f);
            await Cek("Gece_02", P(0.1f, 2.4f, 0.50f), P(0.12f, 0, 0.55f), 48);
        },
        ["M3a_01"] = async () =>
        {
            var kule = Bul("KalkisKulesi01 (", new Vector3(-2525, 32, 32)).position; Kur(kule, 52); var yer = P(0, 34, 3); await Git(yer); Gece(Gokte(24, 17));
            int n = 0; foreach (var (x, z, y, d) in new[] { (-2.2f, 27f, 5.4f, 150f), (2.6f, 22f, 8.4f, 120f), (-1.2f, 14f, 13f, 140f), (6.5f, 8f, 16f, 110f), (11f, -4f, 21f, 120f) }) { var s = Storky(P(x, z, y), B(d), "KanatVurus", 0.09f * ++n % 0.55f, true, true); s.transform.rotation *= Quaternion.Euler(-16, 0, 8); }
            await Cek("M3a_01", yer, P(1, 0, 13), 50);
        },
        ["M3a_02"] = async () =>
        {
            Kur(Zemin(avlu), 132); await Git(P(0, 4, 2)); Gece(Gokte(30, 140)); KundakKoy(P(0.05f, 0.42f), B(20), 1.2f); var s = Storky(P(-0.05f, -0.45f), B(6), "Bekleme", 0.3f, true); Egil(s, "Boyun1", Vector3.right, 20); Egil(s, "Bas", Vector3.right, 24); GozKis(s, 0.25f); Fener(P(-0.8f, 1.2f, 1.5f), 0.9f);
            await Cek("M3a_02", P(0.35f, 1.85f, 0.42f), P(0.0f, 0, 0.50f), 42);
        },
        ["M3a_03"] = async () =>
        {
            var h = new Vector3(2891.5f, 15.8f, -200.5f); await Git(h + Vector3.up * 8); Kur(h, AcikYon(h, 13, 4)); Gece(Gokte(28, 120)); Fener(P(0, 1.5f, 2.4f), 1.1f, 11);
            await Cek("M3a_03", P(3.2f, 13.5f, 5.2f), P(0, 0, 1.2f), 46, bekle: 1.4f);
        },
        ["M3a_04"] = async () =>
        {
            Kur(new Vector3(1000, 46, 60), 270); await Git(P(0, 0)); Gece(Gokte(13, 15)); var s = Storky(P(-1.15f, -4.8f, -0.85f), B(168), "Suzulme", 0.4f, true, true); s.transform.rotation *= Quaternion.Euler(0, 0, -10);
            await Cek("M3a_04", P(0, 0), P(0, -60, -2.5f), 40, bekle: 2f);
        },
        ["M3a_05"] = async () =>
        {
            Kur(Zemin(avlu), 132); await Git(P(0, 4, 2)); Gece(Gokte(30, 140)); var s = Storky(P(0, 0), B(14), "Donakalma", 1.2f, true); GagaAc(s, 6); Fener(P(-0.8f, 1.3f, 1.4f), 0.9f);
            await Cek("M3a_05", P(0.05f, 1.25f, 0.92f), P(0.0f, 0, 0.88f), 40);
        },
        ["M3b_01"] = async () =>
        {
            var k = new Vector3(2889.4f, 15.5f, -200.6f); await Git(k + Vector3.up * 6); Kur(k, AcikYon(k, 5, 1)); Sakla("HamakBaba01", new Vector3(2893.7f, 16.3f, -200.4f)); Gece(Gokte(35, 130)); Fener(P(0.2f, 0.4f, 2.1f), 1.1f);
            var b = Kisi("HamakBaba01", P(-0.55f, -0.35f), B(52), "Bekleme", 0.4f); AgizAc(b, 1.8f); Egil(b, "Omurga", Vector3.right, 16); Egil(b, "Bas", Vector3.right, 24); KundakKoy(P(0.62f, 0.35f), B(-40), 1.2f);
            await Cek("M3b_01", P(0.75f, 3.1f, 1.0f), P(0.0f, 0, 0.84f), 42);
        },
        ["M3b_02"] = async () =>
        {
            var k = new Vector3(2889.4f, 15.5f, -200.6f); await Git(k + Vector3.up * 6); Kur(k, AcikYon(k, 5, 1)); Sakla("HamakBaba01", new Vector3(2893.7f, 16.3f, -200.4f)); Gece(Gokte(35, 130)); Fener(P(0.3f, 0.8f, 2.0f), 1.2f);
            var b = Kucak("HamakBaba01", P(0, 0), B(12), false); AgizAc(b, 1.4f); Egil(b, "Bas", Vector3.up, 34); await Cek("M3b_02", P(0.25f, 2.3f, 1.35f), P(-0.12f, 0, 1.28f), 40);
        },
        // Görev 4
        ["M4_01"] = async () =>
        {
            Kur(Zemin(new Vector3(1340, 8, 120)), 250); await Git(P(0, 4, 3)); Gece(Gokte(32, 38)); Fener(P(-0.6f, 1.6f, 1.5f), 0.8f);
            var r = Kisi("RakipKurye01", P(-0.35f, 0.3f), B(24), "Bekleme", 0.7f); GagaAc(r, 20); Egil(r, "Omurga1", Vector3.right, 16); Egil(r, "Bas", Vector3.right, 10); KundakKoy(P(0.35f, 0.75f), B(-20));
            var s = Storky(P(0.95f, -1.7f, 0.55f), B(-14), "KanatVurus", 0.12f, true); s.transform.rotation *= Quaternion.Euler(-14, 0, 0);
            await Cek("M4_01", P(-0.2f, 2.9f, 0.62f), P(0.1f, 0, 0.86f), 46);
        },
        ["M4_02"] = async () =>
        {
            Kur(Zemin(new Vector3(1340, 8, 120)), 250); await Git(P(0, 4, 3)); Gece(Gokte(30, 145)); Fener(P(0, 1.3f, 1.7f), 0.8f);
            var s = Storky(P(-0.50f, 0), B(88), "Bekleme", 0.3f, true); s.transform.rotation *= Quaternion.Euler(12, 0, 0); GagaAc(s, 24); var r = Kisi("RakipKurye01", P(0.46f, 0), B(-88), "Bekleme", 0.7f); r.transform.rotation *= Quaternion.Euler(-10, 0, 0); GagaAc(r, 20);
            await Cek("M4_02", P(0, 2.2f, 0.90f), P(0, 0, 0.82f), 26);
        },
        ["M4_03"] = async () =>
        {
            Kur(Zemin(new Vector3(1340, 8, 120)), 250); await Git(P(0, 4, 3)); Gece(Gokte(30, 145)); Fener(P(-0.5f, 1.3f, 1.4f), 0.9f); var r = Kisi("RakipKurye01", P(0, 0), B(-16), "Donakalma", 1.2f); GagaAc(r, 7); Egil(r, "Bas", Vector3.forward, 9);
            await Cek("M4_03", P(0.02f, 1.1f, 0.98f), P(0, 0, 0.90f), 42);
        },
        ["M4_04"] = async () =>
        {
            Kur(Zemin(new Vector3(1340, 8, 120)), 250); await Git(P(0, 4, 3)); Gece(Gokte(30, 145)); Fener(P(0, 1.4f, 1.8f), 0.9f); var s = Storky(P(-0.35f, 0), B(58), "Konusma", 0.7f, true); GagaAc(s, 26); Egil(s, "Boyun1", Vector3.right, 10); var r = Kisi("RakipKurye01", P(1.05f, 0.15f), B(-60), "Donakalma", 1.2f); Egil(r, "Boyun1", Vector3.right, 22); Egil(r, "Bas", Vector3.right, -8);
            await Cek("M4_04", P(0.25f, 2.3f, 0.95f), P(0.22f, 0, 1.04f), 38);
        },
        ["M4_05"] = async () =>
        {
            Kur(Zemin(new Vector3(1340, 8, 120)), 250); await Git(P(0, 4, 3)); Gece(Gokte(17, 12)); Fener(P(0, 1.2f, 1.6f), 0.9f, 9); KundakKoy(P(0.62f, 0.5f), B(-20), 1.15f); Storky(P(-0.85f, 0.35f), B(160), "Bekleme", 0.3f, true);
            var r = Kisi("RakipKurye01", P(0.55f, -2.3f, 1.35f), B(158), "KanatVurus", 0.10f); r.transform.rotation *= Quaternion.Euler(-12, 0, 14); GagaAc(r, 22); var z = new System.Random(4); for (int i = 0; i < 12; i++) Tuy(P(0.1f + 1.5f * (float)z.NextDouble(), -1.4f + 1.2f * (float)z.NextDouble(), 0.5f + 1.3f * (float)z.NextDouble()), Quaternion.Euler(360 * (float)z.NextDouble(), 360 * (float)z.NextDouble(), 0), 0.8f, new Color(1f, 0.50f, 0.12f));
            await Cek("M4_05", P(0, 2.9f, 0.85f), P(0.05f, 0, 0.98f), 48);
        },
        ["M1_01"] = async () =>
        {
            await Fabrika(); var o = new Vector3(4, 200, 9);
            var j = Kisi("Janice01", o, 130, "Konusma", 0.7f); GagaAc(j); Storky(o + new Vector3(1.6f, 0, -0.5f), 285, "Bekleme", 0.3f); Kisi("Omar01", o + new Vector3(2.6f, 0, 0.9f), 240, "Bekleme", 0.6f);
            await Cek("M1_01", o + new Vector3(1.25f, 1.15f, -2.7f), o + new Vector3(0.85f, 0.72f, 0), 44); await Disari();
        },
        ["M1_02"] = async () =>
        {
            await Fabrika(); var o = new Vector3(4, 200, 9);
            var j = Kisi("Janice01", o, 100, "Konusma", 0.6f); GagaAc(j, 16); GozKis(j, 0.22f); var m = Kisi("Omar01", o + new Vector3(1.35f, 0, 0.15f), 215, "Donakalma", 1.2f);
            await Cek("M1_02", o + new Vector3(0.95f, 1.2f, -2.2f), o + new Vector3(0.75f, 0.8f, 0), 42); await Disari();
        },
        ["M1_03"] = async () =>
        {
            await Fabrika(); var o = new Vector3(4, 200, 9);
            var s = Storky(o, 180, "Bekleme", 0.3f); Egil(s, "Bas", Vector3.up, 26); GozKis(s, 0.2f);
            await Cek("M1_03", o + new Vector3(0.1f, 1.05f, -1.35f), o + new Vector3(0.05f, 0.86f, 0), 40); await Disari();
        },
        ["M1_04"] = async () =>
        {
            await Fabrika(); var o = new Vector3(6, 200, 5.2f);
            var j = Kisi("Janice01", o, 250, "Yurume", 0.2f); GagaAc(j, 16); Egil(j, "Bas", Vector3.up, -40); Storky(o + new Vector3(1.7f, 0, 0.75f), 250, "Yurume", 0.55f);
            await Cek("M1_04", o + new Vector3(0.1f, 1.15f, 3.7f), o + new Vector3(0.75f, 0.82f, 0.3f), 34); await Disari();
        },
        ["M1_05"] = async () =>
        {
            await Fabrika(); Kisi("LeylekIsci03", new Vector3(3.2f, 200, 2.4f), 180, "Calisma", 0.7f); Kisi("LeylekIsci01", new Vector3(6.2f, 200, 2.4f), 180, "Calisma", 1.4f);
            await Cek("M1_05", new Vector3(8.6f, 201.75f, 0.1f), new Vector3(3.6f, 200.85f, 1.15f), 46); await Disari();
        },
        ["M1_06"] = async () =>
        {
            await Fabrika(); var y = Bul("Kundaklar3", new Vector3(5, 200, 1)).GetComponentsInChildren<Renderer>().Where(r => r.enabled).Select(r => r.bounds.center).DefaultIfEmpty(new Vector3(5, 200.95f, 1)).OrderBy(c => Mathf.Abs(c.x - 5)).First();
            var s = Storky(new Vector3(y.x + 0.1f, 200, y.z + 0.98f), 184, "Bekleme", 0.2f); Egil(s, "Boyun1", Vector3.right, 24); Egil(s, "Bas", Vector3.right, 12);
            await Cek("M1_06", new Vector3(y.x + 1.75f, 201.35f, y.z + 0.95f), new Vector3(y.x + 0.05f, 200.95f, y.z + 0.38f), 44); await Disari();
        },
        ["M1_07"] = async () =>
        {
            await Fabrika(); var b = Bul("KusBank01", new Vector3(-4.5f, 200, 12.4f)).position;
            var j = Kisi("Janice01", b + new Vector3(1.0f, 0, -1.5f), 200, "Konusma", 1.2f); GagaAc(j, 16); var i = Kisi("LeylekIsci01", b + new Vector3(-0.3f, 0.03f, -0.07f), 180, "Oturma", 2f); GozKis(i, 0.5f); Storky(b + new Vector3(2.1f, 0, -1.2f), 240, "Bekleme", 0.8f);
            await Cek("M1_07", b + new Vector3(0.85f, 1.25f, -4.3f), b + new Vector3(0.95f, 0.75f, -0.8f), 41); await Disari();
        },
        ["M1_08"] = async () =>
        {
            // Fabrikanın kapısından avluya çıkarlar
            var (kapi, disa) = FabrikaKapisi(); await Git(kapi + disa * 3 + Vector3.up * 2); Zaman(GunSaati.Vakit.Gunduz, (disa + Vector3.up * 0.9f + Vector3.Cross(Vector3.up, disa) * 0.5f).normalized); var y = Quaternion.LookRotation(disa).eulerAngles.y; var yana = Vector3.Cross(Vector3.up, disa);
            var j = Kisi("Janice01", Yer(kapi + disa * 2.2f - yana * 0.45f), y - 12, "Yurume", 0.2f); GagaAc(j, 16); Egil(j, "Bas", Vector3.up, 26); Storky(Yer(kapi + disa * 1.1f + yana * 0.55f), y + 6, "Yurume", 0.55f);
            await Cek("M1_08", Yer(kapi + disa * 5.4f + yana * 1.1f) + Vector3.up * 0.75f, kapi + disa * 1.2f + Vector3.up * 0.95f, 44);
        },
        ["M1_09"] = async () =>
        {
            // Arkalarından, uzun mercekle: kapının önünden Kalkış Kulesi
            var kule = Bul("KalkisKulesi01 (", new Vector3(-2525, 32, 32)).position; var o = KuleyeBakis(kule); var d = kule - o; d.y = 0; d.Normalize(); var yana = Vector3.Cross(Vector3.up, d); float y = Quaternion.LookRotation(d).eulerAngles.y; await Git(o + Vector3.up * 2); Zaman(GunSaati.Vakit.Gunduz);
            var j = Kisi("Janice01", Yer(o - yana * 0.95f), y + 34, "Konusma", 0.9f); GagaAc(j, 16); var s = Storky(Yer(o - yana * 0.05f + d * 0.2f), y + 6, "Bekleme", 0.4f); Egil(s, "Boyun1", Vector3.right, -6);
            await Cek("M1_09", o - d * 6.2f + yana * 0.5f + Vector3.up * 0.55f, kule + Vector3.up * -2f, 13.5f);
        },
        ["M1_13"] = async () =>
        {
            // Geri dönerler: kapının önünde
            var (kapi, disa) = FabrikaKapisi(); await Git(kapi + disa * 3 + Vector3.up * 2); Zaman(GunSaati.Vakit.Gunduz, (disa + Vector3.up * 0.9f + Vector3.Cross(Vector3.up, disa) * 0.5f).normalized); float y = Quaternion.LookRotation(-disa).eulerAngles.y; var yana = Vector3.Cross(Vector3.up, disa);
            var j = Kisi("Janice01", Yer(kapi + disa * 1.5f + yana * 0.35f), y - 118, "Konusma", 0.6f); GagaAc(j, 14); GozKis(j, 0.18f); var s = Storky(Yer(kapi + disa * 2.1f - yana * 0.75f), y + 48, "Bekleme", 0.5f); Egil(s, "Bas", Vector3.forward, 8);
            await Cek("M1_13", Yer(kapi + disa * 4.6f + yana * 0.2f) + Vector3.up * 1.1f, kapi + disa * 1.5f - yana * 0.1f + Vector3.up * 0.80f, 40);
        },
        ["M1_10"] = async () =>
        {
            await Fabrika(); var o = new Vector3(8, 200, 9);
            var j = Kisi("Janice01", o, 105, "Bekleme", 0.5f); GagaAc(j, 8); SapkaTut(j, new Vector3(0.04f, -0.05f, 0)); Storky(o + new Vector3(1.55f, 0, -0.2f), 280, "Bekleme", 1.1f);
            await Cek("M1_10", o + new Vector3(0.95f, 1.15f, -2.35f), o + new Vector3(0.8f, 0.78f, 0), 42); await Disari();
        },
        ["M1_11"] = async () =>
        {
            await Fabrika(); var o = new Vector3(8, 200, 9);
            var s = Storky(o, 176, "Bekleme", 0.2f, true); GozKis(s, 0.25f);
            await Cek("M1_11", o + new Vector3(0.02f, 1.02f, -1.3f), o + new Vector3(0, 0.92f, 0), 40); await Disari();
        },
        ["M1_12"] = async () =>
        {
            await Fabrika(); var o = new Vector3(18.1f, 202.8f, -9.1f);
            var j = Kisi("Janice01", o, 250, "Konusma", 0.7f); GagaAc(j, 16);
            await Cek("M1_12", o + new Vector3(-1.75f, 1.35f, 0.15f), o + new Vector3(0.75f, 0.72f, -0.55f), 48); await Disari();
        },
        // Görev 5
        ["M5_01"] = async () =>
        {
            await Fabrika(); Kur(kutular, 270); var m = Kisi("Omar01", P(-0.80f, 0.1f), B(48), "Konusma", 0.7f); GagaAc(m, 18); Storky(P(0.05f, -0.15f), B(-8), "Bekleme", 0.3f, true); var j = Kisi("Janice01", P(0.90f, 0), B(-34), "Bekleme", 0.5f); GagaAc(j, 30); GozKis(j, 0.5f); Egil(j, "Omurga1", Vector3.right, -6); Egil(j, "Bas", Vector3.right, -5);
            await Cek("M5_01", P(0.1f, 2.35f, 0.95f), P(0.05f, 0, 0.88f), 42); await Disari();
        },
        ["M5_02"] = async () =>
        {
            await Fabrika(); Kur(kutular, 270); var s = Storky(P(0, 0.2f), B(10), "Bekleme", 0.3f, true); GozKis(s, 0.16f); GagaAc(s, 7); await Cek("M5_02", P(-0.10f, 1.6f, 0.95f), P(-0.14f, 0, 1.04f), 40); await Disari();
        },
        ["M5_03"] = async () =>
        {
            await Fabrika(); Kur(kutular, 270); var m = Kisi("Janice01", P(0, 0.2f), B(-18), "Donakalma", 1.2f); GagaAc(m, 14); Egil(m, "Bas", Vector3.right, 10); Egil(m, "Bas", Vector3.forward, -9); await Cek("M5_03", P(0.15f, 1.65f, 0.98f), P(0.20f, 0, 1.04f), 40); await Disari();
        },
        ["M5_04"] = async () =>
        {
            await Fabrika(); Kur(kutular, 270); Kisi("Omar01", P(-0.88f, 0), B(62), "Bekleme", 0.6f); var s = Storky(P(0.02f, -0.12f), B(6), "Konusma", 0.6f, true); GagaAc(s, 14); Kisi("Janice01", P(0.92f, 0), B(-58), "Bekleme", 1.1f);
            await Cek("M5_04", P(0.1f, 2.5f, 1.0f), P(0, 0, 0.80f), 40); await Disari();
        },
        ["M5_05"] = async () =>
        {
            await Fabrika(); Kur(kutular, 270); var u = new Vector3(16.46f, 201.41f, 9.86f); foreach (var a in new[] { -0.13f, 0.13f }) for (int i = 0; i < 4; i++) { var g = Isik(PrimitiveType.Sphere, u + new Vector3(-0.015f, 0.0f, a + (i - 1.5f) * 0.032f), new Vector3(0.07f, 0.034f, 0.03f), new Color(0.96f, 0.74f, 0.58f)); g.transform.rotation = Quaternion.Euler(0, 0, 38); }
            Kisi("ParkCocuk01", new Vector3(16.98f, 200.38f, 9.86f), 270, "Bekleme", 0.3f); await Cek("M5_05", u + new Vector3(-1.75f, 0.30f, -0.55f), u + new Vector3(0, -0.10f, -0.05f), 42, -4); await Disari();
        },
        ["M5_06"] = async () =>
        {
            await Fabrika(); Kur(kutular, 270); int n = 0; foreach (var (ad, x, d) in new[] { ("Omar01", -0.95f, 166f), ("", 0.02f, 182f), ("Janice01", 0.95f, 196f) }) { var g = ad == "" ? Storky(P(x, 0), B(d), "Donakalma", 1.2f, true) : Kisi(ad, P(x, 0), B(d), "Donakalma", 1.2f + 0.3f * n++); }
            await Cek("M5_06", P(0, 2.6f, 1.05f), P(0, -3, 0.72f), 28); await Disari();
        },
        ["M5_07"] = async () =>
        {
            await Fabrika(); Kur(kutular, 270); var t = Kisi("ParkCocuk01", new Vector3(16.95f, 201.40f, 9.9f), B(0), "Bekleme", 0.3f); AgizAc(t, 2.4f); Egil(t, "UstKol_L", Vector3.forward, -118); Egil(t, "UstKol_R", Vector3.forward, 118); Lamba(new Vector3(14.8f, 203.2f, 9.9f), lambaRengi, 2.2f, 5f);
            Kisi("Omar01", P(-1.5f, 0.35f), B(160), "Donakalma", 1.2f); Storky(P(0.95f, 0.55f), B(196), "Donakalma", 1.4f, true); Kisi("Janice01", P(1.75f, 0.2f), B(205), "Donakalma", 1.0f);
            await Cek("M5_07", P(0, 2.4f, 0.95f), P(0, -2.2f, 1.42f), 31); await Disari();
        },
        ["M5_08"] = async () => await Saskin("M5_08", "", 0),
        ["M5_09"] = async () => await Saskin("M5_09", "Janice01", -6),
        ["M5_10"] = async () => await Saskin("M5_10", "Omar01", 8),
        ["M5_11"] = async () =>
        {
            // Baret Timmy'nin başına iner: arkada patlama ışınları
            Kur(new Vector3(-2478, 900, 249), 0); await Git(P(0, 0)); Zaman(GunSaati.Vakit.Gunduz, Gokte(40, 150)); Isik(PrimitiveType.Cube, P(0, -6), new Vector3(30, 16, 0.1f), new Color(0.88f, 0.22f, 0.13f));
            for (int i = 0; i < 28; i++) { float u = i % 2 == 0 ? 5.6f : 3.4f; var d = Quaternion.Euler(0, yon, i * 360f / 28 + 4); Isik(PrimitiveType.Cube, P(0.55f, -5.6f - 0.01f * i) + d * Vector3.up * u * 0.5f, new Vector3(i % 2 == 0 ? 0.55f : 0.42f, u, 0.02f), i % 2 == 0 ? new Color(1f, 0.80f, 0.16f) : new Color(1f, 0.55f, 0.10f)).transform.rotation = d; }
            Isik(PrimitiveType.Sphere, P(0.55f, -5.0f), new Vector3(3.0f, 2.4f, 0.1f), new Color(1f, 0.96f, 0.80f));
            var k = Kisi("ParkCocuk01", P(0.36f, -1.62f, -1.06f), B(-10), "Donakalma", 0.6f); KapakIndir(k, 105); AgizAc(k, 1.8f); Egil(k, "Bas", Vector3.right, 12); var bas = Kemik(k, "Bas").position; OmarKaski(bas + new Vector3(0, 0.36f, 0.02f), Quaternion.Euler(-14, B(-10) + 24, -20), 2.1f);
            for (int i = 0; i < 7; i++) { var d = Quaternion.Euler(0, 0, -78 + i * 26); Sus(new[] { bas + Vector3.up * 0.30f + d * Vector3.up * 0.42f, bas + Vector3.up * 0.30f + d * Vector3.up * (i % 2 == 0 ? 0.66f : 0.56f) }, 0.028f, new Color(0.10f, 0.10f, 0.16f)); }
            await Cek("M5_11", P(0, 0), P(0, -5), 34);
        },
        ["M5_12"] = async () =>
        {
            await Fabrika(); Kur(new Vector3(12.6f, 200, 9), 270); Lamba(P(0, 0.2f, 0.4f), lambaRengi, 2.2f, 4f);
            foreach (var (ad, x, z, d) in new[] { ("Omar01", -0.62f, -0.75f, 38f), ("", 0.0f, -1.0f, 0f), ("Janice01", 0.62f, -0.75f, -38f) }) { var g = ad == "" ? Storky(P(x, z), B(d), "Bekleme", 0.4f, true) : ad == "Omar01" ? KasksizOmar(P(x, z), B(d), "Bekleme", 0.5f) : Kisi(ad, P(x, z), B(d), "Bekleme", 0.5f); Egil(g, "Boyun1", Vector3.right, 26); Egil(g, "Bas", Vector3.right, 26); if (ad == "Omar01") GagaAc(g, 16); }
            await Cek("M5_12", P(0, 0.42f, 0.14f), P(0, -0.80f, 0.95f), 62); await Disari();
        },
        ["M5_13"] = async () =>
        {
            await Fabrika(); Kur(kutular, 270); var s = Storky(P(-0.55f, 0), B(52), "Sevinc", 0.35f, true); GagaAc(s, 30); Egil(s, "Boyun1", Vector3.right, 14); var m = KasksizOmar(P(0.85f, 0.1f), B(-52), "Donakalma", 1.2f); m.transform.rotation *= Quaternion.Euler(-8, 0, 0); GagaAc(m, 14);
            await Cek("M5_13", P(0.05f, 2.8f, 0.95f), P(0.05f, 0, 1.05f), 42); await Disari();
        },
        ["M5_14"] = async () =>
        {
            await Fabrika(); Kur(kutular, 270); Kisi("ParkCocuk01", P(0.05f, 0.45f, 0.02f), B(90), "Yatma", 0.5f); var s = Storky(P(0.05f, -0.45f), B(0), "Bekleme", 0.3f, true); Egil(s, "Boyun1", Vector3.right, 20); Egil(s, "Bas", Vector3.right, 22); GagaAc(s, 14);
            await Cek("M5_14", P(0.30f, 2.9f, 1.05f), P(0.05f, 0, 0.78f), 46); await Disari();
        },
        ["M5_15"] = async () =>
        {
            await Fabrika(); Kur(kutular, 270); var j = Kisi("Janice01", P(-0.35f, 0), B(26), "Bekleme", 0.5f); GagaAc(j, 10); GozKis(j, 0.18f); // Gagasında katlanmış battaniyeler: Timmy'nin kundağının renkleri
            var u = Kemik(j, "Soket_Gaga").position + Vector3.down * 0.17f + j.transform.forward * 0.20f; int kat = 0;
            foreach (var renk in new[] { new Color(0.93f, 0.92f, 0.88f), new Color(0.50f, 0.72f, 0.93f), new Color(0.93f, 0.92f, 0.88f) }) { var d = Quaternion.Euler(0, B(26 + 5 * (kat - 1)), 0); var yer = u + Vector3.up * 0.055f * kat++; Isik(PrimitiveType.Cube, yer, new Vector3(0.34f, 0.046f, 0.24f), renk).transform.rotation = d; Isik(PrimitiveType.Cylinder, yer + d * Vector3.forward * 0.12f, new Vector3(0.046f, 0.17f, 0.046f), renk * 0.96f).transform.rotation = d * Quaternion.Euler(0, 0, 90); }
            Storky(P(0.95f, -0.1f), B(-42), "Donakalma", 1.2f, true); await Cek("M5_15", P(0.2f, 2.6f, 0.95f), P(0.15f, 0, 1.02f), 42); await Disari();
        },
        ["M5_16"] = async () =>
        {
            // Torba oyundakiyle aynıdır: olağan kundağın iki katı, kapalı
            Kur(Zemin(avlu), 132); await Git(P(0, 4, 2)); Gece(Gokte(30, 140)); Fener(P(0, 1.4f, 1.9f), 0.9f); KundakKoy(P(0.42f, 0.18f, 0), B(14), 2f, 1);
            var s = Storky(P(-0.72f, 0.0f), B(44), "Bekleme", 0.3f, true); Egil(s, "Boyun1", Vector3.right, 24); Egil(s, "Bas", Vector3.right, 14); GozKis(s, 0.26f); GagaAc(s, 8); await Cek("M5_16", P(0.15f, 2.7f, 0.95f), P(-0.10f, 0, 0.58f), 42);
        },
        // Meydan sergileri: Lucia'nın tabloları (son tablo "Storky'nin portresi") ve turist fotoğrafları
        ["Resimler"] = async () =>
        {
            Vector3 Tepe(float x, float z) => Physics.Raycast(new Vector3(x, 400, z), Vector3.down, out var h, 500, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.point : new Vector3(x, 0, z);
            var kule = new Vector3(2995, 0, 262); await Git(new Vector3(2700, 80, 60)); Zaman(GunSaati.Vakit.Gunduz, Gokte(40, 150)); kule = Tepe(kule.x, kule.z);
            var y1 = new Vector3(1990, 35, -150); await Git(y1); await Cek("Tablo01", y1, new Vector3(2250, 14, 10), 45, bekle: 1.5f);
            var y2 = new Vector3(2650, 70, 60); await Git(y2); await Cek("Tablo02", y2, kule + Vector3.down * 8, 32, bekle: 1.5f);
            var h3 = new Vector3(2600, 20, 20); var yn = h3 - kule; yn.y = 0; var y3 = kule + Vector3.up * 3 + yn.normalized * 7; await Git(y3); await Cek("Tablo03", y3, h3, 48, bekle: 1.5f);
            Kur(new Vector3(-2478, 400, 249), 0); await Git(P(0, 0)); var r = Kisi("Horoz01", P(0, 0), B(32), "Bekleme", 0.3f); var s = Kapsa(r); Isik(PrimitiveType.Cube, P(0, -3), new Vector3(20, 20, 0.1f), new Color(0.93f, 0.62f, 0.34f)); await Cek("Tablo04", s.center + Vector3.up * s.size.y * 0.25f + Vector3.forward * s.size.y * 1.9f, s.center + Vector3.up * s.size.y * 0.2f, 24, bekle: 0.3f);
            for (int i = 0; i < 3; i++)
            {
                await Git(new Vector3(2582, 16, 30)); Kur(Zemin(new Vector3(2582, 24, 26)), 180); for (int k = 0; k < 3; k++) Kisi("Halk00" + (k + 1), P((k - 1) * 1.0f, 0), B(0), "Selam", 0.5f + k * 0.2f);
                var u = Storky(P(i == 0 ? 1.1f : i == 1 ? -0.3f : 0.2f, i == 2 ? 0.9f : -1.2f, i == 0 ? 2.25f : i == 1 ? 2.35f : 0.75f), B(i == 2 ? -80 : 70), "Suzulme", 0.4f, true); u.transform.rotation *= Quaternion.Euler(-6, 0, i == 1 ? 55 : 12);
                await Cek("Foto0" + (i + 1), P(0.1f, 4.3f, 1.55f), P(0.05f, 0, 1.45f), 42, bekle: 1f); Topla();
            }
        },
        ["Kadro"] = async () =>
        {
            await Fabrika(); Kur(kutular, 270); int n = 0; foreach (var ad in new[] { "Yuruyen01", "Yuruyen04", "Yuruyen05", "Yuruyen06", "Yuruyen07", "Yuruyen08", "Sulayan01", "Supuren01", "KafeMusterisi01", "KafeMusterisi02", "KafeMusterisi03", "MayorRosa01" }) Kisi(ad, P(-3.3f + 0.6f * n++, 0), B(0), "Bekleme", 0.4f);
            await Cek("Kadro", P(0, 4.2f, 1.2f), P(0, 0, 0.95f), 30); await Disari();
        },
        ["M5c_01"] = async () => await CocukOdasi("M5c_01"),
        ["M5c_02"] = async () => await CocukOdasi("M5c_02"),
        ["M5b_01"] = async () => await CocukOdasi("M5b_01"),
        ["M5b_02"] = async () => await CocukOdasi("M5b_02"),
        ["M5b_03"] = async () => await CocukOdasi("M5b_03"),
        ["M5b_04"] = async () => await CocukOdasi("M5b_04"),
        // Görev 6
        ["M6a_01"] = async () =>
        {
            Kur(fabrika, 152); var yer = P(-6, 78, 9); var h = P(4, 0, 15); await Git(yer); Firtina(); foreach (var (x, z, y, o) in new[] { (-34f, -10f, 40f, 0.62f), (10f, -22f, 47f, 0.8f), (46f, -12f, 42f, 0.6f), (-8f, 14f, 50f, 0.5f) }) { var b = Esya("BulutCokBuyuk01", P(x, z, y), Quaternion.Euler(0, x * 3, 0), o); foreach (var r in b.GetComponentsInChildren<Renderer>()) { var m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.SetColor("_BaseColor", new Color(0.13f, 0.16f, 0.23f)); r.sharedMaterial = m; } }
            Sus(new[] { P(24, -30, 52), P(21, -30, 43), P(25.5f, -30, 39), P(21.5f, -30, 29), P(24.5f, -30, 26), P(22, -30, 14) }, 0.75f, new Color(1f, 0.97f, 0.72f)); Yagmur(yer, h); await Cek("M6a_01", yer, h, 42, bekle: 1.6f);
        },
        ["M6a_02"] = async () =>
        {
            GeceGok(); await Bekle(0.3f); await Fabrika(); Kur(new Vector3(2, 200, 11.9f), 180); int n = 0; foreach (var (ad, x) in new[] { ("LeylekIsci02", -2.4f), ("Leylek006", -1.45f), ("", -0.5f), ("Leylek014", 0.45f), ("Leylek021", 1.4f), ("Leylek033", 2.3f) }) { var g = ad == "" ? Storky(P(x, 0), B(184), "Bekleme", 0.5f, true) : Kisi(ad, P(x, 0.05f * n), B(176 + 5 * (n++ % 3)), "Bekleme", 0.4f * n); Egil(g, "Bas", Vector3.right, -12); }
            await Cek("M6a_02", P(0.2f, 4.0f, 1.0f), P(0, 0, 1.35f), 46); await Disari();
        },
        ["M6a_03"] = async () =>
        {
            GeceGok(); await Bekle(0.3f); await Fabrika(); Kur(new Vector3(2, 200, 11.9f), 180); int n = 0; foreach (var (ad, x) in new[] { ("LeylekIsci02", -1.5f), ("Leylek006", -0.55f), ("Leylek014", 0.45f), ("Leylek021", 1.4f) }) Kisi(ad, P(x, 0), B(140 + 25 * (n % 3)), "Bekleme", 0.4f * n++);
            var m = Kisi("Simone01", P(0.05f, 1.5f), B(-14), "Konusma", 0.8f); GagaAc(m, 16); await Cek("M6a_03", P(0.25f, 3.4f, 0.98f), P(0.05f, 0, 0.92f), 42); await Disari();
        },
        ["M6a_04"] = async () =>
        {
            Kur(new Vector3(-650, 0, -110), 250); var yer = P(0, 175, 8); await Git(yer); Gece(Gokte(20, 12)); Dalga(P(-13, 146), B(16), new Vector3(15, 7.5f, 7)); Dalga(P(17, 128), B(-14), new Vector3(20, 10, 9)); Dalga(P(-34, 106), B(20), new Vector3(24, 12, 10)); Dalga(P(6, 84), B(4), new Vector3(28, 14, 11)); Dalga(P(56, 80), B(-20), new Vector3(26, 13, 11));
            await Cek("M6a_04", yer, P(0, 0, 18), 50, bekle: 1.4f);
        },
        ["M6b_01"] = async () =>
        {
            await Fabrika(); Kur(new Vector3(4, 200, 9), 180); var s = Islak(P(0, 0), B(12)); GagaAc(s, 24); await Cek("M6b_01", P(-0.38f, 2.2f, 0.90f), P(-0.44f, 0, 0.84f), 44); await Disari();
        },
        ["M6b_02"] = async () =>
        {
            // Storky silkinir, su yana, Omar'ın üstüne savrulur
            await Fabrika(); Kur(new Vector3(4, 200, 9), 180); var s = Storky(P(-0.95f, 0), B(30), "KanatVurus", 0.12f, true); Egil(s, "Bas", Vector3.forward, 24); GozKis(s, 0.5f); var m = Kisi("Omar01", P(1.05f, 0), B(-52), "Donakalma", 1.2f); m.transform.rotation *= Quaternion.Euler(-9, 0, 0); GozKis(m, 0.5f); GagaAc(m, 16); Egil(m, "Bas", Vector3.right, -8);
            var c = P(-0.55f, 0.25f, 0.82f); var sag = P(1, 0) - P(0, 0);
            var kamYonu = Quaternion.Euler(0, yon, 0) * Vector3.back;
            for (int i = 0; i < 13; i++)
            {
                float a = -34 + i * 6f, r = 1.02f + 0.20f * (i * 7 % 4); var v = Quaternion.AngleAxis(a, kamYonu) * sag; var bas = c + Vector3.up * (0.22f - 0.035f * i) + kamYonu * (0.04f * (i % 3));
                for (int u = 1; u < 5; u++) { float o = u / 4f; var p = bas + v * r * o + Vector3.down * 0.16f * o * o; float cap = Mathf.Lerp(0.035f, 0.13f, o) * (1f - 0.12f * (i % 3)); Isik(PrimitiveType.Sphere, p, new Vector3(cap * Mathf.Lerp(3.4f, 1.5f, o), cap, cap * 0.7f), u % 2 == 0 ? su : Color.Lerp(su, Color.white, 0.35f)).transform.rotation = Quaternion.AngleAxis(a - 14 * o, kamYonu) * Quaternion.LookRotation(-kamYonu); }
            }
            Sac(20, P(0.55f, 0.32f, 1.05f), new Vector3(0.60f, 0.40f, 0.22f), 0.07f, su); Sac(16, P(1.02f, 0.30f, 0.55f), new Vector3(0.34f, 0.30f, 0.16f), 0.05f, su, 9); Isik(PrimitiveType.Cylinder, P(-0.95f, 0, 0.012f), new Vector3(1.6f, 0.006f, 1.1f), su); Isik(PrimitiveType.Cylinder, P(1.0f, 0.1f, 0.012f), new Vector3(0.9f, 0.006f, 0.7f), su);
            await Cek("M6b_02", P(0.05f, 2.9f, 0.92f), P(0.05f, 0, 0.78f), 44); await Disari();
        },
        ["M6b_03"] = async () =>
        {
            await Fabrika(); Kur(new Vector3(4, 200, 9), 180); var m = Kisi("Omar01", P(0.12f, 0), B(24), "Bekleme", 0.5f); GozKis(m, 0.24f); GagaAc(m, 8); Egil(m, "Boyun1", Vector3.right, 10); Esya("Fincan01", P(0.62f, 0.35f, 0.02f), Quaternion.identity, 1.5f);
            var b = Kemik(m, "Bas").position; for (int i = 0; i < 7; i++) { var u = b + Quaternion.Euler(0, yon, 0) * new Vector3(-0.20f + 0.065f * i, -0.02f - 0.05f * (i % 3), 0.10f); Sus(new[] { u, u + Vector3.down * (0.09f + 0.05f * (i % 2)) }, 0.022f, su); Isik(PrimitiveType.Sphere, u + Vector3.down * (0.15f + 0.05f * (i % 2)), Vector3.one * 0.04f, su); }
            Sac(30, P(0.12f, 0.16f, 0.66f), new Vector3(0.30f, 0.46f, 0.12f), 0.05f, su, 9); Isik(PrimitiveType.Cylinder, P(0.12f, 0, 0.012f), new Vector3(1.4f, 0.006f, 1.0f), su);
            await Cek("M6b_03", P(0.05f, 1.8f, 0.92f), P(0.05f, 0, 0.78f), 42); await Disari();
        },
        // Görev 7
        ["M7_01"] = async () =>
        {
            await Fabrika(); Kur(new Vector3(4, 200, 9), 180); var s = Storky(P(0, 0), B(14), "Bekleme", 0.3f, true); s.transform.rotation *= Quaternion.Euler(0, 0, 9); Egil(s, "Boyun1", Vector3.right, 22); Egil(s, "Bas", Vector3.forward, 18); GozKis(s, 0.26f); GagaAc(s, 16); await Cek("M7_01", P(0.05f, 1.9f, 0.92f), P(0, 0, 0.76f), 42); await Disari();
        },
        ["M7_02"] = async () =>
        {
            await Fabrika(); Kur(new Vector3(4, 200, 9), 180); Yigin(P(0.9f, -1.3f)); Yigin(P(-1.3f, -1.5f)); var m = Kisi("Simone01", P(0, 0), B(10), "Konusma", 0.8f); GagaAc(m, 14); await Cek("M7_02", P(0.05f, 2.3f, 0.98f), P(0, 0, 0.84f), 32); await Disari();
        },
        ["M7_03"] = async () =>
        {
            await Fabrika(); Kur(new Vector3(4, 200, 9), 180); Yigin(P(1.7f, -1.3f)); var s = Storky(P(-0.55f, 0), B(66), "Bekleme", 0.3f, true); GozKis(s, 0.2f); GagaAc(s, 12); Egil(s, "Bas", Vector3.forward, 10); Kisi("Simone01", P(0.65f, 0), B(-58), "Bekleme", 0.8f); await Cek("M7_03", P(0, 2.3f, 0.98f), P(0, 0, 0.84f), 38); await Disari();
        },
        ["M7_04"] = async () =>
        {
            await Fabrika(); Kur(new Vector3(4, 200, 9), 180); var s = Storky(P(0, 0), B(-6), "Bekleme", 0.4f, true); GagaAc(s, 12); Egil(s, "Bas", Vector3.right, -6); await Cek("M7_04", P(0.03f, 1.15f, 0.96f), P(0, 0, 0.92f), 40, -4); await Disari();
        },
        ["M7_05"] = async () =>
        {
            GeceGok(); await Bekle(0.3f); await Fabrika(); Kur(bank, 180); var s = Storky(P(-0.2f, 0.05f, 0.02f), B(12), "Oturma", 2.0f, true); Egil(s, "Boyun1", Vector3.right, 20); GozKis(s, 0.27f); Esya("FizzberrySisesi01", P(0.42f, 0.1f, 0.47f), Quaternion.Euler(0, B(0), 0), 1.6f); await Cek("M7_05", P(0.5f, 2.6f, 1.0f), P(0, 0, 0.62f), 42); await Disari();
        },
        ["M7_06"] = async () =>
        {
            await Fabrika(); Kur(bank, 180); Esya("FizzberrySisesi01", P(0, 0.1f, 0.47f), Quaternion.Euler(0, B(0), 0), 1.8f); var u = Bul("FizzberrySisesi01", P(0, 0.1f, 0.47f)).GetComponentInChildren<Renderer>().bounds; var t = new Vector3(u.center.x, u.max.y, u.center.z); Sac(34, t + Vector3.up * 0.09f, new Vector3(0.10f, 0.08f, 0.14f), 0.065f, new Color(0.93f, 0.82f, 1f)); Isik(PrimitiveType.Cylinder, t + new Vector3(0.05f, 0.33f, 0), new Vector3(0.06f, 0.012f, 0.06f), altin).transform.rotation = Quaternion.Euler(28, 0, 24); foreach (var x in new[] { -0.07f, 0f, 0.08f }) Sus(new[] { t + new Vector3(x + 0.03f, 0.20f, 0), t + new Vector3(x * 1.7f + 0.03f, 0.28f, 0) }, 0.008f, mor);
            Lamba(t + new Vector3(0, 0.3f, -0.6f), mor, 1.6f, 2f); await Cek("M7_06", t + new Vector3(0.12f, 0.10f, -0.98f), t + Vector3.down * 0.02f, 40, 5); await Disari();
        },
        ["M7_07"] = async () =>
        {
            GeceGok(); await Bekle(0.3f); await Fabrika(); Kur(bank, 180); Storky(P(-0.35f, 0.05f, 0.02f), B(28), "Oturma", 2.0f, true); Esya("FizzberrySisesi01", P(-0.02f, 0.2f, 0.47f), Quaternion.Euler(0, B(0), 0), 1.5f); var m = Kisi("Omar01", P(1.05f, 0.35f), B(-62), "Kosma", 0.3f); GagaAc(m, 26); await Cek("M7_07", P(0.3f, 2.7f, 1.0f), P(0.28f, 0, 0.72f), 42); await Disari();
        },
        ["M7_08"] = async () =>
        {
            GeceGok(); await Bekle(0.3f); await Fabrika(); Kur(new Vector3(-7.5f, 200, 10.5f), 180); var s = Storky(P(-0.6f, 0), B(78), "Bekleme", 0.4f, true); GagaAc(s, 8); var m = Kisi("Omar01", P(0.62f, 0), B(-72), "Konusma", 0.7f); GagaAc(m, 16); Esya("FizzberrySisesi01", Kemik(s, "Soket_Gaga").position + s.transform.forward * 0.03f + Vector3.down * 0.17f, Quaternion.identity, 1.3f); await Cek("M7_08", P(0.05f, 2.4f, 0.96f), P(0.02f, 0, 0.82f), 40); await Disari();
        },
        ["M7_09"] = async () =>
        {
            GeceGok(); await Bekle(0.3f); await Fabrika(); Kur(new Vector3(-7.5f, 200, 10.5f), 180); var s = Storky(P(0, 0), B(0), "Donakalma", 1.2f, true); GagaAc(s, 26); Egil(s, "Bas", Vector3.right, -8); Lamba(P(-0.7f, 0.8f, 1.2f), mor, 3.4f, 3f); Lamba(P(0.7f, 0.6f, 0.6f), mor, 2.6f, 3f);
            for (int i = 0; i < 12; i++) { var d = Quaternion.Euler(0, yon, 0) * Quaternion.Euler(0, 0, i * 30 + 8) * Vector3.up; var o = P(0, -0.35f, 0.92f); var y = Vector3.Cross(d, Quaternion.Euler(0, yon, 0) * Vector3.forward) * 0.05f; Sus(new[] { o + d * 0.42f, o + d * 0.54f + y, o + d * 0.60f - y, o + d * 0.80f }, 0.016f, i % 2 == 0 ? new Color(0.90f, 0.66f, 1f) : new Color(1f, 0.92f, 0.45f)); }
            await Cek("M7_09", P(0.02f, 1.25f, 0.95f), P(0, 0, 0.90f), 44, 6); await Disari();
        },
        ["M7s_01"] = async () =>
        {
            await YanlisAdres(); Baba(1, P(-1.25f, 0), B(74)); Baba(2, P(1.25f, 0), B(-74)); await Cek("M7s_01", P(0.4f, 4.6f, 1.5f), P(0, 0, 1.35f), 42);
        },
        ["M7s_02"] = async () =>
        {
            await YanlisAdres(); var a = Baba(1, P(-0.62f, 0), B(62)); AgizAc(a, 1.4f); var b = Baba(2, P(0.62f, 0), B(-62)); AgizAc(b, 1.2f); await Cek("M7s_02", P(0, 2.7f, 1.52f), P(0, 0, 1.50f), 31);
        },
        ["M7s_03"] = async () =>
        {
            await YanlisAdres(); var a = Baba(1, P(0, 0), B(16)); Egil(a, "Bas", Vector3.right, -14); Egil(a, "Bas", Vector3.forward, 10); await Cek("M7s_03", P(0.08f, 1.7f, 1.42f), P(0, 0, 1.36f), 62);
        },
        // Görev 8
        ["M8p_01"] = async () =>
        {
            // Omar bandın arkasında; elinden kaçan şişe bandın üstüne boşalır
            await Fabrika(); Kur(new Vector3(3, 200, 1), 180); float ust = Physics.Raycast(P(0, 0, 3), Vector3.down, out var b, 4, ~(1 << 2), QueryTriggerInteraction.Ignore) ? b.point.y - 200 : 0.8f;
            foreach (var t in Object.FindObjectsByType<Transform>(FindObjectsSortMode.None)) if (t.name.StartsWith("BantKundagi") && (t.position - P(0, 0, 1)).magnitude < 2.2f) { t.gameObject.SetActive(false); saklanan.Add(t.gameObject); }
            var m = Kisi("Omar01", P(-0.42f, -0.72f, 0.62f), B(-22), "Donakalma", 1.2f); GagaAc(m, 30); Egil(m, "Boyun1", Vector3.right, 24);
            var sise = P(0.55f, 0.05f, ust + 0.34f); Esya("FizzberrySisesi01", sise, Quaternion.Euler(0, yon, 0) * Quaternion.Euler(0, 0, -112), 1.9f);
            var agiz = P(0.18f, 0.05f, ust + 0.22f); for (int i = 0; i < 9; i++) Isik(PrimitiveType.Sphere, Vector3.Lerp(agiz, P(-0.05f, 0.05f, ust + 0.03f), i / 8f), new Vector3(0.09f, 0.12f, 0.09f), mor);
            Isik(PrimitiveType.Sphere, P(-0.15f, 0.05f, ust + 0.01f), new Vector3(1.5f, 0.05f, 0.62f), mor); Sac(46, P(-0.2f, 0.08f, ust + 0.06f), new Vector3(0.66f, 0.05f, 0.22f), 0.10f, new Color(0.93f, 0.82f, 1f)); Lamba(P(0, 1.2f, ust + 0.8f), mor, 1.4f, 3f);
            await Cek("M8p_01", P(0.12f, 2.05f, ust + 0.62f), P(0.02f, 0, ust + 0.30f), 40, -4); await Disari();
        },
        ["M8p_02"] = async () =>
        {
            // Kazanın önünde gösterge: ibre kırmızının sonunda; iki yandaki borular şişmiş, ek yerlerinden köpük fışkırır
            await Fabrika(); Kur(new Vector3(-18.5f, 201.5f, -5.2f), 0); var q = Quaternion.Euler(0, yon, 0); var yatik = q * Quaternion.Euler(90, 0, 0); GameObject Disk(Vector3 y, float cap, Color r) { var g = Isik(PrimitiveType.Cylinder, y, new Vector3(cap, 0.02f, cap), r); g.transform.rotation = yatik; return g; }
            Disk(P(0, 0), 1.30f, new Color(0.80f, 0.56f, 0.18f)); Disk(P(0, 0.03f), 1.12f, new Color(1f, 0.96f, 0.86f));
            for (int i = 0; i <= 24; i++) { float a = 130f - i * 260f / 24; var r = i > 17 ? new Color(0.88f, 0.16f, 0.12f) : i > 11 ? new Color(1f, 0.72f, 0.16f) : new Color(0.36f, 0.70f, 0.36f); var c = Isik(PrimitiveType.Cube, P(0, 0.055f) + q * Quaternion.Euler(0, 0, -a) * Vector3.up * 0.44f, new Vector3(0.115f, 0.10f, 0.01f), r); c.transform.rotation = q * Quaternion.Euler(0, 0, -a); }
            var ibre = q * Quaternion.Euler(0, 0, 122); Isik(PrimitiveType.Cube, P(0, 0.08f) + ibre * Vector3.up * 0.17f, new Vector3(0.05f, 0.44f, 0.015f), new Color(0.10f, 0.10f, 0.16f)).transform.rotation = ibre; Disk(P(0, 0.09f), 0.14f, new Color(0.10f, 0.10f, 0.16f));
            foreach (float x in new[] { -1.75f, 1.75f })
            {
                Isik(PrimitiveType.Cylinder, P(x, -0.05f), new Vector3(0.46f, 1.6f, 0.46f), new Color(0.74f, 0.42f, 0.24f)); foreach (float y in new[] { -0.42f, 0.42f }) Isik(PrimitiveType.Sphere, P(x, 0, y), new Vector3(0.92f, 0.62f, 0.80f), new Color(0.84f, 0.50f, 0.28f));
                Isik(PrimitiveType.Cylinder, P(x, 0), new Vector3(0.62f, 0.05f, 0.62f), new Color(0.55f, 0.30f, 0.18f)); Sac(26, P(x + (x < 0 ? 0.42f : -0.42f), 0.25f, 0.02f), new Vector3(0.24f, 0.16f, 0.12f), 0.14f, new Color(0.93f, 0.82f, 1f), x < 0 ? 3 : 7);
                foreach (float e in new[] { -28f, 0f, 28f }) { var f = q * Quaternion.Euler(0, 0, (x < 0 ? 90 : -90) + e) * Vector3.up; Sus(new[] { P(x, 0.3f) + f * 0.70f, P(x, 0.3f) + f * 0.98f }, 0.035f, mor); }
            }
            Lamba(P(0, 1.6f, 0.4f), new Color(1f, 0.55f, 0.40f), 2.4f, 6f); await Cek("M8p_02", P(0, 2.9f, 0.05f), P(0, 0), 44, 5); await Disari();
        },
        ["M8p_03"] = async () =>
        {
            // Baca gazoz şişesi gibi patlar
            var agiz = new Vector3(-2657, 35.6f, 414); Kur(agiz, 160); await Git(P(0, 40)); Zaman(GunSaati.Vakit.Gunduz, Gokte(40, 150));
            var q = Quaternion.Euler(0, yon, 0); for (int i = -5; i <= 5; i++) { var f = q * Quaternion.Euler(0, 0, i * 15) * Vector3.up; float u = i % 2 == 0 ? 7.5f : 5f; Isik(PrimitiveType.Cube, P(0, -1.5f, 1) + f * (3 + u / 2), new Vector3(0.5f, u, 0.05f), i % 2 == 0 ? new Color(1f, 0.80f, 0.16f) : new Color(1f, 0.55f, 0.10f)).transform.rotation = q * Quaternion.Euler(0, 0, i * 15); }
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) if (r.name.Contains("Duman")) { r.gameObject.SetActive(false); saklanan.Add(r.gameObject); }
            Sac(60, agiz + Vector3.up * 1.6f, new Vector3(2.2f, 1.5f, 1.4f), 1.35f, new Color(0.93f, 0.82f, 1f)); Sac(24, agiz + Vector3.up * 3.4f, new Vector3(1.3f, 1.2f, 0.8f), 0.9f, mor, 9);
            var k = KundakKoy(P(0.9f, 1.2f, 6.2f), B(18), 5.2f); k.transform.rotation *= Quaternion.Euler(-24, 0, 16); foreach (float x in new[] { -0.9f, 0f, 0.9f }) Sus(new[] { P(0.5f + x, 1, 3.2f), P(0.6f + x, 1, 4.9f) }, 0.14f, Color.white);
            await Cek("M8p_03", P(1.5f, 14, -2.5f), P(-0.2f, 0, 3.4f), 44, 5, 1.6f);
        },
        ["M8p_04"] = async () =>
        {
            // Paraşüt açılır; arkada ötekiler, altta avlu ve deniz
            Kur(new Vector3(-2500, 62, 300), 330); await Git(P(0, 10)); Zaman(GunSaati.Vakit.Gunduz, Gokte(40, 150));
            void Inen(Vector3 y, float o, float d, float e) { var q = Quaternion.Euler(0, d, e); Esya("BantKundagi01", y, q, o); Esya("Parasut01", y + q * Vector3.up * 0.33f * o, q, 0.62f * o); }
            Inen(P(0.55f, 0, 0), 1, B(12) + 0, 7); Inen(P(-3.2f, -5, 0.6f), 1, B(40), -9); Inen(P(4.2f, -8, -1.6f), 1, B(-30), 8); Inen(P(-7, -13, -2.5f), 1, B(80), 6); Inen(P(1.2f, -17, 5), 1, B(0), -6);
            await Cek("M8p_04", P(0.1f, 3.3f, 0.75f), P(0.05f, 0, 1.05f), 50, -4, 1.6f);
        },
        ["M8a_01"] = async () =>
        {
            Onu(new Vector3(-2612, 9, 358)); await Git(P(0, 4, 2)); Zaman(GunSaati.Vakit.Gunduz, Gokte(42, 142)); var m = Kisi("Mufettis01", P(0, 0), B(14), "Konusma", 0.7f); GagaAc(m, 14); Egil(m, "Bas", Vector3.right, -8); await Cek("M8a_01", P(0.05f, 1.9f, 0.90f), P(0, 0, 0.78f), 42);
        },
        ["M8a_02"] = async () =>
        {
            Kur(Zemin(new Vector3(-2600, 9, 330)), 10); await Git(P(0, 4, 2)); var m = Kisi("Mufettis01", P(-0.8f, 0), B(42), "Selam", 0.8f); GagaAc(m, 14); var o = P(-0.8f, 2.6f, 0.75f); var i = Quaternion.Euler(-19, yon + 180, 0); Halka(o + i * new Vector3(0.6f, 0.2f, 11), i * Vector3.forward, 1.5f, new Color(0.30f, 0.80f, 0.98f)); Halka(o + i * new Vector3(4.7f, 0.2f, 11), i * Vector3.forward, 1.5f, altin);
            await Cek("M8a_02", P(0.1f, 2.5f, 0.50f), P(0.1f, 0, 1.15f), 46);
        },
        ["M8b_00"] = async () =>
        {
            await Ofis(); Kur(new Vector3(18.4f, 202.8f, -10.2f), 210); var m = Kisi("Simone01", P(0.15f, 0), B(-20), "Konusma", 0.8f); GagaAc(m, 16); Egil(m, "Bas", Vector3.right, -8); Storky(P(-0.95f, 0.35f), B(120), "Bekleme", 0.4f, true); await Cek("M8b_00", P(-0.15f, 2.3f, 1.05f), P(-0.10f, 0, 0.90f), 42); await Disari();
        },
        ["M8b_01"] = async () =>
        {
            await Ofis(); Kur(new Vector3(18.3f, 202.8f, -10.0f), 180); var j = Kisi("Janice01", P(-0.45f, 0.1f), B(60), "Bekleme", 0.7f); GagaAc(j, 14); Zarf(Kemik(j, "Soket_Gaga").position + j.transform.forward * 0.06f + Vector3.down * 0.05f, B(20), 1); Kisi("Simone01", P(0.70f, 0), B(-60), "Bekleme", 0.6f); Storky(P(-1.75f, 0.15f), B(78), "Bekleme", 0.4f, true); await Cek("M8b_01", P(0.25f, 2.0f, 1.0f), P(0.25f, 0, 0.88f), 38); await Disari();
        },
        ["M8b_02"] = async () =>
        {
            await Ofis(); Kur(new Vector3(18.4f, 202.8f, -10.4f), 220); var m = Kisi("Simone01", P(0, 0), B(-12), "Bekleme", 1.2f); GagaAc(m, 10); Egil(m, "Bas", Vector3.right, 16); Zarf(P(-0.26f, 0.42f, 0.66f), B(8), 1.1f); await Cek("M8b_02", P(0.02f, 1.35f, 0.98f), P(-0.02f, 0, 0.88f), 44, -4); await Disari();
        },
        ["M8b_03"] = async () =>
        {
            await Ofis(); Kur(new Vector3(18.4f, 202.8f, -10.4f), 220); var m = Kisi("Simone01", P(0.10f, 0), B(24), "Bekleme", 0.6f); GagaAc(m, 8); Egil(m, "Boyun1", Vector3.right, 16); Egil(m, "Bas", Vector3.right, 12); Storky(P(-0.95f, 0.45f), B(128), "Bekleme", 0.4f, true); await Cek("M8b_03", P(-0.12f, 2.1f, 1.0f), P(-0.12f, 0, 0.88f), 42); await Disari();
        },
        // Görev 9
        ["M9a_00"] = async () =>
        {
            await Ofis(); Kur(new Vector3(17.9f, 202.8f, -10.2f), 200); var s = Storky(P(0, 0), B(-12), "Konusma", 0.6f, true); GagaAc(s, 12); Egil(s, "Bas", Vector3.right, -8); Egil(s, "Bas", Vector3.forward, -8); await Cek("M9a_00", P(0.05f, 1.75f, 0.95f), P(0, 0, 0.90f), 46); await Disari();
        },
        ["M9a_01"] = async () =>
        {
            await Ofis(); Kur(new Vector3(18.7f, 202.8f, -8.7f), 180); Kisi("Simone01", P(0.3f, 0), B(168), "Bekleme", 0.6f); await Cek("M9a_01", P(-0.35f, 2.5f, 1.15f), P(0.05f, 0, 0.92f), 44); await Disari();
        },
        ["M9a_02"] = async () =>
        {
            await Ofis(); Kur(new Vector3(19.5f, 202.8f, -10.4f), 270); var u = P(0, 0); float ust = MasaUstu(); var d = Quaternion.Euler(0, yon + 180, 0); Vector3 M(float s, float o, float y = 0) => new Vector3(0, ust - 202.8f + y, 0) + P(s, o);
            foreach (var x in new[] { -0.21f, 0.21f }) Isik(PrimitiveType.Cube, M(x, 0.12f, 0.012f), new Vector3(0.40f, 0.014f, 0.52f), new Color(0.80f, 0.62f, 0.36f)).transform.rotation = d * Quaternion.Euler(0, 0, x > 0 ? -3 : 3);
            // Dosyadaki resimler: gece denizinde tekne ve ışık
            void Resim(float x, float o, float a) { var q = d * Quaternion.Euler(0, a, 0); var m = M(x, o, 0.030f); void Parca(PrimitiveType t, Vector3 y, Vector3 b, Color r, float e = 0) => Isik(t, m + q * y, b, r).transform.rotation = q * Quaternion.Euler(0, e, 0); Parca(PrimitiveType.Cube, Vector3.zero, new Vector3(0.31f, 0.006f, 0.23f), new Color(0.98f, 0.96f, 0.90f)); Parca(PrimitiveType.Cube, new Vector3(0, 0.004f, 0), new Vector3(0.28f, 0.004f, 0.20f), new Color(0.08f, 0.13f, 0.34f)); Parca(PrimitiveType.Cube, new Vector3(0, 0.006f, -0.07f), new Vector3(0.28f, 0.004f, 0.06f), new Color(0.04f, 0.07f, 0.18f)); Parca(PrimitiveType.Cube, new Vector3(-0.03f, 0.009f, -0.035f), new Vector3(0.11f, 0.004f, 0.026f), new Color(0.30f, 0.11f, 0.09f)); Parca(PrimitiveType.Cube, new Vector3(-0.045f, 0.010f, -0.012f), new Vector3(0.035f, 0.004f, 0.028f), new Color(0.62f, 0.56f, 0.48f)); for (int i = 0; i < 5; i++) Parca(PrimitiveType.Cube, new Vector3(-0.02f + 0.022f * i, 0.008f, 0.002f + 0.020f * i), new Vector3(0.028f, 0.004f, 0.016f + 0.012f * i), new Color(1f, 0.90f, 0.46f), 42); }
            Resim(-0.20f, 0.14f, -7); Resim(0.21f, 0.10f, 9); Lamba(M(0, 0.3f, 0.9f), lambaRengi, 1.8f, 3f);
            Kisi("Simone01", P(-0.84f, 0.34f), B(84), "Bekleme", 0.6f);
            await Cek("M9a_02", M(0.02f, 1.05f, 0.62f), M(0.0f, 0.05f, 0.0f), 40); await Disari();
        },
        ["M9a_03"] = async () =>
        {
            Kur(new Vector3(-650, 0, -300), 200); var yer = P(0, 0, 7); await Git(yer); Gece(Gokte(30, 120)); var tekneler = new[] { (-34f, -78f, 24f, -14f, 26f), (4f, -64f, -10f, 10f, 40f), (44f, -92f, -30f, -22f, 30f), (86f, -130f, 12f, 16f, 34f), (-92f, -140f, -20f, 20f, 30f) };
            foreach (var (x, z, d, yan, yuk) in tekneler)
            {
                var t = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(AssetDatabase.FindAssets("AvciTekne01 t:Prefab").First())); var g = Object.Instantiate(t, P(x, z, 0), Quaternion.Euler(0, B(70 + d), 0)); gecici.Add(g); foreach (var m in g.GetComponentsInChildren<MonoBehaviour>()) m.enabled = false;
                Huzme(P(x, z, 3.2f), Quaternion.Euler(-yuk, yon + 180 + yan, 0) * Vector3.forward, 230, 17);
            }
            // Işığın içinde küçük bir leylek gölgesi
            var i = Quaternion.Euler(-40, yon + 190, 0) * Vector3.forward; var s = Storky(P(4, -64, 3.2f) + i * 40, B(80), "Suzulme", 0.4f, false, false); s.transform.localScale = Vector3.one * 4.2f; foreach (var r in s.GetComponentsInChildren<Renderer>()) { var m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.SetColor("_BaseColor", new Color(0.05f, 0.07f, 0.16f)); r.materials = r.sharedMaterials.Select(_ => m).ToArray(); }
            await Cek("M9a_03", yer, P(4, -60, 21), 44, bekle: 1.5f);
        },
        ["M9a_04"] = async () =>
        {
            var kule = Bul("KalkisKulesi01 (", new Vector3(-2525, 32, 32)).position; Kur(kule, 52); var yer = P(0, 17, 2.2f); await Git(yer); Gece(Gokte(20, 19)); var o = yer + (P(0, 0, 6.5f) - yer).normalized * 2.4f; var d = Quaternion.LookRotation(P(0, 0, 6.5f) - yer);
            foreach (var y in new[] { 1f, -1f }) for (int i = -13; i <= 13; i++) { var n = o + d * new Vector3(i * 0.13f, y * i * 0.052f - 0.14f + 0.0012f * i * i, 0); var h = Isik(PrimitiveType.Sphere, n, i % 2 == 0 ? new Vector3(0.17f, 0.095f, 0.03f) : new Vector3(0.17f, 0.03f, 0.095f), new Color(0.50f, 0.55f, 0.66f)); h.transform.rotation = d * Quaternion.Euler(0, 0, y * 21); }
            Isik(PrimitiveType.Cube, o + d * new Vector3(0, -0.30f, -0.08f), new Vector3(0.30f, 0.25f, 0.09f), new Color(0.80f, 0.62f, 0.20f)).transform.rotation = d; Sus(Enumerable.Range(0, 9).Select(i => o + d * new Vector3(Mathf.Cos(i * Mathf.PI / 8) * 0.09f, -0.17f + Mathf.Sin(i * Mathf.PI / 8) * 0.13f, -0.08f)).ToArray(), 0.035f, new Color(0.66f, 0.70f, 0.78f)); Isik(PrimitiveType.Sphere, o + d * new Vector3(0, -0.29f, -0.13f), new Vector3(0.05f, 0.07f, 0.02f), new Color(0.12f, 0.10f, 0.10f)).transform.rotation = d;
            await Cek("M9a_04", yer, P(0, 0, 6.5f), 50);
        },
        ["M9a_05"] = async () =>
        {
            await Ofis(); Kur(new Vector3(17.9f, 202.8f, -10.2f), 200); var s = Storky(P(0, 0), B(16), "Bekleme", 0.4f, true); GagaAc(s, 12); GozKis(s, 0.24f); Egil(s, "Bas", Vector3.right, -8); await Cek("M9a_05", P(0.05f, 1.65f, 0.95f), P(0, 0, 0.82f), 42); await Disari();
        },
        ["M9a_06"] = async () =>
        {
            await Ofis(); Kur(new Vector3(19.6f, 202.8f, -10.4f), 270); float ust = MasaUstu(); AltinKundak(new Vector3(P(0, 0.1f).x, ust, P(0.1f, 0).z), B(14), 1.05f); var m = Kisi("Simone01", P(-1.45f, 0.25f), B(58), "Konusma", 0.7f); GagaAc(m, 12); Lamba(P(0, 0.9f, 1.9f), new Color(1f, 0.86f, 0.52f), 2.8f, 2.6f); Storky(P(1.45f, 0.45f), B(-128), "Donakalma", 1.1f, true);
            await Cek("M9a_06", P(0, 2.7f, 1.22f), P(0, 0, 0.92f), 34); await Disari();
        },
        ["M9a_07"] = async () =>
        {
            await Ofis(); Kur(new Vector3(17.9f, 202.8f, -10.2f), 200); var s = Storky(P(0, 0), B(16), "Sevinc", 0.35f, true); s.transform.rotation *= Quaternion.Euler(-10, 0, 0); GagaAc(s, 20); await Cek("M9a_07", P(0.05f, 2.2f, 0.95f), P(0, 0, 0.80f), 46); await Disari();
        },
        ["M9a_08"] = async () =>
        {
            await Ofis(); Kur(new Vector3(18.4f, 202.8f, -10.4f), 220); var m = Kisi("Simone01", P(0, 0), B(12), "Bekleme", 0.6f); GagaAc(m, 8); GozKis(m, 0.22f); Egil(m, "Boyun1", Vector3.right, 14); Egil(m, "Bas", Vector3.right, 10); await Cek("M9a_08", P(-0.10f, 1.5f, 0.92f), P(-0.16f, 0, 0.98f), 42); await Disari();
        },
        ["M9a_09"] = async () =>
        {
            // Aralanan kapı: duvar ve kapı bu kare için kurulur, Omar ile Janice aradan bakar
            await Ofis(); Kur(new Vector3(18.2f, 202.8f, -8.98f), 180); var d = Quaternion.Euler(0, yon, 0); GameObject Levha(float x, float z, float y, Vector3 b, Color r, float a = 0) { var g = Isik(PrimitiveType.Cube, P(x, z, y), b, r); g.transform.rotation = d * Quaternion.Euler(0, a, 0); return g; }
            Color krem = new Color(0.93f, 0.84f, 0.69f), lambri = new Color(0.42f, 0.13f, 0.09f), ahsap = new Color(0.55f, 0.24f, 0.12f), koyu = new Color(0.36f, 0.15f, 0.08f);
            foreach (var y in new[] { -1f, 1f }) { Levha(y * 2.62f, 0, 1.75f, new Vector3(4f, 1.9f, 0.08f), krem); Levha(y * 2.62f, 0.02f, 0.40f, new Vector3(4f, 0.82f, 0.08f), lambri); Levha(y * 2.62f, 0.05f, 0.83f, new Vector3(4f, 0.06f, 0.08f), koyu); Levha(y * 0.60f, 0.05f, 1.1f, new Vector3(0.10f, 2.3f, 0.12f), koyu); }
            Levha(0, -0.88f, 1.2f, new Vector3(5f, 3f, 0.05f), new Color(0.30f, 0.12f, 0.10f)); Levha(-0.30f, -0.36f, 1.05f, new Vector3(0.92f, 2.1f, 0.06f), ahsap, 52); Levha(-0.05f, -0.08f, 1.0f, new Vector3(0.05f, 0.05f, 0.10f), altin, 52);
            var j = Kisi("Janice01", P(0.17f, -0.55f), B(-10), "Bekleme", 0.5f); Egil(j, "Boyun1", Vector3.forward, -8); GagaAc(j, 6); var m = Kisi("Omar01", P(0.40f, -0.30f), B(-14), "Bekleme", 0.9f); Egil(m, "Boyun1", Vector3.right, 26); Egil(m, "Bas", Vector3.right, -10); GagaAc(m, 8);
            Lamba(P(0.2f, 0.9f, 1.5f), lambaRengi, 3f, 3f); await Cek("M9a_09", P(-0.10f, 2.2f, 1.05f), P(0.16f, 0, 0.92f), 25); await Disari();
        },
        ["M9a_10"] = async () =>
        {
            await Ofis(); Kur(new Vector3(17.9f, 202.8f, -10.2f), 200); var s = Storky(P(0, 0), B(10), "Bekleme", 0.4f, true); GagaAc(s, 14); GozKis(s, 0.2f); Egil(s, "Bas", Vector3.right, -10); Egil(s, "Bas", Vector3.forward, 8); await Cek("M9a_10", P(-0.10f, 1.35f, 0.95f), P(-0.14f, 0, 1.02f), 42); await Disari();
        },
        ["M9b_01"] = async () =>
        {
            var k = Baskan(); await Git(k + Vector3.up * 6); Kur(k, AcikYon(k, 5, 1)); Gece(Gokte(35, 140)); Fener(P(0, -0.2f, 1.0f), 1.6f, 7); var kd = Quaternion.Euler(0, yon, 0); if (Physics.Raycast(P(0.05f, 2, 1), -(kd * Vector3.forward), out var kh, 6)) { float on = 2 - kh.distance + 0.05f; Isik(PrimitiveType.Cube, P(-0.30f, on, 1.02f), new Vector3(0.24f, 1.96f, 0.02f), new Color(1f, 0.87f, 0.48f)).transform.rotation = kd; Isik(PrimitiveType.Cube, P(-0.17f, on + 0.03f, 1.02f), new Vector3(0.03f, 1.96f, 0.10f), new Color(0.05f, 0.22f, 0.52f)).transform.rotation = kd; } AltinKundak(P(0.05f, 0.25f), B(30), 1.15f);
            await Cek("M9b_01", P(0.55f, 2.7f, 0.95f), P(0, 0, 0.52f), 44);
        },
        ["M9b_02"] = async () =>
        {
            var k = Baskan(); await Git(k + Vector3.up * 6); Kur(k, AcikYon(k, 5, 1)); Gece(Gokte(35, 140)); AcikKapi(); Fener(P(0.35f, 1.1f, 1.5f), 1.4f, 7); var r = Kisi("MayorRosa01", P(0.02f, -0.1f), B(26), "Bekleme", 0.4f); Egil(r, "Omurga", Vector3.right, 24); Egil(r, "Bas", Vector3.right, 16); AgizAc(r, 1.4f); Egil(r, "UstKol_R", Vector3.right, -46); Egil(r, "AltKol_R", Vector3.right, -96); AltinKundak(P(0.50f, 0.42f), B(30), 1.1f);
            await Cek("M9b_02", P(0.5f, 2.9f, 1.15f), P(0.02f, 0, 0.92f), 42);
        },
        ["M9b_03"] = async () =>
        {
            var k = Baskan(); await Git(k + Vector3.up * 6); Kur(k, AcikYon(k, 5, 1)); Gece(Gokte(35, 140)); AcikKapi(); Fener(P(0, 0.4f, 1.4f), 1.6f, 7); AltinKundak(P(0, 0.4f), B(10), 1.5f); var r = Kisi("MayorRosa01", P(-0.95f, 0.25f), B(84), "Bekleme", 0.4f); Egil(r, "Omurga", Vector3.right, 62); Egil(r, "UstKol_R", Vector3.right, -52); Egil(r, "UstKol_L", Vector3.right, -38);
            await Cek("M9b_03", P(0.25f, 2.3f, 1.05f), P(-0.16f, 0.3f, 0.66f), 46);
        },
        ["M9b_04"] = async () =>
        {
            var k = Baskan(); await Git(k + Vector3.up * 6); Kur(k, AcikYon(k, 5, 1)); Gece(Gokte(35, 140)); AcikKapi(); Fener(P(0.3f, 0.9f, 1.8f), 1.5f, 7); var r = Kucak("MayorRosa01", P(0, 0.1f), B(24), true); Egil(r, "Bas", Vector3.right, 30); AgizAc(r, 0.8f); KapakIndir(r, 80); await Cek("M9b_04", P(0.15f, 2.2f, 1.45f), P(0.05f, 0, 1.24f), 36);
        },
        ["M9b_05"] = async () =>
        {
            var c = new Vector3(3033, 62.7f, 237.5f); await Git(c + Vector3.up * 4); Kur(c, 262); Zaman(GunSaati.Vakit.Safak, Gokte(9, 13)); var s = Storky(P(-0.1f, 0), B(28), "Bekleme", 0.4f, true); Egil(s, "Bas", Vector3.right, 16); GozKis(s, 0.2f); Fener(P(-0.6f, 1.6f, 1.2f), 0.6f, 5); await Cek("M9b_05", P(0.15f, 2.3f, 0.75f), P(0.05f, 0, 0.72f), 44);
        },
        // Final
        ["Final_01"] = async () =>
        {
            Onu(new Vector3(-2614, 9, 358)); await Git(P(0, 4, 2)); Zaman(GunSaati.Vakit.Safak, Gokte(34, 140)); var m = Kisi("Omar01", P(0, 0), B(10), "Sevinc", 0.35f); GagaAc(m, 32); await Cek("Final_01", P(-0.42f, 2.4f, 0.85f), P(-0.45f, 0, 0.92f), 46);
        },
        ["Final_02"] = async () =>
        {
            Onu(new Vector3(-2614, 9, 356)); await Git(P(0, 4, 2)); Zaman(GunSaati.Vakit.Safak, Gokte(34, 140)); var r = new System.Random(12); int n = 0;
            foreach (var ad in new[] { "LeylekIsci01", "Leylek006", "LeylekIsci03", "Omar01", "Leylek014", "Janice01", "LeylekIsci04", "Leylek021", "LeylekIsci05", "Leylek033", "LeylekIsci06", "Leylek040", "LeylekIsci02", "Leylek011" }) { float x = -3.7f + 0.57f * n; bool zip = n % 2 == 0; var g = Kisi(ad, P(x, (n % 3) * -0.85f + 0.3f, zip ? 0.28f + 0.2f * (float)r.NextDouble() : 0), B(-x * 9), zip ? "Sevinc" : "Selam", zip ? 0.35f : 0.8f); GagaAc(g, 24); n++; }
            for (int i = 0; i < 7; i++) Kask(P(-3.2f + 1.05f * i, -0.8f + 0.7f * (float)r.NextDouble(), 2.0f + 0.35f * (float)r.NextDouble()), Quaternion.Euler(60 * (float)r.NextDouble() - 30, 360 * (float)r.NextDouble(), 60 * (float)r.NextDouble() - 30), 1.35f); await Cek("Final_02", P(0, 5.2f, 0.7f), P(0, 0, 1.18f), 30);
        },
        ["Final_03"] = async () =>
        {
            Onu(new Vector3(-2614, 9, 358)); await Git(P(0, 4, 2)); Zaman(GunSaati.Vakit.Safak, Gokte(34, 140)); var j = Kisi("Janice01", P(0.2f, 0.2f), B(66), "Kosma", 0.3f); GagaAc(j, 14); foreach (var (ad, x) in new[] { ("LeylekIsci01", -1.7f), ("LeylekIsci04", -1.0f), ("Leylek021", 1.6f) }) Kisi(ad, P(x, -2.4f), B(20), "Sevinc", 0.35f); await Cek("Final_03", P(0.05f, 2.4f, 0.92f), P(0.05f, 0, 0.78f), 42);
        },
        ["Final_04"] = async () =>
        {
            await Ofis(); Kur(new Vector3(19.6f, 202.8f, -10.6f), 235); SafakOdasi(); var m = Kisi("Simone01", new Vector3(20.75f, 203.02f, -10.4f), 270, "Oturma", 2f); Egil(m, "Bas", Vector3.right, 4); var j = Kisi("Janice01", P(-1.15f, 0.55f), B(78), "Konusma", 0.6f); GagaAc(j, 12); await Cek("Final_04", P(-0.3f, 2.75f, 1.35f), P(0.12f, 0, 0.92f), 46); await Disari();
        },
        ["Final_05"] = async () =>
        {
            await Ofis(); Kur(new Vector3(20.75f, 203.02f, -10.4f), 262); SafakOdasi(); var m = Kisi("Simone01", P(0, 0), B(10), "Oturma", 2f); GagaAc(m, 12); Egil(m, "Bas", Vector3.right, -6); await Cek("Final_05", P(-0.42f, 1.75f, 1.08f), P(-0.04f, 0, 0.84f), 27); await Disari();
        },
        ["Final_06"] = async () =>
        {
            await Ofis(); Kur(new Vector3(18.3f, 202.8f, -10.0f), 180); SafakOdasi(); Storky(P(-0.6f, 0), B(76), "Bekleme", 0.4f, true); var m = Kisi("Simone01", P(0.62f, 0), B(-64), "Konusma", 0.8f); GagaAc(m, 14); await Cek("Final_06", P(0.02f, 2.05f, 0.98f), P(0.02f, 0, 1.0f), 46); await Disari();
        },
        ["Final_07"] = async () =>
        {
            await Ofis(); Kur(new Vector3(18.3f, 202.8f, -10.0f), 180); SafakOdasi(); var s = PatronStorky(P(0, 0), B(12), "Bekleme", 0.4f, 2); GagaAc(s, 14); await Cek("Final_07", P(0.03f, 1.75f, 1.02f), P(0, 0, 0.98f), 44); await Disari();
        },
        ["Final_08"] = async () =>
        {
            await Ofis(); Kur(new Vector3(18.3f, 202.8f, -10.0f), 180); SafakOdasi(); var s = PatronStorky(P(0, 0), B(38), "Bekleme", 0.4f, 2); var b = s.GetComponentsInChildren<Transform>().Where(x => x.name == "PatronEsya").Last().GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((p, q) => { p.Encapsulate(q); return p; }); var c = b.center; Lamba(c + new Vector3(0, 0.2f, -0.5f), altin, 2.6f, 1.6f);
            var d = Quaternion.Euler(0, yon, 0); for (int i = 0; i < 8; i++) { var v = d * Quaternion.Euler(0, 0, i * 45 + 12) * Vector3.up; Sus(new[] { c + v * 0.17f - d * Vector3.forward * 0.1f, c + v * (i % 2 == 0 ? 0.32f : 0.25f) - d * Vector3.forward * 0.1f }, 0.012f, new Color(1f, 0.92f, 0.52f)); }
            await Cek("Final_08", new Vector3(c.x, c.y, c.z) + d * new Vector3(0.05f, 0.05f, 0.86f), c + Vector3.down * 0.07f, 40, 6); await Disari();
        },
    };

    // Görev 7 sabahı: iki baba, iki kapı arasında
    static async Task YanlisAdres() { var k = new Vector3(2576f, 17.1f, -290.6f); await Git(k + Vector3.up * 6); Kur(Zemin(k), AcikYon(k, 5, 1)); Zaman(GunSaati.Vakit.Safak, Gokte(34, 130)); }
    static readonly string[] babalar = { "", "KafeMusterisi02", "Yuruyen05" };
    static GameObject Baba(int no, Vector3 yer, float bakis) { var g = Kucak(babalar[no], yer, bakis, false); foreach (var r in gecici.Last().GetComponentsInChildren<Renderer>()) r.sharedMaterial = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Prefabs/Yerlesim/" + (no == 1 ? "MaviKundak" : "KirmiziKundak") + ".prefab").GetComponentInChildren<Renderer>().sharedMaterials.Last(); return g; }

    static void Topla() { foreach (var g in gecici) if (g != null) Object.DestroyImmediate(g); gecici.Clear(); }
    static Bounds Kapsa(GameObject g) => g.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((p, q) => { p.Encapsulate(q); return p; });

    // Balondaki küçük yüzler: düz renk zemin önünde baş
    static readonly Dictionary<string, (string kalip, Color zemin)> yuzler = new Dictionary<string, (string, Color)>
    {
        ["Storky"] = ("", new Color(0.36f, 0.66f, 0.90f)), ["Janice"] = ("Janice01", new Color(0.30f, 0.62f, 0.52f)), ["Omar"] = ("Omar01", new Color(0.86f, 0.42f, 0.30f)), ["Simone"] = ("Simone01", new Color(0.72f, 0.24f, 0.22f)), ["Rakip"] = ("RakipKurye01", new Color(0.42f, 0.36f, 0.66f)), ["Mufettis"] = ("Mufettis01", new Color(0.46f, 0.52f, 0.62f)),
        ["Timmy"] = ("ParkCocuk01", new Color(0.40f, 0.70f, 0.44f)), ["TimmyAnne"] = ("KafeMusterisi01", new Color(0.86f, 0.58f, 0.66f)), ["Baba"] = ("HamakBaba01", new Color(0.36f, 0.46f, 0.72f)), ["Baba1"] = (babalar[1], new Color(0.34f, 0.52f, 0.86f)), ["Baba2"] = (babalar[2], new Color(0.86f, 0.36f, 0.32f)), ["Rosa"] = ("MayorRosa01", new Color(0.90f, 0.66f, 0.30f)), ["Anne"] = ("ParkAnne01", new Color(0.62f, 0.76f, 0.46f)), ["Kiz"] = ("KizCocuk01", new Color(0.58f, 0.46f, 0.78f)),
        ["Pip"] = ("Pip01", new Color(0.18f, 0.68f, 0.52f)), ["Edna"] = ("Edna01", new Color(0.80f, 0.46f, 0.62f)), ["Alder"] = ("SivilLeylek01", new Color(0.42f, 0.52f, 0.36f)), ["Percy"] = ("Percy01", new Color(0.52f, 0.62f, 0.80f)), ["Lucia"] = ("Lucia01", new Color(0.86f, 0.50f, 0.42f)), ["Rossi"] = ("Rossi01", new Color(0.78f, 0.28f, 0.22f)), ["Bianchi"] = ("Bianchi01", new Color(0.86f, 0.74f, 0.36f)),
        ["Cormac"] = ("Karabatak01", new Color(0.32f, 0.62f, 0.72f)), ["Hoopla"] = ("Ibibik01", new Color(0.62f, 0.46f, 0.70f)), ["Tubaci"] = ("PipKuzen01", new Color(0.84f, 0.58f, 0.24f)), ["Ordek"] = ("Ordek01", new Color(0.36f, 0.60f, 0.50f)), ["AnneOrdek"] = ("Ordek02", new Color(0.42f, 0.66f, 0.62f)), ["Marti"] = ("Marti01", new Color(0.30f, 0.52f, 0.72f)), ["Liman"] = ("Marti01", new Color(0.24f, 0.42f, 0.62f)), ["Iskelemarti"] = ("Marti04", new Color(0.52f, 0.60f, 0.70f)), ["Kaptan"] = ("Marti02", new Color(0.72f, 0.34f, 0.28f)),
        ["Gus"] = ("RakipKurye01", new Color(0.62f, 0.48f, 0.34f)), ["Degirmenci"] = ("Horoz01", new Color(0.72f, 0.62f, 0.36f)), ["Horoz"] = ("Horoz01", new Color(0.90f, 0.56f, 0.26f)), ["Komsu"] = ("Kizilgerdan01", new Color(0.46f, 0.44f, 0.66f)), ["Kuslar"] = ("Serce01", new Color(0.52f, 0.72f, 0.42f)), ["Postaci"] = ("Guvercin01", new Color(0.32f, 0.44f, 0.62f)), ["Guvercin"] = ("Guvercin01", new Color(0.62f, 0.66f, 0.74f)), ["Kaz"] = ("Kaz01", new Color(0.48f, 0.68f, 0.78f)),
        ["Turist"] = ("Halk001", new Color(0.30f, 0.68f, 0.72f)), ["Arkadas"] = ("OltaciCocuk01", new Color(0.52f, 0.72f, 0.40f)), ["Gorevli"] = ("Halk012", new Color(0.80f, 0.50f, 0.26f)), ["YeniKurye"] = ("Kurye01", new Color(0.36f, 0.66f, 0.90f)),
    };
    static async Task Yuz(string ad)
    {
        var (kalip, zemin) = yuzler[ad]; Kur(new Vector3(-2478, 400, 249), 0); await Git(P(0, 0)); Zaman(GunSaati.Vakit.Gunduz, Gokte(40, 150)); var g = kalip == "" ? Storky(P(0, 0), B(26), "Bekleme", 0.3f, true) : Kisi(kalip, P(0, 0), B(26), "Bekleme", 0.3f); bool kus = g.GetComponentsInChildren<Transform>(true).Any(x => x.name == "GagaAlt");
        var b = Kemik(g, "Bas").position + (kus ? Vector3.up * 0.06f + g.transform.forward * 0.07f : Vector3.up * 0.10f); Isik(PrimitiveType.Cube, b - Quaternion.Euler(0, yon, 0) * Vector3.forward * 1.5f, new Vector3(6, 6, 0.1f), zemin).transform.rotation = Quaternion.Euler(0, yon, 0); float o = g.transform.localScale.x;
        await Cek("Yuz_" + ad, b + Quaternion.Euler(0, yon, 0) * Vector3.forward * (kus ? 0.95f : 1.05f) * o, b, kus ? 27 : 28, bekle: 0.3f);
    }

    // Donakalmış yüz (Görev 5): ayrılmış gaga, geriye kaçan baş
    static async Task Saskin(string ad, string kim, float bakis)
    {
        await Fabrika(); Kur(kutular, 270); var g = kim == "" ? Storky(P(0, 0.2f), B(bakis), "Donakalma", 1.3f, true) : Kisi(kim, P(0, 0.2f), B(bakis), "Donakalma", 1.3f); GagaAc(g, 18); Egil(g, "Bas", Vector3.right, -6);
        await Cek(ad, P(0.03f, 1.15f, 0.96f), P(0, 0, 0.92f), 38, bakis * 0.5f); await Disari();
    }
    // Kundak yığını, sırılsıklam Storky, zarf
    static void Yigin(Vector3 yer) { for (int k = 0; k < 3; k++) for (int i = 0; i < 3 - k; i++) KundakKoy(yer + Quaternion.Euler(0, yon, 0) * new Vector3((i - (2 - k) * 0.5f) * 0.42f, 0.34f * k, 0), yon + 4 * i, 1, 1 + (i + k) % 2); }
    static GameObject Islak(Vector3 yer, float bakis)
    {
        var s = Storky(yer, bakis, "Bekleme", 0.4f, true); Egil(s, "Boyun1", Vector3.right, 14); var b = Kemik(s, "Soket_Bas").position; for (int i = 0; i < 6; i++) Isik(PrimitiveType.Sphere, b + s.transform.rotation * new Vector3(-0.10f + 0.04f * i, 0.07f - 0.02f * Mathf.Abs(i - 2.5f), 0.02f * (i % 2)), new Vector3(0.05f, 0.16f + 0.05f * (i % 3), 0.05f), yosun * (0.9f + 0.15f * (i % 2))).transform.rotation = s.transform.rotation * Quaternion.Euler(12, 0, 24 * (2.5f - i));
        Sac(18, yer + Vector3.up * 0.55f, new Vector3(0.34f, 0.40f, 0.12f), 0.05f, su); Isik(PrimitiveType.Cylinder, yer + Vector3.up * 0.012f, new Vector3(1.5f, 0.006f, 1.0f), su); return s;
    }
    // Janice'in mektubu: krem kâğıt, kırmızı başlık çizgisi, köşede mum mühür. Bos: yazıyı arayüz yazar
    static void MektupKagidi(Vector3 yer, Quaternion d, float olcek, bool bos = false)
    {
        void Kat(Vector3 p, Vector3 b, Color r) => Isik(PrimitiveType.Cube, yer + d * (p * olcek), b * olcek, r).transform.rotation = d;
        Kat(new Vector3(0, -0.002f, 0), new Vector3(0.434f, 0.004f, 0.314f), new Color(0.30f, 0.23f, 0.17f)); Kat(Vector3.zero, new Vector3(0.42f, 0.006f, 0.30f), new Color(0.99f, 0.965f, 0.89f)); Kat(new Vector3(0, 0.002f, 0.132f), new Vector3(0.42f, 0.006f, 0.024f), new Color(0.78f, 0.22f, 0.16f));
        if (!bos) for (int i = 0; i < 4; i++) Kat(new Vector3(i == 3 ? -0.07f : 0, 0.003f, 0.075f - 0.045f * i), new Vector3(i == 3 ? 0.18f : 0.32f, 0.006f, 0.012f), new Color(0.30f, 0.34f, 0.52f));
        Isik(PrimitiveType.Sphere, yer + d * (new Vector3(0.165f, 0.003f, -0.112f) * olcek), new Vector3(0.042f, 0.012f, 0.042f) * olcek, new Color(0.75f, 0.13f, 0.12f));
    }
    static void Zarf(Vector3 yer, float bakis, float olcek)
    {
        var d = Quaternion.Euler(0, bakis, -8); Isik(PrimitiveType.Cube, yer, new Vector3(0.34f, 0.22f, 0.012f) * olcek, new Color(0.96f, 0.92f, 0.80f)).transform.rotation = d; Sus(new[] { yer + d * new Vector3(-0.165f, 0.105f, 0.008f) * olcek, yer + d * new Vector3(0, -0.01f, 0.010f) * olcek, yer + d * new Vector3(0.165f, 0.105f, 0.008f) * olcek }, 0.007f * olcek, new Color(0.55f, 0.46f, 0.34f)); Isik(PrimitiveType.Sphere, yer + d * new Vector3(0, -0.01f, 0.008f) * olcek, new Vector3(0.06f, 0.06f, 0.02f) * olcek, new Color(0.75f, 0.13f, 0.12f)).transform.rotation = d;
    }
    // Patronun ofisi (zemini 202.8); sahnedeki Simoné gizlenir
    static async Task Ofis() { await Fabrika(); Sakla("Simone01", new Vector3(20.8f, 202.8f, -10.4f)); }
    static float MasaUstu() { Physics.SyncTransforms(); return Physics.RaycastAll(new Vector3(19.5f, 205f, -10.75f), Vector3.down, 2f).Select(h => h.point.y).Where(y => y > 203.1f && y < 203.9f).DefaultIfEmpty(203.55f).Max(); }
    static void SafakOdasi() { Lamba(orta + new Vector3(0, 1.7f, 0.6f) + Quaternion.Euler(0, yon, 0) * new Vector3(0.9f, 0, 1.3f), new Color(1f, 0.70f, 0.42f), 2.2f, 4f); }
    static Vector3 Baskan() => Zemin(new Vector3(3021.2f, 55.8f, 230.7f));
    // Fabrikanın önü, kamera binaya bakar
    static void Onu(Vector3 v) => Kur(Zemin(v), 195);
    static void Huzme(Vector3 yer, Vector3 yone, float boy, float genislik)
    {
        var g = new GameObject("GeciciHuzme", typeof(MeshFilter), typeof(MeshRenderer)); gecici.Add(g); g.GetComponent<MeshFilter>().sharedMesh = AvciHatti.KoniKur();
        g.GetComponent<Renderer>().sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Materials/Projektor.mat"); g.transform.SetPositionAndRotation(yer, Quaternion.LookRotation(yone)); g.transform.localScale = new Vector3(genislik, genislik, boy);
    }
    static async Task Fabrika() { await Kapidan("FabrikaIc"); foreach (var ad in new[] { "Janice01", "Omar01" }) { var t = Bul(ad, new Vector3(0, 200, 8)); if (t != null) t.gameObject.SetActive(false); } }

    // Storky'nin evi. Yatak yuva biçimindedir (ortası -2.93, -0.40); yorgan, battaniye modelinin büyütülmüş kopyasıdır
    static async Task Ev(string ad)
    {
        await Kapidan("StorkyEviIc"); var y = Vector3.up * 200;
        try
        {
            Lamba(y + new Vector3(-0.8f, 2.4f, 0.9f), new Color(1f, 0.88f, 0.70f), 1.4f, 6f);
            if (ad == "Acilis_17")
            {
                // Sırt üstü: ayakta duran model geriye yatırılır, boynundan aşağısı yorganın altındadır
                var s = Storky(y + new Vector3(-2.42f, 0.56f, -0.72f), 0, "Bekleme", 1f); s.transform.rotation = Quaternion.LookRotation(Vector3.up, Vector3.left); GozKis(s, 0.24f); GagaAc(s, 9); Egil(s, "Bas", Vector3.up, -58);
                Yorgan(y + new Vector3(-2.26f, 0.56f, -0.50f), 0, 1.12f, 0.30f, 0.55f);
                await Cek(ad, y + new Vector3(-2.72f, 1.36f, 0.02f), y + new Vector3(-3.30f, 0.62f, -0.76f), 40);
            }
            else if (ad == "Acilis_18")
            {
                var s = Storky(y + new Vector3(-1.1f, 0, 0.2f), 60, "Bekleme", 0.3f); Egil(s, "Bas", Vector3.forward, 14);
                await Cek(ad, y + new Vector3(0.12f, 1.02f, 0.95f), y + new Vector3(-1.05f, 0.88f, 0.2f), 40);
            }
            else if (ad == "Acilis_19")
            {
                var s = Storky(y + new Vector3(-1.05f, 0, 0.35f), 100, "Bekleme", 0.3f); Egil(s, "Boyun1", Vector3.right, 26); Egil(s, "Bas", Vector3.right, 22);
                await Cek(ad, y + new Vector3(0.95f, 1.35f, 2.05f), y + new Vector3(-1.35f, 0.70f, -0.15f), 48);
            }
            else if (ad == "Acilis_20")
            {
                // Mektup kapının altından yeni girmiş: önde kâğıt, arkada dönüp bakan Storky
                var m = Bul("Mektup01", y); if (m != null) m.gameObject.SetActive(false);
                var kapi = y + new Vector3(0, 0, 2.95f); MektupKagidi(kapi + new Vector3(0.10f, 0.012f, -0.72f), Quaternion.Euler(0, 192, 0), 1.35f); Isik(PrimitiveType.Cube, kapi + new Vector3(0, 0.012f, -0.05f), new Vector3(0.95f, 0.02f, 0.05f), new Color(1f, 0.93f, 0.70f));
                foreach (var x in new[] { -0.16f, 0.02f, 0.20f, 0.38f }) Sus(new[] { kapi + new Vector3(0.10f + x, 0.015f, -0.14f), kapi + new Vector3(0.10f + x, 0.015f, -0.02f) }, 0.012f, new Color(0.10f, 0.10f, 0.16f));
                var s = Storky(y + new Vector3(-0.42f, 0, 1.28f), 24, "Donakalma", 0.9f); Egil(s, "Boyun1", Vector3.right, 16); Egil(s, "Bas", Vector3.right, 16);
                await Cek(ad, y + new Vector3(0.40f, 1.02f, 3.34f), y + new Vector3(-0.06f, 0.36f, 1.80f), 57);
            }
            else if (ad == "Acilis_21")
            {
                // Kâğıt yakından; yazıyı bölüm verisi üstüne koyar
                var m = Bul("Mektup01", y); if (m != null) m.gameObject.SetActive(false);
                var yer = y + new Vector3(0, 0.012f, 2.0f); MektupKagidi(yer, Quaternion.Euler(0, 184, 0), 2.1f, true); var s = Storky(y + new Vector3(0.02f, 0, 2.78f), 180, "Bekleme", 0.4f); Egil(s, "Boyun1", Vector3.right, 14); Egil(s, "Bas", Vector3.right, 24);
                await Cek(ad, yer + new Vector3(0, 1.45f, 0.06f), yer + new Vector3(0, 0, 0.0f), 27);
            }
            else if (ad == "Acilis_22")
            {
                var m = Bul("Mektup01", y); if (m != null) m.gameObject.SetActive(false);
                var s = Storky(y + new Vector3(-0.2f, 0.16f, 0.9f), 28, "KanatVurus", 0.14f); GagaAc(s, 26); Egil(s, "Bas", Vector3.right, -14);
                await Cek(ad, y + new Vector3(0.40f, 0.72f, 2.75f), y + new Vector3(0.0f, 0.90f, 0.9f), 30);
            }
            else if (ad == "Acilis_23")
            {
                var m = Bul("Mektup01", y); if (m != null) m.gameObject.SetActive(false);
                var s = Storky(y + new Vector3(-0.1f, 0, 1.2f), 40, "Bekleme", 0.4f); GagaAc(s, 14); Egil(s, "Bas", Vector3.up, 34); Egil(s, "Bas", Vector3.forward, -10);
                await Cek(ad, y + new Vector3(0.75f, 1.0f, 2.95f), y + new Vector3(0.0f, 0.74f, 1.2f), 40);
            }
            else if (ad == "Acilis_24")
            {
                var s = Storky(y + new Vector3(0, 0, 1.6f), 12, "Bekleme", 0.4f); GagaAc(s, 24); Egil(s, "Bas", Vector3.right, -6);
                await Cek(ad, y + new Vector3(0.12f, 0.84f, 2.72f), y + new Vector3(0.0f, 0.86f, 1.6f), 44, 5);
            }
            else
            {
                var m = Bul("Mektup01", y); if (m != null) m.gameObject.SetActive(false);
                var s = Storky(y + new Vector3(0, 0, 2.2f), 172, "Bekleme", 0.4f); Egil(s, "Boyun1", Vector3.right, 16); Egil(s, "Bas", Vector3.right, 20);
                await Cek(ad, y + new Vector3(0.35f, 1.15f, 0.85f), y + new Vector3(0, 0.52f, 2.2f), 44);
            }
        }
        finally { await Disari(); }
    }

    static async Task CocukOdasi(string ad)
    {
        const string yol = "Assets/_Game/Scenes/IcMekan/CocukOdasi.unity"; var y = Vector3.up * 200;
        var o = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(yol, new LoadSceneParameters(LoadSceneMode.Additive)); while (!o.isDone) await Task.Yield();
        var sahne = SceneManager.GetSceneByPath(yol); var once = SceneManager.GetActiveScene(); foreach (var g in sahne.GetRootGameObjects()) { g.transform.position += y; if (g.CompareTag("EditorOnly")) g.SetActive(false); }
        var disGunes = Object.FindAnyObjectByType<Atmosfer>().gunes; SceneManager.SetActiveScene(sahne); disGunes.enabled = false; icerisi = true; Shader.SetGlobalVector("_StorkyIcKonum", y); Gizle();
        try
        {
            bool karanlik = ad == "Acilis_10", sabah = !ad.StartsWith("Acilis") && !ad.StartsWith("M5c"); bool timmy = ad.StartsWith("M5b") || ad.StartsWith("M5c"); string cocuk = timmy ? "ParkCocuk01" : "KizCocuk01", anne = ad.StartsWith("M5b") ? "KafeMusterisi01" : "ParkAnne01";
            if (karanlik) foreach (var l in sahne.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Light>())) l.enabled = false;
            // Gece penceresi: camın önüne koyu gök, ay ve yıldız konur. Açık pencerede (M5c) gök çıtaların da önündedir
            bool acikPencere = ad.StartsWith("M5c"); var gok = y + (acikPencere ? new Vector3(0, 0, 0.07f) : Vector3.zero);
            Isik(PrimitiveType.Cube, gok + new Vector3(-0.6f, 1.525f, -1.935f), new Vector3(0.86f, 1.10f, 0.01f), sabah ? new Color(0.55f, 0.82f, 1f) : new Color(0.06f, 0.10f, 0.28f)); if (!sabah) Isik(PrimitiveType.Cylinder, gok + (karanlik ? new Vector3(-0.60f, 1.60f, -1.927f) : new Vector3(-0.44f, 1.74f, -1.925f)), karanlik ? new Vector3(0.74f, 0.002f, 0.74f) : new Vector3(0.34f, 0.004f, 0.34f), ayRengi).transform.rotation = Quaternion.Euler(90, 0, 0);
            if (karanlik)
            {
                var g = Storky(Vector3.zero, 90, "Suzulme", 0.4f, false, true); g.transform.rotation = Quaternion.Euler(0, 90, 0) * Quaternion.Euler(-10, 0, 28); var m = new Material(Shader.Find("Universal Render Pipeline/Unlit")); m.SetColor("_BaseColor", new Color(0.05f, 0.07f, 0.16f)); foreach (var r in g.GetComponentsInChildren<Renderer>()) r.materials = r.sharedMaterials.Select(_ => m).ToArray();
                g.transform.parent.localScale = new Vector3(0.27f, 0.27f, 0.004f); g.transform.parent.position = y + new Vector3(-0.62f, 1.40f, -1.920f);
            }
            if (!sabah) foreach (var (a, b) in new[] { (-0.92f, 1.9f), (-0.8f, 1.6f), (-0.7f, 1.2f), (-0.3f, 1.35f), (-0.95f, 1.35f) }) Isik(PrimitiveType.Sphere, gok + new Vector3(a, b, -1.925f), Vector3.one * 0.018f, Color.white);
            if (!acikPencere) foreach (var b in new[] { new Vector3(0.035f, 1.12f, 0.03f), new Vector3(0.88f, 0.035f, 0.03f) }) Isik(PrimitiveType.Cube, y + new Vector3(-0.6f, 1.525f, -1.915f), b, karanlik ? new Color(0.10f, 0.09f, 0.14f) : new Color(0.45f, 0.30f, 0.20f));
            if (karanlik) { Lamba(y + new Vector3(-0.6f, 1.6f, -1.5f), new Color(0.50f, 0.66f, 1f), 1.5f, 3.5f); Lamba(y + new Vector3(0.6f, 2.2f, 1.5f), new Color(0.22f, 0.30f, 0.60f), 0.9f, 5f); }
            else if (sabah) { Lamba(y + new Vector3(-0.5f, 1.7f, -1.3f), new Color(1f, 0.93f, 0.76f), 2.4f, 5f); Lamba(y + new Vector3(-0.1f, 2.5f, 0.9f), new Color(0.85f, 0.92f, 1f), 1.5f, 6f); }
            else if (timmy) Lamba(y + new Vector3(-0.3f, 2.3f, 0.6f), lambaRengi, 0.9f, 5f); else Lamba(y + new Vector3(0.2f, 1.9f, 1.3f), lambaRengi, 1.6f, 5f);

            var yatakta = y + new Vector3(-0.62f, 0.52f, -0.62f);
            // Timmy'de yorgan ayak ucuna çekilir, çocuk yastığın üstünde birkaç cm yukarıdadır (yüzü ve kolları yorganın içine girmesin)
            GameObject Yatan() { Yorgan(y + new Vector3(-0.62f, 0.53f, timmy ? 0.02f : -0.13f), 90, timmy ? 0.84f : 0.90f, timmy ? 0.24f : 0.27f, 0.44f); return Kisi(cocuk, yatakta + (timmy ? new Vector3(0, 0.05f, 0) : Vector3.zero), 0, "Yatma", 0.5f); }
            GameObject Anne(float x, float z, float yon, string klip, float t, float yuk = 0) => Kisi(anne, y + new Vector3(x, yuk, z), yon, klip, t);

            // Yatakta doğrulmuş: bacaklar yorganın altında, gövde belden kalkık
            GameObject Dogrulan(float derece) { var k = Yatan(); Egil(k, "Omurga", Vector3.right, derece); Egil(k, "Bas", Vector3.right, 18); return k; }
            if (ad.StartsWith("M5b")) Lamba(y + new Vector3(-0.4f, 2.2f, 0.4f), new Color(1f, 0.95f, 0.88f), 1.9f, 3.5f);
            if (ad == "M5b_01") { var k = Dogrulan(62); AgizAc(k, 1.2f); Isik(PrimitiveType.Sphere, Kemik(k, "Bas").position + k.transform.up * 0.27f, new Vector3(0.09f, 0.10f, 0.09f), new Color(0.90f, 0.42f, 0.36f)); await Cek(ad, y + new Vector3(0.35f, 1.35f, 0.75f), y + new Vector3(-0.45f, 0.95f, -0.72f), 46); }
            else if (ad == "M5b_02")
            {
                var k = Dogrulan(66); AgizAc(k, 1.9f); Egil(k, "UstKol_R", Vector3.forward, 120); Egil(k, "UstKol_L", Vector3.forward, -120); Egil(k, "Bas", Vector3.up, 35); var a = Anne(0.75f, 0.15f, 262, "OturmaIcme", 0); klipInsan["Anlatma"].SampleAnimation(a, 0.6f); a.transform.SetPositionAndRotation(y + new Vector3(0.42f, 0, -0.10f), Quaternion.Euler(0, 236, 0)); Esya("Fincan01", Kemik(a, "El_R").position + Vector3.up * 0.02f, Quaternion.identity, 1.2f);
                await Cek(ad, y + new Vector3(0.10f, 1.45f, 1.55f), y + new Vector3(-0.12f, 1.02f, -0.60f), 44);
            }
            else if (ad == "M5b_03") { var k = Yatan(); KapakIndir(k, 125); Egil(k, "Bas", Vector3.up, 26); await Cek(ad, y + new Vector3(0.18f, 1.42f, 0.18f), y + new Vector3(-0.58f, 0.66f, -0.90f), 42); }
            else if (ad == "M5b_04")
            {
                var k = Yatan(); GozAc(k); Egil(k, "Bas", Vector3.right, 20); Egil(k, "Bas", Vector3.up, 24); var goz = y + new Vector3(0.22f, 1.40f, 0.62f); var tuy = y + new Vector3(-0.16f, 1.15f, -0.43f);
                BuyukTuy(tuy, Quaternion.LookRotation(goz - tuy) * Quaternion.Euler(0, 0, 52), 0.24f);
                await Cek(ad, goz, y + new Vector3(-0.50f, 0.80f, -0.60f), 44);
            }
            else if (ad.StartsWith("M5c"))
            {
                // Açık pencere: iki kanat içeri dönük, ay ışığı yatağa düşer
                foreach (var (x, a) in new[] { (-1.04f, -104f), (-0.16f, 104f) }) { var d = Quaternion.Euler(0, a, 0); var m = y + new Vector3(x, 1.525f, -1.90f); float e = x < -0.6f ? 1 : -1; foreach (var (p, b) in new[] { (new Vector3(0.215f, 0.53f, 0), new Vector3(0.43f, 0.05f, 0.035f)), (new Vector3(0.215f, -0.53f, 0), new Vector3(0.43f, 0.05f, 0.035f)), (new Vector3(0.02f, 0, 0), new Vector3(0.05f, 1.10f, 0.035f)), (new Vector3(0.41f, 0, 0), new Vector3(0.05f, 1.10f, 0.035f)) }) Isik(PrimitiveType.Cube, m + d * new Vector3(p.x * e, p.y, 0), b, new Color(0.45f, 0.30f, 0.20f)).transform.rotation = d; }
                Lamba(y + new Vector3(-0.6f, 1.7f, -1.4f), new Color(0.60f, 0.74f, 1f), 2.6f, 4f); var k = Yatan(); KapakIndir(k, 125);
                if (ad == "M5c_01")
                {
                    var s = Storky(y + new Vector3(0.22f, 0, -0.42f), 282, "Bekleme", 0.4f, true); Egil(s, "Boyun1", Vector3.right, 24); Egil(s, "Bas", Vector3.right, 18); GagaAc(s, 8); GozKis(s, 0.16f);
                    await Cek(ad, y + new Vector3(0.62f, 1.40f, 1.15f), y + new Vector3(-0.36f, 0.98f, -0.95f), 47);
                }
                else
                {
                    // Önde uyuyan Timmy ve düşen tüy, arkada pencereden çıkan Storky
                    Egil(k, "Bas", Vector3.up, 30); var goz = y + new Vector3(0.10f, 1.16f, 0.30f); var tuy = y + new Vector3(-0.02f, 1.14f, -0.55f); BuyukTuy(tuy, Quaternion.LookRotation(goz - tuy) * Quaternion.Euler(0, 0, 52), 0.20f);
                    var s = Storky(y + new Vector3(-0.60f, 0.98f, -1.74f), 182, "KanatVurus", 0.12f, true); s.transform.localScale *= 0.62f;
                    await Cek(ad, goz, y + new Vector3(-0.50f, 1.00f, -1.05f), 46);
                }
            }
            else if (ad == "Final_11")
            {
                Kisi("KizCocuk01", y + new Vector3(-0.05f, 0, -1.25f), 200, "Bekleme", 0.5f); var ku = y + new Vector3(-0.40f, 1.78f, -1.905f); Sus(new[] { ku + new Vector3(0.10f, 0.045f, 0), ku + new Vector3(0.045f, 0.03f, 0), ku, ku + new Vector3(-0.045f, 0.03f, 0), ku + new Vector3(-0.10f, 0.045f, 0) }, 0.014f, Color.white);
                await Cek(ad, y + new Vector3(0.35f, 1.35f, 0.75f), y + new Vector3(-0.40f, 1.28f, -1.9f), 42);
            }
            else if (ad == "Acilis_03") { Yatan(); await Cek(ad, y + new Vector3(-0.38f, 1.55f, -0.62f), y + new Vector3(-0.60f, 0.62f, -1.05f), 48); }
            else if (ad == "Acilis_04")
            {
                Yatan(); var a = Anne(0.25f, -0.45f, 285, "Tezgah", 1f); Egil(a, "Omurga", Vector3.right, 14); Egil(a, "Bas", Vector3.right, 14);
                await Cek(ad, y + new Vector3(0.75f, 1.65f, 1.05f), y + new Vector3(-0.35f, 0.85f, -0.75f), 48);
            }
            else if (ad == "Acilis_05")
            {
                var k = Yatan(); AgizAc(k, 1.6f); Egil(k, "Bas", Vector3.up, 32); var a = Anne(0.70f, 0.42f, 62, "Yurume", 0.2f); Egil(a, "Bas", Vector3.up, -62); Egil(a, "Omurga", Vector3.up, -28);
                await Cek(ad, y + new Vector3(-1.32f, 1.42f, 0.75f), y + new Vector3(-0.02f, 0.92f, -0.55f), 58);
            }
            else if (ad == "Acilis_06")
            {
                var a = Anne(0.75f, 0.3f, 225, "Bekleme", 0.5f); AgizAc(a, 4.5f); Egil(a, "Bas", Vector3.right, -5); var b = Kemik(a, "Bas").position;
                await Cek(ad, b + new Vector3(-0.72f, 0.10f, -0.62f), b + new Vector3(0, 0.08f, 0), 42);
            }
            else if (ad == "Acilis_07")
            {
                var k = Yatan(); Egil(k, "Bas", Vector3.up, 34); var a = Anne(0.30f, -0.62f, 296, "Konusma", 1f); Egil(a, "Bas", Vector3.up, 38); AgizAc(a, 1.2f);
                await Cek(ad, y + new Vector3(0.30f, 1.52f, 1.45f), y + new Vector3(-0.22f, 0.92f, -0.75f), 46);
            }
            else if (ad == "Acilis_08")
            {
                var k = Yatan(); GozAc(k); Egil(k, "Bas", Vector3.up, 26);
                await Cek(ad, y + new Vector3(-0.12f, 1.22f, -0.42f), y + new Vector3(-0.58f, 0.66f, -1.02f), 46);
            }
            else if (ad == "Acilis_09")
            {
                Yatan(); var a = Anne(0.12f, -1.02f, 270, "Tezgah", 1f); Egil(a, "Kalca", Vector3.right, 22); Egil(a, "Omurga", Vector3.right, 26); Egil(a, "Boyun", Vector3.right, 6); a.transform.position += new Vector3(-0.16f, 0.03f, -0.02f);
                await Cek(ad, y + new Vector3(-0.60f, 1.25f, 0.45f), y + new Vector3(-0.72f, 1.07f, -1.1f), 50);
            }
            else if (ad == "Son4_01")
            {
                var a = Kucak("ParkAnne01", y + new Vector3(0.02f, 0, -0.50f), 78, false); Egil(a, "Bas", Vector3.right, 14); AgizAc(a, 1.2f); var k = Kisi("KizCocuk01", y + new Vector3(0.78f, 0, -0.45f), 288, "Bekleme", 0.5f); Egil(k, "Bas", Vector3.right, -10);
                await Cek(ad, y + new Vector3(0.18f, 1.42f, 1.45f), y + new Vector3(0.20f, 1.14f, -0.5f), 48);
            }
            else if (ad == "Son4_02") { var k = Kisi("KizCocuk01", y + new Vector3(-0.10f, 0, 0.10f), 20, "Bekleme", 0.5f); AgizAc(k, 0.7f); var b = Kemik(k, "Bas").position; await Cek(ad, b + new Vector3(0.36f, 0.12f, 1.05f), b + new Vector3(0, 0.02f, 0), 42); }
            else
            {
                // Kız uyur; pencerede büyük ay ve önünde ince bir leylek gölgesi
                Yatan(); await Cek(ad, y + new Vector3(0.42f, 1.30f, 0.72f), y + new Vector3(-0.58f, 1.02f, -1.5f), 50);
            }
        }
        finally { SceneManager.SetActiveScene(once); disGunes.enabled = true; icerisi = false; Shader.SetGlobalVector("_StorkyIcKonum", Vector4.zero); await Task.Yield(); var k = SceneManager.UnloadSceneAsync(sahne); while (k != null && !k.isDone) await Task.Yield(); }
    }

    // Akış
    public static async Task<string> Yap(string adlar, string cikti)
    {
        klasor = cikti.TrimEnd('/') + "/"; Directory.CreateDirectory(klasor); kareler.Clear(); gecici.Clear(); icerisi = false;
        kam = Camera.main; leylek = Object.FindAnyObjectByType<LeylekHareket>(); klipLeylek = Klipler("Leylek"); klipInsan = Klipler("Insan");
        var takip = kam.GetComponent<LeylekKamera>(); takip.enabled = false; var sonuc = "";
        try
        {
            foreach (string ad in adlar == "" ? cekimler.Keys.Concat(yuzler.Keys.Select(y => "Yuz_" + y)).ToArray() : adlar.Split(','))
            {
                try { await (ad.StartsWith("Yuz_") ? Yuz(ad.Substring(4)) : cekimler[ad]()); sonuc += ad + " tamam; "; }
                catch (Exception h) { sonuc += ad + " HATA " + h.Message + " " + h.StackTrace.Split('\n')[0] + "; "; if (IcMekanGecisi.Iceride) await Disari(); }
                geceyiKapat?.Invoke(); foreach (var x in saklanan) if (x != null) x.SetActive(true); saklanan.Clear(); foreach (var g in gecici) if (g != null) Object.Destroy(g); gecici.Clear(); await Task.Yield();
            }
        }
        finally { foreach (var r in leylek.GetComponentsInChildren<Renderer>(true)) r.enabled = true; leylek.enabled = true; takip.enabled = true; }
        Toplu(); return sonuc;
    }

    static void Toplu()
    {
        const int en = 460, boy = 230, sutun = 3; int satir = (kareler.Count + sutun - 1) / sutun; if (satir == 0) return;
        var rt = new RenderTexture(en * sutun, boy * satir, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); RenderTexture.active = rt; GL.Clear(true, true, Color.white); GL.PushMatrix(); GL.LoadPixelMatrix(0, en * sutun, boy * satir, 0);
        for (int i = 0; i < kareler.Count; i++) { float o = Mathf.Min((en - 6f) / kareler[i].width, (boy - 6f) / kareler[i].height); Graphics.DrawTexture(new Rect(i % sutun * en, i / sutun * boy, kareler[i].width * o, kareler[i].height * o), kareler[i]); }
        GL.PopMatrix(); var t = new Texture2D(en * sutun, boy * satir, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, t.width, t.height), 0, 0); t.Apply(); RenderTexture.active = null;
        File.WriteAllBytes(klasor + "toplu.png", t.EncodeToPNG());
    }
}

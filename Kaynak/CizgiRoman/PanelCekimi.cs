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
        (g.GetComponentsInChildren<Transform>(true).Any(x => x.name == "GagaAlt") ? klipLeylek : klipInsan)[klip].SampleAnimation(g, t);
        g.transform.SetPositionAndRotation(y, d);
    }
    static void GagaAc(GameObject g, float derece = 22) => Kemik(g, "GagaAlt").Rotate(g.transform.right, derece, Space.World);
    static void AgizAc(GameObject g, float kat) { var a = Kemik(g, "Agiz"); var y = Quaternion.Inverse(a.rotation) * g.transform.up; a.localScale = Vector3.one + (Mathf.Abs(y.x) > 0.7f ? Vector3.right : Mathf.Abs(y.y) > 0.7f ? Vector3.up : Vector3.forward) * kat; }
    static void KapakIndir(GameObject g, float derece) { foreach (var ad in new[] { "GozKapak_L", "GozKapak_R" }) { var k = Kemik(g, ad); k.localRotation *= Quaternion.AngleAxis(derece, Quaternion.Inverse(k.rotation) * Vector3.Cross(g.transform.up, k.up).normalized); } }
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
                m.subMeshCount = v.subMeshCount; for (int j = 0; j < v.subMeshCount; j++) { var n = new Unity.Collections.NativeArray<int>(v.GetSubMesh(j).indexCount, Unity.Collections.Allocator.Temp); v.GetIndices(n, j); m.SetIndices(n.ToArray(), MeshTopology.Triangles, j); }
            }
            for (int i = 0; i < k.Length; i++) { var w = f.transform.TransformPoint(k[i]); var yerel = g.transform.InverseTransformPoint(w) * olcek; float r = kubbe ? Mathf.Sqrt(yerel.x * yerel.x + yerel.z * yerel.z) : Mathf.Abs(yerel.z); w.y += kabarma * Mathf.SmoothStep(1, 0, r / yariEn) - (r > yariEn ? (r - yariEn) * 0.6f : 0); k[i] = f.transform.InverseTransformPoint(w); }
            m.vertices = k; m.RecalculateNormals(); m.RecalculateBounds(); f.sharedMesh = m;
        }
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
        var ruzgar = Object.FindObjectsByType<ParticleSystemRenderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Where(r => r.name == "RuzgarSeritleri" && r.enabled).ToArray(); foreach (var r in ruzgar) r.enabled = false;
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Materials/CizgiRoman.mat"); if (mat == null) mat = new Material(Shader.Find("Storky/CizgiRoman"));
        var murekkep = new CizgiRomanMurekkep(mat, kam);
        var olcu = AssetDatabase.FindAssets("t:CizgiRomanVerisi").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<CizgiRomanVerisi>).SelectMany(v => v.sayfalar).SelectMany(x => x.paneller).First(p => p.ad == ad).yer; float kat = Mathf.Min(1.6f, 2048f / olcu.width);
        int w = Mathf.RoundToInt(olcu.width * kat / 4) * 4, h = Mathf.RoundToInt(olcu.height * kat / 4) * 4;
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 1 };
        kam.targetTexture = rt; kam.aspect = (float)w / h; murekkep.Ac(1); kam.Render(); murekkep.Kapat(); foreach (var r in ruzgar) r.enabled = true;
        RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = null;
        kam.targetTexture = null; kam.ResetAspect(); Object.Destroy(rt);
        File.WriteAllBytes(klasor + ad + ".png", t.EncodeToPNG()); kareler.Add(t);
    }

    // Setler
    static async Task Kapidan(string sahne)
    {
        IcMekanGecisi.Aktif.KapidanGec(Object.FindObjectsByType<KapiGecisi>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(k => k.icSahne == sahne));
        await Bekle(0.5f); while (IcMekanGecisi.Mesgul) await Task.Yield();
        icerisi = true; Gizle();
    }
    static async Task Disari() { if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon(); icerisi = false; await Bekle(0.5f); Gizle(); }
    static async Task Git(Vector3 yer) { leylek.Yerlestir(yer, 0); Gizle(); kam.transform.position = yer; await Bekle(1.5f); }
    static void Gizle() { leylek.enabled = false; foreach (var r in leylek.GetComponentsInChildren<Renderer>(true)) r.enabled = false; }

    // Gece: çekim için geçici ışık (oyunun gece ayarı görevlerle yapılacak)
    static Action geceyiKapat;
    static void Gece(Vector3 ayYonu)
    {
        var a = Object.FindAnyObjectByType<Atmosfer>(); var g = a.gunes; var eski = (a.gokTepe, a.gokUfuk, a.gokAlt, a.gunesPariltisi, a.pariltiGucu, g.color, g.intensity, g.transform.rotation, RenderSettings.ambientSkyColor, RenderSettings.ambientEquatorColor, RenderSettings.ambientGroundColor);
        a.gokTepe = new Color(0.035f, 0.07f, 0.22f); a.gokUfuk = new Color(0.16f, 0.27f, 0.52f); a.gokAlt = new Color(0.10f, 0.18f, 0.38f); a.gunesPariltisi = new Color(0.25f, 0.35f, 0.55f); a.pariltiGucu = 0.5f;
        g.color = new Color(0.66f, 0.80f, 1f); g.intensity = 0.95f; g.transform.rotation = Quaternion.LookRotation(-ayYonu);
        RenderSettings.ambientSkyColor = new Color(0.23f, 0.32f, 0.58f); RenderSettings.ambientEquatorColor = new Color(0.19f, 0.26f, 0.48f); RenderSettings.ambientGroundColor = new Color(0.08f, 0.10f, 0.22f);
        geceyiKapat = () => { a.gokTepe = eski.Item1; a.gokUfuk = eski.Item2; a.gokAlt = eski.Item3; a.gunesPariltisi = eski.Item4; a.pariltiGucu = eski.Item5; g.color = eski.Item6; g.intensity = eski.Item7; g.transform.rotation = eski.Item8; RenderSettings.ambientSkyColor = eski.Item9; RenderSettings.ambientEquatorColor = eski.Item10; RenderSettings.ambientGroundColor = eski.Item11; geceyiKapat = null; };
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
    static readonly Vector3 fabrika = new Vector3(-2620, 8, 380), storkyEvi = new Vector3(-2932, 5.6f, 472);
    static readonly Color ayRengi = new Color(1f, 0.96f, 0.82f), lambaRengi = new Color(1f, 0.80f, 0.58f);
    static void Ay(Vector3 yer, Vector3 yon, float yukari, float yan, float cap) => Isik(PrimitiveType.Sphere, yer + Quaternion.LookRotation(new Vector3(yon.x, 0, yon.z)) * Quaternion.Euler(-yukari, yan, 0) * Vector3.forward * 1300, Vector3.one * cap, ayRengi);

    static readonly Dictionary<string, Func<Task>> cekimler = new Dictionary<string, Func<Task>>
    {
        ["Acilis_01"] = async () =>
        {
            var bel = Bul("BelediyeBinasi02", new Vector3(2100, 0, 0)).position; var yer = bel + new Vector3(-215, 24, -95); var hedef = bel + new Vector3(-40, 14, 0); var yon = (hedef - yer).normalized;
            await Git(yer); await Bekle(1.5f); Gece(new Vector3(-0.6f, 0.55f, -0.2f).normalized); Yildizlar(yer, yon, 140);
            Isik(PrimitiveType.Sphere, yer + Quaternion.AngleAxis(24, Vector3.up) * yon * 1300 + Vector3.up * 330, Vector3.one * 170, ayRengi);
            await Cek("Acilis_01", yer, hedef + Vector3.up * 6, 36);
        },
        ["Acilis_02"] = async () =>
        {
            var ev = Bul("VillaEv02_Pembe", new Vector3(2795, 18, -119)); var on = ev.forward; var yer = ev.position + on * 21 + ev.right * 7 + Vector3.up * 3.2f; var hedef = ev.position + Vector3.up * 4.2f;
            await Git(yer); Gece((on * 0.5f + ev.right * 0.6f + Vector3.up * 0.6f).normalized); Yildizlar(yer, hedef - yer);
            kam.transform.SetPositionAndRotation(yer, Quaternion.LookRotation(hedef - yer)); kam.fieldOfView = 34;
            var olcu = Screen.height * 1.4f; Vector3 Isin(float x, float z) => new Vector3((x - 0.5f) * olcu + Screen.width * 0.5f, z * Screen.height, 0);
            foreach (var (x, z, yanan) in new[] { (0.71f, 0.33f, true), (0.33f, 0.32f, false), (0.52f, 0.32f, false) })
                if (Physics.Raycast(kam.ScreenPointToRay(Isin(x, z)), out var v, 60))
                {
                    var q = Quaternion.LookRotation(-on); Isik(PrimitiveType.Cube, v.point, new Vector3(1.2f, 1.6f, 0.24f), yanan ? new Color(1f, 0.83f, 0.42f) : new Color(0.07f, 0.10f, 0.25f)).transform.rotation = q; if (!yanan) continue;
                    foreach (var b in new[] { new Vector3(0.08f, 1.6f, 0.30f), new Vector3(1.2f, 0.08f, 0.30f) }) Isik(PrimitiveType.Cube, v.point, b, new Color(0.25f, 0.16f, 0.10f)).transform.rotation = q; Lamba(v.point + on * 1.4f, lambaRengi, 6f, 8f);
                }
            await Cek("Acilis_02", yer, hedef, 34);
        },
        ["Acilis_03"] = async () => await CocukOdasi("Acilis_03"),
        ["Acilis_04"] = async () => await CocukOdasi("Acilis_04"),
        ["Acilis_05"] = async () => await CocukOdasi("Acilis_05"),
        ["Acilis_06"] = async () => await CocukOdasi("Acilis_06"),
        ["Acilis_07"] = async () => await CocukOdasi("Acilis_07"),
        ["Acilis_08"] = async () => await CocukOdasi("Acilis_08"),
        ["Acilis_09"] = async () => await CocukOdasi("Acilis_09"),
        ["Acilis_10"] = async () => await CocukOdasi("Acilis_10"),
        ["Acilis_11"] = async () =>
        {
            var kule = Bul("CanKulesi", new Vector3(2100, 0, 200)).position; var yon = new Vector3(-0.8f, 0, 0.6f).normalized; var yer = kule - yon * 60 + Vector3.up * 34;
            await Git(yer); Gece(new Vector3(0.2f, 0.6f, -0.6f).normalized); Yildizlar(yer, yon, 140);
            var ay = Quaternion.LookRotation(yon) * Quaternion.Euler(-13, 12, 0) * Vector3.forward; Isik(PrimitiveType.Sphere, yer + ay * 1300, Vector3.one * 420, ayRengi);
            var s = Storky(yer + ay * 5.4f + Vector3.down * 0.62f, Quaternion.LookRotation(yon).eulerAngles.y - 90, "Suzulme", 0.4f, false, true); s.transform.rotation *= Quaternion.Euler(0, 0, 14);
            await Cek("Acilis_11", yer, yer + yon * 50 + Vector3.up * 4, 38);
        },
        ["Acilis_12"] = async () =>
        {
            var hedef = Bul("DenizFeneri", new Vector3(-2300, 0, 0)).position; var yer = new Vector3(-1450, 24, hedef.z - 60); var yon = (hedef - yer).normalized;
            await Git(yer); Gece(new Vector3(-0.4f, 0.5f, 0.5f).normalized); Yildizlar(yer, yon); Ay(yer, yon, 17, 13, 130);
            var s = Storky(yer + yon * 4.6f + Vector3.down * 1.25f + Vector3.Cross(Vector3.up, yon) * -0.7f, Quaternion.LookRotation(yon).eulerAngles.y + 14, "Suzulme", 0.5f, false, true); s.transform.rotation *= Quaternion.Euler(0, 0, -12);
            await Cek("Acilis_12", yer, yer + yon * 50 + Vector3.up * 1f, 44);
        },
        ["Acilis_13"] = async () =>
        {
            var yer = fabrika + new Vector3(34, 9, -62); var hedef = fabrika + new Vector3(4, 13, 10);
            await Git(yer); Gece(new Vector3(0.5f, 0.5f, -0.6f).normalized); Yildizlar(yer, hedef - yer); await Cek("Acilis_13", yer, hedef, 46, bekle: 2f);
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
            Gece(new Vector3(0.5f, 0.6f, 0.5f).normalized); Yildizlar(yer, ileri, 140); Ay(yer, ileri, 12, -20, 150);
            int n = 0; foreach (var (x, y, z, yon) in new[] { (-1.55f, -0.75f, 3.9f, 150f), (1.5f, -0.95f, 3.6f, 215f), (-4.6f, 0.4f, 9.5f, 150f), (4.9f, 0.2f, 10f, 215f), (-5.6f, 2.6f, 17f, 160f), (6.8f, 3.4f, 18f, 205f), (1.4f, -2.2f, 14f, 190f), (-9f, 0.6f, 26f, 150f), (11f, 0.4f, 28f, 220f), (-1.5f, -1.2f, 22f, 175f) }) { var s = Storky(yer + ileri * z + sag * x + yukari * y, yon, "KanatVurus", 0.07f * ++n % 0.55f, true, true); s.transform.rotation *= Quaternion.Euler(-18, 0, x > 0 ? -12 : 12); }
            await Cek("Acilis_15", yer, hedef, 50);
        },
        ["Acilis_16"] = async () =>
        {
            var cit = Bul("CitAhsap01", storkyEvi + new Vector3(-8, 0, 1)); var ust = cit.GetComponentsInChildren<Renderer>().Select(r => r.bounds).Aggregate((p, q) => { p.Encapsulate(q); return p; }); var h = new Vector3(ust.center.x, ust.max.y - 0.03f, ust.center.z);
            var yer = h + new Vector3(-1.35f, 0.62f, 1.15f); await Git(yer); var g = Koy(karakterler + "Horoz01.prefab", h, 300);
            await Cek("Acilis_16", yer, h + new Vector3(0.75f, 0.62f, 0.05f), 52);
        },
        ["Acilis_17"] = async () => await Ev("Acilis_17"),
        ["Acilis_18"] = async () => await Ev("Acilis_18"),
        ["Acilis_19"] = async () => await Ev("Acilis_19"),
        ["Acilis_20"] = async () => await Ev("Acilis_20"),
        ["Acilis_21"] = async () => await Ev("Acilis_21"),
        ["M1_01"] = async () =>
        {
            await Fabrika(); var o = new Vector3(4, 200, 9);
            var j = Kisi("Janice01", o, 130, "Selam", 0.8f); GagaAc(j); Storky(o + new Vector3(1.6f, 0, -0.5f), 285, "Bekleme", 0.3f); Kisi("Omar01", o + new Vector3(2.6f, 0, 0.9f), 240, "Bekleme", 0.6f);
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
            var j = Kisi("Janice01", b + new Vector3(1.0f, 0, -1.5f), 200, "Konusma", 1.2f); GagaAc(j, 16); var i = Kisi("LeylekIsci01", b + new Vector3(-0.35f, 0.42f, -0.05f), 180, "Oturma", 2f); GozKis(i, 0.5f); Storky(b + new Vector3(2.1f, 0, -1.2f), 240, "Bekleme", 0.8f);
            await Cek("M1_07", b + new Vector3(0.85f, 1.25f, -4.3f), b + new Vector3(0.95f, 0.75f, -0.8f), 41); await Disari();
        },
        ["M1_08"] = async () =>
        {
            var kule = Bul("KalkisKulesi01 (", new Vector3(-2525, 32, 32)).position; var tepe = kule + Vector3.up * 15; var yer = kule + new Vector3(13, 2.2f, 19); await Git(yer);
            var ileri = (tepe - yer).normalized; var s = Storky(yer + ileri * 5f + Vector3.Cross(Vector3.up, ileri).normalized * 0.9f + Vector3.down * 0.9f, 205, "KanatVurus", 0.12f, true, true); s.transform.rotation *= Quaternion.Euler(-20, 0, 10);
            await Cek("M1_08", yer, Vector3.Lerp(kule, tepe, 0.62f), 56);
        },
        ["M1_09"] = async () =>
        {
            var kule = Bul("KalkisKulesi01 (", new Vector3(-2525, 32, 32)).position; var o = kule + new Vector3(5.5f, 0, 11); if (Physics.Raycast(o + Vector3.up * 5, Vector3.down, out var z, 30)) o.y = z.point.y;
            await Git(o + Vector3.up * 2); var j = Kisi("Janice01", o, 60, "Konusma", 0.9f); GagaAc(j, 16); var s = Storky(o + new Vector3(1.25f, 0, -0.35f), 215, "Bekleme", 0.4f); Egil(s, "Boyun1", Vector3.right, -16); Egil(s, "Bas", Vector3.right, -24);
            await Cek("M1_09", o + new Vector3(1.75f, 0.45f, 1.75f), o + new Vector3(0.6f, 0.95f, 0), 46);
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
            var j = Kisi("Janice01", o, 250, "Selam", 0.8f); GagaAc(j, 16);
            await Cek("M1_12", o + new Vector3(-1.75f, 1.35f, 0.15f), o + new Vector3(0.75f, 0.72f, -0.55f), 48); await Disari();
        },
    };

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
                var s = Storky(y + new Vector3(-3.30f, 0.10f, -0.42f), 262, "Oturma", 1f); Egil(s, "Boyun1", Vector3.right, -30); Egil(s, "Bas", Vector3.right, -45); GozKis(s, 0.2f);
                Yorgan(y + new Vector3(-2.38f, 0.50f, -0.40f), 82, 1.45f, 0.42f, 0.75f, true);
                await Cek(ad, y + new Vector3(-2.45f, 3.1f, -0.3f), y + new Vector3(-2.95f, 0.5f, -0.42f), 42);
            }
            else if (ad == "Acilis_18")
            {
                var s = Storky(y + new Vector3(-1.1f, 0, 0.2f), 60, "Bekleme", 0.3f); Egil(s, "Bas", Vector3.forward, 14); GozKis(s, 0.28f);
                await Cek(ad, y + new Vector3(0.12f, 1.02f, 0.95f), y + new Vector3(-1.05f, 0.88f, 0.2f), 40);
            }
            else if (ad == "Acilis_19")
            {
                var s = Storky(y + new Vector3(-1.05f, 0, 0.35f), 100, "Bekleme", 0.3f); Egil(s, "Boyun1", Vector3.right, 26); Egil(s, "Bas", Vector3.right, 22); GozKis(s, 0.25f);
                await Cek(ad, y + new Vector3(0.95f, 1.35f, 2.05f), y + new Vector3(-1.35f, 0.70f, -0.15f), 48);
            }
            else if (ad == "Acilis_20")
            {
                var s = Storky(y + new Vector3(-0.35f, 0, 1.75f), 14, "Bekleme", 0.9f); Egil(s, "Boyun1", Vector3.right, 18); Egil(s, "Bas", Vector3.right, 16);
                await Cek(ad, y + new Vector3(0.75f, 0.95f, 4.25f), y + new Vector3(-0.02f, 0.40f, 2.85f), 66);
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
            bool karanlik = ad == "Acilis_10";
            if (karanlik) foreach (var l in sahne.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<Light>())) l.enabled = false;
            // Gece penceresi: camın önüne koyu gök, ay ve yıldız konur
            Isik(PrimitiveType.Cube, y + new Vector3(-0.6f, 1.525f, -1.935f), new Vector3(0.86f, 1.10f, 0.01f), new Color(0.06f, 0.10f, 0.28f)); Isik(PrimitiveType.Cylinder, y + new Vector3(-0.44f, 1.74f, -1.925f), new Vector3(0.34f, 0.004f, 0.34f), ayRengi).transform.rotation = Quaternion.Euler(90, 0, 0);
            foreach (var (a, b) in new[] { (-0.92f, 1.9f), (-0.8f, 1.6f), (-0.7f, 1.2f), (-0.3f, 1.35f), (-0.95f, 1.35f) }) Isik(PrimitiveType.Sphere, y + new Vector3(a, b, -1.925f), Vector3.one * 0.018f, Color.white);
            foreach (var b in new[] { new Vector3(0.035f, 1.12f, 0.03f), new Vector3(0.88f, 0.035f, 0.03f) }) Isik(PrimitiveType.Cube, y + new Vector3(-0.6f, 1.525f, -1.915f), b, karanlik ? new Color(0.10f, 0.09f, 0.14f) : new Color(0.45f, 0.30f, 0.20f));
            if (karanlik) { Lamba(y + new Vector3(-0.6f, 1.6f, -1.5f), new Color(0.50f, 0.66f, 1f), 1.5f, 3.5f); Lamba(y + new Vector3(0.6f, 2.2f, 1.5f), new Color(0.22f, 0.30f, 0.60f), 0.9f, 5f); }
            else Lamba(y + new Vector3(0.2f, 1.9f, 1.3f), lambaRengi, 1.6f, 5f);

            var yatakta = y + new Vector3(-0.62f, 0.52f, -0.62f);
            GameObject Yatan() { Yorgan(y + new Vector3(-0.62f, 0.53f, -0.13f), 90, 0.90f, 0.27f, 0.44f); return Kisi("KizCocuk01", yatakta, 0, "Yatma", 0.5f); }
            GameObject Oturan(float yon, float z = -0.95f) => Kisi("KizCocuk01", y + new Vector3(-0.62f, 0.12f, z), yon, "Oturma", 0.5f);
            GameObject Anne(float x, float z, float yon, string klip, float t, float yuk = 0) => Kisi("ParkAnne01", y + new Vector3(x, yuk, z), yon, klip, t);

            if (ad == "Acilis_03") { Yatan(); await Cek(ad, y + new Vector3(-0.38f, 1.55f, -0.62f), y + new Vector3(-0.60f, 0.62f, -1.05f), 48); }
            else if (ad == "Acilis_04")
            {
                Yatan(); var a = Anne(0.25f, -0.45f, 285, "Tezgah", 1f); Egil(a, "Omurga", Vector3.right, 14); Egil(a, "Bas", Vector3.right, 14);
                await Cek(ad, y + new Vector3(0.75f, 1.65f, 1.05f), y + new Vector3(-0.35f, 0.85f, -0.75f), 48);
            }
            else if (ad == "Acilis_05")
            {
                var k = Oturan(25); AgizAc(k, 1.6f); var a = Anne(0.95f, 0.55f, 40, "Yurume", 0.2f); Egil(a, "Bas", Vector3.up, -45);
                await Cek(ad, y + new Vector3(-1.35f, 1.45f, 1.85f), y + new Vector3(0.12f, 0.88f, -0.35f), 54);
            }
            else if (ad == "Acilis_06")
            {
                var a = Anne(0.75f, 0.3f, 225, "Bekleme", 0.5f); AgizAc(a, 4.5f); Egil(a, "Bas", Vector3.right, -5); var b = Kemik(a, "Bas").position;
                await Cek(ad, b + new Vector3(-0.72f, 0.10f, -0.62f), b + new Vector3(0, 0.08f, 0), 42);
            }
            else if (ad == "Acilis_07")
            {
                Oturan(70); var a = Anne(0.32f, -0.65f, 300, "Konusma", 1f); Egil(a, "Bas", Vector3.up, 38); AgizAc(a, 1.2f);
                await Cek(ad, y + new Vector3(0.15f, 1.35f, 1.35f), y + new Vector3(-0.12f, 0.98f, -0.8f), 48);
            }
            else if (ad == "Acilis_08")
            {
                var k = Oturan(20); KapakIndir(k, 62); Egil(k, "Bas", Vector3.forward, 9);
                await Cek(ad, y + new Vector3(-0.25f, 1.12f, 0.15f), y + new Vector3(-0.50f, 0.95f, -0.95f), 44);
            }
            else if (ad == "Acilis_09")
            {
                Yatan(); var a = Anne(0.12f, -1.02f, 270, "Tezgah", 1f); Egil(a, "Kalca", Vector3.right, 22); Egil(a, "Omurga", Vector3.right, 26); Egil(a, "Boyun", Vector3.right, 6); a.transform.position += new Vector3(-0.16f, 0.03f, -0.02f);
                await Cek(ad, y + new Vector3(-0.60f, 1.25f, 0.45f), y + new Vector3(-0.72f, 1.07f, -1.1f), 50);
            }
            else { Oturan(180); await Cek(ad, y + new Vector3(0.35f, 1.35f, 1.6f), y + new Vector3(-0.52f, 1.2f, -1.4f), 48); }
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
            foreach (string ad in adlar == "" ? cekimler.Keys.ToArray() : adlar.Split(','))
            {
                try { await cekimler[ad](); sonuc += ad + " tamam; "; }
                catch (Exception h) { sonuc += ad + " HATA " + h.Message + " " + h.StackTrace.Split('\n')[0] + "; "; if (IcMekanGecisi.Iceride) await Disari(); }
                geceyiKapat?.Invoke(); foreach (var g in gecici) if (g != null) Object.Destroy(g); gecici.Clear(); await Task.Yield();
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

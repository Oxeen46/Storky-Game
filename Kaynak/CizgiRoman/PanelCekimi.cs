// Çizgi roman panellerini oyunun kendi sahnelerinden çeker. Play açıkken:
// bash Kaynak/Oyna.sh dene Kaynak/CizgiRoman/PanelCekimi.cs PanelCekimi.Yap 60 '["Acilis_2,Acilis_3","<çıktı klasörü>"]'
// Her panel bir çekimdir: set açılır, kopya karakterler pozlanır, kamera konur, mürekkep görünüşüyle PNG yazılır. Kopyalar sonunda silinir.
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
    // Yalnızca göz kapağı kapanır; gövde pozu korunur
    static void GozKapa(GameObject g)
    {
        var hepsi = g.GetComponentsInChildren<Transform>(true); var poz = hepsi.Select(t => (t.localPosition, t.localRotation, t.localScale)).ToArray();
        klipLeylek["GozKirpma"].SampleAnimation(g, klipLeylek["GozKirpma"].length * 0.5f);
        for (int i = 0; i < hepsi.Length; i++) if (!hepsi[i].name.StartsWith("GozKapagi")) { hepsi[i].localPosition = poz[i].Item1; hepsi[i].localRotation = poz[i].Item2; hepsi[i].localScale = poz[i].Item3; }
    }
    static void Lamba(Vector3 yer, Color renk, float guc, float menzil)
    {
        var g = new GameObject("GeciciLamba"); gecici.Add(g); g.transform.position = yer; var l = g.AddComponent<Light>(); l.type = LightType.Point; l.color = renk; l.intensity = guc; l.range = menzil; l.shadows = LightShadows.None;
    }

    static async Task Cek(string ad, float en, float boy, Vector3 yer, Vector3 hedef, float fov, float yatis = 0, float bekle = 0.6f)
    {
        kam.transform.position = yer; kam.transform.rotation = Quaternion.LookRotation(hedef - yer) * Quaternion.Euler(0, 0, yatis); kam.fieldOfView = fov; kam.ResetAspect();
        await Bekle(bekle);
        var ruzgar = Object.FindObjectsByType<ParticleSystemRenderer>(FindObjectsInactive.Exclude, FindObjectsSortMode.None).Where(r => r.name == "RuzgarSeritleri" && r.enabled).ToArray(); foreach (var r in ruzgar) r.enabled = false;
        var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Game/Materials/CizgiRoman.mat"); if (mat == null) mat = new Material(Shader.Find("Storky/CizgiRoman"));
        var murekkep = new CizgiRomanMurekkep(mat, kam);
        int w = Mathf.RoundToInt(en * 1.6f / 4) * 4, h = Mathf.RoundToInt(boy * 1.6f / 4) * 4;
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

    // Çekimler
    static readonly Dictionary<string, Func<Task>> cekimler = new Dictionary<string, Func<Task>>
    {
        ["Acilis_1"] = async () =>
        {
            var bel = Bul("BelediyeBinasi02", new Vector3(2100, 0, 0)).position; var yer = bel + new Vector3(-215, 24, -95); var hedef = bel + new Vector3(-40, 14, 0); var yon = (hedef - yer).normalized;
            await Git(yer); await Bekle(1.5f); Gece(new Vector3(-0.6f, 0.55f, -0.2f).normalized); Yildizlar(yer, yon, 140);
            Isik(PrimitiveType.Sphere, yer + Quaternion.AngleAxis(24, Vector3.up) * yon * 1300 + Vector3.up * 330, Vector3.one * 170, new Color(1f, 0.96f, 0.82f));
            await Cek("Acilis_1", 1130, 480, yer, hedef + Vector3.up * 6, 42);
        },
        ["Acilis_2"] = async () => await CocukOdasi("Acilis_2"),
        ["Acilis_3"] = async () => await CocukOdasi("Acilis_3"),
        ["Acilis_4"] = async () =>
        {
            var kule = Bul("CanKulesi", new Vector3(2100, 0, 200)).position; var yon = new Vector3(-0.8f, 0, 0.6f).normalized; var yer = kule - yon * 60 + Vector3.up * 34;
            await Git(yer); Gece(new Vector3(0.2f, 0.6f, -0.6f).normalized); Yildizlar(yer, yon);
            var ay = Quaternion.LookRotation(yon) * Quaternion.Euler(-17, 17, 0) * Vector3.forward; Isik(PrimitiveType.Sphere, yer + ay * 1300, Vector3.one * 460, new Color(1f, 0.96f, 0.82f));
            var s = Storky(yer + ay * 5f + Vector3.down * 0.62f, Quaternion.LookRotation(yon).eulerAngles.y - 90, "Suzulme", 0.4f, false, true); s.transform.rotation *= Quaternion.Euler(0, 0, 14);
            await Cek("Acilis_4", 1130, 490, yer, yer + yon * 50 + Vector3.up * 5, 46);
        },
        ["Acilis_5"] = async () =>
        {
            var hedef = Bul("DenizFeneri", new Vector3(-2300, 0, 0)).position; var yer = new Vector3(-1450, 9, hedef.z - 60); var yon = (hedef - yer).normalized;
            await Git(yer + Vector3.up * 5); Gece(new Vector3(-0.4f, 0.5f, 0.5f).normalized); Yildizlar(yer, yon);
            Isik(PrimitiveType.Sphere, yer + Quaternion.Euler(0, -14, 0) * yon * 1300 + Vector3.up * 330, Vector3.one * 120, new Color(1f, 0.96f, 0.82f));
            await Cek("Acilis_5", 760, 480, yer, hedef + Vector3.up * 40, 34);
        },
        ["Acilis_6"] = async () =>
        {
            var fab = new Vector3(-2620, 8, 380); var yer = fab + new Vector3(45, 30, 95);
            await Git(yer); Gece(new Vector3(0.5f, 0.5f, 0.7f).normalized); Yildizlar(yer, fab - yer);
            var ileri = (fab + Vector3.up * 14 - yer).normalized; var sag = Vector3.Cross(Vector3.up, ileri).normalized;
            var s = Storky(yer + ileri * 3.6f + sag * 0.3f + Vector3.up * 0.28f, Quaternion.LookRotation(sag - ileri * 0.9f).eulerAngles.y, "Suzulme", 0.5f, true, true); s.transform.rotation *= Quaternion.Euler(-10, 0, -16);
            await Cek("Acilis_6", 1048, 480, yer, fab + Vector3.up * 14, 50);
        },
        ["Acilis_7"] = async () =>
        {
            await Kapidan("StorkyEviIc"); var yatak = Bul("KusYuvaYatak01", new Vector3(-3, 200, 0)).position; var calar = Bul("CalarSaat01", yatak); var saat = calar.position; calar.rotation = Quaternion.Euler(0, 48, 0);
            var s = Storky(yatak + new Vector3(-0.1f, 0.22f, 0.05f), 70, "Oturma", 1f); GozKapa(s); Egil(s, "Boyun1", Vector3.right, 48); Egil(s, "Boyun2", Vector3.right, 30); Egil(s, "Bas", Vector3.right, 12); GagaAc(s, 16);
            await Cek("Acilis_7", 760, 490, saat + new Vector3(0.95f, 0.55f, 1.05f), saat + new Vector3(0.12f, 0.08f, -0.55f), 52); await Disari();
        },
        ["M1_1"] = async () =>
        {
            await Fabrika(); var o = new Vector3(4, 200, 9);
            var j = Kisi("Janice01", o, 150, "Selam", 0.8f); GagaAc(j); Storky(o + new Vector3(1.7f, 0, -0.5f), 285, "Bekleme", 0.3f);
            await Cek("M1_1", 800, 480, o + new Vector3(1.5f, 1.1f, -2.35f), o + new Vector3(0.7f, 0.72f, 0), 42); await Disari();
        },
        ["M1_2"] = async () =>
        {
            await Fabrika(); var o = new Vector3(2.4f, 200, -1.1f);
            var j = Kisi("Janice01", o, 125, "Konusma", 0.6f); GagaAc(j); Storky(o + new Vector3(1.35f, 0, -0.35f), 300, "Bekleme", 1.1f);
            await Cek("M1_2", 1008, 480, o + new Vector3(1.0f, 1.2f, -2.5f), o + new Vector3(0.85f, 0.78f, 0.4f), 42); await Disari();
        },
        ["M1_3"] = async () =>
        {
            await Fabrika(); var b = Bul("KusBank01", new Vector3(-4.5f, 200, 12.4f)).position;
            var j = Kisi("Janice01", b + new Vector3(1.0f, 0, -1.5f), 200, "Konusma", 1.2f); GagaAc(j, 16); Kisi("LeylekIsci01", b + new Vector3(-0.35f, 0.42f, -0.05f), 180, "Oturma", 2f); Storky(b + new Vector3(2.1f, 0, -1.2f), 240, "Bekleme", 0.8f);
            await Cek("M1_3", 620, 490, b + new Vector3(0.75f, 1.25f, -4.3f), b + new Vector3(0.95f, 0.7f, -0.8f), 41); await Disari();
        },
        ["M1_4"] = async () =>
        {
            var kule = Bul("KalkisKulesi", new Vector3(-2620, 8, 380)); var y = kule.position; var yer = y + new Vector3(16, 2.2f, 26); await Git(yer);
            var g = kule.GetComponentsInChildren<Renderer>().Select(r => r.bounds.max.y).DefaultIfEmpty(y.y + 30).Max();
            var tepe = new Vector3(y.x, g, y.z); var ileri = (tepe - yer).normalized; var s = Storky(yer + ileri * 4.2f + Vector3.Cross(Vector3.up, ileri).normalized * 0.35f + Vector3.down * 1.75f, 205, "KanatVurus", 0.12f, true, true); s.transform.rotation *= Quaternion.Euler(-20, 0, 10);
            await Cek("M1_4", 330, 490, yer, Vector3.Lerp(y, tepe, 0.62f), 62);
        },
        ["M1_5"] = async () =>
        {
            await Fabrika(); var o = new Vector3(8, 200, 9);
            var s = Storky(o, 168, "Bekleme", 0.2f, true); Egil(s, "Bas", Vector3.forward, 10);
            await Cek("M1_5", 400, 490, o + new Vector3(-0.22f, 1.05f, -1.35f), o + new Vector3(0, 0.8f, 0), 42); await Disari();
        },
    };

    static async Task Fabrika() { await Kapidan("FabrikaIc"); foreach (var ad in new[] { "Janice01", "Omar01" }) { var t = Bul(ad, new Vector3(0, 200, 8)); if (t != null) t.gameObject.SetActive(false); } }

    static async Task CocukOdasi(string ad)
    {
        const string yol = "Assets/_Game/Scenes/IcMekan/CocukOdasi.unity"; var y = Vector3.up * 200;
        var o = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(yol, new LoadSceneParameters(LoadSceneMode.Additive)); while (!o.isDone) await Task.Yield();
        var sahne = SceneManager.GetSceneByPath(yol); var once = SceneManager.GetActiveScene(); foreach (var g in sahne.GetRootGameObjects()) { g.transform.position += y; if (g.CompareTag("EditorOnly")) g.SetActive(false); }
        var disGunes = Object.FindAnyObjectByType<Atmosfer>().gunes; SceneManager.SetActiveScene(sahne); disGunes.enabled = false; icerisi = true; Shader.SetGlobalVector("_StorkyIcKonum", y); Gizle();
        try
        {
            Lamba(y + new Vector3(0.2f, 1.9f, 1.3f), new Color(1f, 0.80f, 0.58f), 1.6f, 5f);
            var kiz = Kisi("KizCocuk01", y + new Vector3(-0.62f, 0.52f, -0.35f), 0, "Yatma", 0.5f);
            if (ad == "Acilis_2")
            {
                var a = Kisi("ParkAnne01", y + new Vector3(0.25f, 0, -0.35f), 285, "Tezgah", 1f); Egil(a, "Omurga", Vector3.right, 14); Egil(a, "Bas", Vector3.right, 14);
                await Cek(ad, 678, 480, y + new Vector3(0.95f, 1.75f, 1.75f), y + new Vector3(-0.45f, 0.75f, -0.6f), 50);
            }
            else
            {
                var a = Kisi("ParkAnne01", y + new Vector3(0.12f, 0, -0.75f), 270, "Tezgah", 1f); Egil(a, "Kalca", Vector3.right, 22); Egil(a, "Omurga", Vector3.right, 26); Egil(a, "Boyun", Vector3.right, 6); a.transform.position += new Vector3(-0.16f, 0.03f, -0.02f);
                await Cek(ad, 678, 490, y + new Vector3(-0.55f, 1.25f, 0.75f), y + new Vector3(-0.42f, 0.95f, -0.9f), 46);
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

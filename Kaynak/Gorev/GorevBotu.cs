using System; using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using System.Reflection; using System.Text; using UnityEngine; using UnityEngine.UIElements;
using UnityEngine.InputSystem; using UnityEngine.InputSystem.LowLevel;
// Görev akışını ışınlanarak yürüten deneme robotu
public static class BotAc
{
    public static string Ana(string a) // "adim;hiz;dur"  dur: bu adıma gelince biter
    {
        var p = a.Split(';'); var y = GorevYonetici.Aktif; int adim = int.Parse(p[0]);
        Kapa(); if (IcMekanGecisi.Iceride) IcMekanGecisi.Aktif.DunyayaDon();
        if (adim > 0) { OyunKaydi.GorevVer(adim); typeof(GorevYonetici).GetMethod("Baslat", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(y, new object[] { adim, adim >= 20, false }); }
        var b = new GameObject("BOT").AddComponent<Bot>(); UnityEngine.Object.DontDestroyOnLoad(b.gameObject);
        b.hiz = float.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture); b.dur = int.Parse(p[2]); if (p.Length > 3) b.yan = int.Parse(p[3]);
        return "bot basladi";
    }
    public static string Yan(string a) // "kimlik;hiz"  yan iş
    {
        var p = a.Split(';'); var y = GorevYonetici.Aktif; Kapa();
        var M = typeof(GorevYonetici); const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Instance;
        if (y.Simdi != 110) { OyunKaydi.GorevVer(110); M.GetMethod("Baslat", F).Invoke(y, new object[] { 110, true, false }); }
        var isler = (Array)M.GetProperty("Isler", F).GetValue(y); object bu = null;
        foreach (var i in isler) if ((int)i.GetType().GetProperty("Kimlik").GetValue(i) == int.Parse(p[0])) bu = i;
        var b = new GameObject("BOT").AddComponent<Bot>(); b.hiz = float.Parse(p[1], System.Globalization.CultureInfo.InvariantCulture); b.dur = 999; b.yan = int.Parse(p[0]);
        var vb = (GameObject)M.GetMethod("VerenBul", F).Invoke(y, new[] { bu }); var ls = UnityEngine.Object.FindAnyObjectByType<LeylekHareket>(); if (vb != null) { vb.SetActive(true); Vector3 q = vb.transform.position + vb.transform.forward * 2f; if (Physics.Raycast(q + Vector3.up * 2f, Vector3.down, out var hv, 5f, ~(1 << 2), QueryTriggerInteraction.Ignore)) q = hv.point; ls.Yerlestir(q, vb.transform.eulerAngles.y + 180f); }
        M.GetMethod("IsBaslat", F).Invoke(y, new[] { bu });
        return "yan basladi " + p[0];
    }
    public static string Kapa() { foreach (var g in UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None)) if (g.name == "BOT") UnityEngine.Object.DestroyImmediate(g); var k = InputSystem.GetDevice("TestKol"); if (k != null) InputSystem.RemoveDevice(k); Time.timeScale = 1f; return "ok"; }
}
public class Bot : MonoBehaviour
{
    public float hiz = 2f; public int dur, yan;
    const BindingFlags F = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
    static string klasor = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "StorkyBot") + "\\";
    GorevYonetici y; LeylekHareket l; Gamepad kol; float sonBas, sonEylem, sonDegisim, bas, fotoZamani; string onceki = ""; int foto; Texture2D pafta; int pn; bool bitti; bool basili;
    Label hedef; int takildi; string sonHedef = "", sonDers = ""; float hedefBasi;
    void Log(string s) { File.AppendAllText(klasor + "log.txt", (Time.unscaledTime - bas).ToString("0.0") + "  [" + y.Simdi + "] " + s + "\n"); }
    void Start()
    {
        y = GorevYonetici.Aktif; l = FindAnyObjectByType<LeylekHareket>(); kol = InputSystem.AddDevice<Gamepad>("TestKol"); bas = Time.unscaledTime;
        File.WriteAllText(klasor + "log.txt", ""); foreach (var f in Directory.GetFiles(klasor, "*.jpg")) File.Delete(f);
        hedef = (Label)typeof(GorevEkrani).GetField("hedefYazi", F).GetValue(y.GetComponent<GorevEkrani>());
        Application.logMessageReceived += Hata; StartCoroutine(Foto());
    }
    void Hata(string m, string iz, LogType t) { if (t == LogType.Exception || t == LogType.Error) Log("!!! " + m + " @ " + string.Join(" < ", iz.Split('\n').Where(z => z.Contains("Assets/_Game")).Take(3).Select(z => z.Substring(Math.Max(0, z.LastIndexOf('/') + 1))))); else if (t == LogType.Warning && m.StartsWith("GorevYonetici")) Log("! " + m); }
    void OnDestroy() { Application.logMessageReceived -= Hata; if (kol != null && kol.added) InputSystem.RemoveDevice(kol); }
    T Al<T>(object o, string ad) { var f = o.GetType().GetField(ad, F); return f != null ? (T)f.GetValue(o) : (T)o.GetType().GetProperty(ad, F).GetValue(o); }
    object Cagir(string ad, params object[] a) => typeof(GorevYonetici).GetMethods(F).First(m => m.Name == ad && m.GetParameters().Length == a.Length && (a.Length == 0 || a[0].GetType() == m.GetParameters()[0].ParameterType)).Invoke(y, a);
    void Kon(Vector3 p, float yaw) { l.Yerlestir(p, yaw); }
    void Bas(GamepadButton? b, Vector2 cubuk = default, float tetik = 0f) { var g = new GamepadState { leftStick = cubuk, rightTrigger = tetik }; if (b.HasValue) g = g.WithButton(b.Value); InputSystem.QueueStateEvent(kol, g); basili = b.HasValue; }
    string Durum()
    {
        if (GorevKartlari.Acik) return "KART"; if (CizgiRoman.Acik) return "CR"; if (Diyalog.Acik) return "DIYALOG"; if (IcMekanGecisi.Mesgul) return "GECIS";
        return "OYUN " + (hedef.resolvedStyle.display != DisplayStyle.None ? hedef.text : "");
    }
    void Update()
    {
        if (bitti) return;
        float t = Time.unscaledTime;
        if (y.Simdi >= dur || File.Exists(klasor + "dur")) { Log("BITTI dur"); Bitir(); return; }
        if (yan > 0 && t - bas > 3f && Al<object>(y, "suren") == null) { Log("YAN BITTI"); Bitir(); return; }
        if (Time.timeScale > 0f && Time.timeScale != hiz && !GorevKartlari.Acik && !CizgiRoman.Acik) Time.timeScale = hiz;
        if (Al<bool>(y, "donuk")) { DonukDers(t); return; }
        string d = Durum();
        if (d != onceki) { Log(d); onceki = d; fotoZamani = t + 0.9f; sonDegisim = t; }
        if (t - sonDegisim > 45f && takildi < 3) { takildi++; sonDegisim = t; Log("TAKILDI " + d + " storky " + l.transform.position + " " + l.AnlikDurum + " hedef " + Al<Vector3?>(y, "hedefYeri")); fotoZamani = t; if (takildi == 3) { Bitir(); return; } }
        if (d == "KART" && oynanan >= 2 && yan > 30) { fotoZamani = 0; if (t - sonDegisim > 1.5f) { Log("MINI SONUC"); Yaz(); Log("YAN BITTI"); y.StartCoroutine(Son()); bitti = true; } return; }
        if (d == "KART" || d == "CR" || d == "DIYALOG")
        {
            if (basili) { if (t - sonBas > 0.06f) Bas(null); }
            else if (t - sonBas > (d == "KART" ? 1.6f : 0.22f)) { Bas(GamepadButton.South); sonBas = t; }
            return;
        }
        if (yan > 0 && Time.timeScale > 0f && d.StartsWith("OYUN") && t - sonDegisim > 0.1f && l.GetComponent<LeylekGiris>().etkin && Ozel()) return;
        if (basili && t - sonBas > 0.06f) Bas(null);
        if (d == "GECIS" || Time.timeScale <= 0f || t - sonEylem < 0.35f || t - sonDegisim < 0.3f || !l.GetComponent<LeylekGiris>().etkin) return;
        string ders = (string)typeof(GorevYonetici).GetField("gorevDersi", F).GetValue(y);
        if (ders != null && ders != sonDers) { Log("  ders " + ders); sonDers = ders; }
        // Fren ve konma dersleri: hedefe havadan, kendi hızıyla yaklaşır
        if (y.Simdi == 11 && !IcMekanGecisi.Iceride && (Al<int>(y, "ipuclari") & 1 << 3) != 0 && (Al<int>(y, "ipuclari") & 1 << 4) == 0)
        {
            var he = Al<Vector3?>(y, "hedefYeri"); if (he == null) return; Vector3 fark = he.Value - l.transform.position; fark.y = 0;
            if (!yaklasti || l.AnlikDurum != LeylekHareket.Durum.Ucus) { yaklasti = true; Vector3 dk = new Vector3(0.3f, 0, -1).normalized; l.HavayaKoy(he.Value + dk * 150f + Vector3.up * 34f, Aci(-dk), 16f); FindAnyObjectByType<LeylekKamera>().IsinlanmayaUy(Aci(-dk)); }
            InputSystem.QueueStateEvent(kol, new GamepadState { leftStick = new Vector2(Mathf.Clamp(Mathf.DeltaAngle(l.Yaw, Aci(fark)) / 20f, -1, 1), 0f) }); return;
        }
        if (ders == null && y.Simdi == 11 && !IcMekanGecisi.Iceride && (Al<int>(y, "ipuclari") & 1 << 4) == 0)
        {
            var hh2 = Al<Vector3?>(y, "hedefYeri"); if (t - sonDegisim > 12f && hh2 != null && Vector3.Distance(l.transform.position, hh2.Value) > 200f) { l.HavayaKoy(hh2.Value + new Vector3(0, 45f, -150f), 0f, 16f); sonDegisim = t; }
            InputSystem.QueueStateEvent(kol, new GamepadState { leftStick = new Vector2(0, 0.3f) }); return;
        }
        if (ders != null && ders.StartsWith("ders.") && y.Simdi == 11)
        {
            bool acikA = (int)(t * 3f) % 2 == 0; var g = new GamepadState { leftStick = new Vector2(0, 1), rightTrigger = ders == "ders.hizlan" || ders == "ders.kos" ? 1f : 0f, leftTrigger = ders == "ders.kon" ? 1f : 0f };
            if (ders == "ders.kos" && t - sonEylem > 4f) { Kon(new Vector3(-2478f, 8.1f, 225f), 180f); sonEylem = t; } if ((ders == "ders.zipla" || ders == "ders.kalk" || ders == "ders.cirp") && acikA) g = g.WithButton(GamepadButton.South);
            if ((ders == "ders.suzul" || ders == "ders.cirp" || ders == "ders.hizlan") && l.transform.position.y < 30f) { l.HavayaKoy(new Vector3(-2478f, 70f, 225f), 180f, 15f); return; }
            if (ders == "ders.suzul") g.leftStick = Vector2.zero;
            InputSystem.QueueStateEvent(kol, g); if (ders != "ders.kon") return;
        }
        sonEylem = t;
        try { Eylem(); } catch (Exception e) { Log("BOT HATA " + e.GetBaseException().Message + e.GetBaseException().StackTrace?.Split('\n')[0]); }
    }
    // Donan eğitim: istenen tuşa basar
    bool yaklasti; string donukAnahtar; float donukBasi;
    void DonukDers(float t)
    {
        string k = (string)typeof(GorevEkrani).GetField("dersAnahtar", F).GetValue(y.GetComponent<GorevEkrani>()); if (k == null) return;
        if (k != donukAnahtar) { donukAnahtar = k; donukBasi = t; Log("DONUK " + k + " " + l.AnlikDurum + " y " + l.transform.position.y.ToString("0.0") + " hiz " + l.Hiz.ToString("0")); fotoZamani = t + 0.35f; Bas(null); }
        float g = t - donukBasi; if (g > 12f) { Log("DONUK KALDI " + k); donukBasi = t; }
        if (g < 0.7f || (int)(g * 5f) % 2 == 0) { InputSystem.QueueStateEvent(kol, new GamepadState()); return; }
        var s = new GamepadState();
        if (k == "ders.yuru") s.leftStick = new Vector2(0, 1); else if (k == "ders.bak") s.rightStick = new Vector2(1, 0); else if (k == "ders.hizlan") s.rightTrigger = 1f; else if (k == "ders.fren") s.leftTrigger = 1f; else if (k == "ders.kon") { s.leftTrigger = 1f; s.leftStick = new Vector2(0, -1); } else s = s.WithButton(GamepadButton.South);
        InputSystem.QueueStateEvent(kol, s); sonDegisim = t;
    }
    // OZEL-BAS
    // Yan görevlere özel hareketler: her karede çalışır; true dönerse genel robot durur
    float oz, ozT; int ozN, yonIsareti = -1; string ozMetin = "";
    void Gir(Vector2 c, float lt = 0, float rt = 0, params GamepadButton[] b) { var g = new GamepadState { leftStick = c, leftTrigger = lt, rightTrigger = rt }; foreach (var x in b) g = g.WithButton(x); InputSystem.QueueStateEvent(kol, g); basili = true; sonBas = Time.unscaledTime; }
    static Vector3 Yon(float a) => Quaternion.Euler(0, a, 0) * Vector3.forward;
    static float Aci(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
    T Ayar<T>(string ad) { var a = typeof(GorevYonetici).GetField("yanIki", F).GetValue(y); return (T)a.GetType().GetField(ad, F).GetValue(a); }
    static T Sabit<T>(string ad) => (T)typeof(GorevYonetici).GetField(ad, BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
    string Sayi() { var pl = y.GetComponent<GorevEkrani>(); var f = typeof(GorevEkrani).GetField("puanSayi", F) ?? typeof(GorevEkrani).GetFields(F).FirstOrDefault(q => q.FieldType == typeof(Label) && q.Name.ToLower().Contains("puan") && q.Name.ToLower().Contains("say")); return f == null ? "" : ((Label)f.GetValue(pl)).text; }
    int No() { var m = System.Text.RegularExpressions.Regex.Match(Sayi(), @"\d+"); return m.Success ? int.Parse(m.Value) : 0; }
    static Vector3 Yer(Vector3 p, float ust = 200f) => Physics.Raycast(new Vector3(p.x, ust, p.z), Vector3.down, out var h, 400f, ~(1 << 2), QueryTriggerInteraction.Ignore) ? h.point : p;
    int oynanan; float sonFoto; MiniOyun sonMini;
    static T Ic<T>(object o, string ad) { var t = o.GetType(); while (t != null) { var q = t.GetField(ad, F); if (q != null) return (T)q.GetValue(o); t = t.BaseType; } return default; }
    bool MiniRobot(MiniOyun o)
    {
        if (o != sonMini) { sonMini = o; oynanan++; Log("  mini " + o.GetType().Name + " " + oynanan); fotoZamani = Time.unscaledTime + 5f; }
        if (Time.unscaledTime - bas > 6f && fotoZamani <= 0f && (int)(Time.unscaledTime * 10) % 70 == 0 && Time.unscaledTime - sonFoto > 5f) fotoZamani = Time.unscaledTime;
        if (o.Bitti) { Bas(null); return true; } Vector3 s = l.transform.position;
        if (o is MiniKoridor)
        {
            // Sıradaki sırada önü kapalıysa en yakın boş göze döner
            float yanX = Ic<float>(o, "yanX"), yol = Ic<float>(o, "yol"), goz = Ic<float>(o, "gozEni"), sapma = Ic<float>(o, "sapma"), istenen = yanX; const int gs = 5;
            foreach (var r in (System.Collections.IList)Ic<object>(o, "siralar"))
            {
                if (Ic<float>(r, "yol") < yol + 1f) continue;
                var dolu = new bool[gs]; int n = Ic<int>(r, "sayi"); var en = (Array)Ic<object>(r, "engeller");
                for (int i = 0; i < n; i++) dolu[Mathf.Clamp(Mathf.RoundToInt(Ic<float>(en.GetValue(i), "sonX") / goz) + gs / 2, 0, gs - 1)] = true;
                float enAz = 1e9f; for (int k = 0; k < gs; k++) { float x = (k - gs / 2) * goz; if (!dolu[k] && Mathf.Abs(x - yanX) < enAz) { enAz = Mathf.Abs(x - yanX); istenen = x; } }
                break;
            }
            float fark = istenen - yanX, hedefSapma = Mathf.Clamp(fark * 9f, -55f, 55f), kd = Mathf.DeltaAngle(sapma, hedefSapma);
            if (Mathf.Abs(kd) > 25f) Gir(new Vector2(Mathf.Sign(kd), 0), 0, 0, kd > 0 ? GamepadButton.RightShoulder : GamepadButton.LeftShoulder); else Gir(new Vector2(Mathf.Clamp(kd / 10f, -1, 1), 0));
            return true;
        }
        if (o is MiniKurdele) { Vector3 d = Ic<Vector3>(o, "elmaYeri") - s; float a = Mathf.DeltaAngle(l.Yaw, Aci(d)); if (Mathf.Abs(a) > 40f) Gir(new Vector2(Mathf.Sign(a), 0), 0, 0, a > 0 ? GamepadButton.RightShoulder : GamepadButton.LeftShoulder); else Gir(new Vector2(Mathf.Clamp(a / 15f, -1, 1), 0)); return true; }
        if (o is MiniDart) { Vector3 m = Ic<Vector3>(o, "tahtaMerkezi"); if (Time.time > ozT) { ozT = Time.time + 5f; l.HavayaKoy(m + new Vector3(0, 7f, -9f), 0f, 11f); } else Gir(Vector2.zero, 1f); return true; }
        if (o is MiniTop) { var top = Ic<Transform>(o, "top"); if (Ic<bool>(o, "vuruldu") || Ic<float>(o, "sonucBekleme") > 0f || !Ic<bool>(o, "oynaniyor")) return true; Vector3 kale = Ic<Vector3>(o, "merkez") + new Vector3(oynanan % 2 == 0 ? 5f : -5f, 5f, 34f); Vector3 y0 = (kale - top.position); y0.y = 0; y0.Normalize(); if (Time.time > ozT && top.position.y < kale.y + 1f) { ozT = Time.time + 1.4f; l.HavayaKoy(top.position - y0 * 9f + Vector3.down * 0.5f, Aci(y0), 22f); } return true; }
        return false;
    }
    bool Ozel()
    {
        var mo = FindAnyObjectByType<MiniOyun>(); if (mo != null) return MiniRobot(mo);
        string m = hedef.resolvedStyle.display != DisplayStyle.None ? hedef.text : "";
        if (m != ozMetin) { ozMetin = m; oz = Time.time; ozN = 0; ozT = 0; }
        float t = Time.time - oz; var hy = Al<Vector3?>(y, "hedefYeri"); Vector3 s = l.transform.position;
        if (m.Contains("ducklings"))
        {
            if (Time.time < ozT) return true; ozT = Time.time + 0.8f;
            var o = FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(q => q.name.StartsWith("OrdekYavrusu01") && q.parent != null && !q.parent.name.StartsWith("OrdekYavrusu01")).OrderBy(q => q.GetInstanceID()).ToList();
            if (o.Count > 0) Kon(Yer(o[ozN++ % o.Count].position + Vector3.right * 1.5f, o[(ozN - 1) % o.Count].position.y + 3f), 0f); return true;
        }
        if (m.Contains("Lead them")) { if (Time.time > ozT && hy.HasValue) { ozT = Time.time + 6f; Kon(Yer(hy.Value, hy.Value.y + 3f), 0f); } return true; }
        if (m.Contains("runaway pigeon") && hy.HasValue) { l.HavayaKoy(hy.Value + Vector3.up * 0.3f + Vector3.right * 1.5f, l.Yaw, 12f); return true; }
        if ((m.Contains("bubble") || m.Contains("surfacing")) && hy.HasValue) { l.HavayaKoy(new Vector3(hy.Value.x + 2f, 6f, hy.Value.z), l.Yaw, 10f); return true; }
        if (m.Contains("face the way") && hy.HasValue)
        {
            int no = No(); var bak = Ayar<Vector3[]>("manzaraHedefleri")[no]; if (bak == Vector3.zero) bak = Ayar<Vector3>("canKulesi") + Vector3.up * 40f;
            float a = Aci(bak - hy.Value); if (Time.time > ozT) { ozT = Time.time + 2.5f; l.HavayaKoy(hy.Value - Yon(a) * 12f, a, 14f); FindAnyObjectByType<LeylekKamera>().IsinlanmayaUy(a); } return true;
        }
        if (m.Contains("click") && hy.HasValue)
        {
            bool yat = m.Contains("Roll"); float a = 0; var k = GameObject.Find("Kadraj"); if (k == null) return true; a = k.transform.eulerAngles.y + 90f; Vector3 p = k.transform.position - Vector3.up * (l.Merkez.y - s.y);
            // Geri sayım başlayınca 3. saniyede çerçevenin içinde olacak uzaklıktan geçer
            if (Vector3.Distance(s, p) > 48f || t > ozT) { ozT = t + 9f; ozN = 0; }
            if (ozN == 0) { ozN = 1; oz = Time.time; ozT = 9f; t = 0f; }
            if (t < 2.6f) l.HavayaKoy(p - Yon(a) * (yat ? 9f : 6f), a, 14f); else if (!yat && t < 3.4f) l.HavayaKoy(p, a, 14f);
            else if (yat && Mathf.Abs(Vector3.Dot(s - p, Yon(a))) < 1.2f && t < 3.4f) { var tr = l.transform; }
            Gir(Vector2.zero, 0, 0, yat ? new[] { GamepadButton.RightShoulder } : new GamepadButton[0]); return true;
        }
        if (m.Contains("first buoy") || m.Contains("buoy")) 
        {
            var a = 270f; float bx = Ayar<float>("slalomBasiX"), ar = Ayar<float>("samandiraAraligi"); int no = m.Contains("first") ? 0 : No(); var sam = GameObject.FindObjectsByType<Transform>(FindObjectsSortMode.None).FirstOrDefault(q => q.name.StartsWith("SamandiraKirmizi01") && q.parent != null && q.parent.name == "Gecici"); if (sam == null) return false;
            float z = sam.position.z - 5f, x = bx - no * ar; bool kir = no % 2 == 0;
            if (Time.time > ozT) { ozT = Time.time + 1.6f; l.HavayaKoy(new Vector3(x + 7f, 0.55f, z + (kir ? 9f : -9f)), a, 15f); } return true;
        }
        if (m.Contains("market") || m.Contains("swat"))
        {
            Vector3 o = Ayar<Vector3>("pazarMerkezi"); if (m.Contains("market") && Time.time > ozT) { ozT = Time.time + 3.5f; ozN++; float a = ozN % 2 == 0 ? 90f : 270f; l.HavayaKoy(new Vector3(o.x, Yer(o, 22f).y + 3.2f, o.z) - Yon(a) * 19f, a, 16f); }
            Gir(Vector2.zero, 0, 0, GamepadButton.RightShoulder); return true;
        }
        if (m.Contains("different moves") || m.Contains("show starts"))
        {
            Vector3 o = Ayar<Vector3>("gorevliYeri"); float d = Time.time - ozT; if (ozT == 0 || d > 3.2f) { ozT = Time.time; d = 0; ozN++; l.HavayaKoy(new Vector3(o.x, 95f, o.z) - Yon(ozN * 90f) * 40f, ozN * 90f, 26f); }
            switch (ozN % 4) { case 0: Gir(new Vector2(0, -yonIsareti), 0, 1f); if (d > 1f && l.Pitch > 5f) yonIsareti = -yonIsareti; break; case 1: Gir(Vector2.zero, 0, 0, (int)(d / 0.55f) % 2 == 0 ? GamepadButton.RightShoulder : GamepadButton.LeftShoulder); break; case 2: Gir(new Vector2(1, 0), 0, 0, GamepadButton.RightShoulder); break; default: Gir(Vector2.zero, d > 0.6f ? 1f : 0f, 0); break; }
            return true;
        }
        if (m.Contains("groaning (")) { if (Time.time < ozT) return true; ozT = Time.time + 1.5f; string ad = m.Contains("(1") ? "kislaYeri" : m.Contains("(2") ? "avluYeri" : "salonYeri"; Vector3 p = Sabit<Vector3>(ad); Kon(Yer(p, p.y + 4f), 0f); return true; }
        if (m.Contains("through the arches"))
        {
            var yo = FindAnyObjectByType<HalkaYolu>(); var ke = FindAnyObjectByType<AdaKemer>(); if (yo == null || ke == null || yo.Bitti) return true; var h = yo.halkalar[yo.No];
            if (Time.time > ozT && ke.Acik && ke.Evre < 0.25f) { ozT = Time.time + 2.2f; l.HavayaKoy(h.yer - Yon(h.yon) * 13f - Vector3.up * 0.4f, h.yon, 17f); } Gir(Vector2.zero, 0, 0, GamepadButton.RightShoulder); return true;
        }
        if (m.Contains("wide middle") || m.StartsWith("Watch Gus") || m.StartsWith("Your turn"))
        {
            Vector3 o = Sabit<Vector3>("kanyonOrtasi");
            if (!m.StartsWith("Your")) { if (Time.time > ozT) { ozT = Time.time + 3f; l.HavayaKoy(o + Vector3.up * 75f, 0f, 14f); } return true; }
            var ad = m.Substring(m.IndexOf(':') + 2).Split(new[] { ", " }, StringSplitOptions.None); string h = ad[Mathf.Min(No(), ad.Length - 1)];
            if (Time.time > ozT) { ozT = Time.time + 2.6f; l.HavayaKoy(o + Vector3.up * 75f, 0f, 16f); } float d = 2.6f - (ozT - Time.time); Hareket(h, d); return true;
        }
        if (m.StartsWith("Next bend"))
        {
            string h = m.Substring(m.IndexOf(':') + 2); if (!hy.HasValue) return true; var gu = FindAnyObjectByType<AdaGus>(); var yo = gu.yol; int n = 0; for (int i = 0; i < yo.Length; i++) if (Vector3.Distance(new Vector3(yo[i].x, 0, yo[i].z), new Vector3(hy.Value.x, 0, hy.Value.z)) < 1f) n = i;
            float a = Aci(yo[n + 1] - yo[n - 1]); if (Time.time > ozT) { ozT = Time.time + 3.5f; l.HavayaKoy(yo[n] - Yon(a) * 30f + Vector3.up * 14f, a, 15f); } { float dd = 3.5f - (ozT - Time.time); if (dd < 1.25f || h == "Climb") Hareket(h, dd); else { Bas(null); if (dd < 2.4f && h == "Dive") Hareket("Climb", dd); } } return true;
        }
        if (m.Contains("map pieces") && hy.HasValue) { l.HavayaKoy(hy.Value - Vector3.up * 0.5f, l.Yaw, 10f); return true; }
        if (m.Contains("between the stone") && hy.HasValue) { Vector3 ba = Sabit<Vector3>("batiYigini"), de = Sabit<Vector3>("doguYigini"); float a = Aci(de - ba) + 90f; if (Time.time > ozT) { ozT = Time.time + 2f; l.HavayaKoy(new Vector3(hy.Value.x, 0.35f, hy.Value.z) - Yon(a) * 12f, a, 15f); } return true; }
        if (m.Contains("Ride the wind") && hy.HasValue) { l.HavayaKoy(hy.Value, l.Yaw, 10f); return true; }
        if (m.Contains("Dive steeply") && hy.HasValue) { if (ozN == 0) { ozN = 1; l.HavayaKoy(hy.Value - Yon(0) * 55f + Vector3.up * 90f, 0f, 22f); } else if (t < 1.6f) Hareket("Dive", t); else if (ozN == 1) { ozN = 2; Kon(Yer(hy.Value, hy.Value.y + 4f), 0f); } else if (t > 6f) oz = Time.time + (ozN = 0); return true; }
        if (m.Contains("Herd the birds"))
        {
            var su = FindObjectsByType<AdaSuru>(FindObjectsSortMode.None).FirstOrDefault(q => q.yol != null); if (su == null) return true; Vector3 o = su.TarlaMerkezi; Vector3 en = su.yol[0]; float eb = 1e9f; for (int i = 0; i + 1 < su.yol.Length; i++) for (float f = 0; f <= 1; f += 0.1f) { Vector3 q = Vector3.Lerp(su.yol[i], su.yol[i + 1], f); float u = Vector2.Distance(new Vector2(q.x, q.z), new Vector2(o.x, o.z)); if (u < eb) { eb = u; en = q; } }
            float a = Aci(new Vector3(en.x - o.x, 0, en.z - o.z)); if (Time.time > ozT) { ozT = Time.time + 1.5f; l.HavayaKoy(new Vector3(o.x, Yer(o, 80f).y + 3f, o.z) - Yon(a) * 14f, a, 12f); } return true;
        }
        if (m.Contains("between the sails") && hy.HasValue)
        {
            var de = Al<AdaDon>(y, "degirmenKanadi"); if (Time.time > ozT) { ozT = Time.time + 2.2f; ozN++; Vector3 n = de.Eksen, q = de.Merkez + de.Donus * (Quaternion.Euler(0, 0, ozN % 4 * 90f) * Vector3.right * 6f); bool ters = ozN % 2 == 0; Vector3 g = ters ? -n : n; l.HavayaKoy(q - g * 6f - Vector3.up * (l.Merkez.y - s.y), Aci(g), 18f); } return true;
        }
        return false;
    }
    void Hareket(string h, float d)
    {
        if (d < 0.25f) { Gir(Vector2.zero); return; }
        if (h == "Dive" || h == "Climb") { float isa = h == "Dive" ? -1 : 1; if (d > 0.9f && d < 1f && l.Pitch * isa < -5f) yonIsareti = -yonIsareti; Gir(new Vector2(0, isa * -yonIsareti), 0, h == "Climb" ? 1f : 0f); }
        else if (h == "Bank left") Gir(Vector2.zero, 0, 0, GamepadButton.LeftShoulder); else if (h == "Bank right") Gir(Vector2.zero, 0, 0, GamepadButton.RightShoulder); else Gir(new Vector2(1, 0), 0, 0, GamepadButton.RightShoulder);
    }
    // OZEL-SON
    Vector3 sonP; int ayni;
    static bool Yok(UnityEngine.Object o) => o == null;
    void Eylem()
    {
        Vector3 s = l.transform.position;
        var yol = FindObjectsByType<HalkaYolu>(FindObjectsSortMode.None).FirstOrDefault(q => !q.Bitti);
        if (yol != null) { var h = yol.halkalar[yol.No]; if (yan == 23) { Termik.Bul(h.yer, out float to); Log("  halka " + yol.No + " iyi " + yol.Gecilen + " termik " + to.ToString("0.0") + " yer " + h.yer + " s " + s + " " + l.AnlikDurum); } Vector3 on = Quaternion.Euler(0, h.yon, 0) * Vector3.forward; l.HavayaKoy(h.yer - on * (yan == 23 ? 5f : 9f) - Vector3.up * 0.5f, h.yon, 16f); if (yan != 23) sonEylem += 0.6f; return; }
        var pk = FindAnyObjectByType<MatematikParkuru>();
        if (pk != null && !pk.Bitti) { var q = pk.sorular[pk.No]; Vector3 on = Quaternion.Euler(0, q.yon, 0) * Vector3.forward; l.HavayaKoy(pk.Merkez(pk.No, q.dogruSolda) - on * 8f - Vector3.up * 0.6f, q.yon, 18f); sonEylem += 0.5f; return; }
        var tk = FindAnyObjectByType<TakipKurye>();
        if (tk != null && tk.enabled && !tk.Kondu && (tk.Isaret || tk.Bakiyor)) { l.HavayaKoy(tk.transform.position + tk.transform.right * 75f + Vector3.up * 6f, tk.transform.eulerAngles.y, 16f); return; }
        if (tk != null && tk.enabled && !tk.Kondu) { Vector3 g = -tk.transform.forward; g.y = 0; l.HavayaKoy(tk.transform.position + g.normalized * 85f + Vector3.up * 14f, tk.transform.eulerAngles.y, 16f); return; }
        var par = FindObjectsByType<ParasutluKundak>(FindObjectsSortMode.None).Where(k => k.Havada).OrderBy(k => k.transform.position.y).FirstOrDefault();
        if (par != null) { l.HavayaKoy(par.transform.position + new Vector3(2f, 1.5f, -2f), 0f, 14f); return; }
        Vector3? hy = Al<Vector3?>(y, "hedefYeri");
        var noktalar = EtkilesimNoktasi.Acik.Where(n => n != null && n.isActiveAndEnabled && n.Kullanilabilir).ToList();
        if (IcMekanGecisi.Iceride)
        {
            var kn = noktalar.OfType<KonusmaNoktasi>().OrderBy(n => Vector3.Distance(n.transform.position, s)).FirstOrDefault(n => Vector3.Distance(n.transform.position, s) < 60f);
            if (hy == null && kn != null) { Yanina(kn.transform); kn.Etkiles(); return; }
            var ck = noktalar.OfType<KapiGecisi>().FirstOrDefault(k => k.Cikis); if (ck != null) { ck.Etkiles(); sonEylem += 1f; } return;
        }
        if (hy == null || Al<bool>(y, "serbestGun") )
        {
            if (Al<bool>(y, "serbestGun")) { var jn = noktalar.OfType<KonusmaNoktasi>().FirstOrDefault(n => n.name.StartsWith("Janice")); if (jn != null) { Yanina(jn.transform); jn.Etkiles(); } else Kon(Al<Vector3>(y, "anaYeri") + new Vector3(-6f, 0f, -4f), 0f); return; }
            string gizli = hedef.text.Contains("three signs") ? "Kapi3" : hedef.text.Contains("mustard") ? "Kapi6" : null;
            if (gizli == null) return; hy = Kapi(gizli);
        }
        else if (hedef.text.Contains("three signs")) hy = Kapi("Kapi3"); else if (hedef.text.Contains("mustard")) hy = Kapi("Kapi6");
        Vector3 p = hy.Value;
        var ku = noktalar.OfType<Kundak>().OrderBy(k => Vector3.Distance(k.transform.position, p)).FirstOrDefault(k => Vector3.Distance(k.transform.position, p) < 2.5f);
        if (ku != null) { Yanina(ku.transform, 1.3f); ku.Etkiles(); sonEylem += 1.5f; return; }
        var ko = noktalar.OfType<KonusmaNoktasi>().OrderBy(k => Vector3.Distance(k.transform.position, p)).FirstOrDefault(k => Vector3.Distance(k.transform.position, p) < 3f);
        if (ko != null) { Yanina(ko.transform); ko.Etkiles(); sonEylem += 1f; return; }
        var kp = noktalar.OfType<KapiGecisi>().FirstOrDefault(k => Vector3.Distance(k.transform.position, p) < 3f);
        if (kp != null) { Kon(kp.transform.position + kp.transform.forward * 1.5f, 0f); kp.Etkiles(); sonEylem += 1.5f; return; }
        if (yan > 0 && Vector3.Distance(p, sonP) < 6f && ++ayni > 3) { float a = ayni * 67f; Vector3 on = Quaternion.Euler(0, a, 0) * Vector3.forward; float ust = ayni % 3 * 2f; l.HavayaKoy(p - on * 14f + Vector3.up * (0.5f + ust), a, 24f); if (ayni % 10 == 4) Log("  icinden uc " + p + " " + hedef.text); sonEylem += 0.7f; return; }
        if (Vector3.Distance(p, sonP) >= 6f) { ayni = 0; sonP = p; }
        if (Vector3.Distance(s, p) > 0.8f) { Log("  git " + p + " " + hedef.text); if (Physics.Raycast(p + Vector3.up * 1.5f, Vector3.down, out var hh, 4f, ~(1 << 2), QueryTriggerInteraction.Ignore)) Kon(hh.point, l.Yaw); else { l.HavayaKoy(p - l.transform.forward * 8f, l.Yaw, 15f); } }
        sonEylem += 0.3f;
    }
    Vector3 Kapi(string ad) { var k = Al<Transform>(y, "yerler").Find(ad); return k.position + k.forward * 4.5f; }
    void Yanina(Transform t, float u = 1.7f) { for (int i = 0; i < 8; i++) { Vector3 q = t.position + Quaternion.Euler(0, t.eulerAngles.y + i * 45f, 0) * Vector3.forward * u; if (Physics.Raycast(q + Vector3.up * 1.2f, Vector3.down, out var h, 2.4f, ~(1 << 2), QueryTriggerInteraction.Ignore) && !Physics.CheckSphere(h.point + Vector3.up * 0.8f, 0.3f, ~(1 << 2), QueryTriggerInteraction.Ignore)) { Kon(h.point, Quaternion.LookRotation(new Vector3(t.position.x - q.x, 0, t.position.z - q.z)).eulerAngles.y); return; } } Log("  yer yok " + t.name); Kon(t.position + t.forward * u, t.eulerAngles.y + 180f); }
    IEnumerator Son() { yield return new WaitForEndOfFrame(); var e = ScreenCapture.CaptureScreenshotAsTexture(); File.WriteAllBytes(klasor + "pafta9.jpg", e.EncodeToJPG(70)); bitti = false; Bitir(); }
    void Bitir() { bitti = true; Bas(null); Time.timeScale = 1f; Yaz(); File.WriteAllText(klasor + "bitti.txt", "x"); Destroy(gameObject, 0.5f); }
    IEnumerator Foto()
    {
        while (true)
        {
            yield return new WaitForEndOfFrame();
            if (fotoZamani <= 0f || Time.unscaledTime < fotoZamani) continue;
            fotoZamani = 0f; sonFoto = Time.unscaledTime;
            var e = ScreenCapture.CaptureScreenshotAsTexture(); var rt = RenderTexture.GetTemporary(640, 360); Graphics.Blit(e, rt); Destroy(e);
            if (pafta == null) { pafta = new Texture2D(1920, 1440, TextureFormat.RGB24, false); pafta.SetPixels(new Color[1920 * 1440]); pn = 0; }
            var o = RenderTexture.active; RenderTexture.active = rt; pafta.ReadPixels(new Rect(0, 0, 640, 360), pn % 3 * 640, 1080 - pn / 3 * 360); RenderTexture.active = o; RenderTexture.ReleaseTemporary(rt);
            Log("  foto " + (foto / 12) + "." + (pn + 1)); foto++; pn++;
            if (pn == 12) Yaz();
        }
    }
    void Yaz() { if (pafta == null) return; pafta.Apply(); File.WriteAllBytes(klasor + "pafta" + ((foto - 1) / 12) + ".jpg", pafta.EncodeToJPG(80)); Destroy(pafta); pafta = null; }
}

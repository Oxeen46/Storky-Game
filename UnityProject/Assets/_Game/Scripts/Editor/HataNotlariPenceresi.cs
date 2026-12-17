using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Hata notları penceresi (Safa, Oturum 30): test oyuncularının HataNotlari klasörlerindeki Notlar.csv dosyalarını listeler,
// Sahne görünümünü rapora götürür, Play modunda leyleği ışınlar. Yerleşim testi bitince HataBildirimi ile birlikte kaldırılır.
public class HataNotlariPenceresi : EditorWindow
{
    // Veri
    class Rapor
    {
        public string kisi, tur, bolge, notMetni, goruntu, durum;
        public int no;
        public Vector3 konum, kameraKonum;
        public float pitch, yaw;
        public string Anahtar => kisi + "/" + no;
    }

    // Ayarlar
    const string kokAnahtari = "Storky.HataNotlari.Kok";
    const float gitUzakligi = 6f;
    static readonly Color[] turRenkleri =
    {
        new Color(0.95f, 0.45f, 0.15f), new Color(0.90f, 0.20f, 0.25f), new Color(0.55f, 0.40f, 0.20f), new Color(0.65f, 0.35f, 0.85f),
        new Color(0.20f, 0.70f, 0.90f), new Color(0.35f, 0.80f, 0.35f), new Color(0.90f, 0.85f, 0.25f),
    };

    string kokKlasor;
    string turFiltresi = "";
    bool tamamlananlariGizle;
    Vector2 kaydirma;
    readonly List<Rapor> raporlar = new List<Rapor>();
    readonly HashSet<string> tamamlananlar = new HashSet<string>();

    [MenuItem("Storky/Dunya/Hata notlari")]
    static void Ac()
    {
        var p = GetWindow<HataNotlariPenceresi>("Hata notlari");
        p.minSize = new Vector2(620f, 300f);
    }

    static string VarsayilanKok() =>
        Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Others/Storky-Others/HataNotlari"));

    // Pencere yaşamı
    void OnEnable()
    {
        kokKlasor = EditorPrefs.GetString(kokAnahtari, VarsayilanKok());
        SceneView.duringSceneGui += SahneCiz;
        Yenile();
    }

    void OnDisable()
    {
        SceneView.duringSceneGui -= SahneCiz;
        SceneView.RepaintAll();
    }

    // Okuma
    void Yenile()
    {
        raporlar.Clear();
        tamamlananlar.Clear();
        if (Directory.Exists(kokKlasor))
        {
            string tam = Path.Combine(kokKlasor, "Tamamlananlar.txt");
            if (File.Exists(tam))
                foreach (string s in File.ReadAllLines(tam))
                    if (!string.IsNullOrWhiteSpace(s)) tamamlananlar.Add(s.Trim());

            foreach (string csv in Directory.GetFiles(kokKlasor, "Notlar.csv", SearchOption.AllDirectories))
            {
                try { CsvOku(csv); }
                catch (Exception h) { Debug.LogWarning("HataNotlariPenceresi: okunamadı: " + csv + " (" + h.Message + ")"); }
            }
            raporlar.Sort((a, b) => a.kisi != b.kisi ? string.CompareOrdinal(a.kisi, b.kisi) : a.no.CompareTo(b.no));
        }
        SceneView.RepaintAll();
        Repaint();
    }

    void CsvOku(string yol)
    {
        string kisi = new DirectoryInfo(Path.GetDirectoryName(yol)).Name;
        string metin;
        using (var f = new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        using (var o = new StreamReader(f, new UTF8Encoding(true)))
            metin = o.ReadToEnd();

        List<List<string>> satirlar = Ayristir(metin);
        if (satirlar.Count < 2) return;
        var sutun = new Dictionary<string, int>();
        for (int i = 0; i < satirlar[0].Count; i++) sutun[satirlar[0][i].Trim()] = i;

        for (int s = 1; s < satirlar.Count; s++)
        {
            List<string> r = satirlar[s];
            string Al(string ad) => sutun.TryGetValue(ad, out int i) && i < r.Count ? r[i] : "";
            float Say(string ad) => float.TryParse(Al(ad), NumberStyles.Float, CultureInfo.InvariantCulture, out float v) ? v : 0f;
            if (!int.TryParse(Al("No"), NumberStyles.Integer, CultureInfo.InvariantCulture, out int no)) continue;
            raporlar.Add(new Rapor
            {
                kisi = kisi, no = no, tur = Al("Tur"), bolge = Al("Bolge"), notMetni = Al("Not"), goruntu = Al("Goruntu"), durum = Al("Durum"),
                konum = new Vector3(Say("X"), Say("Y"), Say("Z")),
                kameraKonum = new Vector3(Say("KameraX"), Say("KameraY"), Say("KameraZ")),
                pitch = Say("KameraPitch"), yaw = Say("KameraYaw"),
            });
            raporlar[raporlar.Count - 1].goruntu = string.IsNullOrEmpty(raporlar[raporlar.Count - 1].goruntu)
                ? "" : Path.Combine(Path.GetDirectoryName(yol), raporlar[raporlar.Count - 1].goruntu.Replace('/', Path.DirectorySeparatorChar));
        }
    }

    // ; ayırıcılı, tırnaklı alanları ve tırnak içi satır sonlarını destekleyen ayrıştırıcı
    static List<List<string>> Ayristir(string metin)
    {
        var sonuc = new List<List<string>>();
        var satir = new List<string>();
        var alan = new StringBuilder();
        bool tirnakta = false;
        for (int i = 0; i < metin.Length; i++)
        {
            char c = metin[i];
            if (tirnakta)
            {
                if (c == '"')
                {
                    if (i + 1 < metin.Length && metin[i + 1] == '"') { alan.Append('"'); i++; }
                    else tirnakta = false;
                }
                else alan.Append(c);
                continue;
            }
            if (c == '"') tirnakta = true;
            else if (c == ';') { satir.Add(alan.ToString()); alan.Clear(); }
            else if (c == '\r') { }
            else if (c == '\n')
            {
                satir.Add(alan.ToString()); alan.Clear();
                if (satir.Count > 1 || satir[0].Length > 0) sonuc.Add(satir);
                satir = new List<string>();
            }
            else alan.Append(c);
        }
        if (alan.Length > 0 || satir.Count > 0)
        {
            satir.Add(alan.ToString());
            sonuc.Add(satir);
        }
        return sonuc;
    }

    // Arayüz
    void OnGUI()
    {
        // Kök klasör
        EditorGUILayout.BeginHorizontal();
        EditorGUI.BeginChangeCheck();
        string yeni = EditorGUILayout.TextField("Kök klasör", kokKlasor);
        if (EditorGUI.EndChangeCheck())
        {
            kokKlasor = yeni;
            EditorPrefs.SetString(kokAnahtari, kokKlasor);
        }
        if (GUILayout.Button("Yenile", GUILayout.Width(70f))) Yenile();
        EditorGUILayout.EndHorizontal();

        // Filtre
        EditorGUILayout.BeginHorizontal();
        var turler = new List<string> { "Hepsi" };
        turler.AddRange(HataBildirimi.Turler);
        int sec = Mathf.Max(0, turler.IndexOf(string.IsNullOrEmpty(turFiltresi) ? "Hepsi" : turFiltresi));
        EditorGUI.BeginChangeCheck();
        sec = EditorGUILayout.Popup("Tür", sec, turler.ToArray());
        bool gizle = EditorGUILayout.ToggleLeft("Tamamlananları gizle", tamamlananlariGizle, GUILayout.Width(170f));
        if (EditorGUI.EndChangeCheck())
        {
            turFiltresi = sec == 0 ? "" : turler[sec];
            tamamlananlariGizle = gizle;
            SceneView.RepaintAll();
        }
        EditorGUILayout.EndHorizontal();

        List<Rapor> liste = Filtreli();
        EditorGUILayout.LabelField(liste.Count + " / " + raporlar.Count + " rapor", EditorStyles.miniLabel);

        kaydirma = EditorGUILayout.BeginScrollView(kaydirma);
        foreach (Rapor r in liste) SatirCiz(r);
        EditorGUILayout.EndScrollView();
    }

    List<Rapor> Filtreli() => raporlar
        .Where(r => string.IsNullOrEmpty(turFiltresi) || r.tur == turFiltresi)
        .Where(r => !tamamlananlariGizle || !tamamlananlar.Contains(r.Anahtar))
        .ToList();

    void SatirCiz(Rapor r)
    {
        EditorGUILayout.BeginHorizontal();

        bool tamam = tamamlananlar.Contains(r.Anahtar);
        bool yeniTamam = EditorGUILayout.Toggle(tamam, GUILayout.Width(16f));
        if (yeniTamam != tamam)
        {
            if (yeniTamam) tamamlananlar.Add(r.Anahtar); else tamamlananlar.Remove(r.Anahtar);
            TamamlananlariYaz();
            SceneView.RepaintAll();
        }

        GUILayout.Label(r.kisi, GUILayout.Width(70f));
        GUILayout.Label("#" + r.no, GUILayout.Width(36f));
        GUILayout.Label(r.tur, GUILayout.Width(66f));
        GUILayout.Label(new GUIContent(Kisalt(r.bolge, 22), r.bolge), GUILayout.Width(150f));
        GUILayout.Label(new GUIContent(Kisalt(r.notMetni, 60), r.notMetni), GUILayout.MinWidth(80f), GUILayout.ExpandWidth(true));

        if (GUILayout.Button("Git", GUILayout.Width(40f))) SahneyiGetir(r);
        using (new EditorGUI.DisabledScope(!Application.isPlaying))
        {
            if (GUILayout.Button("Işınla", GUILayout.Width(52f))) Isinla(r);
        }
        using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(r.goruntu) || !File.Exists(r.goruntu)))
        {
            if (GUILayout.Button("Görüntü", GUILayout.Width(62f))) EditorUtility.OpenWithDefaultApp(r.goruntu);
        }

        EditorGUILayout.EndHorizontal();
    }

    static string Kisalt(string s, int en)
    {
        if (string.IsNullOrEmpty(s)) return "";
        return s.Length <= en ? s : s.Substring(0, en - 1) + "…";
    }

    void TamamlananlariYaz()
    {
        try
        {
            if (!Directory.Exists(kokKlasor)) return;
            File.WriteAllLines(Path.Combine(kokKlasor, "Tamamlananlar.txt"), tamamlananlar.OrderBy(x => x, StringComparer.Ordinal));
        }
        catch (Exception h)
        {
            Debug.LogError("HataNotlariPenceresi: Tamamlananlar.txt yazılamadı: " + h.Message);
        }
    }

    // İşlemler
    static void SahneyiGetir(Rapor r)
    {
        SceneView sv = SceneView.lastActiveSceneView;
        if (sv == null) { Debug.LogWarning("HataNotlariPenceresi: açık Sahne görünümü yok."); return; }
        Quaternion donus = Quaternion.Euler(r.pitch, r.yaw, 0f);
        Vector3 pivot = r.kameraKonum + donus * Vector3.forward * gitUzakligi;
        float size = gitUzakligi * Mathf.Sin(sv.cameraSettings.fieldOfView * 0.5f * Mathf.Deg2Rad);   // Unity: kamera uzaklığı = size / sin(fov/2)
        sv.LookAt(pivot, donus, size, false, true);
        sv.Repaint();
    }

    static void Isinla(Rapor r)
    {
        var leylek = FindAnyObjectByType<LeylekHareket>();
        var kamera = FindAnyObjectByType<LeylekKamera>();
        if (leylek == null || kamera == null) { Debug.LogWarning("HataNotlariPenceresi: leylek veya kamera bulunamadı."); return; }
        leylek.Isinla(r.konum, r.yaw);
        kamera.IsinlanmayaUy(r.yaw);
    }

    // Sahne görünümünde işaretler
    void SahneCiz(SceneView sv)
    {
        if (Event.current.type != EventType.Repaint) return;
        foreach (Rapor r in Filtreli())
        {
            bool tamam = tamamlananlar.Contains(r.Anahtar);
            int i = Array.IndexOf(HataBildirimi.Turler, r.tur);
            Color renk = tamam ? new Color(0.55f, 0.55f, 0.55f) : turRenkleri[i < 0 ? turRenkleri.Length - 1 : i];
            float boy = HandleUtility.GetHandleSize(r.konum);
            Handles.color = renk;
            Handles.DrawSolidDisc(r.konum, sv.camera.transform.forward, boy * 0.12f);
            var stil = new GUIStyle(EditorStyles.boldLabel) { fontSize = 11 };
            stil.normal.textColor = renk;
            Handles.Label(r.konum + Vector3.up * boy * 0.25f, r.kisi + " #" + r.no + " " + r.tur, stil);
        }
    }
}

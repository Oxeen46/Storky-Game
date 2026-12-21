using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Ölçüm haritası (editör aracı): test derlemesinin yazdığı Olcum_*.csv kayıtlarını açar,
// FPS düşüşlerinin dünyada nerede olduğunu harita üstünde gösterir. Oyunda yoktur.
public class OlcumHaritasi : EditorWindow
{
    // Veri
    class Kayit
    {
        public int dosya;
        public string tur, bolge, durum;
        public float zaman, x, y, z, yerUstu, hiz, fps, ortMs, enKotuMs, cpuMs, gpuMs;
        public bool konumVar, icMekan;
        public bool Menu => durum == "Menu";
    }

    class BolgeOzeti
    {
        public string ad;
        public float ortFps, low1, sure;
        public int takilma;
    }

    [Serializable] class HParca { public string ad; public float[] kutu; }
    [Serializable] class HVeri { public float[] dunya; public HParca[] parcalar; }

    // Ayarlar
    const string klasorAnahtari = "Storky.OlcumHaritasi.Klasor";
    const float noktaYaricapi = 4f;
    const float halkaYaricapi = 11f;
    const float tiklamaMesafesi = 9f;
    const float sagPanelGenisligi = 380f;
    const float yakinlasmaHizi = 0.06f;

    public float esikYesil = 100f, esikSari = 60f, esikTuruncu = 30f;
    public bool menuyuDahilEt;
    public bool yolCiz = true;

    static readonly Color renkYesil = new Color(0.25f, 0.85f, 0.35f);
    static readonly Color renkSari = new Color(0.95f, 0.85f, 0.2f);
    static readonly Color renkTuruncu = new Color(1f, 0.55f, 0.1f);
    static readonly Color renkKirmizi = new Color(0.95f, 0.2f, 0.2f);
    static readonly Color renkMenu = new Color(0.6f, 0.6f, 0.6f);

    // Durum: dosyalar ve kayıtlar
    string klasor;
    readonly List<string> dosyalar = new List<string>();
    readonly List<string> sistemSatirlari = new List<string>();
    readonly List<Kayit> tumKayitlar = new List<Kayit>();

    // Durum: hesaplanan sonuçlar
    readonly List<Kayit> saniyeler = new List<Kayit>();
    readonly List<Kayit> takilmalar = new List<Kayit>();
    readonly List<Kayit> enKotuler = new List<Kayit>();
    readonly List<BolgeOzeti> bolgeler = new List<BolgeOzeti>();
    float toplamSure, ortFps, low1Fps;

    // Durum: harita
    HVeri veri;
    readonly Dictionary<string, Texture2D> resimler = new Dictionary<string, Texture2D>();
    Vector2 merkez;          // dünya (x, z)
    float olcek = 0.05f;     // piksel / metre
    bool gorunumHazir;
    Rect haritaAlani = new Rect(0, 0, 700, 500);
    int adaSecimi;
    Kayit secili;
    Kayit ustundeki;
    Vector2 sagKaydirma;

    // Pencere
    [MenuItem("Storky/Olcum haritasi")]
    static void Ac()
    {
        var p = GetWindow<OlcumHaritasi>("Olcum haritasi");
        p.minSize = new Vector2(900f, 520f);
    }

    static string VarsayilanKlasor() =>
        Path.GetFullPath(Path.Combine(Application.dataPath, "../../../../Others/Storky-Others/Olcumler"));

    void OnEnable()
    {
        klasor = EditorPrefs.GetString(klasorAnahtari, VarsayilanKlasor());
        wantsMouseMove = true;
        VeriYukle();
    }

    // Harita verisi ve resimleri
    void VeriYukle()
    {
        veri = null;
        resimler.Clear();
        string[] bulunan = AssetDatabase.FindAssets("HaritaVeri t:TextAsset");
        foreach (string g in bulunan)
        {
            string yol = AssetDatabase.GUIDToAssetPath(g);
            if (Path.GetFileNameWithoutExtension(yol) != "HaritaVeri") continue;
            var metin = AssetDatabase.LoadAssetAtPath<TextAsset>(yol);
            if (metin != null) veri = JsonUtility.FromJson<HVeri>(metin.text);
            break;
        }
        if (veri == null || veri.dunya == null || veri.dunya.Length < 4 || veri.parcalar == null)
        {
            veri = null;
            return;
        }

        foreach (HParca p in veri.parcalar)
        {
            foreach (string g in AssetDatabase.FindAssets("Harita_" + p.ad + " t:Texture2D"))
            {
                string yol = AssetDatabase.GUIDToAssetPath(g);
                if (Path.GetFileNameWithoutExtension(yol) != "Harita_" + p.ad) continue;
                resimler[p.ad] = AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
                break;
            }
        }
        gorunumHazir = false;
    }

    // Dosya okuma
    void DosyaSec()
    {
        string yol = EditorUtility.OpenFilePanel("Ölçüm kaydı seç", Directory.Exists(klasor) ? klasor : "", "csv");
        if (string.IsNullOrEmpty(yol)) return;
        Temizle();
        DosyaEkle(yol);
        Hesapla();
    }

    void DosyaEkleDugmesi()
    {
        string yol = EditorUtility.OpenFilePanel("Ölçüm kaydı ekle", Directory.Exists(klasor) ? klasor : "", "csv");
        if (string.IsNullOrEmpty(yol)) return;
        DosyaEkle(yol);
        Hesapla();
    }

    void EnYeniDosya()
    {
        if (!Directory.Exists(klasor)) { Debug.LogWarning("OlcumHaritasi: klasör yok: " + klasor); return; }
        string en = Directory.GetFiles(klasor, "*.csv", SearchOption.AllDirectories)
            .OrderByDescending(f => File.GetLastWriteTime(f)).FirstOrDefault();
        if (en == null) { Debug.LogWarning("OlcumHaritasi: klasörde csv yok: " + klasor); return; }
        Temizle();
        DosyaEkle(en);
        Hesapla();
    }

    void Temizle()
    {
        dosyalar.Clear();
        sistemSatirlari.Clear();
        tumKayitlar.Clear();
        secili = null;
        ustundeki = null;
    }

    void DosyaEkle(string yol)
    {
        try
        {
            string metin;
            using (var f = new FileStream(yol, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var o = new StreamReader(f, new UTF8Encoding(false)))
                metin = o.ReadToEnd();

            int dosyaNo = dosyalar.Count;
            string sistem = "";
            Dictionary<string, int> sutun = null;
            foreach (string ham in metin.Split('\n'))
            {
                string satir = ham.TrimEnd('\r');
                if (satir.Length == 0) continue;
                if (satir[0] == '#') { sistem = satir.TrimStart('#', ' '); continue; }
                string[] a = satir.Split(';');
                if (sutun == null)
                {
                    sutun = new Dictionary<string, int>();
                    for (int i = 0; i < a.Length; i++) sutun[a[i].Trim()] = i;
                    continue;
                }

                string Al(string ad) => sutun.TryGetValue(ad, out int i) && i < a.Length ? a[i] : "";
                bool Say(string ad, out float v) => float.TryParse(Al(ad), NumberStyles.Float, CultureInfo.InvariantCulture, out v);
                float Sayi(string ad) { Say(ad, out float v); return v; }

                var k = new Kayit
                {
                    dosya = dosyaNo, tur = Al("Tur"), bolge = Al("Bolge"), durum = Al("Durum"),
                    zaman = Sayi("Zaman"), yerUstu = Sayi("YerUstu"), hiz = Sayi("Hiz"),
                    fps = Sayi("FPS"), ortMs = Sayi("OrtMs"), enKotuMs = Sayi("EnKotuMs"),
                    cpuMs = Sayi("CpuMs"), gpuMs = Sayi("GpuMs"), icMekan = Al("IcMekan") == "1",
                };
                k.konumVar = Say("X", out k.x) & Say("Z", out k.z);
                Say("Y", out k.y);
                tumKayitlar.Add(k);
            }
            dosyalar.Add(yol);
            sistemSatirlari.Add(sistem);
        }
        catch (Exception h)
        {
            Debug.LogWarning("OlcumHaritasi: okunamadı: " + yol + " (" + h.Message + ")");
        }
    }

    // Hesaplama
    void Hesapla()
    {
        saniyeler.Clear();
        takilmalar.Clear();
        enKotuler.Clear();
        bolgeler.Clear();
        toplamSure = ortFps = low1Fps = 0f;

        foreach (Kayit k in tumKayitlar)
        {
            if (k.Menu && !menuyuDahilEt) continue;
            if (k.tur == "takilma") takilmalar.Add(k);
            else if (k.tur == "saniye") saniyeler.Add(k);
        }

        if (saniyeler.Count > 0)
        {
            toplamSure = saniyeler.Count;   // satır aralığı 1 sn
            ortFps = saniyeler.Average(k => k.fps);
            low1Fps = Alt1(saniyeler.Select(k => k.fps).ToList());
            enKotuler.AddRange(saniyeler.OrderBy(k => k.fps).Take(10));
        }

        var gruplar = new Dictionary<string, BolgeOzeti>();
        var fpsler = new Dictionary<string, List<float>>();
        foreach (Kayit k in saniyeler)
        {
            string ad = string.IsNullOrEmpty(k.bolge) ? "(konumsuz)" : k.bolge;
            if (!gruplar.TryGetValue(ad, out BolgeOzeti b)) { b = new BolgeOzeti { ad = ad }; gruplar[ad] = b; fpsler[ad] = new List<float>(); }
            b.sure += 1f;
            fpsler[ad].Add(k.fps);
        }
        foreach (Kayit k in takilmalar)
        {
            string ad = string.IsNullOrEmpty(k.bolge) ? "(konumsuz)" : k.bolge;
            if (gruplar.TryGetValue(ad, out BolgeOzeti b)) b.takilma++;
            else gruplar[ad] = new BolgeOzeti { ad = ad, takilma = 1 };
        }
        foreach (var kv in gruplar)
        {
            if (fpsler.TryGetValue(kv.Key, out List<float> liste) && liste.Count > 0)
            {
                kv.Value.ortFps = liste.Average();
                kv.Value.low1 = Alt1(liste);
            }
            bolgeler.Add(kv.Value);
        }
        bolgeler.Sort((a, b) => a.ortFps.CompareTo(b.ortFps));
        Repaint();
    }

    // En kötü %1'in ortalaması (en az bir değer)
    static float Alt1(List<float> degerler)
    {
        if (degerler.Count == 0) return 0f;
        degerler.Sort();
        int n = Mathf.Max(1, Mathf.CeilToInt(degerler.Count * 0.01f));
        float t = 0f;
        for (int i = 0; i < n; i++) t += degerler[i];
        return t / n;
    }

    // Arayüz
    void OnGUI()
    {
        UstBolum();

        EditorGUILayout.BeginHorizontal();
        HaritaBolumu();
        SagPanel();
        EditorGUILayout.EndHorizontal();
    }

    void UstBolum()
    {
        // Dosya düğmeleri
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Dosya seç", GUILayout.Width(90f))) DosyaSec();
        if (GUILayout.Button("Dosya ekle", GUILayout.Width(90f))) DosyaEkleDugmesi();
        if (GUILayout.Button("En yeni dosya", GUILayout.Width(110f))) EnYeniDosya();
        EditorGUI.BeginChangeCheck();
        klasor = EditorGUILayout.TextField(klasor);
        if (EditorGUI.EndChangeCheck()) EditorPrefs.SetString(klasorAnahtari, klasor);
        EditorGUILayout.EndHorizontal();

        // Seçenekler
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Yeşil ≥", GUILayout.Width(52f));
        esikYesil = EditorGUILayout.FloatField(esikYesil, GUILayout.Width(40f));
        GUILayout.Label("Sarı ≥", GUILayout.Width(42f));
        esikSari = EditorGUILayout.FloatField(esikSari, GUILayout.Width(40f));
        GUILayout.Label("Turuncu ≥", GUILayout.Width(62f));
        esikTuruncu = EditorGUILayout.FloatField(esikTuruncu, GUILayout.Width(40f));
        GUILayout.Label("(altı kırmızı)", GUILayout.Width(80f));
        yolCiz = EditorGUILayout.ToggleLeft("Uçuş yolu", yolCiz, GUILayout.Width(80f));
        EditorGUI.BeginChangeCheck();
        menuyuDahilEt = EditorGUILayout.ToggleLeft("Menü satırları dahil (gri)", menuyuDahilEt, GUILayout.Width(170f));
        if (EditorGUI.EndChangeCheck()) Hesapla();
        GUILayout.FlexibleSpace();
        AdaSecimi();
        EditorGUILayout.EndHorizontal();

        // Özet
        if (dosyalar.Count == 0)
        {
            EditorGUILayout.HelpBox("Ölçüm kaydı yok. \"En yeni dosya\" veya \"Dosya seç\" ile bir CSV aç.", MessageType.Info);
            return;
        }
        for (int i = 0; i < dosyalar.Count; i++)
            EditorGUILayout.LabelField(Path.GetFileName(dosyalar[i]) + "  |  " + sistemSatirlari[i], EditorStyles.miniLabel);
        EditorGUILayout.LabelField(string.Format(CultureInfo.InvariantCulture,
            "Süre {0}   Ortalama FPS {1:0.0}   En düşük %1 {2:0.0}   Takılma {3}",
            SureYazi(toplamSure), ortFps, low1Fps, takilmalar.Count), EditorStyles.boldLabel);
    }

    static string SureYazi(float sn) => ((int)(sn / 60f)) + " dk " + ((int)(sn % 60f)) + " sn";

    void AdaSecimi()
    {
        if (veri == null) return;
        var adlar = new List<string> { "Tüm dünya" };
        foreach (HParca p in veri.parcalar) if (p.ad != "Dunya") adlar.Add(p.ad);
        EditorGUI.BeginChangeCheck();
        int yeni = EditorGUILayout.Popup(adaSecimi, adlar.ToArray(), GUILayout.Width(150f));
        if (EditorGUI.EndChangeCheck())
        {
            adaSecimi = yeni;
            if (yeni == 0) TumDunyayaSigdir();
            else
            {
                HParca p = veri.parcalar.First(x => x.ad == adlar[yeni]);
                KutuyaSigdir(p.kutu);
            }
        }
    }

    // Harita
    void TumDunyayaSigdir()
    {
        if (veri != null) KutuyaSigdir(veri.dunya);
    }

    void KutuyaSigdir(float[] kutu)
    {
        merkez = new Vector2((kutu[0] + kutu[2]) * 0.5f, (kutu[1] + kutu[3]) * 0.5f);
        float en = Mathf.Max(1f, kutu[2] - kutu[0]), boy = Mathf.Max(1f, kutu[3] - kutu[1]);
        olcek = Mathf.Min(haritaAlani.width / en, haritaAlani.height / boy) * 0.95f;
        gorunumHazir = true;
        Repaint();
    }

    float TumSigdirmaOlcegi()
    {
        if (veri == null) return 0.05f;
        float en = veri.dunya[2] - veri.dunya[0], boy = veri.dunya[3] - veri.dunya[1];
        return Mathf.Min(haritaAlani.width / en, haritaAlani.height / boy);
    }

    // Dünya -> harita alanına göre yerel piksel
    Vector2 EkranaCevir(float x, float z) =>
        new Vector2(haritaAlani.width * 0.5f + (x - merkez.x) * olcek, haritaAlani.height * 0.5f - (z - merkez.y) * olcek);

    Vector2 DunyayaCevir(Vector2 yerel) =>
        new Vector2(merkez.x + (yerel.x - haritaAlani.width * 0.5f) / olcek, merkez.y - (yerel.y - haritaAlani.height * 0.5f) / olcek);

    Color FpsRengi(Kayit k)
    {
        if (k.Menu) return renkMenu;
        if (k.fps >= esikYesil) return renkYesil;
        if (k.fps >= esikSari) return renkSari;
        if (k.fps >= esikTuruncu) return renkTuruncu;
        return renkKirmizi;
    }

    void HaritaBolumu()
    {
        Rect alan = GUILayoutUtility.GetRect(100f, 100f, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));
        Event e = Event.current;
        if (e.type == EventType.Layout) return;
        if (e.type == EventType.Repaint || alan.width > 1f)
            haritaAlani = new Rect(0f, 0f, alan.width, alan.height);
        if (veri != null && !gorunumHazir) TumDunyayaSigdir();

        GirisIsle(alan, e);

        if (e.type != EventType.Repaint) return;

        GUI.BeginClip(alan);
        EditorGUI.DrawRect(haritaAlani, new Color(0.12f, 0.14f, 0.18f));
        ResimleriCiz();
        if (yolCiz) YoluCiz();
        NoktalariCiz(e.mousePosition - alan.position);
        GUI.EndClip();

        if (veri == null)
            GUI.Label(alan, "HaritaVeri.json bulunamadı; arka plan yok.");
    }

    void GirisIsle(Rect alan, Event e)
    {
        Vector2 yerel = e.mousePosition - alan.position;
        bool icinde = alan.Contains(e.mousePosition);
        if (e.type == EventType.MouseMove && icinde) Repaint();

        if (e.type == EventType.ScrollWheel && icinde)
        {
            Vector2 onceki = DunyayaCevir(yerel);
            float sigdir = TumSigdirmaOlcegi();
            olcek = Mathf.Clamp(olcek * Mathf.Exp(-e.delta.y * yakinlasmaHizi), sigdir * 0.5f, sigdir * 300f);
            Vector2 sonraki = DunyayaCevir(yerel);
            merkez += onceki - sonraki;
            e.Use();
            Repaint();
        }
        else if (e.type == EventType.MouseDrag && icinde && (e.button == 0 || e.button == 2))
        {
            merkez += new Vector2(-e.delta.x, e.delta.y) / olcek;
            e.Use();
            Repaint();
        }
        else if (e.type == EventType.MouseDown && icinde && e.button == 0)
        {
            if (ustundeki != null) secili = ustundeki;
            Repaint();
        }
    }

    void ResimleriCiz()
    {
        if (veri == null) return;
        foreach (HParca p in veri.parcalar)
        {
            if (p.kutu == null || p.kutu.Length < 4) continue;
            if (!resimler.TryGetValue(p.ad, out Texture2D resim) || resim == null) continue;
            Vector2 sol = EkranaCevir(p.kutu[0], p.kutu[3]);
            Vector2 sag = EkranaCevir(p.kutu[2], p.kutu[1]);
            GUI.DrawTexture(new Rect(sol.x, sol.y, sag.x - sol.x, sag.y - sol.y), resim, ScaleMode.StretchToFill, true);
        }
    }

    // Uçuş yolu: her dosya için konumlu saniye satırları sırayla
    void YoluCiz()
    {
        Handles.color = new Color(1f, 1f, 1f, 0.35f);
        var noktalar = new List<Vector3>();
        for (int d = 0; d < dosyalar.Count; d++)
        {
            noktalar.Clear();
            foreach (Kayit k in saniyeler)
            {
                if (k.dosya != d || !k.konumVar) continue;
                Vector2 p = EkranaCevir(k.x, k.z);
                noktalar.Add(new Vector3(p.x, p.y, 0f));
            }
            if (noktalar.Count > 1) Handles.DrawAAPolyLine(1.5f, noktalar.ToArray());
        }
    }

    void NoktalariCiz(Vector2 fare)
    {
        Kayit enYakin = null;
        float enYakinMesafe = tiklamaMesafesi;

        foreach (Kayit k in saniyeler)
        {
            if (!k.konumVar) continue;
            Vector2 p = EkranaCevir(k.x, k.z);
            if (p.x < -20f || p.y < -20f || p.x > haritaAlani.width + 20f || p.y > haritaAlani.height + 20f) continue;
            Handles.color = FpsRengi(k);
            Handles.DrawSolidDisc(new Vector3(p.x, p.y, 0f), Vector3.forward, noktaYaricapi);
            float m = Vector2.Distance(p, fare);
            if (m < enYakinMesafe) { enYakinMesafe = m; enYakin = k; }
        }

        // Takılmalar: büyük kırmızı halka
        Handles.color = renkKirmizi;
        foreach (Kayit k in takilmalar)
        {
            if (!k.konumVar) continue;
            Vector2 p = EkranaCevir(k.x, k.z);
            if (p.x < -20f || p.y < -20f || p.x > haritaAlani.width + 20f || p.y > haritaAlani.height + 20f) continue;
            var c = new Vector3(p.x, p.y, 0f);
            Handles.DrawWireDisc(c, Vector3.forward, halkaYaricapi);
            Handles.DrawWireDisc(c, Vector3.forward, halkaYaricapi - 1f);
            float m = Vector2.Distance(p, fare);
            if (m < enYakinMesafe) { enYakinMesafe = m; enYakin = k; }
        }

        // Seçili nokta
        if (secili != null && secili.konumVar)
        {
            Vector2 p = EkranaCevir(secili.x, secili.z);
            Handles.color = Color.white;
            var c = new Vector3(p.x, p.y, 0f);
            Handles.DrawWireDisc(c, Vector3.forward, halkaYaricapi + 4f);
            Handles.DrawWireDisc(c, Vector3.forward, halkaYaricapi + 5f);
        }

        ustundeki = fare.x >= 0f && fare.y >= 0f && fare.x <= haritaAlani.width && fare.y <= haritaAlani.height ? enYakin : null;
        if (ustundeki != null) BilgiKutusu(ustundeki, fare);
    }

    void BilgiKutusu(Kayit k, Vector2 fare)
    {
        string metin = BilgiMetni(k);
        var icerik = new GUIContent(metin);
        Vector2 boy = GUI.skin.box.CalcSize(icerik);
        var r = new Rect(fare.x + 14f, fare.y + 14f, boy.x + 8f, boy.y + 6f);
        if (r.xMax > haritaAlani.width) r.x = fare.x - 14f - r.width;
        if (r.yMax > haritaAlani.height) r.y = fare.y - 14f - r.height;
        GUI.Box(r, icerik);
    }

    string BilgiMetni(Kayit k)
    {
        var c = CultureInfo.InvariantCulture;
        string ad = dosyalar.Count > 1 ? Path.GetFileNameWithoutExtension(dosyalar[k.dosya]) + "\n" : "";
        return ad + string.Format(c,
            "{0} t={1:0.0} sn\nBölge: {2}\nYükseklik {3:0.0} m (yerden {4:0.0}), hız {5:0.0}\nFPS {6:0.0}, ort {7:0.0} ms, en kötü {8:0.0} ms\nCPU {9:0.0} ms, GPU {10:0.0} ms{11}",
            k.tur == "takilma" ? "TAKILMA" : "Saniye", k.zaman, k.bolge, k.y, k.yerUstu, k.hiz,
            k.fps, k.ortMs, k.enKotuMs, k.cpuMs, k.gpuMs, k.durum == "" ? "" : "\nDurum: " + k.durum);
    }

    // Sağ panel: en kötü anlar ve bölge tablosu
    void SagPanel()
    {
        EditorGUILayout.BeginVertical(GUILayout.Width(sagPanelGenisligi));
        sagKaydirma = EditorGUILayout.BeginScrollView(sagKaydirma);

        GUILayout.Label("En kötü 10 an", EditorStyles.boldLabel);
        var satirStil = new GUIStyle(EditorStyles.miniButton) { alignment = TextAnchor.MiddleLeft };
        foreach (Kayit k in enKotuler)
        {
            string yazi = string.Format(CultureInfo.InvariantCulture, "{0:0}s  {1}  {2:0.0} fps  {3:0.0} ms  C{4:0.0}/G{5:0.0}",
                k.zaman, k.bolge == "" ? "-" : k.bolge, k.fps, k.enKotuMs, k.cpuMs, k.gpuMs);
            Color eski = GUI.backgroundColor;
            if (k == secili) GUI.backgroundColor = Color.cyan;
            if (GUILayout.Button(new GUIContent(yazi, BilgiMetni(k)), satirStil)) Sec(k);
            GUI.backgroundColor = eski;
        }

        GUILayout.Space(8f);
        GUILayout.Label("Bölgeler (en kötüden iyiye)", EditorStyles.boldLabel);
        BolgeSatiri("Bölge", "Ort FPS", "%1", "Takılma", "Süre", EditorStyles.miniBoldLabel);
        foreach (BolgeOzeti b in bolgeler)
        {
            BolgeSatiri(b.ad, b.ortFps.ToString("0.0", CultureInfo.InvariantCulture), b.low1.ToString("0.0", CultureInfo.InvariantCulture),
                b.takilma.ToString(CultureInfo.InvariantCulture), SureYazi(b.sure), EditorStyles.miniLabel);
        }

        EditorGUILayout.EndScrollView();
        EditorGUILayout.EndVertical();
    }

    static void BolgeSatiri(string a, string b, string c, string d, string e, GUIStyle stil)
    {
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label(a, stil, GUILayout.Width(120f));
        GUILayout.Label(b, stil, GUILayout.Width(52f));
        GUILayout.Label(c, stil, GUILayout.Width(44f));
        GUILayout.Label(d, stil, GUILayout.Width(52f));
        GUILayout.Label(e, stil, GUILayout.Width(60f));
        EditorGUILayout.EndHorizontal();
    }

    // Listeden seçince haritada vurgula ve yaklaş
    void Sec(Kayit k)
    {
        secili = k;
        if (k.konumVar)
        {
            merkez = new Vector2(k.x, k.z);
            olcek = Mathf.Max(olcek, TumSigdirmaOlcegi() * 8f);
        }
        Repaint();
    }
}

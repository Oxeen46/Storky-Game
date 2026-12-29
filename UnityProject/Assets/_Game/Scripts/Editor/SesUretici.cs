using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Efektleri kodla üretir ve dinletir: Storky/Sesler. Sesler SesTarifleri.cs'den hesaplanır, Assets/_Game/Sesler altına yazılır, SesKutuphanesi'ne bağlanır.
public partial class SesUretici : EditorWindow
{
    public const string Klasor = "Assets/_Game/Sesler", KutuphaneYolu = Klasor + "/SesKutuphanesi.asset";

    // Pencere
    Vector2 kaydirma;
    readonly Dictionary<SesAdi, int> sonCesit = new Dictionary<SesAdi, int>();

    [MenuItem("Storky/Sesler")]
    static void Ac() => GetWindow<SesUretici>("Sesler").minSize = new Vector2(420f, 480f);

    void OnGUI()
    {
        var k = AssetDatabase.LoadAssetAtPath<SesKutuphanesi>(KutuphaneYolu);
        EditorGUILayout.HelpBox("Çal'a her basışta sıradaki çeşit çalar. Düzey oyundaki yüksekliktir; değişiklik hemen kaydedilir.", MessageType.Info);
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Hepsini yeniden üret", GUILayout.Height(26f))) Uret();
            if (GUILayout.Button("Hazırları bağla", GUILayout.Height(26f))) HazirlariBagla();
            if (GUILayout.Button("Sustur", GUILayout.Width(90f), GUILayout.Height(26f))) Sustur();
        }
        if (k == null) return;

        kaydirma = EditorGUILayout.BeginScrollView(kaydirma);
        foreach (SesKutuphanesi.Kayit s in k.sesler)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Çal", GUILayout.Width(50f)) && s.klipler.Length > 0)
                {
                    sonCesit.TryGetValue(s.ad, out int no);
                    Dinlet(s.klipler[no % s.klipler.Length]);
                    sonCesit[s.ad] = no + 1;
                }
                EditorGUILayout.LabelField(s.ad.ToString(), GUILayout.Width(120f));
                EditorGUILayout.LabelField(s.klipler.Length + " çeşit", GUILayout.Width(60f));
                float yeni = EditorGUILayout.Slider(s.duzey, 0f, 1f);
                if (!Mathf.Approximately(yeni, s.duzey))
                {
                    Undo.RecordObject(k, "Ses düzeyi");
                    s.duzey = yeni;
                    EditorUtility.SetDirty(k);
                }
            }
        }
        EditorGUILayout.EndScrollView();
    }

    void OnDisable() => AssetDatabase.SaveAssets();

    // Unity'nin iç önizleme çaları
    static void Dinlet(AudioClip klip)
    {
        Sustur();
        Calar("PlayPreviewClip")?.Invoke(null, new object[] { klip, 0, false });
    }

    static void Sustur() => Calar("StopAllPreviewClips")?.Invoke(null, null);

    static MethodInfo Calar(string ad) => typeof(AudioImporter).Assembly.GetType("UnityEditor.AudioUtil")?.GetMethod(ad, BindingFlags.Static | BindingFlags.Public);

    // Üretim: tarifi olan bütün sesler yazılır; elle değiştirilmiş düzeyler korunur (dz: tarifteki düzeyler geri gelsin)
    public static string Uret(bool dz = false)
    {
        Directory.CreateDirectory(Klasor);
        var yollar = new Dictionary<SesAdi, string[]>();
        var kullanilan = new HashSet<string>();

        // Hesap Unity'ye dokunmaz: çekirdeklere bölünür
        var uretilen = new System.Collections.Concurrent.ConcurrentDictionary<SesAdi, float[][]>();
        System.Threading.Tasks.Parallel.ForEach(SesTarifleri.Hepsi, t =>
        {
            var x = new float[t.Value.cesit][];
            int tohum = (int)t.Key + (t.Key < SesAdi.SuyaDusme ? 1 : 2);     // aradan bir ses çıktı; ötekilerin tohumu, yani sesi değişmesin
            for (int c = 0; c < x.Length; c++) x[c] = t.Value.uret(c, new SesSentezi(t.Value.sure, tohum * 1000 + c));
            if (t.Value.esit) Esitle(x);
            if (t.Value.gurluk is float hedef)
            {
                float en = float.NegativeInfinity;
                foreach (float[] cesit in x) en = Mathf.Max(en, SesSentezi.KulakDb(cesit));
                t.Value.duzey = Mathf.Clamp01(Mathf.Pow(10f, (hedef - en) / 20f));
            }
            uretilen[t.Key] = x;
        });

        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var t in SesTarifleri.Hepsi)
            {
                var y = new string[t.Value.cesit];
                float[][] x = uretilen[t.Key];
                for (int c = 0; c < y.Length; c++)
                {
                    y[c] = Klasor + "/" + t.Key + (y.Length > 1 ? "_" + (c + 1) : "") + ".wav";
                    WavYaz(y[c], x[c]);
                    kullanilan.Add(Path.GetFileName(y[c]));
                }
                yollar[t.Key] = y;
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.Refresh();

        // Çeşidi azalan sesin artan dosyası silinir
        foreach (string f in Directory.GetFiles(Klasor, "*.wav"))
            if (!kullanilan.Contains(Path.GetFileName(f))) AssetDatabase.DeleteAsset(f.Replace('\\', '/'));

        // Ayarı değişenler toplu alınır: tek tek almak dakikalar sürüyor
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var y in yollar)
                foreach (string yol in y.Value) IceAktarmaAyari(yol, SesTarifleri.Hepsi[y.Key].dongu);
        }
        finally { AssetDatabase.StopAssetEditing(); }

        var k = AssetDatabase.LoadAssetAtPath<SesKutuphanesi>(KutuphaneYolu);
        if (k == null)
        {
            k = CreateInstance<SesKutuphanesi>();
            AssetDatabase.CreateAsset(k, KutuphaneYolu);
        }
        var sesler = new List<SesKutuphanesi.Kayit>();
        foreach (var t in SesTarifleri.Hepsi)
        {
            SesKutuphanesi.Kayit eski = dz ? null : k.Bul(t.Key);
            sesler.Add(new SesKutuphanesi.Kayit
            {
                ad = t.Key,
                klipler = Array.ConvertAll(yollar[t.Key], AssetDatabase.LoadAssetAtPath<AudioClip>),
                duzey = eski?.duzey ?? t.Value.duzey,
                perdeOynamasi = t.Value.perde,
                enAzAra = t.Value.ara,
            });
        }
        HazirEkle(k, sesler, dz);
        k.sesler = sesler.ToArray();
        EditorUtility.SetDirty(k);
        AssetDatabase.SaveAssets();
        return sesler.Count + " ses, " + kullanilan.Count + " dosya";
    }

    // Aynı sesin çeşitleri kulağa eşit yükseklikte gelsin (yoksa adımlar biri kısık biri yüksek sıralanır); tepe 0,95'i aşmaz
    static void Esitle(float[][] x)
    {
        if (x.Length < 2) return;
        float[] g = Array.ConvertAll(x, SesSentezi.Gurluk);
        float hedef = 0f, enCok = float.PositiveInfinity;
        foreach (float a in g) hedef += Mathf.Log(a) / g.Length;
        for (int c = 0; c < x.Length; c++)
        {
            float tepe = 1e-6f;
            foreach (float s in x[c]) tepe = Mathf.Max(tepe, Mathf.Abs(s));
            enCok = Mathf.Min(enCok, 0.95f / tepe * g[c]);
        }
        hedef = Mathf.Min(Mathf.Exp(hedef), enCok);     // tepesi yer bırakmayan çeşit varsa ötekiler ona iner
        for (int c = 0; c < x.Length; c++)
            for (int i = 0; i < x[c].Length; i++) x[c][i] *= hedef / g[c];
    }

    // Kısa sesler açılışta çözülür (gecikmesiz), döngüler ve konuşmalar (216 klip) sıkışık durur. MP3 kullanılmaz: Unity'de 0,05 sn geç başlar
    static void IceAktarmaAyari(string yol, bool dongu)
    {
        var i = (AudioImporter)AssetImporter.GetAtPath(yol);
        AudioImporterSampleSettings a = i.defaultSampleSettings;
        AudioClipLoadType yukleme = dongu || Path.GetFileName(yol).StartsWith("Homurtu") ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad;
        if (i.forceToMono && a.compressionFormat == AudioCompressionFormat.Vorbis && a.loadType == yukleme && Mathf.Approximately(a.quality, 0.8f)) return;
        i.forceToMono = true;
        a.loadType = yukleme;
        a.compressionFormat = AudioCompressionFormat.Vorbis;
        a.quality = 0.8f;
        a.preloadAudioData = true;
        i.defaultSampleSettings = a;
        i.SaveAndReimport();
    }

    static void WavYaz(string yol, float[] x)
    {
        using var bellek = new MemoryStream();
        using var w = new BinaryWriter(bellek);
        w.Write(new[] { 'R', 'I', 'F', 'F' });
        w.Write(36 + x.Length * 2);
        w.Write("WAVEfmt ".ToCharArray());
        w.Write(16); w.Write((short)1); w.Write((short)1);
        w.Write(SesSentezi.Hiz); w.Write(SesSentezi.Hiz * 2);
        w.Write((short)2); w.Write((short)16);
        w.Write("data".ToCharArray());
        w.Write(x.Length * 2);
        foreach (float s in x) w.Write((short)Mathf.RoundToInt(Mathf.Clamp(s, -1f, 1f) * 32767f));
        w.Flush();
        // Değişmeyen ses yeniden yazılmaz: içe aktarma uzun sürer
        byte[] veri = bellek.ToArray();
        if (File.Exists(yol) && File.ReadAllBytes(yol).AsSpan().SequenceEqual(veri)) return;
        File.WriteAllBytes(yol, veri);
    }
}

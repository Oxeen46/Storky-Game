using System.IO;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

// Gölgelendiricileri ana menünün arkasında ısıtır (Oturum 45): ilk kez görülen gölgelendirici uçarken takılma yapmasın.
// Liste yalnız geliştirme derlemesinde toplanır (Unity normal derlemede izlemeyi desteklemez; kayıt boş kalıyordu, Oturum 46): oyun
// kapanırken kaydeder (persistentDataPath). Kayıt projeye alınıp "koleksiyon"a bağlanır; normal derleme onu ısıtır (TEKNIK bölüm 5).
public class GolgelendiriciIsitma : MonoBehaviour
{
    // Ayarlar
    [Tooltip("Geliştirme derlemesinden alınan kayıt; boşsa ısıtma yapılmaz.")]
    public GraphicsStateCollection koleksiyon;
    [Tooltip("Play'e basılınca ısıtmanın bitmesi en çok bu kadar beklenir (sn).")]
    public float enCokBekleme = 8f;

    // Durum
    static JobHandle is_;
    static bool suruyor;
    static float baslangic, sinir;
    GraphicsStateCollection iz, eski;

    public static bool Bitti
    {
        get
        {
            if (suruyor && (is_.IsCompleted || Time.realtimeSinceStartup - baslangic > sinir)) suruyor = false;
            return !suruyor;
        }
    }

    // Sürüme ve ekran kartı arayüzüne özel dosya; eski sürümün kaydı kullanılmaz
    static string Dosya => Path.Combine(Application.persistentDataPath, "Golgelendirici_" + SystemInfo.graphicsDeviceType + "_" + Application.buildGUID + ".graphicsstate");

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => suruyor = false;

#if !UNITY_EDITOR
    // Yaşam döngüsü (editörde gölgelendirici çeşitleri farklıdır; orada çalışmaz)
    void Awake()
    {
        if (Debug.isDebugBuild && File.Exists(Dosya))
        {
            eski = new GraphicsStateCollection();
            if (!eski.LoadFromFile(Dosya) || eski.totalGraphicsStateCount == 0) eski = null;
        }
        GraphicsStateCollection secilen = eski ?? koleksiyon;
        if (secilen != null && secilen.graphicsDeviceType == SystemInfo.graphicsDeviceType && secilen.totalGraphicsStateCount > 0)
        {
            is_ = secilen.WarmUp(default);
            baslangic = Time.realtimeSinceStartup;
            sinir = enCokBekleme;
            suruyor = true;
        }
        if (!Debug.isDebugBuild) return;
        iz = new GraphicsStateCollection();
        if (!iz.BeginTrace()) iz = null;
    }

    // Yalnız eskisinden fazlasını gören oyun kaydeder
    void OnApplicationQuit()
    {
        if (iz == null) return;
        iz.EndTrace();
        if (eski == null || iz.totalGraphicsStateCount > eski.totalGraphicsStateCount) iz.SaveToFile(Dosya);
        iz = null;
    }
#endif
}

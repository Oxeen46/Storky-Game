using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UIElements;

// Açılış ekranı (Safa, Oturum 29): oyun açılınca gamepad silüeti ve "Gamepad recommended" yazısı.
// Birkaç saniye kalır ya da bir tuşla geçilir, sonra yumuşakça açılıp ana menüyü gösterir. Bu sırada oyun durur.
[RequireComponent(typeof(UIDocument))]
public class AcilisEkrani : MonoBehaviour
{
    // Ayarlar
    [Tooltip("Gamepad silüeti (Antigravity'de üretildi; konsepti Others/Konseptler'de).")]
    public Texture2D simge;
    [Tooltip("Tuşa basılmazsa ekranın kaldığı süre (sn).")]
    public float sure = 10f;
    [Tooltip("Bu süreden önce basılan tuş geçirmez (sn).")]
    public float gecmeBeklemesi = 0.4f;
    public float girisSolmasi = 0.4f;
    public float cikisSolmasi = 0.7f;

    // Durum
    public static bool Acik { get; private set; }

    VisualElement kok, icerik1, icerik2;
    LeylekGiris giris;
    float zaman;
    bool cikiyor;
    float cikisBasi;
    bool tusaBasildi;
    System.IDisposable tusDinleyici;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void DegerleriSifirla() => Acik = false;

    void OnEnable()
    {
        var belgeKoku = GetComponent<UIDocument>().rootVisualElement;
        kok = belgeKoku.Q<VisualElement>("kok");
        if (kok == null) { enabled = false; return; }
        icerik1 = kok.Q<VisualElement>("simge");
        icerik2 = kok.Q<Label>("yazi");
        if (simge != null) icerik1.style.backgroundImage = new StyleBackground(simge);
        ((Label)icerik2).text = Metinler.Al("acilis.gamepad");

        Acik = true;
        zaman = 0f;
        cikiyor = false;
        kok.style.opacity = 1f;
        IcerikSaydamligi(0f);
        Time.timeScale = 0f;
        giris = FindAnyObjectByType<LeylekGiris>();
        if (giris != null) giris.etkin = false;
        tusDinleyici = InputSystem.onAnyButtonPress.Call(_ => tusaBasildi = true);
    }

    void OnDisable()
    {
        tusDinleyici?.Dispose();
        tusDinleyici = null;
        if (Acik) Bitir();
    }

    // Akış: içerik belirir, bekler (ya da tuşla geçilir), bütün ekran solar
    void Update()
    {
        if (!Acik) return;
        float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
        zaman += dt;

        if (!cikiyor)
        {
            IcerikSaydamligi(Mathf.Clamp01(zaman / girisSolmasi));
            bool gec = tusaBasildi && zaman > gecmeBeklemesi;
            tusaBasildi = false;
            if (gec || zaman >= sure)
            {
                cikiyor = true;
                cikisBasi = zaman;
                // oyun solma sırasında akmaya başlar; girdi kapanınca geri gelir (ana menü varsa ikisini de o yönetir)
                if (!AnaMenu.Acik) Time.timeScale = 1f;
            }
            return;
        }

        float t = Mathf.Clamp01((zaman - cikisBasi) / cikisSolmasi);
        kok.style.opacity = 1f - t * t * (3f - 2f * t);
        if (t >= 1f) Bitir();
    }

    void IcerikSaydamligi(float a)
    {
        icerik1.style.opacity = a;
        icerik2.style.opacity = a;
    }

    void Bitir()
    {
        Acik = false;
        if (!AyarlarMenusu.Acik && !AnaMenu.Acik) Time.timeScale = 1f;
        if (giris != null && !AnaMenu.Acik) giris.etkin = true;
        tusDinleyici?.Dispose();
        tusDinleyici = null;
        if (kok != null) kok.style.display = DisplayStyle.None;
        enabled = false;
    }
}

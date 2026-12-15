using UnityEngine;
using UnityEngine.InputSystem;

// Geçici gösterge: stamina barı, kapaklanma kararması ve geliştirme bilgisi (F2 açar/kapar).
// Gerçek arayüz yapılınca yerini o alır.
public class LeylekHud : MonoBehaviour
{
    // Bağlantılar
    public LeylekHareket leylek;
    public LeylekStamina stamina;

    // Stamina barı (KARARLAR: yeşil, 25 altı sarı, 10 altı kırmızı)
    [Header("Stamina barı")]
    public Color yesil = new Color(0.45f, 0.85f, 0.35f);
    public Color sari = new Color(0.95f, 0.8f, 0.2f);
    public Color kirmizi = new Color(0.9f, 0.25f, 0.2f);
    public float doluGizlemeSuresi = 1.5f;
    [Tooltip("Yer etkisi (yere yakın hızlı dolum) oklarının rengi.")]
    public Color okRengi = new Color(0.6f, 1f, 0.55f);
    Texture2D okDoku;

    // Geliştirme bilgisi
    [Header("Geliştirme")]
    public bool bilgiGoster = true;

    Texture2D beyazDoku;
    float doluSure;
    GUIStyle yaziStili;

    void Awake()
    {
        if (leylek == null) leylek = FindAnyObjectByType<LeylekHareket>();
        if (stamina == null && leylek != null) stamina = leylek.GetComponent<LeylekStamina>();
        beyazDoku = Texture2D.whiteTexture;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.f2Key.wasPressedThisFrame) bilgiGoster = !bilgiGoster;
        if (stamina != null) doluSure = stamina.Oran >= 1f ? doluSure + Time.deltaTime : 0f;
        KareOlc();
    }

    // Kare süresi ölçümü (takılma arama): her saniye ortalama ve en kötü kare
    float kareToplam, kareEnKotu, kareSayac;
    int kareAdet;
    float sonOrtalamaMs, sonEnKotuMs;
    int sonTakilma;
    int takilmaAdet;

    void KareOlc()
    {
        float dt = Time.unscaledDeltaTime;
        kareToplam += dt;
        kareAdet++;
        kareEnKotu = Mathf.Max(kareEnKotu, dt);
        if (kareAdet > 5 && dt > 2.5f * (kareToplam / kareAdet)) takilmaAdet++;
        kareSayac += dt;
        if (kareSayac >= 1f)
        {
            sonOrtalamaMs = kareToplam / kareAdet * 1000f;
            sonEnKotuMs = kareEnKotu * 1000f;
            sonTakilma = takilmaAdet;
            kareToplam = kareEnKotu = kareSayac = 0f;
            kareAdet = takilmaAdet = 0;
        }
    }

    void OnGUI()
    {
        if (leylek == null || AyarlarMenusu.Acik || HaritaEkrani.Acik) return;
        float olcek = Screen.height / 1080f;

        // Stamina barı; yer etkisinde (hızlı dolum) dolu olsa da görünür ve yanında iki yukarı ok
        bool yerEtkisi = leylek.YerEtkisinde && leylek.AnlikDurum == LeylekHareket.Durum.Ucus;
        if (stamina != null && (doluSure < doluGizlemeSuresi || yerEtkisi))
        {
            float g = 260f * olcek, y = 14f * olcek;
            Rect arka = new Rect((Screen.width - g) * 0.5f, Screen.height - 90f * olcek, g, y);
            Ciz(arka, new Color(0f, 0f, 0f, 0.45f));
            float oran = stamina.Oran;
            Color renk = stamina.Deger < 10f ? kirmizi : stamina.Deger < 25f ? sari : yesil;
            Ciz(new Rect(arka.x + 2f, arka.y + 2f, (arka.width - 4f) * oran, arka.height - 4f), renk);
            if (yerEtkisi) DolumOklari(arka, olcek);
        }

        // Geliştirme bilgisi
        if (bilgiGoster)
        {
            if (yaziStili == null) yaziStili = new GUIStyle(GUI.skin.label) { richText = true };
            yaziStili.fontSize = Mathf.RoundToInt(18f * olcek);
            string metin =
                $"<b>{leylek.AnlikDurum}</b>\n" +
                $"Hız {leylek.Hiz:0.0} m/s   Dikey {leylek.DikeyHiz:+0.0;-0.0} m/s\n" +
                $"Yükseklik {leylek.transform.position.y:0} m   Yer üstü {leylek.YerUstu:0.0} m\n" +
                $"Burun {leylek.Pitch:0}°   Yatış {leylek.Yatis:0}°   Zemin {leylek.ZeminAcisi:0}°" + (leylek.Kayiyor ? " KAYIYOR" : "") + "\n" +
                $"Stamina {(stamina != null ? stamina.Deger : 0f):0}" + (leylek.TermikOrani > 0f ? $"   Termik {leylek.TermikOrani * 100f:0}%" : "") + (leylek.YerEtkisinde && leylek.AnlikDurum == LeylekHareket.Durum.Ucus ? "   Yer etkisi" : "") + "\n" +
                $"Kare ort {sonOrtalamaMs:0.0} ms   en kötü {sonEnKotuMs:0.0} ms   takılma {sonTakilma}\n" +
                "F1 serbest kamera · F2 bilgi · F3 harita · Esc menü";
            Rect r = new Rect(16f * olcek, 16f * olcek, 520f * olcek, 200f * olcek);
            GUI.color = new Color(0f, 0f, 0f, 0.6f);
            GUI.Label(new Rect(r.x + 1.5f, r.y + 1.5f, r.width, r.height), metin, yaziStili);
            GUI.color = Color.white;
            GUI.Label(r, metin, yaziStili);
        }

        // Kararma
        if (leylek.Karartma > 0f) Ciz(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, leylek.Karartma));
    }

    // Yer etkisi işareti: barın sağında üst üste iki yukarı ok; aşağıdan yukarı sırayla nabız gibi parlar
    void DolumOklari(Rect bar, float olcek)
    {
        if (okDoku == null) okDoku = OkDokusuYap(32);
        float b = 16f * olcek;
        float x = bar.xMax + 8f * olcek;
        float yAlt = bar.center.y - b * 0.15f;
        Color eski = GUI.color;
        for (int i = 0; i < 2; i++)
        {
            float faz = Time.time * 4f - i * 1.2f;
            float parlak = 0.45f + 0.55f * Mathf.Clamp01(Mathf.Sin(faz) * 0.5f + 0.5f);
            GUI.color = new Color(okRengi.r, okRengi.g, okRengi.b, parlak);
            GUI.DrawTexture(new Rect(x, yAlt - b * 0.55f * i - b * 0.5f, b, b), okDoku);
        }
        GUI.color = eski;
    }

    static Texture2D OkDokusuYap(int n)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var p = new Color[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
            // ters V (yukarı ok): tepe üstte, kollar aşağı açılır
            float hat = 0.35f - Mathf.Abs(u) * 0.75f;
            float uzaklik = Mathf.Abs(v - hat);
            float a = Mathf.Clamp01((0.2f - uzaklik) / 0.06f) * Mathf.Clamp01((0.9f - Mathf.Abs(u)) / 0.06f);
            p[y * n + x] = new Color(1f, 1f, 1f, a);
        }
        t.SetPixels(p);
        t.Apply();
        return t;
    }

    void Ciz(Rect r, Color c)
    {
        Color eski = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, beyazDoku);
        GUI.color = eski;
    }
}

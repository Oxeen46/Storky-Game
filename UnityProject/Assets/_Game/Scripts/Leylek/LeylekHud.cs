using UnityEngine;
using UnityEngine.InputSystem;

// Geçici gösterge: stamina göstergesi, kapaklanma kararması ve geliştirme bilgisi (F2 açar/kapar).
// Gerçek arayüz yapılınca yerini o alır.
public class LeylekHud : MonoBehaviour
{
    // Bağlantılar
    public LeylekHareket leylek;
    public LeylekStamina stamina;

    // Stamina göstergesi (Safa, Oturum 29): Zelda gibi leyleğin yanında yuvarlak; yeşil, 25 altı sarı, 10 altı kırmızı.
    // Ekranın üstüne çizilir (hiçbir şeyin arkasında kalmaz); leyleğin sağ üstünde, kamera açısına göre yer değiştirir.
    [Header("Stamina göstergesi")]
    public Color yesil = new Color(0.45f, 0.85f, 0.35f);
    public Color sari = new Color(0.95f, 0.8f, 0.2f);
    public Color kirmizi = new Color(0.9f, 0.25f, 0.2f);
    public float doluGizlemeSuresi = 1.5f;
    [Tooltip("Göstergenin yarıçapı (1080p ekranda piksel).")]
    public float yaricap = 32f;
    [Tooltip("Göstergenin leyleğin merkezinden uzaklığı (m): yana ve yukarı.")]
    public Vector2 dunyaUzakligi = new Vector2(0.75f, 1.35f);
    [Tooltip("Stamina yetmeyince kırmızı yanıp sönme süresi (sn).")]
    public float yetersizSuresi = 1f;
    [Tooltip("Yer etkisi (yere yakın hızlı dolum) oklarının rengi.")]
    public Color okRengi = new Color(0.6f, 1f, 0.55f);
    Texture2D okDoku;

    // Geliştirme bilgisi
    [Header("Geliştirme")]
    public bool bilgiGoster = true;

    Texture2D beyazDoku;
    float doluSure;
    Texture2D halkaDoku;
    Color32[] halkaPiksel;
    float sonOran = -1f;
    Color sonRenk;
    bool sonYanip;
    Vector2 halkaKonum;
    bool halkaKonumVar;
    float gorunurluk;
    const int halkaBoyu = 128;
    const float icOran = 0.6f;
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

        StaminaCiz(olcek);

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

    // Yuvarlak stamina göstergesi. Dolu ve sakinken ~1,5 sn sonra söner; yer etkisinde ve stamina yetmeyince görünür.
    void StaminaCiz(float olcek)
    {
        if (stamina == null) return;
        Camera kam = Camera.main;
        if (kam == null) return;

        bool yerEtkisi = leylek.YerEtkisinde && leylek.AnlikDurum == LeylekHareket.Durum.Ucus;
        bool yetersiz = Time.time - stamina.SonYetersizZaman < yetersizSuresi;
        bool goster = doluSure < doluGizlemeSuresi || yerEtkisi || yetersiz;
        if (Event.current.type == EventType.Repaint)
            gorunurluk = Mathf.MoveTowards(gorunurluk, goster ? 1f : 0f, Time.unscaledDeltaTime * (goster ? 8f : 3f));
        if (gorunurluk <= 0.001f) { halkaKonumVar = false; return; }

        // Konum: leyleğin sağ üstündeki dünya noktası ekrana izdüşürülür (kameranın sağına göre; açı değişince birlikte döner)
        Vector3 merkez = leylek.transform.position + Vector3.up * 0.9f;
        Vector3 hedefDunya = merkez + kam.transform.right * dunyaUzakligi.x + Vector3.up * (dunyaUzakligi.y - 0.9f);
        Vector3 e = kam.WorldToScreenPoint(hedefDunya);
        Vector3 m = kam.WorldToScreenPoint(merkez);
        if (e.z <= 0f || m.z <= 0f) return;
        float r = yaricap * olcek;
        // leyleğe çok yaklaşmasın (uzak kamerada en az ~1,6 yarıçap yana)
        Vector2 hedef = new Vector2(Mathf.Max(e.x, m.x + r * 1.9f), Screen.height - Mathf.Max(e.y, m.y + r * 0.8f));
        hedef.x = Mathf.Clamp(hedef.x, r + 8f, Screen.width - r - 40f * olcek);
        hedef.y = Mathf.Clamp(hedef.y, r + 8f, Screen.height - r - 8f);
        if (Event.current.type == EventType.Repaint)
        {
            halkaKonum = halkaKonumVar ? Vector2.Lerp(halkaKonum, hedef, 1f - Mathf.Exp(-14f * Time.unscaledDeltaTime)) : hedef;
            halkaKonumVar = true;
        }

        Color renk = stamina.Deger < 10f ? kirmizi : stamina.Deger < 25f ? sari : yesil;
        if (yetersiz && Mathf.Repeat(Time.time * 7f, 1f) < 0.5f) renk = kirmizi;
        HalkaHazirla(stamina.Oran, renk, yetersiz && Mathf.Repeat(Time.time * 7f, 1f) < 0.5f);

        Rect alan = new Rect(halkaKonum.x - r, halkaKonum.y - r, r * 2f, r * 2f);
        Color eski = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, gorunurluk);
        GUI.DrawTexture(alan, halkaDoku);
        GUI.color = eski;
        if (yerEtkisi) DolumOklari(alan, olcek);
    }

    // Halka dokusu: tepeden saat yönünde dolar; boş kısım koyu yarı saydam. Yetersizken boş kısım da kırmızılaşır.
    void HalkaHazirla(float oran, Color renk, bool yanip)
    {
        oran = Mathf.Clamp01(oran);
        if (halkaDoku != null && Mathf.Abs(oran - sonOran) < 0.002f && renk == sonRenk && yanip == sonYanip) return;
        sonYanip = yanip;
        sonOran = oran;
        sonRenk = renk;
        if (halkaDoku == null)
        {
            halkaDoku = new Texture2D(halkaBoyu, halkaBoyu, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            halkaPiksel = new Color32[halkaBoyu * halkaBoyu];
        }
        Color bos = yanip ? new Color(kirmizi.r * 0.6f, kirmizi.g * 0.6f, kirmizi.b * 0.6f, 0.7f) : new Color(0f, 0f, 0f, 0.45f);
        float px = 2f / halkaBoyu;
        for (int y = 0; y < halkaBoyu; y++)
        for (int x = 0; x < halkaBoyu; x++)
        {
            float u = (x + 0.5f) / halkaBoyu * 2f - 1f, v = (y + 0.5f) / halkaBoyu * 2f - 1f;
            float d = Mathf.Sqrt(u * u + v * v);
            float kenar = Mathf.Clamp01((1f - d) / px) * Mathf.Clamp01((d - icOran) / px);
            // açı: tepeden (v = +1) saat yönünde 0..1
            float a = Mathf.Repeat(Mathf.Atan2(u, v) / (2f * Mathf.PI), 1f);
            float dolu = Mathf.Clamp01((oran - a) * 2f * Mathf.PI * d / px);
            Color c = Color.Lerp(bos, renk, dolu);
            // ince koyu dış çizgi: açık zeminde de okunur
            float cizgi = Mathf.Clamp01(1f - Mathf.Abs(d - 0.97f) / (px * 1.5f)) * 0.35f;
            c = Color.Lerp(c, new Color(0.05f, 0.1f, 0.08f, 1f), cizgi * dolu);
            halkaPiksel[y * halkaBoyu + x] = new Color(c.r, c.g, c.b, c.a * kenar);
        }
        halkaDoku.SetPixels32(halkaPiksel);
        halkaDoku.Apply(false);
    }

    // Yer etkisi işareti: göstergenin sağında üst üste iki yukarı ok; aşağıdan yukarı sırayla nabız gibi parlar (Oturum 29: biraz daha belirgin)
    void DolumOklari(Rect halka, float olcek)
    {
        if (okDoku == null) okDoku = OkDokusuYap(32);
        float b = 20f * olcek;
        float x = halka.xMax + 5f * olcek;
        float yAlt = halka.center.y + b * 0.2f;
        Color eski = GUI.color;
        for (int i = 0; i < 2; i++)
        {
            float faz = Time.time * 4f - i * 1.2f;
            float parlak = 0.6f + 0.4f * Mathf.Clamp01(Mathf.Sin(faz) * 0.5f + 0.5f);
            Rect r = new Rect(x, yAlt - b * 0.6f * i - b * 0.5f, b, b);
            GUI.color = new Color(0f, 0.15f, 0f, parlak * 0.5f * gorunurluk);
            GUI.DrawTexture(new Rect(r.x + 1.5f * olcek, r.y + 1.5f * olcek, b, b), okDoku);
            GUI.color = new Color(okRengi.r, okRengi.g, okRengi.b, parlak * gorunurluk);
            GUI.DrawTexture(r, okDoku);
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

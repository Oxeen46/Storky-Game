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
    // Ekranın üstüne çizilir (hiçbir şeyin arkasında kalmaz); leyleğin sol üstünde (Zelda gibi), kamera açısına göre yer değiştirir.
    // Görünüş (Safa, Oturum 29): parlak metal çerçeve, parlayan dolgu ve çevresinde ışıltı; yeşil adada da seçilir.
    [Header("Stamina göstergesi")]
    public Color yesil = new Color(0.55f, 1f, 0.3f);
    public Color sari = new Color(1f, 0.85f, 0.2f);
    public Color kirmizi = new Color(1f, 0.25f, 0.2f);
    public float doluGizlemeSuresi = 1.5f;
    [Tooltip("Göstergenin yarıçapı (1080p ekranda piksel).")]
    public float yaricap = 24f;
    [Tooltip("Göstergenin leyleğin merkezinden uzaklığı (m): sola ve yukarı.")]
    public Vector2 dunyaUzakligi = new Vector2(0.75f, 1.35f);
    [Tooltip("Stamina yetmeyince kırmızı yanıp sönme süresi (sn).")]
    public float yetersizSuresi = 1f;
    [Tooltip("Yer etkisi (yere yakın hızlı dolum) oklarının rengi.")]
    public Color okRengi = new Color(0.45f, 1f, 0.3f);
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
    const int halkaBoyu = 160;
    const float isiltiPayi = 1.4f;   // doku, halkanın 1,4 katı: dışı ışıltı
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

        // Konum: leyleğin sol üstündeki dünya noktası ekrana izdüşürülür (kameranın soluna göre; açı değişince birlikte döner)
        Vector3 merkez = leylek.transform.position + Vector3.up * 0.9f;
        Vector3 hedefDunya = merkez - kam.transform.right * dunyaUzakligi.x + Vector3.up * (dunyaUzakligi.y - 0.9f);
        Vector3 e = kam.WorldToScreenPoint(hedefDunya);
        Vector3 m = kam.WorldToScreenPoint(merkez);
        if (e.z <= 0f || m.z <= 0f) return;
        float r = yaricap * olcek;
        // leyleğe çok yaklaşmasın (uzak kamerada en az ~2,3 yarıçap yana)
        Vector2 hedef = new Vector2(Mathf.Min(e.x, m.x - r * 2.3f), Screen.height - Mathf.Max(e.y, m.y + r * 0.8f));
        hedef.x = Mathf.Clamp(hedef.x, r + 44f * olcek, Screen.width - r - 8f);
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
        float rd = r * isiltiPayi;
        Color eski = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, gorunurluk);
        GUI.DrawTexture(new Rect(halkaKonum.x - rd, halkaKonum.y - rd, rd * 2f, rd * 2f), halkaDoku);
        GUI.color = eski;
        if (yerEtkisi) DolumOklari(alan, olcek);
    }

    // Halka dokusu: tepeden saat yönünde dolar. Dıştan içe: ışıltı, parlak metal dış çember, dolgu (boru gibi gölgeli,
    // sol üstte parlama), parlak metal iç çember. Boş kısım koyu; yetersizken kırmızılaşır.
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
        const float disR = 1f, disMetal = 0.86f, icMetal = 0.66f, icR = 0.55f;
        Color bos = yanip ? new Color(0.55f, 0.08f, 0.06f, 0.85f) : new Color(0.04f, 0.07f, 0.09f, 0.7f);
        Color metalKoyu = new Color(0.66f, 0.62f, 0.54f), metalAcik = new Color(1f, 1f, 0.96f);
        Color isilti = Color.Lerp(Color.white, renk, 0.25f);
        Vector2 isik = new Vector2(-0.6f, 0.8f);
        float px = 2f * isiltiPayi / halkaBoyu;
        for (int y = 0; y < halkaBoyu; y++)
        for (int x = 0; x < halkaBoyu; x++)
        {
            float u = ((x + 0.5f) / halkaBoyu * 2f - 1f) * isiltiPayi, v = ((y + 0.5f) / halkaBoyu * 2f - 1f) * isiltiPayi;
            float d = Mathf.Sqrt(u * u + v * v);
            Vector2 yon = d > 0.0001f ? new Vector2(u / d, v / d) : Vector2.up;
            float yuz = Vector2.Dot(yon, isik);   // ışığa bakan taraf +1

            // ışıltı: halkanın dışında ve içinde yumuşak açık hale
            float disI = Mathf.Clamp01(1f - (d - disR) / (isiltiPayi - disR));
            float icI = Mathf.Clamp01(1f - (icR - d) / 0.22f);
            float hale = d > disR ? 0.85f * disI * disI : d < icR ? 0.45f * icI * icI : 0f;
            Color c = new Color(isilti.r, isilti.g, isilti.b, hale);

            float halka = Mathf.Clamp01((disR - d) / px) * Mathf.Clamp01((d - icR) / px);
            if (halka > 0f)
            {
                Color h;
                bool metal = d > disMetal || d < icMetal;
                if (metal)
                {
                    // parlak metal: ışığa bakan yüz açık, karşısı koyu; ortasında ince parlama çizgisi
                    float m = d > disMetal ? Mathf.InverseLerp(disMetal, disR, d) : Mathf.InverseLerp(icR, icMetal, d);
                    float parlama = Mathf.Exp(-Mathf.Pow((m - 0.45f) / 0.25f, 2f));
                    h = Color.Lerp(metalKoyu, metalAcik, 0.5f + 0.5f * (d > disMetal ? yuz : -yuz));
                    h = Color.Lerp(h, Color.white, parlama * 0.75f);
                    // kenarlarda koyu ince çizgi: her zeminde okunur
                    float cizgi = Mathf.Clamp01(1f - Mathf.Min(disR - d, d - icR) / (px * 1.5f));
                    h = Color.Lerp(h, new Color(0.2f, 0.17f, 0.12f), cizgi * 0.7f);
                    h.a = 1f;
                }
                else
                {
                    float a = Mathf.Repeat(Mathf.Atan2(u, v) / (2f * Mathf.PI), 1f);
                    float dolu = Mathf.Clamp01((oran - a) * 2f * Mathf.PI * d / px);
                    // boru gölgesi ve parlama: bandın ışığa yakın kenarı parlar
                    float t = Mathf.InverseLerp(icMetal, disMetal, d);
                    float golge = 0.85f + 0.3f * Mathf.Sin(t * Mathf.PI);
                    float parlama = Mathf.Exp(-Mathf.Pow((t - 0.62f) / 0.16f, 2f)) * Mathf.Clamp01(0.35f + 0.65f * yuz);
                    Color dolgu = renk * golge;
                    dolgu = Color.Lerp(dolgu, Color.white, parlama * 0.8f);
                    dolgu.a = 1f;
                    h = Color.Lerp(bos, dolgu, dolu);
                }
                // halka, ışıltının üstüne biner (kenarı yumuşak)
                float ust = h.a * halka;
                float alfa = ust + c.a * (1f - ust);
                Color birlesik = alfa > 0f ? (h * ust + c * c.a * (1f - ust)) / alfa : h;
                c = new Color(birlesik.r, birlesik.g, birlesik.b, alfa);
            }
            halkaPiksel[y * halkaBoyu + x] = c;
        }
        halkaDoku.SetPixels32(halkaPiksel);
        halkaDoku.Apply(false);
    }

    // Yer etkisi işareti: göstergenin solunda üst üste iki kalın, parlayan yukarı ok; aşağıdan yukarı sırayla nabız gibi parlar
    void DolumOklari(Rect halka, float olcek)
    {
        if (okDoku == null) okDoku = OkDokusuYap(48, okRengi);
        float b = 26f * olcek;
        float x = halka.xMin - b * 0.85f;
        float yAlt = halka.center.y + b * 0.15f;
        Color eski = GUI.color;
        for (int i = 0; i < 2; i++)
        {
            float faz = Time.time * 4f - i * 1.2f;
            float parlak = 0.65f + 0.35f * Mathf.Clamp01(Mathf.Sin(faz) * 0.5f + 0.5f);
            GUI.color = new Color(1f, 1f, 1f, parlak * gorunurluk);
            GUI.DrawTexture(new Rect(x - b * 0.5f, yAlt - b * 0.5f * i - b * 0.5f, b, b), okDoku);
        }
        GUI.color = eski;
    }

    // Ok dokusu: kalın ters V; ortası beyaza yakın parlak, kenarı koyu ince çizgi, dışında ışıltı
    static Texture2D OkDokusuYap(int n, Color renk)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var p = new Color[n * n];
        const float yari = 0.2f, cizgi = 0.07f, hale = 0.28f, olc = 1.45f;
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float u = ((x + 0.5f) / n * 2f - 1f) * olc, v = ((y + 0.5f) / n * 2f - 1f) * olc;
            float hat = 0.35f - Mathf.Abs(u) * 0.75f;
            // kol uçları yuvarlatılmış: uç noktasına uzaklıkla sınırla
            float uzaklik = Mathf.Abs(v - hat) * 0.8f;
            float uc = Mathf.Max(0f, Mathf.Abs(u) - 0.85f);
            uzaklik = Mathf.Sqrt(uzaklik * uzaklik + uc * uc);
            Color c;
            if (uzaklik < yari)
            {
                float ic = uzaklik / yari;
                c = Color.Lerp(Color.Lerp(Color.white, renk, 0.35f), renk * 1.1f, Mathf.Sqrt(ic));
                c.a = 1f;
            }
            else if (uzaklik < yari + cizgi)
            {
                float k = Mathf.InverseLerp(yari, yari + cizgi, uzaklik);
                c = Color.Lerp(new Color(0.05f, 0.25f, 0.05f, 1f), new Color(0.05f, 0.25f, 0.05f, 0.85f), k);
            }
            else
            {
                float k = Mathf.Clamp01(1f - (uzaklik - yari - cizgi) / hale);
                c = Color.Lerp(Color.white, renk, 0.3f);
                c.a = 0.85f * k * k;
            }
            p[y * n + x] = c;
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

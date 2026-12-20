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
    // Görünüş (Safa, Oturum 29, Zelda görseliyle): kalın, içi dolu halka, ortada küçük delik; kenarlar düz ince koyu çizgi,
    // ışıltı yok; dolgu parlak metal gibi (üstte keskin parlama, altta koyu yansıma). Adrenalin okları altın sarısı, aynı metal.
    [Header("Stamina göstergesi")]
    public Color yesil = new Color(0.3f, 1f, 0.18f);
    public Color sari = new Color(1f, 0.86f, 0.08f);
    public Color kirmizi = new Color(1f, 0.2f, 0.15f);
    // Malzeme: halka dolgusu ve okların görünüşü (Safa seçecek, Oturum 29)
    public enum Malzeme { Duz, Toon, Jel, AcikMetal, Cam, Neon, Metal }
    [Tooltip("Gösterge ve okların malzemesi.")]
    public Malzeme malzeme = Malzeme.Toon;   // Safa seçti: çizgi film (Oturum 29)
    public float doluGizlemeSuresi = 1.5f;
    [Tooltip("Göstergenin yarıçapı (1080p ekranda piksel).")]
    public float yaricap = 24f;
    [Tooltip("Göstergenin leyleğin merkezinden uzaklığı (m): sola ve yukarı.")]
    public Vector2 dunyaUzakligi = new Vector2(0.4f, 1.2f);
    [Tooltip("Stamina yetmeyince kırmızı yanıp sönme süresi (sn).")]
    public float yetersizSuresi = 1f;
    [Tooltip("Yer etkisi (yere yakın hızlı dolum) oklarının rengi: altın sarısı.")]
    public Color okRengi = new Color(1f, 0.8f, 0.06f);
    Texture2D okDoku;
    Malzeme okMalzeme;

    // Geliştirme bilgisi
    [Header("Geliştirme")]
    [Tooltip("Sol üstteki geliştirme bilgisi; F2 açar/kapar. Test edenler için kapalı başlar (Oturum 29).")]
    public bool bilgiGoster = false;

    Texture2D beyazDoku;
    float doluSure;
    Texture2D halkaDoku;
    Color32[] halkaPiksel;
    float sonOran = -1f;
    Malzeme halkaMalzeme;
    Color sonRenk;
    bool sonYanip;
    Vector2 halkaKonum;
    bool halkaKonumVar;
    float gorunurluk;
    const int halkaBoyu = 160;
    GUIStyle yaziStili;
    LeylekEtkilesim etkilesim;

    void Awake()
    {
        if (leylek == null) leylek = FindAnyObjectByType<LeylekHareket>();
        if (stamina == null && leylek != null) stamina = leylek.GetComponent<LeylekStamina>();
        if (leylek != null) etkilesim = leylek.GetComponent<LeylekEtkilesim>();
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
        if (leylek == null || AyarlarMenusu.Acik || HaritaEkrani.Acik || AcilisEkrani.Acik || HataBildirimi.Acik) return;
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

        IcMekanGecisi gecis = IcMekanGecisi.Aktif;
        EtkilesimNoktalari(olcek);
        if (etkilesim != null && etkilesim.Yakindaki != null)
            EtkilesimCiz(olcek, Metinler.Al(etkilesim.Yakindaki.YaziAnahtari));

        // Kararma (kapaklanma ve kapı geçişi)
        float karartma = Mathf.Max(leylek.Karartma, gecis != null ? gecis.Karartma : 0f);
        if (karartma > 0f) Ciz(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0f, 0f, 0f, karartma));
    }

    // Etkileşim noktaları (Safa, Oturum 33): yaklaşınca nesnenin üstünde küçük bir nokta belirir, tuş yazmaz.
    // Arada engel varsa görünmez; etkileşime geçilebilecek yerde biraz büyür.
    void EtkilesimNoktalari(float olcek)
    {
        if (Event.current.type != EventType.Repaint) return;
        Camera kam = Camera.main;
        if (kam == null) return;
        foreach (EtkilesimNoktasi n in EtkilesimNoktasi.Acik)
        {
            Vector3 p = n.SimgeKonumu;
            Vector3 e = kam.WorldToScreenPoint(p);
            bool ekranda = e.z > 0f && e.x > 0f && e.x < Screen.width && e.y > 0f && e.y < Screen.height;
            bool goster = ekranda && n.Kullanilabilir && Vector3.Distance(leylek.transform.position, p) < n.simgeMesafesi
                          && !Physics.Linecast(kam.transform.position, p, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            n.simgeGorunurluk = Mathf.MoveTowards(n.simgeGorunurluk, goster ? 1f : 0f, Time.unscaledDeltaTime * 5f);
            if (n.simgeGorunurluk <= 0f || e.z <= 0f) continue;

            bool yakin = etkilesim != null && etkilesim.Yakindaki == n;
            NoktaCiz(new Vector2(e.x, Screen.height - e.y), (yakin ? 20f : 14f) * olcek, n.simgeGorunurluk);
        }
    }

    // Açık renk nokta, çevresinde ince koyu halka (her zeminde seçilsin)
    void NoktaCiz(Vector2 m, float cap, float a)
    {
        float dis = cap * 1.5f;
        GUI.DrawTexture(new Rect(m.x - dis * 0.5f, m.y - dis * 0.5f, dis, dis), beyazDoku, ScaleMode.StretchToFill, true, 0f,
            new Color(0.08f, 0.1f, 0.14f, 0.6f * a), 0f, dis * 0.5f);
        GUI.DrawTexture(new Rect(m.x - cap * 0.5f, m.y - cap * 0.5f, cap, cap), beyazDoku, ScaleMode.StretchToFill, true, 0f,
            new Color(1f, 0.97f, 0.9f, a), 0f, cap * 0.5f);
    }

    void EtkilesimStiliKur()
    {
        if (etkilesimStili == null)
            etkilesimStili = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, wordWrap = false };
    }

    // PlayStation tuş şekilleri (çarpı, daire, kare, üçgen); bir kez çizilip saklanır
    readonly Texture2D[] psSekilleri = new Texture2D[4];

    Texture2D PsSekli(Tuslar.TusSekli sekil)
    {
        if (sekil == Tuslar.TusSekli.Yok) return null;
        int i = (int)sekil - 1;
        if (psSekilleri[i] == null) psSekilleri[i] = SekilDokusu(sekil);
        return psSekilleri[i];
    }

    static Texture2D SekilDokusu(Tuslar.TusSekli sekil)
    {
        const int n = 96;
        const float kalin = 0.07f;
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var p = new Color[n * n];
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float u = (x + 0.5f) / n * 2f - 1f, v = (y + 0.5f) / n * 2f - 1f;
            float d;   // çizgiye uzaklık
            switch (sekil)
            {
                case Tuslar.TusSekli.Carpi:
                    d = Mathf.Min(Parca(u, v, -0.45f, -0.45f, 0.45f, 0.45f), Parca(u, v, -0.45f, 0.45f, 0.45f, -0.45f));
                    break;
                case Tuslar.TusSekli.Daire:
                    d = Mathf.Abs(Mathf.Sqrt(u * u + v * v) - 0.5f);
                    break;
                case Tuslar.TusSekli.Kare:
                    d = Mathf.Min(Mathf.Min(Parca(u, v, -0.45f, -0.45f, 0.45f, -0.45f), Parca(u, v, -0.45f, 0.45f, 0.45f, 0.45f)),
                                  Mathf.Min(Parca(u, v, -0.45f, -0.45f, -0.45f, 0.45f), Parca(u, v, 0.45f, -0.45f, 0.45f, 0.45f)));
                    break;
                default:
                    d = Mathf.Min(Parca(u, v, -0.52f, -0.35f, 0.52f, -0.35f),
                                  Mathf.Min(Parca(u, v, -0.52f, -0.35f, 0f, 0.55f), Parca(u, v, 0.52f, -0.35f, 0f, 0.55f)));
                    break;
            }
            p[y * n + x] = new Color(0.08f, 0.1f, 0.14f, Mathf.Clamp01((kalin - d) * n * 0.5f + 0.5f));
        }
        t.SetPixels(p);
        t.Apply();
        return t;
    }

    // Noktanın doğru parçasına uzaklığı
    static float Parca(float x, float y, float ax, float ay, float bx, float by)
    {
        Vector2 a = new Vector2(ax, ay), ab = new Vector2(bx, by) - a, ap = new Vector2(x, y) - a;
        return (ap - ab * Mathf.Clamp01(Vector2.Dot(ap, ab) / ab.sqrMagnitude)).magnitude;
    }

    // Etkileşim yazısı: ekranın alt ortasında koyu şerit; solda tuş, sağda ne yapacağı (ör. "F  Enter").
    // Tuş kullanılan cihaza göredir: klavye, Xbox, PlayStation (şekliyle) ya da Nintendo.
    GUIStyle etkilesimStili;

    void EtkilesimCiz(float olcek, string yazi)
    {
        if (Event.current.type != EventType.Repaint) return;
        EtkilesimStiliKur();
        etkilesimStili.fontSize = Mathf.RoundToInt(28f * olcek);
        Tuslar.Cihaz cihaz = LeylekGiris.GamepadKullaniliyor ? Tuslar.Cihaz.Gamepad : Tuslar.Cihaz.KlavyeFare;
        string tus = Tuslar.Ad(Tuslar.Islem.Etkilesim, cihaz);
        Texture2D sekil = cihaz == Tuslar.Cihaz.Gamepad ? PsSekli(Tuslar.Sekil(Tuslar.Islem.Etkilesim)) : null;

        float pay = 12f * olcek, tusBoy = 44f * olcek;
        float tusGen = sekil != null ? tusBoy : Mathf.Max(tusBoy, etkilesimStili.CalcSize(new GUIContent(tus)).x + pay * 2f);
        float yaziGen = etkilesimStili.CalcSize(new GUIContent(yazi)).x + pay * 2f;
        var kutu = new Rect(0f, Screen.height * 0.78f, tusGen + yaziGen + pay * 2f, tusBoy + pay * 2f);
        kutu.x = (Screen.width - kutu.width) * 0.5f;
        var tusKutu = new Rect(kutu.x + pay, kutu.y + pay, tusGen, tusBoy);

        GUI.DrawTexture(kutu, beyazDoku, ScaleMode.StretchToFill, true, 0f, new Color(0.08f, 0.1f, 0.14f, 0.8f), 0f, 16f * olcek);
        GUI.DrawTexture(tusKutu, beyazDoku, ScaleMode.StretchToFill, true, 0f, new Color(1f, 0.97f, 0.9f), 0f, 9f * olcek);
        etkilesimStili.normal.textColor = new Color(0.08f, 0.1f, 0.14f);
        if (sekil != null) GUI.DrawTexture(tusKutu, sekil, ScaleMode.ScaleToFit);
        else GUI.Label(tusKutu, tus, etkilesimStili);
        etkilesimStili.normal.textColor = new Color(1f, 0.97f, 0.9f);
        GUI.Label(new Rect(tusKutu.xMax + pay * 0.5f, tusKutu.y, yaziGen, tusBoy), yazi, etkilesimStili);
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
        // leyleğe değmesin ama uzak da kalmasın (uzak kamerada en az ~1,8 yarıçap yana)
        Vector2 hedef = new Vector2(Mathf.Min(e.x, m.x - r * 1.8f), Screen.height - Mathf.Max(e.y, m.y + r * 0.8f));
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
        Color eski = GUI.color;
        GUI.color = new Color(1f, 1f, 1f, gorunurluk);
        GUI.DrawTexture(alan, halkaDoku);
        GUI.color = eski;
        if (yerEtkisi) DolumOklari(alan, olcek);
    }

    // Malzeme gölgesi. l: dikey konum (-1 alt, +1 üst); t: bandın kalınlığı boyunca 0 (iç) .. 1 (dış).
    // Halka ve oklar aynı işlevi kullanır.
    public static Color Boya(Malzeme m, Color renk, float l, float t)
    {
        Color c;
        switch (m)
        {
            case Malzeme.Duz:   // düz canlı renk, üstte hafif aydınlık
                c = renk * (0.96f + 0.08f * l);
                break;
            case Malzeme.Toon:  // iki ton (çizgi film): üst yarı açık, alt yarı ana renk, üstte ince beyaz parlama
                c = l > 0.05f ? Color.Lerp(renk, Color.white, 0.22f) : renk * 0.9f;
                if (l > 0.5f && l < 0.66f) c = Color.Lerp(c, Color.white, 0.75f);
                break;
            case Malzeme.Jel:   // şeker gibi parlak: üstte yumuşak beyaz parlama, altta hafif geri yansıma
            {
                c = renk * (0.88f + 0.12f * l);
                float ust = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.05f, 0.55f, l)) * (1f - 0.35f * Mathf.InverseLerp(0.85f, 1f, l));
                c = Color.Lerp(c, Color.white, 0.5f * ust);
                c = Color.Lerp(c, Color.white, 0.15f * Mathf.InverseLerp(-0.55f, -0.95f, l));
                break;
            }
            case Malzeme.AcikMetal:   // açık, parlak metal: koyu bant yok, üstte keskin parlama
            {
                c = renk * (0.92f + 0.1f * l);
                c -= renk * 0.1f * Mathf.Exp(-Mathf.Pow((l + 0.1f) / 0.25f, 2f));
                c = Color.Lerp(c, Color.white, 0.7f * Mathf.Exp(-Mathf.Pow((l - 0.42f) / 0.1f, 2f)));
                c = Color.Lerp(c, Color.white, 0.25f * Mathf.Exp(-Mathf.Pow((l + 0.72f) / 0.12f, 2f)));
                break;
            }
            case Malzeme.Cam:   // cam: hafif saydam açık renk, kenarlarında parlak çizgi
            {
                c = Color.Lerp(renk, Color.white, 0.12f);
                float kenarIsik = Mathf.Exp(-Mathf.Pow((t - 0.86f) / 0.07f, 2f)) * Mathf.Clamp01(0.4f + l) + Mathf.Exp(-Mathf.Pow((t - 0.12f) / 0.07f, 2f)) * Mathf.Clamp01(0.4f - l);
                c = Color.Lerp(c, Color.white, 0.75f * kenarIsik);
                c.a = Mathf.Lerp(0.72f, 1f, kenarIsik);
                return c;
            }
            case Malzeme.Neon:  // neon: bandın ortası beyaza yakın parlak, kenarlara doğru doygun renk
                c = Color.Lerp(renk, Color.white, 0.6f * Mathf.Exp(-Mathf.Pow((t - 0.5f) / 0.17f, 2f)));
                break;
            default:            // koyu bantlı metal (eski)
            {
                float ton = 0.72f + 0.28f * l;
                ton -= 0.32f * Mathf.Exp(-Mathf.Pow((l + 0.05f) / 0.2f, 2f));
                ton += 0.18f * Mathf.Exp(-Mathf.Pow((l + 0.75f) / 0.2f, 2f));
                c = renk * Mathf.Max(0.25f, ton);
                c = Color.Lerp(c, Color.white, Mathf.Exp(-Mathf.Pow((l - 0.42f) / 0.1f, 2f)) * 0.75f + Mathf.Clamp01(l - 0.6f) * 0.5f);
                break;
            }
        }
        c.a = 1f;
        return c;
    }

    // Halka dokusu: tepeden saat yönünde dolar. Dışta ve iç delikte düz ince koyu çizgi; dolgu seçili malzeme; boş kısım koyu.
    // Yetersizken boş kısım kırmızılaşır.
    void HalkaHazirla(float oran, Color renk, bool yanip)
    {
        oran = Mathf.Clamp01(oran);
        if (halkaDoku != null && Mathf.Abs(oran - sonOran) < 0.002f && renk == sonRenk && yanip == sonYanip && malzeme == halkaMalzeme) return;
        halkaMalzeme = malzeme;
        sonYanip = yanip;
        sonOran = oran;
        sonRenk = renk;
        if (halkaDoku == null)
        {
            halkaDoku = new Texture2D(halkaBoyu, halkaBoyu, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            halkaPiksel = new Color32[halkaBoyu * halkaBoyu];
        }
        HalkaBoya(halkaPiksel, halkaBoyu, oran, renk, yanip, malzeme);
        halkaDoku.SetPixels32(halkaPiksel);
        halkaDoku.Apply(false);
    }

    public static void HalkaBoya(Color32[] halkaPiksel, int halkaBoyu, float oran, Color renk, bool yanip, Malzeme malzeme)
    {
        const float disR = 1f, icR = 0.34f, cizgi = 0.07f;
        Color bos = yanip ? new Color(0.5f, 0.07f, 0.05f, 0.85f) : new Color(0.05f, 0.07f, 0.08f, 0.72f);
        Color cizgiRengi = new Color(0.06f, 0.07f, 0.06f, 0.95f);
        float px = 2f / halkaBoyu;
        for (int y = 0; y < halkaBoyu; y++)
        for (int x = 0; x < halkaBoyu; x++)
        {
            float u = (x + 0.5f) / halkaBoyu * 2f - 1f, v = (y + 0.5f) / halkaBoyu * 2f - 1f;
            float d = Mathf.Sqrt(u * u + v * v);
            float kenar = Mathf.Clamp01((disR - d) / px) * Mathf.Clamp01((d - icR) / px);
            if (kenar <= 0f) { halkaPiksel[y * halkaBoyu + x] = new Color32(0, 0, 0, 0); continue; }

            Color c;
            if (d > disR - cizgi || d < icR + cizgi) c = cizgiRengi;
            else
            {
                float a = Mathf.Repeat(Mathf.Atan2(u, v) / (2f * Mathf.PI), 1f);
                float dolu = Mathf.Clamp01((oran - a) * 2f * Mathf.PI * d / px);
                float t = Mathf.InverseLerp(icR + cizgi, disR - cizgi, d);
                c = Color.Lerp(bos, Boya(malzeme, renk, v, t), dolu);
                // çizgiyle dolgu arası yumuşak geçiş
                float gecis = Mathf.Clamp01(Mathf.Min(disR - cizgi - d, d - icR - cizgi) / px);
                c = Color.Lerp(cizgiRengi, c, gecis);
            }
            c.a *= kenar;
            halkaPiksel[y * halkaBoyu + x] = c;
        }
    }

    // Yer etkisi işareti: göstergenin solunda üst üste iki kalın (Oturum 29: 2 katı), altın sarısı yukarı ok; aşağıdan yukarı sırayla nabız gibi parlar
    void DolumOklari(Rect halka, float olcek)
    {
        if (okDoku == null || okMalzeme != malzeme) { okDoku = OkDokusuYap(72, okRengi, malzeme); okMalzeme = malzeme; }
        float b = 30f * olcek;
        float x = halka.xMin - b * 0.55f;
        float yAlt = halka.center.y + b * 0.2f;
        Color eski = GUI.color;
        for (int i = 0; i < 2; i++)
        {
            float faz = Time.time * 4f - i * 1.2f;
            float parlak = 0.7f + 0.3f * Mathf.Clamp01(Mathf.Sin(faz) * 0.5f + 0.5f);
            GUI.color = new Color(parlak, parlak, parlak, gorunurluk);
            GUI.DrawTexture(new Rect(x - b * 0.5f, yAlt - b * 0.5f * i - b * 0.5f, b, b), okDoku);
        }
        GUI.color = eski;
    }

    // Ok dokusu: kalın ters V, halkayla aynı malzeme; kenarı düz ince koyu çizgi, ışıltı yok
    public static Texture2D OkDokusuYap(int n, Color renk, Malzeme malzeme)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var p = new Color[n * n];
        const float yari = 0.4f, cizgi = 0.07f, olc = 1.28f;
        float px = 2f * olc / n;
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            float u = ((x + 0.5f) / n * 2f - 1f) * olc, v = ((y + 0.5f) / n * 2f - 1f) * olc;
            float hat = 0.45f - Mathf.Abs(u) * 0.75f;
            float uzaklik = Mathf.Abs(v - hat) * 0.8f;
            float uc = Mathf.Max(0f, Mathf.Abs(u) - 0.62f);
            uzaklik = Mathf.Sqrt(uzaklik * uzaklik + uc * uc);
            float dis = yari + cizgi;
            float kenar = Mathf.Clamp01((dis - uzaklik) / px);
            if (kenar <= 0f) { p[y * n + x] = Color.clear; continue; }
            // malzeme tonu okun kendi kalınlığı boyunca: l üst kenarda +1, alt kenarda -1
            float l = Mathf.Clamp((v - hat) / (yari / 0.8f), -1f, 1f);
            Color boya = Boya(malzeme, renk, l, l * 0.5f + 0.5f);
            Color c = Color.Lerp(boya, new Color(0.12f, 0.08f, 0.02f, 1f), Mathf.Clamp01((uzaklik - yari) / px + 0.5f));
            c.a = kenar * Mathf.Max(boya.a, Mathf.Clamp01((uzaklik - yari) / px + 0.5f));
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

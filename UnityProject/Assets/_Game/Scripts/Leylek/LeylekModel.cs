using UnityEngine;

// Kahraman leylek modeli (Storky.prefab): animasyonları LeylekHareket durumuna göre seçer, gövdeyi döndürür,
// şapka / altın tüy / kundak görünürlüğünü, göz kırpmayı ve kanat ucu izlerini yönetir.
// Burun açısı, yatış, dönüş eğilmesi ve kapaklanma kodla verilir (KARARLAR: Air Roll ve stall için ayrı animasyon yok);
// kök nesne yalnızca yön (yaw) taşır.
[RequireComponent(typeof(LeylekHareket))]
public class LeylekModel : MonoBehaviour
{
    // Model
    [Header("Model")]
    public GameObject modelKalibi;
    [Tooltip("Animasyonlar arası geçiş süresi (sn).")]
    public float gecisSuresi = 0.15f;

    // Eşyalar (KARARLAR: şapka M1'de, altın tüy finalde; kundak yalnızca taşırken)
    [Header("Eşyalar")]
    public bool sapka;
    public bool altinTuy;
    public bool kundak;

    // Gövde açıları
    [Header("Görünüş")]
    [Tooltip("Çubukla dönerken görsel eğilme (derece).")]
    public float donusEgilmesi = 20f;
    [Tooltip("Frende gövdenin dikleşmesi (derece).")]
    public float frenDiklesmesi = 50f;
    public float yumusaklik = 12f;
    [Tooltip("Air Roll düze oturunca sallantının açısı (derece) ve süresi (sn).")]
    public float oturmaGenligi = 6f;
    public float oturmaSuresi = 0.35f;
    [Tooltip("Ağaç tacına girince sendelemenin açısı (derece) ve süresi (sn).")]
    public float sendelemeGenligi = 14f;
    public float sendelemeSuresi = 1.2f;
    [Tooltip("Keskin dönüşte (koşarken ters yöne basınca) fren sırasında gövdenin geriye yaslanması (derece).")]
    public float keskinEgilme = 12f;
    [Tooltip("Suda batarken başın kalkması (derece).")]
    public float batmaDiklesmesi = 35f;
    [Tooltip("Burun açısı karışımı: bu açıda (derece) burun pozu tam uygulanır.")]
    public float burunPozAcisi = 35f;
    [Tooltip("Yüksek hız pozu bu hızlar arasında devreye girer (m/s).")]
    public Vector2 hizliPozAraligi = new Vector2(18f, 28f);

    // Adım eşlemesi: ayak yere basarken kaymasın diye adım hızı gerçek hıza bölünür.
    // Doğal hız = klibin 1x oynarken ayağın geri kayma hızı (LeylekAnimasyon.py ADIM, dogal_hiz).
    [Header("Adımlar")]
    [Tooltip("Yürüme klibinin doğal hızı (m/s, 1x oynatmada).")]
    public float yurumeDogalHiz = 1.94f;
    [Tooltip("Koşma klibinin doğal hızı (m/s, 1x oynatmada).")]
    public float kosmaDogalHiz = 4.38f;
    [Tooltip("Animator'daki Yer karışımının yürüme ve koşma eşikleri (m/s; LeylekAnimatorKurucu ile aynı).")]
    public Vector2 yerEsikleri = new Vector2(3.5f, 10f);
    [Tooltip("Yere bu hızın üstünde değince iniş klibi atlanır, adımlama hemen başlar (m/s).")]
    public float inisAtlamaHizi = 1f;

    // Kapaklanma (Safa, Oturum 17): kodla takla atar; en az bir tam takladan sonra yere değince iskeleti fizik
    // devralır ve leylek doğal biçimde yığılır (LeylekYigilma). Checkpoint'e ışınlanınca görünüş anında düzelir.
    [Header("Kapaklanma")]
    [Tooltip("Takla dönüş hızı (derece/sn).")]
    public float taklaHizi = 600f;
    [Tooltip("Fizik devralırken taklanın dönüşünden aktarılan oran.")]
    [Range(0f, 1f)] public float yigilmaDonmeOrani = 0.6f;

    // Göz kırpma
    [Header("Göz kırpma")]
    public Vector2 kirpmaAraligi = new Vector2(2f, 6f);

    // Kanat ucu izleri (KARARLAR: ~16 m/s üstünde ince iz çizgileri)
    [Header("Kanat ucu izleri")]
    public float izHizi = 16f;
    public float izSuresi = 0.35f;
    public float izGenisligi = 0.035f;
    public Color izRengi = new Color(1f, 1f, 1f, 0.55f);

    // Parçalar
    LeylekHareket hareket;
    Transform pivot;
    Animator anim;
    Renderer rSapka, rAltinTuy, rKundak;
    TrailRenderer izSol, izSag;
    int katmanVurus, katmanTasima, katmanGoz;

    // Durum
    float gorselPitch, gorselRoll, takla;
    LeylekYigilma yigilma;
    bool isinlanmaGoruldu;
    LeylekHareket.Durum oncekiDurum;
    string anlikDurum = "";
    string tekSeferlik;
    float tekSeferlikBitis;
    float oncekiVurus = -1f, vurusAgirlik, tasimaAgirlik, gozAgirlik, sonrakiKirpma, kirpmaBitis;

    // Parametreler
    static readonly int pYerHiz = Animator.StringToHash("YerHiz");
    static readonly int pAdimHizi = Animator.StringToHash("AdimHizi");
    static readonly int pBurun = Animator.StringToHash("Burun");
    static readonly int pHizli = Animator.StringToHash("Hizli");
    static readonly int pFrenHiz = Animator.StringToHash("FrenHiz");

    // Yaşam döngüsü
    void Awake()
    {
        hareket = GetComponent<LeylekHareket>();
        pivot = new GameObject("Model").transform;
        pivot.SetParent(transform, false);
        pivot.localPosition = new Vector3(0f, hareket.merkezYuksekligi, 0f);

        GameObject m = Instantiate(modelKalibi, pivot);
        m.name = "Storky";
        m.transform.localPosition = new Vector3(0f, -hareket.merkezYuksekligi, 0f);
        m.transform.localRotation = Quaternion.identity;
        anim = m.GetComponent<Animator>();
        anim.applyRootMotion = false;
        katmanVurus = anim.GetLayerIndex("Vurus");
        katmanTasima = anim.GetLayerIndex("Tasima");
        katmanGoz = anim.GetLayerIndex("Goz");

        rSapka = Bul(m.transform, "Sapka")?.GetComponent<Renderer>();
        rAltinTuy = Bul(m.transform, "AltinTuy")?.GetComponent<Renderer>();
        rKundak = Bul(m.transform, "Kundak")?.GetComponent<Renderer>();
        foreach (var r in m.GetComponentsInChildren<SkinnedMeshRenderer>()) r.updateWhenOffscreen = true;

        // Kanat ucu izleri: dinlenme pozunda (kanatlar açık) uç tüylerin ucuna
        izSag = Iz(Bul(m.transform, "UcTuylerDis_R"), Bul(m.transform, "El_R"));
        izSol = Iz(Bul(m.transform, "UcTuylerDis_L"), Bul(m.transform, "El_L"));

        // Su ölçümü: gövde, baş ve bacaklara bağlı görünmez kutular (kanatlar hariç)
        hareket.suKaplamasi = new Renderer[]
        {
            OlcuKutusu(Bul(m.transform, "Kalca"), new Vector3(0f, 0.56f, 0f), new Vector3(0.26f, 0.26f, 0.38f)),
            OlcuKutusu(Bul(m.transform, "Bas"), new Vector3(0f, 0.98f, 0.07f), new Vector3(0.17f, 0.2f, 0.19f)),
            OlcuKutusu(Bul(m.transform, "Tarsus_R"), new Vector3(0.064f, 0.11f, 0f), new Vector3(0.03f, 0.2f, 0.05f)),
            OlcuKutusu(Bul(m.transform, "Tarsus_L"), new Vector3(-0.064f, 0.11f, 0f), new Vector3(0.03f, 0.2f, 0.05f)),
        };

        yigilma = new LeylekYigilma(m.transform, pivot, anim, hareket.merkezYuksekligi);

        oncekiDurum = hareket.AnlikDurum;
        sonrakiKirpma = Time.time + Random.Range(kirpmaAraligi.x, kirpmaAraligi.y);
    }

    void Update()
    {
        Esyalar();
        if (yigilma.Acik) return;   // fizik devraldı; Animator kapalı
        AnimasyonSec();
        UstKatmanlar();
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        float k = 1f - Mathf.Exp(-yumusaklik * dt);
        var durum = hareket.AnlikDurum;
        bool ucuyor = durum == LeylekHareket.Durum.Ucus || durum == LeylekHareket.Durum.Kalkis;
        bool batiyor = durum == LeylekHareket.Durum.Kapaklanma && hareket.SudaBatiyor;

        // Gövde açıları
        float hedefPitch = 0f, hedefRoll = 0f;
        if (ucuyor)
        {
            hedefPitch = hareket.Pitch + (hareket.Frenliyor ? frenDiklesmesi : 0f);
            hedefRoll = hareket.Yatis + hareket.CubukDonus * donusEgilmesi;
        }
        else if (hareket.KeskinDonus)
        {
            hedefPitch = keskinEgilme;
        }
        else if (batiyor)
        {
            hedefPitch = batmaDiklesmesi;
            hedefRoll = 12f * Mathf.Sin(Time.time * 14f);
        }
        gorselPitch = Mathf.Lerp(gorselPitch, hedefPitch, k);
        gorselRoll = Mathf.Lerp(gorselRoll, hedefRoll, k);

        // Işınlanma anı: yığılmış poz ekran açılırken görünmesin diye her şey anında sıfırlanır
        if (hareket.Isinlandi)
        {
            if (!isinlanmaGoruldu) GorunusuSifirla();
            isinlanmaGoruldu = true;
        }
        else
        {
            isinlanmaGoruldu = false;
            if (durum == LeylekHareket.Durum.Kapaklanma && !batiyor)
            {
                // en az bir tam takla; ondan sonra yere değince fizik devralır (dönüş sürer, leylek yığılır)
                if (!yigilma.Acik)
                {
                    takla += taklaHizi * dt;
                    if (hareket.KapaklanmaYerde && takla >= 360f) FizigeBirak();
                }
            }
            else takla = Mathf.Lerp(takla, 0f, k);
        }

        float oturmaT = Time.time - hareket.DuzeOturmaZamani;
        float oturma = oturmaT < oturmaSuresi ? oturmaGenligi * Mathf.Sin(oturmaT / oturmaSuresi * Mathf.PI * 3f) * (1f - oturmaT / oturmaSuresi) : 0f;
        // ağaç tacına çarpınca kısa sendeleme: yana ve öne sönen sallantı
        float tacT = (Time.time - hareket.SonTacGirisi) / sendelemeSuresi;
        float sendeleme = ucuyor && tacT < 1f ? sendelemeGenligi * Mathf.Sin(tacT * Mathf.PI * 6f) * (1f - tacT) : 0f;
        pivot.localRotation = Quaternion.Euler(-gorselPitch + takla + sendeleme * 0.5f, 0f, -gorselRoll + oturma + sendeleme);

        // basamakta gövde yeni yüksekliğe yumuşak oturur
        if (!yigilma.Acik) pivot.localPosition = new Vector3(0f, hareket.merkezYuksekligi + hareket.GorselOfset, 0f);

        bool izAcik = ucuyor && hareket.Hiz > izHizi;
        if (izSag) izSag.emitting = izAcik;
        if (izSol) izSol.emitting = izAcik;
    }

    // Gövde animasyonu: sürekli durum + durum değişiminde tek seferlik geçiş klibi
    void AnimasyonSec()
    {
        var durum = hareket.AnlikDurum;
        if (durum != oncekiDurum)
        {
            tekSeferlik = GecisKlibi(oncekiDurum, durum);
            tekSeferlikBitis = tekSeferlik != null ? Time.time + KlipSuresi(tekSeferlik) : 0f;
            oncekiDurum = durum;
        }
        if (tekSeferlik != null && Time.time >= tekSeferlikBitis) tekSeferlik = null;

        string hedef = tekSeferlik ?? SurekliDurum(durum);
        if (hedef != anlikDurum)
        {
            anim.CrossFadeInFixedTime(hedef, gecisSuresi, 0, 0f);
            anlikDurum = hedef;
        }

        // Parametreler
        float hiz = hareket.Hiz;
        anim.SetFloat(pYerHiz, hiz);
        anim.SetFloat(pAdimHizi, AdimHizi(hiz));
        anim.SetFloat(pBurun, Mathf.Clamp(hareket.Pitch / burunPozAcisi, -1f, 1f), 0.1f, Time.deltaTime);
        anim.SetFloat(pHizli, Mathf.InverseLerp(hizliPozAraligi.x, hizliPozAraligi.y, hiz), 0.15f, Time.deltaTime);
        anim.SetFloat(pFrenHiz, hiz);
    }

    // Karışımdaki ayak hızı gerçek hıza eşit olsun: Bekleme–Yürüme arasında ayak hızı ağırlıkla orantılı,
    // Yürüme–Koşma arasında iki doğal hızın karışımı.
    float AdimHizi(float hiz)
    {
        if (hiz < 0.2f) return 1f;
        float ayak = hiz < yerEsikleri.x
            ? hiz / yerEsikleri.x * yurumeDogalHiz
            : Mathf.Lerp(yurumeDogalHiz, kosmaDogalHiz, Mathf.InverseLerp(yerEsikleri.x, yerEsikleri.y, hiz));
        return hiz / Mathf.Max(0.01f, ayak);
    }

    void FizigeBirak()
    {
        Vector3 donme = pivot.right * (taklaHizi * Mathf.Deg2Rad * yigilmaDonmeOrani);
        yigilma.Ac(hareket.KapaklanmaHizi, donme, pivot.position);
    }

    void GorunusuSifirla()
    {
        yigilma.Kapat();
        takla = 0f;
        gorselPitch = gorselRoll = 0f;
        pivot.localPosition = new Vector3(0f, hareket.merkezYuksekligi, 0f);
        tekSeferlik = null;
        anlikDurum = "Yer";
        anim.Play("Yer", 0, 0f);
        anim.Update(0f);
    }

    string GecisKlibi(LeylekHareket.Durum eski, LeylekHareket.Durum yeni)
    {
        switch (yeni)
        {
            case LeylekHareket.Durum.Yerde:
                // Hareket ederek yere değerse iniş klibi atlanır, adımlama hemen başlar (yoksa leylek kayar; Safa, Oturum 17)
                if (hareket.Hiz > inisAtlamaHizi) return null;
                if (eski == LeylekHareket.Durum.Ucus || eski == LeylekHareket.Durum.Kalkis) return "Konma";
                if (eski == LeylekHareket.Durum.Havada) return "YereInis";
                return null;
            case LeylekHareket.Durum.Havada:
                return eski == LeylekHareket.Durum.Yerde ? "Zipla" : null;
            case LeylekHareket.Durum.Ucus:
                return eski == LeylekHareket.Durum.Havada ? "KanatAcma" : null;
            default:
                return null;
        }
    }

    string SurekliDurum(LeylekHareket.Durum durum)
    {
        switch (durum)
        {
            case LeylekHareket.Durum.Yerde: return "Yer";
            case LeylekHareket.Durum.Havada: return "HavadaDusme";
            case LeylekHareket.Durum.Kalkis: return "Kalkis";
            case LeylekHareket.Durum.Kapaklanma:
                if (hareket.Isinlandi) return "Yer";
                if (hareket.SudaBatiyor) return "Batma";
                return "Kapaklanma";
            default:
                if (hareket.Frenliyor) return "Fren";
                if (hareket.Itiyor) return "Itme";
                return "Ucus";
        }
    }

    float KlipSuresi(string ad)
    {
        if (anim.runtimeAnimatorController == null) return 0.3f;
        foreach (var c in anim.runtimeAnimatorController.animationClips)
            if (c.name == ad) return c.length;
        return 0.3f;
    }

    // Kanat vuruşu, kundak taşıma ve göz kırpma katmanları
    void UstKatmanlar()
    {
        float dt = Time.deltaTime;

        // Kanat vuruşu: her yeni vuruşta baştan oynar; kalkışın kendi vuruşları var
        float vurus = hareket.KanatVurusIlerleme;
        bool vuruyor = vurus >= 0f && hareket.AnlikDurum == LeylekHareket.Durum.Ucus;
        if (vuruyor && (oncekiVurus < 0f || vurus < oncekiVurus)) anim.Play("KanatVurus", katmanVurus, 0f);
        oncekiVurus = vurus;
        vurusAgirlik = Mathf.MoveTowards(vurusAgirlik, vuruyor ? 1f : 0f, dt / (vuruyor ? 0.05f : 0.12f));
        anim.SetLayerWeight(katmanVurus, vurusAgirlik);

        // Kundak taşıma: boyun-baş-gaga katmanı
        tasimaAgirlik = Mathf.MoveTowards(tasimaAgirlik, kundak ? 1f : 0f, dt / 0.25f);
        if (tasimaAgirlik > 0f && !anim.GetCurrentAnimatorStateInfo(katmanTasima).IsName("Tasima")) anim.Play("Tasima", katmanTasima, 0f);
        anim.SetLayerWeight(katmanTasima, tasimaAgirlik);

        // Göz kırpma: rastgele aralıkla
        if (Time.time >= sonrakiKirpma)
        {
            anim.Play("GozKirpma", katmanGoz, 0f);
            kirpmaBitis = Time.time + KlipSuresi("GozKirpma");
            sonrakiKirpma = Time.time + Random.Range(kirpmaAraligi.x, kirpmaAraligi.y);
        }
        gozAgirlik = Time.time < kirpmaBitis ? 1f : 0f;
        anim.SetLayerWeight(katmanGoz, gozAgirlik);
    }

    void Esyalar()
    {
        if (rSapka) rSapka.enabled = sapka;
        if (rAltinTuy) rAltinTuy.enabled = altinTuy && sapka;
        if (rKundak) rKundak.enabled = kundak;
    }

    // Yardımcılar
    static Transform Bul(Transform kok, string ad)
    {
        if (kok.name == ad) return kok;
        foreach (Transform c in kok)
        {
            var t = Bul(c, ad);
            if (t) return t;
        }
        return null;
    }

    Renderer OlcuKutusu(Transform kemik, Vector3 merkezModelde, Vector3 olcu)
    {
        if (!kemik) return null;
        var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = "SuOlcusu";
        DestroyImmediate(g.GetComponent<Collider>());
        g.transform.SetParent(kemik, true);
        g.transform.position = pivot.TransformPoint(merkezModelde - new Vector3(0f, hareket.merkezYuksekligi, 0f));
        g.transform.rotation = pivot.rotation;
        g.transform.localScale = olcu;
        var r = g.GetComponent<MeshRenderer>();
        r.forceRenderingOff = true;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return r;
    }

    TrailRenderer Iz(Transform ucKemik, Transform el)
    {
        if (!ucKemik || !el) return null;
        var t = new GameObject("Iz").transform;
        t.SetParent(ucKemik, false);
        t.position = ucKemik.position + (ucKemik.position - el.position).normalized * 0.25f;
        var iz = t.gameObject.AddComponent<TrailRenderer>();
        iz.time = izSuresi;
        iz.widthMultiplier = izGenisligi;
        iz.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
        iz.minVertexDistance = 0.2f;
        iz.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        iz.receiveShadows = false;
        var renk = new Gradient();
        renk.SetKeys(
            new[] { new GradientColorKey(izRengi, 0f), new GradientColorKey(izRengi, 1f) },
            new[] { new GradientAlphaKey(izRengi.a, 0f), new GradientAlphaKey(0f, 1f) });
        iz.colorGradient = renk;
        Shader s = Shader.Find("Sprites/Default");
        if (s != null) iz.sharedMaterial = new Material(s);
        iz.emitting = false;
        return iz;
    }
}

using UnityEngine;

// Kahraman leylek modeli (Storky.prefab): animasyonları LeylekHareket durumuna göre seçer, gövdeyi döndürür,
// şapka / altın tüy / kundak görünürlüğünü ve göz kırpmayı yönetir. Uçuş izleri ve su efektleri LeylekEfektleri'ndedir.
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
    [Tooltip("Timmy'nin kundağı (Görev 4): aynı kundağın iki katı.")]
    public bool buyukKundak;
    [Tooltip("0: kurye şapkası. 1-4: sonların patron şapkası (Görev 10).")]
    public int patronSapkasi;
    [Tooltip("Patron şapkası ve sonların şapka süsleri (1-4). Kaynak/Gorev/GorevKur.cs bağlar.")]
    public GameObject patronKalibi;
    public GameObject[] patronSusleri = { };

    // Gövde açıları
    [Header("Görünüş")]
    [Tooltip("Çubukla dönerken görsel eğilme (derece).")]
    public float donusEgilmesi = 20f;
    [Tooltip("Frende gövdenin dikleşmesi (derece).")]
    public float frenDiklesmesi = 50f;
    [Tooltip("Frende A ile çırparken gövdenin dikleşmesi (derece) ve kanat vuruşunun büyüklüğü (0-1).")]
    public float frenCirpmaDiklesmesi = 28f;
    [Range(0f, 1f)] public float frenVurusAgirligi = 0.6f;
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

    // Hareketler (görevler ve etkileşimler çağırır)
    [Header("Hareketler")]
    [Tooltip("Tek ayak üstünde donup kalır; kapatılınca bekleme duruşuna döner (M3).")]
    public bool donakaldi;
    const string klipKonusma = "Konusma", klipUzanma = "Uzanma", klipKundakAlma = "KundakAlma";
    const float kundakTutmaAni = 22f / 30f;      // LeylekAnimasyon.py KUNDAK_TUTMA
    const float yarimKalmaHizi = 1f;             // yürümeye başlarsa hareket yarıda kesilir (yoksa kayar)

    // Parçalar
    LeylekHareket hareket;
    Transform pivot;
    Animator anim;
    Renderer rSapka, rAltinTuy, rKundak;
    public const float buyukKundakOlcegi = 2f;
    GameObject patron;
    Transform kundakKemigi;
    readonly GameObject[] susler = new GameObject[4];
    int katmanVurus, katmanTasima, katmanGoz;

    // Durum
    float gorselPitch, gorselRoll, takla;
    LeylekYigilma yigilma;
    bool isinlanmaGoruldu;
    LeylekHareket.Durum oncekiDurum;
    string anlikDurum = "";
    string tekSeferlik;
    float tekSeferlikBitis, tekSeferlikBaslangic;
    System.Action kundakTutulunca;
    bool kundakBekliyor;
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
        // Ek eşyalar modelin ayağına göre yapılır (kök uzayı), dinlenme pozunda kemiğe bağlanır
        Transform bas = Bul(m.transform, "Bas");
        KundakKemigiKur(m.transform);
        patron = EkEsya(patronKalibi, m.transform, bas, sapkaYeri, sapkaEgimi);
        for (int i = 0; i < susler.Length && i < patronSusleri.Length; i++) susler[i] = EkEsya(patronSusleri[i], m.transform, bas, sapkaYeri, sapkaEgimi);

        igneKoku = new GameObject("IgneYeri").transform;
        igneKoku.SetParent(m.transform, false);
        igneKoku.localPosition = igneYeri;
        igneKoku.localRotation = Quaternion.Euler(igneEgimi);
        igneKoku.SetParent(bas, true);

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
            hedefPitch = hareket.Pitch + (!hareket.Frenliyor ? 0f : hareket.KanatVurusIlerleme >= 0f ? frenCirpmaDiklesmesi : frenDiklesmesi);
            hedefRoll = hareket.Yatis + hareket.CubukDonus * donusEgilmesi + hareket.KenarDonusu * hareket.kenarYatisi;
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
            // Yığılmışken görev ya da harita başka yere koydu: gövde yerinde kalmasın
            if (yigilma.Acik && durum != LeylekHareket.Durum.Kapaklanma) GorunusuSifirla();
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
    }

    [Header("Ek eşyaların yeri (modelin ayağına göre)")]
    public Vector3 sapkaYeri = new Vector3(0f, 1.05f, 0.05f);
    public Vector3 sapkaEgimi;
    [Tooltip("Altın emzik iğnesi (40 emzik ödülü): şapka bandının sol önünde durur.")]
    public Vector3 igneYeri = new Vector3(-0.105f, 1.085f, 0.115f), igneEgimi = new Vector3(0f, -45f, 0f);
    public float igneBoyu = 0.085f;

    // Emzik nesnesini iğneye çevirip şapkaya takar; görev sistemi verir
    GameObject igne;
    Transform igneKoku;
    [System.NonSerialized] public bool igneAcik;
    public bool IgneVar => igne != null;
    public void IgneTak(GameObject emzik)
    {
        igne = emzik;
        foreach (Collider c in igne.GetComponentsInChildren<Collider>()) Destroy(c);
        var altin = new Material(rSapka.sharedMaterial) { mainTexture = null, color = new Color(1f, 0.72f, 0.10f) };
        Bounds b = default;
        foreach (Renderer r in igne.GetComponentsInChildren<Renderer>())
        {
            var m = new Material[r.sharedMaterials.Length];
            for (int i = 0; i < m.Length; i++) m[i] = altin;
            r.sharedMaterials = m;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (b.size == Vector3.zero) b = r.bounds; else b.Encapsulate(r.bounds);
        }
        igne.transform.localScale *= igneBoyu / Mathf.Max(0.01f, Mathf.Max(b.size.x, b.size.y, b.size.z));
        igne.transform.SetParent(igneKoku, true);
        igne.transform.localPosition = Vector3.zero;
        igne.transform.localRotation = Quaternion.identity;
    }

    // Kundağın kendi kemiği yoktur, gagaya bağlıdır; gaga büyümesin diye tutma noktasında ayrı bir kemik takılır, yalnızca o büyür
    void KundakKemigiKur(Transform model)
    {
        Transform gaga = Bul(model, "GagaUst"), soket = Bul(model, "Soket_Gaga");
        if (!(rKundak is SkinnedMeshRenderer s) || gaga == null || soket == null) return;
        kundakKemigi = new GameObject("KundakOlcegi").transform;
        kundakKemigi.SetParent(gaga, false);
        kundakKemigi.position = soket.position;
        Transform kemik = new GameObject("KundakKemigi").transform;
        kemik.SetParent(gaga, false);
        kemik.SetParent(kundakKemigi, true);
        Transform[] kemikler = s.bones;
        for (int i = 0; i < kemikler.Length; i++) if (kemikler[i] == gaga) kemikler[i] = kemik;
        s.bones = kemikler;
    }

    static GameObject EkEsya(GameObject kalip, Transform model, Transform kemik, Vector3 yer, Vector3 egim)
    {
        if (kalip == null || kemik == null) return null;
        GameObject g = Instantiate(kalip, model);
        g.transform.localPosition = yer;
        g.transform.localRotation = Quaternion.Euler(egim);
        foreach (Collider c in g.GetComponentsInChildren<Collider>()) Destroy(c);
        g.transform.SetParent(kemik, true);
        g.SetActive(false);
        return g;
    }

    // Gagasını öne uzatır (kapı, pano, eşya)
    public void Uzan() => YerHareketi(klipUzanma);
    public void Konus() => YerHareketi(klipKonusma);

    // Önündeki kundağı gagasıyla alır. tutunca: gaga düğümü tuttuğu an; yerdeki kundağı o an gizlemek çağırana düşer.
    // Kundak, leyleğin 0,55 m önünde yerde durmalıdır.
    public void KundakAl(System.Action tutunca = null)
    {
        kundakTutulunca = tutunca;
        kundakBekliyor = true;
        if (!YerHareketi(klipKundakAlma)) KundagiTut();
    }

    bool YerHareketi(string klip)
    {
        if (hareket.AnlikDurum != LeylekHareket.Durum.Yerde || hareket.Hiz > yarimKalmaHizi || yigilma.Acik) return false;
        tekSeferlik = klip;
        tekSeferlikBaslangic = Time.time;
        tekSeferlikBitis = Time.time + KlipSuresi(klip);
        anlikDurum = "";
        return true;
    }

    void KundagiTut()
    {
        kundakBekliyor = false;
        kundak = true;
        SesCalar.Cal(SesAdi.KundakAl);
        System.Action is_ = kundakTutulunca;
        kundakTutulunca = null;
        is_?.Invoke();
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
        if ((tekSeferlik == klipUzanma || tekSeferlik == klipKundakAlma) && hareket.Hiz > yarimKalmaHizi) tekSeferlik = null;
        if (tekSeferlik != null && Time.time >= tekSeferlikBitis) tekSeferlik = null;
        if (kundakBekliyor && (tekSeferlik != klipKundakAlma || Time.time - tekSeferlikBaslangic >= kundakTutmaAni)) KundagiTut();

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
            case LeylekHareket.Durum.Yerde: return donakaldi && hareket.Hiz < yarimKalmaHizi ? "Donakalma" : "Yer";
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

        // Kanat vuruşu: ilk vuruş baştan oynar; A basılı tutulurken sonraki vuruşa düz duruşa uğramadan karışarak geçilir. Kalkışın kendi vuruşları var
        float vurus = hareket.KanatVurusIlerleme;
        bool vuruyor = vurus >= 0f && hareket.AnlikDurum == LeylekHareket.Durum.Ucus;
        bool frende = vuruyor && hareket.Frenliyor;
        // Frende vuruş daha sıktır: klip hareketin zamanını kare kare izler
        if (frende) anim.Play("KanatVurus", katmanVurus, vurus);
        else if (vuruyor && oncekiVurus < 0f) anim.Play("KanatVurus", katmanVurus, 0f);
        else if (vuruyor && vurus < oncekiVurus) anim.CrossFadeInFixedTime("KanatVurus", 0.1f, katmanVurus, vurus * hareket.kanatVurusSuresi);
        oncekiVurus = vurus;
        vurusAgirlik = Mathf.MoveTowards(vurusAgirlik, frende ? frenVurusAgirligi : vuruyor ? 1f : 0f, dt / (vuruyor ? 0.05f : 0.12f));
        anim.SetLayerWeight(katmanVurus, vurusAgirlik);

        // Kundak taşıma: boyun-baş-gaga katmanı; kundağı alırken boynu klip sürer
        tasimaAgirlik = Mathf.MoveTowards(tasimaAgirlik, kundak && tekSeferlik != klipKundakAlma ? 1f : 0f, dt / 0.25f);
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
        bool patronda = sapka && patronSapkasi > 0 && patron != null;
        if (rSapka) rSapka.enabled = sapka && !patronda;
        if (rAltinTuy) rAltinTuy.enabled = altinTuy && sapka && !patronda;
        if (rKundak) rKundak.enabled = kundak;
        if (kundakKemigi != null) kundakKemigi.localScale = Vector3.one * (buyukKundak ? buyukKundakOlcegi : 1f);
        Ac(patron, patronda);
        for (int i = 0; i < susler.Length; i++) Ac(susler[i], patronda && patronSapkasi == i + 1);
        Ac(igne, igneAcik && sapka);
    }

    static void Ac(GameObject g, bool acik)
    {
        if (g != null && g.activeSelf != acik) g.SetActive(acik);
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
}

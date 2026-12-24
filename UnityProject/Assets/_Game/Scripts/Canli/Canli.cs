using UnityEngine;

// Dünyadaki canlıların ortak yanı: uzaklığa göre tam hareketli, donuk ya da gizli olur (düzeyi CanliYonetici verir)
// ve yakından geçen Storky'ye ya da sohbet eşine başını çevirir.
// İnsan ve küçük kuş: Koylu · leylek: LeylekNpc · rotada yürütme: Yuruyen · gökyüzü: GokTuru.
[RequireComponent(typeof(Animator))]
public abstract class Canli : MonoBehaviour
{
    public enum Duzey { Tam, Donuk, Gizli }

    // Ayarlar
    [Header("Uzaklık")]
    [Tooltip("Bundan uzakta çizilmez (m).")]
    public float gorunmeMesafesi = 150f;

    [Header("Bakış")]
    [Tooltip("Storky bu kadar yaklaşınca başını ona çevirir (m). 0 ise bakmaz.")]
    public float bakmaMesafesi = 5f;
    [Tooltip("Karşılıklı konuştuğu kişi; sırayla konuşurlar, susan ötekine bakar.")]
    public Canli sohbetEsi;

    // Sabitler
    const float enCokYan = 62f, enCokDikey = 32f, gorusSiniri = 110f, bakisHizi = 3.5f, golgeMesafesi = 45f;
    protected const float inceMesafesi = 40f;      // bundan uzakta baş çevirme, göz ve ağız hesaplanmaz (seçilmez)
    const float sohbetSirasi = 4.5f;

    // Parçalar
    protected Animator anim;
    protected Transform bas, boyun;
    Renderer[] ciziciler;
    ElAyak uzuvlar;

    // Durum
    float bakisYan, bakisDikey;
    bool golge = true;
    bool kararBekliyor;               // yönetici daha uzaklığına bakmadı: çizilmez
    protected bool uykuda;            // görünmüyor: bileşen kapalı, her karede çağrılmaz
    protected float faz;              // 0-1; aynı işi yapanlar birlikte oynamasın diye yerine göre kayar
    internal float oncelik;           // kameraya uzaklık (yönetici ölçer)
    internal Duzey verilecek;

    public Duzey Seviye { get; private set; }
    public bool YerDegistirir { get; private set; }       // yürüyen ya da uçan
    public Vector3 BasYeri => bas != null ? bas.position : transform.position + Vector3.up;

    // Tek seferlik hareket sırasında baş serbest kalır
    protected virtual bool Bakabilir => true;

    // Storky (sahnede tek; bir kez bulunur)
    static LeylekHareket storky;
    static float storkyAramaZamani;
    public static Transform Storky
    {
        get
        {
            if (storky == null && Time.unscaledTime >= storkyAramaZamani)
            {
                storkyAramaZamani = Time.unscaledTime + 1f;
                storky = FindAnyObjectByType<LeylekHareket>();
            }
            return storky != null ? storky.transform : null;
        }
    }

    // Yaşam döngüsü
    protected virtual void Awake()
    {
        anim = GetComponent<Animator>();
        anim.applyRootMotion = false;
        anim.keepAnimatorStateOnDisable = true;
        YerDegistirir = GetComponent<Yuruyen>() != null || GetComponent<GokTuru>() != null;
        ciziciler = GetComponentsInChildren<Renderer>(true);
        uzuvlar = GetComponent<ElAyak>();
        faz = Mathf.Repeat(transform.position.x * 0.37f + transform.position.z * 0.61f, 1f);
        foreach (var t in GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "Bas") bas = t;
            else if (t.name == "Boyun" || t.name == "Boyun1") boyun = t;
        }
    }

    protected virtual void OnEnable()
    {
        if (uykuda) return;
        CanliYonetici.Ekle(this);
        Seviye = Duzey.Tam;
        kararBekliyor = true;      // yönetici uzaklığına bakana kadar çizilmez: 835 kişi ilk karede ekran kartına birden yüklenmesin
        SeviyeUygula();
    }

    // Uyuyan listede kalır; yönetici yaklaşınca uyandırır
    protected virtual void OnDisable() { if (!uykuda) CanliYonetici.Cikar(this); }
    protected virtual void OnDestroy() => CanliYonetici.Cikar(this);

    // Animator bu karede kemikleri yazdı mı: ekranda olmayanı ve durmuş oyunu yazmaz, o zaman dönüşler üst üste binerdi
    protected bool PozTaze
    {
        get
        {
            if (Seviye != Duzey.Tam || Time.deltaTime <= 0f) return false;
            foreach (var r in ciziciler) if (r.isVisible) return true;
            return false;
        }
    }

    // Animator kemikleri yazdıktan sonra
    protected virtual void LateUpdate()
    {
        bool yakin = oncelik < inceMesafesi;
        if (!yakin && (uzuvlar == null || uzuvlar.esya == null)) return;      // uzakta yalnız elindeki eşya yerine oturur
        if (!PozTaze) return;
        if (yakin) Bak();
        if (uzuvlar != null) uzuvlar.Uygula();
    }

#if UNITY_EDITOR
    // Editörde (Play dışında) sahne yüklenince; CanliAcilisi kalabalığı parça parça açar
    public static event System.Action<Canli> EditordeYuklendi;
    void OnValidate() { if (!Application.isPlaying) EditordeYuklendi?.Invoke(this); }
#endif

    // Uzaklık düzeyi; bir şey değiştiyse true
    public bool SeviyeVer(Duzey yeni, float mesafe)
    {
        bool g = mesafe < golgeMesafesi;
        if (yeni == Seviye && g == golge && !kararBekliyor) return false;
        kararBekliyor = false;
        Seviye = yeni;
        golge = g;
        SeviyeUygula();
        if (Seviye == Duzey.Gizli) { uykuda = true; enabled = false; }
        else if (uykuda) { enabled = true; uykuda = false; }
        return true;
    }

    void SeviyeUygula()
    {
        // Durmadan önce o anki poz bir kez yazılır; hiç görünmemiş olan da T pozunda kalmaz
        if (Seviye != Duzey.Tam && anim.enabled)
        {
            AnimatorCullingMode once = anim.cullingMode;
            anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            anim.Update(0f);
            anim.cullingMode = once;
            if (uzuvlar != null) uzuvlar.Uygula();
        }
        bool acildi = Seviye == Duzey.Tam && !anim.enabled;
        anim.enabled = Seviye == Duzey.Tam;
        // Kapalıyken verilen geçişler Animator'a işlemez: açılınca o anki hareket yeniden verilir (yoksa adım atmadan kayar)
        if (acildi) HareketiTazele();
        foreach (var r in ciziciler)
        {
            r.enabled = Seviye != Duzey.Gizli && !kararBekliyor;
            r.shadowCastingMode = golge ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    // Baş: hedefe doğru yumuşak döner; hedef arkadaysa ya da yoksa öne döner
    void Bak()
    {
        if (bas == null) return;
        float yan = 0f, dikey = 0f;
        if (Bakabilir && HedefBul(out Vector3 hedef))
        {
            Vector3 yon = transform.InverseTransformDirection(hedef - bas.position);
            float a = Mathf.Atan2(yon.x, yon.z) * Mathf.Rad2Deg;
            if (Mathf.Abs(a) < gorusSiniri)
            {
                yan = Mathf.Clamp(a, -enCokYan, enCokYan);
                dikey = Mathf.Clamp(-Mathf.Atan2(yon.y, new Vector2(yon.x, yon.z).magnitude) * Mathf.Rad2Deg, -enCokDikey, enCokDikey);
            }
        }
        float k = 1f - Mathf.Exp(-bakisHizi * Time.deltaTime);
        bakisYan = Mathf.Lerp(bakisYan, yan, k);
        bakisDikey = Mathf.Lerp(bakisDikey, dikey, k);
        if (Mathf.Abs(bakisYan) < 0.3f && Mathf.Abs(bakisDikey) < 0.3f) return;
        if (boyun != null) Cevir(boyun, 0.35f);
        Cevir(bas, boyun != null ? 0.65f : 1f);
    }

    void Cevir(Transform kemik, float oran)
    {
        kemik.rotation = Quaternion.AngleAxis(bakisYan * oran, transform.up) * Quaternion.AngleAxis(bakisDikey * oran, transform.right) * kemik.rotation;
    }

    bool HedefBul(out Vector3 hedef)
    {
        hedef = default;
        if (bakmaMesafesi > 0f && StorkyUzakligi() < bakmaMesafesi)
        {
            hedef = Storky.position + Vector3.up * 0.95f;
            return true;
        }
        if (sohbetEsi == null) return false;
        hedef = sohbetEsi.BasYeri;
        return true;
    }

    // Sohbette sıra bu kişide mi (iki taraf aynı saatten hesaplar)
    protected bool SohbetSirasiBende =>
        Mathf.FloorToInt((Time.time + Mathf.Min(faz, sohbetEsi.faz) * 9f) / sohbetSirasi) % 2 == (faz < sohbetEsi.faz ? 0 : 1);

    protected float StorkyUzakligi()
    {
        Transform s = Storky;
        return s == null ? float.MaxValue : Vector3.Distance(s.position, transform.position);
    }

    // O an oynaması gereken hareketi Animator'a baştan verir
    protected abstract void HareketiTazele();

    // Yuruyen'in çağırdığı ortak hareketler
    public abstract void YuruyusVer(float hiz);      // m/sn; 0 ise durur
    public virtual void EtrafinaBak() { }
}

using UnityEngine;

// Köy insanları: tek bir duruşu sürekli oynatır, rastgele göz kırpar, istenirse iki nokta arasında yürür.
// Oturan oturur, yatan yatar, yürüyen yürür; duruşlar arasında geçiş yoktur (KARARLAR "Dünya").
[RequireComponent(typeof(Animator))]
public class InsanNpc : MonoBehaviour
{
    // Duruşlar (Animator durum adlarıyla aynı)
    public enum Durus { Bekleme, Yurume, Oturma, Yatma }

    // Ayarlar
    [Header("Duruş")]
    public Durus durus = Durus.Bekleme;
    [Tooltip("Gözleri sürekli kapalı tutar (uyuyan insan).")]
    public bool uyuyor;

    [Header("Yürüme")]
    [Tooltip("Başlangıç yönünde gidip döndüğü mesafe (m). 0 ise olduğu yerde kalır.")]
    public float yurumeMesafesi;
    [Tooltip("m/sn. Klip 1 hızında adım boyuna denk gelen hız klipHizi'dir.")]
    public float yurumeHizi = 1.2f;
    public float klipHizi = 1.23f;

    [Header("Göz kırpma")]
    public Vector2 kirpmaAraligi = new Vector2(2f, 6f);

    // Sabitler
    const float kirpmaSuresi = 0.16f;
    const float kapanmaAcisi = 150f;
    const float donusHizi = 200f;

    // Parçalar
    Animator anim;
    readonly Transform[] kapaklar = new Transform[2];
    readonly Quaternion[] acikDonus = new Quaternion[2];
    readonly Vector3[] kapakEkseni = new Vector3[2];

    // Durum
    float sonrakiKirpma;
    Vector3 basNokta, sonNokta;
    bool donuyor;

    // Yaşam döngüsü
    void Awake()
    {
        anim = GetComponent<Animator>();
        anim.applyRootMotion = false;
        KapaklariBul();
        basNokta = transform.position;
        sonNokta = basNokta + transform.forward * yurumeMesafesi;
    }

    void OnEnable()
    {
        // Yan yana duranlar aynı anda oynamasın diye rastgele yerden ve biraz farklı hızda başlar
        anim.speed = durus == Durus.Yurume ? yurumeHizi / klipHizi : Random.Range(0.92f, 1.08f);
        anim.Play(durus.ToString(), 0, Random.value);
        sonrakiKirpma = Time.time + Random.Range(0f, kirpmaAraligi.y);
    }

    void Update()
    {
        if (durus == Durus.Yurume && yurumeMesafesi > 0f) Yuru();
    }

    // Animator kemikleri yazdıktan sonra
    void LateUpdate()
    {
        GozKirp();
    }

    // Yürüme: hattın sonunda döner, geri gelir
    void Yuru()
    {
        Vector3 hedef = donuyor ? basNokta : sonNokta;
        Vector3 fark = hedef - transform.position;
        fark.y = 0f;
        if (fark.magnitude < 0.15f)
        {
            donuyor = !donuyor;
            return;
        }
        Quaternion yon = Quaternion.LookRotation(fark);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, yon, donusHizi * Time.deltaTime);
        // Dönerken yavaşlar, böylece daireye takılmaz
        float hizalama = Mathf.Clamp01(1f - Quaternion.Angle(transform.rotation, yon) / 60f);
        Vector3 yeni = transform.position + transform.forward * (yurumeHizi * hizalama * Time.deltaTime);
        if (Physics.Raycast(yeni + Vector3.up, Vector3.down, out RaycastHit zemin, 3f, ~0, QueryTriggerInteraction.Ignore)) yeni.y = zemin.point.y;
        transform.position = yeni;
    }

    // Göz kapakları
    void KapaklariBul()
    {
        foreach (var t in GetComponentsInChildren<Transform>(true))
        {
            int i = t.name == "GozKapak_L" ? 0 : t.name == "GozKapak_R" ? 1 : -1;
            if (i < 0) continue;
            kapaklar[i] = t;
            acikDonus[i] = t.localRotation;
            kapakEkseni[i] = Quaternion.Inverse(t.rotation) * transform.right;
        }
    }

    void GozKirp()
    {
        float kapali = uyuyor ? 1f : 0f;
        if (!uyuyor && Time.time >= sonrakiKirpma)
        {
            float t = (Time.time - sonrakiKirpma) / kirpmaSuresi;
            if (t >= 1f) sonrakiKirpma = Time.time + Random.Range(kirpmaAraligi.x, kirpmaAraligi.y);
            else kapali = Mathf.Sin(t * Mathf.PI);
        }
        for (int i = 0; i < 2; i++)
            if (kapaklar[i] != null) kapaklar[i].localRotation = acikDonus[i] * Quaternion.AngleAxis(kapanmaAcisi * kapali, kapakEkseni[i]);
    }
}

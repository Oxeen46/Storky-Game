using UnityEngine;
using UnityEngine.InputSystem;

// Oyun kamerası (KARARLAR "Kontroller ve kamera").
// Yerde: serbest yörünge kamerası. Havada: yön ve dönüşe kilitli sert takip, kalkışta ~0,5 sn geçiş, asla ters dönmez.
// Air Roll'da kamera leyleğin yatışının yarısı kadar yatar. Hız arttıkça FOV genişler, kamera biraz geride kalır.
// Geliştirme: F1 serbest kamerayla değiştirir. Esc imleci bırakır, tıklayınca yeniden kilitlenir.
[RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(100)]
public class LeylekKamera : MonoBehaviour
{
    // Hedef
    [Header("Hedef")]
    public LeylekHareket leylek;

    // Yerde
    [Header("Yerde")]
    public float yerMesafe = 4.5f;
    public float yerPivotYuksekligi = 0.9f;
    public float yerEnAzPitch = -30f;
    public float yerEnFazlaPitch = 65f;
    public float yerBaslangicPitch = 15f;

    // Havada
    [Header("Havada")]
    public float havaMesafeYavas = 4f;
    public float havaMesafeHizli = 5.5f;
    public float havaPivotYuksekligi = 0.7f;
    [Tooltip("Kameranın leyleğin burun açısını izleme oranı.")]
    public float havaPitchOrani = 0.5f;
    [Tooltip("Kameranın leyleğe hafif yukarıdan bakması için ek açı.")]
    public float havaEkPitch = 10f;
    [Tooltip("Kamera yatışı / leylek yatışı (varsayılan yarısı).")]
    [Range(0f, 1f)] public float yatisOrani = 0.5f;
    public float enFazlaKameraYatisi = 45f;
    [Tooltip("Takibin sertliği; büyüdükçe daha sıkı izler.")]
    public float takipSertligi = 14f;
    public float gecisSuresi = 0.5f;

    // Frende (Safa, Oturum 15): konma yeri görünsün diye kamera geri çekilir ve daha yukarıdan bakar
    [Header("Frende")]
    public float frenEkMesafe = 2f;
    [Tooltip("Frende kameranın ek aşağı bakışı (derece).")]
    public float frenEkPitch = 20f;
    [Tooltip("Fren kamerasına geçiş ve dönüş süresi (sn).")]
    public float frenKameraSuresi = 1f;

    // Etrafa bakma (havada)
    [Header("Havada etrafa bakma")]
    public float bakisEnFazlaYaw = 120f;
    public float bakisEnFazlaPitch = 50f;
    [Tooltip("Giriş bırakılınca bakışın öne dönüşünün yaklaşık süresi (sn); yavaş başlar, yavaş biter.")]
    public float bakisDonusSuresi = 1.2f;
    [Tooltip("Giriş bırakıldıktan sonra kamera bu kadar süre bırakıldığı yerde kalır (sn).")]
    public float bakisBeklemesi = 2f;

    // Hız hissi
    [Header("Hız hissi")]
    public float fovYavas = 60f;
    public float fovHizli = 75f;
    public float hizYavas = 9f;
    public float hizHizli = 30f;

    // Çarpışma
    [Header("Çarpışma")]
    public float carpismaYaricapi = 0.25f;
    public LayerMask carpismaKatmanlari = ~(1 << 2);
    [Tooltip("Kamera deniz yüzeyinin bu kadar altına inmez (m).")]
    public float denizUstuEnAz = 0.4f;

    // Bileşenler
    Camera kamera;
    LeylekGiris giris;
    SerbestKamera serbest;

    // Durum
    float yorungeYaw, yorungePitch;
    float bakisYaw, bakisPitch, sonBakisZamani;
    float bakisYawHizi, bakisPitchHizi;
    float havaAgirlik, frenAgirlik;
    Quaternion havaRot;
    bool serbestMod;

    // Yaşam döngüsü
    void Awake()
    {
        kamera = GetComponent<Camera>();
        serbest = GetComponent<SerbestKamera>();
        if (leylek == null) leylek = FindAnyObjectByType<LeylekHareket>();
        if (leylek != null) giris = leylek.GetComponent<LeylekGiris>();
    }

    void Start()
    {
        if (serbest != null) serbest.enabled = false;
        if (leylek != null)
        {
            yorungeYaw = leylek.transform.eulerAngles.y;
            yorungePitch = yerBaslangicPitch;
            havaRot = Quaternion.Euler(yorungePitch, yorungeYaw, 0f);
        }
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.f1Key.wasPressedThisFrame) SerbestModDegistir();
        if (kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        var fare = Mouse.current;
        if (fare != null && fare.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void SerbestModDegistir()
    {
        serbestMod = !serbestMod;
        if (serbest != null) serbest.enabled = serbestMod;
        if (giris != null) giris.etkin = !serbestMod;
    }

    // Kamera hesabı
    void LateUpdate()
    {
        if (serbestMod || leylek == null) return;
        float dt = Time.deltaTime;

        var durum = leylek.AnlikDurum;
        bool havada = durum == LeylekHareket.Durum.Ucus || durum == LeylekHareket.Durum.Kalkis
                      || (durum == LeylekHareket.Durum.Kapaklanma && havaAgirlik > 0.5f);
        havaAgirlik = Mathf.MoveTowards(havaAgirlik, havada ? 1f : 0f, dt / Mathf.Max(0.01f, gecisSuresi));

        Vector2 delta = giris != null ? giris.KameraDelta : Vector2.zero;
        bool girisVar = giris != null && giris.KameraGirisiVar;

        // Havada pozu
        if (havada)
        {
            bakisYaw = Mathf.Clamp(bakisYaw + delta.x, -bakisEnFazlaYaw, bakisEnFazlaYaw);
            bakisPitch = Mathf.Clamp(bakisPitch - delta.y, -bakisEnFazlaPitch, bakisEnFazlaPitch);
            if (girisVar) { sonBakisZamani = Time.time; bakisYawHizi = bakisPitchHizi = 0f; }
        }
        // Bırakılan yerde bekler, sonra yumuşakça öne döner
        if (!havada || Time.time - sonBakisZamani > bakisBeklemesi)
        {
            float sure = Mathf.Max(0.05f, bakisDonusSuresi) * 0.5f;
            bakisYaw = Mathf.SmoothDamp(bakisYaw, 0f, ref bakisYawHizi, sure, Mathf.Infinity, dt);
            bakisPitch = Mathf.SmoothDamp(bakisPitch, 0f, ref bakisPitchHizi, sure, Mathf.Infinity, dt);
        }

        float hizOran = Mathf.InverseLerp(hizYavas, hizHizli, leylek.Hiz);
        frenAgirlik = Mathf.MoveTowards(frenAgirlik, havada && leylek.Frenliyor ? 1f : 0f, dt / Mathf.Max(0.01f, frenKameraSuresi));
        float frenW = Mathf.SmoothStep(0f, 1f, frenAgirlik);
        float hPitch = Mathf.Clamp(-leylek.Pitch * havaPitchOrani + havaEkPitch + frenEkPitch * frenW + bakisPitch, -80f, 80f);
        float hYaw = leylek.Yaw + bakisYaw;
        float hRoll = Mathf.Clamp(-leylek.Yatis * yatisOrani, -enFazlaKameraYatisi, enFazlaKameraYatisi);
        Quaternion hedefHava = Quaternion.Euler(hPitch, hYaw, hRoll);
        havaRot = Quaternion.Slerp(havaRot, hedefHava, 1f - Mathf.Exp(-takipSertligi * dt));

        // Yerde pozu
        if (!havada)
        {
            yorungeYaw += delta.x;
            yorungePitch = Mathf.Clamp(yorungePitch - delta.y, yerEnAzPitch, yerEnFazlaPitch);
        }
        else if (havaAgirlik >= 1f)
        {
            // tam havadayken yörünge kamerayı izler; inişte kesintisiz geçilir.
            // Kalkış geçişi sürerken yörünge açısı donmuş kalır, yoksa geçiş tek karede atlar (kamera kesmesi).
            Vector3 e = havaRot.eulerAngles;
            yorungeYaw = e.y;
            yorungePitch = Mathf.Clamp(Mathf.DeltaAngle(0f, e.x), yerEnAzPitch, yerEnFazlaPitch);
        }
        Quaternion yerRot = Quaternion.Euler(yorungePitch, yorungeYaw, 0f);

        // Birleştir
        float w = Mathf.SmoothStep(0f, 1f, havaAgirlik);
        Quaternion rot = Quaternion.Slerp(yerRot, havaRot, w);
        float mesafe = Mathf.Lerp(yerMesafe, Mathf.Lerp(havaMesafeYavas, havaMesafeHizli, hizOran) + frenEkMesafe * frenW, w);
        Vector3 pivot = leylek.transform.position + Vector3.up * Mathf.Lerp(yerPivotYuksekligi, havaPivotYuksekligi, w);

        Vector3 geri = rot * Vector3.back;
        if (Physics.SphereCast(pivot, carpismaYaricapi, geri, out RaycastHit hit, mesafe, carpismaKatmanlari, QueryTriggerInteraction.Ignore))
            mesafe = Mathf.Max(0.3f, hit.distance);

        Vector3 konum = pivot + geri * mesafe;
        konum.y = Mathf.Max(konum.y, denizUstuEnAz);
        transform.SetPositionAndRotation(konum, rot);
        kamera.fieldOfView = Mathf.Lerp(fovYavas, Mathf.Lerp(fovYavas, fovHizli, hizOran), w);
    }
}

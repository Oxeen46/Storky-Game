using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Oyun kamerası (KARARLAR "Kontroller ve kamera").
// Yerde: serbest yörünge kamerası. Havada: dokunulmadıkça leyleğin arkasından sert takip; sağ çubukla çevrilince
// kuşa kilitlenmez, bırakıldığı yönde kalır (Safa, Oturum 16); R3 yeniden arkaya alır. Kalkışta ~0,5 sn geçiş, asla ters dönmez.
// Air Roll'da kamera leyleğin yatışının yarısı kadar yatar. Hız arttıkça FOV genişler, kamera biraz geride kalır.
// Esc imleci bırakır, tıklayınca yeniden kilitlenir.
[RequireComponent(typeof(Camera))]
[DefaultExecutionOrder(100)]
public class LeylekKamera : MonoBehaviour
{
    // Hedef
    [Header("Hedef")]
    public LeylekHareket leylek;
    [Tooltip("Ekran titremesi (derece); Fizzberry sırasında görev açar.")]
    [System.NonSerialized] public float titreme;

    // Yerde
    [Header("Yerde")]
    public float yerMesafe = 4.5f;
    public float yerPivotYuksekligi = 0.9f;
    public float yerEnAzPitch = -30f;
    public float yerEnFazlaPitch = 65f;
    public float yerBaslangicPitch = 15f;
    [Tooltip("Yürürken kamera yüksekliğinin leyleği izleme sertliği (1/sn); küçüldükçe merdiven ve tümsekte kamera daha az oynar.")]
    public float yerYukseklikSertligi = 8f;
    [Tooltip("Yerdeyken saçak ya da korkuluk geçilince kameranın geri açılma sertliği (1/sn).")]
    public float yerAcilmaSertligi = 5f;
    [Tooltip("Kamera yüksekliği leylekten en çok bu kadar geride kalır (m).")]
    public float yerYukseklikGecikmesi = 0.5f;

    // Havada
    [Header("Havada")]
    public float havaMesafeYavas = 4f;
    public float havaMesafeHizli = 6.2f;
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

    // Serbest bakış (havada)
    [Header("Havada serbest kamera")]
    [Tooltip("Serbest kameranın aşağı ve yukarı bakış sınırı (derece).")]
    public float serbestEnAzPitch = -60f;
    public float serbestEnFazlaPitch = 80f;
    [Tooltip("Serbest kamerada leyleğin yatışının kameraya geçme oranı.")]
    [Range(0f, 1f)] public float serbestYatisOrani = 0.25f;
    [Tooltip("R3 ile arkaya dönüşün sertliği (küçüldükçe daha yavaş).")]
    public float arkayaDonusSertligi = 5f;

    // Hız hissi
    [Header("Hız hissi")]
    public float fovYavas = 60f;
    public float fovHizli = 82f;
    public float hizYavas = 9f;
    public float hizHizli = 40f;

    // Çarpışma
    [Header("Çarpışma")]
    public float carpismaYaricapi = 0.25f;
    public LayerMask carpismaKatmanlari = ~(1 << 2);
    [Tooltip("Kamera deniz yüzeyinin bu kadar altına inmez (m).")]
    public float denizUstuEnAz = 0.4f;

    // İç mekân (KARARLAR "İç mekânda"): yakın kamera. Leylek duvara yaslanınca kamera gövdesine girmesin diye
    // yukarı kalkar; yine de çok yakın kalırsa leylek kısa süre gizlenir.
    [Header("İç mekân")]
    public float icYaricap = 0.2f;
    [Tooltip("Kamera leyleğe bundan yakın kalacaksa yukarı kalkar (m).")]
    public float icEnAzMesafe = 1.7f;
    public float icEnFazlaPitch = 80f;
    [Tooltip("Duvar dibinde kameranın leyleğin üstüne kalkma payı (m).")]
    public float icEkYukseklik = 0.8f;
    [Tooltip("Kamera leyleğin gövdesine bundan yakınsa leylek gizlenir (m).")]
    public float icGizlemeMesafesi = 0.65f;
    const float icYakinKirpma = 0.05f;

    // Bileşenler
    Camera kamera;
    LeylekGiris giris;

    // Durum
    float yorungeYaw, yorungePitch;
    bool havaSerbest;
    float serbestYaw, serbestPitch;
    bool kenardaydi;
    float arkayaDonusBitis;
    float havaAgirlik, frenAgirlik;
    Quaternion havaRot;
    bool icMekan, leylekGizli;
    readonly List<Renderer> gizlenenler = new List<Renderer>();
    float icMesafe, icAnlikMesafe, icEkPitch, disYakinKirpma;
    float icBosluk;   // bakış noktasının üstündeki boşluk (içeride, m)

    // Yerde yükseklik süzgeci
    float yukseklikOfseti, oncekiY, oncekiMesafe = float.MaxValue;
    bool oncekiYerde;

    // Yaşam döngüsü
    void Awake()
    {
        kamera = GetComponent<Camera>();
        if (leylek == null) leylek = FindAnyObjectByType<LeylekHareket>();
        if (leylek != null) giris = leylek.GetComponent<LeylekGiris>();
    }

    void Start()
    {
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
        if (AyarlarMenusu.Acik || AnaMenu.Acik || HaritaEkrani.Mesgul || GorevKartlari.Acik) return;   // menü açıkken imleci menü yönetir
        var fare = Mouse.current;
        if (fare != null && fare.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    // Ayarlar menüsü kamera ayarını değiştirirken oyun durur ama kamera çizilmeye devam eder (AyarlarMenusu).
    // Yatis: tam Air Roll'daki, Hiz: en yüksek hızdaki görüntü gösterilir; yoksa durduğu yerde fark edilmezler
    public enum Onizleme { Yok, Duz, Yatis, Hiz }
    [System.NonSerialized] public Onizleme onizleme;
    bool onizlemeydi;
    const float tamYatis = 45f;

    // Konuşma kamerası (Diyalog, GorevYonetici): oyun kamerasından yumuşak ayrılır, yakın çekimler arasında yumuşak kayar, uzaktakine keser, sonunda geri döner
    const float sahneGecisSuresi = 0.6f, cekimGecisSuresi = 0.55f, cekimKaymaSiniri = 7f;
    bool sahnede;
    Vector3 sahneKonum;
    Quaternion sahneRot = Quaternion.identity;
    float sahneFov, sahneAgirlik;
    Vector3 oncekiKonum;
    Quaternion oncekiRot = Quaternion.identity;
    float oncekiFov, cekimGecen = 10f;

    public bool Sahnede => sahnede;
    public void SahneyeGec(Vector3 konum, Vector3 hedef, float fov, bool hemen = false)
    {
        // Her karede aynı çekim verilebilir; yalnızca yeni çekimde geçiş başlar
        bool yeni = sahnede && (konum - sahneKonum).sqrMagnitude > 0.04f;
        if (yeni && !hemen && sahneAgirlik >= 1f && Vector3.Distance(konum, sahneKonum) < cekimKaymaSiniri)
        {
            CekimPozu(out oncekiKonum, out oncekiRot, out oncekiFov);
            cekimGecen = 0f;
        }
        else if (yeni || hemen || !sahnede) cekimGecen = 10f;
        sahnede = true;
        sahneKonum = konum;
        sahneRot = Quaternion.LookRotation(hedef - konum);
        sahneFov = fov;
        if (hemen) sahneAgirlik = 1f;
    }

    // Her karede yeni yer verilen çekim (yandan izleme, yukarıdan bakış): kayma eklenmez
    public void SahneyiTasi(Vector3 konum, Quaternion rot, float fov, bool hemen = false)
    {
        sahnede = true;
        sahneKonum = konum;
        sahneRot = rot;
        sahneFov = fov;
        cekimGecen = 10f;
        if (hemen) sahneAgirlik = 1f;
    }

    public void SahnedenCik(bool hemen = false)
    {
        sahnede = false;
        if (hemen) sahneAgirlik = 0f;
    }

    void CekimPozu(out Vector3 konum, out Quaternion rot, out float fov)
    {
        float t = Mathf.SmoothStep(0f, 1f, cekimGecen / cekimGecisSuresi);
        konum = t >= 1f ? sahneKonum : Vector3.Lerp(oncekiKonum, sahneKonum, t);
        rot = t >= 1f ? sahneRot : Quaternion.Slerp(oncekiRot, sahneRot, t);
        fov = t >= 1f ? sahneFov : Mathf.Lerp(oncekiFov, sahneFov, t);
    }

    void SahneyeKaristir(float dt)
    {
        cekimGecen += dt;
        sahneAgirlik = Mathf.MoveTowards(sahneAgirlik, sahnede ? 1f : 0f, dt / sahneGecisSuresi);
        if (sahneAgirlik <= 0f) return;
        LeylekGizle(false);
        float w = Mathf.SmoothStep(0f, 1f, sahneAgirlik);
        CekimPozu(out Vector3 cKonum, out Quaternion cRot, out float cFov);
        transform.SetPositionAndRotation(Vector3.Lerp(transform.position, cKonum, w), Quaternion.Slerp(transform.rotation, cRot, w));
        kamera.fieldOfView = Mathf.Lerp(kamera.fieldOfView, cFov, w);
    }

    // Işınlanınca kamera leyleğin arkasına geçer
    public void IsinlanmayaUy(float yaw)
    {
        havaSerbest = false;
        havaAgirlik = frenAgirlik = 0f;
        yorungeYaw = yaw;
        yorungePitch = yerBaslangicPitch;
        havaRot = Quaternion.Euler(yorungePitch, yorungeYaw, 0f);
        icEkPitch = 0f;
        icAnlikMesafe = icMesafe;
        yukseklikOfseti = 0f;
        oncekiYerde = false;
        oncekiMesafe = float.MaxValue;
    }

    // İç mekân kamerası açılır ve kapanır (IcMekanGecisi)
    public void IcMekan(bool acik, float mesafe)
    {
        if (acik && !icMekan) disYakinKirpma = kamera.nearClipPlane;
        if (acik || icMekan) kamera.nearClipPlane = acik ? icYakinKirpma : disYakinKirpma;
        icMekan = acik;
        icMesafe = icAnlikMesafe = mesafe;
        icEkPitch = 0f;
        if (!acik) LeylekGizle(false);
    }

    // Duvar dibinde kamerayı kademeli yukarı kaldırır; uzaklaşırken yumuşak, duvara yaklaşırken hemen uyar
    Quaternion IcMekanPozu(ref Vector3 pivot, Quaternion rot, float dt, out float mesafe)
    {
        float pitch = Mathf.DeltaAngle(0f, rot.eulerAngles.x), yaw = rot.eulerAngles.y;
        // eşyanın üstündeyken tavan yakındır: bakış noktası tavanı aşacak kadar yükseltilmez (hata notu 20, Oturum 44)
        icBosluk = Mathf.Max(0f, EngelMesafesi(pivot, Vector3.up, icYaricap, icEkYukseklik));
        float enIyi = IcMesafeOlc(pivot, pitch, yaw), hedefEk = 0f;
        for (float ek = 5f; enIyi < icEnAzMesafe && pitch + ek <= icEnFazlaPitch; ek += 5f)
        {
            float m = IcMesafeOlc(pivot + IcYukselme(ek), pitch + ek, yaw);
            if (m > enIyi) { enIyi = m; hedefEk = ek; }
        }
        icEkPitch = Mathf.Lerp(icEkPitch, hedefEk, 1f - Mathf.Exp(-10f * dt));
        pivot += IcYukselme(icEkPitch);
        pitch = Mathf.Min(pitch + icEkPitch, Mathf.Max(pitch, icEnFazlaPitch));
        icAnlikMesafe = Mathf.Min(IcMesafeOlc(pivot, pitch, yaw), icAnlikMesafe + 5f * dt);
        mesafe = icAnlikMesafe;
        Quaternion poz = Quaternion.Euler(pitch, yaw, 0f);
        float govdeye = Vector3.Distance(pivot + poz * Vector3.back * mesafe, leylek.transform.position + Vector3.up * yerPivotYuksekligi);
        LeylekGizle(govdeye < icGizlemeMesafesi + (leylekGizli ? 0.1f : 0f));
        return poz;
    }

    // Merdivenin basamakları kameraya geçmez: yürürken yükseklik farkı birikir ve yumuşakça kapanır.
    // Zıplama ve uçuşta birikmez, kalan pay söner.
    float YukseklikSuz(bool yerde, float dt)
    {
        float y = leylek.transform.position.y, dy = y - oncekiY;
        if (yerde && oncekiYerde && Mathf.Abs(dy) < 1f)
            yukseklikOfseti = Mathf.Clamp(yukseklikOfseti - dy, -yerYukseklikGecikmesi, yerYukseklikGecikmesi);
        yukseklikOfseti *= Mathf.Exp(-yerYukseklikSertligi * dt);
        oncekiY = y;
        oncekiYerde = yerde;
        return yukseklikOfseti;
    }

    Vector3 IcYukselme(float ekPitch) => Vector3.up * Mathf.Min(icEkYukseklik * Mathf.Clamp01(ekPitch / 40f), icBosluk);

    float IcMesafeOlc(Vector3 pivot, float pitch, float yaw)
    {
        Vector3 geri = Quaternion.Euler(pitch, yaw, 0f) * Vector3.back;
        return Mathf.Max(0.1f, EngelMesafesi(pivot, geri, icYaricap, icMesafe));
    }

    // Kameranın gidebildiği uzaklık. Küre, başlarken değdiği duvarı görmez (gardırobun üstünde kamera evin dışına çıkıyordu,
    // Oturum 44); bu yüzden ortadan ince bir ışın da atılır.
    float EngelMesafesi(Vector3 pivot, Vector3 geri, float yaricap, float enFazla)
    {
        float m = enFazla;
        if (Physics.SphereCast(pivot, yaricap, geri, out RaycastHit hit, enFazla, carpismaKatmanlari, QueryTriggerInteraction.Ignore)) m = hit.distance;
        if (Physics.Raycast(pivot, geri, out hit, enFazla, carpismaKatmanlari, QueryTriggerInteraction.Ignore)) m = Mathf.Min(m, hit.distance - yaricap);
        return m;
    }

    void LeylekGizle(bool gizle)
    {
        if (leylekGizli == gizle || leylek == null) return;
        leylekGizli = gizle;
        // zaten gizli duran parçalara (yer tutucu kutular) dokunulmaz
        if (gizle)
            foreach (Renderer r in leylek.GetComponentsInChildren<Renderer>(true))
                if (!r.forceRenderingOff) { r.forceRenderingOff = true; gizlenenler.Add(r); }
        if (gizle) return;
        foreach (Renderer r in gizlenenler) if (r != null) r.forceRenderingOff = false;
        gizlenenler.Clear();
    }

    // Kamera hesabı
    void LateUpdate()
    {
        if (leylek == null || AyarlarMenusu.Acik && onizleme == Onizleme.Yok && !onizlemeydi) return;
        onizlemeydi = onizleme != Onizleme.Yok;
        float dt = AyarlarMenusu.Acik ? Mathf.Min(Time.unscaledDeltaTime, 0.05f) : Time.deltaTime;
        float yatisAyari = OyunAyarlari.Oran(OyunAyarlari.Ayar.YatisKamerasi), uzaklikAyari = OyunAyarlari.Oran(OyunAyarlari.Ayar.KameraUzakligi);

        var durum = leylek.AnlikDurum;
        bool havada = durum == LeylekHareket.Durum.Ucus || durum == LeylekHareket.Durum.Kalkis
                      || (durum == LeylekHareket.Durum.Kapaklanma && havaAgirlik > 0.5f);
        havaAgirlik = Mathf.MoveTowards(havaAgirlik, havada ? 1f : 0f, dt / Mathf.Max(0.01f, gecisSuresi));

        Vector2 delta = giris != null ? giris.KameraDelta : Vector2.zero;
        bool girisVar = giris != null && giris.KameraGirisiVar;

        // Havada serbest kamera: ilk dokunuşta o anki bakıştan devralır, sonra bırakıldığı yönde kalır
        bool arkayaAl = giris != null && giris.KameraArkayaTuket();
        // Harita kenarında leylek geri dönerken serbest kamera arkasına geçer; oyuncu nereye döndüğünü görür
        bool kenarda = Mathf.Abs(leylek.KenarDonusu) > 0.3f;
        if (kenarda && !kenardaydi) arkayaAl = true;
        kenardaydi = kenarda;
        if (havada && havaAgirlik >= 1f && girisVar)
        {
            if (!havaSerbest)
            {
                Vector3 e = havaRot.eulerAngles;
                serbestYaw = e.y;
                serbestPitch = Mathf.DeltaAngle(0f, e.x);
                havaSerbest = true;
            }
            serbestYaw += delta.x;
            serbestPitch = Mathf.Clamp(serbestPitch - delta.y, serbestEnAzPitch, serbestEnFazlaPitch);
        }
        if (!havada || arkayaAl)
        {
            if (havaSerbest && arkayaAl) arkayaDonusBitis = Time.time + 1f;
            havaSerbest = false;
        }

        float hizOran = Mathf.InverseLerp(hizYavas, hizHizli, leylek.Hiz);
        frenAgirlik = Mathf.MoveTowards(frenAgirlik, havada && leylek.Frenliyor ? 1f : 0f, dt / Mathf.Max(0.01f, frenKameraSuresi));
        float frenW = Mathf.SmoothStep(0f, 1f, frenAgirlik);
        Quaternion hedefHava;
        float sertlik = Time.time < arkayaDonusBitis ? arkayaDonusSertligi : takipSertligi;
        if (havaSerbest)
        {
            float sRoll = Mathf.Clamp(-leylek.Yatis * serbestYatisOrani * yatisAyari, -enFazlaKameraYatisi, enFazlaKameraYatisi);
            hedefHava = Quaternion.Euler(Mathf.Clamp(serbestPitch + frenEkPitch * frenW, -80f, 80f), serbestYaw, sRoll);
            sertlik = takipSertligi;
        }
        else
        {
            float hPitch = Mathf.Clamp(-leylek.Pitch * havaPitchOrani + havaEkPitch + frenEkPitch * frenW, -80f, 80f);
            float hRoll = Mathf.Clamp(-leylek.Yatis * yatisOrani * yatisAyari, -enFazlaKameraYatisi, enFazlaKameraYatisi);
            hedefHava = Quaternion.Euler(hPitch, leylek.Yaw, hRoll);
        }
        havaRot = Quaternion.Slerp(havaRot, hedefHava, 1f - Mathf.Exp(-sertlik * dt));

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
        float mesafe = Mathf.Lerp(yerMesafe, Mathf.Lerp(havaMesafeYavas, havaMesafeHizli, hizOran) + frenEkMesafe * frenW, w) * uzaklikAyari;
        Vector3 pivot = leylek.transform.position + Vector3.up * Mathf.Lerp(yerPivotYuksekligi, havaPivotYuksekligi, w);

        pivot.y += YukseklikSuz(durum == LeylekHareket.Durum.Yerde, dt);

        if (icMekan) rot = IcMekanPozu(ref pivot, rot, dt, out mesafe);
        Vector3 geri = rot * Vector3.back;
        if (!icMekan) mesafe = Mathf.Min(mesafe, Mathf.Max(0.3f, EngelMesafesi(pivot, geri, carpismaYaricapi, mesafe)));
        // Yerde: engel (saçak, korkuluk) kamerayı hemen yaklaştırır, bitince kamera zıplamadan açılır
        if (!icMekan && w <= 0f && mesafe > oncekiMesafe) mesafe = Mathf.Lerp(oncekiMesafe, mesafe, 1f - Mathf.Exp(-yerAcilmaSertligi * dt));
        oncekiMesafe = mesafe;

        Vector3 konum = pivot + geri * mesafe;
        konum.y = Mathf.Max(konum.y, denizUstuEnAz);
        if (titreme > 0f && OyunAyarlari.Acik(OyunAyarlari.Ayar.KameraTitremesi)) rot *= Quaternion.Euler((Mathf.PerlinNoise(Time.time * 17f, 0f) - 0.5f) * 2f * titreme, (Mathf.PerlinNoise(0f, Time.time * 17f) - 0.5f) * 2f * titreme, 0f);
        if (onizleme == Onizleme.Yatis) rot = Quaternion.Euler(rot.eulerAngles.x, rot.eulerAngles.y, -tamYatis * yatisOrani * yatisAyari);
        transform.SetPositionAndRotation(konum, rot);
        float gorus = fovYavas * OyunAyarlari.Oran(OyunAyarlari.Ayar.GorusAcisi), genisleme = (fovHizli - fovYavas) * OyunAyarlari.Oran(OyunAyarlari.Ayar.HizGenislemesi);
        kamera.fieldOfView = Mathf.Min(gorus + genisleme * (onizleme == Onizleme.Hiz ? 1f : hizOran * w), 105f);
        SahneyeKaristir(dt);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

// Leyleğin oyuncu girişi. Gamepad ve klavye/fare birlikte okunur (KARARLAR "Kontroller ve kamera").
// Tuşlar Tuslar sınıfından gelir ve ayarlar menüsünden değiştirilir; aşağıdakiler varsayılanlardır.
// Gamepad: sol çubuk hareket, sağ çubuk kamera, A zıplama/kanat, R2 koşma/itme, L2 fren, L1/R1 Air Roll, X etkileşim, R3 kamerayı arkaya al.
// Klavye/fare: WASD, Q/E Air Roll, Space zıplama/kanat, sol Shift koşma, sol tık havada itme, sağ tık fren, F etkileşim, fare kamera, orta tık kamerayı arkaya al.
[DefaultExecutionOrder(-50)]
public class LeylekGiris : MonoBehaviour
{
    // Ayarlar
    [Header("Ayarlar")]
    [Tooltip("Kameranın dikey eksenini ters çevirir.")]
    public bool kameraYTers = false;
    [Tooltip("Kapalıyken çubuk ileri (W) burnu indirir; açıkken kaldırır.")]
    public bool pitchTers = false;
    [Tooltip("Fare hareketinin kamera dönüşüne çevrilme oranı (derece / piksel).")]
    public float fareHassasiyeti = 0.08f;
    [Tooltip("Sağ çubuk tam itildiğinde kamera dönüş hızı (derece/sn).")]
    public float gamepadKameraHizi = 160f;

    // Anlık değerler
    [HideInInspector] public bool etkin = true;
    // Kısa hareketlerde (kundak alma) yürüyüş ve uçuş durur, kamera serbest kalır
    [HideInInspector] public bool yalnizBakis;
    // Görev bazı girişleri kapatır (süzülme sınavı, sabit yükseklikli mini oyun)
    [HideInInspector] public bool ziplamaKapali, itmeKapali, dikeyKapali;
    // Uçma dersi: kısa basış da tam zıplatır, tepeye varana kadar yeni basış sayılmaz (Safa, Oturum 51)
    [HideInInspector] public bool tamZiplama;
    public Vector2 Hareket { get; private set; }
    public Vector2 KameraDelta { get; private set; }
    public bool KameraGirisiVar { get; private set; }
    public bool Itme { get; private set; }      // havada hızlanma
    public bool Kosma { get; private set; }     // yerde koşma
    public bool ZiplamaBasili { get; private set; }
    public bool CirpmaBasili { get; private set; }      // tuşun kendisi; uçma dersinin tamZiplama'sından etkilenmez
    public bool Fren { get; private set; }
    public bool RollSol { get; private set; }
    public bool RollSag { get; private set; }

    bool ziplamaBekliyor, etkilesimBekliyor, kameraArkayaBekliyor;

    // Uçarken çubuk ileri burnu kaldırır (menüden ya da sahneden)
    public bool BurunTers => pitchTers != OyunAyarlari.Acik(OyunAyarlari.Ayar.BurunTersi);

    // Son kullanılan cihaz: ekrandaki tuş adı buna göre yazılır
    public static bool GamepadKullaniliyor { get; private set; }

    static void CihazBul()
    {
        var pad = Gamepad.current;
        if (pad != null && (pad.leftStick.ReadValue().sqrMagnitude > 0.1f || pad.rightStick.ReadValue().sqrMagnitude > 0.1f
                            || pad.buttonSouth.isPressed || pad.buttonWest.isPressed || pad.buttonEast.isPressed || pad.buttonNorth.isPressed
                            || pad.leftShoulder.isPressed || pad.rightShoulder.isPressed || pad.dpad.ReadValue().sqrMagnitude > 0.1f
                            || pad.rightTrigger.isPressed || pad.leftTrigger.isPressed))
            GamepadKullaniliyor = true;
        else if (pad == null || (Keyboard.current != null && Keyboard.current.anyKey.isPressed)
                 || (Mouse.current != null && Mouse.current.delta.ReadValue().sqrMagnitude > 4f))
            GamepadKullaniliyor = false;
    }

    // Okuma
    void Update()
    {
        CihazBul();
        Vector2 hareket = Vector2.zero, kamera = Vector2.zero;
        bool itme = false, kosma = false, fren = false, rollSol = false, rollSag = false, ziplamaBasili = false;

        if (etkin)
        {
            // Değiştirilebilir tuşlar (klavye, fare ve gamepad birlikte)
            if (Tuslar.Basili(Tuslar.Islem.Ileri)) hareket.y += 1f;
            if (Tuslar.Basili(Tuslar.Islem.Geri)) hareket.y -= 1f;
            if (Tuslar.Basili(Tuslar.Islem.Sag)) hareket.x += 1f;
            if (Tuslar.Basili(Tuslar.Islem.Sol)) hareket.x -= 1f;
            itme = Tuslar.Basili(Tuslar.Islem.Hizlan);
            kosma = Tuslar.Basili(Tuslar.Islem.Kos);
            fren = Tuslar.Basili(Tuslar.Islem.Fren);
            rollSol = Tuslar.Basili(Tuslar.Islem.RollSol);
            rollSag = Tuslar.Basili(Tuslar.Islem.RollSag);
            if (Tuslar.Basildi(Tuslar.Islem.Zipla)) ziplamaBekliyor = true;
            ziplamaBasili = Tuslar.Basili(Tuslar.Islem.Zipla);
            if (Tuslar.Basildi(Tuslar.Islem.Etkilesim)) etkilesimBekliyor = true;
            if (Tuslar.Basildi(Tuslar.Islem.KameraArkaya)) kameraArkayaBekliyor = true;

            // Sabit girişler: fareyle kamera ve çubuklar
            var fare = Mouse.current;
            if (fare != null && Cursor.lockState == CursorLockMode.Locked) kamera += fare.delta.ReadValue() * (fareHassasiyeti * OyunAyarlari.Oran(OyunAyarlari.Ayar.FareHizi));

            var pad = Gamepad.current;
            if (pad != null)
            {
                hareket += pad.leftStick.ReadValue();
                kamera += pad.rightStick.ReadValue() * (gamepadKameraHizi * OyunAyarlari.Oran(OyunAyarlari.Ayar.CubukHizi) * Time.unscaledDeltaTime);
            }
        }

        if (yalnizBakis)
        {
            hareket = Vector2.zero;
            itme = kosma = fren = rollSol = rollSag = ziplamaBasili = ziplamaBekliyor = etkilesimBekliyor = false;
        }
        if (ziplamaKapali) ziplamaBasili = ziplamaBekliyor = false;
        if (itmeKapali) itme = kosma = false;
        if (dikeyKapali) hareket.y = 0f;
        if (hareket.sqrMagnitude > 1f) hareket.Normalize();
        if (kameraYTers != OyunAyarlari.Acik(OyunAyarlari.Ayar.KameraTersi)) kamera.y = -kamera.y;

        Hareket = hareket;
        KameraDelta = kamera;
        KameraGirisiVar = kamera.sqrMagnitude > 1e-4f;
        Itme = itme;
        Kosma = kosma;
        ZiplamaBasili = ziplamaBasili || tamZiplama;
        CirpmaBasili = ziplamaBasili;
        Fren = fren;
        RollSol = rollSol;
        RollSag = rollSag;
    }

    // Tek seferlik basışlar (okunduğunda silinir)
    public bool ZiplamaTuket()
    {
        bool b = ziplamaBekliyor;
        ziplamaBekliyor = false;
        return b;
    }

    // R3 (klavyede farenin orta tuşu): havada kamerayı leyleğin arkasına alır
    public bool KameraArkayaTuket()
    {
        bool b = kameraArkayaBekliyor;
        kameraArkayaBekliyor = false;
        return b;
    }

    public bool EtkilesimTuket()
    {
        bool b = etkilesimBekliyor;
        etkilesimBekliyor = false;
        return b;
    }
}

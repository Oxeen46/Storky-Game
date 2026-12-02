using UnityEngine;
using UnityEngine.InputSystem;

// Leyleğin oyuncu girişi. Gamepad ve klavye/fare birlikte okunur (KARARLAR "Kontroller ve kamera").
// Gamepad: sol çubuk hareket, sağ çubuk kamera, A zıplama/kanat, R2 koşma/itme, L2 fren, L1/R1 Air Roll, X etkileşim, R3 kamerayı arkaya al.
// Klavye/fare: WASD, Q/E Air Roll, sol tık zıplama/kanat, Sol Shift koşma/itme, sağ tık fren, F etkileşim, fare kamera, orta tık kamerayı arkaya al.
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
    public Vector2 Hareket { get; private set; }
    public Vector2 KameraDelta { get; private set; }
    public bool KameraGirisiVar { get; private set; }
    public bool Itme { get; private set; }
    public bool Fren { get; private set; }
    public bool RollSol { get; private set; }
    public bool RollSag { get; private set; }

    bool ziplamaBekliyor, etkilesimBekliyor, kameraArkayaBekliyor;

    // Okuma
    void Update()
    {
        Vector2 hareket = Vector2.zero, kamera = Vector2.zero;
        bool itme = false, fren = false, rollSol = false, rollSag = false;

        if (etkin)
        {
            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.wKey.isPressed) hareket.y += 1f;
                if (kb.sKey.isPressed) hareket.y -= 1f;
                if (kb.dKey.isPressed) hareket.x += 1f;
                if (kb.aKey.isPressed) hareket.x -= 1f;
                rollSol |= kb.qKey.isPressed;
                rollSag |= kb.eKey.isPressed;
                itme |= kb.leftShiftKey.isPressed;
                if (kb.fKey.wasPressedThisFrame) etkilesimBekliyor = true;
            }

            var fare = Mouse.current;
            if (fare != null)
            {
                if (Cursor.lockState == CursorLockMode.Locked) kamera += fare.delta.ReadValue() * fareHassasiyeti;
                if (fare.leftButton.wasPressedThisFrame) ziplamaBekliyor = true;
                fren |= fare.rightButton.isPressed;
                if (fare.middleButton.wasPressedThisFrame) kameraArkayaBekliyor = true;
            }

            var pad = Gamepad.current;
            if (pad != null)
            {
                hareket += pad.leftStick.ReadValue();
                kamera += pad.rightStick.ReadValue() * gamepadKameraHizi * Time.unscaledDeltaTime;
                if (pad.buttonSouth.wasPressedThisFrame) ziplamaBekliyor = true;
                if (pad.buttonWest.wasPressedThisFrame) etkilesimBekliyor = true;
                if (pad.rightStickButton.wasPressedThisFrame) kameraArkayaBekliyor = true;
                itme |= pad.rightTrigger.isPressed;
                fren |= pad.leftTrigger.isPressed;
                rollSol |= pad.leftShoulder.isPressed;
                rollSag |= pad.rightShoulder.isPressed;
            }
        }

        if (hareket.sqrMagnitude > 1f) hareket.Normalize();
        if (kameraYTers) kamera.y = -kamera.y;

        Hareket = hareket;
        KameraDelta = kamera;
        KameraGirisiVar = kamera.sqrMagnitude > 1e-4f;
        Itme = itme;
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

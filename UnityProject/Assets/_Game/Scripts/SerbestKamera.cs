using UnityEngine;
using UnityEngine.InputSystem;

// Dünyayı gezmek için serbest kamera (geliştirme aracı; uçuş gelince oyun kamerası yerini alır).
// Klavye: WASD ileri-geri-yan, E/Space yukarı, Q/Ctrl aşağı, Shift hızlı. Fare: sağ tuş basılıyken bakış.
// Tekerlek: hız. Gamepad: sol çubuk hareket, sağ çubuk bakış, R2/L2 yukarı-aşağı, A hızlı.
public class SerbestKamera : MonoBehaviour
{
    // Hız
    [Header("Hız")]
    public float hiz = 40f;
    public float hizliCarpan = 5f;
    public float enAzHiz = 2f;
    public float enFazlaHiz = 600f;
    [Tooltip("Hareketin yumuşaklığı; büyüdükçe daha çabuk durur.")]
    public float yumusaklik = 6f;

    // Bakış
    [Header("Bakış")]
    public float fareHassasiyeti = 0.12f;
    public float gamepadHassasiyeti = 120f;

    float yaw, pitch;
    Vector3 anlikHiz;

    // Yaşam döngüsü
    void OnEnable()
    {
        Vector3 aci = transform.eulerAngles;
        yaw = aci.y;
        pitch = aci.x > 180f ? aci.x - 360f : aci.x;
    }

    void Update()
    {
        if (AyarlarMenusu.Acik) return;
        float dt = Time.unscaledDeltaTime;
        Bak(dt);
        Hareket(dt);
    }

    // Bakış girişi
    void Bak(float dt)
    {
        Vector2 donus = Vector2.zero;
        var fare = Mouse.current;
        if (fare != null)
        {
            if (fare.rightButton.isPressed) donus += fare.delta.ReadValue() * fareHassasiyeti;
            float teker = fare.scroll.ReadValue().y;
            if (Mathf.Abs(teker) > 0.01f) hiz = Mathf.Clamp(hiz * (teker > 0 ? 1.15f : 1f / 1.15f), enAzHiz, enFazlaHiz);
        }
        var pad = Gamepad.current;
        if (pad != null) donus += pad.rightStick.ReadValue() * gamepadHassasiyeti * dt;

        yaw += donus.x;
        pitch = Mathf.Clamp(pitch - donus.y, -89f, 89f);
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    // Hareket girişi
    void Hareket(float dt)
    {
        Vector3 yon = Vector3.zero;
        bool hizli = false;

        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed) yon.z += 1f;
            if (kb.sKey.isPressed) yon.z -= 1f;
            if (kb.dKey.isPressed) yon.x += 1f;
            if (kb.aKey.isPressed) yon.x -= 1f;
            if (kb.eKey.isPressed || kb.spaceKey.isPressed) yon.y += 1f;
            if (kb.qKey.isPressed || kb.leftCtrlKey.isPressed) yon.y -= 1f;
            hizli |= kb.leftShiftKey.isPressed;
        }

        var pad = Gamepad.current;
        if (pad != null)
        {
            Vector2 sol = pad.leftStick.ReadValue();
            yon.x += sol.x;
            yon.z += sol.y;
            yon.y += pad.rightTrigger.ReadValue() - pad.leftTrigger.ReadValue();
            hizli |= pad.buttonSouth.isPressed;
        }

        Vector3 hedef = transform.TransformDirection(new Vector3(yon.x, 0f, yon.z)) + Vector3.up * yon.y;
        if (hedef.sqrMagnitude > 1f) hedef.Normalize();
        hedef *= hiz * (hizli ? hizliCarpan : 1f);

        anlikHiz = Vector3.Lerp(anlikHiz, hedef, 1f - Mathf.Exp(-yumusaklik * dt));
        transform.position += anlikHiz * dt;
    }
}

using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Değiştirilebilir tuşlar (KARARLAR "Tuş değiştirme"). Her işlemin bir klavye/fare ve bir gamepad tuşu vardır.
// Çubuklar, fareyle kamera, Esc ve Start burada değildir; sabittir.
public static class Tuslar
{
    public enum Islem { Ileri, Geri, Sol, Sag, Zipla, Kos, Fren, RollSol, RollSag, Etkilesim, KameraArkaya }
    public enum Cihaz { KlavyeFare, Gamepad }

    // Varsayılanlar (sıra Islem ile aynıdır; boş gamepad yolu: sol çubukla yapılır, değiştirilemez)
    static readonly string[,] varsayilan =
    {
        { "<Keyboard>/w", "" },
        { "<Keyboard>/s", "" },
        { "<Keyboard>/a", "" },
        { "<Keyboard>/d", "" },
        { "<Mouse>/leftButton", "<Gamepad>/buttonSouth" },
        { "<Keyboard>/leftShift", "<Gamepad>/rightTrigger" },
        { "<Mouse>/rightButton", "<Gamepad>/leftTrigger" },
        { "<Keyboard>/q", "<Gamepad>/leftShoulder" },
        { "<Keyboard>/e", "<Gamepad>/rightShoulder" },
        { "<Keyboard>/f", "<Gamepad>/buttonWest" },
        { "<Mouse>/middleButton", "<Gamepad>/rightStickPress" },
    };

    static InputAction[] eylemler;
    static InputActionRebindingExtensions.RebindingOperation dinleme;

    // Bir tuş değişince çalışır
    public static event Action Degisti;

    // Kurulum
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Baslat()
    {
        DinlemeyiKapat();
        if (eylemler != null) foreach (var e in eylemler) e.Dispose();
        int adet = varsayilan.GetLength(0);
        eylemler = new InputAction[adet];
        for (int i = 0; i < adet; i++)
        {
            var eylem = new InputAction(((Islem)i).ToString(), InputActionType.Button);
            for (int c = 0; c < 2; c++)
            {
                if (varsayilan[i, c] == "") continue;
                eylem.AddBinding(varsayilan[i, c]);
                string kayit = PlayerPrefs.GetString(Anahtar((Islem)i, (Cihaz)c), "");
                if (kayit != "") eylem.ApplyBindingOverride(c, kayit);
            }
            eylem.Enable();
            eylemler[i] = eylem;
        }
    }

    static string Anahtar(Islem islem, Cihaz cihaz) => $"Tus_{islem}_{cihaz}";

    // Okuma
    public static bool Basili(Islem islem) => eylemler[(int)islem].IsPressed();
    public static bool Basildi(Islem islem) => eylemler[(int)islem].WasPressedThisFrame();
    public static bool Degistirilebilir(Islem islem, Cihaz cihaz) => varsayilan[(int)islem, (int)cihaz] != "";

    static string Yol(Islem islem, Cihaz cihaz) => eylemler[(int)islem].bindings[(int)cihaz].effectivePath;

    // Tuşun oyuncuya gösterilen adı
    public static string Ad(Islem islem, Cihaz cihaz)
    {
        if (!Degistirilebilir(islem, cihaz)) return Metinler.Al("tus.solCubuk");
        string yol = Yol(islem, cihaz);
        string ozel = Metinler.Bul("tus." + yol);
        return ozel ?? InputControlPath.ToHumanReadableString(yol,
            InputControlPath.HumanReadableStringOptions.OmitDevice,
            cihaz == Cihaz.Gamepad ? (InputDevice)Gamepad.current : Keyboard.current);
    }

    // Değiştirme: basılan ilk uygun tuş atanır; tuş başka işlemdeyse ikisi yer değiştirir
    public static bool Dinleniyor => dinleme != null;

    public static void Dinle(Islem islem, Cihaz cihaz, Action bitti)
    {
        DinlemeyiKapat();
        if (!Degistirilebilir(islem, cihaz)) { bitti?.Invoke(); return; }

        // Dinlerken hiçbir işlem çalışmasın (Unity etkin eylemin tuşunu değiştirmeye izin vermez)
        foreach (var e in eylemler) e.Disable();
        string eski = Yol(islem, cihaz);
        dinleme = eylemler[(int)islem].PerformInteractiveRebinding((int)cihaz)
            .WithTimeout(8f)
            .OnMatchWaitForAnother(0.05f);
        if (cihaz == Cihaz.Gamepad)
        {
            dinleme.WithControlsHavingToMatchPath("<Gamepad>")
                .WithControlsExcluding("<Gamepad>/start")
                .WithControlsExcluding("<Gamepad>/leftStick")
                .WithControlsExcluding("<Gamepad>/rightStick");
        }
        else
        {
            dinleme.WithControlsHavingToMatchPath("<Keyboard>")
                .WithControlsHavingToMatchPath("<Mouse>")
                .WithControlsExcluding("<Keyboard>/escape")
                .WithControlsExcluding("<Keyboard>/anyKey")
                .WithControlsExcluding("<Keyboard>/f1")
                .WithControlsExcluding("<Keyboard>/f2")
                .WithControlsExcluding("<Keyboard>/leftMeta")
                .WithControlsExcluding("<Keyboard>/rightMeta")
                .WithControlsExcluding("<Mouse>/press")
                .WithControlsExcluding("<Mouse>/position")
                .WithControlsExcluding("<Mouse>/delta")
                .WithControlsExcluding("<Mouse>/scroll");
        }
        dinleme.OnComplete(_ =>
        {
            YerDegistir(islem, cihaz, eski);
            DinlemeyiKapat();
            Degisti?.Invoke();
            bitti?.Invoke();
        });
        dinleme.OnCancel(_ =>
        {
            DinlemeyiKapat();
            bitti?.Invoke();
        });
        dinleme.Start();
    }

    public static void DinlemeyiIptalEt() => dinleme?.Cancel();

    static void DinlemeyiKapat()
    {
        if (dinleme == null) return;
        var biten = dinleme;
        dinleme = null;
        biten.Dispose();
        foreach (var e in eylemler) e.Enable();
    }

    static void YerDegistir(Islem islem, Cihaz cihaz, string eski)
    {
        string yeni = Yol(islem, cihaz);
        for (int i = 0; i < eylemler.Length; i++)
        {
            var diger = (Islem)i;
            if (diger == islem || !Degistirilebilir(diger, cihaz)) continue;
            if (!string.Equals(Yol(diger, cihaz), yeni, StringComparison.OrdinalIgnoreCase)) continue;
            Ata(diger, cihaz, eski);
        }
        Ata(islem, cihaz, yeni);
        PlayerPrefs.Save();
    }

    static void Ata(Islem islem, Cihaz cihaz, string yol)
    {
        eylemler[(int)islem].ApplyBindingOverride((int)cihaz, yol);
        PlayerPrefs.SetString(Anahtar(islem, cihaz), yol);
    }

    // Varsayılana dönüş
    public static void Sifirla()
    {
        DinlemeyiIptalEt();
        for (int i = 0; i < eylemler.Length; i++)
        {
            eylemler[i].RemoveAllBindingOverrides();
            for (int c = 0; c < 2; c++) PlayerPrefs.DeleteKey(Anahtar((Islem)i, (Cihaz)c));
        }
        PlayerPrefs.Save();
        Degisti?.Invoke();
    }
}

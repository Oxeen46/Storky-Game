using System;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;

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

    // Kolda yön hep sol çubuktur, tuşu değişmez
    static string Yol(Islem islem, Cihaz cihaz) => Degistirilebilir(islem, cihaz) ? eylemler[(int)islem].bindings[(int)cihaz].effectivePath : "<Gamepad>/leftStick";

    // Tuşun oyuncuya gösterilen adı
    public static string Ad(Islem islem, Cihaz cihaz)
    {
        if (!Degistirilebilir(islem, cihaz)) return Metinler.Al("tus.solCubuk");
        string yol = Yol(islem, cihaz);
        string ozel = KolTusu(yol);
        return ozel ?? InputControlPath.ToHumanReadableString(yol,
            InputControlPath.HumanReadableStringOptions.OmitDevice,
            cihaz == Cihaz.Gamepad ? (InputDevice)Gamepad.current : Keyboard.current);
    }

    // Kullanılan kol: tuş adları buna göre yazılır. Tuşların yeri her kolda aynıdır (alttaki zıplama, soldaki etkileşim);
    // Nintendo'da yalnızca harfler değişir, alttaki tuş orada B'dir.
    public enum KolTuru { Xbox, PlayStation, Nintendo }
    public enum TusSekli { Yok, Carpi, Daire, Kare, Ucgen }
    static KolTuru sonKol;

    public static KolTuru Kol
    {
        get
        {
            Gamepad pad = Gamepad.current;
            if (pad == null) return sonKol;   // kol çıkarılınca son görülen kalır
            string tanim = pad.description.manufacturer + " " + pad.description.product;
            if (pad is DualShockGamepad) sonKol = KolTuru.PlayStation;
            else if (pad.layout.StartsWith("Switch") || tanim.Contains("Nintendo") || tanim.Contains("Pro Controller")) sonKol = KolTuru.Nintendo;
            else sonKol = KolTuru.Xbox;
            return sonKol;
        }
    }

    // PlayStation'da ön tuş şekliyle çizilir; diğer kollarda ve tuşlarda Yok
    public static TusSekli Sekil(Islem islem) => Sekil(Yol(islem, Cihaz.Gamepad));

    public static TusSekli Sekil(string yol)
    {
        if (Kol != KolTuru.PlayStation) return TusSekli.Yok;
        if (yol.EndsWith("/buttonSouth")) return TusSekli.Carpi;
        if (yol.EndsWith("/buttonEast")) return TusSekli.Daire;
        if (yol.EndsWith("/buttonWest")) return TusSekli.Kare;
        if (yol.EndsWith("/buttonNorth")) return TusSekli.Ucgen;
        return TusSekli.Yok;
    }

    // Metindeki {buttonSouth} gibi yer tutuculara kullanılan kolun tuş adını yazar
    public static string Doldur(string metin) =>
        Regex.Replace(metin, @"\{([a-zA-Z]+)\}", e => KolTusu("<Gamepad>/" + e.Groups[1].Value) ?? e.Value);

    // Metindeki tuş adının kullanılan cihazdaki simgeleri; oyuncunun değiştirdiği tuş çizilir
    public static TusSimgesi[] Simgeler(string ad, bool pad, float boy)
    {
        Cihaz cihaz = pad ? Cihaz.Gamepad : Cihaz.KlavyeFare;
        TusSimgesi Tek(Islem i) => new TusSimgesi(Yol(i, cihaz), Ad(i, cihaz), boy);
        switch (ad)
        {
            case "yon":
                if (pad) return new[] { new TusSimgesi("<Gamepad>/leftStick", "", boy) };
                return new[] { Tek(Islem.Ileri), Tek(Islem.Sol), Tek(Islem.Geri), Tek(Islem.Sag) };
            case "bakis": return new[] { new TusSimgesi(pad ? "<Gamepad>/rightStick" : "<Mouse>/delta", "", boy) };
            case "harita": return new[] { new TusSimgesi(pad ? "<Gamepad>/select" : "<Keyboard>/f3", pad ? Doldur("{select}") : "F3", boy) };
            case "hata": return new[] { new TusSimgesi(pad ? "<Gamepad>/dpad/down" : "<Keyboard>/f4", pad ? Metinler.Al("tus.asagi") : "F4", boy) };
            case "ileri": return new[] { new TusSimgesi(pad ? "<Gamepad>/buttonSouth" : "<Keyboard>/space", pad ? Doldur("{buttonSouth}") : "Space", boy) };
            case "atla": return new[] { new TusSimgesi(pad ? "<Gamepad>/buttonEast" : "<Keyboard>/tab", pad ? Doldur("{buttonEast}") : "Tab", boy) };
            case "takip": return new[] { new TusSimgesi(pad ? "<Gamepad>/buttonNorth" : "<Keyboard>/t", pad ? Doldur("{buttonNorth}") : "T", boy) };
            case "duraklat": return new[] { new TusSimgesi(pad ? "<Gamepad>/start" : "<Keyboard>/escape", pad ? Doldur("{start}") : "Esc", boy) };
            case "dpad": return new[] { new TusSimgesi("<Gamepad>/dpad", "", boy) };
        }
        // Sabit tuşlar: "key:enter" klavyede, "buttonSouth" gibi adlar koldadır
        if (ad.StartsWith("key:"))
        {
            string k = ad.Substring(4);
            return new[] { new TusSimgesi("<Keyboard>/" + k, Metinler.Bul("tus.kisa." + k) ?? k.ToUpperInvariant(), boy) };
        }
        if (ad.StartsWith("mouse:")) return new[] { new TusSimgesi("<Mouse>/" + ad.Substring(6), "", boy) };
        if (KolTusu("<Gamepad>/" + ad) is string kolAdi) return new[] { new TusSimgesi("<Gamepad>/" + ad, kolAdi, boy) };
        if (ad == "leftStick" || ad == "rightStick") return new[] { new TusSimgesi("<Gamepad>/" + ad, "", boy) };
        return Enum.TryParse(ad, out Islem islem) ? new[] { Tek(islem) } : new TusSimgesi[0];
    }

    static string KolTusu(string yol) => Metinler.Bul($"tus.{Kol}.{yol}") ?? Metinler.Bul("tus." + yol);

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

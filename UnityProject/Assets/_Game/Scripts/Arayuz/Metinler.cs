using System.Collections.Generic;

// Oyunda görünen metinlerin tablosu (KARARLAR "Oyun dili": ana dil İngilizce, metin koda gömülmez).
// İkinci dil eklenince her dil için bir tablo tutulur.
public static class Metinler
{
    static readonly Dictionary<string, string> ingilizce = new Dictionary<string, string>
    {
        // Menü
        ["menu.baslik"] = "Paused",
        ["menu.devam"] = "Resume",
        ["menu.grafik"] = "Graphics",
        ["menu.tuslar"] = "Controls",
        ["menu.cikis"] = "Quit",
        ["menu.geri"] = "Back",

        // Işınlanma (geliştirme aracı)
        ["isinlanma.baslik"] = "Teleport",
        ["isinlanma.kesif"] = "Exploration Islands",
        ["isinlanma.adacik"] = "Stones",
        ["isinlanma.deneme"] = "Terrain Test",
        ["isinlanma.bilgi"] = "F3 or Esc to close",

        // Grafik
        ["grafik.kalite"] = "Quality",
        ["grafik.yuksek"] = "High",
        ["grafik.orta"] = "Medium",
        ["grafik.dusuk"] = "Low",
        ["grafik.vsync"] = "VSync",
        ["grafik.acik"] = "On",
        ["grafik.kapali"] = "Off",
        ["grafik.fps"] = "FPS Limit",
        ["grafik.sinirsiz"] = "Unlimited",
        ["grafik.fpsKapali"] = "Turn VSync off to set an FPS limit.",

        // Tuş değiştirme
        ["tuslar.klavye"] = "Keyboard / Mouse",
        ["tuslar.gamepad"] = "Gamepad",
        ["tuslar.bekle"] = "Press a key...",
        ["tuslar.sifirla"] = "Reset to Default",
        ["tuslar.bilgi"] = "If a key is already used, the two actions swap keys.",

        // İşlemler
        ["islem.Ileri"] = "Forward / Nose Down",
        ["islem.Geri"] = "Back / Nose Up",
        ["islem.Sol"] = "Left",
        ["islem.Sag"] = "Right",
        ["islem.Zipla"] = "Jump / Flap",
        ["islem.Kos"] = "Run / Boost",
        ["islem.Fren"] = "Brake",
        ["islem.RollSol"] = "Air Roll Left",
        ["islem.RollSag"] = "Air Roll Right",
        ["islem.Etkilesim"] = "Interact",
        ["islem.KameraArkaya"] = "Center Camera",

        // Tuş adları (listede olmayan tuşun adını Unity verir)
        ["tus.solCubuk"] = "Left Stick",
        ["tus.<Keyboard>/leftShift"] = "Left Shift",
        ["tus.<Keyboard>/rightShift"] = "Right Shift",
        ["tus.<Keyboard>/leftCtrl"] = "Left Ctrl",
        ["tus.<Keyboard>/rightCtrl"] = "Right Ctrl",
        ["tus.<Keyboard>/leftAlt"] = "Left Alt",
        ["tus.<Keyboard>/rightAlt"] = "Right Alt",
        ["tus.<Mouse>/leftButton"] = "Left Mouse",
        ["tus.<Mouse>/rightButton"] = "Right Mouse",
        ["tus.<Mouse>/middleButton"] = "Middle Mouse",
        ["tus.<Mouse>/forwardButton"] = "Mouse 5",
        ["tus.<Mouse>/backButton"] = "Mouse 4",
        ["tus.<Gamepad>/buttonSouth"] = "A / Cross",
        ["tus.<Gamepad>/buttonEast"] = "B / Circle",
        ["tus.<Gamepad>/buttonWest"] = "X / Square",
        ["tus.<Gamepad>/buttonNorth"] = "Y / Triangle",
        ["tus.<Gamepad>/leftShoulder"] = "L1",
        ["tus.<Gamepad>/rightShoulder"] = "R1",
        ["tus.<Gamepad>/leftTrigger"] = "L2",
        ["tus.<Gamepad>/rightTrigger"] = "R2",
        ["tus.<Gamepad>/leftStickPress"] = "L3",
        ["tus.<Gamepad>/rightStickPress"] = "R3",
    };

    public static string Al(string anahtar) => Bul(anahtar) ?? anahtar;
    public static string Bul(string anahtar) => ingilizce.TryGetValue(anahtar, out string metin) ? metin : null;
}

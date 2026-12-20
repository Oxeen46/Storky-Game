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
        ["menu.nasil"] = "How to Play",
        ["menu.cikis"] = "Quit",
        ["menu.geri"] = "Back",

        // Açılış ekranı
        ["acilis.gamepad"] = "Gamepad recommended",

        // How to Play: ilk oynayışta kendiliğinden anlaşılmayanlar (Safa, Oturum 29). Satırlar \n ile ayrılır.
        ["nasil.sayi"] = "9",
        ["nasil.0.baslik"] = "Stamina Wheel",
        ["nasil.0.satirlar"] = "The wheel next to the stork is your wing power. Flapping (A) and boosting (R2) use it. Boosting at high speed uses more.\nIt refills slowly while gliding, and fully in 2 seconds when you land. It hides when full.\nYellow: running low. Red: almost empty.\nFlashing red: not enough stamina for that move. Glide or land to recover.",
        ["nasil.1.baslik"] = "Golden Arrows",
        ["nasil.1.satirlar"] = "You are flying fast and very close to the ground or water. Stamina refills 3 times faster.\nBut touching the ground at this speed is a crash.",
        ["nasil.2.baslik"] = "Landing and Crashing",
        ["nasil.2.satirlar"] = "You can land on any solid surface except water: roofs, chimneys, boats, poles.\nSlow down to land (L2 brakes). Touching down too fast or hitting a wall head-on is a crash.\nFalling from high up without opening your wings is also a crash. Press A while falling to open them.\nFalling into water sends you back to your last save point.",
        ["nasil.3.baslik"] = "Saving",
        ["nasil.3.satirlar"] = "The game saves automatically when you stand still for 1 second or fly into a thermal.",
        ["nasil.4.baslik"] = "Thermals",
        ["nasil.4.satirlar"] = "White wind lines spiraling upward are thermals. Fly into one to rise without using stamina.",
        ["nasil.5.baslik"] = "Takeoff and Jumping",
        ["nasil.5.satirlar"] = "On the ground, A jumps. Hold it to jump higher. Press A again in the air to take off.\nTake off while running (R2) to start flying faster.",
        ["nasil.6.baslik"] = "More",
        ["nasil.6.satirlar"] = "L1 / R1 tilt the stork sideways to slip through narrow gaps and turn sharply.\nR3 moves the camera behind the stork.\nSelect opens the map. In this test version you can teleport from it.\nF4 or D-pad Down: report a problem (test version). Reports go to the HataNotlari folder next to the game.",
        ["nasil.7.baslik"] = "Gamepad",
        ["nasil.7.satirlar"] = "Left Stick: walk on the ground, steer and pitch in the air\nRight Stick: camera\nA: jump, take off, flap, open wings\nR2: run / boost      L2: brake\nL1 / R1: air roll      R3: center camera\nSelect: map      Start: pause",
        ["nasil.8.baslik"] = "Keyboard and Mouse",
        ["nasil.8.satirlar"] = "W / S: nose down / up      A / D: turn\nLeft Click: jump / flap      Left Shift: run / boost\nRight Click: brake      Q / E: air roll\nMouse: camera      F: interact\nEsc: pause      F3: map",

        // Etkileşim yazıları
        ["etkilesim.gir"] = "Enter",
        ["etkilesim.cik"] = "Exit",

        // Harita (şimdilik ışınlanma aracı)
        ["harita.bilgi"] = "Left Stick / D-Pad: Select    A: Teleport    R2 / L2: Zoom    Right Stick: Move    B: Close",

        // Hata bildirimi (test sürümü)
        ["hata.baslik"] = "Report a Problem",
        ["hata.bolge"] = "Area: {0}",
        ["hata.tur.Yerlesim"] = "Placement",
        ["hata.tur.Carpisma"] = "Collision",
        ["hata.tur.Arazi"] = "Terrain",
        ["hata.tur.Model"] = "Model",
        ["hata.tur.Gorsel"] = "Visual",
        ["hata.tur.Oynanis"] = "Gameplay",
        ["hata.tur.Diger"] = "Other",
        ["hata.not"] = "Note (optional)",
        ["hata.bilgi"] = "Enter / A: Save     Esc / B: Cancel     D-pad: type",
        ["hata.kaydedildi"] = "Report #{0} saved",
        ["hata.hata"] = "Could not save the report",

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

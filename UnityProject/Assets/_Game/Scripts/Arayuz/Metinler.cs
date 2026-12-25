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
        ["menu.anaMenu"] = "Main Menu",
        ["menu.cikis"] = "Quit",
        ["menu.geri"] = "Back",

        // Ana menü (kalan düğmeler duraklatma menüsüyle ortak)
        ["anaMenu.ad"] = "Storky",
        ["anaMenu.oyna"] = "Play",
        ["anaMenu.devam"] = "Continue",
        ["anaMenu.yeni"] = "New Game",
        ["anaMenu.yeniEmin"] = "Start over? Press again",
        ["anaMenu.yukleniyor"] = "Loading...",
        ["anaMenu.gamepad"] = "Gamepad Recommended",

        // How to Play: ilk oynayışta kendiliğinden anlaşılmayanlar (Safa, Oturum 29). Satırlar \n ile ayrılır.
        ["nasil.sayi"] = "9",
        ["nasil.0.baslik"] = "Stamina Wheel",
        ["nasil.0.satirlar"] = "The wheel next to the stork is your wing power. Flapping ({buttonSouth}) and boosting ({rightTrigger}) use it. Boosting at high speed uses more.\nIt refills slowly while gliding, and fully in 2 seconds when you land. It hides when full.\nYellow: running low. Red: almost empty.\nFlashing red: not enough stamina for that move. Glide or land to recover.",
        ["nasil.1.baslik"] = "Golden Arrows",
        ["nasil.1.satirlar"] = "You are flying fast and very close to the ground or water. Stamina refills 3 times faster.\nBut touching the ground at this speed is a crash.",
        ["nasil.2.baslik"] = "Landing and Crashing",
        ["nasil.2.satirlar"] = "You can land on any solid surface except water: roofs, chimneys, boats, poles.\nSlow down to land ({leftTrigger} brakes). Touching down too fast or hitting a wall head-on is a crash.\nFalling from high up without opening your wings is also a crash. Press {buttonSouth} while falling to open them.\nFalling into water sends you back to your last save point.",
        ["nasil.3.baslik"] = "Saving",
        ["nasil.3.satirlar"] = "The game saves automatically: every 10 seconds while you fly over land, and when you stand still for 1 second.\nIt never saves over water. After a crash, and when you continue the game later, you start from the last save point.",
        ["nasil.4.baslik"] = "Thermals",
        ["nasil.4.satirlar"] = "White wind lines spiraling upward are thermals. Fly into one to rise without using stamina.",
        ["nasil.5.baslik"] = "Takeoff and Jumping",
        ["nasil.5.satirlar"] = "On the ground, {buttonSouth} jumps. Hold it to jump higher. Press {buttonSouth} again in the air to take off.\nTake off while running ({rightTrigger}) to start flying faster.",
        ["nasil.6.baslik"] = "More",
        ["nasil.6.satirlar"] = "{leftShoulder} / {rightShoulder} tilt the stork sideways to slip through narrow gaps and turn sharply.\n{rightStickPress} moves the camera behind the stork.\n{select} opens the map. In this test version you can teleport from it.\nF4 or D-pad Down: report a problem (test version). Reports go to the HataNotlari folder next to the game.",
        ["nasil.7.baslik"] = "Gamepad",
        ["nasil.7.satirlar"] = "Left Stick: walk on the ground, steer and pitch in the air\nRight Stick: camera\n{buttonSouth}: jump, take off, flap, open wings\n{buttonWest}: interact\n{rightTrigger}: run / boost      {leftTrigger}: brake\n{leftShoulder} / {rightShoulder}: air roll      {rightStickPress}: center camera\n{select}: map      {start}: pause",
        ["nasil.8.baslik"] = "Keyboard and Mouse",
        ["nasil.8.satirlar"] = "W / S: nose down / up      A / D: turn\nLeft Click: jump / flap      Left Shift: run / boost\nRight Click: brake      Q / E: air roll\nMouse: camera      F: interact\nEsc: pause      F3: map",

        // Etkileşim yazıları
        ["etkilesim.gir"] = "Enter",
        ["etkilesim.cik"] = "Exit",

        // Harita (şimdilik ışınlanma aracı)
        ["harita.bilgi"] = "Left Stick / D-Pad: Select    {buttonSouth}: Teleport    {rightTrigger} / {leftTrigger}: Zoom    Right Stick: Move    {buttonEast}: Close",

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
        ["hata.bilgi"] = "Enter / {buttonSouth}: Save     Esc / {buttonEast}: Cancel     D-pad: type",
        ["hata.kaydedildi"] = "Report #{0} saved",
        ["hata.hata"] = "Could not save the report",

        // Grafik
        ["grafik.vsync"] = "VSync",
        ["grafik.acik"] = "On",
        ["grafik.kapali"] = "Off",
        ["grafik.fps"] = "FPS Limit",
        ["grafik.sinirsiz"] = "Unlimited",
        ["grafik.fpsKapali"] = "Turn VSync off to set an FPS limit.",
        ["grafik.fpsSayac"] = "FPS Counter",
        ["grafik.fpsAyrinti"] = "Details",

        // FPS sayacı (test derlemesi)
        ["fps.fps"] = "FPS",
        ["fps.low1"] = "1% low",
        ["fps.low01"] = "0.1% low",
        ["fps.kare"] = "Frame ms (avg / worst)",
        ["fps.islemci"] = "CPU / Render / GPU ms",
        ["fps.takilma"] = "Hitches",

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

        // Gamepad: tuşun yeri aynı, adı kola göre (Tuslar.Kol)
        ["tus.Xbox.<Gamepad>/buttonSouth"] = "A",
        ["tus.Xbox.<Gamepad>/buttonEast"] = "B",
        ["tus.Xbox.<Gamepad>/buttonWest"] = "X",
        ["tus.Xbox.<Gamepad>/buttonNorth"] = "Y",
        ["tus.Xbox.<Gamepad>/leftShoulder"] = "LB",
        ["tus.Xbox.<Gamepad>/rightShoulder"] = "RB",
        ["tus.Xbox.<Gamepad>/leftTrigger"] = "LT",
        ["tus.Xbox.<Gamepad>/rightTrigger"] = "RT",
        ["tus.Xbox.<Gamepad>/leftStickPress"] = "LS",
        ["tus.Xbox.<Gamepad>/rightStickPress"] = "RS",
        ["tus.Xbox.<Gamepad>/select"] = "View",
        ["tus.Xbox.<Gamepad>/start"] = "Menu",
        ["tus.PlayStation.<Gamepad>/buttonSouth"] = "Cross",
        ["tus.PlayStation.<Gamepad>/buttonEast"] = "Circle",
        ["tus.PlayStation.<Gamepad>/buttonWest"] = "Square",
        ["tus.PlayStation.<Gamepad>/buttonNorth"] = "Triangle",
        ["tus.PlayStation.<Gamepad>/leftShoulder"] = "L1",
        ["tus.PlayStation.<Gamepad>/rightShoulder"] = "R1",
        ["tus.PlayStation.<Gamepad>/leftTrigger"] = "L2",
        ["tus.PlayStation.<Gamepad>/rightTrigger"] = "R2",
        ["tus.PlayStation.<Gamepad>/leftStickPress"] = "L3",
        ["tus.PlayStation.<Gamepad>/rightStickPress"] = "R3",
        ["tus.PlayStation.<Gamepad>/select"] = "Share / Create",
        ["tus.PlayStation.<Gamepad>/start"] = "Options",
        ["tus.Nintendo.<Gamepad>/buttonSouth"] = "B",
        ["tus.Nintendo.<Gamepad>/buttonEast"] = "A",
        ["tus.Nintendo.<Gamepad>/buttonWest"] = "Y",
        ["tus.Nintendo.<Gamepad>/buttonNorth"] = "X",
        ["tus.Nintendo.<Gamepad>/leftShoulder"] = "L",
        ["tus.Nintendo.<Gamepad>/rightShoulder"] = "R",
        ["tus.Nintendo.<Gamepad>/leftTrigger"] = "ZL",
        ["tus.Nintendo.<Gamepad>/rightTrigger"] = "ZR",
        ["tus.Nintendo.<Gamepad>/leftStickPress"] = "Left Stick Press",
        ["tus.Nintendo.<Gamepad>/rightStickPress"] = "Right Stick Press",
        ["tus.Nintendo.<Gamepad>/select"] = "Minus",
        ["tus.Nintendo.<Gamepad>/start"] = "Plus",
    };

    public static string Al(string anahtar) => Bul(anahtar) ?? anahtar;
    public static string Bul(string anahtar) => ingilizce.TryGetValue(anahtar, out string metin) ? metin : null;
}

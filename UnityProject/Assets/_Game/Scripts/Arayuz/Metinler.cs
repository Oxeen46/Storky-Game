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
        ["anaMenu.yukleniyor"] = "Loading...",
        ["anaMenu.gamepad"] = "Gamepad Recommended",

        // How to Play (Safa, Oturum 29 ve 46): solda konular, sağda kısa satırlar. Satırlar \n ile ayrılır.
        // "{Zipla}|yazı": tuş simgesi ve yanında yazı. Tuş adları: Tuslar.Islem ya da yon, bakis, harita, hata (AyarlarMenusu.TusAdlari)
        ["nasil.sayi"] = "9",
        ["nasil.0.baslik"] = "Controls",
        ["nasil.0.satirlar"] = "{yon}|Walk, steer, nose up and down\n{bakis}|Look around\n{Zipla}|Jump, take off, flap\n{Kos}|Run, boost\n{Fren}|Brake\n{RollSol}{RollSag}|Tilt sideways\n{Etkilesim}|Open doors, interact\n{KameraArkaya}|Camera behind the stork",
        ["nasil.1.baslik"] = "Flying",
        ["nasil.1.satirlar"] = "{Zipla}|Jump. Hold to jump higher.\n{Zipla}{Zipla}|Press again in the air to take off.\n{Kos}{Zipla}|Take off while running to start fast.\n{Zipla}|Flap to climb.\n{RollSol}{RollSag}|Tilt to slip through narrow gaps and turn sharply.",
        ["nasil.2.baslik"] = "Stamina",
        ["nasil.2.satirlar"] = "The wheel next to the stork is your wing power.\nFlapping and boosting use it.\nGliding refills it slowly. On the ground it is full in 2 seconds.\nYellow: running low. Red: almost empty.\nFlashing red: not enough for that move.",
        ["nasil.3.baslik"] = "Low Flight",
        ["nasil.3.satirlar"] = "Fly fast, very close to the ground or water.\nGolden arrows appear: stamina refills 3 times faster.\nDo not touch the ground at this speed. That is a crash.",
        ["nasil.4.baslik"] = "Thermals",
        ["nasil.4.satirlar"] = "White wind lines spiraling upward are thermals.\nFly into one to rise without using stamina.",
        ["nasil.5.baslik"] = "Landing",
        ["nasil.5.satirlar"] = "{Fren}|Slow down before you touch down.\n{Zipla}|Open your wings while falling.\nYou can land on roofs, chimneys, walls and poles.\nYou cannot land on water, moving things or characters.",
        ["nasil.6.baslik"] = "Crashing",
        ["nasil.6.satirlar"] = "Touching down too fast.\nHitting a wall head-on at speed.\nFalling from high up without opening your wings.\nFalling into water.\nAfter a crash you return to your last save point.",
        ["nasil.7.baslik"] = "Saving",
        ["nasil.7.satirlar"] = "The game saves by itself.\nIn the air: every 10 seconds, over land only.\nOn the ground: when you stand still for 1 second.\nThere are 4 save slots. Pick one from Play in the main menu.",
        ["nasil.8.baslik"] = "Map",
        ["nasil.8.satirlar"] = "{harita}|Open the map. In this test version you can teleport from it.\n{hata}|Report a problem (test version).\nReports go to the HataNotlari folder next to the game.",

        // Kayıt yuvaları
        ["yuva.baslik"] = "Choose a Save",
        ["yuva.yeni"] = "New Game",
        ["yuva.yer"] = "Save {0}",
        ["yuva.saat"] = "{0} h {1} min",
        ["yuva.dakika"] = "{0} min",
        ["yuva.sil"] = "Delete",
        ["yuva.vazgec"] = "Cancel",
        ["yuva.silBaslik"] = "Delete this save?",
        ["yuva.silUyari"] = "This cannot be undone.",
        ["yuva.bilgiGamepad"] = "{buttonSouth}: Select      {buttonWest}: Delete      {buttonEast}: Back",
        ["yuva.bilgiKlavye"] = "Enter: Select      Delete: Delete save      Esc: Back",

        // Çizgi roman (docs/ANLATIM.md): cr.<bölüm>.<sıra>
        ["cr.ipucuGamepad"] = "{buttonSouth}: Next      Hold {buttonEast}: Skip",
        ["cr.ipucuKlavye"] = "Space: Next      Hold Esc: Skip",
        ["cr.sablon.anlatici"] = "Caption box: the narrator speaks here.",
        ["cr.sablon.konusma"] = "This is a speech balloon.",
        ["cr.sablon.cevap"] = "And this is the reply. Longer lines wrap by themselves.",
        ["cr.sablon.bagirma"] = "Shouting!",
        ["cr.sablon.ses"] = "Bang!",
        ["cr.sablon.sayfa2"] = "Second page.",
        ["cr.sablon.canli"] = "Press once more to step into the game.",
        ["cr.acilis.1"] = "Bedtime in Villamar.",
        ["cr.acilis.2"] = "Mama... where did I come from?",
        ["cr.acilis.3"] = "The storks brought you, sweetheart. Now sleep.",
        ["cr.acilis.4"] = "Every grown-up thinks it's just a bedtime story.",
        ["cr.acilis.4ses"] = "Zzz...",
        ["cr.acilis.5"] = "It isn't.",
        ["cr.acilis.6"] = "StorkWorks\n<size=45%>Baby Production Plant</size>",
        ["cr.m1.1"] = "Hey there, you must be the new guy. Come on, I'll show you around.",
        ["cr.m1.2"] = "Anyway, darling, I'm Janice. I work in Feather Resources.",
        ["cr.m1.3"] = "If you do your job well, we won't have to see much of each other.",
        ["cr.m1.4ses"] = "Flap!",
        ["cr.m1.5"] = "Although you look like a sweetheart, so I don't know.",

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
        ["tus.sagCubuk"] = "Right Stick",
        ["tus.asagi"] = "D-pad Down",
        ["tus.fare"] = "Mouse",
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

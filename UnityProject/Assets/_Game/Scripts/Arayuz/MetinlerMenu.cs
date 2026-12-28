using System.Collections.Generic;

// Duraklatma ekranı, ayarlar sayfası ve ana menünün yeni metinleri (Metinler.Bul buraya da bakar)
public static class MetinlerMenu
{
    public static readonly Dictionary<string, string> Tablo = new Dictionary<string, string>
    {
        // Duraklatma ekranı
        ["menu.ayarlar"] = "Settings",
        ["menu.tur.ana"] = "Main Story",
        ["menu.bosGunMetin"] = "Nothing on your plate. Fly around and see who needs a stork.",
        ["menu.takipJanice"] = "Track Janice",
        ["menu.yanBaslik"] = "Side Quests",
        ["menu.yanBos"] = "No side quests yet. Look for ? and ! around the islands, or check the job board.",

        // Tuş ipuçları (TusluYazi)
        ["menu.yanIpucuKol"] = "{buttonSouth} Details      {buttonNorth} Track",
        ["menu.yanIpucuKlavye"] = "{key:enter} Details      {key:t} Track",
        ["menu.altIpucuKol"] = "{buttonSouth} Select      {buttonEast} Back",
        ["menu.altIpucuKlavye"] = "{key:enter} Select      {key:escape} Back",
        ["yuva.bilgiGamepad"] = "{buttonSouth} Select      {buttonWest} Delete      {buttonEast} Back",
        ["yuva.bilgiKlavye"] = "{key:enter} Select      {key:delete} Delete save      {key:escape} Back",
        ["tus.kisa.enter"] = "Enter",
        ["tus.kisa.escape"] = "Esc",
        ["tus.kisa.delete"] = "Del",
        ["tus.kisa.t"] = "T",

        // Ayarlar sayfası
        ["ayar.grup.grafik"] = "Graphics",
        ["ayar.grup.tuslar"] = "Controls",
        ["grafik.fpsAyrinti"] = "Counter Details",

        // Ayar açıklamaları ve önerileri (ayar.aciklama.<kimlik>, ayar.oneri.<kimlik>)
        ["ayar.aciklama.vsync"] = "Matches the frame rate to your screen, so the picture does not tear.",
        ["ayar.oneri.vsync"] = "Keep it On unless the controls feel sluggish.",
        ["ayar.aciklama.fps"] = "Limits how many frames the game draws each second. It only works when VSync is Off.",
        ["ayar.oneri.fps"] = "Use your screen's refresh rate, for example 60 or 144. A lower limit keeps your computer cooler.",
        ["ayar.aciklama.fpsSayac"] = "Shows the frames per second on the screen while you play.",
        ["ayar.oneri.fpsSayac"] = "Leave it Off unless you are checking performance.",
        ["ayar.aciklama.fpsAyrinti"] = "Adds the slowest frames, frame times and hitches to the FPS counter.",
        ["ayar.oneri.fpsAyrinti"] = "Handy when you report a performance problem.",
        ["ayar.aciklama.sifirla"] = "Resets every key and button to its default.",

        // Tuş işlemlerinin açıklamaları
        ["ayar.aciklama.islem.Ileri"] = "Walks forward on the ground. In the air it points the nose down.",
        ["ayar.oneri.islem.Ileri"] = "On a gamepad this is always the left stick.",
        ["ayar.aciklama.islem.Geri"] = "Walks backward on the ground. In the air it pulls the nose up.",
        ["ayar.oneri.islem.Geri"] = "On a gamepad this is always the left stick.",
        ["ayar.aciklama.islem.Sol"] = "Steers Storky to the left, on the ground and in the air.",
        ["ayar.oneri.islem.Sol"] = "On a gamepad this is always the left stick.",
        ["ayar.aciklama.islem.Sag"] = "Steers Storky to the right, on the ground and in the air.",
        ["ayar.oneri.islem.Sag"] = "On a gamepad this is always the left stick.",
        ["ayar.aciklama.islem.Zipla"] = "Jumps from the ground. Press again in the air to take off, then flap to climb.",
        ["ayar.oneri.islem.Zipla"] = "Hold it on the ground to jump higher.",
        ["ayar.aciklama.islem.Kos"] = "Runs on the ground and boosts in the air. It uses wing power.",
        ["ayar.aciklama.islem.Fren"] = "Slows Storky down.",
        ["ayar.oneri.islem.Fren"] = "Use it just before you land.",
        ["ayar.aciklama.islem.RollSol"] = "Tilts Storky to the left in the air, for narrow gaps and sharp turns.",
        ["ayar.aciklama.islem.RollSag"] = "Tilts Storky to the right in the air, for narrow gaps and sharp turns.",
        ["ayar.aciklama.islem.Etkilesim"] = "Opens doors, talks to people and picks things up.",
        ["ayar.aciklama.islem.KameraArkaya"] = "Swings the camera back behind Storky.",
    };
}

using System.Collections.Generic;

// Görev kartları, pano ve görev listesinin metinleri (Metinler.Bul buraya da bakar)
public static class MetinlerKart
{
    public static readonly Dictionary<string, string> Tablo = new Dictionary<string, string>
    {
        // Kartların ortak yazıları
        ["kart.devam"] = "Continue",
        ["kart.blok.ne"] = "What happened",
        ["kart.blok.yap"] = "What to do",
        ["kart.blok.kural"] = "Good to know",

        // Görev bitti ve görev kaybedildi
        ["tamam.ana"] = "MISSION COMPLETE",
        ["tamam.yan"] = "SIDE QUEST COMPLETE",
        ["kayip.baslik"] = "MISSION FAILED",
        ["kayip.yanBaslik"] = "SIDE QUEST FAILED",
        ["kayip.tekrar"] = "Try Again",
        ["kayip.vazgec"] = "Give Up",

        // Biten hikâyede son görevi yeniden oynama
        ["tekrar.metin"] = "Fly the big delivery one more time?",
        ["tekrar.evet"] = "Let's go",
        ["tekrar.hayir"] = "Not now",

        // Yan görev
        ["kart.yan.tur"] = "{0} · {1}",
        ["kart.yan.git"] = "Let's go",
        ["kart.yan.sonra"] = "Not now",
        ["yan.ust"] = "Side Quest",
        ["yan.alindi"] = "Job taken",
        ["yan.alindi.ne"] = "Go and talk to whoever asked",

        // Görev bildirimi ve takip edilen işin hedef yazısı
        ["gorev.ust"] = "Mission",
        ["gorev.janice"] = "Talk to Janice",

        // Teslimat sonrası dönüş sorusu
        ["don.baslik"] = "Head back to report?",
        ["don.metin"] = "Skip the flight and go straight to the factory?",
        ["don.evet"] = "Go back now",
        ["don.hayir"] = "I'll fly",

        // Pano
        ["pano.panosu"] = "Job board",
        ["kart.pano.al"] = "Take the job",
        ["kart.pano.geri"] = "Back",
        ["kart.pano.kapat"] = "Close",
        ["kart.pano.bos"] = "Nothing on the board today.",

        // Mini oyun
        ["kart.mini.etiket"] = "MINI GAME",
        ["kart.mini.oyna"] = "Play",
        ["kart.mini.sonra"] = "Not now",
        ["kart.mini.tekrar"] = "Play again",
        ["kart.mini.bitti"] = "Done",
        ["kart.mini.rekor"] = "Best: {0}",
        ["kart.mini.rekorYok"] = "No best score yet",
        ["kart.mini.yeniRekor"] = "NEW RECORD",
        ["kart.mini.madalyalar"] = "Medals",
        ["kart.mini.madalya.0"] = "No medal yet",
        ["kart.mini.madalya.1"] = "Bronze",
        ["kart.mini.madalya.2"] = "Silver",
        ["kart.mini.madalya.3"] = "Gold",
        ["kart.mini.birim.0"] = "points",
        ["kart.mini.birim.1"] = "metres",
        ["kart.mini.birim.2"] = "apples",
        ["kart.mini.birim.3"] = "goals",

        // Son kartı
        ["kart.son.etiket"] = "YOUR ENDING",
        ["kart.son.yan"] = "Side Quests {0} / {1}",
        ["kart.son.aralik.1"] = "0–4",
        ["kart.son.aralik.2"] = "5–10",
        ["kart.son.aralik.3"] = "11–15",
        ["kart.son.aralik.4"] = "16",
        ["kart.son.bilinmiyor"] = "???",
        ["kart.son.sapka"] = "New hat: {0}",
        ["kart.son.not"] = "The Big Delivery can be played again from Janice.",

        // Duraklatma ekranı
        ["kart.menu.suren"] = "Current job",
        ["kart.menu.bosGun"] = "Free day",
        ["kart.menu.bosGunMetin"] = "Nothing on your plate. Fly around, or pick something from the list.",
        ["kart.menu.emzik"] = "Pacifiers {0} / {1}",
        ["kart.menu.yan"] = "Side Quests {0} / {1}",
        ["kart.menu.sapka"] = "Your hat",
        ["kart.menu.birak"] = "Give Up",
        ["kart.menu.bastan"] = "Restart Mission",
        ["kart.menu.bastanYan"] = "Restart Side Quest",
        ["kart.menu.bastanOnay"] = "Press again to restart",
        ["kart.menu.birakOnay"] = "Press again to give up",
        ["kart.menu.isler"] = "Jobs",
        ["kart.menu.bosListe"] = "No jobs yet.",
        ["kart.menu.takip"] = "Track",
        ["kart.menu.birakTakip"] = "Untrack",
        ["kart.menu.bitti"] = "All done",
        ["kart.menu.mesgul"] = "Finish your current job first",
        ["kart.menu.grup.0"] = "Story",
        ["kart.menu.grup.1"] = "Job board",
        ["kart.menu.grup.2"] = "Around the world",
        ["kart.menu.grup.3"] = "Islands",
        ["kart.menu.grup.4"] = "Mini games",

        // Görev listesinin alt yazıları
        ["liste.yeniden"] = "Story done. Janice can send you again.",
        ["liste.janice"] = "Talk to Janice to start",
        ["liste.konus"] = "Go and talk to them to start",
        ["liste.suruyor"] = "In progress",
        ["liste.rekor"] = "Best: {0}",

        // Şapkalar (0 kurye şapkası, 1-4 sonların şapkası)
        ["sapka.0"] = "Courier cap",
        ["sapka.1"] = "Monocle hat",
        ["sapka.2"] = "Golden feather hat",
        ["sapka.3"] = "Three-feather hat",
        ["sapka.4"] = "Paper stork hat",
    };
}

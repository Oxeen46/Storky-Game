using System.Collections.Generic;

// Bullseye ve Roll With It metinleri (Metinler.Bul buraya da bakar)
public static class MetinlerMini
{
    public static readonly Dictionary<string, string> Tablo = new Dictionary<string, string>
    {
        // Ortak
        ["mini.basla"] = "GO!",
        ["etkilesim.mini"] = "Play",

        // Bullseye
        ["mini.0.ad"] = "Bullseye",
        ["mini.0.yer"] = "Rookstone Fort",
        ["mini.0.ne"] = "Land dead center on giant dart boards. You have 90 seconds.",
        ["mini.0.kural"] = "Fly to the glowing board and land on it. Walking in doesn't count.\n"
            + "Your first touch scores: 10, 25, or 50 in the middle.\n"
            + "A new board lights up right away. Boards shrink, then start to drift.\n"
            + "Crash: no points, 3 seconds lost. Brake too early and the clock eats you.",
        ["mini.0.madalya"] = "Bronze 150 · Silver 250 · Gold 350",
        ["mini.0.soz.0"] = "Aim for the middle! It's the tiny part. The really tiny part.",
        ["mini.0.soz.0.kim"] = "kisi.pip",
        ["mini.0.soz.1"] = "If only you landed on doorsteps like that.",
        ["mini.0.soz.1.kim"] = "kisi.janice",
        ["mini.0.soz.2"] = "I landed on a wall once. That counts too.",
        ["mini.0.soz.2.kim"] = "kisi.omar",
        ["mini.0.soz.3"] = "Bullseye. Bullseye again. Are you cheating?",
        ["mini.0.soz.3.kim"] = "kisi.pip",
        ["mini.0.hedef"] = "Land on the glowing board",
        ["mini.0.puan"] = "Score",
        ["mini.0.bitti"] = "TIME!",
        ["mini.0.yandi"] = "-3 s",
        ["mini.0.iska"] = "MISS",
        ["mini.0.yuru"] = "No walking in! Fly up and land on it.",
        ["mini.0.ipucu"] = "{Fren}|Brake just before you touch down",

        // Roll With It
        ["mini.1.ad"] = "Roll With It",
        ["mini.1.yer"] = "Twisty Canyon",
        ["mini.1.ne"] = "Three lanes. Air Roll left or right to dodge whatever is coming.",
        ["mini.1.kural"] = "Storky flies by himself, always at the same height.\n"
            + "Air Roll left or right to slide one lane over.\n"
            + "You keep getting faster. One lane is always open.\n"
            + "One crash ends the run. Your distance is your score.",
        ["mini.1.madalya"] = "Bronze 500 m · Silver 1,200 m · Gold 2,500 m",
        ["mini.1.soz.0"] = "Rocks don't move. You do. That's the whole trick!",
        ["mini.1.soz.0.kim"] = "kisi.pip",
        ["mini.1.soz.1"] = "Five hundred meters without a crash. A company record.",
        ["mini.1.soz.1.kim"] = "kisi.janice",
        ["mini.1.soz.2"] = "I always pick the lane with the rock in it.",
        ["mini.1.soz.2.kim"] = "kisi.omar",
        ["mini.1.soz.3"] = "You ran out of canyon! Where did you even go?",
        ["mini.1.soz.3.kim"] = "kisi.pip",
        ["mini.1.hedef"] = "Dodge! One lane is always open",
        ["mini.1.mesafe"] = "Distance",
        ["mini.1.metre"] = "{0} m",
        ["mini.1.carpti"] = "{0} m!",
        ["mini.1.ipucu"] = "{RollSol}{RollSag}|Roll to change lanes",
    };
}

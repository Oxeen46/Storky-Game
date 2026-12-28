using System.Collections.Generic;

// Bullseye ve Roll With It metinleri (Metinler.Bul buraya da bakar)
public static class MetinlerMini
{
    public static readonly Dictionary<string, string> Tablo = new Dictionary<string, string>
    {
        // Ortak
        ["mini.basla"] = "GO!",
        ["mini.iptal.ust"] = "Mini game",
        ["mini.iptal"] = "Cancelled. You flew too far away",
        ["pip.seslen"] = "Hey! Tall guy! Over here!",
        ["pip.1"] = "You're the new courier, right? I'm Pip. I run the games.",
        ["pip.2"] = "What games?",
        ["pip.3"] = "Four of them, one on each little island. Look for my flags on the map: darts, a canyon, a snake and a ball. Beat my scores and you get a medal.",
        ["pip.4"] = "Who holds the records now?",
        ["pip.5"] = "...Mine. All of them. I'm very good when nobody's watching.",
        ["pip.sonra"] = "Four flags, four islands! Go on, I'll meet you there.",
        ["mini.0.p1"] = "Bullseye! See the giant dart boards? You're the dart.",
        ["mini.0.p2"] = "Fly to the glowing board and land on it. The closer to the middle, the more points. The boards get smaller as you go.",
        ["mini.0.p3"] = "And if I miss?",
        ["mini.0.p4"] = "You lose three seconds. You've got ninety. Off you go, dart!",
        ["mini.1.p1"] = "Roll With It! One canyon, round and round, faster and faster.",
        ["mini.1.p2"] = "Steer past the rocks and stay between the flag lines. Tilt too, if you need to turn harder. You can't go up or down.",
        ["mini.1.p3"] = "How does it end?",
        ["mini.1.p4"] = "With a rock, usually. The farther you get, the better.",
        ["mini.2.p1"] = "Ribbon Snake! Grab the apples. Every apple makes your ribbon longer.",
        ["mini.2.p2"] = "Don't touch the ribbon and stay inside the square. A golden apple is worth three, but it's gone in four seconds.",
        ["mini.2.p3"] = "Can I go faster?",
        ["mini.2.p4"] = "Sure! Everybody does. Right before they crash.",
        ["mini.3.p1"] = "Big Kick! Ten penalties. That beach ball, that very wide goal, and a wooden keeper on wheels.",
        ["mini.3.p2"] = "Run, take off and hit the ball with your whole body. One touch per kick. The faster you hit it, the more goals it's worth.",
        ["mini.3.p3"] = "With my whole body?",
        ["mini.3.p4"] = "Well, you don't have a foot for it. Look at those legs.",

        // Bullseye
        ["mini.0.ad"] = "Bullseye",
        ["mini.0.yer"] = "Rookstone Fort",
        ["mini.0.ne"] = "Land dead center on giant dart boards. You have 90 seconds.",
        ["mini.0.kural"] = "Fly to the glowing board and land on it. Walking in doesn't count.\n"
            + "Your first touch scores: 10, 25, or 50 in the middle.\n"
            + "Three hits in, the boards start shrinking. Seven in, they drift too.\n"
            + "Miss the board or crash: 3 seconds gone. Roofs are not boards.",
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
        ["mini.0.yandi"] = "MISS -{0} s",
        ["mini.0.yuru"] = "No walking in! Fly up and land on it.",
        ["mini.0.ipucu"] = "{Fren}|Brake just before you touch down",

        // Roll With It
        ["mini.1.ad"] = "Roll With It",
        ["mini.1.yer"] = "Twisty Canyon",
        ["mini.1.ne"] = "Race through the canyon ring and dodge everything in it.",
        ["mini.1.kural"] = "Your height stays the same. Steer left and right as usual.\n"
            + "You keep getting faster, and there is more and more in your way.\n"
            + "Hit something or cross the flag line and the run is over. Your distance is your score.",
        ["mini.1.madalya"] = "Bronze 500 m · Silver 1,200 m · Gold 2,500 m",
        ["mini.1.soz.0"] = "Rocks don't move. You do. That's the whole trick!",
        ["mini.1.soz.0.kim"] = "kisi.pip",
        ["mini.1.soz.1"] = "Five hundred meters without a crash. A company record.",
        ["mini.1.soz.1.kim"] = "kisi.janice",
        ["mini.1.soz.2"] = "I always pick the side with the rock in it.",
        ["mini.1.soz.2.kim"] = "kisi.omar",
        ["mini.1.soz.3"] = "You ran out of canyon! Where did you even go?",
        ["mini.1.soz.3.kim"] = "kisi.pip",
        ["mini.1.hedef"] = "Stay between the flag lines and dodge",
        ["mini.1.mesafe"] = "Distance",
        ["mini.1.metre"] = "{0} m",
        ["mini.1.carpti"] = "Crash! {0} m",
        ["mini.1.disari"] = "Out of the course! {0} m",
        ["mini.1.tur"] = "Lap {0}",
        ["mini.1.kenar"] = "Too close to the flag line!",
        ["mini.1.ters"] = "Wrong way!",
        ["mini.1.ipucu"] = "{yon}|Steer\n{RollSol}{RollSag}|Tilt and steer for a sharp turn",
    };
}

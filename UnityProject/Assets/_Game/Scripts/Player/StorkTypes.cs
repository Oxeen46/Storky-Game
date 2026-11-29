using UnityEngine;

namespace Storky.Player
{
    // Sözleşme tipleri: girdi okuyucu, modeller ve denetleyici arasındaki ortak yapılar

    /// <summary>Havada okunan girdi. Tetikler dijitaldir.</summary>
    public struct FlightInput
    {
        public Vector2 stick;      // Move: x = dönüş, y = pitch (geri = +1 = burun yukarı)
        public bool flapPressed;   // A, bu karede basıldı (kenar)
        public bool thrust;        // R2 basılı
        public bool brake;         // L2 basılı
        public bool rollLeft;      // L1 basılı
        public bool rollRight;     // R1 basılı
    }

    /// <summary>Yerde okunan girdi.</summary>
    public struct GroundInput
    {
        public Vector2 move;       // sol çubuk / WASD (kameraya göre yorumlama denetleyicide)
        public bool run;           // R2
        public bool jumpPressed;   // A, bu karede basıldı (kenar)
        public bool interactPressed; // □ / F, bu karede basıldı
    }

    /// <summary>Uçuş modeline her adım verilen çevre bilgisi.</summary>
    public struct FlightEnvironment
    {
        public float waterHeight;      // su seviyesi (şimdilik 0)
        public float heightAboveSurface; // altındaki yüzeye mesafe (m); yüzey yoksa +Infinity
        public bool groundEffectSurface; // 2 m içinde su ya da uygun katı yüzey var
        public float thermalLift;      // m/s, h += lift*dt ile uygulanır (termik dışında 0)
        public bool inThermal;
    }
}

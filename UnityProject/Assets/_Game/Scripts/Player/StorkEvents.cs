using System;
using UnityEngine;

namespace Storky.Player
{
    /// <summary>Ses ve efekt kancaları için statik olaylar.</summary>
    public static class StorkEvents
    {
        // Olaylar

        public static event Action Flap;
        public static event Action WaterScrape;
        public static event Action Crash;
        public static event Action LowStamina;
        public static event Action Respawn;

        // Tetikleyiciler

        public static void RaiseFlap() { Flap?.Invoke(); }
        public static void RaiseWaterScrape() { WaterScrape?.Invoke(); }
        public static void RaiseCrash() { Crash?.Invoke(); }
        public static void RaiseLowStamina() { LowStamina?.Invoke(); }
        public static void RaiseRespawn() { Respawn?.Invoke(); }

        // Temizlik (domain reload kapalıyken eski abonelikler kalmasın)

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Reset()
        {
            Flap = null;
            WaterScrape = null;
            Crash = null;
            LowStamina = null;
            Respawn = null;
        }
    }
}

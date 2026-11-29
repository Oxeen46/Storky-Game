using System;
using UnityEngine;

namespace Storky.Player
{
    /// <summary>
    /// Kamera ayarları (docs/TEKNIK_TASARIM.md bölüm 9 ve 12). Saf veri; ayarlar menüsü yazar,
    /// StorkCameraRig.Apply okur. JSON ile kaydedilebilir.
    /// </summary>
    [Serializable]
    public sealed class CameraSettings
    {
        // Varsayılanlar
        public const float DefaultDistance = 3.6f;
        public const float DefaultHeight = 1.75f;
        public const float DefaultSpeedPullback = 5f;
        public const float DefaultFlightRollMax = 22.5f;

        // Ayarlar (menü aralıkları: mesafe 0-10, yükseklik 0-10, hızla uzaklaşma 0-10, yatış 0-45)
        public float distance = DefaultDistance;
        public float height = DefaultHeight;
        public float speedPullback = DefaultSpeedPullback;
        public float flightRollMax = DefaultFlightRollMax;
        public bool invertY;

        // Yardımcılar
        /// <summary>Değerleri izinli aralığa çeker.</summary>
        public void Clamp()
        {
            distance = Mathf.Clamp(distance, 0f, 10f);
            height = Mathf.Clamp(height, 0f, 10f);
            speedPullback = Mathf.Clamp(speedPullback, 0f, 10f);
            flightRollMax = Mathf.Clamp(flightRollMax, 0f, 45f);
        }

        /// <summary>Varsayılan değerlere döner.</summary>
        public void ResetToDefaults()
        {
            distance = DefaultDistance;
            height = DefaultHeight;
            speedPullback = DefaultSpeedPullback;
            flightRollMax = DefaultFlightRollMax;
            invertY = false;
        }

        /// <summary>Hızla en fazla ek mesafe (metre): ayar 5 iken 1 m, ölçekli.</summary>
        public float MaxSpeedPullbackMeters
        {
            get { return speedPullback / 5f; }
        }
    }
}

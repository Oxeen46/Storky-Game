using UnityEngine;

namespace Storky.Player
{
    /// <summary>
    /// Oyuncu leyleğinin bütün sayısal değerleri (docs/TEKNIK_TASARIM.md bölüm 13).
    /// Kodda sabit sayı yoktur; Safa Play testinde bu asset üzerinden ayarlar.
    /// </summary>
    [CreateAssetMenu(fileName = "StorkTuning", menuName = "Storky/Stork Tuning")]
    public sealed class StorkTuning : ScriptableObject
    {
        // Genel
        [Header("Genel")]
        public float gravity = 9.81f;

        // Hız sınırları ve süzülme
        [Header("Hız")]
        public float glideSpeed = 13f;
        public float maxSpeed = 25f;
        public float thrustMaxSpeed = 18f;
        public float thrustAccel = 2f;
        public float brakeDecel = 5f;
        public float parachuteSpeed = 6f;
        public float lowSpeedRegime = 2f;        // bu hızın altında dikey çöküş rejimi

        // Stall
        [Header("Stall")]
        public float stallSpeed = 6f;
        public float stallRecoverSpeed = 10f;
        public float stallPitch = -35f;

        // Pitch kontrolü
        [Header("Pitch")]
        public float lowSpeedControlThreshold = 9f;
        public float lowSpeedControlScale = 0.6f;
        public float pitchRate = 60f;
        public float maxPitchUp = 45f;
        public float maxPitchDown = 60f;
        public float autoGlideGain = 2.5f;       // k_auto, derece / (m/s)
        public float autoGlideLimit = 15f;

        // Air Roll ve dönüş
        [Header("Roll ve dönüş")]
        public float rollRate = 180f;
        public float maxRoll = 45f;
        public float rollMagnetThreshold = 5f;
        public float rollMagnetDelay = 1f;
        public float rollMagnetDuration = 0.3f;
        public float rollTurnRate = 90f;
        public float stickTurnRate = 45f;
        public float maxTurnRate = 90f;

        // Kanat çırpma
        [Header("Kanat çırpma")]
        public float flapHeight = 4f;
        public float flapDuration = 0.9f;
        public float flapForceStart = 0.2f;
        public float flapForceEnd = 0.47f;
        public float flapCeilingStart = 120f;
        public float flapCeilingZero = 150f;
        public float flapStaminaCost = 7f;

        // İleri itme
        [Header("İleri itme")]
        public float thrustStaminaPerSecond = 5f;

        // Yer etkisi
        [Header("Yer etkisi")]
        public float groundEffectHeight = 2f;
        public float groundEffectLossReduction = 0.6f;
        public float groundEffectNormalY = 0.95f;

        // Kalkış
        [Header("Kalkış")]
        public float takeoffHeight = 6f;
        public float takeoffSpeed = 9f;
        public float takeoffRunHeight = 4f;
        public float takeoffRunSpeed = 12f;
        public float takeoffDuration = 0.6f;
        public float jumpVelocity = 3.5f;
        public float jumpStartDuration = 0.1f;
        public float wingOpenDuration = 0.4f;
        public float wingOpenMinSpeed = 8f;

        // Yerde hareket
        [Header("Yer")]
        public float walkSpeed = 1.2f;
        public float runSpeed = 4f;
        public float groundAccel = 8f;
        public float groundTurnRate = 540f;
        public float walkClipSpeed = 0.518f;
        public float runClipSpeed = 1.851f;
        public float idleVariantDelay = 8f;
        public float interactRange = 1.5f;

        // Stamina
        [Header("Stamina")]
        public float staminaMax = 120f;
        public float staminaLandedRegen = 60f;
        public float staminaGlideRegen = 0.5f;
        public float staminaThermalRegen = 20f;
        public float staminaLowFraction = 0.25f;

        // Başarısızlık
        [Header("Başarısızlık")]
        public float crashSpeed = 10f;
        public float wallImpactNormalSpeed = 6f;
        public float landableNormalY = 0.8f;
        public float skimMaxAngle = 20f;
        public float skimMinSpeed = 10f;
        public float skimSpeedLoss = 1f / 3f;
        public float skimDuration = 0.4f;
        public float skimLift = 0.3f;
        public float crashDuration = 1f;
        public float checkpointStillTime = 1f;
        public float fadeDuration = 0.5f;

        // Termik
        [Header("Termik")]
        public float thermalLiftCenter = 5f;
        public float thermalLiftEdge = 3f;
        public float thermalFadeHeight = 10f;
        public float thermalDefaultHeight = 50f;

        // Harita sınırı
        [Header("Harita sınırı")]
        public float boundsPushTurnRate = 20f;
        public Vector2 worldBoundsCenter = Vector2.zero;
        public Vector2 worldBoundsSize = new Vector2(3000f, 3000f);

        // Alçalma eğrisi s(V): düz diziler, doğrusal ara değer
        [Header("Alçalma eğrisi s(V)")]
        public float[] descentSpeeds = { 0f, 6f, 9f, 12f, 14f, 18f, 25f };
        public float[] descentValues = { 3f, 2f, 1.4f, 1f, 1.2f, 1.5f, 2.5f };

        /// <summary>Hıza göre alçalma kaybı s(V) (m/s), doğrusal ara değer; uçlarda sabit.</summary>
        public float SinkRate(float speed)
        {
            int count = Mathf.Min(descentSpeeds.Length, descentValues.Length);
            if (count == 0) return 0f;
            if (speed <= descentSpeeds[0]) return descentValues[0];
            for (int i = 1; i < count; i++)
            {
                if (speed <= descentSpeeds[i])
                {
                    float t = Mathf.InverseLerp(descentSpeeds[i - 1], descentSpeeds[i], speed);
                    return Mathf.Lerp(descentValues[i - 1], descentValues[i], t);
                }
            }
            return descentValues[count - 1];
        }

        /// <summary>Testler için varsayılan değerlerle bellek içi örnek üretir.</summary>
        public static StorkTuning CreateDefault()
        {
            return CreateInstance<StorkTuning>();
        }
    }
}

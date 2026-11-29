using UnityEngine;

namespace Storky.Player
{
    /// <summary>Temas sonucu (docs/TEKNIK_TASARIM.md bölüm 8).</summary>
    public enum CrashOutcome
    {
        None,       // temas yok ya da yüzeyden uzaklaşıyor
        Landing,    // normal iniş
        Crash,      // sert yere değme: kapaklanma animasyonu, sonra yanma
        Scrape,     // duvar sıyırma: kayarak devam
        WaterSkim,  // suya sığ giriş: sekme
        Burn        // anında yanma (duvar, suya düşme)
    }

    /// <summary>Temas kuralları. Saf fonksiyonlar, durum tutmaz.</summary>
    public static class CrashRules
    {
        // Girdi: hız vektörü, yüzey normali, su mu. Giriş açısı hız ve normalden hesaplanır.
        public static CrashOutcome Evaluate(StorkTuning tuning, Vector3 velocity, Vector3 surfaceNormal, bool isWater)
        {
            return Evaluate(tuning, velocity, surfaceNormal, isWater, EntryAngleDeg(velocity, surfaceNormal));
        }

        // Su girişi açısı dışarıdan verilirse (denetleyici kendi hesapladıysa) onu kullanır.
        public static CrashOutcome Evaluate(StorkTuning tuning, Vector3 velocity, Vector3 surfaceNormal, bool isWater, float entryAngleDeg)
        {
            Vector3 normal = surfaceNormal.sqrMagnitude > 0.0001f ? surfaceNormal.normalized : Vector3.up;
            float speed = velocity.magnitude;
            float intoSurface = -Vector3.Dot(velocity, normal);

            if (intoSurface <= 0f) return CrashOutcome.None;

            // Su
            if (isWater)
            {
                bool skim = entryAngleDeg < tuning.skimMaxAngle && speed > tuning.skimMinSpeed;
                return skim ? CrashOutcome.WaterSkim : CrashOutcome.Burn;
            }

            // Yer: normali yukarıya yakın yüzey
            if (normal.y > tuning.landableNormalY)
            {
                return speed < tuning.crashSpeed ? CrashOutcome.Landing : CrashOutcome.Crash;
            }

            // Duvar ve diğer eğimli yüzeyler: normale düşen bileşen
            return intoSurface >= tuning.wallImpactNormalSpeed ? CrashOutcome.Burn : CrashOutcome.Scrape;
        }

        // Hız vektörünün yüzey düzlemiyle yaptığı açı (derece). 0 = yüzeye paralel, 90 = dik.
        public static float EntryAngleDeg(Vector3 velocity, Vector3 surfaceNormal)
        {
            float speed = velocity.magnitude;
            if (speed < 0.0001f || surfaceNormal.sqrMagnitude < 0.0001f) return 90f;
            float sine = Mathf.Abs(Vector3.Dot(velocity, surfaceNormal.normalized)) / speed;
            return Mathf.Asin(Mathf.Clamp01(sine)) * Mathf.Rad2Deg;
        }

        /// <summary>Sonuç yanmaya (yeniden doğmaya) götürür mü.</summary>
        public static bool LeadsToBurn(CrashOutcome outcome)
        {
            return outcome == CrashOutcome.Crash || outcome == CrashOutcome.Burn;
        }
    }
}

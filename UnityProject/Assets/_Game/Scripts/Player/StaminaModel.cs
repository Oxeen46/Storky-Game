using System;
using UnityEngine;

namespace Storky.Player
{
    /// <summary>Dolum kaynağı: stamina o karede nasıl dolacak.</summary>
    public enum StaminaRegen
    {
        None,
        Gliding,
        Landed,
        Thermal
    }

    /// <summary>Stamina havuzu: harcama ve dolum. Saf C#, birim testlenebilir.</summary>
    public sealed class StaminaModel
    {
        // Bağımlılık
        private readonly StorkTuning tuning;

        // Durum
        private bool lowReported;

        public float Value { get; private set; }
        public float Max => tuning.staminaMax;
        public float Fraction => Max > 0f ? Value / Max : 0f;
        public bool IsLow => Fraction < tuning.staminaLowFraction;

        // Olaylar
        public event Action LowStamina;

        public StaminaModel(StorkTuning tuning)
        {
            this.tuning = tuning;
            Value = tuning.staminaMax;
        }

        // Harcama

        /// <summary>Tek seferlik harcama (kanat vuruşu). Yetmezse hiçbir şey düşmez ve false döner.</summary>
        public bool TrySpend(float amount)
        {
            if (Value < amount) return false;
            Value -= amount;
            CheckLow();
            return true;
        }

        /// <summary>Sürekli harcama (R2). Eldeki kadarını düşer, gerçekten düşülen miktarı döner.</summary>
        public float Drain(float amount)
        {
            float spent = Mathf.Min(amount, Value);
            Value -= spent;
            CheckLow();
            return spent;
        }

        // Dolum

        /// <summary>Seçilen kaynağa göre dt kadar doldurur.</summary>
        public void Regenerate(float dt, StaminaRegen source)
        {
            float rate = 0f;
            switch (source)
            {
                case StaminaRegen.Gliding: rate = tuning.staminaGlideRegen; break;
                case StaminaRegen.Landed: rate = tuning.staminaLandedRegen; break;
                case StaminaRegen.Thermal: rate = tuning.staminaThermalRegen; break;
            }

            Value = Mathf.Min(Max, Value + rate * dt);
            if (!IsLow) lowReported = false;
        }

        /// <summary>Havuzu tamamen doldurur (yeniden doğma).</summary>
        public void Refill()
        {
            Value = Max;
            lowReported = false;
        }

        /// <summary>Testler ve yükleme için değeri doğrudan ayarlar.</summary>
        public void SetValue(float value)
        {
            Value = Mathf.Clamp(value, 0f, Max);
            lowReported = IsLow;
        }

        // Düşük uyarı: eşiğin altına inerken bir kez tetiklenir

        private void CheckLow()
        {
            if (IsLow && !lowReported)
            {
                lowReported = true;
                LowStamina?.Invoke();
            }
        }
    }
}

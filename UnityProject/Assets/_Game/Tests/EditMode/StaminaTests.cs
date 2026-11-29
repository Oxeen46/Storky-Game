using NUnit.Framework;
using Storky.Player;
using UnityEngine;

namespace Storky.Tests
{
    /// <summary>StaminaModel EditMode testleri (TEKNIK_TASARIM bölüm 14, test 12).</summary>
    public class StaminaTests
    {
        private const float Dt = 1f / 60f;

        private StorkTuning tuning;
        private StaminaModel stamina;

        [SetUp]
        public void SetUp()
        {
            tuning = StorkTuning.CreateDefault();
            stamina = new StaminaModel(tuning);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(tuning);
        }

        private void Regen(float seconds, StaminaRegen source)
        {
            int steps = Mathf.RoundToInt(seconds / Dt);
            for (int i = 0; i < steps; i++) stamina.Regenerate(Dt, source);
        }

        [Test]
        public void StartsFull()
        {
            Assert.AreEqual(120f, stamina.Value, 0.0001f);
        }

        [Test]
        public void SpendReducesOnlyWhenAffordable()
        {
            Assert.IsTrue(stamina.TrySpend(7f));
            Assert.AreEqual(113f, stamina.Value, 0.0001f);

            stamina.SetValue(3f);
            Assert.IsFalse(stamina.TrySpend(7f));
            Assert.AreEqual(3f, stamina.Value, 0.0001f);
        }

        [Test]
        public void LandingRefillsInTwoSeconds()
        {
            stamina.SetValue(0f);
            Regen(2f, StaminaRegen.Landed);
            Assert.AreEqual(tuning.staminaMax, stamina.Value, 0.01f);
        }

        [Test]
        public void GlidingRefillsHalfPerSecond()
        {
            stamina.SetValue(50f);
            Regen(2f, StaminaRegen.Gliding);
            Assert.AreEqual(51f, stamina.Value, 0.02f);
        }

        [Test]
        public void ThermalRefillsTwentyPerSecond()
        {
            stamina.SetValue(10f);
            Regen(2f, StaminaRegen.Thermal);
            Assert.AreEqual(50f, stamina.Value, 0.1f);
        }

        [Test]
        public void NoneDoesNotRefillAndMaxIsRespected()
        {
            stamina.SetValue(10f);
            Regen(1f, StaminaRegen.None);
            Assert.AreEqual(10f, stamina.Value, 0.0001f);

            stamina.SetValue(119f);
            Regen(5f, StaminaRegen.Landed);
            Assert.AreEqual(tuning.staminaMax, stamina.Value, 0.0001f);
        }

        [Test]
        public void LowStaminaFiresOnceWhenCrossingQuarter()
        {
            int fired = 0;
            stamina.LowStamina += () => fired++;

            stamina.SetValue(31f);
            stamina.Drain(0.5f);
            Assert.AreEqual(0, fired);

            stamina.Drain(1f);            // 29,5 < 30
            Assert.AreEqual(1, fired);

            stamina.Drain(1f);
            Assert.AreEqual(1, fired, "eşiğin altında tekrar tetiklenmemeli");

            Regen(1f, StaminaRegen.Thermal);
            stamina.SetValue(31f);
            stamina.Drain(2f);
            Assert.AreEqual(2, fired);
        }

        [Test]
        public void DrainNeverGoesBelowZero()
        {
            stamina.SetValue(2f);
            float spent = stamina.Drain(5f);
            Assert.AreEqual(2f, spent, 0.0001f);
            Assert.AreEqual(0f, stamina.Value, 0.0001f);
        }
    }
}

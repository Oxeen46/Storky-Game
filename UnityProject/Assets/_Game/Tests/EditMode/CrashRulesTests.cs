using NUnit.Framework;
using Storky.Player;
using UnityEngine;

namespace Storky.Tests
{
    /// <summary>CrashRules EditMode testleri: bölüm 8 tablosunun her satırı (test 13).</summary>
    public class CrashRulesTests
    {
        private StorkTuning tuning;

        [SetUp]
        public void SetUp()
        {
            tuning = StorkTuning.CreateDefault();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(tuning);
        }

        // Yer

        [Test]
        public void SlowGroundContactIsNormalLanding()
        {
            var result = CrashRules.Evaluate(tuning, new Vector3(0f, -1f, 6f), Vector3.up, false);
            Assert.AreEqual(CrashOutcome.Landing, result);
        }

        [Test]
        public void FastGroundContactIsCrash()
        {
            var result = CrashRules.Evaluate(tuning, new Vector3(0f, -4f, 10f), Vector3.up, false);
            Assert.AreEqual(CrashOutcome.Crash, result);
        }

        [Test]
        public void ShallowFastGroundContactIsStillCrash()
        {
            var result = CrashRules.Evaluate(tuning, new Vector3(0f, -0.2f, 12f), Vector3.up, false);
            Assert.AreEqual(CrashOutcome.Crash, result);
        }

        // Duvar

        [Test]
        public void HardWallImpactBurns()
        {
            var result = CrashRules.Evaluate(tuning, new Vector3(0f, 0f, 8f), new Vector3(0f, 0f, -1f), false);
            Assert.AreEqual(CrashOutcome.Burn, result);
        }

        [Test]
        public void SmallWallComponentScrapes()
        {
            // Hız yüksek ama normale düşen bileşen yalnızca 2 m/s
            var result = CrashRules.Evaluate(tuning, new Vector3(12f, 0f, 2f), new Vector3(0f, 0f, -1f), false);
            Assert.AreEqual(CrashOutcome.Scrape, result);
        }

        [Test]
        public void MovingAwayFromSurfaceIsNoContact()
        {
            var result = CrashRules.Evaluate(tuning, new Vector3(0f, 0f, -5f), new Vector3(0f, 0f, -1f), false);
            Assert.AreEqual(CrashOutcome.None, result);
        }

        // Su

        [Test]
        public void ShallowFastWaterEntrySkims()
        {
            // 12 m/s, ~9,6° giriş açısı
            var velocity = new Vector3(0f, -2f, 11.8f);
            var result = CrashRules.Evaluate(tuning, velocity, Vector3.up, true);
            Assert.AreEqual(CrashOutcome.WaterSkim, result);
        }

        [Test]
        public void SteepWaterEntryBurns()
        {
            var result = CrashRules.Evaluate(tuning, new Vector3(0f, -8f, 9f), Vector3.up, true);
            Assert.AreEqual(CrashOutcome.Burn, result);
        }

        [Test]
        public void SlowWaterLandingBurns()
        {
            var result = CrashRules.Evaluate(tuning, new Vector3(0f, -0.5f, 4f), Vector3.up, true);
            Assert.AreEqual(CrashOutcome.Burn, result);
        }

        [Test]
        public void ShallowButSlowWaterEntryBurns()
        {
            // Açı küçük ama hız 10 m/s'nin altında
            var result = CrashRules.Evaluate(tuning, new Vector3(0f, -0.5f, 9f), Vector3.up, true);
            Assert.AreEqual(CrashOutcome.Burn, result);
        }

        // Yardımcılar

        [Test]
        public void EntryAngleIsComputedFromVelocityAndNormal()
        {
            float angle = CrashRules.EntryAngleDeg(new Vector3(0f, -1f, 1f), Vector3.up);
            Assert.AreEqual(45f, angle, 0.01f);
        }

        [Test]
        public void LeadsToBurnOnlyForCrashAndBurn()
        {
            Assert.IsTrue(CrashRules.LeadsToBurn(CrashOutcome.Crash));
            Assert.IsTrue(CrashRules.LeadsToBurn(CrashOutcome.Burn));
            Assert.IsFalse(CrashRules.LeadsToBurn(CrashOutcome.Landing));
            Assert.IsFalse(CrashRules.LeadsToBurn(CrashOutcome.Scrape));
            Assert.IsFalse(CrashRules.LeadsToBurn(CrashOutcome.WaterSkim));
        }
    }
}

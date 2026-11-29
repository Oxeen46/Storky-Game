using NUnit.Framework;
using Storky.Player;
using Storky.World;
using UnityEngine;

namespace Storky.Tests
{
    /// <summary>Termik EditMode testleri (TEKNIK_TASARIM bölüm 14, test 14).</summary>
    public class ThermalTests
    {
        private const float Dt = 1f / 60f;
        private const float Radius = 10f;
        private const float Height = 50f;

        private static readonly Vector3 Base = new Vector3(100f, 20f, -30f);

        // Profil

        [Test]
        public void Test14_CenterLiftIsFive()
        {
            ThermalSample s = Thermal.Evaluate(Base + Vector3.up * 20f, Base, Radius, Height);
            Assert.IsTrue(s.inside);
            Assert.AreEqual(5f, s.lift, 0.001f);
        }

        [Test]
        public void Test14_EdgeLiftIsThree()
        {
            ThermalSample s = Thermal.Evaluate(Base + new Vector3(Radius, 20f, 0f), Base, Radius, Height);
            Assert.IsTrue(s.inside);
            Assert.AreEqual(3f, s.lift, 0.001f);
        }

        [Test]
        public void Test14_LiftIsLinearInRadius()
        {
            ThermalSample s = Thermal.Evaluate(Base + new Vector3(0f, 20f, Radius * 0.5f), Base, Radius, Height);
            Assert.AreEqual(4f, s.lift, 0.001f);
        }

        [Test]
        public void Test14_OutsideIsZero()
        {
            Assert.IsFalse(Thermal.Evaluate(Base + new Vector3(Radius + 0.5f, 20f, 0f), Base, Radius, Height).inside);
            Assert.IsFalse(Thermal.Evaluate(Base + Vector3.up * (Height + 1f), Base, Radius, Height).inside);
            Assert.IsFalse(Thermal.Evaluate(Base + Vector3.down, Base, Radius, Height).inside);
            Assert.AreEqual(0f, Thermal.Evaluate(Base + new Vector3(50f, 0f, 0f), Base, Radius, Height).lift);
        }

        [Test]
        public void Test14_TopTenMetersFadeToZero()
        {
            float atFadeStart = Thermal.Evaluate(Base + Vector3.up * (Height - 10f), Base, Radius, Height).lift;
            float halfway = Thermal.Evaluate(Base + Vector3.up * (Height - 5f), Base, Radius, Height).lift;
            float atTop = Thermal.Evaluate(Base + Vector3.up * Height, Base, Radius, Height).lift;

            Assert.AreEqual(5f, atFadeStart, 0.001f);
            Assert.AreEqual(2.5f, halfway, 0.001f);
            Assert.AreEqual(0f, atTop, 0.001f);
        }

        // Uçuşla birlikte

        [Test]
        public void Test14_BrakeAtZeroSpeedInCenterNetPlusTwo()
        {
            StorkTuning tuning = StorkTuning.CreateDefault();
            try
            {
                StaminaModel stamina = new StaminaModel(tuning);
                FlightModel model = new FlightModel(tuning, stamina);
                Vector3 start = Base + Vector3.up * 20f;
                model.Reset(start, 0f, 0f, 0f);

                FlightInput brake = new FlightInput { brake = true };
                float settleY = 0f;
                int settleSteps = Mathf.RoundToInt(0.5f / Dt);
                int totalSteps = Mathf.RoundToInt(2f / Dt);

                for (int i = 0; i < totalSteps; i++)
                {
                    ThermalSample s = Thermal.Evaluate(model.Position, Base, Radius, Height);
                    FlightEnvironment env = new FlightEnvironment
                    {
                        waterHeight = -1000f,
                        heightAboveSurface = float.PositiveInfinity,
                        thermalLift = s.lift,
                        inThermal = s.inside
                    };
                    model.Step(Dt, brake, env);
                    if (i == settleSteps - 1) settleY = model.Position.y;
                }

                float rate = (model.Position.y - settleY) / (2f - 0.5f);
                Assert.AreEqual(2f, rate, 0.4f);
            }
            finally
            {
                Object.DestroyImmediate(tuning);
            }
        }
    }
}

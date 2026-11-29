using NUnit.Framework;
using Storky.Player;
using UnityEngine;

namespace Storky.Tests
{
    /// <summary>FlightModel EditMode testleri (TEKNIK_TASARIM bölüm 14, testler 1-12).</summary>
    public class FlightModelTests
    {
        private const float Dt = 1f / 60f;

        private StorkTuning tuning;
        private StaminaModel stamina;
        private FlightModel model;
        private FlightEnvironment env;

        [SetUp]
        public void SetUp()
        {
            tuning = StorkTuning.CreateDefault();
            stamina = new StaminaModel(tuning);
            model = new FlightModel(tuning, stamina);
            env = new FlightEnvironment
            {
                waterHeight = 0f,
                heightAboveSurface = float.PositiveInfinity
            };
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(tuning);
        }

        // Yardımcılar

        private void StartGlide(float height, float speed)
        {
            model.Reset(new Vector3(0f, height, 0f), 0f, speed, 0f);
        }

        private void StartEquilibrium(float height)
        {
            model.Reset(new Vector3(0f, height, 0f), 0f, tuning.glideSpeed, model.EquilibriumPitch(tuning.glideSpeed));
        }

        private void Run(int steps, FlightInput input)
        {
            for (int i = 0; i < steps; i++) model.Step(Dt, input, env);
        }

        private double Energy()
        {
            return 0.5 * model.V * model.V + tuning.gravity * model.Position.y;
        }

        // 1. Enerji kaybı

        [Test]
        public void Test01_EnergyDecreasesByGTimesSink()
        {
            StartGlide(100f, 22f);
            FlightInput none = default;

            for (int i = 0; i < 300; i++)
            {
                double before = Energy();
                double expected = tuning.gravity * tuning.SinkRate(model.V) * Dt;
                model.Step(Dt, none, env);
                double loss = before - Energy();

                Assert.Greater(loss, 0.0, "adım " + i);
                Assert.AreEqual(expected, loss, expected * 0.05, "adım " + i);
            }
        }

        // 2. Pompalama

        private float GlideDistance(bool pump)
        {
            StartEquilibrium(100f);
            FlightInput input = default;
            int step = 0;
            while (model.Position.y > 0f && step < 60 * 300)
            {
                if (pump)
                {
                    int phase = (step / 180) % 2;
                    input.stick = new Vector2(0f, phase == 0 ? -1f : 1f);
                }
                model.Step(Dt, input, env);
                step++;
            }
            return new Vector2(model.Position.x, model.Position.z).magnitude;
        }

        [Test]
        public void Test02_PumpingDoesNotBeatSteadyGlide()
        {
            float steady = GlideDistance(false);
            TearDown();
            SetUp();
            float pumped = GlideDistance(true);

            Assert.GreaterOrEqual(steady, pumped);
        }

        // 3. Alçalma eğrisi

        [Test]
        public void Test03_SteadyGlideSinksAboutOnePointOne()
        {
            StartEquilibrium(100f);
            Run(60, default);

            float startHeight = model.Position.y;
            float startZ = model.Position.z;
            Run(300, default);

            float seconds = 300 * Dt;
            float sinkRate = (startHeight - model.Position.y) / seconds;
            float distance = model.Position.z - startZ;

            Assert.AreEqual(1.1f, sinkRate, 0.15f);
            Assert.GreaterOrEqual(distance / (startHeight - model.Position.y), 11f);
        }

        // 4. Otomatik süzülme

        [Test]
        public void Test04_AutoGlideSettlesToGlideSpeed()
        {
            StartGlide(300f, 22f);
            float minSpeed = float.MaxValue;

            for (int i = 0; i < 600; i++)
            {
                model.Step(Dt, default, env);
                minSpeed = Mathf.Min(minSpeed, model.V);
            }

            Assert.AreEqual(13f, model.V, 1f);
            Assert.GreaterOrEqual(minSpeed, 13f - 1.5f, "13'ün altına 1,5 m/s'den fazla inmemeli");
        }

        // 5. Kanat çırpma

        [Test]
        public void Test05_FlapAddsHeightNotSpeed()
        {
            StartEquilibrium(100f);
            FlightModel reference = new FlightModel(tuning, new StaminaModel(tuning));
            reference.Reset(new Vector3(0f, 100f, 0f), 0f, tuning.glideSpeed, model.Pitch);

            int flaps = 0;
            model.FlapStarted += () => flaps++;

            for (int i = 0; i < 90; i++)
            {
                FlightInput input = default;
                input.flapPressed = i == 0 || i == 30; // ikincisi vuruş sürerken
                model.Step(Dt, input, env);
                reference.Step(Dt, default, env);
            }

            Assert.AreEqual(1, flaps, "0,9 sn içinde ikinci vuruş olmamalı");
            Assert.AreEqual(reference.V, model.V, 0.05f);
            Assert.AreEqual(4f, model.Position.y - reference.Position.y, 0.2f);
            Assert.AreEqual(tuning.staminaMax - tuning.flapStaminaCost, stamina.Value, 1f);
            Assert.Less(stamina.Value, tuning.staminaMax - tuning.flapStaminaCost + 1f);
        }

        [Test]
        public void Test05b_FlapDeniedWithoutStamina()
        {
            StartEquilibrium(100f);
            stamina.SetValue(3f);
            int lowEvents = 0;
            model.LowStamina += () => lowEvents++;

            FlightInput input = default;
            input.flapPressed = true;
            model.Step(Dt, input, env);

            Assert.IsFalse(model.FlapActive);
            Assert.AreEqual(3f, stamina.Value, 0.1f);
            Assert.GreaterOrEqual(lowEvents, 1);
        }

        // 6. Tavan

        [Test]
        public void Test06_NoFlapHeightAtCeiling()
        {
            float gainAtCeiling = FlapGainAt(150f);
            Assert.AreEqual(0f, gainAtCeiling, 0.05f);
        }

        [Test]
        public void Test06b_PartialFlapHeightBelowCeiling()
        {
            float gain = FlapGainAt(135f);
            Assert.AreEqual(2f, gain, 0.2f);
        }

        private float FlapGainAt(float height)
        {
            StartEquilibrium(height);
            FlightModel reference = new FlightModel(tuning, new StaminaModel(tuning));
            reference.Reset(new Vector3(0f, height, 0f), 0f, tuning.glideSpeed, model.Pitch);

            for (int i = 0; i < 90; i++)
            {
                FlightInput input = default;
                input.flapPressed = i == 0;
                model.Step(Dt, input, env);
                reference.Step(Dt, default, env);
            }
            return model.Position.y - reference.Position.y;
        }

        // 7. Thrust

        [Test]
        public void Test07_ThrustAcceleratesToLimit()
        {
            StartGlide(300f, 14f);
            model.LockPitch(0f);
            float startStamina = stamina.Value;
            FlightInput input = default;
            input.thrust = true;

            float reachTime = -1f;
            float maxSpeed = 0f;
            float staminaAfterThree = 0f;

            for (int i = 0; i < 60 * 8; i++)
            {
                model.Step(Dt, input, env);
                maxSpeed = Mathf.Max(maxSpeed, model.V);
                if (reachTime < 0f && model.V >= tuning.thrustMaxSpeed - 0.001f) reachTime = (i + 1) * Dt;
                if (i == 179) staminaAfterThree = stamina.Value;
            }

            Assert.AreEqual(3.5f, reachTime, 1f);
            Assert.LessOrEqual(maxSpeed, tuning.thrustMaxSpeed + 0.001f);
            Assert.AreEqual(15f, startStamina - staminaAfterThree, 0.5f);
        }

        // 8. Fren

        [Test]
        public void Test08_BrakeStopsWithoutStamina()
        {
            StartGlide(300f, 14f);
            stamina.SetValue(60f);
            FlightInput input = default;
            input.brake = true;

            float stopTime = -1f;
            float lowestStamina = stamina.Value;
            for (int i = 0; i < 60 * 5; i++)
            {
                model.Step(Dt, input, env);
                lowestStamina = Mathf.Min(lowestStamina, stamina.Value);
                if (stopTime < 0f && model.V <= 0.001f) stopTime = (i + 1) * Dt;
            }

            Assert.AreEqual(3f, stopTime, 0.7f);
            Assert.GreaterOrEqual(lowestStamina, 60f - 0.001f, "fren stamina harcamaz");
            Assert.AreEqual(0f, model.V, 0.001f);
            Assert.AreEqual(-3f, model.VerticalSpeed, 0.01f);
            Assert.AreEqual(1f, model.ParachuteBlend, 0.001f);
        }

        // 9. Stall

        [Test]
        public void Test09_StallDropsNoseAndRecovers()
        {
            StartGlide(500f, 6.5f);
            float minPitch = 0f;
            bool stalled = false;
            float recoveredAt = -1f;

            for (int i = 0; i < 60 * 20; i++)
            {
                model.Step(Dt, default, env);
                minPitch = Mathf.Min(minPitch, model.Pitch);
                stalled |= model.Stalled;
                if (stalled && recoveredAt < 0f && model.V >= tuning.stallRecoverSpeed) recoveredAt = (i + 1) * Dt;
            }

            Assert.IsTrue(stalled, "stall'a girmeli");
            Assert.LessOrEqual(minPitch, tuning.stallPitch + 1f, "burun düşmeli");
            Assert.Greater(recoveredAt, 0f, "V 10'a dönmeli");
            Assert.IsFalse(model.Stalled);
        }

        // 10. Air Roll

        [Test]
        public void Test10_AirRoll()
        {
            StartEquilibrium(500f);
            FlightInput roll = default;
            roll.rollRight = true;

            int steps = 0;
            while (model.Roll < tuning.maxRoll - 0.001f && steps < 120)
            {
                model.Step(Dt, roll, env);
                steps++;
            }
            Assert.AreEqual(0.25f, steps * Dt, 0.03f, "45° yaklaşık 0,25 sn");

            // Bırakınca açı korunur, 45°'de dönüş 90°/sn
            float headingBefore = model.Heading;
            Run(60, default);
            Assert.AreEqual(tuning.maxRoll, model.Roll, 0.01f);
            Assert.AreEqual(90f, Mathf.DeltaAngle(headingBefore, model.Heading), 1.5f);
        }

        [Test]
        public void Test10b_RollMagnetSettlesSmallAngles()
        {
            StartEquilibrium(500f);

            // 4° için tek adım: 4 / rollRate sn roll basılı
            FlightInput roll = default;
            roll.rollRight = true;
            model.Step(4f / tuning.rollRate, roll, env);
            Assert.AreEqual(4f, model.Roll, 0.01f);

            // 1 sn bekleme + 0,3 sn oturma = 1,3 sn sonra 0
            Run(81, default);
            Assert.AreEqual(0f, model.Roll, 0.01f);
        }

        // 11. Yer etkisi

        [Test]
        public void Test11_GroundEffectCutsLossAndNeverAddsSpeed()
        {
            // Enerji kaybı %60 az
            StartEquilibrium(100f);
            double normalStart = Energy();
            Run(60, default);
            double normalLoss = normalStart - Energy();

            TearDown();
            SetUp();
            StartEquilibrium(100f);
            env.groundEffectSurface = true;
            double effectStart = Energy();
            Run(60, default);
            double effectLoss = effectStart - Energy();

            Assert.AreEqual(0.4, effectLoss / normalLoss, 0.06);

            // V artmaz (thrust yok, pitch >= 0)
            TearDown();
            SetUp();
            StartEquilibrium(100f);
            env.groundEffectSurface = true;
            FlightInput climb = default;
            climb.stick = new Vector2(0f, 0.3f);

            float previous = model.V;
            for (int i = 0; i < 120; i++)
            {
                model.Step(Dt, climb, env);
                if (model.Pitch >= 0f) Assert.LessOrEqual(model.V, previous + 1e-5f, "adım " + i);
                previous = model.V;
            }
        }

        // 12. Stamina dolumu (uçuş içinde)

        [Test]
        public void Test12_GlideAndThermalRefill()
        {
            StartEquilibrium(300f);
            stamina.SetValue(50f);
            Run(120, default);
            Assert.AreEqual(51f, stamina.Value, 0.05f);

            env.inThermal = true;
            Run(60, default);
            Assert.AreEqual(71f, stamina.Value, 0.2f);
        }
    }
}

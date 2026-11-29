using System;
using UnityEngine;

namespace Storky.Player
{
    /// <summary>
    /// Hava durumu fiziği (docs/TEKNIK_TASARIM.md bölüm 4): hız, yön, pitch, roll, konum.
    /// Saf C#; sahne nesnesi kullanmaz. Denetleyici her karede Step çağırır, Position ve Velocity'yi uygular.
    /// </summary>
    public sealed class FlightModel
    {
        // Bağımlılıklar
        private readonly StorkTuning tuning;
        private readonly StaminaModel stamina;

        // Zamanlayıcılar ve iç durum
        private float rollIdleTime;
        private float flapTime;
        private float flapScaledHeight;
        private float takeoffTimeLeft;
        private float takeoffHeightTotal;
        private bool pitchLocked;
        private float lockedPitch;

        // Okunabilir durum
        public float V { get; private set; }
        public float Heading { get; private set; }
        public float Pitch { get; private set; }
        public float Roll { get; private set; }
        public Vector3 Position { get; set; }
        public Vector3 Velocity { get; private set; }

        // Okunabilir bayraklar (Animator ve ses için)
        public bool Stalled { get; private set; }
        public bool BrakeActive { get; private set; }
        public bool ThrustActive { get; private set; }
        public bool InGroundEffect { get; private set; }
        public bool OutOfBounds { get; private set; }
        public bool FlapActive { get; private set; }
        public bool TakeoffActive => takeoffTimeLeft > 0f;
        public float FlapTime => flapTime;
        public float VerticalSpeed => Velocity.y;
        public float ParachuteBlend => 1f - Mathf.Clamp01(V / Mathf.Max(0.0001f, tuning.parachuteSpeed));
        public float Energy => 0.5f * V * V + tuning.gravity * Position.y;
        public StaminaModel Stamina => stamina;

        // Olaylar (ses ve efekt kancaları)
        public event Action FlapStarted;
        public event Action StallEntered;
        public event Action LowStamina;

        public FlightModel(StorkTuning tuning, StaminaModel stamina)
        {
            this.tuning = tuning;
            this.stamina = stamina;
            this.stamina.LowStamina += OnStaminaLow;
        }

        // Başlatma ve dışarıdan müdahale

        /// <summary>Roll açısını doğrudan ayarlar (su sıyırması gibi yeniden kurma sonrası korumak için).</summary>
        public void SetRoll(float rollDeg)
        {
            Roll = Mathf.Clamp(rollDeg, -tuning.maxRoll, tuning.maxRoll);
        }

        /// <summary>Durumu verilen değerlere sıfırlar; stamina'ya dokunmaz.</summary>
        public void Reset(Vector3 position, float headingDeg, float speed, float pitchDeg)
        {
            Position = position;
            Heading = Mathf.Repeat(headingDeg, 360f);
            V = Mathf.Clamp(speed, 0f, tuning.maxSpeed);
            Pitch = pitchDeg;
            Roll = 0f;
            Velocity = Vector3.zero;
            Stalled = false;
            BrakeActive = false;
            ThrustActive = false;
            FlapActive = false;
            flapTime = 0f;
            rollIdleTime = 0f;
            takeoffTimeLeft = 0f;
            pitchLocked = false;
        }

        /// <summary>Takeoff: hız sabitlenir, yükseklik takeoffDuration boyunca eklenir, stamina harcanmaz.</summary>
        public void BeginTakeoff(bool running)
        {
            V = running ? tuning.takeoffRunSpeed : tuning.takeoffSpeed;
            takeoffHeightTotal = running ? tuning.takeoffRunHeight : tuning.takeoffHeight;
            takeoffTimeLeft = tuning.takeoffDuration;
            Pitch = 0f;
            Roll = 0f;
            Stalled = false;
            FlapActive = false;
        }

        /// <summary>WingOpen: kenardan düşerken kanat açılır, hız yatay hızdan en az wingOpenMinSpeed olur.</summary>
        public void BeginGlide(float horizontalSpeed)
        {
            V = Mathf.Clamp(Mathf.Max(horizontalSpeed, tuning.wingOpenMinSpeed), 0f, tuning.maxSpeed);
            Pitch = 0f;
            Stalled = false;
        }

        /// <summary>Test ve kalibrasyon için pitch'i verilen açıda sabitler.</summary>
        public void LockPitch(float degrees)
        {
            pitchLocked = true;
            lockedPitch = degrees;
            Pitch = degrees;
        }

        public void UnlockPitch()
        {
            pitchLocked = false;
        }

        /// <summary>Dengede süzülme açısı θ_eq(V) = -asin(s(V)/V), derece.</summary>
        public float EquilibriumPitch(float speed)
        {
            if (speed <= 0.0001f) return -90f;
            float ratio = Mathf.Clamp(tuning.SinkRate(speed) / speed, 0f, 1f);
            return -Mathf.Asin(ratio) * Mathf.Rad2Deg;
        }

        // Ana adım

        public void Step(float dt, FlightInput input, FlightEnvironment env)
        {
            if (dt <= 0f) return;

            // Hazırlık: zamanlayıcılar, bayraklar, kontrol ölçeği
            float flapGain = StepFlap(dt, input);
            float takeoffGain = StepTakeoff(dt);
            bool takeoff = takeoffGain > 0f;
            BrakeActive = input.brake;
            InGroundEffect = env.groundEffectSurface;
            UpdateStall(input);
            float controlScale = ControlScale();

            // Yönelim: roll, pitch, heading
            StepRoll(dt, input);
            if (!takeoff) StepPitch(dt, input, controlScale);
            StepHeading(dt, input, controlScale);

            // Hız ve konum
            if (takeoff) StepTakeoffMotion(dt, takeoffGain);
            else StepMotion(dt, input, env, flapGain);

            // Stamina dolumu
            StaminaRegen regen = StaminaRegen.None;
            if (env.inThermal) regen = StaminaRegen.Thermal;
            else if (!input.flapPressed && !input.thrust) regen = StaminaRegen.Gliding;
            stamina.Regenerate(dt, regen);
        }

        // Kanat çırpma: yükseklik yalnızca aşağı vuruş aralığında eklenir, hız değişmez

        private float StepFlap(float dt, FlightInput input)
        {
            if (input.flapPressed && !FlapActive && takeoffTimeLeft <= 0f) TryStartFlap();
            if (!FlapActive) return 0f;

            float previous = flapTime;
            flapTime += dt;
            float overlap = Mathf.Min(flapTime, tuning.flapForceEnd) - Mathf.Max(previous, tuning.flapForceStart);
            float window = tuning.flapForceEnd - tuning.flapForceStart;
            float gain = overlap > 0f && window > 0f ? flapScaledHeight * overlap / window : 0f;

            if (flapTime >= tuning.flapDuration) FlapActive = false;
            return gain;
        }

        private void TryStartFlap()
        {
            if (!stamina.TrySpend(tuning.flapStaminaCost))
            {
                LowStamina?.Invoke();
                return;
            }

            FlapActive = true;
            flapTime = 0f;
            flapScaledHeight = tuning.flapHeight * CeilingFactor(Position.y);
            FlapStarted?.Invoke();
        }

        private float CeilingFactor(float height)
        {
            if (height <= tuning.flapCeilingStart) return 1f;
            if (height >= tuning.flapCeilingZero) return 0f;
            return 1f - Mathf.InverseLerp(tuning.flapCeilingStart, tuning.flapCeilingZero, height);
        }

        // Kalkış: yükseklik takeoffDuration boyunca yayılır

        private float StepTakeoff(float dt)
        {
            if (takeoffTimeLeft <= 0f) return 0f;
            float used = Mathf.Min(dt, takeoffTimeLeft);
            takeoffTimeLeft -= dt;
            return takeoffHeightTotal * used / Mathf.Max(0.0001f, tuning.takeoffDuration);
        }

        // Stall: fren yokken V < stallSpeed ise girer, V >= stallRecoverSpeed ise çıkar

        private void UpdateStall(FlightInput input)
        {
            if (input.brake)
            {
                Stalled = false;
                return;
            }

            if (!Stalled && V < tuning.stallSpeed)
            {
                Stalled = true;
                StallEntered?.Invoke();
            }
            else if (Stalled && V >= tuning.stallRecoverSpeed)
            {
                Stalled = false;
            }
        }

        // Düşük hızda pitch ve dönüş hızları azalır

        private float ControlScale()
        {
            float threshold = Mathf.Max(0.0001f, tuning.lowSpeedControlThreshold);
            if (V >= threshold) return 1f;
            return Mathf.Lerp(tuning.lowSpeedControlScale, 1f, V / threshold);
        }

        // Air Roll: basılıyken döner, bırakılınca açıda kalır, küçük açıda mıknatıs sıfıra oturtur

        private void StepRoll(float dt, FlightInput input)
        {
            float direction = (input.rollRight ? 1f : 0f) - (input.rollLeft ? 1f : 0f);
            if (direction != 0f)
            {
                Roll = Mathf.Clamp(Roll + direction * tuning.rollRate * dt, -tuning.maxRoll, tuning.maxRoll);
                rollIdleTime = 0f;
                return;
            }

            rollIdleTime += dt;
            bool magnet = Roll != 0f
                && Mathf.Abs(Roll) <= tuning.rollMagnetThreshold
                && rollIdleTime >= tuning.rollMagnetDelay;
            if (magnet)
            {
                float step = tuning.rollMagnetThreshold / Mathf.Max(0.0001f, tuning.rollMagnetDuration) * dt;
                Roll = Mathf.MoveTowards(Roll, 0f, step);
            }
        }

        // Pitch: hedef açı otomatik süzülme, çubuk, fren ve stall'a göre seçilir

        private void StepPitch(float dt, FlightInput input, float controlScale)
        {
            float target;
            if (pitchLocked)
            {
                target = lockedPitch;
            }
            else if (Stalled)
            {
                target = tuning.stallPitch;
            }
            else
            {
                float auto = 0f;
                if (!input.brake)
                {
                    auto = EquilibriumPitch(tuning.glideSpeed) + tuning.autoGlideGain * (V - tuning.glideSpeed);
                    auto = Mathf.Clamp(auto, -tuning.autoGlideLimit, tuning.autoGlideLimit);
                }

                float y = Mathf.Clamp(input.stick.y, -1f, 1f);
                target = y >= 0f
                    ? Mathf.Lerp(auto, tuning.maxPitchUp, y)
                    : Mathf.Lerp(auto, -tuning.maxPitchDown, -y);
            }

            Pitch = Mathf.MoveTowards(Pitch, target, tuning.pitchRate * controlScale * dt);
        }

        // Dönüş: roll ve çubuk toplanır; harita dışında yalnızca merkeze itme çalışır

        private void StepHeading(float dt, FlightInput input, float controlScale)
        {
            OutOfBounds = IsOutOfBounds();
            if (OutOfBounds)
            {
                float desired = Mathf.Atan2(tuning.worldBoundsCenter.x - Position.x, tuning.worldBoundsCenter.y - Position.z) * Mathf.Rad2Deg;
                Heading = Mathf.Repeat(Mathf.MoveTowardsAngle(Heading, desired, tuning.boundsPushTurnRate * dt), 360f);
                return;
            }

            float rate = tuning.rollTurnRate * Roll / Mathf.Max(0.0001f, tuning.maxRoll)
                + tuning.stickTurnRate * Mathf.Clamp(input.stick.x, -1f, 1f);
            rate = Mathf.Clamp(rate, -tuning.maxTurnRate, tuning.maxTurnRate);
            if (!input.brake) rate *= controlScale;
            Heading = Mathf.Repeat(Heading + rate * dt, 360f);
        }

        private bool IsOutOfBounds()
        {
            float halfX = tuning.worldBoundsSize.x * 0.5f;
            float halfZ = tuning.worldBoundsSize.y * 0.5f;
            return Mathf.Abs(Position.x - tuning.worldBoundsCenter.x) > halfX
                || Mathf.Abs(Position.z - tuning.worldBoundsCenter.y) > halfZ;
        }

        // Hız ve konum: dV/dt = -g sinθ - g s(V)/V + thrust - brake, dh/dt = V sinθ

        private void StepMotion(float dt, FlightInput input, FlightEnvironment env, float flapGain)
        {
            float g = tuning.gravity;
            float vOld = V;
            float pitchRad = Pitch * Mathf.Deg2Rad;
            float sinT = Mathf.Sin(pitchRad);
            float cosT = Mathf.Cos(pitchRad);
            float groundFactor = env.groundEffectSurface ? 1f - tuning.groundEffectLossReduction : 1f;

            // İtme ve fren (L2 R2'yi bastırır)
            float thrust = 0f;
            ThrustActive = input.thrust && !input.brake && vOld < tuning.thrustMaxSpeed && stamina.Value > 0f;
            if (ThrustActive)
            {
                stamina.Drain(tuning.thrustStaminaPerSecond * dt);
                thrust = tuning.thrustAccel;
            }
            float brake = input.brake ? tuning.brakeDecel : 0f;

            // Hız değişimi ve ek çöküş
            float accel;
            float sink = 0f;
            if (vOld < tuning.lowSpeedRegime)
            {
                accel = -g * sinT + thrust - brake;
                sink = -tuning.SinkRate(0f) * groundFactor;
            }
            else if (input.brake)
            {
                accel = -g * sinT - brake;
                sink = -tuning.SinkRate(vOld) * groundFactor;
            }
            else
            {
                accel = -g * sinT - g * tuning.SinkRate(vOld) * groundFactor / vOld + thrust;
            }

            float vNew = vOld + accel * dt;
            if (ThrustActive && vNew > tuning.thrustMaxSpeed && vOld < tuning.thrustMaxSpeed) vNew = tuning.thrustMaxSpeed;
            vNew = Mathf.Clamp(vNew, 0f, tuning.maxSpeed);

            // Konum: eski hızla ilerler (enerji hesabı tutarlı kalır)
            float vertical = vOld * sinT + sink + env.thermalLift;
            Vector3 forward = ForwardFlat();
            float horizontal = vOld * cosT;
            Position += new Vector3(forward.x * horizontal * dt, vertical * dt + flapGain, forward.z * horizontal * dt);

            V = vNew;
            Velocity = new Vector3(forward.x * vNew * cosT, vertical + flapGain / dt, forward.z * vNew * cosT);
        }

        // Kalkış sırasında hız sabit, yükseklik yayılarak artar

        private void StepTakeoffMotion(float dt, float takeoffGain)
        {
            ThrustActive = false;
            Vector3 forward = ForwardFlat();
            Position += new Vector3(forward.x * V * dt, takeoffGain, forward.z * V * dt);
            Velocity = new Vector3(forward.x * V, takeoffGain / dt, forward.z * V);
        }

        private Vector3 ForwardFlat()
        {
            float rad = Heading * Mathf.Deg2Rad;
            return new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad));
        }

        private void OnStaminaLow()
        {
            LowStamina?.Invoke();
        }
    }
}

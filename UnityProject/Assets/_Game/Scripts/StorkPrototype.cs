using UnityEngine;
using UnityEngine.InputSystem;

namespace Storky
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class StorkPrototype : MonoBehaviour
    {
        // Sahne bağlantıları ve hareket ayarları
        public Transform visual;
        public Animator animator;
        public Camera followCamera;
        [Header("Ground and flight tuning")]
        public float walkSpeed = 1.4f, flightSpeed = 14f, climbSpeed = 4f;
        public float walkCycleSpeed = .805f;
        public float maxAirSpeed = 62f, stallSpeed = 8f, pitchRate = 68f, turnRate = 65f, rollRate = 220f;
        public float staminaCapacity = 100f, flapCost = 16f, glideRecovery = 1.2f, groundRecovery = 65f;
        public float flapSpeedImpulse = 5.5f, flapLiftImpulse = 3.2f, seaLevel;
        public float recoverySpeedImpulse = 11f, recoveryLift = 9f, recoveryDuration = 2f;
        public LayerMask environmentMask = 1;
        public InputActionAsset actions;

        // Oyuncunun okunabilir durumu
        public string Mode => motor.mode;
        public string DeviceFamily => input != null ? input.Family : "Keyboard";
        public float DistanceTravelled => motor.distance;
        public float Stamina => motor.stamina;
        public float AirSpeed => motor.airSpeed;
        public Vector3 Velocity => motor.velocity;
        public bool Airborne => motor.airborne;
        public bool Paused => paused;
        public float RollAngle => motor.rollAngle;
        public float FlightPitch => motor.flightPitch;
        public float GroundSpeed => motor.groundSpeed;
        public float WalkPlaybackRate => animator && motor.mode=="Walk" ? animator.speed : 0;
        public float DiveCharge => motor.diveCharge;
        public float RecoveryRemaining => motor.recoveryRemaining;
        public Vector3 VisualBodyCenter => playerAnimation != null ? playerAnimation.VisualBodyCenter : transform.position;

        // Alt sınıflar ve duraklatma durumu
        internal FlightSettings Settings => settings;
        StorkInput input;
        StorkMotor motor;
        StorkCamera playerCamera;
        StaminaRingView ring;
        StorkAnimation playerAnimation;
        FlightSettings settings;
        FlightPauseMenu menu;
        bool paused;
        float priorTimeScale;
        bool priorAudioPause;

        // Unity yaşam döngüsü
        void Awake()
        {
            var body = GetComponent<CharacterController>();
            if (!followCamera) followCamera = Camera.main;
            input = new StorkInput(actions);
            motor = new StorkMotor(this, input, body);
            playerCamera = new StorkCamera(this, motor, motor.heading);
            playerAnimation = new StorkAnimation(this, motor);
            ring = new StaminaRingView(this, motor);
            settings = FlightSettings.Load();
            menu = new FlightPauseMenu(ring.Parent, settings, input.Map, () => SetPaused(false), playerCamera.PreviewCamera);
        }

        void OnEnable()
        {
            input?.Enable();
            if (ring != null) ring.Visible = true;
            input?.SetCursor(true);
        }

        void OnDisable()
        {
            input?.Disable(); if (paused) SetPaused(false);
            if (ring != null) ring.Visible = false;
            input?.RestoreCursor();
        }

        void OnDestroy() { input?.Dispose(); ring?.Destroy(); }

        void OnApplicationFocus(bool focused) { if(focused && !paused) input?.SetCursor(true); }

        // Kare başına giriş ve hareket
        void Update()
        {
            if (paused)
            {
                menu.Tick(input.Pause.WasPressedThisFrame());
                return;
            }
            if (input.Pause.WasPressedThisFrame()) { SetPaused(true); return; }
            float dt=Mathf.Min(Time.deltaTime,.05f);
            if(transform.position.y < seaLevel+.12f) {ResetPlayer();return;}
            playerCamera.ReadLook(input, settings, dt);
            Vector2 move=Vector2.ClampMagnitude(input.Move.ReadValue<Vector2>(),1);
            motor.Tick(move, dt, playerCamera.cameraYaw);
            playerAnimation.UpdateAnimation(move.magnitude);
        }

        void LateUpdate()
        {
            playerAnimation.ApplyBodyPose();
            if(!followCamera || paused)return;
            playerCamera.PositionCamera(false);
            ring.UpdateStaminaRing();
        }

        // Açık API
        public bool TryFlap() { return motor.TryFlap(); }
        public void AddUpdraft(float acceleration) { motor.AddUpdraft(acceleration); }
        public void ClearUpdraft() { motor.ClearUpdraft(); }

        // Duraklatma ve devam etme
        void SetPaused(bool value)
        {
            paused = value;
            if (value)
            {
                priorTimeScale = Time.timeScale;
                priorAudioPause = AudioListener.pause;
            }
            Time.timeScale = value ? 0 : priorTimeScale;
            AudioListener.pause = value || priorAudioPause;
            input.SetCursor(!value);
            ring.Visible = !value;
            if (value) menu.Open(); else menu.Close();
        }

        // Başlangıç konumuna dönüş
        public void ResetPlayer()
        {
            motor.Reset();
            playerCamera.Reset(motor.heading);
            playerAnimation.ResetPose();
        }
    }
}

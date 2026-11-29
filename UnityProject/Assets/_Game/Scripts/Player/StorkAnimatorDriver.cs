using UnityEngine;

namespace Storky.Player
{
    /// <summary>
    /// StorkController durumunu Animator parametrelerine çevirir (docs/TEKNIK_TASARIM.md bölüm 10).
    /// Katman ağırlıkları: Brake (index 1) = Brake değeri, Wings (index 2) Takeoff sırasında 0.
    /// </summary>
    [RequireComponent(typeof(StorkController))]
    public sealed class StorkAnimatorDriver : MonoBehaviour
    {
        // Bağlantılar
        [SerializeField] private Animator animator;

        // Yumuşatma süreleri
        [Header("Yumuşatma")]
        [SerializeField] private float groundSpeedDamp = 0.1f;
        [SerializeField] private float poseDamp = 0.12f;
        [SerializeField] private float brakeDamp = 0.15f;

        // Katman adları (bulunamazsa sözleşmedeki indeks kullanılır)
        private const string BrakeLayerName = "Brake";
        private const string WingsLayerName = "Wings";
        private const int BrakeLayerFallback = 1;
        private const int WingsLayerFallback = 2;

        // Parametre kimlikleri
        private static readonly int GroundSpeedId = Animator.StringToHash("GroundSpeed");
        private static readonly int AnimSpeedId = Animator.StringToHash("AnimSpeed");
        private static readonly int GroundedId = Animator.StringToHash("Grounded");
        private static readonly int FlyingId = Animator.StringToHash("Flying");
        private static readonly int PitchId = Animator.StringToHash("Pitch");
        private static readonly int LeanId = Animator.StringToHash("Lean");
        private static readonly int BrakeId = Animator.StringToHash("Brake");
        private static readonly int ParachuteId = Animator.StringToHash("Parachute");
        private static readonly int ThrustId = Animator.StringToHash("Thrust");
        private static readonly int CarryId = Animator.StringToHash("Carry");
        private static readonly int TalkId = Animator.StringToHash("Talk");
        private static readonly int JumpId = Animator.StringToHash("Jump");
        private static readonly int TakeoffId = Animator.StringToHash("Takeoff");
        private static readonly int FlapId = Animator.StringToHash("Flap");
        private static readonly int WingOpenId = Animator.StringToHash("WingOpen");
        private static readonly int LandId = Animator.StringToHash("Land");
        private static readonly int LandSoftId = Animator.StringToHash("LandSoft");
        private static readonly int CrashId = Animator.StringToHash("Crash");
        private static readonly int WaterSkimId = Animator.StringToHash("WaterSkim");
        private static readonly int InteractId = Animator.StringToHash("Interact");
        private static readonly int IdleVariantId = Animator.StringToHash("IdleVariant");

        private static readonly int[] AllTriggers =
        {
            JumpId, TakeoffId, FlapId, WingOpenId, LandId, LandSoftId, CrashId, WaterSkimId, InteractId, IdleVariantId
        };

        // Durum
        private StorkController controller;
        private int brakeLayer;
        private int wingsLayer;
        private float brakeValue;

        // Dışarıdan açılan taşıma ve konuşma (kargo ve NPC sistemleri yazar)
        public bool Carry { get; set; }
        public bool Talk { get; set; }

        // Yaşam döngüsü
        private void Awake()
        {
            controller = GetComponent<StorkController>();
            if (animator == null) animator = GetComponentInChildren<Animator>();
            if (animator == null)
            {
                Debug.LogError("StorkAnimatorDriver: Animator bulunamadı.", this);
                enabled = false;
                return;
            }

            brakeLayer = animator.GetLayerIndex(BrakeLayerName);
            if (brakeLayer < 0) brakeLayer = BrakeLayerFallback;
            wingsLayer = animator.GetLayerIndex(WingsLayerName);
            if (wingsLayer < 0) wingsLayer = WingsLayerFallback;
        }

        private void OnEnable()
        {
            controller.JumpStarted += OnJump;
            controller.TakeoffStarted += OnTakeoff;
            controller.WingOpenStarted += OnWingOpen;
            controller.FlapStarted += OnFlap;
            controller.LandStarted += OnLand;
            controller.LandSoftStarted += OnLandSoft;
            controller.CrashStarted += OnCrash;
            controller.WaterSkimStarted += OnWaterSkim;
            controller.InteractStarted += OnInteract;
            controller.IdleVariantStarted += OnIdleVariant;
            controller.Respawned += OnRespawned;
        }

        private void OnDisable()
        {
            controller.JumpStarted -= OnJump;
            controller.TakeoffStarted -= OnTakeoff;
            controller.WingOpenStarted -= OnWingOpen;
            controller.FlapStarted -= OnFlap;
            controller.LandStarted -= OnLand;
            controller.LandSoftStarted -= OnLandSoft;
            controller.CrashStarted -= OnCrash;
            controller.WaterSkimStarted -= OnWaterSkim;
            controller.InteractStarted -= OnInteract;
            controller.IdleVariantStarted -= OnIdleVariant;
            controller.Respawned -= OnRespawned;
        }

        // Her karede, StorkController.Update'ten sonra
        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            StorkTuning tuning = controller.Tuning;
            if (tuning == null || dt <= 0f) return;

            ApplyStateFlags();
            ApplyGroundParameters(dt);
            ApplyFlightParameters(dt, tuning);
            ApplyHeadParameters();
        }

        // Durum bayrakları
        private void ApplyStateFlags()
        {
            animator.SetBool(GroundedId, controller.AnimGrounded);
            animator.SetBool(FlyingId, controller.AnimFlying);
        }

        // Yer: hız ve oynatma çarpanı (durağanken 1)
        private void ApplyGroundParameters(float dt)
        {
            bool grounded = controller.State == StorkState.Grounded;
            float speed = grounded ? controller.Ground.Speed : 0f;
            animator.SetFloat(GroundSpeedId, speed, groundSpeedDamp, dt);
            animator.SetFloat(AnimSpeedId, grounded ? controller.Ground.AnimSpeed() : 1f);
        }

        // Uçuş: pitch, lean, fren ve paraşüt, itme, katman ağırlıkları
        private void ApplyFlightParameters(float dt, StorkTuning tuning)
        {
            bool flying = controller.IsFlying;
            FlightModel flight = controller.Flight;

            // Pitch (-1..1) ve Lean (-1..1)
            float pitch = 0f;
            float lean = 0f;
            if (flying)
            {
                float angle = flight.Pitch;
                float range = angle >= 0f ? tuning.maxPitchUp : tuning.maxPitchDown;
                pitch = Mathf.Clamp(angle / Mathf.Max(0.0001f, range), -1f, 1f);
                lean = Mathf.Clamp(controller.Lean, -1f, 1f);
            }
            animator.SetFloat(PitchId, pitch, poseDamp, dt);
            animator.SetFloat(LeanId, lean, poseDamp, dt);

            // Fren ve paraşüt
            float brakeTarget = flying && flight.BrakeActive ? 1f : 0f;
            brakeValue = Mathf.MoveTowards(brakeValue, brakeTarget, dt / Mathf.Max(0.0001f, brakeDamp));
            animator.SetFloat(BrakeId, brakeValue);
            animator.SetFloat(ParachuteId, flying ? flight.ParachuteBlend : 0f);
            animator.SetLayerWeight(brakeLayer, brakeValue);

            // Wings katmanı: Takeoff sırasında kapalı
            bool takeoff = flying && flight.TakeoffActive;
            animator.SetLayerWeight(wingsLayer, takeoff ? 0f : 1f);
            animator.SetBool(ThrustId, flying && flight.ThrustActive);
        }

        // Baş katmanı: Carry ve Talk
        private void ApplyHeadParameters()
        {
            animator.SetBool(CarryId, Carry);
            animator.SetBool(TalkId, Talk);
        }

        // Tetikler
        private void OnJump() { animator.SetTrigger(JumpId); }
        private void OnTakeoff() { animator.SetTrigger(TakeoffId); }
        private void OnWingOpen() { animator.SetTrigger(WingOpenId); }
        private void OnFlap() { animator.SetTrigger(FlapId); }
        private void OnLand() { animator.SetTrigger(LandId); }
        private void OnLandSoft() { animator.SetTrigger(LandSoftId); }
        private void OnCrash() { animator.SetTrigger(CrashId); }
        private void OnWaterSkim() { animator.SetTrigger(WaterSkimId); }
        private void OnInteract() { animator.SetTrigger(InteractId); }
        private void OnIdleVariant() { animator.SetTrigger(IdleVariantId); }

        // Yeniden doğma: takılı kalmış tetikleri temizle
        private void OnRespawned()
        {
            for (int i = 0; i < AllTriggers.Length; i++) animator.ResetTrigger(AllTriggers[i]);
            brakeValue = 0f;
        }
    }
}

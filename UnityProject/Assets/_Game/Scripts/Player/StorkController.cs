using System;
using System.Collections;
using Storky.World;
using UnityEngine;

namespace Storky.Player
{
    /// <summary>Oyuncu leyleğinin durumları (docs/TEKNIK_TASARIM.md bölüm 2).</summary>
    public enum StorkState
    {
        Grounded,
        Jumping,
        Falling,
        Flying,
        Landing,
        Crashed,
        Respawning
    }

    /// <summary>
    /// Durum makinesi ve hareket. Fizik ve kurallar saf modellerdedir (FlightModel, GroundModel,
    /// StaminaModel, CrashRules); bu sınıf girdiyi okur, modeli çağırır ve sonucu CharacterController ile uygular.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(StorkInputReader))]
    public sealed class StorkController : MonoBehaviour
    {
        // Bağlantılar
        [Header("Bağlantılar")]
        [SerializeField] private StorkTuning tuning;
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Transform visualRoot;

        // Çevre algısı
        [Header("Çevre")]
        [SerializeField] private LayerMask groundMask = ~0;
        [SerializeField] private float waterHeight = 0f;
        [SerializeField] private float surfaceProbeDistance = 30f;

        // Küçük zamanlamalar (bölüm 13'te karşılığı olmayan yerel değerler)
        [Header("Zamanlama")]
        [SerializeField] private float landingDuration = 0.4f;
        [SerializeField] private float fallGraceTime = 0.12f;
        [SerializeField] private float fallWingOpenDelay = 0.15f;
        [SerializeField] private float minLandAnimAirTime = 0.25f;
        [SerializeField] private float groundStickSpeed = 2f;
        [SerializeField] private float stillSpeedLimit = 0.05f;

        // Görsel eğilme (Animator'daki pitch klipleri ile çakışmasın diye pitch varsayılan kapalı)
        [Header("Görsel eğilme")]
        [SerializeField] private float rollVisualScale = 1f;
        [SerializeField] private float pitchVisualScale = 0f;
        [SerializeField] private float visualSmoothing = 12f;

        // Bileşenler
        private CharacterController character;
        private StorkInputReader inputReader;

        // Modeller
        private StaminaModel stamina;
        private FlightModel flight;
        private GroundModel ground;

        // Durum
        private StorkState state = StorkState.Grounded;
        private Vector3 velocity;
        private Vector3 airVelocity;
        private float verticalVelocity;
        private float stateTimer;
        private float ungroundedTime;
        private bool jumpLaunched;
        private bool wasInThermal;
        private Thermal currentThermal;
        private float skimTimer;
        private float lean;

        // Çarpışma bilgisi (OnControllerColliderHit doldurur, uçuş karesi sonunda işlenir)
        private bool hitPending;
        private Vector3 hitNormal;
        private float hitIntoSpeed;

        // Yeniden doğma yedeği
        private Vector3 spawnPosition;
        private Quaternion spawnRotation;

        // Yardımcı tamponlar
        private readonly Collider[] interactBuffer = new Collider[16];

        // Dışarıya okunur durum (kamera, HUD, Animator sürücüsü)
        public StorkState State => state;
        public bool IsFlying => state == StorkState.Flying;
        public float FlightV => flight != null ? flight.V : 0f;
        public float Roll => flight != null ? flight.Roll : 0f;
        public float Pitch => flight != null ? flight.Pitch : 0f;
        public float Heading => state == StorkState.Flying ? flight.Heading : transform.eulerAngles.y;
        public Vector3 Velocity => velocity;
        public float Lean => lean;
        public StorkTuning Tuning => tuning;
        public StaminaModel Stamina => stamina;
        public FlightModel Flight => flight;
        public GroundModel Ground => ground;
        public bool AnimGrounded => state == StorkState.Grounded || state == StorkState.Landing;
        public bool AnimFlying => state == StorkState.Flying;
        public bool InputLocked => state == StorkState.Crashed || state == StorkState.Respawning;

        // Animator sürücüsü için olaylar (tetikler)
        public event Action JumpStarted;
        public event Action TakeoffStarted;
        public event Action WingOpenStarted;
        public event Action FlapStarted;
        public event Action LandStarted;
        public event Action LandSoftStarted;
        public event Action CrashStarted;
        public event Action WaterSkimStarted;
        public event Action InteractStarted;
        public event Action IdleVariantStarted;
        public event Action Respawned;

        // Yaşam döngüsü
        private void Awake()
        {
            character = GetComponent<CharacterController>();
            inputReader = GetComponent<StorkInputReader>();

            if (tuning == null)
            {
                Debug.LogWarning("StorkController: StorkTuning atanmadı, varsayılan değerler kullanılıyor.", this);
                tuning = StorkTuning.CreateDefault();
            }

            stamina = new StaminaModel(tuning);
            flight = new FlightModel(tuning, stamina);
            ground = new GroundModel(tuning);
            ground.Reset(transform.eulerAngles.y);

            spawnPosition = transform.position;
            spawnRotation = transform.rotation;
        }

        private void OnEnable()
        {
            if (flight == null) return;
            flight.FlapStarted += OnFlightFlap;
            flight.LowStamina += StorkEvents.RaiseLowStamina;
            ground.IdleVariantDue += OnIdleVariantDue;
        }

        private void OnDisable()
        {
            if (flight == null) return;
            flight.FlapStarted -= OnFlightFlap;
            flight.LowStamina -= StorkEvents.RaiseLowStamina;
            ground.IdleVariantDue -= OnIdleVariantDue;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            switch (state)
            {
                case StorkState.Grounded: UpdateGrounded(dt); break;
                case StorkState.Jumping: UpdateJumping(dt); break;
                case StorkState.Falling: UpdateFalling(dt); break;
                case StorkState.Flying: UpdateFlying(dt); break;
                case StorkState.Landing: UpdateLanding(dt); break;
                case StorkState.Crashed: UpdateCrashed(dt); break;
            }

            UpdateVisual(dt);
        }

        // Yerde: yürüme, zıplama, etkileşim, checkpoint

        private void UpdateGrounded(float dt)
        {
            GroundInput input = inputReader.ReadGround();
            ground.Step(dt, input, CameraYaw());

            // Dikey: yere yapışık kal, değilse düş
            if (character.isGrounded) verticalVelocity = -groundStickSpeed;
            else verticalVelocity -= tuning.gravity * dt;

            Vector3 horizontal = ground.Velocity;
            velocity = horizontal + Vector3.up * verticalVelocity;
            transform.rotation = Quaternion.Euler(0f, ground.HeadingDeg, 0f);
            character.Move(velocity * dt);

            StaminaRegenerate(dt, StaminaRegen.Landed);

            // Kenardan düşme
            if (character.isGrounded) ungroundedTime = 0f;
            else ungroundedTime += dt;

            if (input.jumpPressed && character.isGrounded)
            {
                BeginJump(horizontal);
                return;
            }

            if (ungroundedTime > fallGraceTime)
            {
                BeginFalling(horizontal);
                return;
            }

            if (input.interactPressed) TryInteract();
            ReportStillness(dt);
        }

        private void BeginJump(Vector3 horizontal)
        {
            state = StorkState.Jumping;
            airVelocity = horizontal;
            stateTimer = tuning.jumpStartDuration;
            jumpLaunched = false;
            verticalVelocity = 0f;
            JumpStarted?.Invoke();
        }

        private void BeginFalling(Vector3 horizontal)
        {
            state = StorkState.Falling;
            airVelocity = horizontal;
            stateTimer = 0f;
            ungroundedTime = 0f;
        }

        // Etkileşim: 1,5 m içindeki en yakın IInteractable

        private void TryInteract()
        {
            InteractStarted?.Invoke();

            Vector3 center = transform.position + Vector3.up * character.center.y;
            int count = Physics.OverlapSphereNonAlloc(center, tuning.interactRange, interactBuffer, ~0, QueryTriggerInteraction.Collide);

            IInteractable best = null;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < count; i++)
            {
                IInteractable candidate = interactBuffer[i].GetComponentInParent<IInteractable>();
                if (candidate == null) continue;

                float distance = (interactBuffer[i].ClosestPoint(center) - center).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = candidate;
                }
            }

            if (best != null) best.Interact(this);
        }

        // Checkpoint: statik yüzeyde hareketsiz durma bilgisi

        private void ReportStillness(float dt)
        {
            CheckpointService service = CheckpointService.Instance;
            if (service == null) return;

            bool still = character.isGrounded && ground.Speed < stillSpeedLimit && StaticLandableBelow();
            service.NotifyStill(transform.position, transform.rotation, still, dt);
        }

        private bool StaticLandableBelow()
        {
            if (transform.position.y <= waterHeight + 0.05f) return false;

            Vector3 origin = transform.position + Vector3.up * character.center.y;
            float distance = character.center.y + 0.3f;
            if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, distance, groundMask, QueryTriggerInteraction.Ignore))
                return false;

            if (hit.normal.y <= tuning.landableNormalY) return false;
            Rigidbody body = hit.collider.attachedRigidbody;
            return body == null || body.isKinematic;
        }

        // Zıplama ve düşme: A ile kanat açma

        private void UpdateJumping(float dt)
        {
            FlightInput input = inputReader.ReadFlight();

            // Hazırlık: Jump_Start süresi dolunca fırlat
            if (!jumpLaunched)
            {
                stateTimer -= dt;
                if (stateTimer <= 0f)
                {
                    jumpLaunched = true;
                    verticalVelocity = tuning.jumpVelocity;
                }
            }
            else
            {
                verticalVelocity -= tuning.gravity * dt;
                stateTimer += dt;
            }

            // Takeoff: fırlamadan sonra A
            if (jumpLaunched && input.flapPressed)
            {
                float horizontalSpeed = new Vector2(airVelocity.x, airVelocity.z).magnitude;
                bool running = input.thrust && horizontalSpeed > tuning.walkSpeed * 1.1f;
                BeginFlying(false, running, horizontalSpeed);
                return;
            }

            MoveInAir(dt);
        }

        private void UpdateFalling(float dt)
        {
            FlightInput input = inputReader.ReadFlight();
            stateTimer += dt;
            verticalVelocity -= tuning.gravity * dt;

            // WingOpen: düşerken A
            if (input.flapPressed && stateTimer >= fallWingOpenDelay)
            {
                float horizontalSpeed = new Vector2(airVelocity.x, airVelocity.z).magnitude;
                BeginFlying(true, false, horizontalSpeed);
                return;
            }

            MoveInAir(dt);
        }

        // Havada serbest hareket (kanat kapalı): yatay hız sabit, dikey yerçekimi

        private void MoveInAir(float dt)
        {
            float impactVertical = verticalVelocity;
            velocity = airVelocity + Vector3.up * verticalVelocity;
            character.Move(velocity * dt);

            // Su teması
            if (transform.position.y <= waterHeight && !character.isGrounded && verticalVelocity < 0f)
            {
                StartBurn();
                return;
            }

            // Yere değme
            bool landed = character.isGrounded && impactVertical <= 0f && (jumpLaunched || state == StorkState.Falling);
            if (!landed) return;

            Vector3 impact = new Vector3(airVelocity.x, impactVertical, airVelocity.z);
            CrashOutcome outcome = CrashRules.Evaluate(tuning, impact, Vector3.up, false);
            if (outcome == CrashOutcome.Crash) StartBurn();
            else BeginLanding(false, stateTimer >= minLandAnimAirTime);
        }

        // Uçuşa geçiş: Takeoff (zıplamadan) ya da WingOpen (düşerken)

        private void BeginFlying(bool wingOpen, bool running, float horizontalSpeed)
        {
            float heading = transform.eulerAngles.y;
            if (horizontalSpeed > 0.5f) heading = Mathf.Atan2(airVelocity.x, airVelocity.z) * Mathf.Rad2Deg;

            flight.Reset(transform.position, heading, 0f, 0f);
            if (wingOpen)
            {
                flight.BeginGlide(horizontalSpeed);
                WingOpenStarted?.Invoke();
            }
            else
            {
                flight.BeginTakeoff(running);
                TakeoffStarted?.Invoke();
            }

            state = StorkState.Flying;
            skimTimer = 0f;
            wasInThermal = false;
            lean = 0f;
        }

        // Uçuş

        private void UpdateFlying(float dt)
        {
            FlightInput input = inputReader.ReadFlight();
            lean = input.stick.x;

            // Çevre ve model adımı
            flight.Position = transform.position;
            FlightEnvironment env = BuildEnvironment();
            HandleThermalEntry(env);
            flight.Step(dt, input, env);

            // Su teması: konumu hareketten önce düzelt
            if (skimTimer > 0f) skimTimer -= dt;
            if (skimTimer <= 0f && flight.Position.y <= waterHeight)
            {
                if (HandleWaterContact()) return;
            }

            // Hareket
            Vector3 flightVelocity = flight.Velocity;
            hitPending = false;
            hitIntoSpeed = 0f;
            Vector3 delta = flight.Position - transform.position;
            transform.rotation = Quaternion.Euler(0f, flight.Heading, 0f);
            character.Move(delta);
            flight.Position = transform.position;
            velocity = flightVelocity;

            // Temas sonucu
            if (hitPending) ResolveFlightHit(flightVelocity);
        }

        // Çevre: su seviyesi, altındaki yüzey, yer etkisi, termik

        private FlightEnvironment BuildEnvironment()
        {
            Vector3 position = transform.position;
            float centerY = character.center.y;
            float waterDistance = position.y - waterHeight;

            float height = waterDistance;
            bool surfaceIsLevel = true;
            Vector3 origin = position + Vector3.up * centerY;
            if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, surfaceProbeDistance, groundMask, QueryTriggerInteraction.Ignore))
            {
                float groundDistance = Mathf.Max(0f, hit.distance - centerY);
                if (groundDistance < waterDistance)
                {
                    height = groundDistance;
                    surfaceIsLevel = hit.normal.y > tuning.groundEffectNormalY;
                }
            }

            float lift;
            Thermal thermal;
            bool inThermal = Thermal.TrySample(position, out lift, out thermal);
            currentThermal = thermal;

            FlightEnvironment env = default;
            env.waterHeight = waterHeight;
            env.heightAboveSurface = height;
            env.groundEffectSurface = height <= tuning.groundEffectHeight && surfaceIsLevel;
            env.thermalLift = inThermal ? lift : 0f;
            env.inThermal = inThermal;
            return env;
        }

        private void HandleThermalEntry(FlightEnvironment env)
        {
            if (env.inThermal && !wasInThermal)
            {
                CheckpointService service = CheckpointService.Instance;
                if (service != null) service.Register(transform.position, transform.rotation, true);
                if (currentThermal != null) Thermal.RaiseEntered(currentThermal);
            }
            wasInThermal = env.inThermal;
        }

        // Su teması: true dönerse bu karede uçuş adımı bitmiştir (yanma)

        private bool HandleWaterContact()
        {
            Vector3 flightVelocity = flight.Velocity;
            float angle = CrashRules.EntryAngleDeg(flightVelocity, Vector3.up);
            CrashOutcome outcome = CrashRules.Evaluate(tuning, flightVelocity, Vector3.up, true, angle);

            if (outcome == CrashOutcome.WaterSkim)
            {
                Vector3 position = flight.Position;
                position.y = waterHeight + tuning.skimLift;
                float keptRoll = flight.Roll;
                flight.Reset(position, flight.Heading, flight.V * (1f - tuning.skimSpeedLoss), Mathf.Max(flight.Pitch, 0f));
                flight.SetRoll(keptRoll);
                skimTimer = tuning.skimDuration;
                WaterSkimStarted?.Invoke();
                StorkEvents.RaiseWaterScrape();
                return false;
            }

            if (CrashRules.LeadsToBurn(outcome))
            {
                StartBurn();
                return true;
            }

            return false;
        }

        // Katı yüzeye temas: iniş, kapaklanma, yanma ya da sıyırma

        private void ResolveFlightHit(Vector3 flightVelocity)
        {
            CrashOutcome outcome = CrashRules.Evaluate(tuning, flightVelocity, hitNormal, false);
            switch (outcome)
            {
                case CrashOutcome.Landing:
                    BeginLanding(true, true);
                    break;
                case CrashOutcome.Crash:
                    StartBurn();
                    break;
                case CrashOutcome.Burn:
                    StartBurn();
                    break;
            }
        }

        public void OnControllerColliderHit(ControllerColliderHit hit)
        {
            if (state != StorkState.Flying) return;

            float into = -Vector3.Dot(flight.Velocity, hit.normal);
            if (!hitPending || into > hitIntoSpeed)
            {
                hitPending = true;
                hitNormal = hit.normal;
                hitIntoSpeed = into;
            }
        }

        // İniş

        private void BeginLanding(bool fromFlight, bool playAnimation)
        {
            state = StorkState.Landing;
            stateTimer = landingDuration;
            airVelocity = Vector3.zero;
            verticalVelocity = -groundStickSpeed;
            velocity = Vector3.zero;
            ground.Reset(transform.eulerAngles.y);
            ungroundedTime = 0f;

            if (!playAnimation) return; // kısa basamak inişinde tetik gönderilmez (tetik takılı kalmasın)
            if (fromFlight) LandStarted?.Invoke();
            else LandSoftStarted?.Invoke();
        }

        private void UpdateLanding(float dt)
        {
            // Konma sırasında hafif yerçekimi, girdi yok
            verticalVelocity -= tuning.gravity * dt;
            character.Move(Vector3.up * verticalVelocity * dt);
            if (character.isGrounded) verticalVelocity = -groundStickSpeed;

            StaminaRegenerate(dt, StaminaRegen.Landed);
            ReportStillness(dt);

            stateTimer -= dt;
            if (stateTimer <= 0f) state = StorkState.Grounded;
        }

        // Yanma: Crash animasyonu, kararma, yeniden doğma

        private void StartBurn()
        {
            state = StorkState.Crashed;
            stateTimer = tuning.crashDuration;
            velocity = Vector3.zero;
            airVelocity = Vector3.zero;
            verticalVelocity = 0f;
            CrashStarted?.Invoke();
            StorkEvents.RaiseCrash();
        }

        private void UpdateCrashed(float dt)
        {
            // Yanma sırasında yer çekimiyle düşmeye devam et
            verticalVelocity = character.isGrounded ? -groundStickSpeed : verticalVelocity - tuning.gravity * dt;
            character.Move(Vector3.up * (verticalVelocity * dt));

            stateTimer -= dt;
            if (stateTimer > 0f) return;

            state = StorkState.Respawning;
            StartCoroutine(RespawnRoutine());
        }

        private IEnumerator RespawnRoutine()
        {
            ScreenFader fader = ScreenFader.Instance;
            if (fader != null) yield return fader.FadeOut();

            // Nokta seçimi
            Vector3 position = spawnPosition;
            Quaternion rotation = spawnRotation;
            bool inThermal = false;
            CheckpointService service = CheckpointService.Instance;
            if (service != null)
            {
                CheckpointPoint point = service.Respawn();
                if (point.valid)
                {
                    position = point.position;
                    rotation = point.rotation;
                    inThermal = point.inThermal;
                }
            }
            else
            {
                StorkEvents.RaiseRespawn();
            }

            Teleport(position, rotation);
            stamina.Refill();
            ResetMotion();
            float heading = rotation.eulerAngles.y;

            if (inThermal)
            {
                flight.Reset(position, heading, 0f, 0f);
                state = StorkState.Flying;
                wasInThermal = true;
                skimTimer = 0f;
            }
            else
            {
                ground.Reset(heading);
                state = StorkState.Grounded;
            }

            Respawned?.Invoke();
            if (fader != null) yield return fader.FadeIn();
        }

        private void Teleport(Vector3 position, Quaternion rotation)
        {
            character.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, rotation.eulerAngles.y, 0f));
            character.enabled = true;
        }

        private void ResetMotion()
        {
            velocity = Vector3.zero;
            airVelocity = Vector3.zero;
            verticalVelocity = 0f;
            ungroundedTime = 0f;
            hitPending = false;
            lean = 0f;
        }

        // Yardımcılar

        private void StaminaRegenerate(float dt, StaminaRegen source)
        {
            stamina.Regenerate(dt, source);
        }

        private float CameraYaw()
        {
            Transform view = cameraTransform;
            if (view == null && Camera.main != null) view = Camera.main.transform;
            return view != null ? view.eulerAngles.y : transform.eulerAngles.y;
        }

        private void UpdateVisual(float dt)
        {
            if (visualRoot == null) return;

            Quaternion target = Quaternion.identity;
            if (state == StorkState.Flying)
                target = Quaternion.Euler(-flight.Pitch * pitchVisualScale, 0f, -flight.Roll * rollVisualScale);

            float t = 1f - Mathf.Exp(-visualSmoothing * dt);
            visualRoot.localRotation = Quaternion.Slerp(visualRoot.localRotation, target, t);
        }

        // Olay köprüleri

        private void OnFlightFlap()
        {
            FlapStarted?.Invoke();
            StorkEvents.RaiseFlap();
        }

        private void OnIdleVariantDue()
        {
            if (state == StorkState.Grounded) IdleVariantStarted?.Invoke();
        }
    }
}

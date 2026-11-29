using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Storky.Player
{
    /// <summary>
    /// Cinemachine 3 ile iki kameralı sistem: Yer (serbest yörünge) ve Hava (uçuş yönüne kilitli sert takip).
    /// Kamera nesneleri Awake'te kodla kurulur, hedef StorkController'dır (docs/TEKNIK_TASARIM.md bölüm 9).
    /// </summary>
    public sealed class StorkCameraRig : MonoBehaviour
    {
        // Ayarlar
        [Header("Ayarlar")]
        [SerializeField] private CameraSettings settings = new CameraSettings();
        [SerializeField] private StorkController target;

        // Kamera davranışı (bölüm 9 sayıları)
        [Header("Davranış")]
        [SerializeField] private float blendSeconds = 0.5f;
        [SerializeField] private float fovSlow = 60f;
        [SerializeField] private float fovFast = 75f;
        [SerializeField] private float speedSlow = 13f;
        [SerializeField] private float speedFast = 25f;
        [SerializeField] private float targetHeight = 1f;
        [SerializeField] private float returnSeconds = 0.6f;
        [SerializeField] private float glanceYawMax = 100f;
        [SerializeField] private float glancePitchMax = 50f;
        [SerializeField] private float mouseDegreesPerPixel = 0.12f;
        [SerializeField] private float stickDegreesPerSecond = 140f;

        // Öncelikler
        private const int GroundPriority = 10;
        private const int AirPriority = 20;

        // Kameralar
        private CinemachineBrain brain;
        private CinemachineCamera groundCamera;
        private CinemachineCamera airCamera;
        private CinemachineOrbitalFollow orbital;
        private CinemachineFollow airFollow;

        // Hedef nesneleri
        private Transform cameraTarget;
        private Transform airPivot;
        private StorkInputReader inputReader;

        // Durum
        private bool airActive;
        private float speedFactor;
        private float pullbackMeters;
        private float dutch;
        private float glanceYaw;
        private float glancePitch;
        private float glanceYawVelocity;
        private float glancePitchVelocity;
        private bool groundSnapped;

        // Yaşam döngüsü
        private void Awake()
        {
            settings.Clamp();
            BuildCameras();
            BindTarget();
            Apply(settings);
        }

        private void OnDestroy()
        {
            if (cameraTarget != null && cameraTarget.parent == null) Destroy(cameraTarget.gameObject);
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                BindTarget();
                if (target == null) return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            if (!groundSnapped) { SnapGroundToHeading(); groundSnapped = true; }

            UpdateMode();
            UpdateSpeedFeel(dt);
            UpdateGroundLook(dt);
            UpdateAirLook(dt);
            UpdateLens(dt);
        }

        // Kurulum

        private void BuildCameras()
        {
            Camera main = Camera.main;
            if (main == null) main = FindFirstObjectByType<Camera>();
            if (main == null)
            {
                GameObject cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                main = cameraObject.AddComponent<Camera>();
                cameraObject.AddComponent<AudioListener>();
            }

            brain = main.GetComponent<CinemachineBrain>();
            if (brain == null) brain = main.gameObject.AddComponent<CinemachineBrain>();
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, blendSeconds);

            // Yer kamerası
            groundCamera = CreateCamera("GroundCamera", GroundPriority);
            orbital = groundCamera.gameObject.AddComponent<CinemachineOrbitalFollow>();
            orbital.OrbitStyle = CinemachineOrbitalFollow.OrbitStyles.Sphere;
            orbital.TrackerSettings.BindingMode = BindingMode.WorldSpace;
            orbital.TrackerSettings.PositionDamping = new Vector3(0.3f, 0.3f, 0.3f);
            orbital.HorizontalAxis.Range = new Vector2(-180f, 180f);
            orbital.HorizontalAxis.Wrap = true;
            orbital.HorizontalAxis.Recentering.Enabled = false;
            orbital.VerticalAxis.Range = new Vector2(-10f, 70f);
            orbital.VerticalAxis.Wrap = false;
            orbital.VerticalAxis.Recentering.Enabled = false;
            CinemachineRotationComposer groundComposer = groundCamera.gameObject.AddComponent<CinemachineRotationComposer>();
            groundComposer.Damping = new Vector2(0.2f, 0.2f);

            // Hava kamerası
            airCamera = CreateCamera("AirCamera", 0);
            airFollow = airCamera.gameObject.AddComponent<CinemachineFollow>();
            airFollow.TrackerSettings.BindingMode = BindingMode.LockToTargetNoRoll;
            airFollow.TrackerSettings.PositionDamping = new Vector3(0.05f, 0.05f, 0.05f);
            CinemachineRotationComposer airComposer = airCamera.gameObject.AddComponent<CinemachineRotationComposer>();
            airComposer.Damping = new Vector2(0.05f, 0.05f);
        }

        private CinemachineCamera CreateCamera(string objectName, int priority)
        {
            GameObject cameraObject = new GameObject(objectName);
            cameraObject.transform.SetParent(transform, false);
            CinemachineCamera cinemachineCamera = cameraObject.AddComponent<CinemachineCamera>();
            cinemachineCamera.Priority.Enabled = true;
            cinemachineCamera.Priority.Value = priority;
            cinemachineCamera.Lens.FieldOfView = fovSlow;
            return cinemachineCamera;
        }

        private void BindTarget()
        {
            if (target == null) target = FindFirstObjectByType<StorkController>();
            if (target == null) return;

            inputReader = target.GetComponent<StorkInputReader>();

            // Leylek içinde "CameraTarget" ve hava bakış ekseni
            cameraTarget = target.transform.Find("CameraTarget");
            if (cameraTarget == null)
            {
                cameraTarget = new GameObject("CameraTarget").transform;
                cameraTarget.SetParent(target.transform, false);
            }
            cameraTarget.localPosition = Vector3.up * targetHeight;

            airPivot = cameraTarget.Find("AirPivot");
            if (airPivot == null)
            {
                airPivot = new GameObject("AirPivot").transform;
                airPivot.SetParent(cameraTarget, false);
            }
            airPivot.localRotation = Quaternion.identity;

            groundCamera.Follow = cameraTarget;
            groundCamera.LookAt = cameraTarget;
            airCamera.Follow = airPivot;
            airCamera.LookAt = cameraTarget;

            SnapGroundToHeading();
            ApplyInvert();
        }

        // Ayarlar

        /// <summary>Ayarlar menüsü çağırır; mesafe, yükseklik, hızla uzaklaşma, yatış ve Y ters değerlerini uygular.</summary>
        public void Apply(CameraSettings s)
        {
            if (s == null) return;
            if (!ReferenceEquals(s, settings)) settings = s;
            settings.Clamp();

            // Yer kamerası: yarıçap ve dikey açı
            float angle = Mathf.Atan2(settings.height, Mathf.Max(settings.distance, 0.01f)) * Mathf.Rad2Deg;
            if (orbital != null)
            {
                orbital.Radius = GroundRadius();
                orbital.VerticalAxis.Center = angle;
                orbital.VerticalAxis.Value = angle;
            }

            ApplyInvert();
            ApplyAirOffset();
        }

        private void ApplyInvert()
        {
            if (inputReader != null) inputReader.InvertLookY = settings.invertY;
        }

        private float GroundRadius()
        {
            float d = Mathf.Max(settings.distance, 0.01f);
            return Mathf.Max(0.5f, Mathf.Sqrt(d * d + settings.height * settings.height));
        }

        private void ApplyAirOffset()
        {
            if (airFollow == null) return;
            airFollow.FollowOffset = new Vector3(0f, settings.height, -(settings.distance + pullbackMeters));
        }

        // Mod seçimi

        private void UpdateMode()
        {
            bool flying = target.State == StorkState.Flying;
            if (flying == airActive) return;

            airActive = flying;
            airCamera.Priority.Value = flying ? AirPriority : 0;

            if (flying)
            {
                glanceYaw = 0f;
                glancePitch = 0f;
            }
            else
            {
                SnapGroundToHeading();
            }
        }

        private void SnapGroundToHeading()
        {
            if (orbital == null || target == null) return;
            orbital.HorizontalAxis.Value = Mathf.DeltaAngle(0f, target.transform.eulerAngles.y);
        }

        // Hız hissi: mesafe ve FOV

        private void UpdateSpeedFeel(float dt)
        {
            float targetFactor = airActive ? Mathf.InverseLerp(speedSlow, speedFast, target.FlightV) : 0f;
            speedFactor = Mathf.Lerp(speedFactor, targetFactor, 1f - Mathf.Exp(-3f * dt));
            pullbackMeters = settings.MaxSpeedPullbackMeters * speedFactor;
            ApplyAirOffset();
        }

        // Bakış girdisi (CinemachineInputAxisController kullanılmaz)

        private Vector2 ReadLookStep(float dt)
        {
            if (inputReader == null) return Vector2.zero;

            Vector2 look = inputReader.Look;
            if (look.sqrMagnitude < 0.0001f) return Vector2.zero;

            // Fare karesel piksel farkıdır, çubuk süreyle çarpılır
            Mouse mouse = Mouse.current;
            bool fromMouse = mouse != null && mouse.delta.ReadValue().sqrMagnitude > 0f;
            return fromMouse ? look * mouseDegreesPerPixel : look * (stickDegreesPerSecond * dt);
        }

        private void UpdateGroundLook(float dt)
        {
            if (airActive || orbital == null) return;

            Vector2 step = ReadLookStep(dt);
            if (step == Vector2.zero) return;

            orbital.HorizontalAxis.Value = Mathf.DeltaAngle(0f, orbital.HorizontalAxis.Value + step.x);
            orbital.VerticalAxis.Value = Mathf.Clamp(orbital.VerticalAxis.Value - step.y, orbital.VerticalAxis.Range.x, orbital.VerticalAxis.Range.y);
        }

        private void UpdateAirLook(float dt)
        {
            if (!airActive || airPivot == null) return;

            Vector2 step = ReadLookStep(dt);
            if (step != Vector2.zero)
            {
                glanceYaw = Mathf.Clamp(glanceYaw + step.x, -glanceYawMax, glanceYawMax);
                glancePitch = Mathf.Clamp(glancePitch - step.y, -glancePitchMax, glancePitchMax);
                glanceYawVelocity = 0f;
                glancePitchVelocity = 0f;
            }
            else
            {
                // Bırakınca yaklaşık returnSeconds içinde merkeze döner
                float smooth = returnSeconds * 0.33f;
                glanceYaw = Mathf.SmoothDamp(glanceYaw, 0f, ref glanceYawVelocity, smooth, Mathf.Infinity, dt);
                glancePitch = Mathf.SmoothDamp(glancePitch, 0f, ref glancePitchVelocity, smooth, Mathf.Infinity, dt);
            }

            airPivot.localRotation = Quaternion.Euler(glancePitch, glanceYaw, 0f);
        }

        // Mercek: FOV ve yatış (Dutch)

        private void UpdateLens(float dt)
        {
            float fov = Mathf.Lerp(fovSlow, fovFast, speedFactor);
            groundCamera.Lens.FieldOfView = fov;
            airCamera.Lens.FieldOfView = fov;

            // Kamera sağa yatınca ufuk de leylekle aynı yöne eğilir; ters dönmeyi sınırla
            float limit = settings.flightRollMax;
            float wanted = airActive ? -target.Roll * (settings.flightRollMax / 45f) : 0f;
            wanted = Mathf.Clamp(wanted, -limit, limit);
            dutch = Mathf.Lerp(dutch, wanted, 1f - Mathf.Exp(-8f * dt));
            airCamera.Lens.Dutch = dutch;
            groundCamera.Lens.Dutch = 0f;
        }
    }
}

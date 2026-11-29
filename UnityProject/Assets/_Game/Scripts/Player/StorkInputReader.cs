using UnityEngine;
using UnityEngine.InputSystem;

namespace Storky.Player
{
    /// <summary>
    /// Storky.inputactions dosyasını okuyup FlightInput ve GroundInput yapılarına çevirir.
    /// Kenar (basıldı) bayrakları Update'te yakalanır ve okunana kadar saklanır;
    /// böylece bir fizik karesi kaybolsa bile basış kaçmaz.
    /// </summary>
    public sealed class StorkInputReader : MonoBehaviour
    {
        // Ayarlar: ayarlar menüsü bu alanları yazar
        public float MouseSensitivity = 1f;
        public float StickSensitivity = 1f;
        public bool InvertLookY;

        // Girdi kaynağı
        [SerializeField] private InputActionAsset actions;

        // Eylemler
        private InputAction move;
        private InputAction look;
        private InputAction jump;
        private InputAction thrust;
        private InputAction brake;
        private InputAction rollLeft;
        private InputAction rollRight;
        private InputAction interact;
        private InputAction pause;

        // Durum: kenar bayrakları ve engelleme
        private bool jumpLatched;
        private bool interactLatched;
        private bool inputBlocked;

        // Genel durum
        /// <summary>Doğruysa (duraklatma menüsü, ara sahne) bütün oyun girdisi sıfır döner. Pause etkilenmez.</summary>
        public bool InputBlocked
        {
            get { return inputBlocked; }
            set
            {
                inputBlocked = value;
                if (value)
                {
                    jumpLatched = false;
                    interactLatched = false;
                }
            }
        }

        /// <summary>Bu karede Pause basıldı mı (engellenmekten etkilenmez, menüyü kapatmak için gerekir).</summary>
        public bool PausePressedThisFrame
        {
            get { return pause != null && pause.WasPressedThisFrame(); }
        }

        /// <summary>
        /// Kamera bakışı. Fare: bu karenin piksel farkı çarpı MouseSensitivity.
        /// Çubuk: -1..1 değeri çarpı StickSensitivity (süre ile çarpmak kameraya aittir).
        /// InvertLookY açıksa y işareti çevrilir.
        /// </summary>
        public Vector2 Look
        {
            get
            {
                if (inputBlocked || look == null) return Vector2.zero;

                Vector2 raw = look.ReadValue<Vector2>();
                InputControl active = look.activeControl;
                bool fromMouse = active != null && active.device is Mouse;
                Vector2 scaled = raw * (fromMouse ? MouseSensitivity : StickSensitivity);
                if (InvertLookY) scaled.y = -scaled.y;
                return scaled;
            }
        }

        // Yaşam döngüsü
        private void Awake()
        {
            if (actions == null)
            {
                Debug.LogError("StorkInputReader: InputActionAsset atanmadı (Storky.inputactions).", this);
                return;
            }

            InputActionMap stork = actions.FindActionMap("Stork", true);
            move = stork.FindAction("Move", true);
            look = stork.FindAction("Look", true);
            jump = stork.FindAction("Jump", true);
            thrust = stork.FindAction("Thrust", true);
            brake = stork.FindAction("Brake", true);
            rollLeft = stork.FindAction("RollLeft", true);
            rollRight = stork.FindAction("RollRight", true);
            interact = stork.FindAction("Interact", true);
            pause = stork.FindAction("Pause", true);
        }

        private void OnEnable()
        {
            if (actions != null) actions.FindActionMap("Stork", true).Enable();
        }

        private void OnDisable()
        {
            if (actions != null) actions.FindActionMap("Stork", true).Disable();
        }

        private void Update()
        {
            // Kenar bayraklarını yakala; okuyucu tüketene kadar kalır
            if (inputBlocked || jump == null) return;
            if (jump.WasPressedThisFrame()) jumpLatched = true;
            if (interact.WasPressedThisFrame()) interactLatched = true;
        }

        // Okuma: denetleyici kendi zamanında çağırır
        /// <summary>Havada girdi. flapPressed bayrağı okununca tüketilir.</summary>
        public FlightInput ReadFlight()
        {
            FlightInput input = default;
            if (inputBlocked || move == null)
            {
                jumpLatched = false;
                return input;
            }

            input.stick = move.ReadValue<Vector2>();
            input.flapPressed = jumpLatched;
            input.thrust = thrust.IsPressed();
            input.brake = brake.IsPressed();
            input.rollLeft = rollLeft.IsPressed();
            input.rollRight = rollRight.IsPressed();

            jumpLatched = false;
            return input;
        }

        /// <summary>Yerde girdi. jumpPressed ve interactPressed bayrakları okununca tüketilir.</summary>
        public GroundInput ReadGround()
        {
            GroundInput input = default;
            if (inputBlocked || move == null)
            {
                jumpLatched = false;
                interactLatched = false;
                return input;
            }

            input.move = move.ReadValue<Vector2>();
            input.run = thrust.IsPressed();
            input.jumpPressed = jumpLatched;
            input.interactPressed = interactLatched;

            jumpLatched = false;
            interactLatched = false;
            return input;
        }
    }
}

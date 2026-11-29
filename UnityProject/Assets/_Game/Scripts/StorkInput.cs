using UnityEngine;
using UnityEngine.InputSystem;
using Cursor = UnityEngine.Cursor;

namespace Storky
{
    // Eylem kurulumu, eylem okuma, cihaz ailesi ve imleç yönetimi
    public sealed class StorkInput
    {
        // Eylemler ve durum
        public InputActionMap Map { get; private set; }
        public InputAction Move, Look, Flap, Dive, Roll, Pause;
        public string Family { get; private set; } = "Keyboard";
        readonly InputActionAsset ownedAsset;
        CursorLockMode previousCursorLock;
        bool previousCursorVisible;

        // Kurulum: asset doluysa ondan, boşsa kod-içi yedekten
        public StorkInput(InputActionAsset actions)
        {
            if (actions)
            {
                ownedAsset = Object.Instantiate(actions);
                Map = ownedAsset.FindActionMap("Stork");
                if (Map != null)
                {
                    Move = Map.FindAction("Move", true); Look = Map.FindAction("Look", true);
                    Flap = Map.FindAction("Flap", true); Dive = Map.FindAction("Dive", true);
                    Roll = Map.FindAction("AirRoll", true); Pause = Map.FindAction("Pause", true);
                }
                else
                {
                    Object.Destroy(ownedAsset);
                    ownedAsset = null;
                }
            }
            if (Map == null) BuildFallback();
            foreach (var a in Map.actions) a.performed += DetectDevice;
            InputSystem.onDeviceChange += DeviceChanged;
            if (Gamepad.current != null) SetDevice(Gamepad.current);
        }

        void BuildFallback()
        {
            Map = new InputActionMap("Stork");
            Move = Map.AddAction("Move", InputActionType.Value);
            Move.AddCompositeBinding("2DVector").With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s").With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
            Move.AddBinding("<Gamepad>/leftStick").WithProcessor("stickDeadzone(min=0.16,max=0.95)");
            Look = Map.AddAction("Look", InputActionType.Value);
            Look.AddBinding("<Mouse>/delta"); Look.AddBinding("<Gamepad>/rightStick").WithProcessor("stickDeadzone(min=0.16,max=0.95)");
            Flap = Button("Flap", "<Keyboard>/space", "<Gamepad>/buttonSouth");
            Dive = Button("Dive", "<Keyboard>/leftShift", "<Gamepad>/buttonEast");
            Roll = Map.AddAction("AirRoll", InputActionType.Value);
            Roll.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/q").With("Positive", "<Keyboard>/e");
            Roll.AddCompositeBinding("1DAxis").With("Negative", "<Gamepad>/leftShoulder").With("Positive", "<Gamepad>/rightShoulder");
            Pause = Button("Pause", "<Keyboard>/escape", "<Gamepad>/start");
        }

        InputAction Button(string name, params string[] bindings)
        {
            var action = Map.AddAction(name, InputActionType.Button);
            foreach (string binding in bindings) action.AddBinding(binding);
            return action;
        }

        // Etkinleştirme ve yok etme
        public void Enable()
        {
            Map?.Enable();
            previousCursorLock = Cursor.lockState; previousCursorVisible = Cursor.visible;
        }

        public void Disable() { Map?.Disable(); }

        public void RestoreCursor()
        {
            Cursor.lockState = previousCursorLock; Cursor.visible = previousCursorVisible;
        }

        public void Dispose()
        {
            InputSystem.onDeviceChange -= DeviceChanged;
            if (ownedAsset) Object.Destroy(ownedAsset); else Map?.Dispose();
        }

        // İmleç ve giriş cihazı
        public void SetCursor(bool locked) { Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None; Cursor.visible = !locked; }

        void DeviceChanged(InputDevice device, InputDeviceChange change)
        {
            if(device is Gamepad && (change==InputDeviceChange.Removed || change==InputDeviceChange.Disconnected)) Family="Keyboard";
        }

        void DetectDevice(InputAction.CallbackContext context)
        {
            if(context.control.device is Mouse && context.ReadValueAsObject() is Vector2 v && v.sqrMagnitude<1) return;
            SetDevice(context.control.device);
        }

        void SetDevice(InputDevice device)
        {
            if (!(device is Gamepad)) {Family="Keyboard";return;}
            string id=(device.layout+" "+device.description.product+" "+device.description.manufacturer).ToLowerInvariant();
            Family=id.Contains("dual")||id.Contains("playstation")?"PlayStation":id.Contains("switch")||id.Contains("nintendo")?"Switch":"Xbox";
        }
    }
}

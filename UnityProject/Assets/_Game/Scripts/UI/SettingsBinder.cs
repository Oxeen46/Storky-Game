using Storky.Player;
using UnityEngine;

namespace Storky.UI
{
    // Ayarlar menüsü değişimlerini kamera rig'ine ve girdi okuyucuya aktaran yapıştırıcı
    public sealed class SettingsBinder : MonoBehaviour
    {
        // Bağlantılar
        [SerializeField] private SettingsMenu menu;
        private StorkCameraRig rig;
        private StorkInputReader reader;

        // Yaşam döngüsü
        private void OnEnable()
        {
            if (menu == null) menu = GetComponent<SettingsMenu>();
            if (menu != null) menu.Changed += OnChanged;
        }

        private void OnDisable()
        {
            if (menu != null) menu.Changed -= OnChanged;
        }

        private void Start()
        {
            if (menu != null) OnChanged(menu.Current);
        }

        // Ayarları uygulama
        private void OnChanged(GameSettings s)
        {
            if (s == null) return;
            if (rig == null) rig = FindFirstObjectByType<StorkCameraRig>();
            if (reader == null) reader = FindFirstObjectByType<StorkInputReader>();
            if (reader != null)
            {
                reader.MouseSensitivity = s.mouseSensitivity;
                reader.StickSensitivity = s.stickSensitivity;
                reader.InvertLookY = s.invertLookY;
            }
            if (rig != null) rig.Apply(s.ToCameraSettings());
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using Storky.Player;
using UnityEngine;
using UnityEngine.UIElements;

namespace Storky.UI
{
    /// <summary>
    /// Duraklatma ve ayarlar menüsü (UI Toolkit). Pause ile açılır, oyunu durdurur, girdiyi engeller.
    /// Değişiklikler anında GameSettings'e yazılır, kaydedilir ve Changed olayıyla duyurulur;
    /// kamera ve girdi bağlantısını sahne sistemi yapar.
    /// </summary>
    public sealed class SettingsMenu : MonoBehaviour
    {
        // Bağlantılar
        [SerializeField] private StorkInputReader inputReader;
        [SerializeField] private VisualTreeAsset visualTree;
        [SerializeField] private StyleSheet styleSheet;

        // Olaylar
        /// <summary>Ayarlar değişince (ve açılışta, yüklemeden sonra) tetiklenir.</summary>
        public event Action<GameSettings> Changed;

        // Ayarlar
        private GameSettings settings;

        // Arayüz
        private UIDocument document;
        private VisualElement overlay;
        private bool built;
        private bool refreshing;

        // Kontroller
        private Slider master, ambient, music, mouse, stick, camDistance, camHeight, camPullback, camRoll;
        private Toggle fullscreen, vSync, fpsUnlimited, invertY;
        private SliderInt fps;
        private DropdownField resolution, quality;
        private Button resumeButton, resetButton, quitButton;

        // Çözünürlük seçenekleri
        private readonly List<string> resolutionLabels = new List<string>();
        private readonly List<int> resolutionIndices = new List<int>();

        // Duraklatma durumu
        private bool open;
        private float previousTimeScale = 1f;
        private CursorLockMode previousLock;
        private bool previousCursorVisible;

        // Genel durum
        public GameSettings Current => settings;
        public bool IsOpen => open;

        // Yaşam döngüsü
        private IEnumerator Start()
        {
            if (inputReader == null) inputReader = FindFirstObjectByType<StorkInputReader>();

            // Kayıtlı ayarları yükle ve uygula
            settings = GameSettings.Load();
            settings.ApplyDisplay();

            // UIDocument bir kare sonra kök öğesini verir
            GameObject host = new GameObject("SettingsMenuDocument");
            host.transform.SetParent(transform, false);
            host.SetActive(false);
            document = host.AddComponent<UIDocument>();
            PanelSettings panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("StorkyHudTheme");
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(1920, 1080);
            panel.sortingOrder = 100f;
            document.panelSettings = panel;
            host.SetActive(true);
            yield return null;

            Build(document.rootVisualElement);
            Refresh();
            SetOpen(false);
            Changed?.Invoke(settings);
        }

        private void Update()
        {
            if (!built || inputReader == null) return;
            if (inputReader.PausePressedThisFrame) SetOpen(!open);
        }

        private void OnDisable()
        {
            if (open) SetOpen(false);
        }

        private void OnDestroy()
        {
            if (document != null && document.panelSettings != null) Destroy(document.panelSettings);
        }

        // Açma ve kapama
        private void SetOpen(bool value)
        {
            if (value && !open)
            {
                previousTimeScale = Time.timeScale;
                previousLock = UnityEngine.Cursor.lockState;
                previousCursorVisible = UnityEngine.Cursor.visible;
                Time.timeScale = 0f;
                UnityEngine.Cursor.lockState = CursorLockMode.None;
                UnityEngine.Cursor.visible = true;
            }
            else if (!value && open)
            {
                Time.timeScale = previousTimeScale <= 0f ? 1f : previousTimeScale;
                UnityEngine.Cursor.lockState = previousLock;
                UnityEngine.Cursor.visible = previousCursorVisible;
                settings.Save();
            }

            open = value;
            if (inputReader != null) inputReader.InputBlocked = value;
            if (overlay != null) overlay.style.display = value ? DisplayStyle.Flex : DisplayStyle.None;
            if (value && resumeButton != null) resumeButton.schedule.Execute(() => resumeButton.Focus());
        }

        // Kurulum
        private void Build(VisualElement root)
        {
            root.style.flexGrow = 1f;

            if (visualTree != null)
            {
                visualTree.CloneTree(root);
                if (styleSheet != null) root.styleSheets.Add(styleSheet);
            }
            else
            {
                BuildFallback(root);
            }

            overlay = root.Q<VisualElement>("menu-overlay");
            overlay.style.flexGrow = 1f;

            // Kontrolleri bul
            master = root.Q<Slider>("master");
            ambient = root.Q<Slider>("ambient");
            music = root.Q<Slider>("music");
            fullscreen = root.Q<Toggle>("fullscreen");
            resolution = root.Q<DropdownField>("resolution");
            vSync = root.Q<Toggle>("vsync");
            fpsUnlimited = root.Q<Toggle>("fps-unlimited");
            fps = root.Q<SliderInt>("fps");
            quality = root.Q<DropdownField>("quality");
            mouse = root.Q<Slider>("mouse");
            stick = root.Q<Slider>("stick");
            invertY = root.Q<Toggle>("invert-y");
            camDistance = root.Q<Slider>("cam-distance");
            camHeight = root.Q<Slider>("cam-height");
            camPullback = root.Q<Slider>("cam-pullback");
            camRoll = root.Q<Slider>("cam-roll");
            resumeButton = root.Q<Button>("btn-resume");
            resetButton = root.Q<Button>("btn-reset");
            quitButton = root.Q<Button>("btn-quit");

            // Seçenek listeleri
            GameSettings.BuildResolutionChoices(resolutionLabels, resolutionIndices);
            resolution.choices = new List<string>(resolutionLabels);
            quality.choices = new List<string> { "Dengeli", "Yüksek" };

            // Gezinme: hepsi odaklanabilir
            SetFocusable(root);

            // Olaylar
            BindSlider(master, v => settings.masterVolume = v, false);
            BindSlider(ambient, v => settings.ambientVolume = v, false);
            BindSlider(music, v => settings.musicVolume = v, false);
            BindSlider(mouse, v => settings.mouseSensitivity = v, false);
            BindSlider(stick, v => settings.stickSensitivity = v, false);
            BindSlider(camDistance, v => settings.cameraDistance = v, false);
            BindSlider(camHeight, v => settings.cameraHeight = v, false);
            BindSlider(camPullback, v => settings.cameraSpeedPullback = v, false);
            BindSlider(camRoll, v => settings.flightRollMax = v, false);

            BindToggle(fullscreen, v => settings.fullscreen = v, true);
            BindToggle(vSync, v => settings.vSync = v, true);
            BindToggle(invertY, v => settings.invertLookY = v, false);
            BindToggle(fpsUnlimited, v => settings.fpsLimit = v ? GameSettings.FpsUnlimited : Mathf.Clamp(fps.value, GameSettings.FpsMin, GameSettings.FpsMax), true);

            fps.RegisterValueChangedCallback(e =>
            {
                if (refreshing) return;
                settings.fpsLimit = e.newValue;
                OnSettingChanged(true);
            });

            resolution.RegisterValueChangedCallback(e =>
            {
                if (refreshing) return;
                int pick = resolution.index;
                if (pick >= 0 && pick < resolutionIndices.Count) settings.resolutionIndex = resolutionIndices[pick];
                OnSettingChanged(true);
            });

            quality.RegisterValueChangedCallback(e =>
            {
                if (refreshing) return;
                settings.quality = quality.index < 0 ? 0 : quality.index;
                OnSettingChanged(true);
            });

            resumeButton.clicked += () => SetOpen(false);
            resetButton.clicked += OnResetClicked;
            quitButton.clicked += OnQuitClicked;

            built = true;
        }

        private static void SetFocusable(VisualElement root)
        {
            root.Query<BaseField<float>>().ForEach(f => f.focusable = true);
            root.Query<BaseField<int>>().ForEach(f => f.focusable = true);
            root.Query<BaseField<bool>>().ForEach(f => f.focusable = true);
            root.Query<BaseField<string>>().ForEach(f => f.focusable = true);
            root.Query<Button>().ForEach(b => b.focusable = true);
        }

        private void BindSlider(Slider slider, Action<float> write, bool applyDisplay)
        {
            slider.RegisterValueChangedCallback(e =>
            {
                if (refreshing) return;
                write(e.newValue);
                OnSettingChanged(applyDisplay || slider == master);
            });
        }

        private void BindToggle(Toggle toggle, Action<bool> write, bool applyDisplay)
        {
            toggle.RegisterValueChangedCallback(e =>
            {
                if (refreshing) return;
                write(e.newValue);
                OnSettingChanged(applyDisplay);
            });
        }

        // Ayar değişimi
        private void OnSettingChanged(bool applyDisplay)
        {
            settings.Clamp();
            if (applyDisplay) settings.ApplyDisplay();
            UpdateFpsEnabled();
            Changed?.Invoke(settings);
        }

        private void UpdateFpsEnabled()
        {
            fpsUnlimited.SetEnabled(!settings.vSync);
            fps.SetEnabled(!settings.vSync && settings.fpsLimit != GameSettings.FpsUnlimited);
        }

        /// <summary>Kontrolleri ayar değerlerine eşler (olay tetiklemeden).</summary>
        private void Refresh()
        {
            refreshing = true;

            master.value = settings.masterVolume;
            ambient.value = settings.ambientVolume;
            music.value = settings.musicVolume;

            fullscreen.value = settings.fullscreen;
            vSync.value = settings.vSync;
            fpsUnlimited.value = settings.fpsLimit == GameSettings.FpsUnlimited;
            fps.value = settings.fpsLimit == GameSettings.FpsUnlimited ? 144 : settings.fpsLimit;
            quality.index = Mathf.Clamp(settings.quality, 0, 1);

            int resolutionPick = FindResolutionChoice();
            if (resolutionPick >= 0) resolution.index = resolutionPick;

            mouse.value = settings.mouseSensitivity;
            stick.value = settings.stickSensitivity;
            invertY.value = settings.invertLookY;

            camDistance.value = settings.cameraDistance;
            camHeight.value = settings.cameraHeight;
            camPullback.value = settings.cameraSpeedPullback;
            camRoll.value = settings.flightRollMax;

            refreshing = false;
            UpdateFpsEnabled();
        }

        private int FindResolutionChoice()
        {
            if (resolutionIndices.Count == 0) return -1;
            if (settings.resolutionIndex >= 0)
            {
                int stored = resolutionIndices.IndexOf(settings.resolutionIndex);
                if (stored >= 0) return stored;
            }

            string current = Screen.width + " x " + Screen.height;
            int match = resolutionLabels.IndexOf(current);
            return match >= 0 ? match : resolutionLabels.Count - 1;
        }

        // Düğmeler
        private void OnResetClicked()
        {
            settings.ResetToDefaults();
            settings.ApplyDisplay();
            Refresh();
            settings.Save();
            Changed?.Invoke(settings);
        }

        private void OnQuitClicked()
        {
            settings.Save();
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // Yedek arayüz: UXML atanmadıysa aynı adlarla koddan kurulur
        private static void BuildFallback(VisualElement root)
        {
            VisualElement overlayEl = new VisualElement { name = "menu-overlay" };
            overlayEl.style.flexGrow = 1f;
            overlayEl.style.alignItems = Align.Center;
            overlayEl.style.justifyContent = Justify.Center;
            overlayEl.style.backgroundColor = new Color(0f, 0f, 0f, 0.55f);

            VisualElement panelEl = new VisualElement { name = "menu-panel" };
            panelEl.style.width = 640f;
            panelEl.style.maxHeight = Length.Percent(90f);
            panelEl.style.paddingTop = panelEl.style.paddingBottom = panelEl.style.paddingLeft = panelEl.style.paddingRight = 24f;
            panelEl.style.backgroundColor = new Color(0.11f, 0.13f, 0.17f, 1f);

            Label title = new Label("Ayarlar");
            title.style.fontSize = 32f;
            panelEl.Add(title);

            ScrollView scroll = new ScrollView { name = "menu-scroll" };
            scroll.style.flexShrink = 1f;
            panelEl.Add(scroll);

            AddSection(scroll, "Ses");
            AddSlider(scroll, "master", "Genel", 0f, 1f, false);
            AddSlider(scroll, "ambient", "Ortam", 0f, 1f, false);
            AddSlider(scroll, "music", "Müzik", 0f, 1f, false);

            AddSection(scroll, "Görüntü");
            scroll.Add(new Toggle("Tam ekran") { name = "fullscreen" });
            scroll.Add(new DropdownField("Çözünürlük") { name = "resolution" });
            scroll.Add(new Toggle("V-Sync") { name = "vsync" });
            scroll.Add(new Toggle("FPS sınırsız") { name = "fps-unlimited" });
            SliderInt fpsSlider = new SliderInt("FPS sınırı", GameSettings.FpsMin, GameSettings.FpsMax) { name = "fps", showInputField = true };
            scroll.Add(fpsSlider);
            scroll.Add(new DropdownField("Kalite") { name = "quality" });

            AddSection(scroll, "Kontrol");
            AddSlider(scroll, "mouse", "Fare hassasiyeti", 0.1f, 5f, true);
            AddSlider(scroll, "stick", "Çubuk hassasiyeti", 0.1f, 5f, true);
            scroll.Add(new Toggle("Kamera Y ekseni ters") { name = "invert-y" });

            AddSection(scroll, "Kamera");
            AddSlider(scroll, "cam-distance", "Mesafe", 0f, 10f, true);
            AddSlider(scroll, "cam-height", "Yükseklik", 0f, 10f, true);
            AddSlider(scroll, "cam-pullback", "Hızla uzaklaşma", 0f, 10f, true);
            AddSlider(scroll, "cam-roll", "Uçuş kamerası yatışı (°)", 0f, 45f, true);

            VisualElement buttons = new VisualElement();
            buttons.style.flexDirection = FlexDirection.Row;
            buttons.style.marginTop = 12f;
            buttons.Add(AddButton("btn-resume", "Devam"));
            buttons.Add(AddButton("btn-reset", "Varsayılanlara dön"));
            buttons.Add(AddButton("btn-quit", "Çıkış"));
            panelEl.Add(buttons);

            overlayEl.Add(panelEl);
            root.Add(overlayEl);
        }

        private static void AddSection(VisualElement parent, string text)
        {
            Label label = new Label(text);
            label.style.fontSize = 20f;
            label.style.marginTop = 12f;
            label.style.color = new Color(0.55f, 0.82f, 0.6f, 1f);
            parent.Add(label);
        }

        private static void AddSlider(VisualElement parent, string name, string label, float low, float high, bool inputField)
        {
            parent.Add(new Slider(label, low, high) { name = name, showInputField = inputField });
        }

        private static Button AddButton(string name, string text)
        {
            Button button = new Button { name = name, text = text };
            button.style.flexGrow = 1f;
            return button;
        }
    }
}

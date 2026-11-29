using System;
using System.Collections.Generic;
using Storky.Player;
using UnityEngine;

namespace Storky.UI
{
    /// <summary>
    /// Oyuncu ayarları: ses, görüntü, kontrol, kamera. Saf veri + JSON kaydı (PlayerPrefs, Storky.Settings.v2).
    /// Kamera değerleri 0–10 ölçeğinde tutulur; 5 belgedeki varsayılan metreye denk gelir.
    /// </summary>
    [Serializable]
    public sealed class GameSettings
    {
        // Kayıt anahtarı ve sınırlar
        public const string PrefsKey = "Storky.Settings.v2";
        public const int FpsMin = 30;
        public const int FpsMax = 360;
        public const int FpsUnlimited = 0;

        // Kamera ölçeği: değer 5'te varsayılan metre (belge bölüm 9)
        private const float DistancePerStep = 0.72f;
        private const float HeightPerStep = 0.35f;
        private const float PullbackPerStep = 0.2f;

        // Ses
        public float masterVolume = 1f;
        public float ambientVolume = 1f;
        public float musicVolume = 1f;

        // Görüntü
        public bool fullscreen = true;
        public int resolutionIndex = -1; // -1: mevcut çözünürlük
        public bool vSync = true;
        public int fpsLimit = FpsUnlimited; // 0: sınırsız
        public int quality = 0; // 0 Dengeli, 1 Yüksek

        // Kontrol
        public float mouseSensitivity = 1f;
        public float stickSensitivity = 1f;
        public bool invertLookY;

        // Kamera
        public float cameraDistance = 5f;
        public float cameraHeight = 5f;
        public float cameraSpeedPullback = 5f;
        public float flightRollMax = 22.5f;

        // Yükleme ve kayıt

        /// <summary>Kayıtlı ayarları okur; yoksa varsayılanları döner.</summary>
        public static GameSettings Load()
        {
            GameSettings settings = new GameSettings();
            string json = PlayerPrefs.GetString(PrefsKey, string.Empty);
            if (!string.IsNullOrEmpty(json))
            {
                try { JsonUtility.FromJsonOverwrite(json, settings); }
                catch (Exception) { settings = new GameSettings(); }
            }

            settings.Clamp();
            return settings;
        }

        public void Save()
        {
            Clamp();
            PlayerPrefs.SetString(PrefsKey, JsonUtility.ToJson(this));
            PlayerPrefs.Save();
        }

        public void ResetToDefaults()
        {
            GameSettings d = new GameSettings();
            masterVolume = d.masterVolume;
            ambientVolume = d.ambientVolume;
            musicVolume = d.musicVolume;
            fullscreen = d.fullscreen;
            resolutionIndex = d.resolutionIndex;
            vSync = d.vSync;
            fpsLimit = d.fpsLimit;
            quality = d.quality;
            mouseSensitivity = d.mouseSensitivity;
            stickSensitivity = d.stickSensitivity;
            invertLookY = d.invertLookY;
            cameraDistance = d.cameraDistance;
            cameraHeight = d.cameraHeight;
            cameraSpeedPullback = d.cameraSpeedPullback;
            flightRollMax = d.flightRollMax;
        }

        // Doğrulama

        public void Clamp()
        {
            masterVolume = Mathf.Clamp01(masterVolume);
            ambientVolume = Mathf.Clamp01(ambientVolume);
            musicVolume = Mathf.Clamp01(musicVolume);
            fpsLimit = fpsLimit <= FpsUnlimited ? FpsUnlimited : Mathf.Clamp(fpsLimit, FpsMin, FpsMax);
            quality = Mathf.Clamp(quality, 0, 1);
            mouseSensitivity = Mathf.Clamp(mouseSensitivity, 0.1f, 5f);
            stickSensitivity = Mathf.Clamp(stickSensitivity, 0.1f, 5f);
            cameraDistance = Mathf.Clamp(cameraDistance, 0f, 10f);
            cameraHeight = Mathf.Clamp(cameraHeight, 0f, 10f);
            cameraSpeedPullback = Mathf.Clamp(cameraSpeedPullback, 0f, 10f);
            flightRollMax = Mathf.Clamp(flightRollMax, 0f, 45f);
        }

        // Görüntüye uygulama

        /// <summary>Ekran, kalite, V-Sync, FPS sınırı ve genel sesi uygular.</summary>
        public void ApplyDisplay()
        {
            Resolution[] list = Screen.resolutions;
            FullScreenMode mode = fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            if (resolutionIndex >= 0 && resolutionIndex < list.Length)
            {
                Resolution r = list[resolutionIndex];
                Screen.SetResolution(r.width, r.height, mode);
            }
            else
            {
                Screen.fullScreenMode = mode;
            }

            int levels = QualitySettings.names.Length;
            if (levels > 0) QualitySettings.SetQualityLevel(Mathf.Clamp(quality == 0 ? 0 : levels - 1, 0, levels - 1), true);

            QualitySettings.vSyncCount = vSync ? 1 : 0;
            Application.targetFrameRate = (vSync || fpsLimit == FpsUnlimited) ? -1 : fpsLimit;

            AudioListener.volume = masterVolume;
        }

        /// <summary>Çözünürlük listesindeki girdiler (aynı boyut tekrarsız, "1920 x 1080" biçiminde) ve her birinin Screen.resolutions indeksi.</summary>
        public static void BuildResolutionChoices(List<string> labels, List<int> indices)
        {
            labels.Clear();
            indices.Clear();
            Resolution[] list = Screen.resolutions;
            for (int i = 0; i < list.Length; i++)
            {
                string label = list[i].width + " x " + list[i].height;
                int existing = labels.IndexOf(label);
                if (existing >= 0) { indices[existing] = i; continue; } // en yüksek yenileme hızını tut
                labels.Add(label);
                indices.Add(i);
            }
        }

        // Kamera eşlemesi

        public float DistanceMeters => cameraDistance * DistancePerStep;
        public float HeightMeters => cameraHeight * HeightPerStep;
        public float SpeedPullbackMeters => cameraSpeedPullback * PullbackPerStep;

        /// <summary>Kamera sistemine verilecek değerler (metre ve derece).</summary>
        public CameraSettings ToCameraSettings()
        {
            CameraSettings c = new CameraSettings();
            c.distance = DistanceMeters;
            c.height = HeightMeters;
            c.speedPullback = SpeedPullbackMeters;
            c.flightRollMax = flightRollMax;
            c.invertY = invertLookY;
            return c;
        }
    }
}

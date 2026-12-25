using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MathRush
{
    // M4 owns the main menu UI.
    public sealed class MainMenuUI : MonoBehaviour
    {
        public const string MusicVolumePrefKey = "MusicVolume";
        public const string MutedPrefKey = "IsMuted";
        public const string SpeedMultiplierPrefKey = "RunnerSpeedMultiplier";
        public const string FullscreenPrefKey = "Fullscreen";

        private static readonly float[] SpeedMultipliers = { 0.5f, 0.8f, 1.0f, 1.25f };
        private static readonly string[] SpeedLabels = { "Very Slow (0.5x)","Slow (0.8x)", "Normal (1.0x)", "Fast (1.25x)" };

        [Header("Scene Navigation")]
        [SerializeField] private string gameplaySceneName = "Gameplay";

        [Header("Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject settingsPanel;

        [Header("Audio Settings UI")]
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private TMP_Text volumeValueText;
        [SerializeField] private TMP_Text muteButtonText;
        [SerializeField] private AudioSource menuMusicSource;
        [SerializeField] private float volumeStep = 0.1f;

        [Header("Gameplay & Display Settings UI")]
        [SerializeField] private TMP_Text speedValueText;
        [SerializeField] private TMP_Text fullscreenButtonText;

        private float currentVolume = 1f;
        private bool isMuted;
        private int speedIndex = 1;
        private bool isFullscreen = true;

        private void Start()
        {
            Time.timeScale = 1f;
            if (volumeSlider != null)
            {
                volumeSlider.onValueChanged.RemoveListener(SetVolume);
                volumeSlider.onValueChanged.AddListener(SetVolume);
            }
            LoadAndApplySettings();
            ShowMainMenu();
        }

        private void Update()
        {
            if (settingsPanel != null &&
                settingsPanel.activeSelf &&
                Keyboard.current != null &&
                Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                CloseSettings();
            }
        }

        public void PlayGame()
        {
            Time.timeScale = 1f;
            if (!Application.CanStreamedLevelBeLoaded(gameplaySceneName))
            {
                Debug.LogError($"Scene '{gameplaySceneName}' is not in Build Settings.", this);
                return;
            }

            SceneManager.LoadScene(gameplaySceneName);
        }

        public void OpenSettings()
        {
            LoadAndApplySettings();
            if (mainMenuPanel != null)
            {
                mainMenuPanel.SetActive(false);
            }

            if (settingsPanel != null)
            {
                settingsPanel.SetActive(true);
            }
        }

        public void CloseSettings()
        {
            PlayerPrefs.Save();
            ShowMainMenu();
        }

        public void QuitGame()
        {
            Debug.Log("Quit!");
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        public void VolumeUp()
        {
            isMuted = false;
            SetVolume(Mathf.Clamp01(Mathf.Round((currentVolume + volumeStep) * 100f) / 100f));
        }

        public void VolumeDown()
        {
            isMuted = false;
            SetVolume(Mathf.Clamp01(Mathf.Round((currentVolume - volumeStep) * 100f) / 100f));
        }

        public void SetVolume(float volume)
        {
            currentVolume = Mathf.Clamp01(volume);
            if (currentVolume > 0.001f && isMuted)
            {
                isMuted = false;
            }

            SaveAndApplyAudio();
            RefreshSettingsUI();
        }

        public void ToggleMute()
        {
            isMuted = !isMuted;
            SaveAndApplyAudio();
            RefreshSettingsUI();
        }

        public void NextSpeed()
        {
            speedIndex = (speedIndex + 1) % SpeedMultipliers.Length;
            PlayerPrefs.SetFloat(SpeedMultiplierPrefKey, SpeedMultipliers[speedIndex]);
            PlayerPrefs.Save();
            RefreshSettingsUI();
        }

        public void PreviousSpeed()
        {
            speedIndex = (speedIndex - 1 + SpeedMultipliers.Length) % SpeedMultipliers.Length;
            PlayerPrefs.SetFloat(SpeedMultiplierPrefKey, SpeedMultipliers[speedIndex]);
            PlayerPrefs.Save();
            RefreshSettingsUI();
        }

        public void ToggleFullscreen()
        {
            isFullscreen = !isFullscreen;
            Screen.fullScreen = isFullscreen;
            PlayerPrefs.SetInt(FullscreenPrefKey, isFullscreen ? 1 : 0);
            PlayerPrefs.Save();
            RefreshSettingsUI();
        }

        public void ResetSettings()
        {
            currentVolume = 1f;
            isMuted = false;
            speedIndex = 1;
            isFullscreen = true;

            Screen.fullScreen = isFullscreen;
            PlayerPrefs.SetFloat(SpeedMultiplierPrefKey, SpeedMultipliers[speedIndex]);
            PlayerPrefs.SetInt(FullscreenPrefKey, 1);
            SaveAndApplyAudio();
            RefreshSettingsUI();
        }

        private void ShowMainMenu()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }

            if (mainMenuPanel != null)
            {
                mainMenuPanel.SetActive(true);
            }
        }

        private void LoadAndApplySettings()
        {
            currentVolume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumePrefKey, 1f));
            isMuted = PlayerPrefs.GetInt(MutedPrefKey, 0) == 1;

            float savedSpeed = PlayerPrefs.GetFloat(SpeedMultiplierPrefKey, 1f);
            speedIndex = FindClosestSpeedIndex(savedSpeed);

            isFullscreen = PlayerPrefs.GetInt(FullscreenPrefKey, Screen.fullScreen ? 1 : 0) == 1;
            Screen.fullScreen = isFullscreen;

            ApplyAudioVolume();
            RefreshSettingsUI();
        }

        private void SaveAndApplyAudio()
        {
            PlayerPrefs.SetFloat(MusicVolumePrefKey, currentVolume);
            PlayerPrefs.SetInt(MutedPrefKey, isMuted ? 1 : 0);
            PlayerPrefs.Save();
            ApplyAudioVolume();
        }

        private void ApplyAudioVolume()
        {
            float effectiveVolume = isMuted ? 0f : currentVolume;
            AudioListener.volume = effectiveVolume;
            if (menuMusicSource != null)
            {
                menuMusicSource.mute = isMuted;
            }
        }

        private void RefreshSettingsUI()
        {
            if (volumeSlider != null)
            {
                volumeSlider.SetValueWithoutNotify(currentVolume);
            }

            if (volumeValueText != null)
            {
                int percent = Mathf.RoundToInt(currentVolume * 100f);
                volumeValueText.text = isMuted ? $"Muted ({percent}%)" : $"{percent}%";
            }

            if (muteButtonText != null)
            {
                muteButtonText.text = isMuted ? "Unmute" : "Mute";
            }

            if (speedValueText != null)
            {
                speedValueText.text = SpeedLabels[speedIndex];
            }

            if (fullscreenButtonText != null)
            {
                fullscreenButtonText.text = isFullscreen ? "ON" : "OFF";
            }
        }

        private static int FindClosestSpeedIndex(float savedSpeed)
        {
            int bestIndex = 1;
            float bestDiff = float.MaxValue;
            for (int i = 0; i < SpeedMultipliers.Length; i++)
            {
                float diff = Mathf.Abs(SpeedMultipliers[i] - savedSpeed);
                if (diff < bestDiff)
                {
                    bestDiff = diff;
                    bestIndex = i;
                }
            }

            return bestIndex;
        }
    }
}

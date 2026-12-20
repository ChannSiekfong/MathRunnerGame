using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public Slider volumeSlider;
    public AudioSource musicSource;
    public string mainMenuSceneName = "Main menu";

    [Header("Optional Styled Controls")]
    public TMP_Text volumeValueText;
    public TMP_Text muteButtonText;
    public float volumeStep = 0.1f;

    private bool isPaused = false;
    private float currentVolume = 1f;
    private bool isMuted = false;

    void Start()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        currentVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("MusicVolume", 1f));
        isMuted = PlayerPrefs.GetInt("IsMuted", 0) == 1;

        if (volumeSlider != null)
        {
            volumeSlider.SetValueWithoutNotify(currentVolume);
            volumeSlider.onValueChanged.RemoveListener(SetVolume);
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        ApplyVolume(currentVolume, isMuted);
        RefreshVolumeUI();
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        currentVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("MusicVolume", currentVolume));
        isMuted = PlayerPrefs.GetInt("IsMuted", isMuted ? 1 : 0) == 1;
        RefreshVolumeUI();

        if (pausePanel != null)
            pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null)
            pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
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

    public void ToggleMute()
    {
        isMuted = !isMuted;
        PlayerPrefs.SetInt("IsMuted", isMuted ? 1 : 0);
        PlayerPrefs.Save();
        ApplyVolume(currentVolume, isMuted);
        RefreshVolumeUI();
    }

    public void SetVolume(float volume)
    {
        currentVolume = Mathf.Clamp01(volume);
        if (currentVolume > 0.001f)
        {
            isMuted = false;
            PlayerPrefs.SetInt("IsMuted", 0);
        }

        PlayerPrefs.SetFloat("MusicVolume", currentVolume);
        PlayerPrefs.Save();
        ApplyVolume(currentVolume, isMuted);
        RefreshVolumeUI();
    }

    private void ApplyVolume(float volume, bool muted)
    {
        float effectiveVolume = muted ? 0f : Mathf.Clamp01(volume);
        if (musicSource != null)
            musicSource.volume = effectiveVolume;
        else
            AudioListener.volume = effectiveVolume;
    }

    private void RefreshVolumeUI()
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
    }
}

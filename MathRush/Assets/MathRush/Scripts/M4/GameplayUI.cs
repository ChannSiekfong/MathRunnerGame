using UnityEngine;

namespace MathRush
{
    public sealed class GameplayUI : MonoBehaviour
    {
        [SerializeField] private GameObject gameOverPanel;

        [Header("Gate Sound Effects")]
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip correctClip;
        [SerializeField] private AudioClip wrongClip;
        [SerializeField] private AudioClip gameOverClip;

        private void Start()
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(false);

            if (sfxSource == null)
                sfxSource = gameObject.AddComponent<AudioSource>();
        }

        public void PlayCorrectSound()
        {
            if (sfxSource != null && correctClip != null)
                sfxSource.PlayOneShot(correctClip);
        }

        public void PlayWrongSound()
        {
            if (sfxSource != null && wrongClip != null)
                sfxSource.PlayOneShot(wrongClip);
        }

        public void ShowGameOver()
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            if (sfxSource != null && gameOverClip != null)
                sfxSource.PlayOneShot(gameOverClip);
        }
    }
}
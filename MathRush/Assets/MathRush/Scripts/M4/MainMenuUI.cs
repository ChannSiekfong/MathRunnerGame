using UnityEngine;
using UnityEngine.SceneManagement;

namespace MathRush
{
    // M4 owns the main menu UI.
    public sealed class MainMenuUI : MonoBehaviour
    {
        public void PlayGame()
        {
            SceneManager.LoadScene("Gameplay");
        }

        public void QuitGame()
        {
            Debug.Log("Quit!");
            Application.Quit();
        }
    }
}
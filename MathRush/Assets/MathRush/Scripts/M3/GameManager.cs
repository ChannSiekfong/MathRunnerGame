using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MathRush
{
    public class GameManager : MonoBehaviour
    {
        public const int GateCount = 10;
        public const int StartingLives = 3;
        public const int PointsPerCorrect = 1;

        [SerializeField] private RunnerMovement runnerMovement;
        [SerializeField] private TMP_Text scoreText;
        [SerializeField] private TMP_Text livesText;

        public static GameManager Instance { get; private set; }

        public int Score { get; private set; }
        public int Lives { get; private set; }
        public int CurrentQuestionNumber { get; private set; }
        public int QuestionsAnswered { get; private set; }
        public bool HasWon { get; private set; }
        public bool HasLost { get; private set; }
        public bool IsGameOver => HasWon || HasLost;

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogError("Only one GameManager can be active in a scene.", this);
                enabled = false;
                return;
            }

            Instance = this;
            runnerMovement = runnerMovement != null
                ? runnerMovement
                : FindFirstObjectByType<RunnerMovement>();

            if (scoreText == null)
            {
                scoreText = FindText("Score");
            }

            if (scoreText == null)
            {
                Debug.LogError("Assign the player's score TextMeshPro component to GameManager.", this);
            }

            if (livesText == null)
            {
                livesText = FindText("Lives");
            }

            if (livesText == null)
            {
                Debug.LogError("Assign the player's lives TextMeshPro component to GameManager.", this);
            }

            ResetGameData();
        }

        protected virtual void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        public bool SubmitAnswer(int questionNumber, bool isCorrect)
        {
            if (IsGameOver ||
                QuestionsAnswered >= GateCount ||
                questionNumber != CurrentQuestionNumber)
            {
                return false;
            }

            if (isCorrect)
            {
                Score += PointsPerCorrect;
                UpdateScoreDisplay();
            }
            else
            {
                Lives = Mathf.Max(0, Lives - 1);
                UpdateLivesDisplay();
            }

            QuestionsAnswered++;
            if (QuestionsAnswered < GateCount)
            {
                CurrentQuestionNumber++;
            }

            if (Lives <= 0)
            {
                Lives = 0;
                EndGame(false);
            }

            return true;
        }

        public bool TryWin()
        {
            if (IsGameOver || QuestionsAnswered != GateCount || Lives < 1)
            {
                return false;
            }

            EndGame(true);
            return true;
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            int sceneIndex = SceneManager.GetActiveScene().buildIndex;
            if (sceneIndex < 0)
            {
                Debug.LogError("The active scene is not included in Build Settings.", this);
                return;
            }

            SceneManager.LoadScene(sceneIndex);
        }

        private void ResetGameData()
        {
            Score = 0;
            Lives = StartingLives;
            CurrentQuestionNumber = 1;
            QuestionsAnswered = 0;
            HasWon = false;
            HasLost = false;
            UpdateScoreDisplay();
            UpdateLivesDisplay();
        }

        private static TMP_Text FindText(string objectName)
        {
            foreach (TMP_Text text in FindObjectsByType<TMP_Text>(FindObjectsSortMode.None))
            {
                if (string.Equals(text.gameObject.name, objectName, StringComparison.OrdinalIgnoreCase))
                {
                    return text;
                }
            }

            return null;
        }

        private void UpdateScoreDisplay()
        {
            if (scoreText != null)
            {
                scoreText.text = Score.ToString();
            }
        }

        private void UpdateLivesDisplay()
        {
            if (livesText != null)
            {
                livesText.text = Lives.ToString();
            }
        }

        private void EndGame(bool won)
        {
            HasWon = won;
            HasLost = !won;

            if (runnerMovement != null)
            {
                runnerMovement.enabled = false;

                if (!won)
                {
                    Animator animator = runnerMovement.GetComponentInChildren<Animator>();
                    if (animator != null)
                    {
                        animator.SetTrigger("Die");
                    }
                }
            }
            else
            {
                Debug.LogError("Assign the player's RunnerMovement so it can be stopped at game end.", this);
            }

            Debug.Log(won ? "Math Rush: You win!" : "Math Rush: You lose.", this);
        }
    }
}

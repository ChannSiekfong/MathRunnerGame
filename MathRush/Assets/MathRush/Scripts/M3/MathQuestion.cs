using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MathQuestion : MonoBehaviour
{
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private TMP_Text leftAnswerText;
    [SerializeField] private TMP_Text rightAnswerText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text livesText;

    public TMP_Text LeftAnswerText => leftAnswerText;
    public TMP_Text RightAnswerText => rightAnswerText;

    private const int StartingLives = 3;
    private static int score;
    private static int lives = StartingLives;
    private static TMP_Text sharedScoreText;
    private static TMP_Text sharedLivesText;
    private int correctAnswer;
    private int leftAnswer;
    private int rightAnswer;
    private bool hasAnswered;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetGameState()
    {
        ResetGameData();
        SceneManager.sceneLoaded -= ResetGameStateOnSceneLoaded;
        SceneManager.sceneLoaded += ResetGameStateOnSceneLoaded;
    }

    private static void ResetGameStateOnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ResetGameData();
        Time.timeScale = 1f;
    }

    private static void ResetGameData()
    {
        score = 0;
        lives = StartingLives;
        sharedScoreText = null;
        sharedLivesText = null;
    }

    private void Start()
    {
        Time.timeScale = 1f;

        TMP_Text configuredScoreText = scoreText;
        if (sharedScoreText == null)
        {
            sharedScoreText = FindConfiguredDisplayText(true) ?? FindDisplayText("Score") ?? configuredScoreText;
        }

        if (configuredScoreText != null && configuredScoreText != sharedScoreText)
        {
            configuredScoreText.enabled = false;
        }

        scoreText = sharedScoreText;

        TMP_Text configuredLivesText = livesText;
        if (sharedLivesText == null)
        {
            sharedLivesText = FindConfiguredDisplayText(false) ?? FindDisplayText("Lives") ?? configuredLivesText;
        }

        if (configuredLivesText != null && configuredLivesText != sharedLivesText)
        {
            configuredLivesText.enabled = false;
        }

        livesText = sharedLivesText;
        PreserveDisplayCanvas(scoreText);
        PreserveDisplayCanvas(livesText);

        if (scoreText == null)
        {
            Debug.LogError("Assign the score TextMeshPro field.", this);
        }

        if (livesText == null)
        {
            Debug.LogError("Assign the lives TextMeshPro field.", this);
        }

        UpdateScoreDisplay();
        UpdateLivesDisplay();
        GenerateQuestion();
    }

    private static TMP_Text FindDisplayText(string objectName)
    {
        GameObject displayObject = GameObject.Find(objectName);
        if (displayObject != null)
        {
            TMP_Text selectedText = displayObject.GetComponent<TMP_Text>();
            if (selectedText != null)
            {
                return selectedText;
            }

            return displayObject.GetComponentInChildren<TMP_Text>(true);
        }

        return null;
    }

    private static TMP_Text FindConfiguredDisplayText(bool isScore)
    {
        TMP_Text firstAssignedText = null;
        foreach (MathQuestion question in FindObjectsByType<MathQuestion>(FindObjectsSortMode.None))
        {
            TMP_Text candidate = isScore ? question.scoreText : question.livesText;
            if (candidate == null)
            {
                continue;
            }

            if (firstAssignedText == null)
            {
                firstAssignedText = candidate;
            }

            if (candidate.GetComponentInParent<Canvas>() != null)
            {
                return candidate;
            }
        }

        return firstAssignedText;
    }

    private static void PreserveDisplayCanvas(TMP_Text displayText)
    {
        if (displayText == null)
        {
            return;
        }

        Canvas canvas = displayText.GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            return;
        }

        Canvas rootCanvas = canvas.rootCanvas;
        if (rootCanvas != null && rootCanvas.transform.parent != null)
        {
            rootCanvas.transform.SetParent(null, true);
        }
    }

    private void GenerateQuestion()
    {
        if (questionText == null || leftAnswerText == null || rightAnswerText == null)
        {
            Debug.LogError("Assign the question, left-answer, and right-answer TMP text fields.", this);
            enabled = false;
            return;
        }

        hasAnswered = false;

        int number1 = Random.Range(1, 21);
        int number2 = Random.Range(1, 21);
        correctAnswer = number1 + number2;
        questionText.text = number1 + " + " + number2 + " = ?";

        int wrongAnswer = correctAnswer + Random.Range(1, 5);
        if (Random.Range(0, 2) == 0)
        {
            leftAnswer = correctAnswer;
            rightAnswer = wrongAnswer;
        }
        else
        {
            leftAnswer = wrongAnswer;
            rightAnswer = correctAnswer;
        }

        leftAnswerText.text = leftAnswer.ToString();
        rightAnswerText.text = rightAnswer.ToString();
    }

    public void CheckAnswer(bool chooseLeft)
    {
        if (hasAnswered || lives <= 0)
        {
            return;
        }

        hasAnswered = true;
        bool isCorrect = (chooseLeft ? leftAnswer : rightAnswer) == correctAnswer;
                var ui = FindFirstObjectByType<MathRush.GameplayUI>();
        if (isCorrect)
        {
            score++;
            UpdateScoreDisplay();
            if (ui != null) ui.PlayCorrectSound();
        }
        else
        {
            lives = Mathf.Max(0, lives - 1);
            UpdateLivesDisplay();
            if (lives > 0 && ui != null) ui.PlayWrongSound();
        }

        Debug.Log(isCorrect ? "Correct!" : "Wrong Answer!");
        if (lives > 0)
        {
            GenerateQuestion();
        }
        else
        {
            lives = 0;
            EndGame();
        }
    }

    private void EndGame()
    {
        MathRush.RunnerMovement runnerMovement = FindFirstObjectByType<MathRush.RunnerMovement>();
        if (runnerMovement != null)
        {
            Animator animator = runnerMovement.GetComponentInChildren<Animator>();
            runnerMovement.enabled = false;

            if (animator != null)
            {
                animator.updateMode = AnimatorUpdateMode.UnscaledTime;
                animator.SetTrigger("Die");
            }
            else
            {
                Debug.LogWarning("The runner has no Animator to play the death animation.", this);
            }
        }
        else
        {
            Debug.LogWarning("Could not find the runner to play the death animation.", this);
        }

        Time.timeScale = 0f;
         var ui = FindFirstObjectByType<MathRush.GameplayUI>();
         if (ui != null) ui.ShowGameOver();
        Debug.Log("Game over: no lives remaining.", this);
    }

    private void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    private void UpdateLivesDisplay()
    {
        if (livesText != null)
        {
            livesText.text = "Lives: " + lives;
        }
    }
}
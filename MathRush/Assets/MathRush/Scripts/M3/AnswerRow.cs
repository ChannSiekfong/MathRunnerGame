using UnityEngine;

namespace MathRush
{
    public class AnswerRow : MonoBehaviour
    {
        [SerializeField, Range(1, GameManager.GateCount)] private int questionNumber = 1;
        [SerializeField] private bool isLeftGate;

        private string question;
        private int leftAnswer;
        private int rightAnswer;
        private int correctAnswer;
        private bool hasAnswered;

        public string Question => question;
        public int LeftAnswer => leftAnswer;
        public int RightAnswer => rightAnswer;
        public int CorrectAnswer => correctAnswer;

        private struct QuestionData
        {
            public string Question;
            public int LeftAnswer;
            public int RightAnswer;
            public int CorrectAnswer;

            public QuestionData(string question, int leftAnswer, int rightAnswer, int correctAnswer)
            {
                Question = question;
                LeftAnswer = leftAnswer;
                RightAnswer = rightAnswer;
                CorrectAnswer = correctAnswer;
            }
        }

        private static readonly QuestionData[] Questions =
        {
            new QuestionData("5 + 3 = ?", 8, 7, 8),
            new QuestionData("9 - 4 = ?", 6, 5, 5),
            new QuestionData("6 + 7 = ?", 13, 12, 13),
            new QuestionData("15 - 6 = ?", 8, 9, 9),
            new QuestionData("8 + 4 = ?", 12, 13, 12),
            new QuestionData("18 - 9 = ?", 10, 9, 9),
            new QuestionData("7 + 6 = ?", 14, 13, 13),
            new QuestionData("20 - 8 = ?", 12, 11, 12),
            new QuestionData("9 + 5 = ?", 15, 14, 14),
            new QuestionData("16 - 7 = ?", 9, 8, 9)
        };

        private void Awake()
        {
            if (questionNumber < 1 || questionNumber > Questions.Length)
            {
                Debug.LogError("AnswerRow question number must be from 1 to 10.", this);
                enabled = false;
                return;
            }

            QuestionData data = Questions[questionNumber - 1];
            question = data.Question;
            leftAnswer = data.LeftAnswer;
            rightAnswer = data.RightAnswer;
            correctAnswer = data.CorrectAnswer;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasAnswered || other.GetComponentInParent<RunnerMovement>() == null)
            {
                return;
            }

            GameManager gameManager = GameManager.Instance;
            if (gameManager == null)
            {
                Debug.LogError("AnswerRow could not find an active GameManager.", this);
                return;
            }

            int answer = isLeftGate ? leftAnswer : rightAnswer;
            if (gameManager.SubmitAnswer(questionNumber, answer == correctAnswer))
            {
                hasAnswered = true;
            }
        }
    }
}

using System;
using TMPro;
using UnityEngine;

namespace MathRush
{
    public class GatePair : MonoBehaviour
    {
        [SerializeField, Range(1, GameManager.GateCount)] private int gateNumber = 1;
        [SerializeField] private TMP_Text questionText;

        public int GateNumber => gateNumber;
        public string Question { get; private set; }
        public int LeftAnswer { get; private set; }
        public int RightAnswer { get; private set; }
        public int CorrectAnswer { get; private set; }

        public void SetGateNumber(int number)
        {
            gateNumber = number;
        }

        private void Awake()
        {
            if (gateNumber < 1 || gateNumber > GameManager.GateCount)
            {
                Debug.LogError("GatePair number must be from 1 to " + GameManager.GateCount + ".", this);
                enabled = false;
            }
        }

        private void Start()
        {
            GenerateQuestion();
            FindQuestionText();

            if (questionText == null)
            {
                Debug.LogError("Assign this GatePair's question TextMeshPro component.", this);
            }
            else
            {
                questionText.text = Question;
            }

            AnswerRow[] answerRows = GetComponentsInChildren<AnswerRow>(true);
            bool hasLeftAnswer = false;
            bool hasRightAnswer = false;

            foreach (AnswerRow answerRow in answerRows)
            {
                answerRow.Configure(this);
                hasLeftAnswer |= answerRow.IsLeftGate;
                hasRightAnswer |= !answerRow.IsLeftGate;
            }

            if (!hasLeftAnswer || !hasRightAnswer)
            {
                Debug.LogError("GatePair requires AnswerRow components for both the left and right gates.", this);
            }
        }

        private void GenerateQuestion()
        {
            int firstNumber = UnityEngine.Random.Range(1, 21);
            int secondNumber = UnityEngine.Random.Range(1, 21);
            CorrectAnswer = firstNumber + secondNumber;
            int wrongAnswer = CorrectAnswer + UnityEngine.Random.Range(1, 5);
            bool correctOnLeft = UnityEngine.Random.Range(0, 2) == 0;

            Question = firstNumber + " + " + secondNumber + " = ?";
            LeftAnswer = correctOnLeft ? CorrectAnswer : wrongAnswer;
            RightAnswer = correctOnLeft ? wrongAnswer : CorrectAnswer;
        }

        private void FindQuestionText()
        {
            if (questionText != null)
            {
                return;
            }

            foreach (TMP_Text text in GetComponentsInChildren<TMP_Text>(true))
            {
                if (text.name.IndexOf("question", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    questionText = text;
                    return;
                }
            }
        }
    }
}

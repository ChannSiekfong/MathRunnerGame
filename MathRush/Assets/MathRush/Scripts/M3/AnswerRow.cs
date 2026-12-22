using TMPro;
using UnityEngine;

namespace MathRush
{
    public class AnswerRow : MonoBehaviour
    {
        [SerializeField] private bool isLeftGate;
        [SerializeField] private TMP_Text answerText;

        private string question;
        private int questionNumber;
        private int leftAnswer;
        private int rightAnswer;
        private int correctAnswer;
        private bool hasAnswered;

        internal bool IsLeftGate => isLeftGate;
        public string Question => question;
        public int LeftAnswer => leftAnswer;
        public int RightAnswer => rightAnswer;
        public int CorrectAnswer => correctAnswer;

        private void Awake()
        {
            if (answerText == null)
            {
                answerText = GetComponent<TMP_Text>();
            }

            if (answerText == null)
            {
                answerText = GetComponentInChildren<TMP_Text>(true);
            }

            Collider triggerCollider = GetComponent<Collider>();
            if (triggerCollider == null)
            {
                triggerCollider = GetComponentInParent<Collider>();
            }

            if (triggerCollider == null)
            {
                Debug.LogError("AnswerRow requires a Collider on this object or a parent.", this);
                enabled = false;
                return;
            }

            if (triggerCollider.gameObject != gameObject)
            {
                AnswerRow triggerHandler = triggerCollider.GetComponent<AnswerRow>();
                if (triggerHandler == null)
                {
                    triggerHandler = triggerCollider.gameObject.AddComponent<AnswerRow>();
                }

                triggerHandler.InitializeRelay(this);
                enabled = false;
            }
        }

        internal void Configure(GatePair owner)
        {
            question = owner.Question;
            questionNumber = owner.GateNumber;
            leftAnswer = owner.LeftAnswer;
            rightAnswer = owner.RightAnswer;
            correctAnswer = owner.CorrectAnswer;
            hasAnswered = false;

            if (answerText != null)
            {
                answerText.text = (isLeftGate ? leftAnswer : rightAnswer).ToString();
            }
            else if (GetComponent<Collider>() != null)
            {
                Debug.LogError("Assign this AnswerRow's answer TextMeshPro component.", this);
            }
        }

        private void InitializeRelay(AnswerRow source)
        {
            isLeftGate = source.isLeftGate;
            answerText = source.answerText;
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

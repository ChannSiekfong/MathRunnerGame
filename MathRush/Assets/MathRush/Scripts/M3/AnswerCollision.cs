using UnityEngine;
using TMPro;

public class AnswerCollision : MonoBehaviour
{
    [SerializeField] private TMP_Text answerText;

    private MathQuestion mathQuestion;
    private bool chooseLeft;

    private void Awake()
    {
        if (answerText == null)
        {
            if (GetComponent<Collider>() != null && GetComponent<TMP_Text>() == null)
            {
                return;
            }

            Debug.LogError("Assign this gate's answerText to its answer label.", this);
            enabled = false;
            return;
        }

        MathQuestion[] questions = FindObjectsByType<MathQuestion>(FindObjectsSortMode.None);
        foreach (MathQuestion question in questions)
        {
            if (question.LeftAnswerText == answerText)
            {
                mathQuestion = question;
                chooseLeft = true;
                break;
            }

            if (question.RightAnswerText == answerText)
            {
                mathQuestion = question;
                chooseLeft = false;
                break;
            }
        }

        if (mathQuestion == null)
        {
            Debug.LogError("Could not find the MathQuestion that owns this answer label.", this);
            enabled = false;
            return;
        }

        Collider triggerCollider = GetComponentInParent<Collider>();
        if (triggerCollider == null)
        {
            Debug.LogError("AnswerCollision requires a Collider on this object or a parent.", this);
            enabled = false;
            return;
        }

        if (triggerCollider.gameObject != gameObject)
        {
            AnswerCollision triggerHandler = triggerCollider.GetComponent<AnswerCollision>();
            if (triggerHandler == null)
            {
                triggerHandler = triggerCollider.gameObject.AddComponent<AnswerCollision>();
            }

            triggerHandler.Initialize(answerText, mathQuestion, chooseLeft);
            enabled = false;
        }
    }

    private void Initialize(TMP_Text answer, MathQuestion question, bool left)
    {
        answerText = answer;
        mathQuestion = question;
        chooseLeft = left;
        enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<MathRush.RunnerMovement>() != null && mathQuestion != null)
        {
            mathQuestion.CheckAnswer(chooseLeft);
        }
    }
}
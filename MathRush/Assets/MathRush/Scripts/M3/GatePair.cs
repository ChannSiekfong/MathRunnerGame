using UnityEngine;

namespace MathRush
{
    // One component per numbered pair, on the centre line of the straight track.
    public class GatePair : MonoBehaviour
    {
        [SerializeField, Range(1, 10)] private int gateNumber = 1;

        public int GateNumber => gateNumber;

        // Used only to number the structural placeholders in the scene builder.
        public void SetGateNumber(int number)
        {
            gateNumber = number;
        }

        // AnswerRow components on the gate triggers handle question data and answers.
    }
}

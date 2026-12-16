using UnityEngine;

namespace MathRush
{
    public class FinishLine : MonoBehaviour
    {
        private bool hasCheckedFinish;

        private void OnTriggerEnter(Collider other)
        {
            if (hasCheckedFinish || other.GetComponentInParent<RunnerMovement>() == null)
            {
                return;
            }

            GameManager gameManager = GameManager.Instance;
            if (gameManager == null)
            {
                Debug.LogError("FinishLine could not find an active GameManager.", this);
                return;
            }

            hasCheckedFinish = gameManager.TryWin();
        }
    }
}

using UnityEngine;

namespace MathRush
{
    public class GateRecycleTrigger : MonoBehaviour
    {
        [SerializeField] private GateRecycleManager manager;

        private bool hasTriggered;

        private void OnEnable()
        {
            hasTriggered = false;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasTriggered) return;

            if (other.GetComponentInParent<RunnerMovement>() == null)
                return;

            hasTriggered = true;

            manager.RecycleGate(transform.parent);
        }
    }
}
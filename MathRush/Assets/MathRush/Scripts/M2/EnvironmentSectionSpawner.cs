using UnityEngine;

namespace MathRush
{
    // Copies the current environment section forward when the runner reaches its marker.
    public sealed class EnvironmentSectionSpawner : MonoBehaviour
    {
        [SerializeField] private float sectionSpacing = 100f;

        private bool hasSpawned;

        private void OnTriggerEnter(Collider other)
        {
            if (hasSpawned || other.GetComponentInParent<RunnerMovement>() == null) return;

            Transform sectionRoot = transform;
            while (sectionRoot != null && sectionRoot.name != "Environment Dressing - M1")
                sectionRoot = sectionRoot.parent;
            if (sectionRoot == null) return;

            hasSpawned = true;
            GameObject nextSection = Instantiate(
                sectionRoot.gameObject,
                sectionRoot.position + Vector3.forward * sectionSpacing,
                sectionRoot.rotation,
                sectionRoot.parent);
            nextSection.name = sectionRoot.name;

            EnvironmentSectionSpawner nextSpawner = nextSection.GetComponentInChildren<EnvironmentSectionSpawner>();
            if (nextSpawner != null) nextSpawner.hasSpawned = false;
        }
    }
}

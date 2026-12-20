using UnityEngine;

namespace MathRush
{
    // Removes the section behind the runner after it reaches the next section's marker.
    public sealed class EnvironmentSectionRemover : MonoBehaviour
    {
        [SerializeField] private float sectionSpacing = 100f;

        private bool hasRemovedSection;

        private void OnTriggerEnter(Collider other)
        {
            if (hasRemovedSection || other.GetComponentInParent<RunnerMovement>() == null) return;

            Transform sectionRoot = transform;
            while (sectionRoot != null && sectionRoot.name != "Environment Dressing - M1")
                sectionRoot = sectionRoot.parent;
            if (sectionRoot == null || sectionRoot.parent == null) return;

            float previousSectionZ = sectionRoot.position.z - sectionSpacing;
            Transform previousSection = null;
            Transform levelRoot = sectionRoot.parent;
            for (int i = 0; i < levelRoot.childCount; i++)
            {
                Transform candidate = levelRoot.GetChild(i);
                if (candidate == sectionRoot || candidate.name != sectionRoot.name) continue;
                if (Mathf.Abs(candidate.position.z - previousSectionZ) <= 0.1f)
                {
                    previousSection = candidate;
                    break;
                }
            }

            if (previousSection == null) return;
            hasRemovedSection = true;
            Destroy(previousSection.gameObject);
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

namespace MathRush
{
    // Makes the player run forward and switch between two lanes.
    public class RunnerMovement : MonoBehaviour
    {
        [SerializeField] private float forwardSpeed = 4f;
        [SerializeField] private float laneChangeSpeed = 10f;
        [SerializeField] private float trackSegmentLength = 140f;
        [SerializeField, Range(0.5f, 0.7f)] private float spawnTriggerPosition = 0.6f;
        [SerializeField] private GameObject environmentSectionPrefab;

        private readonly float leftLane = -1f;
        private readonly float rightLane = 1f;
        private float targetLane;
        private readonly System.Collections.Generic.List<Transform> activeSections = new();
        private Transform levelRoot;

        private void Start()
        {
            targetLane = leftLane;
            float speedMultiplier = Mathf.Clamp(PlayerPrefs.GetFloat("RunnerSpeedMultiplier", 1f), 0.5f, 2f);
            forwardSpeed *= speedMultiplier;
            InitializeTrackSections();
        }

        private void Update()
        {
            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.wasPressedThisFrame) targetLane = leftLane;
                if (Keyboard.current.dKey.wasPressedThisFrame) targetLane = rightLane;
            }

            Vector3 position = transform.position;
            position.z += forwardSpeed * Time.deltaTime;
            position.x = Mathf.MoveTowards(position.x, targetLane, laneChangeSpeed * Time.deltaTime);
            transform.position = position;

            ProcessTrackSectionTriggers(position.z);
        }

        private void InitializeTrackSections()
        {
            GameObject level = GameObject.Find("Level");
            if (level == null) return;

            levelRoot = level.transform;
            Transform environment = level == null ? null : level.transform.Find("Environment Dressing - M1");

            if (environmentSectionPrefab != null)
            {
                if (environment != null) Destroy(environment.gameObject);

                GameObject firstSection = Instantiate(environmentSectionPrefab, Vector3.zero, Quaternion.identity, levelRoot);
                firstSection.name = "Environment Dressing - M1";
                return;
            }

            if (environment == null || trackSegmentLength <= 0f) return;

            Transform oldCliff = environment.Find("Cliff 3");
            if (oldCliff != null) Destroy(oldCliff.gameObject);

            Transform scenery = levelRoot.Find("Cliff Scenery - M1");
            Transform divider = levelRoot.Find("Lane Divider");
            var first = new GameObject("Track Section 0").transform;
            first.SetParent(levelRoot, false);
            environment.SetParent(first, true);
            if (scenery != null) scenery.SetParent(first, true);
            if (divider != null) divider.SetParent(first, true);
            AddSpawnTrigger(first, 0);
            activeSections.Add(first);
            activeSections.Add(CloneSection(first, 1));
        }

        private Transform CloneSection(Transform template, int index)
        {
            Transform section = Instantiate(template, template.position + Vector3.forward * trackSegmentLength, template.rotation, levelRoot);
            section.name = "Track Section " + index;
            var trigger = section.Find("Track Spawn Trigger");
            if (trigger != null) trigger.GetComponent<TrackSectionSpawnTrigger>().Owner = this;
            return section;
        }

        private void AddSpawnTrigger(Transform section, int index)
        {
            var trigger = new GameObject("Track Spawn Trigger");
            trigger.transform.SetParent(section, false);
            trigger.transform.localPosition = new Vector3(0f, 1f, trackSegmentLength * spawnTriggerPosition);
            var box = trigger.AddComponent<BoxCollider>();
            box.isTrigger = true;
            box.size = new Vector3(22f, 4f, 2f);
            var spawn = trigger.AddComponent<TrackSectionSpawnTrigger>();
            spawn.Owner = this;
        }

        private void ProcessTrackSectionTriggers(float runnerZ)
        {
            // Check the section marker directly so spawning does not depend on a Rigidbody
            // being added to the runner prefab for Unity's trigger callbacks.
            for (int i = 0; i < activeSections.Count; i++)
            {
                Transform section = activeSections[i];
                if (section == null) continue;

                Transform marker = section.Find("Track Spawn Trigger");
                if (marker != null && runnerZ >= marker.position.z)
                {
                    OnTrackSectionTriggered(marker.GetComponent<TrackSectionSpawnTrigger>());
                    return;
                }
            }
        }

        public void OnTrackSectionTriggered(TrackSectionSpawnTrigger trigger)
        {
            if (trigger == null || activeSections.Count == 0 || !activeSections.Contains(trigger.transform.parent)) return;
            Transform section = activeSections[activeSections.Count - 1];
            Transform next = CloneSection(section, activeSections.Count);
            activeSections.Add(next);

            if (activeSections.Count > 3)
            {
                Transform old = activeSections[0];
                activeSections.RemoveAt(0);
                Destroy(old.gameObject);
            }

            Destroy(trigger.gameObject);
        }
    }
}

public sealed class TrackSectionSpawnTrigger : MonoBehaviour
{
    public MathRush.RunnerMovement Owner;

    private void OnTriggerEnter(Collider other)
    {
        if (Owner != null && other.GetComponent<MathRush.RunnerMovement>() != null)
            Owner.OnTrackSectionTriggered(this);
    }
}

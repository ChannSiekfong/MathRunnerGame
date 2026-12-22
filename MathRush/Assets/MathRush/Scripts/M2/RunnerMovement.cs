using UnityEngine;
using UnityEngine.InputSystem;

namespace MathRush
{
    // Makes the player run forward and switch between two lanes.
    public class RunnerMovement : MonoBehaviour
    {
        [SerializeField] private float forwardSpeed = 4f;

        [Header("Lane Switch Feel")]
        [Tooltip("Roughly how long a full lane change takes (seconds).")]
        [SerializeField] private float laneSwitchDuration = 0.38f;
        [Tooltip("How far the body turns to face the new lane (degrees).")]
        [SerializeField] private float maxFacingAngle = 20f;
        [Tooltip("How far the body leans sideways (degrees).")]
        [SerializeField] private float maxLeanAngle = 11f;
        [Tooltip("0 = lean only while moving, 1 = lean only from push-off / braking.")]
        [SerializeField, Range(0f, 1f)] private float pushOffLeanWeight = 0.55f;
        [Tooltip("Small body dip when pushing off and planting the foot (meters).")]
        [SerializeField] private float pushOffDip = 0.035f;
        [Tooltip("Extra jog animation speed while switching lanes.")]
        [SerializeField] private float switchStrideBoost = 0.12f;
        [SerializeField] private Transform characterVisual;
        [SerializeField] private float trackSegmentLength = 140f;
        [SerializeField, Range(0.5f, 0.7f)] private float spawnTriggerPosition = 0.6f;
        [SerializeField] private GameObject environmentSectionPrefab;

        private readonly float leftLane = -1f;
        private readonly float rightLane = 1f;
        private float targetLane;
        private float smoothedTargetX;
        private float smoothedTargetVelocity;
        private float lateralVelocity;
        private float previousLateralVelocity;
        private float lateralAcceleration;
        private Vector3 baseVisualLocalPosition;
        private Quaternion baseVisualLocalRotation = Quaternion.identity;
        private Animator characterAnimator;
        private readonly System.Collections.Generic.List<Transform> activeSections = new();
        private Transform levelRoot;

        private void Awake()
        {
            characterAnimator = GetComponentInChildren<Animator>();

            if (characterVisual == null)
            {
                if (characterAnimator != null && characterAnimator.transform != transform)
                {
                    characterVisual = characterAnimator.transform;
                }
                else
                {
                    SkinnedMeshRenderer skinnedMesh = GetComponentInChildren<SkinnedMeshRenderer>();
                    if (skinnedMesh != null && skinnedMesh.transform != transform)
                        characterVisual = FindDirectChildContaining(skinnedMesh.transform);
                }
            }

            if (characterVisual != null)
            {
                baseVisualLocalPosition = characterVisual.localPosition;
                baseVisualLocalRotation = characterVisual.localRotation;
            }
        }

        private void OnDisable()
        {
            // Straighten up and restore normal speed so GameManager's Die animation plays cleanly.
            if (characterAnimator != null)
                characterAnimator.speed = 1f;

            if (characterVisual != null)
            {
                characterVisual.localRotation = baseVisualLocalRotation;
                characterVisual.localPosition = baseVisualLocalPosition;
            }
        }

        private void Start()
        {
            targetLane = transform.position.x >= 0f ? rightLane : leftLane;
            smoothedTargetX = transform.position.x;
            float speedMultiplier = Mathf.Clamp(PlayerPrefs.GetFloat("RunnerSpeedMultiplier", 1f), 0.5f, 2f);
            forwardSpeed *= speedMultiplier;
            InitializeTrackSections();
        }

        private void Update()
        {
            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.wasPressedThisFrame || Keyboard.current.leftArrowKey.wasPressedThisFrame)
                    targetLane = leftLane;
                if (Keyboard.current.dKey.wasPressedThisFrame || Keyboard.current.rightArrowKey.wasPressedThisFrame)
                    targetLane = rightLane;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f) return;

            // Two chained critically-damped springs give an S-shaped path: the runner
            // eases out of the old lane, glides across, and eases softly into the new one.
            // Changing direction mid-switch stays smooth because velocity is preserved.
            float springTime = Mathf.Max(0.02f, laneSwitchDuration / 4.5f);
            smoothedTargetX = Mathf.SmoothDamp(smoothedTargetX, targetLane, ref smoothedTargetVelocity,
                springTime, Mathf.Infinity, dt);

            Vector3 position = transform.position;
            position.z += forwardSpeed * dt;
            position.x = Mathf.SmoothDamp(position.x, smoothedTargetX, ref lateralVelocity,
                springTime, Mathf.Infinity, dt);
            transform.position = position;

            float rawAcceleration = (lateralVelocity - previousLateralVelocity) / dt;
            previousLateralVelocity = lateralVelocity;
            lateralAcceleration = Mathf.Lerp(lateralAcceleration, rawAcceleration, 1f - Mathf.Exp(-30f * dt));

            UpdateLaneSwitchVisuals(dt);
            ProcessTrackSectionTriggers(position.z);
        }

        private void UpdateLaneSwitchVisuals(float dt)
        {
            // Reference values scale with lane width and switch time so tuning stays intuitive.
            float laneWidth = rightLane - leftLane;
            float duration = Mathf.Max(0.05f, laneSwitchDuration);
            float velocityRef = 2.2f * laneWidth / duration;
            float accelerationRef = 18f * laneWidth / (duration * duration);

            float velocity01 = Tanh(lateralVelocity / velocityRef);
            float acceleration01 = Tanh(lateralAcceleration / accelerationRef);

            if (characterVisual != null)
            {
                // Face toward where the body is heading.
                float yaw = maxFacingAngle * velocity01;

                // Lean into the push-off, then counter-lean slightly when planting to stop,
                // mixed with a lean in the direction of travel.
                float leanSignal = Mathf.Lerp(velocity01, acceleration01, pushOffLeanWeight);
                float roll = -maxLeanAngle * leanSignal;

                Quaternion targetRotation = baseVisualLocalRotation * Quaternion.Euler(0f, yaw, roll);
                float rotationBlend = 1f - Mathf.Exp(-22f * dt);
                characterVisual.localRotation = Quaternion.Slerp(characterVisual.localRotation, targetRotation, rotationBlend);

                // Weight shift: a slight dip when pushing off and when planting the foot.
                float dip = pushOffDip * Mathf.Abs(acceleration01);
                Vector3 targetLocalPos = baseVisualLocalPosition + Vector3.down * dip;
                characterVisual.localPosition = Vector3.Lerp(characterVisual.localPosition, targetLocalPos, rotationBlend);
            }

            if (characterAnimator != null)
            {
                float targetSpeed = 1f + Mathf.Abs(velocity01) * switchStrideBoost;
                characterAnimator.speed = Mathf.Lerp(characterAnimator.speed, targetSpeed, 1f - Mathf.Exp(-10f * dt));
            }
        }

        private static float Tanh(float value)
        {
            return (float)System.Math.Tanh(value);
        }

        private Transform FindDirectChildContaining(Transform descendant)
        {
            Transform current = descendant;
            while (current != null && current.parent != transform)
                current = current.parent;
            return current;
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
<<<<<<< HEAD
<<<<<<< Updated upstream
=======
=======
>>>>>>> origin/main
}

public sealed class TrackSectionSpawnTrigger : MonoBehaviour
{
    public MathRush.RunnerMovement Owner;

    private void OnTriggerEnter(Collider other)
    {
        if (Owner != null && other.GetComponent<MathRush.RunnerMovement>() != null)
            Owner.OnTrackSectionTriggered(this);
    }
<<<<<<< HEAD
>>>>>>> Stashed changes
}
=======
}
>>>>>>> origin/main

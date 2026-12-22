using UnityEngine;
using UnityEngine.InputSystem;

namespace MathRush
{
    // Makes the player run forward and switch between two lanes.
    public class RunnerMovement : MonoBehaviour
    {
        [SerializeField] private float forwardSpeed = 4f;
        [SerializeField] private float laneChangeSpeed = 10f;

        // The X position of each lane.
        private float leftLane = -1f;
        private float rightLane = 1f;

        // The lane the player wants to be in.
        private float targetLane;

        // Runs once when the game starts.
        private void Start()
        {
            targetLane = leftLane;
        }

        // Runs every frame.
        private void Update()
        {
            CheckInput();
            RunForward();
            MoveToLane();
        }

        // Press A for the left lane, D for the right lane.
        private void CheckInput()
        {
            // Stop here if there is no keyboard.
            if (Keyboard.current == null)
            {
                return;
            }

            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                targetLane = leftLane;
            }

            if (Keyboard.current.dKey.wasPressedThisFrame)
            {
                targetLane = rightLane;
            }
        }

        // Move the player forward along the Z axis.
        private void RunForward()
        {
            Vector3 position = transform.position;
            position.z = position.z + forwardSpeed * Time.deltaTime;
            transform.position = position;
        }

        // Slide the player sideways toward the chosen lane.
        private void MoveToLane()
        {
            Vector3 position = transform.position;
            position.x = Mathf.MoveTowards(position.x, targetLane, laneChangeSpeed * Time.deltaTime);
            transform.position = position;
        }
    }
<<<<<<< Updated upstream
=======
}

public sealed class TrackSectionSpawnTrigger : MonoBehaviour
{
    public MathRush.RunnerMovement Owner;

    private void OnTriggerEnter(Collider other)
    {
        if (Owner != null && other.GetComponent<MathRush.RunnerMovement>() != null)
            Owner.OnTrackSectionTriggered(this);
    }
>>>>>>> Stashed changes
}
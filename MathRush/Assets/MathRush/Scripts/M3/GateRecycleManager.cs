using System.Collections.Generic;
using UnityEngine;

namespace MathRush
{
    public class GateRecycleManager : MonoBehaviour
    {
        [SerializeField] private float gateSpacing = 20f;

        private Queue<Transform> passedGates = new Queue<Transform>();

        public void RecycleGate(Transform currentGate)
        {
            currentGate.gameObject.SetActive(false);

            passedGates.Enqueue(currentGate);

            if (passedGates.Count > 1)
            {
                Transform oldGate = passedGates.Dequeue();

                float furthestZ = GetFurthestGateZ();

                oldGate.position = new Vector3(
                    oldGate.position.x,
                    oldGate.position.y,
                    furthestZ + gateSpacing
                );

                oldGate.gameObject.SetActive(true);
            }
        }

        private float GetFurthestGateZ()
        {
            float furthestZ = float.MinValue;

            foreach (Transform gate in FindObjectsByType<Transform>(
                FindObjectsSortMode.None))
            {
                if (gate.parent == transform)
                {
                    furthestZ = Mathf.Max(furthestZ, gate.position.z);
                }
            }

            return furthestZ;
        }
    }
}
using UnityEngine;

namespace CheckpointRacer
{
    public sealed class FinishZone : MonoBehaviour
    {
        public CheckpointManager manager;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<RaceCarController>() != null)
            {
                manager.TryFinish();
            }
        }
    }
}

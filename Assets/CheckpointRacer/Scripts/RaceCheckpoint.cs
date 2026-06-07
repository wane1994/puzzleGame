using UnityEngine;

namespace CheckpointRacer
{
    public sealed class RaceCheckpoint : MonoBehaviour
    {
        public int index;
        public CheckpointManager manager;
        public Material normalMaterial;
        public Material nextMaterial;

        private Renderer checkpointRenderer;

        private void Awake()
        {
            checkpointRenderer = GetComponent<Renderer>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<RaceCarController>() != null)
            {
                manager.TryPassCheckpoint(this);
            }
        }

        public void SetIsNext(bool isNext)
        {
            if (checkpointRenderer == null)
            {
                checkpointRenderer = GetComponent<Renderer>();
            }

            checkpointRenderer.material = isNext ? nextMaterial : normalMaterial;
        }
    }
}

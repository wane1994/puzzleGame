using UnityEngine;

namespace TreasureIslandEscape
{
    public sealed class TreasurePickup : MonoBehaviour
    {
        public TreasureGameManager manager;

        private void Update()
        {
            transform.Rotate(0f, 45f * Time.deltaTime, 0f);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<IslandPlayerController>() == null)
            {
                return;
            }

            manager.CollectTreasure();
            Destroy(gameObject);
        }
    }
}

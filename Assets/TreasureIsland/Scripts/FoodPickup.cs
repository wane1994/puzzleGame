using UnityEngine;

namespace TreasureIslandEscape
{
    public sealed class FoodPickup : MonoBehaviour
    {
        public TreasureGameManager manager;
        public float hungerRestore = 25f;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<IslandPlayerController>() == null)
            {
                return;
            }

            manager.AddFood(hungerRestore);
            Destroy(gameObject);
        }
    }
}

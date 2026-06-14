using UnityEngine;

namespace TreasureIslandEscape
{
    public sealed class EscapeBoat : MonoBehaviour
    {
        public TreasureGameManager manager;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<IslandPlayerController>() != null)
            {
                manager.TryEscape();
            }
        }
    }
}

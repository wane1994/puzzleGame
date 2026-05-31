using UnityEngine;

namespace CubesAndButtons
{
    public sealed class GoalZone : MonoBehaviour
    {
        public HudController hud;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerController>() != null)
            {
                hud.ShowWin();
            }
        }
    }
}

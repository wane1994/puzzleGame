using UnityEngine;

namespace CubesAndButtons
{
    public sealed class GoalZone : MonoBehaviour
    {
        public HudController hud;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponent<PlayerController>() == null)
            {
                return;
            }

            hud?.ShowWin();

            var bootstrapper = PuzzleBootstrapper.Instance ?? FindObjectOfType<PuzzleBootstrapper>();
            if (bootstrapper != null)
            {
                bootstrapper.StartTransitionToLevel2();
            }
        }
    }
}

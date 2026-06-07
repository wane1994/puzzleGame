using UnityEngine;
using UnityEngine.UI;

namespace CheckpointRacer
{
    public sealed class RaceHud : MonoBehaviour
    {
        public Text statusText;
        public Text finishText;

        private float speed;
        private string hint = "Drive through the blue checkpoint.";

        public void SetSpeed(float metersPerSecond)
        {
            speed = metersPerSecond;
        }

        public void SetRaceState(int nextCheckpointIndex, int totalCheckpoints, float elapsedTime, bool finished)
        {
            if (finished)
            {
                finishText.text = $"Finish!\nTime: {elapsedTime:0.00}s";
                finishText.gameObject.SetActive(true);
                statusText.text = "Race complete. Press Play again to restart.";
                return;
            }

            statusText.text =
                $"Checkpoint: {Mathf.Min(nextCheckpointIndex + 1, totalCheckpoints)}/{totalCheckpoints}\n" +
                $"Time: {elapsedTime:0.00}s   Speed: {speed * 3.6f:0} km/h\n" +
                $"WASD / Arrows: drive   R: reset\n" +
                hint;
        }

        public void ShowHint(string message)
        {
            hint = message;
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace TreasureIslandEscape
{
    public sealed class TreasureHud : MonoBehaviour
    {
        public Text statusText;
        public Text messageText;

        private string hint = "Find the treasure.";

        public void SetState(float hunger, int food, bool hasTreasure, bool escapeStarted, float escapeTimer, string defaultHint)
        {
            string treasureText = hasTreasure ? "Treasure: yes" : "Treasure: no";
            string timerText = escapeStarted ? $"\nEscape timer: {Mathf.CeilToInt(escapeTimer)}s" : "";
            statusText.text =
                $"Hunger: {Mathf.CeilToInt(hunger)}%\n" +
                $"Food: {food}\n" +
                $"{treasureText}{timerText}\n" +
                $"WASD / Arrows: move   Shift: run   R: reset\n" +
                $"{(string.IsNullOrEmpty(hint) ? defaultHint : hint)}";
        }

        public void ShowHint(string message)
        {
            hint = message;
        }

        public void ShowVictory(string message)
        {
            messageText.text = message;
            messageText.color = new Color(0.55f, 1f, 0.55f);
            messageText.gameObject.SetActive(true);
            statusText.text = "Victory!";
        }

        public void ShowDefeat(string message)
        {
            messageText.text = message;
            messageText.color = new Color(1f, 0.45f, 0.4f);
            messageText.gameObject.SetActive(true);
            statusText.text = "Defeat. Press Play again to restart.";
        }
    }
}

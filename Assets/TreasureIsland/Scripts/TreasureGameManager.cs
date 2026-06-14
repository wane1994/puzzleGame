using UnityEngine;

namespace TreasureIslandEscape
{
    public sealed class TreasureGameManager : MonoBehaviour
    {
        public TreasureHud hud;
        public IslandPlayerController player;
        public float hunger = 100f;
        public float hungerDrainPerSecond = 3.5f;
        public float escapeTime = 60f;

        private int foodCollected;
        private bool hasTreasure;
        private bool escapeStarted;
        private bool gameOver;
        private float escapeTimer;

        public bool HasTreasure => hasTreasure;
        public bool EscapeStarted => escapeStarted;
        public bool GameOver => gameOver;
        public float HungerSpeedFactor => hunger > 45f ? 1f : 0.65f;

        private void Start()
        {
            escapeTimer = escapeTime;
            hud.SetState(hunger, foodCollected, hasTreasure, escapeStarted, escapeTimer, "Find the treasure.");
        }

        private void Update()
        {
            if (gameOver)
            {
                return;
            }

            hunger = Mathf.Max(0f, hunger - hungerDrainPerSecond * Time.deltaTime);
            if (hunger <= 0f)
            {
                Lose("You died from hunger.");
                return;
            }

            if (escapeStarted)
            {
                escapeTimer -= Time.deltaTime;
                if (escapeTimer <= 0f)
                {
                    Lose("Time is over. The island curse caught you.");
                    return;
                }
            }

            string hint = escapeStarted ? "Run to the boat!" : "Find the treasure.";
            hud.SetState(hunger, foodCollected, hasTreasure, escapeStarted, escapeTimer, hint);
        }

        public void AddFood(float hungerAmount)
        {
            if (gameOver)
            {
                return;
            }

            foodCollected++;
            hunger = Mathf.Min(100f, hunger + hungerAmount);
            hud.ShowHint("Food collected. Hunger restored.");
        }

        public void CollectTreasure()
        {
            if (gameOver || hasTreasure)
            {
                return;
            }

            hasTreasure = true;
            escapeStarted = true;
            escapeTimer = escapeTime;
            hud.ShowHint("The island curse awakened. Run to the boat!");
        }

        public void TouchMonster()
        {
            if (!gameOver)
            {
                Lose("A monster caught you.");
            }
        }

        public void TryEscape()
        {
            if (gameOver)
            {
                return;
            }

            if (!hasTreasure)
            {
                hud.ShowHint("The boat is locked by the curse. Find the treasure first.");
                return;
            }

            gameOver = true;
            hud.ShowVictory("You escaped with the treasure!");
        }

        private void Lose(string message)
        {
            gameOver = true;
            hud.ShowDefeat(message);
        }
    }
}

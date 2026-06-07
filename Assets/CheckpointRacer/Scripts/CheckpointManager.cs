using System.Collections.Generic;
using UnityEngine;

namespace CheckpointRacer
{
    public sealed class CheckpointManager : MonoBehaviour
    {
        public RaceHud hud;

        private readonly List<RaceCheckpoint> checkpoints = new List<RaceCheckpoint>();
        private int nextCheckpointIndex;
        private float startTime;
        private bool raceFinished;

        public int NextCheckpointIndex => nextCheckpointIndex;
        public int TotalCheckpoints => checkpoints.Count;
        public bool AllCheckpointsPassed => nextCheckpointIndex >= checkpoints.Count;

        public void RegisterCheckpoint(RaceCheckpoint checkpoint)
        {
            checkpoints.Add(checkpoint);
            checkpoints.Sort((a, b) => a.index.CompareTo(b.index));
        }

        public void StartRace()
        {
            startTime = Time.time;
            nextCheckpointIndex = 0;
            raceFinished = false;
            RefreshCheckpointMaterials();
            hud.SetRaceState(nextCheckpointIndex, checkpoints.Count, 0f, false);
        }

        private void Update()
        {
            if (!raceFinished)
            {
                hud.SetRaceState(nextCheckpointIndex, checkpoints.Count, Time.time - startTime, false);
            }
        }

        public void TryPassCheckpoint(RaceCheckpoint checkpoint)
        {
            if (raceFinished || checkpoint.index != nextCheckpointIndex)
            {
                return;
            }

            nextCheckpointIndex++;
            RefreshCheckpointMaterials();
            hud.ShowHint($"Checkpoint {nextCheckpointIndex}/{checkpoints.Count}");
        }

        public void TryFinish()
        {
            if (raceFinished || !AllCheckpointsPassed)
            {
                hud.ShowHint("Pass all checkpoints before finishing.");
                return;
            }

            raceFinished = true;
            hud.SetRaceState(nextCheckpointIndex, checkpoints.Count, Time.time - startTime, true);
        }

        private void RefreshCheckpointMaterials()
        {
            foreach (RaceCheckpoint checkpoint in checkpoints)
            {
                checkpoint.SetIsNext(checkpoint.index == nextCheckpointIndex);
            }
        }
    }
}

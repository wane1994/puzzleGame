using UnityEngine;

namespace CheckpointRacer
{
    public sealed class BoostPad : MonoBehaviour
    {
        public float boostForce = 8f;

        private void OnTriggerEnter(Collider other)
        {
            RaceCarController car = other.GetComponent<RaceCarController>();
            if (car != null)
            {
                car.Boost(boostForce);
            }
        }
    }
}

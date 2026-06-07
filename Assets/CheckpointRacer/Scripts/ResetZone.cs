using UnityEngine;

namespace CheckpointRacer
{
    public sealed class ResetZone : MonoBehaviour
    {
        public RaceCarController car;

        private void OnTriggerEnter(Collider other)
        {
            RaceCarController enteredCar = other.GetComponent<RaceCarController>();
            if (enteredCar != null && enteredCar == car)
            {
                car.ResetCar();
            }
        }
    }
}

using UnityEngine;

namespace CubesAndButtons
{
    public sealed class Door : MonoBehaviour
    {
        public int requiredButtons = 2;
        public Vector3 closedPosition;
        public Vector3 openPosition;
        public float moveSpeed = 4f;

        public int PressedButtonCount { get; private set; }

        private Vector3 targetPosition;

        private void Start()
        {
            targetPosition = closedPosition;
        }

        private void Update()
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        }

        public void RefreshDoorState()
        {
            ButtonPlate[] buttons = FindObjectsOfType<ButtonPlate>();
            PressedButtonCount = 0;

            foreach (ButtonPlate button in buttons)
            {
                if (button.linkedDoor == this && button.IsPressed)
                {
                    PressedButtonCount++;
                }
            }

            targetPosition = PressedButtonCount >= requiredButtons ? openPosition : closedPosition;
        }
    }
}

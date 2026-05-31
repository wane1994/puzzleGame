using UnityEngine;

namespace CubesAndButtons
{
    public sealed class ButtonPlate : MonoBehaviour
    {
        public Material normalMaterial;
        public Material activeMaterial;
        public Door linkedDoor;

        private HudController hud;
        private Renderer buttonRenderer;
        private int objectsOnButton;

        public bool IsPressed => objectsOnButton > 0;

        private void Awake()
        {
            buttonRenderer = GetComponent<Renderer>();
        }

        public void SetHud(HudController newHud)
        {
            hud = newHud;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!CanPressButton(other))
            {
                return;
            }

            objectsOnButton++;
            RefreshState();
        }

        private void OnTriggerExit(Collider other)
        {
            if (!CanPressButton(other))
            {
                return;
            }

            objectsOnButton = Mathf.Max(0, objectsOnButton - 1);
            RefreshState();
        }

        private void RefreshState()
        {
            buttonRenderer.material = IsPressed ? activeMaterial : normalMaterial;
            linkedDoor.RefreshDoorState();
            hud.SetButtonsPressed(linkedDoor.PressedButtonCount, linkedDoor.requiredButtons);
        }

        private static bool CanPressButton(Collider other)
        {
            return other.GetComponent<PlayerController>() != null || other.GetComponent<PushableCube>() != null;
        }
    }
}

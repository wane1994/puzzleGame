using UnityEngine;
using UnityEngine.UI;

namespace CubesAndButtons
{
    public sealed class HudController : MonoBehaviour
    {
        public Text objectiveText;
        public Text winText;

        private int pressedButtons;
        private int totalButtons;

        public void SetButtonsPressed(int pressed, int total)
        {
            pressedButtons = pressed;
            totalButtons = total;
            objectiveText.text = $"WASD / Arrows: move   R: reset\nPush cubes onto buttons: {pressedButtons}/{totalButtons}";
        }

        public void ShowHint(string message)
        {
            objectiveText.text = $"{message}\nButtons pressed: {pressedButtons}/{totalButtons}";
        }

        public void ShowWin()
        {
            winText.text = "Uusi level!";
            winText.gameObject.SetActive(true);
            objectiveText.text = "Seuraava taso rakennetaan tässä samassa kohtauksessa...";
        }
    }
}

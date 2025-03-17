using UnityEngine;
using UnityEngine.UI;

public class ButtonToggleController : MonoBehaviour
{
    public Button powerButton;
    public PowerLineToggle powerLineToggle;

    public Button dataButton;
    public DataLineToggle dataLineToggle;

    private Color activeColour = new Color(0f, 0.8f, 0f);
    private Color inactiveColour = new Color(0.8f, 0f, 0f);

    private bool isActive = false;

    void Start()
    {
        RefreshButtonColour();
    }

    public void OnPowerButtonPressed()
    {
        powerLineToggle.TogglePowerLines();
        RefreshButtonColour();
    }

    public void OnDataButtonPressed()
    {
        dataLineToggle.ToggleDataLines();
        RefreshButtonColour();
    }

    public void RefreshButtonColour()
    {
        // --- POWER BUTTON ---
        if (powerLineToggle.linesParent != null)
        {
            foreach (Transform line in powerLineToggle.linesParent.transform)
            {
                isActive = line.gameObject.activeSelf;
                Debug.Log($"Power Line '{line.name}' active: {isActive}");
                break; // We only check the first line's state
            }

            var colours = powerButton.colors;
            Color desiredColour = isActive ? activeColour : inactiveColour;
            colours.normalColor = desiredColour;
            colours.highlightedColor = desiredColour;
            colours.pressedColor = desiredColour;
            colours.selectedColor = desiredColour;
            powerButton.colors = colours;
            Debug.Log($"Power Button Color set to: {(isActive ? "Green" : "Red")}");
        }
        else
        {
            Debug.LogWarning("PowerLineToggle.linesParent is null!");
        }

        // --- DATA BUTTON ---
        if (dataLineToggle.dataLinesParent != null)
        {
            foreach (Transform line in dataLineToggle.dataLinesParent.transform)
            {
                isActive = line.gameObject.activeSelf;
                Debug.Log($"Data Line '{line.name}' active: {isActive}");
                break;
            }

            var colours = dataButton.colors;
            Color desiredColour = isActive ? activeColour : inactiveColour;
            colours.normalColor = desiredColour;
            colours.highlightedColor = desiredColour;
            colours.pressedColor = desiredColour;
            colours.selectedColor = desiredColour;
            dataButton.colors = colours;
            Debug.Log($"Data Button Color set to: {(isActive ? "Green" : "Red")}");
        }
        else
        {
            Debug.LogWarning("DataLineToggle.dataLinesParent is null!");
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

public class ButtonToggleController : MonoBehaviour
{
    public Button powerButton;
    public PowerLineToggle powerLineToggle;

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

    public void RefreshButtonColour()
    {
        if (powerLineToggle.linesParent == null)
        {
            Debug.LogWarning("Lines Parent is not assigned in PowerLineToggle!");
            return;
        }

        foreach (Transform line in powerLineToggle.linesParent.transform)
        {
            isActive = line.gameObject.activeSelf;
            break;
        }

        var colours = powerButton.colors;
        Color desiredColour = isActive ? activeColour : inactiveColour;

        colours.normalColor = desiredColour;
        colours.highlightedColor = desiredColour;
        colours.pressedColor = desiredColour;
        colours.selectedColor = desiredColour;

        powerButton.colors = colours;
    }
}

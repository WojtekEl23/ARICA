using UnityEngine;
using UnityEngine.UI;

public class ButtonToggleController : MonoBehaviour
{
    public Button powerButton;
    public PowerLineToggle powerLineToggle;

    public Button dataButton;
    public DataLineToggle dataLineToggle;

    public Button peopleButton;          
    public GameObject peopleGroup;            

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

    public void OnPeopleButtonPressed()
    {
        if (peopleGroup != null)
        {
            peopleGroup.SetActive(!peopleGroup.activeSelf);
            RefreshButtonColour();
        }
    }

    public void RefreshButtonColour()
    {
        // --- POWER BUTTON ---
        if (powerLineToggle.linesParent != null)
        {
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

        // --- DATA BUTTON ---
        if (dataLineToggle.dataLinesParent != null)
        {
            foreach (Transform line in dataLineToggle.dataLinesParent.transform)
            {
                isActive = line.gameObject.activeSelf;
                break;
            }

            var colours = dataButton.colors;
            Color desiredColour = isActive ? activeColour : inactiveColour;
            colours.normalColor = desiredColour;
            colours.highlightedColor = desiredColour;
            colours.pressedColor = desiredColour;
            colours.selectedColor = desiredColour;
            dataButton.colors = colours;
        }

        // --- PEOPLE BUTTON ---
        if (peopleGroup != null && peopleButton != null)
        {
            isActive = peopleGroup.activeSelf;

            var colours = peopleButton.colors;
            Color desiredColour = isActive ? activeColour : inactiveColour;
            colours.normalColor = desiredColour;
            colours.highlightedColor = desiredColour;
            colours.pressedColor = desiredColour;
            colours.selectedColor = desiredColour;
            peopleButton.colors = colours;
        }
    }
}

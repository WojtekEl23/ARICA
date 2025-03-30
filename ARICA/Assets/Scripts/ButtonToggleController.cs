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
        Debug.Log("[ButtonToggleController] Start() called.");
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
            bool currentState = peopleGroup.activeSelf;
            Debug.Log($"[People Button] Current state: {currentState}, toggling to: {!currentState}");
            peopleGroup.SetActive(!currentState);
            RefreshButtonColour();
        }
        else
        {
            Debug.LogWarning("[People Button] peopleGroup is not assigned!");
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
                Debug.Log($"[Power] Checking line: {line.name}, Active: {isActive}");
                break;
            }

            var colours = powerButton.colors;
            Color desiredColour = isActive ? activeColour : inactiveColour;
            colours.normalColor = desiredColour;
            colours.highlightedColor = desiredColour;
            colours.pressedColor = desiredColour;
            colours.selectedColor = desiredColour;
            powerButton.colors = colours;
            Debug.Log($"[Power Button] Set to {(isActive ? "Green" : "Red")}");
        }

        // --- DATA BUTTON ---
        if (dataLineToggle.dataLinesParent != null)
        {
            foreach (Transform line in dataLineToggle.dataLinesParent.transform)
            {
                isActive = line.gameObject.activeSelf;
                Debug.Log($"[Data] Checking line: {line.name}, Active: {isActive}");
                break;
            }

            var colours = dataButton.colors;
            Color desiredColour = isActive ? activeColour : inactiveColour;
            colours.normalColor = desiredColour;
            colours.highlightedColor = desiredColour;
            colours.pressedColor = desiredColour;
            colours.selectedColor = desiredColour;
            dataButton.colors = colours;
            Debug.Log($"[Data Button] Set to {(isActive ? "Green" : "Red")}");
        }

        // --- PEOPLE BUTTON ---
        if (peopleGroup != null && peopleButton != null)
        {
            isActive = peopleGroup.activeSelf;
            Debug.Log($"[People] Group Active: {isActive}");

            var colours = peopleButton.colors;
            Color desiredColour = isActive ? activeColour : inactiveColour;
            colours.normalColor = desiredColour;
            colours.highlightedColor = desiredColour;
            colours.pressedColor = desiredColour;
            colours.selectedColor = desiredColour;
            peopleButton.colors = colours;

            Debug.Log($"[People Button] Set to {(isActive ? "Green" : "Red")}");
        }
        else
        {
            if (peopleGroup == null)
                Debug.LogWarning("[People Button] peopleGroup is NULL!");

            if (peopleButton == null)
                Debug.LogWarning("[People Button] peopleButton is NULL!");
        }
    }
}

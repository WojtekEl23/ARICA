using UnityEngine;
using UnityEngine.UI;

public class PeopleController : MonoBehaviour
{
    public Toggle peopleToggle;
    public Button peopleToggleButton;
    private GameObject peopleGroup;

    private Color activeColour = new Color(0f, 0.8f, 0f); // Green
    private Color inactiveColour = new Color(0.8f, 0f, 0f); // Red

    void Start()
    {
        if (peopleToggle != null)
        {
            peopleToggle.onValueChanged.AddListener(TogglePeopleVisibility);
        }
        RefreshButtonColor();
    }

    public void SetTilesPrefab(GameObject tilesPrefab)
    {
        Transform people = tilesPrefab.transform.Find("People");
        if (people != null)
        {
            peopleGroup = people.gameObject;
            RefreshButtonColor();
        }
        else
        {
            Debug.LogWarning("People group not found in spawned prefab.");
        }
    }


    void TogglePeopleVisibility(bool isVisible)
    {
        if (peopleGroup != null)
        {
            peopleGroup.SetActive(isVisible);
            RefreshButtonColor();
        }
    }

    public void TogglePeopleFromButton()
{
    if (peopleGroup == null) return;

    bool isActive = peopleGroup.activeSelf;
        peopleGroup.SetActive(!isActive);
        RefreshButtonColor();
    }

    private void RefreshButtonColor()
    {
        if (peopleToggleButton == null || peopleGroup == null) return;

        bool isActive = peopleGroup.activeSelf;
        var colors = peopleToggleButton.colors;

        Color targetColor = isActive ? activeColour : inactiveColour;

        colors.normalColor = targetColor;
        colors.highlightedColor = targetColor;
        colors.pressedColor = targetColor;
        colors.selectedColor = targetColor;

        peopleToggleButton.colors = colors;

        Debug.Log($"[PeopleController] Button color set to {(isActive ? "Green" : "Red")}");
    }


}

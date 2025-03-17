using UnityEngine;
using UnityEngine.UI;


public class SettingsMenuXR : MonoBehaviour
{
    public GameObject settingsPanel; // Assign in Inspector
    private bool isExpanded = false;

    void Start()
    {
        settingsPanel.SetActive(false); // Ensure it starts hidden

        // Check if using a standard UI button
        Button btn = GetComponent<Button>();
        if (btn != null)
            btn.onClick.AddListener(ToggleSettings);

        // If using XR, check for XR interactions
        UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable xrButton = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (xrButton != null)
            xrButton.selectEntered.AddListener((interactor) => ToggleSettings());
    }

    void ToggleSettings()
    {
        isExpanded = !isExpanded;
        settingsPanel.SetActive(isExpanded);
    }
}


using UnityEngine;
using TMPro;

public class FreeModeToggleButton : MonoBehaviour
{
    public TextMeshProUGUI buttonText;

    void Start()
    {
        UpdateButtonText();
    }

    public void ToggleFreeMode()
    {
        if (FreeModeManager.Instance != null)
        {
            if (FreeModeManager.Instance.isFreeMode)
                FreeModeManager.Instance.DisableFreeMode();
            else
                FreeModeManager.Instance.EnableFreeMode();

            UpdateButtonText();
        }
    }

    void UpdateButtonText()
    {
        if (buttonText != null && FreeModeManager.Instance != null)
        {
            buttonText.text = FreeModeManager.Instance.isFreeMode ? "Free Mode: ON" : "Free Mode: OFF";
        }
    }
}
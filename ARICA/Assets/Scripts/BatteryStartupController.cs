using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BatteryStartupController : MonoBehaviour
{
    [Header("Battery Settings")]
    public BatteryScript batteryScript;
    public bool startWithEmptyBattery = false;

    [Header("UI Toggle")]
    public Button toggleButton;
    public TMP_Text toggleButtonText;
    public Image toggleButtonBackground;
    public Color fullColor = Color.green;
    public Color emptyColor = Color.red;

    private void Start()
    {
        if (toggleButton != null)
            toggleButton.onClick.AddListener(ToggleBatteryState);

        ApplyBatteryState();
        UpdateButtonVisuals();
    }

    public void ToggleBatteryState()
    {
        startWithEmptyBattery = !startWithEmptyBattery;
        Debug.Log("Battery toggle pressed. Now: " + (startWithEmptyBattery ? "Empty" : "Full"));

        ApplyBatteryState();
        UpdateButtonVisuals();
    }

    private void ApplyBatteryState()
    {
        if (batteryScript == null || batteryScript.tilesPrefab == null)
        {
            Debug.LogWarning("BatteryScript or tilesPrefab is missing.");
            return;
        }

        if (startWithEmptyBattery)
        {
            batteryScript.HideAllBatteryBlocks();
            Debug.Log("Battery visually set to: EMPTY");
        }
        else
        {
            batteryScript.ResetBattery();
            Debug.Log("Battery manually set to: FULL");
        }
    }

    private void UpdateButtonVisuals()
    {
        if (toggleButtonText != null)
            toggleButtonText.text = "Battery: " + (startWithEmptyBattery ? "Empty" : "Full");

        if (toggleButtonBackground != null)
            toggleButtonBackground.color = startWithEmptyBattery ? emptyColor : fullColor;
    }
}
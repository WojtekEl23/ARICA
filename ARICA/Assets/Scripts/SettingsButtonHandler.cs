using UnityEngine;

public class SettingsButtonHandler : MonoBehaviour
{
    public GameObject batteryUI;
    public GameObject settingsPanel;

    public void OpenSettings()
    {
        if (batteryUI != null)
            batteryUI.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (batteryUI != null)
            batteryUI.SetActive(true);
    }
}

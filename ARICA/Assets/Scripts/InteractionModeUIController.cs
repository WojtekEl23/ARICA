using UnityEngine;

public class InteractionModeUIController : MonoBehaviour
{
    [Header("Selection Box References")]
    public GameObject selectionBoxDefault;
    public GameObject selectionBoxInfo;
    public GameObject selectionBoxFree;

    [Header("Battery UI (Only for Default Mode)")]
    public GameObject batteryUI;

    [Header("Model Spawn Flag (Set this from your CityInteractionManager when ready)")]
    public bool modelIsSpawned = false;

    private enum Mode
    {
        None,
        Default,
        Info,
        Free
    }

    private Mode currentMode = Mode.None;

    public void SetToDefaultMode()
    {
        ToggleMode(Mode.Default);
    }

    public void SetToInfoMode()
    {
        ToggleMode(Mode.Info);
    }

    public void SetToFreeMode()
    {
        ToggleMode(Mode.Free);
    }

    private void ToggleMode(Mode newMode)
    {
       
        if (currentMode == newMode)
        {
            HideAllSelectionBoxes();
            batteryUI?.SetActive(false);
            currentMode = Mode.None;
            return;
        }

       
        currentMode = newMode;

       
        HideAllSelectionBoxes();

       
        switch (newMode)
        {
            case Mode.Default:
                selectionBoxDefault?.SetActive(true);
                batteryUI?.SetActive(modelIsSpawned);
                break;

            case Mode.Info:
                selectionBoxInfo?.SetActive(true);
                batteryUI?.SetActive(false);
                break;

            case Mode.Free:
                selectionBoxFree?.SetActive(true);
                batteryUI?.SetActive(false);
                break;
        }
    }

    private void HideAllSelectionBoxes()
    {
        selectionBoxDefault?.SetActive(false);
        selectionBoxInfo?.SetActive(false);
        selectionBoxFree?.SetActive(false);
    }
}

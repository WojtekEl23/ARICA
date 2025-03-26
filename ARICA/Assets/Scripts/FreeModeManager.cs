using UnityEngine;

public class FreeModeManager : MonoBehaviour
{
    public static FreeModeManager Instance;
    public bool isFreeMode = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // Avoid duplicates
            return;
        }

        Instance = this;
    }

    public void ToggleAllFailureButtons(bool state)
    {
        FailureButtonHandler[] buttons = FindObjectsOfType<FailureButtonHandler>(true);
        foreach (var button in buttons)
        {
            button.gameObject.SetActive(state);
        }
    }

    public void EnableFreeMode()
    {
        isFreeMode = true;
        Debug.Log("Free Mode Enabled");
        ToggleAllFailureButtons(true);
    }

    public void DisableFreeMode()
    {
        isFreeMode = false;
        Debug.Log("Free Mode Disabled");
        ToggleAllFailureButtons(false);
    }

}
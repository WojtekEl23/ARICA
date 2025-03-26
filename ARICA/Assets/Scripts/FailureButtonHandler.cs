using UnityEngine;

public class FailureButtonHandler : MonoBehaviour
{
    public GameObject lightsToDisable; // Optional visual feedback (like DataCentreLights)
    public FreeModeFailure freeModeFailure; // Reference to the FreeModeFailure script

    public void TriggerFailure()
    {
        if (FreeModeManager.Instance != null && FreeModeManager.Instance.isFreeMode)
        {
            if (lightsToDisable != null)
            {
                lightsToDisable.SetActive(false);
                Debug.Log("Data Centre lights turned off from failure button.");
            }

            if (freeModeFailure != null)
            {
                freeModeFailure.TriggerCascadingFailure();
            }
            else
            {
                Debug.LogWarning("FreeModeFailure script is not assigned.");
            }

            gameObject.SetActive(false); // Hide the button after triggering
        }
    }

    private void OnEnable()
    {
        // Button only appears if free mode is active
        if (FreeModeManager.Instance != null)
        {
            gameObject.SetActive(FreeModeManager.Instance.isFreeMode);
        }
    }
}
using UnityEngine;

public class FailureTrigger : MonoBehaviour
{
    [Tooltip("Assign the lights to turn off when failure is triggered.")]
    public GameObject lightsToDisable;

    private void OnMouseDown()
    {
        if (FreeModeManager.Instance != null && FreeModeManager.Instance.isFreeMode)
        {
            if (lightsToDisable != null)
            {
                lightsToDisable.SetActive(false);
                Debug.Log($"{gameObject.name} triggered power failure. Lights OFF.");
            }
            else
            {
                Debug.LogWarning("No lights assigned to turn off.");
            }
        }
        else
        {
            Debug.Log("Tapped, but Free Mode is OFF – ignoring click.");
        }
    }
}

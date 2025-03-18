using UnityEngine;

public class LightToggle : MonoBehaviour
{
    [Header("Parent Object that contains lights")]
    public GameObject lightsParent;

    private bool areLightsOn = true;

    // Toggle lights on/off
    public void ToggleLights()
    {
        if (lightsParent == null)
        {
            Debug.LogWarning("Lights Parent is not assigned in LightToggle!");
            return;
        }

        areLightsOn = !areLightsOn;

        foreach (Transform light in lightsParent.transform)
        {
            light.gameObject.SetActive(areLightsOn);
        }
    }

}

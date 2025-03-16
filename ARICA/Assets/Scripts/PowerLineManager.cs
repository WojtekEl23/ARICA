using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class PowerLineManager : MonoBehaviour
{
    public ObjectSpawner objectSpawner;
    public PowerLineToggle powerLineToggle;

        void OnEnable()
    {
        Debug.Log("PowerLineManager enabled and subscribed to objectSpawner.");
        objectSpawner.objectSpawned += OnObjectSpawned;
    }

    void OnDisable()
    {
        objectSpawner.objectSpawned -= OnObjectSpawned;
        Debug.Log("PowerLineManager disabled and unsubscribed.");
    }


    private void OnObjectSpawned(GameObject spawnedObject)
    {
        Debug.Log($" PowerLineManager detected spawn: {spawnedObject.name}");

        Transform powerLines = spawnedObject.transform.Find("PowerLines");

        if (powerLines != null)
        {
            powerLineToggle.linesParent = powerLines.gameObject;
            Debug.Log($" PowerLines assigned: {powerLines.gameObject.name}");
            FindObjectOfType<ButtonToggleController>().RefreshButtonColour();
        }
        else
        {
            Debug.LogWarning($" PowerLines NOT found inside: {spawnedObject.name}");
        }
    }
}

using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class DataLineManager : MonoBehaviour
{
    public ObjectSpawner objectSpawner;
    public DataLineToggle dataLineToggle;

    void OnEnable()
    {
        Debug.Log("DataLineManager enabled and subscribed to objectSpawner.");
        objectSpawner.objectSpawned += OnObjectSpawned;
    }

    void OnDisable()
    {
        objectSpawner.objectSpawned -= OnObjectSpawned;
        Debug.Log("DataLineManager disabled and unsubscribed.");
    }

    private void OnObjectSpawned(GameObject spawnedObject)
    {
        Debug.Log($"DataLineManager detected spawn: {spawnedObject.name}");

        Transform dataLines = spawnedObject.transform.Find("DataLines");

        if (dataLines != null)
        {
            dataLineToggle.SetDataLinesParent(dataLines.gameObject);
            Debug.Log($"DataLines assigned: {dataLines.gameObject.name}");
            FindObjectOfType<ButtonToggleController>().RefreshButtonColour();
        }
        else
        {
            Debug.LogWarning($"DataLines NOT found inside: {spawnedObject.name}");
        }
    }
}

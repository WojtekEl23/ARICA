using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class PowerLineManager : MonoBehaviour
{
    public ObjectSpawner objectSpawner;
    public PowerLineToggle powerLineToggle;

    void OnEnable()
    {
        objectSpawner.objectSpawned += OnObjectSpawned;
    }

    void OnDisable()
    {
        objectSpawner.objectSpawned -= OnObjectSpawned;
    }

    private void OnObjectSpawned(GameObject spawnedObject)
    {
        Transform powerLines = spawnedObject.transform.Find("PowerLines");

        if (powerLines != null)
        {
            powerLineToggle.linesParent = powerLines.gameObject;
            Debug.Log("PowerLines found and assigned.");
        }
        else
        {
            Debug.LogWarning("No PowerLines object found in spawned tile.");
        }
    }
}

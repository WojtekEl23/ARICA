using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class LightManager : MonoBehaviour
{
    public ObjectSpawner objectSpawner;
    public LightToggle garageLightToggle;
    public LightToggle hospitalLightToggle;
    public LightToggle dataCentreLightToggle;

    void OnEnable()
    {
        Debug.Log("LightManager enabled and subscribed to ObjectSpawner.");
        objectSpawner.objectSpawned += OnObjectSpawned;
    }

    void OnDisable()
    {
        objectSpawner.objectSpawned -= OnObjectSpawned;
        Debug.Log("LightManager disabled and unsubscribed.");
    }

    private void OnObjectSpawned(GameObject spawnedObject)
    {
        Debug.Log($"LightManager detected spawn: {spawnedObject.name}");

        // Find lights inside the spawned prefab
        Transform garageLights = spawnedObject.transform.Find("GarageLights");
        Transform hospitalLights = spawnedObject.transform.Find("HospitalLights");
        Transform dataCentreLights = spawnedObject.transform.Find("DataCentreLights");

        // Assign if found
        if (garageLights != null)
        {
            garageLightToggle.lightsParent = garageLights.gameObject;
            Debug.Log("GarageLights assigned!");
        }
        else
        {
            Debug.LogWarning("GarageLights NOT found!");
        }

        if (hospitalLights != null)
        {
            hospitalLightToggle.lightsParent = hospitalLights.gameObject;
            Debug.Log("HospitalLights assigned!");
        }
        else
        {
            Debug.LogWarning("HospitalLights NOT found!");
        }

        if (dataCentreLights != null)
        {
            dataCentreLightToggle.lightsParent = dataCentreLights.gameObject;
            Debug.Log("DataCentreLights assigned!");
        }
        else
        {
            Debug.LogWarning("DataCentreLights NOT found!");
        }
    }
}

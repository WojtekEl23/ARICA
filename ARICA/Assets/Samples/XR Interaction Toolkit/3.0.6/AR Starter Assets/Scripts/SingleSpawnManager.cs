using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class SingleSpawnManager : MonoBehaviour
{
    public ObjectSpawner objectSpawner;
    private GameObject currentSpawnedObject;

    public void SpawnSingleObject(Vector3 spawnPoint, Vector3 spawnNormal)
    {
        // Destroy the existing object if it exists
        if (currentSpawnedObject != null)
        {
            Destroy(currentSpawnedObject);
        }

        // Trigger the ObjectSpawner to spawn a new object
        if (objectSpawner.TrySpawnObject(spawnPoint, spawnNormal))
        {
            // Store the reference to the newly spawned object
            currentSpawnedObject = objectSpawner.GetComponentInChildren<Transform>().GetChild(objectSpawner.GetComponentInChildren<Transform>().childCount - 1).gameObject;
        }
    }
}
using UnityEngine;

public class OneTimeSpawner : MonoBehaviour
{
    [SerializeField] private GameObject objectPrefab; // The prefab to spawn
    [SerializeField] private Transform spawnPoint;   // Where to spawn the object

    private bool hasSpawned = false; // Prevents multiple spawns

    public void SpawnObject()
    {
        if (hasSpawned || objectPrefab == null || spawnPoint == null)
            return; // Stop if already spawned or missing references

        Instantiate(objectPrefab, spawnPoint.position, spawnPoint.rotation);
        hasSpawned = true; // Mark that we've spawned the object
    }
}

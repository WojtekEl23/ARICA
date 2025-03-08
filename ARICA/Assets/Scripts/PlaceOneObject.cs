using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceOneObject : MonoBehaviour
{
    [SerializeField] private GameObject objectToSpawn; // Assign your prefab in the Inspector
    private GameObject spawnedObject;
    private ARRaycastManager raycastManager;

    private void Start()
    {
        raycastManager = FindFirstObjectByType<ARRaycastManager>(); // Get ARRaycastManager
    }

    private void Update()
    {
        if (spawnedObject != null) return; // Only allow one object

        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            List<ARRaycastHit> hits = new List<ARRaycastHit>();
            if (raycastManager.Raycast(Input.GetTouch(0).position, hits, TrackableType.PlaneWithinPolygon))
            {
                Pose hitPose = hits[0].pose;
                spawnedObject = Instantiate(objectToSpawn, hitPose.position, hitPose.rotation);
            }
        }
    }
}

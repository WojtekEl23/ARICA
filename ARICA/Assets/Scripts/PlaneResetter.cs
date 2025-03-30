using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class PlaneResetter : MonoBehaviour
{
    public ARPlaneManager planeManager;

    public void ResetPlaneDetection()
    {
        planeManager.enabled = false;

        foreach (var plane in planeManager.trackables)
        {
            plane.gameObject.SetActive(false);
        }

        planeManager.enabled = true;
    }
}
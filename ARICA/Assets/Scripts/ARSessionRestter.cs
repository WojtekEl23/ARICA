using System.Collections;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARSessionResetter : MonoBehaviour
{
    public ARSession arSession;

    public void ResetARSession()
    {
        StartCoroutine(ResetRoutine());
    }

    IEnumerator ResetRoutine()
    {
        BatteryScript batteryScript = FindObjectOfType<BatteryScript>();
        if (batteryScript != null && batteryScript.tilesPrefab != null)
        {
            Destroy(batteryScript.tilesPrefab);
            Debug.Log("[ARSessionResetter] Destroyed spawned tilesPrefab.");
        }
        else
        {
            Debug.Log("[ARSessionResetter] No tilesPrefab found to destroy.");
        }

        arSession.Reset();
        yield return null;
    }
}

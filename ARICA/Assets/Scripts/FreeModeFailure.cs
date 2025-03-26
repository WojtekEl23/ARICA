using UnityEngine;
using System.Collections;

public class FreeModeFailure : MonoBehaviour
{
    public BatteryScript batteryScript; // Assign in Inspector
    public GameObject garageLights;
    public GameObject hospitalLights;
    public GameObject dataCentreLights;

    public GameObject[] allBatterySlots;
    public GameObject[] dataLines;
    public GameObject[] dottedLines;

    public void TriggerCascadingFailure()
    {
        Debug.Log("Free mode failure triggered!");

        // 1. Turn off data centre lights + data lines
        if (dataCentreLights != null) dataCentreLights.SetActive(false);
        StopDataLines();
        StopDottedLines();

        // 2. Immediately stop battery activity
        if (batteryScript != null)
        {
            batteryScript.StopBatteryTimer();
        }

        // 3. After 10 seconds, turn off everything else
        StartCoroutine(FailureSequence());
    }

    private IEnumerator FailureSequence()
    {
        yield return new WaitForSeconds(10f);

        if (garageLights != null) garageLights.SetActive(false);
        if (hospitalLights != null) hospitalLights.SetActive(false);

        // Disable all battery slots
        foreach (GameObject slotGroup in allBatterySlots)
        {
            foreach (Transform slot in slotGroup.transform)
            {
                slot.gameObject.SetActive(false);
            }
        }

        // Optional: wait a bit and reset the scene
        yield return new WaitForSeconds(10f);
        if (batteryScript != null)
        {
            batteryScript.ResetBattery();
        }
    }

    private void StopDataLines()
    {
        foreach (GameObject line in dataLines)
        {
            var r = line.GetComponent<Renderer>();
            if (r != null && r.material.HasProperty("_Speed"))
            {
                r.material.SetFloat("_Speed", 0f);
            }
        }
    }

    private void StopDottedLines()
    {
        foreach (GameObject line in dottedLines)
        {
            var r = line.GetComponent<Renderer>();
            if (r != null && r.material.HasProperty("_Speed"))
            {
                r.material.SetFloat("_Speed", 0f);
            }
        }
    }
}
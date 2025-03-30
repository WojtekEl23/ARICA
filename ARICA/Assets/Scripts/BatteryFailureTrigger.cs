using UnityEngine;
using System.Collections;

public class BatteryFailureTrigger : MonoBehaviour
{
    private BatteryScript batteryScript;

    private bool failureStarted = false;

    [Header("Failure Settings")]
    public float batteryDrainTime = 5f;
    public float shutdownTime = 10f;
    public float resetDelay = 10f;
    public float flickerInterval = 0.3f;

    void Start()
    {
        if (batteryScript == null)
        {
            batteryScript = FindObjectOfType<BatteryScript>();
        }
    }

    public void AssignBatteryScript(BatteryScript script)
    {
        batteryScript = script;
    }

    public void StartBatteryDepletion()
    {
        if (!failureStarted && batteryScript != null)
        {
            failureStarted = true;
            Debug.Log($"{gameObject.name} triggered accelerated battery depletion.");
            StartCoroutine(FastBatteryDepletionSequence());
        }
    }

    IEnumerator FastBatteryDepletionSequence()
    {
        float blockInterval = batteryDrainTime / 5f;
        int blocksRemoved = 0;

        while (blocksRemoved < 5)
        {
            batteryScript.RemoveBlock();
            blocksRemoved++;
            yield return new WaitForSeconds(blockInterval);
        }

        Debug.Log("Battery visually depleted. Waiting to start flicker...");

        float waitToFlicker = shutdownTime - batteryDrainTime;
        if (waitToFlicker > 0)
            yield return new WaitForSeconds(waitToFlicker);

        Debug.Log("Starting building light flicker...");
        Coroutine flickerRoutine = StartCoroutine(FlickerLights());

        yield return new WaitForSeconds(resetDelay);

        StopCoroutine(flickerRoutine);
        batteryScript.ResetBattery();
        failureStarted = false;

        Debug.Log("System reset after flickering battery failure.");
    }

    IEnumerator FlickerLights()
    {
        float elapsed = 0f;

        while (elapsed < resetDelay)
        {
            ToggleLight(batteryScript.garageLights);
            ToggleLight(batteryScript.hospitalLights);
            ToggleLight(batteryScript.dataCentreLights);

            yield return new WaitForSeconds(flickerInterval);
            elapsed += flickerInterval;
        }
    }

    void ToggleLight(GameObject lightObj)
    {
        if (lightObj != null)
        {
            lightObj.SetActive(!lightObj.activeSelf);
        }
    }
}

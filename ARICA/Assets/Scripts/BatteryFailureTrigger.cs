using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class BatteryFailureTrigger : MonoBehaviour
{
    public Button batteryFailButton;
    private BatteryScript batteryScript;

    private bool failureStarted = false;
    public float batteryDrainTime = 5f;
    public float shutdownTime = 10f;
    public float resetDelay = 10f;
    public float flickerInterval = 0.3f;

    void Start()
    {
        if (batteryFailButton != null)
        {
            batteryFailButton.onClick.AddListener(StartBatteryDepletion);
        }
    }

    public void AssignBatteryScript(BatteryScript script)
    {
        batteryScript = script;
    }

    void StartBatteryDepletion()
    {
        if (!failureStarted && batteryScript != null)
        {
            Debug.Log("Accelerated battery depletion triggered.");
            StartCoroutine(FastBatteryDepletionSequence());
        }
    }

    IEnumerator FastBatteryDepletionSequence()
    {
        failureStarted = true;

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

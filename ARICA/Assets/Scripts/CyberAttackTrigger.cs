using UnityEngine;
using System.Collections;

public class CyberAttackTrigger : MonoBehaviour
{
    private BatteryScript batteryScript;

    private bool attackInProgress = false;

    [Header("Attack Settings")]
    public float attackDelay = 10f;
    public float resetDelay = 10f;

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

    public void TriggerAttack()
    {
        if (!attackInProgress && batteryScript != null)
        {
            attackInProgress = true;

            // Immediate effects
            batteryScript.TurnOffLights(batteryScript.dataCentreLights, "Data Centre");
            batteryScript.StopDataLineMovement();

            StartCoroutine(ExecuteAttackAfterDelay());
        }
    }

    IEnumerator ExecuteAttackAfterDelay()
    {
        Debug.Log($"Cyberattack countdown started: {attackDelay} seconds...");
        yield return new WaitForSeconds(attackDelay);

        // Delayed effects
        batteryScript.StopDottedLineMovement();
        batteryScript.StopBackupDottedLineMovement();
        batteryScript.ShowLastDottedLines();
        batteryScript.TurnOffLightsExternally();

        Debug.Log("Cyberattack executed. Waiting before reset...");
        yield return new WaitForSeconds(resetDelay);

        batteryScript.ResetBattery();
        attackInProgress = false;

        Debug.Log("System reset after cyberattack.");
    }
}

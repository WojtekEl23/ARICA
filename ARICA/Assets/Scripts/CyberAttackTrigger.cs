using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class CyberAttackTrigger : MonoBehaviour
{
    public Button warningButton;
    private BatteryScript batteryScript;

    private bool attackInProgress = false;
    public float attackDelay = 10f;
    public float resetDelay = 10f;

    void Start()
    {
        if (warningButton != null)
        {
            warningButton.onClick.AddListener(TriggerAttack);
        }
    }

    public void AssignBatteryScript(BatteryScript script)
    {
        batteryScript = script;
    }

    void TriggerAttack()
    {
        if (!attackInProgress && batteryScript != null)
        {
            // Immediate effects
            batteryScript.TurnOffLights(batteryScript.dataCentreLights, "Data Centre");
            batteryScript.StopDataLineMovement(); // <--- Stop data lines right away

            StartCoroutine(ExecuteAttackAfterDelay());
        }
    }

    IEnumerator ExecuteAttackAfterDelay()
    {
        attackInProgress = true;
        Debug.Log($"Cyberattack countdown started: {attackDelay} seconds...");
        yield return new WaitForSeconds(attackDelay);

        // Delayed shutdown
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

using UnityEngine;

using System.Collections;    
using UnityEngine.UI;
public class CyberAttackTrigger : MonoBehaviour
{
    public Button warningButton;
    private BatteryScript batteryScript; 

    private bool attackInProgress = false;
    public float attackDelay = 10f;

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
            StartCoroutine(ExecuteAttackAfterDelay());
        }
    }

    IEnumerator ExecuteAttackAfterDelay()
    {
        attackInProgress = true;
        Debug.Log($"Cyberattack countdown started: {attackDelay} seconds...");
        yield return new WaitForSeconds(attackDelay);

        batteryScript.StopDottedLineMovement();
        batteryScript.StopDataLineMovement();
        batteryScript.StopBackupDottedLineMovement();
        batteryScript.ShowLastDottedLines();
        batteryScript.TurnOffLightsExternally();

        Debug.Log("Cyberattack executed.");
    }
}

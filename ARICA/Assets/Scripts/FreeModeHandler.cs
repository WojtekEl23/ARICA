using UnityEngine;

public class FreeModeHandler : MonoBehaviour
{
    public GameObject batteryUI; 

    public void OnFreeModeButtonPressed()
    {
        if (batteryUI != null)
        {
            
            batteryUI.SetActive(!batteryUI.activeSelf);
        }
    }
}



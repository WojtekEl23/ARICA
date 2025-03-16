using UnityEngine;

public class PowerLineToggle : MonoBehaviour
{
    public GameObject linesParent;
    private bool linesVisible = true;

    public void TogglePowerLines()
    {
        linesVisible = !linesVisible;

        foreach (Transform line in linesParent.transform)
        {
            line.gameObject.SetActive(linesVisible);
        }

        Debug.Log("Power lines toggled. Visible: " + linesVisible);
    }
}

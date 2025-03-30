using UnityEngine;

public class DataLineToggle : MonoBehaviour
{
    public GameObject dataLinesParent;

    public void SetDataLinesParent(GameObject parent)
    {
        dataLinesParent = parent;
    }

    public void ToggleDataLines()
{
    if (dataLinesParent == null)
    {
        Debug.LogWarning("Data Lines Parent not assigned!");
        return;
    }

    bool currentState = dataLinesParent.transform.GetChild(0).gameObject.activeSelf;
    bool newState = !currentState;

    foreach (Transform line in dataLinesParent.transform)
    {
        line.gameObject.SetActive(newState);
    }

    Debug.Log($"Data Lines set to active: {newState}");
}

}

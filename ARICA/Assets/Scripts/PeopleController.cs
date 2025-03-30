using UnityEngine;
using UnityEngine.UI;

public class PeopleController : MonoBehaviour
{
    public Toggle peopleToggle;
    private GameObject peopleGroup;

    void Start()
    {
        if (peopleToggle != null)
        {
            peopleToggle.onValueChanged.AddListener(TogglePeopleVisibility);
        }
    }

    public void SetTilesPrefab(GameObject tilesPrefab)
    {
        Transform people = tilesPrefab.transform.Find("People");
        if (people != null)
        {
            peopleGroup = people.gameObject;
        }
        else
        {
            Debug.LogWarning("People group not found in spawned prefab.");
        }
    }


    void TogglePeopleVisibility(bool isVisible)
    {
        if (peopleGroup != null)
        {
            peopleGroup.SetActive(isVisible);
        }
    }

    public void TogglePeopleFromButton()
{
    if (peopleGroup == null) return;

    bool isActive = peopleGroup.activeSelf;
    peopleGroup.SetActive(!isActive);
}


}

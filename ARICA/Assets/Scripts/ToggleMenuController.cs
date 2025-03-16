using UnityEngine;

public class ToggleMenuController : MonoBehaviour
{
    public GameObject toggleMenu; // Assign the menu panel here

    private bool isMenuOpen = false;

    public void ToggleMenu()
    {
        isMenuOpen = !isMenuOpen;
        toggleMenu.SetActive(isMenuOpen);
    }

    public void CloseMenu()
    {
        isMenuOpen = false;
        toggleMenu.SetActive(false);
    }
}

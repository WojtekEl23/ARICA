using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

public class TapToInteract : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public GameObject infoPanel;
    public Text infoText;
    public Image infoImage;

    private void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                Ray ray = Camera.main.ScreenPointToRay(touch.position);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit))
                {
                    HandleTap(hit); // Pass the RaycastHit
                }
            }
        }
    }

    private void HandleTap(RaycastHit hit)
    {
        int submeshIndex = hit.triangleIndex / 3; // Calculate submesh index

        ShowInfoPanel(submeshIndex);
    }

    private void ShowInfoPanel(int submeshIndex)
    {
        // Load data based on the submesh index
        string info = GetDataForSubmesh(submeshIndex);
        Sprite image = GetImageForSubmesh(submeshIndex);

        infoText.text = info;
        infoImage.sprite = image;
        infoPanel.SetActive(true);
    }

    private string GetDataForSubmesh(int submeshIndex)
    {
        // Replace with your data loading logic based on submesh index
        if (submeshIndex == 0) // Example: Building submesh
        {
            return "This is a building.";
        }
        else if (submeshIndex == 1) // Example: Wind turbine submesh
        {
            return "This is a wind turbine.";
        }
        else
        {
            return "No information available.";
        }
    }

    private Sprite GetImageForSubmesh(int submeshIndex)
    {
        // Replace with your image loading logic based on submesh index
        return null; // Return the sprite for the corresponding submesh
    }
}
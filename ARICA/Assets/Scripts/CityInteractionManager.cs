using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Collections;

public class CityInteractionManager : MonoBehaviour
{
    [Header("Camera & Interaction")]
    public Camera arCamera;
    public XRGrabInteractable cityGrabInteractable;

    [Header("UI")]
    public GameObject infoPanel;
    public TMP_Text titleText;
    public TMP_Text descriptionText;

    [Header("Zoom Settings")]
    public float defaultFOV = 60f;
    public float zoomedFOV = 25f;
    public float zoomDuration = 0.8f;

    private Coroutine zoomCoroutine;
    private Quaternion defaultCameraRotation;
    private bool isZoomedIn = false;
    private bool buildingsAreReady = false;

    void Start()
    {
        if (arCamera == null)
        {
            arCamera = Camera.main;
            Debug.Log(" AR Camera auto-assigned: " + arCamera.name);
        }

        arCamera.fieldOfView = defaultFOV;
        defaultCameraRotation = arCamera.transform.rotation;
        infoPanel.SetActive(false);
    }

    public void OnCityPrefabReady(GameObject cityPrefab)
    {
        buildingsAreReady = true;
        Debug.Log(" City prefab ready — buildings interactable");
    }

    void Update()
    {
        if (!buildingsAreReady || isZoomedIn) return;

#if UNITY_EDITOR
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleRay(Mouse.current.position.ReadValue());
        }
#else
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            HandleRay(Touchscreen.current.primaryTouch.position.ReadValue());
        }
#endif
    }

    void HandleRay(Vector2 screenPos)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPos);

        if (Physics.Raycast(ray, out RaycastHit hit, 50f))
        {
            if (hit.collider.CompareTag("Building"))
            {
                BuildingInfo info = hit.collider.GetComponent<BuildingInfo>();
                if (info != null)
                {
                    ZoomToBuilding();
                    ShowInfo(info);
                    cityGrabInteractable.enabled = false;
                    isZoomedIn = true;
                }
            }
        }
    }

    void ZoomToBuilding()
    {
        if (zoomCoroutine != null) StopCoroutine(zoomCoroutine);
        zoomCoroutine = StartCoroutine(SmoothFOVZoom(arCamera.fieldOfView, zoomedFOV));
    }

    IEnumerator SmoothFOVZoom(float fromFOV, float toFOV)
    {
        float elapsed = 0f;

        while (elapsed < zoomDuration)
        {
            arCamera.fieldOfView = Mathf.Lerp(fromFOV, toFOV, elapsed / zoomDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        arCamera.fieldOfView = toFOV;
    }

    void ShowInfo(BuildingInfo info)
    {
        infoPanel.SetActive(true);
        titleText.text = info.buildingName;
        descriptionText.text = info.buildingDescription;
    }

    public void ResetView()
    {
        
        if (zoomCoroutine != null) StopCoroutine(zoomCoroutine);
        zoomCoroutine = null;

        arCamera.fieldOfView = defaultFOV;
        arCamera.transform.rotation = defaultCameraRotation;

        infoPanel.SetActive(false);
        isZoomedIn = false;
        cityGrabInteractable.enabled = true;
    }
}

using UnityEngine;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;
using System.Collections;
using System.Linq;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public enum CityInteractionMode
{
    Default,
    Info,
    Free
}

public class CityInteractionManager : MonoBehaviour
{
    [Header("Camera & Interaction")]
    public Camera arCamera;
    public XRGrabInteractable cityGrabInteractable;

    [Header("UI")]
    public GameObject infoPanel;
    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public GameObject batteryUI;

    [Header("Interaction Mode Popup")]
    public TMP_Text modePopupTitleText;
    public TMP_Text modePopupDescriptionText;
    public CanvasGroup modePopupCanvasGroup;

    [Header("Selection Box UI")]
    public GameObject selectionBoxDefault;
    public GameObject selectionBoxInfo;
    public GameObject selectionBoxFree;

    [Header("Zoom Settings")]
    public float defaultFOV = 60f;
    public float zoomedFOV = 25f;
    public float zoomDuration = 0.8f;

    [Header("Interaction Mode")]
    public CityInteractionMode currentMode = CityInteractionMode.Default;

    private Coroutine zoomCoroutine;
    private Quaternion defaultCameraRotation;
    private bool isZoomedIn = false;
    private bool buildingsAreReady = false;

    private Collider[] buildingColliders;

    void Start()
    {
        if (arCamera == null)
        {
            arCamera = Camera.main;
            Debug.Log("AR Camera auto-assigned: " + arCamera.name);
        }

        arCamera.fieldOfView = defaultFOV;
        defaultCameraRotation = arCamera.transform.rotation;
        infoPanel.SetActive(false);

        buildingColliders = GameObject.FindGameObjectsWithTag("Building")
            .Select(b => b.GetComponent<Collider>())
            .Where(c => c != null)
            .ToArray();

        SetInteractionMode((int)CityInteractionMode.Default);
    }

    public void OnCityPrefabReady(GameObject cityPrefab)
    {
        buildingsAreReady = true;
        Debug.Log("City prefab ready — buildings interactable");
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
            GameObject hitObject = hit.collider.gameObject;

            if (currentMode == CityInteractionMode.Free)
            {
                if (hitObject.GetComponent<FactoryMarker>() != null)
                {
                    var batteryTrigger = hitObject.GetComponent<BatteryFailureTrigger>();
                    if (batteryTrigger != null)
                    {
                        batteryTrigger.StartBatteryDepletion();
                    }
                    return;
                }

                if (hitObject.GetComponent<DataMarker>() != null)
                {
                    var cyberTrigger = hitObject.GetComponent<CyberAttackTrigger>();
                    if (cyberTrigger != null)
                    {
                        cyberTrigger.TriggerAttack();
                    }
                    return;
                }
            }
            else if (currentMode == CityInteractionMode.Info)
            {
                if (hitObject.CompareTag("Building"))
                {
                    BuildingInfo info = hitObject.GetComponent<BuildingInfo>();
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
        if (batteryUI != null && currentMode == CityInteractionMode.Default && buildingsAreReady)
        {
            batteryUI.SetActive(true);
        }
    }

    void ShowModeInfoPopup(CityInteractionMode mode)
    {
        if (modePopupTitleText == null || modePopupDescriptionText == null || modePopupCanvasGroup == null)
            return;

        switch (mode)
        {
            case CityInteractionMode.Default:
                modePopupTitleText.text = "Default Mode";
                modePopupDescriptionText.text = "Explore the city normally.";
                break;
            case CityInteractionMode.Info:
                modePopupTitleText.text = "Info Mode";
                modePopupDescriptionText.text = "Tap on buildings to view detailed information about them.";
                break;
            case CityInteractionMode.Free:
                modePopupTitleText.text = "Free Mode";
                modePopupDescriptionText.text = "Trigger interactive events like battery failures or cyber attacks by tapping the data centre or batteries.";
                break;
        }

        StopAllCoroutines();
        StartCoroutine(FadeModePopup());
    }

    IEnumerator FadeModePopup()
    {
        modePopupCanvasGroup.alpha = 1f;
        modePopupCanvasGroup.gameObject.SetActive(true);
        yield return new WaitForSeconds(5f);

        float duration = 1f;
        float startAlpha = 1f;

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float blend = 1 - (t / duration);
            modePopupCanvasGroup.alpha = blend * startAlpha;
            yield return null;
        }

        modePopupCanvasGroup.alpha = 0f;
        modePopupCanvasGroup.gameObject.SetActive(false);
    }


    public void SetInteractionMode(int modeIndex)
    {
        currentMode = (CityInteractionMode)modeIndex;
        Debug.Log("Mode set to: " + currentMode);
        ShowModeInfoPopup(currentMode);


        if (batteryUI != null)
            batteryUI.SetActive(buildingsAreReady && currentMode == CityInteractionMode.Default);

        
        if (selectionBoxDefault != null) selectionBoxDefault.SetActive(false);
        if (selectionBoxInfo != null) selectionBoxInfo.SetActive(false);
        if (selectionBoxFree != null) selectionBoxFree.SetActive(false);

        
        switch (currentMode)
        {
            case CityInteractionMode.Default:
                if (selectionBoxDefault != null) selectionBoxDefault.SetActive(true);
                break;
            case CityInteractionMode.Info:
                if (selectionBoxInfo != null) selectionBoxInfo.SetActive(true);
                break;
            case CityInteractionMode.Free:
                if (selectionBoxFree != null) selectionBoxFree.SetActive(true);
                break;
        }

        bool enableColliders = currentMode == CityInteractionMode.Info || currentMode == CityInteractionMode.Free;

        if (buildingColliders != null)
        {
            foreach (var col in buildingColliders)
                col.enabled = enableColliders;
        }
    }
}

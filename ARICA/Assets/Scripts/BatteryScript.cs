using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class BatteryScript : MonoBehaviour
{
    public ObjectSpawner objectSpawner;
    public GameObject tilesPrefab;
    public Button startStopButton;
    public Button resetButton;
    public GameObject linesParent;
    public PowerLineToggle powerLineToggle;
    public GameObject dataLinesParent;
    public DataLineToggle dataLineToggle;
    public float colorInterval = 5f;
    private bool sliderBeingDragged = false;
    public Slider batterySlider;
    public GameObject batteryUI;
    private bool modelWasPresent = false;
    public TMP_Text timerLabel;
    public float timer = 0f;
    private bool timerRunning = false;
    private int currentBlockIndex = 0;
    private readonly string[] colorNames = { "Green", "Lime", "LightGreen", "LightRed", "Red" };

    public Image iconImage;
    public Sprite playCircle;
    public Sprite stopCircle;

    public GameObject garageLights;
    public GameObject hospitalLights;
    public GameObject dataCentreLights;

    public void OnEnable()
    {

        if (objectSpawner != null)
        {
            objectSpawner.objectSpawned += OnTilesPrefabSpawned;
           // startStopButton.onClick.AddListener(ToggleTimer);
           // resetButton.onClick.AddListener(ResetBattery);
        }
        else
        {
            Debug.Log("ObjectSpawner is not assigned in the Inspector!");
        }

    }

    public void OnDisable()
    {
        if (objectSpawner != null)
        {
            objectSpawner.objectSpawned -= OnTilesPrefabSpawned;
        }

        startStopButton.onClick.RemoveListener(ToggleTimer);
        resetButton.onClick.RemoveListener(ResetBattery);
    }

    public void OnTilesPrefabSpawned(GameObject spawnedObject)
    {
        tilesPrefab = spawnedObject;
        modelWasPresent = true;

        FindObjectOfType<PeopleController>()?.SetTilesPrefab(spawnedObject);

        if (spawnedObject.name == "tiles configured(Clone)")
        {
            CityInteractionManager interactionManager = FindObjectOfType<CityInteractionManager>();
            if (interactionManager != null)
            {
                interactionManager.OnCityPrefabReady(spawnedObject);
                Debug.Log("CityInteractionManager notified.");
            }
            else
            {
                Debug.LogWarning("CityInteractionManager not found in scene!");
            }

            tilesPrefab = spawnedObject;
            Debug.Log("tilesPrefab assigned: " + tilesPrefab.name);

            garageLights = tilesPrefab.transform.Find("GarageLights")?.gameObject;
            hospitalLights = tilesPrefab.transform.Find("HospitalLights")?.gameObject;
            dataCentreLights = tilesPrefab.transform.Find("DataCentreLights")?.gameObject;

            Debug.Log($"Lights found -> Garage: {garageLights != null}, Hospital: {hospitalLights != null}, Data Centre: {dataCentreLights != null}");

            Transform powerLines = tilesPrefab.transform.Find("PowerLines");
            if (powerLines != null && powerLineToggle != null)
            {
                powerLineToggle.linesParent = powerLines.gameObject;
                Debug.Log("PowerLines found and assigned.");
            }
            else
            {
                Debug.LogWarning("PowerLines object not found or PowerLineToggle is missing!");
            }

            Transform dataLines = tilesPrefab.transform.Find("DataLines");
            if (dataLines != null && dataLineToggle != null)
            {
                dataLineToggle.SetDataLinesParent(dataLines.gameObject);
                dataLinesParent = dataLines.gameObject;
                Debug.Log("DataLines found and assigned.");
            }
            else
            {
                Debug.LogWarning("DataLines object not found or DataLineToggle is missing!");
            }
        }

        if (batteryUI != null)
        {
            batteryUI.SetActive(true);
        }
        StartCoroutine(DelayedBatteryCheck());

        CyberAttackTrigger attackTrigger = FindObjectOfType<CyberAttackTrigger>();
        if (attackTrigger != null)
        {
            attackTrigger.AssignBatteryScript(this);
            Debug.Log("BatteryScript assigned to CyberAttackTrigger.");
        }

        BatteryFailureTrigger failureTrigger = FindObjectOfType<BatteryFailureTrigger>();
        if (failureTrigger != null)
        {
            failureTrigger.AssignBatteryScript(this);
            Debug.Log("BatteryScript assigned to BatteryFailureTrigger.");
        }
    }

    public void ShowLastDottedLines()
    {
        if (powerLineToggle != null && powerLineToggle.linesParent != null)
        {
            foreach (Transform line in powerLineToggle.linesParent.transform)
            {

                if (line.name == "DottedLine24" || line.name == "DottedLine25")
                {
                    Renderer lineRenderer = line.GetComponent<Renderer>();
                    if (lineRenderer != null)
                    {
                        line.gameObject.SetActive(true);
                        Debug.Log($"{line.name} is now visible.");
                    }
                }
            }
        }
    }

    public void HideLastDottedLines()
    {
        if (powerLineToggle != null && powerLineToggle.linesParent != null)
        {
            foreach (Transform line in powerLineToggle.linesParent.transform)
            {
                if (line.name == "DottedLine24" || line.name == "DottedLine25")
                {
                    Renderer lineRenderer = line.GetComponent<Renderer>();
                    if (lineRenderer != null)
                    {
                        line.gameObject.SetActive(false);
                        Debug.Log($"{line.name} is now visible.");
                    }
                }
            }
        }
    }

    public void Start()
    {
        // UpdateStartStopButton();

        if (batterySlider != null)
        {
            batterySlider.minValue = 0f;
            batterySlider.maxValue = 50f;
            batterySlider.value = 0f;

            batterySlider.onValueChanged.AddListener(OnSliderValueChanged);
        }

        if (tilesPrefab != null)
        {
            modelWasPresent = true;
            if (batteryUI != null) batteryUI.SetActive(true);
            if (AllBatteryBlocksHidden())
            {
                StartCoroutine(FillBatteryOverTime());
            }
            else
            {
                ResetBattery();
            }
        }
        else
        {
            modelWasPresent = false;
            if (batteryUI != null) batteryUI.SetActive(false);
        }
    }

    public void Update()
    {
        if (timerLabel != null)
        {
            string current = FormatTime(timer);
            timerLabel.text = $"{current}";
        }

        if (tilesPrefab == null && modelWasPresent)
        {
            modelWasPresent = false;
            if (batteryUI != null) batteryUI.SetActive(false);
            Debug.Log("Model destroyed — hiding UI.");
        }

        if (tilesPrefab != null && !modelWasPresent)
        {
            modelWasPresent = true;
            if (batteryUI != null) batteryUI.SetActive(true);
            Debug.Log("Model present — showing UI.");
        }

        if (timerRunning && timer < 50f)
        {
            float depletionRate = WeatherManager.CurrentWeather == WeatherType.Snow ? 2f : 1f;
            timer += Time.deltaTime * depletionRate;

            if (!sliderBeingDragged)
            {
                batterySlider.value = timer;
            }

            if (timer < 5f)
            {
                int fillIndex = Mathf.FloorToInt(timer);

                for (int i = 0; i <= fillIndex && i < colorNames.Length; i++)
                {
                    string group = colorNames[colorNames.Length - 1 - i] + "_Slots";
                    Transform slotGroup = tilesPrefab.transform.Find(group);
                    if (slotGroup != null)
                    {
                        foreach (Transform slot in slotGroup)
                            slot.gameObject.SetActive(true);
                    }
                }
            }

            if (timer >= 5f)
            {
                if (currentBlockIndex < colorNames.Length && timer >= 5f + (currentBlockIndex + 1) * colorInterval)
                {
                    RemoveBlock();
                }
            }

            if (timer >= 30f) TurnOffLights(garageLights, "Garage");
            if (timer >= 50f) TurnOffLights(hospitalLights, "Hospital");
            if (timer >= 32f) TurnOffLights(dataCentreLights, "Data Centre");
            if (timer >= 3f) StopPrimaryDottedLines();
            if (timer >= 33f) StopDottedLineMovement();
            if (timer >= 29f) StopDataLineMovement();
            if (timer >= 30f) ShowLastDottedLines();
            if (timer >= 50f) StopBackupDottedLineMovement();
        }
    }

    public void StopDataLineMovement()
    {
        if (dataLinesParent != null)
        {
            foreach (Transform line in dataLinesParent.transform)
            {
                Renderer lineRenderer = line.GetComponent<Renderer>();
                if (lineRenderer != null && lineRenderer.material.HasProperty("_Speed"))
                {
                    lineRenderer.material.SetFloat("_Speed", 0f);
                    Debug.Log($"Stopped movement for: {line.name}");
                }
            }
        }
    }
    public void StartDataLineMovement()
    {
        if (dataLinesParent != null)
        {
            foreach (Transform line in dataLinesParent.transform)
            {
                Renderer lineRenderer = line.GetComponent<Renderer>();
                if (lineRenderer != null && lineRenderer.material.HasProperty("_Speed"))
                {
                    lineRenderer.material.SetFloat("_Speed", 1f);
                    Debug.Log($"Started movement for: {line.name}");
                }
            }
        }
    }


    public void StopDottedLineMovement()
    {
        if (powerLineToggle != null && powerLineToggle.linesParent != null)
        {
            foreach (Transform line in powerLineToggle.linesParent.transform)
            {
                if (line.name == "DottedLine24" || line.name == "DottedLine25")
                {
                    Debug.Log($"Skipping {line.name}, it will keep moving.");
                    continue;
                }

                Renderer lineRenderer = line.GetComponent<Renderer>();
                if (lineRenderer != null && lineRenderer.material.HasProperty("_Speed"))
                {
                    lineRenderer.material.SetFloat("_Speed", 0f);
                    Debug.Log($"Stopped movement for: {line.name}");
                }
            }
        }
    }

    public void StopBackupDottedLineMovement()
    {
        if (powerLineToggle != null && powerLineToggle.linesParent != null)
        {
            foreach (Transform line in powerLineToggle.linesParent.transform)
            {
                if (line.name == "DottedLine24" || line.name == "DottedLine25")
                {
                    Renderer lineRenderer = line.GetComponent<Renderer>();
                    if (lineRenderer != null && lineRenderer.material.HasProperty("_Speed"))
                    {
                        lineRenderer.material.SetFloat("_Speed", 0f);
                        Debug.Log($"Stopped movement for: {line.name}");
                    }

                }
            }
        }
    }

    public void StartDottedLineMovement()
    {
        if (powerLineToggle != null && powerLineToggle.linesParent != null)
        {
            foreach (Transform line in powerLineToggle.linesParent.transform)
            {
                Renderer lineRenderer = line.GetComponent<Renderer>();
                if (lineRenderer != null && lineRenderer.material.HasProperty("_Speed"))
                {
                    lineRenderer.material.SetFloat("_Speed", 1f);
                    Debug.Log($"Started movement for: {line.name}");
                }
            }
        }
    }

    public void TurnOffLights(GameObject buildingLights, string buildingName)
    {
        if (buildingLights != null && buildingLights.activeSelf)
        {
            buildingLights.SetActive(false);
            Debug.Log($"{buildingName} Lights turned OFF at {timer:F2} seconds.");
        }
    }

    public void UpdateSceneFromTime()
    {

        currentBlockIndex = Mathf.FloorToInt(timer / colorInterval);

        for (int i = 0; i < colorNames.Length; i++)
        {
            bool shouldBeActive = i >= currentBlockIndex;
            string slotGroupName = colorNames[i] + "_Slots";

            Transform slotGroup = tilesPrefab?.transform.Find(slotGroupName);
            if (slotGroup != null)
            {
                foreach (Transform slot in slotGroup)
                {
                    slot.gameObject.SetActive(shouldBeActive);
                }
            }
        }


        if (garageLights != null) garageLights.SetActive(timer < 25f);
        if (hospitalLights != null) hospitalLights.SetActive(timer < 45f);
        if (dataCentreLights != null) dataCentreLights.SetActive(timer < 27f);


        if (dataLinesParent != null)
        {
            bool move = timer < 24f;
            foreach (Transform line in dataLinesParent.transform)
            {
                Renderer r = line.GetComponent<Renderer>();
                if (r != null && r.material.HasProperty("_Speed"))
                    r.material.SetFloat("_Speed", move ? 1f : 0f);
            }
        }


        if (powerLineToggle?.linesParent != null)
        {
            foreach (Transform line in powerLineToggle.linesParent.transform)
            {
                Renderer r = line.GetComponent<Renderer>();
                if (r != null && r.material.HasProperty("_Speed"))
                {
                    if (line.name == "DottedLine24" || line.name == "DottedLine25")
                        r.material.SetFloat("_Speed", timer >= 45f ? 0f : 1f);
                    else
                        r.material.SetFloat("_Speed", timer < 28f ? 1f : 0f);
                }

                if (line.name == "DottedLine24" || line.name == "DottedLine25")
                    line.gameObject.SetActive(timer >= 25f);
            }
        }
    }


    public void RemoveBlock()
    {
        if (tilesPrefab == null)
        {
            Debug.LogError("tilesPrefab is not assigned!");
            return;
        }

        Debug.Log("Processing block index: " + currentBlockIndex + " (" + colorNames[currentBlockIndex] + ")");

        for (int i = 1; i <= 9; i++)
        {
            string slotParent = colorNames[currentBlockIndex] + "_Slots";
            string slotName = "Battery" + i + "_" + colorNames[currentBlockIndex] + "Slot";

            Transform slotGroup = tilesPrefab.transform.Find(slotParent);
            if (slotGroup == null)
            {
                Debug.LogWarning("Slot group NOT found: " + slotParent);
                continue;
            }

            Transform blockParent = slotGroup.Find(slotName);
            if (blockParent != null)
            {
                blockParent.gameObject.SetActive(false);
                Debug.Log("Deactivated: " + slotName);
            }
            else
            {
                Debug.LogWarning("Slot not found: " + slotName);
            }
        }

        currentBlockIndex++;

    }

    public void ToggleTimer()
    {
        if (!timerRunning)
        {
            StartBatteryTimer();
        }
        else
        {
            StopBatteryTimer();
        }
        UpdateStartStopButton();
    }

    public void StartBatteryTimer()
    {
        if (!timerRunning)
        {
            timerRunning = true;
            Debug.Log("Battery depletion started.");
            UpdateStartStopButton();
        }

        if (tilesPrefab != null)
        {
            Transform failCross = tilesPrefab.transform.Find("FailCross");
            if (failCross != null)
            {
                failCross.gameObject.SetActive(true);
                Debug.Log("FailCross activated.");
            }
            else
            {
                Debug.LogWarning("FailCross not found in tilesPrefab!");
            }
        }
    }

    public void StopBatteryTimer()
    {
        timerRunning = false;
        Debug.Log("Battery depletion stopped.");
        batterySlider.minValue = 0f;
        batterySlider.maxValue = 45f;
        UpdateStartStopButton();

    }
    public void OnSliderValueChanged(float value)
    {
        if (sliderBeingDragged)
        {
            timer = value;
            UpdateSceneFromTime();
        }
    }
    public void OnSliderDragStart()
    {
        sliderBeingDragged = true;
    }
    public void OnSliderDragEnd()
    {
        sliderBeingDragged = false;
    }

    public void ResetBattery()
    {
        StopBatteryTimer();

        if (tilesPrefab != null)
        {
            Transform failCross = tilesPrefab.transform.Find("FailCross");
            if (failCross != null)
            {
                failCross.gameObject.SetActive(false);
                Debug.Log("FailCross deactivated on reset.");
            }
        }

        Debug.Log("Resetting all battery slots...");

        foreach (string color in colorNames)
        {
            Transform slotGroup = tilesPrefab.transform.Find(color + "_Slots");
            if (slotGroup != null)
            {
                foreach (Transform slot in slotGroup)
                {
                    slot.gameObject.SetActive(true);
                }
            }
        }

        Debug.Log("All battery slots reset.");
        currentBlockIndex = 0;
        timer = 0f;

        if (garageLights != null) garageLights.SetActive(true);
        if (hospitalLights != null) hospitalLights.SetActive(true);
        if (dataCentreLights != null) dataCentreLights.SetActive(true);
        if (!timerRunning) StartDottedLineMovement();
        if (!timerRunning) StartDataLineMovement();
        if (!timerRunning) HideLastDottedLines();

        Debug.Log("All lights reset.");
        batterySlider.value = 0f;
        UpdateStartStopButton();
    }
    public void UpdateStartStopButton()
    {
        if (iconImage != null && playCircle != null && stopCircle != null)
        {
            iconImage.sprite = timerRunning ? stopCircle : playCircle;
        }
        else
        {
            Debug.LogWarning("Icon image or sprites not assigned!");
        }
    }

    public string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        return $"{minutes:00}:{seconds:00}";
    }
    public void TurnOffLightsExternally()
    {
        TurnOffLights(garageLights, "Garage");
        TurnOffLights(dataCentreLights, "Data Centre");
        TurnOffLights(hospitalLights, "Hospital");
    }
    public void HideAllBatteryBlocks()
    {
        if (tilesPrefab == null)
        {
            Debug.LogWarning("tilesPrefab is null — can't hide battery blocks.");
            return;
        }

        foreach (string color in colorNames)
        {
            Transform slotGroup = tilesPrefab.transform.Find(color + "_Slots");
            if (slotGroup != null)
            {
                foreach (Transform slot in slotGroup)
                {
                    slot.gameObject.SetActive(false);
                }
            }
        }

        Debug.Log("Battery blocks hidden — visual empty only.");
    }
    private bool AllBatteryBlocksHidden()
    {
        foreach (string color in colorNames)
        {
            Transform slotGroup = tilesPrefab.transform.Find(color + "_Slots");
            if (slotGroup != null)
            {
                foreach (Transform slot in slotGroup)
                {
                    if (slot.gameObject.activeSelf)
                        return false;
                }
            }
        }
        return true;
    }
    private IEnumerator FillBatteryOverTime()
    {
        Debug.Log("Starting battery fill over time...");

        for (int i = colorNames.Length - 1; i >= 0; i--)
        {
            string groupName = colorNames[i] + "_Slots";
            Transform group = tilesPrefab.transform.Find(groupName);

            if (group != null)
            {
                foreach (Transform slot in group)
                {
                    slot.gameObject.SetActive(true);
                }
            }

            Debug.Log("Enabled: " + groupName);
            yield return new WaitForSeconds(1f);
        }

        Debug.Log("Battery fully filled over time.");
    }
    private IEnumerator DelayedBatteryCheck()
    {
        yield return null;

        if (AllBatteryBlocksHidden())
        {
            Debug.Log("Battery is empty — starting visual fill.");
            StartCoroutine(FillBatteryOverTime());
        }
        else
        {
            Debug.Log("Battery not empty — skipping fill.");
        }
    }

        public void StopPrimaryDottedLines()
    {
        if (powerLineToggle != null && powerLineToggle.linesParent != null)
        {
            foreach (Transform line in powerLineToggle.linesParent.transform)
            {
                if (line.name == "DottedLine" || line.name == "DottedLine2")
                {
                    Renderer lineRenderer = line.GetComponent<Renderer>();
                    if (lineRenderer != null && lineRenderer.material.HasProperty("_Speed"))
                    {
                        lineRenderer.material.SetFloat("_Speed", 0f);
                        Debug.Log($"Stopped primary movement for: {line.name}");
                    }
                }
            }
        }
    }
}

using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class BatteryScript : MonoBehaviour
{
    public ObjectSpawner objectSpawner; // Assign in the Inspector
    public GameObject tilesPrefab;
    public Button startStopButton; // The button that toggles Start/Stop
    public Button resetButton; // The button that resets everything
    public float colorInterval = 10f;

    private float timer = 0f;
    private bool timerRunning = false;
    private int currentBlockIndex = 0;
    private readonly string[] colorNames = { "Green", "Lime", "LightGreen", "LightRed", "Red" };

    void OnEnable()
    {
        if (objectSpawner != null)
        {
            objectSpawner.objectSpawned += OnTilesPrefabSpawned;
        }
        else
        {
            Debug.LogError("ObjectSpawner is not assigned in the Inspector!");
        }

        // Assign button listeners
        startStopButton.onClick.AddListener(ToggleTimer);
        resetButton.onClick.AddListener(ResetBattery);
    }

    void OnDisable()
    {
        if (objectSpawner != null)
        {
            objectSpawner.objectSpawned -= OnTilesPrefabSpawned;
        }

        startStopButton.onClick.RemoveListener(ToggleTimer);
        resetButton.onClick.RemoveListener(ResetBattery);
    }

    private void OnTilesPrefabSpawned(GameObject spawnedObject)
    {
        if (spawnedObject.name == "tiles configured(Clone)")
        {
            tilesPrefab = spawnedObject;
            Debug.Log("tilesPrefab assigned: " + tilesPrefab.name);
        }
    }

    void Start()
    {
        timer = 0f;
        UpdateStartStopButton();
    }

    void Update()
    {
        if (timerRunning)
        {
            timer += Time.deltaTime;

            if (currentBlockIndex < colorNames.Length && timer >= (currentBlockIndex + 1) * colorInterval)
            {
                RemoveBlock();
            }
        }
    }

    void RemoveBlock()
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

        if (currentBlockIndex >= colorNames.Length)
        {
            Debug.Log("All colors processed. Stopping timer.");
            timerRunning = false;
            UpdateStartStopButton();
        }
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
    }

    public void StartBatteryTimer()
    {
        if (!timerRunning)
        {
            timerRunning = true;
            timer = 0f;
            Debug.Log("Battery depletion started.");
            UpdateStartStopButton();
        }
    }

    public void StopBatteryTimer()
    {
        timerRunning = false;
        Debug.Log("Battery depletion stopped.");
        UpdateStartStopButton();
    }

    public void ResetBattery()
    {
        StopBatteryTimer();

        if (tilesPrefab == null)
        {
            Debug.LogError("tilesPrefab is not assigned!");
            return;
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
    }

    private void UpdateStartStopButton()
    {
        if (startStopButton != null)
        {
            startStopButton.GetComponentInChildren<Text>().text = timerRunning ? "Stop" : "Start";
        }
    }
}
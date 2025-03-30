using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.TestTools;

public class BatteryScriptTests
{
    private GameObject batteryGO;
    private BatteryScript battery;
    private GameObject prefab;

    public class FakeObjectSpawner : UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets.ObjectSpawner
    {
        public new event System.Action<GameObject> objectSpawned;

        public void TriggerSpawn(GameObject spawned)
        {
            objectSpawned?.Invoke(spawned);
        }

        private void Start()
        {
            base.objectSpawned += (obj) => objectSpawned?.Invoke(obj);
        }
    }

    [UnitySetUp]
    public IEnumerator Setup()
    {
        batteryGO = new GameObject("BatteryGO");
        battery = batteryGO.AddComponent<BatteryScript>();

        // Stub ObjectSpawner so OnEnable doesn't error
        battery.objectSpawner = batteryGO.AddComponent<FakeObjectSpawner>();

        // Required UI Elements
        battery.startStopButton = new GameObject("StartBtn").AddComponent<Button>();
        var startText = new GameObject("Text").AddComponent<Text>();
        startText.transform.SetParent(battery.startStopButton.transform);
        battery.resetButton = new GameObject("ResetBtn").AddComponent<Button>();
        battery.batterySlider = new GameObject("Slider").AddComponent<Slider>();
        battery.timerLabel = new GameObject("TimerLabel").AddComponent<TextMeshProUGUI>();
        battery.batteryUI = new GameObject("BatteryUI");

        // Dummy prefab and light objects
        prefab = new GameObject("tiles configured(Clone)");
        prefab.transform.CreateChild("GarageLights");
        prefab.transform.CreateChild("HospitalLights");
        prefab.transform.CreateChild("DataCentreLights");
        prefab.transform.CreateChild("Red_Slots");

        battery.tilesPrefab = prefab;

        // Prevent log errors during test
        LogAssert.ignoreFailingMessages = true;

        battery.OnEnable();
        yield return null;
    }

    [UnityTest]
    public IEnumerator OnTilesPrefabSpawned_ActivatesUIAndAssignsLights()
    {
        battery.OnTilesPrefabSpawned(prefab);
        yield return null;

        Assert.IsNotNull(battery.garageLights);
        Assert.IsNotNull(battery.hospitalLights);
        Assert.IsNotNull(battery.dataCentreLights);
        Assert.IsTrue(battery.batteryUI.activeSelf);
    }

    [UnityTest]
    public IEnumerator Timer_StartStop_TogglesRunningState()
    {
        battery.StartBatteryTimer();
        yield return null;
        Assert.IsTrue(GetPrivateBool("timerRunning"));

        battery.StopBatteryTimer();
        yield return null;
        Assert.IsFalse(GetPrivateBool("timerRunning"));
    }

    [UnityTest]
    public IEnumerator ResetBattery_ResetsTimerAndLights()
    {
        battery.garageLights = prefab.transform.Find("GarageLights").gameObject;
        battery.hospitalLights = prefab.transform.Find("HospitalLights").gameObject;
        battery.dataCentreLights = prefab.transform.Find("DataCentreLights").gameObject;

        battery.ResetBattery();
        yield return null;

        Assert.AreEqual(0f, battery.timer);
        Assert.IsTrue(battery.garageLights.activeSelf);
        Assert.IsTrue(battery.hospitalLights.activeSelf);
        Assert.IsTrue(battery.dataCentreLights.activeSelf);
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        Object.Destroy(batteryGO);
        Object.Destroy(prefab);
        yield return null;
    }

    private bool GetPrivateBool(string fieldName)
    {
        var field = typeof(BatteryScript).GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        return field != null && (bool)field.GetValue(battery);
    }
}

public static class TransformHelpers
{
    public static Transform CreateChild(this Transform parent, string name)
    {
        var child = new GameObject(name).transform;
        child.name = name;
        child.SetParent(parent);
        return child;
    }
}

public class FakeObjectSpawner : MonoBehaviour
{
    public delegate void SpawnAction(GameObject obj);
    public event SpawnAction objectSpawned;

    public void TriggerSpawn(GameObject obj) => objectSpawned?.Invoke(obj);
}

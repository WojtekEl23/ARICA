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

    [UnitySetUp]
    public IEnumerator Setup()
    {
        batteryGO = new GameObject("BatteryGO");
        battery = batteryGO.AddComponent<BatteryScript>();

        // Required UI Elements
        battery.startStopButton = new GameObject("StartBtn").AddComponent<Button>();
        battery.resetButton = new GameObject("ResetBtn").AddComponent<Button>();
        battery.batterySlider = new GameObject("Slider").AddComponent<Slider>();
        battery.timerLabel = new GameObject("TimerLabel").AddComponent<TextMeshProUGUI>();
        battery.batteryUI = new GameObject("BatteryUI");

        // Setup dummy prefab
        prefab = new GameObject("tiles configured(Clone)");
        prefab.transform.CreateChild("GarageLights");
        prefab.transform.CreateChild("HospitalLights");
        prefab.transform.CreateChild("DataCentreLights");
        prefab.transform.CreateChild("Green_Slots");

        battery.tilesPrefab = prefab;

        yield return null;
    }

    [UnityTest]
    public IEnumerator OnTilesPrefabSpawned_ActivatesUIAndAssignsLights()
    {
        battery.OnTilesPrefabSpawned(prefab);
        yield return null;

        Assert.IsNotNull(battery.garageLights, "GarageLights should be assigned.");
        Assert.IsNotNull(battery.hospitalLights, "HospitalLights should be assigned.");
        Assert.IsNotNull(battery.dataCentreLights, "DataCentreLights should be assigned.");
        Assert.IsTrue(battery.batteryUI.activeSelf, "Battery UI should be active.");
    }

    [UnityTest]
    public IEnumerator Timer_StartStop_TogglesRunningState()
    {
        battery.StartBatteryTimer();
        yield return null;
        Assert.IsTrue(GetPrivateBool("timerRunning"), "Timer should be running.");

        battery.StopBatteryTimer();
        yield return null;
        Assert.IsFalse(GetPrivateBool("timerRunning"), "Timer should be stopped.");
    }

    [UnityTest]
    public IEnumerator ResetBattery_ResetsTimerAndLights()
    {
        battery.garageLights = prefab.transform.Find("GarageLights").gameObject;
        battery.hospitalLights = prefab.transform.Find("HospitalLights").gameObject;
        battery.dataCentreLights = prefab.transform.Find("DataCentreLights").gameObject;

        battery.ResetBattery();
        yield return null;

        Assert.AreEqual(0f, battery.timer, "Timer should reset to 0.");
        Assert.IsTrue(battery.garageLights.activeSelf, "Garage lights should be ON.");
        Assert.IsTrue(battery.hospitalLights.activeSelf, "Hospital lights should be ON.");
        Assert.IsTrue(battery.dataCentreLights.activeSelf, "Data Centre lights should be ON.");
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
        child.SetParent(parent);
        return child;
    }
}

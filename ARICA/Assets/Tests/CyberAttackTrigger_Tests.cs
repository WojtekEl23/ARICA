using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class CyberAttackTriggerTests
{
    private GameObject batteryGO;
    private BatteryScript battery;
    private GameObject cyberGO;
    private CyberAttackTrigger cyber;

    [UnitySetUp]
    public IEnumerator Setup()
    {
        batteryGO = new GameObject("BatteryGO");
        battery = batteryGO.AddComponent<BatteryScript>();

        battery.startStopButton = new GameObject("StartBtn").AddComponent<Button>();
        battery.resetButton = new GameObject("ResetBtn").AddComponent<Button>();
        battery.batterySlider = new GameObject("Slider").AddComponent<Slider>();
        battery.timerLabel = new GameObject("Label").AddComponent<TextMeshProUGUI>();
        battery.batteryUI = new GameObject("BatteryUI");

        battery.dataCentreLights = new GameObject("DCLights");
        battery.dataLinesParent = new GameObject("DataLines");

        var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
        line.name = "Line1";
        line.transform.SetParent(battery.dataLinesParent.transform);
        var renderer = line.GetComponent<Renderer>();
        renderer.material = new Material(Shader.Find("Standard"));
        renderer.material.SetFloat("_Speed", 1f);

        var prefab = new GameObject("tiles configured(Clone)");
        prefab.transform.FindOrCreateChild("Green_Slots");
        prefab.transform.FindOrCreateChild("Lime_Slots");
        prefab.transform.FindOrCreateChild("LightGreen_Slots");
        prefab.transform.FindOrCreateChild("LightRed_Slots");
        prefab.transform.FindOrCreateChild("Red_Slots");
        battery.tilesPrefab = prefab;

        cyberGO = new GameObject("Cyber");
        cyber = cyberGO.AddComponent<CyberAttackTrigger>();
        cyber.AssignBatteryScript(battery);
        cyber.attackDelay = 0.1f;
        cyber.resetDelay = 0.1f;

        yield return null;
    }

    [UnityTest]
    public IEnumerator TriggerAttack_DisablesDataCentreLight()
    {
        battery.dataCentreLights.SetActive(true);
        cyber.TriggerAttack();

        yield return new WaitForSeconds(0.2f);

        Assert.IsFalse(battery.dataCentreLights.activeSelf, "Data centre light should be turned off.");
    }

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        Object.Destroy(batteryGO);
        Object.Destroy(cyberGO);
        yield return null;
    }
}

public static class TransformExtensions
{
    public static Transform FindOrCreateChild(this Transform parent, string name)
    {
        var found = parent.Find(name);
        if (found != null) return found;

        var obj = new GameObject(name).transform;
        obj.SetParent(parent);
        return obj;
    }
}

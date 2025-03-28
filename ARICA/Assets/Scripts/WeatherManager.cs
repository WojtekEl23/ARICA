using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public enum WeatherType
{
    Clear,
    Stormy,
    Snow
}

public class WeatherManager : MonoBehaviour
{
    public Button weatherToggleButton;
    public TMP_Text weatherButtonLabel;
    public TMP_Text weatherPopupTitleText;
    public TMP_Text weatherPopupDescriptionText;
    public CanvasGroup weatherPopupCanvasGroup;
    public BatteryScript batteryScript;

    public static WeatherType CurrentWeather { get; private set; }

    private WeatherType currentWeather = WeatherType.Clear;

    void Start()
    {
        CurrentWeather = currentWeather;

        if (weatherToggleButton != null)
            weatherToggleButton.onClick.AddListener(CycleWeather);

        UpdateWeatherButtonLabel();
    }

    void CycleWeather()
    {
        currentWeather = (WeatherType)(((int)currentWeather + 1) % System.Enum.GetValues(typeof(WeatherType)).Length);
        CurrentWeather = currentWeather;

        Debug.Log("Weather changed to: " + currentWeather);

        if (batteryScript != null)
        {
            batteryScript.ResetBattery();
        }

        UpdateWeatherButtonLabel();
        ShowWeatherPopup(currentWeather);

        if (batteryScript != null && batteryScript.tilesPrefab != null)
        {
            Transform snow = batteryScript.tilesPrefab.transform.Find("Snow");
            if (snow != null)
            {
                snow.gameObject.SetActive(currentWeather == WeatherType.Snow);
                Debug.Log("Snow GameObject toggled based on weather.");
            }
            else
            {
                Debug.LogWarning("Snow GameObject not found under tilesPrefab.");
            }
        }
        else
        {
            Debug.LogWarning("tilesPrefab is null in WeatherManager.");
        }
    }

    void UpdateWeatherButtonLabel()
    {
        if (weatherButtonLabel != null)
        {
            weatherButtonLabel.text = currentWeather.ToString();
        }
        else
        {
            Debug.LogWarning("Weather button TMP_Text component is missing.");
        }
    }

    void ShowWeatherPopup(WeatherType weather)
    {
        if (weatherPopupTitleText == null || weatherPopupDescriptionText == null || weatherPopupCanvasGroup == null)
        {
            Debug.LogWarning("Weather popup components are not assigned.");
            return;
        }

        switch (weather)
        {
            case WeatherType.Clear:
                weatherPopupTitleText.text = "Clear Weather";
                weatherPopupDescriptionText.text = "Normal conditions. No weather impact.";
                break;
            case WeatherType.Stormy:
                weatherPopupTitleText.text = "Stormy Weather";
                weatherPopupDescriptionText.text = "Power lines fail earlier, limited data flow.";
                break;
            case WeatherType.Snow:
                weatherPopupTitleText.text = "Snowy Weather";
                weatherPopupDescriptionText.text = "The Batteries have frozen and are performing at 50% efficiency, the city will stop operating twice as fast.";
                break;
        }

        StopAllCoroutines();
        StartCoroutine(FadePopup());
    }

    IEnumerator FadePopup()
    {
        weatherPopupCanvasGroup.alpha = 1f;
        weatherPopupCanvasGroup.gameObject.SetActive(true);

        yield return new WaitForSeconds(2f);

        float duration = 1f;
        float startAlpha = 1f;

        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            float blend = 1 - (t / duration);
            weatherPopupCanvasGroup.alpha = blend * startAlpha;
            yield return null;
        }

        weatherPopupCanvasGroup.alpha = 0f;
        weatherPopupCanvasGroup.gameObject.SetActive(false);
    }
}

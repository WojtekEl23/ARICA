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

    private GameObject rainEffect;
    private GameObject snowEffect;

    void Start()
    {
        CurrentWeather = currentWeather;

        if (weatherToggleButton != null)
            weatherToggleButton.onClick.AddListener(CycleWeather);

        UpdateWeatherButtonLabel();

        TryFindWeatherEffects();
        ToggleWeatherEffects(currentWeather);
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

        TryFindWeatherEffects();
        ToggleWeatherEffects(currentWeather);

        if (batteryScript != null && batteryScript.tilesPrefab != null)
        {
            Transform t = batteryScript.tilesPrefab.transform;

            Transform snow = t.Find("Snow");
            if (snow != null)
                snow.gameObject.SetActive(currentWeather == WeatherType.Snow);

            UpdateVisualIndicators(t);
        }
    }

    void TryFindWeatherEffects()
    {
        if (batteryScript?.tilesPrefab == null) return;

        Transform parent = batteryScript.tilesPrefab.transform;

        if (rainEffect == null)
        {
            Transform rain = parent.Find("RainEffect");
            if (rain != null)
            {
                rainEffect = rain.gameObject;
                Debug.Log("[WeatherManager] Found RainEffect.");
            }
        }

        if (snowEffect == null)
        {
            Transform snow = parent.Find("SnowEffect");
            if (snow != null)
            {
                snowEffect = snow.gameObject;
                Debug.Log("[WeatherManager] Found SnowEffect.");
            }
        }
    }

    void ToggleWeatherEffects(WeatherType weather)
    {
        if (rainEffect != null)
            rainEffect.SetActive(weather == WeatherType.Stormy);

        if (snowEffect != null)
            snowEffect.SetActive(weather == WeatherType.Snow);
    }

    void UpdateWeatherButtonLabel()
    {
        if (weatherButtonLabel != null)
        {
            weatherButtonLabel.text = currentWeather.ToString();
        }
    }

    void ShowWeatherPopup(WeatherType weather)
    {
        if (weatherPopupTitleText == null || weatherPopupDescriptionText == null || weatherPopupCanvasGroup == null)
            return;

        switch (weather)
        {
            case WeatherType.Clear:
                weatherPopupTitleText.text = "Clear Weather";
                weatherPopupDescriptionText.text = "Normal conditions. Solar panels are more efficient, batteries are charging faster.";
                break;
            case WeatherType.Stormy:
                weatherPopupTitleText.text = "Stormy Weather";
                weatherPopupDescriptionText.text = "Solar Panels are less effective, but Wind generation is more efficient, batteries remain at standard performance.";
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
        yield return new WaitForSeconds(5f);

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

    void UpdateVisualIndicators(Transform t)
    {
        Transform plusGroup = t.Find("PlusMinus");
        if (plusGroup == null)
        {
            Debug.LogWarning("[Indicators] 'PlusMinus' group not found!");
            return;
        }

        void SetActive(params string[] names)
        {
            foreach (Transform child in plusGroup)
            {
                bool shouldBeActive = false;
                foreach (string name in names)
                {
                    if (child.name == name)
                    {
                        shouldBeActive = true;
                        break;
                    }
                }
                child.gameObject.SetActive(shouldBeActive);
            }
        }

        switch (currentWeather)
        {
            case WeatherType.Clear:
                SetActive(
                    "Solar_Plus", "Solar_Plus2",
                    "Wind_Plus",
                    "Batteries_Plus", "Batteries_Plus2"
                );
                break;

            case WeatherType.Stormy:
                SetActive(
                    "Solar_Minus",
                    "Wind_Plus", "Wind_Plus2",
                    "Batteries_Plus"
                );
                break;

            case WeatherType.Snow:
                SetActive(
                    "Solar_Minus", "Solar_Minus2",
                    "Wind_Plus",
                    "Batteries_Minus", "Batteries_Minus2"
                );
                break;
        }

        Debug.Log($"[Indicators] Updated visuals for {currentWeather}");
    }
}

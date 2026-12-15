using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TabletManager : MonoBehaviour
{
    [Header("Screens / Panels")]
    [SerializeField] private GameObject homeScreenPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject camerasPanel;
    [SerializeField] private GameObject placingPanel;
    [SerializeField] private GameObject deviceHubPanel;

    [Header("Top Bar Elements")]
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private Image weatherIcon;
    [SerializeField] private TMP_Text temperatureText;

    [Header("Time Speed Button")]
    [Tooltip("Image auf dem Button, das das passende 0x/1x/4x/8x-Icon anzeigt")]
    [SerializeField] private Image timeSpeedIcon;

    [Header("Popups")]
    [SerializeField] private Slider timeSlider;
    [SerializeField] private GameObject weatherPanel;
    [SerializeField] private Slider temperatureSlider;

    [Header("Environment")]
    [Tooltip("Leer lassen = wird automatisch über EnviromentManager.Instance gesucht")]
    [SerializeField] private EnviromentManager environment;

    private GameObject currentActivePanel;
    private AutoHidePopup timePopup;
    private AutoHidePopup weatherPopup;
    private AutoHidePopup temperaturePopup;

    private void Start()
    {
        SwitchPanel(homeScreenPanel);

        timePopup = InitPopup(timeSlider != null ? timeSlider.gameObject : null);
        weatherPopup = InitPopup(weatherPanel);
        temperaturePopup = InitPopup(temperatureSlider != null ? temperatureSlider.gameObject : null);

        if (environment == null) environment = EnviromentManager.Instance;
        if (environment == null) environment = FindFirstObjectByType<EnviromentManager>();

        if (environment == null)
        {
            Debug.LogError("[TabletManager] Kein EnviromentManager in der Szene gefunden.");
            return;
        }

        environment.OnTimeChanged += UpdateTime;
        environment.OnWeatherChanged += UpdateWeather;
        environment.OnTemperatureChanged += UpdateTemperature;
        environment.OnTimeSpeedChanged += UpdateTimeSpeed;

        UpdateTime();
        UpdateWeather();
        UpdateTemperature();
        UpdateTimeSpeed();
    }

    private void OnDestroy()
    {
        if (environment == null) return;
        environment.OnTimeChanged -= UpdateTime;
        environment.OnWeatherChanged -= UpdateWeather;
        environment.OnTemperatureChanged -= UpdateTemperature;
        environment.OnTimeSpeedChanged -= UpdateTimeSpeed;
    }

    public void OpenSettings() => SwitchPanel(settingsPanel);
    public void OpenCameras() => SwitchPanel(camerasPanel);
    public void OpenPlacing() => SwitchPanel(placingPanel);
    public void OpenDeviceHub() => SwitchPanel(deviceHubPanel);
    public void ReturnToHomeScreen() => SwitchPanel(homeScreenPanel);

    private void SwitchPanel(GameObject targetPanel)
    {
        if (homeScreenPanel != null) homeScreenPanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (camerasPanel != null) camerasPanel.SetActive(false);
        if (placingPanel != null) placingPanel.SetActive(false);
        if (deviceHubPanel != null) deviceHubPanel.SetActive(false);

        if (targetPanel != null)
        {
            targetPanel.SetActive(true);
            currentActivePanel = targetPanel;
        }
    }

    public void CycleTimeSpeed()
    {
        if (environment != null) environment.CycleTimeSpeed();
    }

    public void SetTimeSpeedIndex(int index)
    {
        if (environment != null) environment.SetTimeSpeedIndex(index);
    }

    public void SetTimeSpeed(float speed)
    {
        if (environment != null) environment.SetTimeSpeed(speed);
    }

    public void ToggleTimeSlider()
    {
        if (timePopup != null && timePopup.IsVisible) timePopup.Hide();
        else ShowTimeSlider();
    }

    public void ShowTimeSlider()
    {
        HideAllPopups();
        if (timeSlider != null && environment != null)
        {
            timeSlider.SetValueWithoutNotify(environment.SimulatedMinutes);
        }
        if (timePopup != null) timePopup.Show();
    }

    public void ToggleWeatherPanel()
    {
        if (weatherPopup != null && weatherPopup.IsVisible) weatherPopup.Hide();
        else ShowWeatherPanel();
    }

    public void ShowWeatherPanel()
    {
        HideAllPopups();
        if (weatherPopup != null) weatherPopup.Show();
    }

    public void ToggleTemperatureSlider()
    {
        if (temperaturePopup != null && temperaturePopup.IsVisible) temperaturePopup.Hide();
        else ShowTemperatureSlider();
    }

    public void ShowTemperatureSlider()
    {
        HideAllPopups();
        if (temperatureSlider != null && environment != null)
        {
            temperatureSlider.SetValueWithoutNotify(environment.Temperature);
        }
        if (temperaturePopup != null) temperaturePopup.Show();
    }

    public void OnTimeSliderChanged(float value)
    {
        if (timePopup != null) timePopup.ResetTimer();
        if (environment != null) environment.SetTimeMinutes(Mathf.RoundToInt(value));
    }

    public void OnTemperatureSliderChanged(float value)
    {
        if (temperaturePopup != null) temperaturePopup.ResetTimer();
        if (environment != null) environment.SetTemperature(value);
    }

    public void SetWeatherClear() => SetWeather(WeatherCondition.Clear);
    public void SetWeatherCloudy() => SetWeather(WeatherCondition.Cloudy);
    public void SetWeatherRain() => SetWeather(WeatherCondition.Rain);

    public void SetWeather(int conditionIndex)
    {
        if (System.Enum.IsDefined(typeof(WeatherCondition), conditionIndex))
        {
            SetWeather((WeatherCondition)conditionIndex);
        }
    }

    private void SetWeather(WeatherCondition condition)
    {
        if (weatherPopup != null) weatherPopup.ResetTimer();
        if (environment != null) environment.SetWeather(condition);
    }

    private static AutoHidePopup InitPopup(GameObject target)
    {
        if (target == null) return null;
        AutoHidePopup popup = target.GetComponent<AutoHidePopup>();
        if (popup == null) popup = target.AddComponent<AutoHidePopup>();
        popup.Hide();
        return popup;
    }

    private void HideAllPopups()
    {
        if (timePopup != null) timePopup.Hide();
        if (weatherPopup != null) weatherPopup.Hide();
        if (temperaturePopup != null) temperaturePopup.Hide();
    }

    private void UpdateTime()
    {
        if (timeText != null)
        {
            timeText.text = environment.GetFormattedTime();
        }
        if (timeSlider != null && timePopup != null && timePopup.IsVisible && !timePopup.IsDragging)
        {
            timeSlider.SetValueWithoutNotify(environment.SimulatedMinutes);
        }
    }

    private void UpdateWeather()
    {
        if (weatherIcon != null)
        {
            Sprite icon = environment.GetWeatherIcon();
            if (icon != null) weatherIcon.sprite = icon;
        }
    }

    private void UpdateTemperature()
    {
        if (temperatureText != null)
        {
            temperatureText.text = environment.GetFormattedTemperature();
        }
        if (temperatureSlider != null && temperaturePopup != null && temperaturePopup.IsVisible && !temperaturePopup.IsDragging)
        {
            temperatureSlider.SetValueWithoutNotify(environment.Temperature);
        }
    }

    private void UpdateTimeSpeed()
    {
        if (timeSpeedIcon != null)
        {
            Sprite icon = environment.GetTimeSpeedIcon();
            if (icon != null) timeSpeedIcon.sprite = icon;
        }
    }
}

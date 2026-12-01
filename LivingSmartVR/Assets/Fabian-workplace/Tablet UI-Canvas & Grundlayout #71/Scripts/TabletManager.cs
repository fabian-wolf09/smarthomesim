using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.EventSystems;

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
    [SerializeField] private TMP_Text indoorTemperatureText;

    [Header("Time Speed Button")]
    [Tooltip("Image auf dem Button, das das passende 0x/1x/2x/8x-Icon anzeigt")]
    [SerializeField] private Image timeSpeedIcon;

    [Header("Time Slider")]
    [SerializeField] private Slider timeSlider;
    [Tooltip("Sekunden bis der Slider ohne Interaktion wieder verschwindet")]
    [SerializeField] private float timeSliderHideDelay = 2f;

    [Header("Weather Panel")]
    [SerializeField] private GameObject weatherPanel;
    [Tooltip("Sekunden bis das Wetter-Panel ohne Interaktion wieder verschwindet")]
    [SerializeField] private float weatherPanelHideDelay = 2f;

    [Header("Temperature Slider")]
    [SerializeField] private Slider temperatureSlider;
    [Tooltip("Sekunden bis der Temperatur-Slider ohne Interaktion wieder verschwindet")]
    [SerializeField] private float temperatureSliderHideDelay = 2f;

    [Header("Environment")]
    [Tooltip("Leer lassen = wird automatisch über EnviromentManager.Instance gesucht")]
    [SerializeField] private EnviromentManager environment;

    private GameObject currentActivePanel;
    private float timeSliderTimer;
    private bool isDraggingTimeSlider;
    private bool isPointerOverTimeSlider;
    private float weatherPanelTimer;
    private bool isPointerOverWeatherPanel;
    private float temperatureSliderTimer;
    private bool isDraggingTemperatureSlider;
    private bool isPointerOverTemperatureSlider;

    private void Start()
    {
        SwitchPanel(homeScreenPanel);
        SetupTimeSlider();
        SetupWeatherPanel();
        SetupTemperatureSlider();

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
        environment.OnIndoorTemperatureChanged += UpdateIndoorTemperature;
        environment.OnTimeSpeedChanged += UpdateTimeSpeed;

        UpdateTime();
        UpdateWeather();
        UpdateTemperature();
        UpdateIndoorTemperature();
        UpdateTimeSpeed();
    }

    private void Update()
    {
        if (IsTimeSliderVisible() && !isDraggingTimeSlider && !isPointerOverTimeSlider)
        {
            timeSliderTimer -= Time.unscaledDeltaTime;
            if (timeSliderTimer <= 0f)
            {
                SetTimeSliderVisible(false);
            }
        }

        if (IsWeatherPanelVisible() && !isPointerOverWeatherPanel)
        {
            weatherPanelTimer -= Time.unscaledDeltaTime;
            if (weatherPanelTimer <= 0f)
            {
                SetWeatherPanelVisible(false);
            }
        }

        if (IsTemperatureSliderVisible() && !isDraggingTemperatureSlider && !isPointerOverTemperatureSlider)
        {
            temperatureSliderTimer -= Time.unscaledDeltaTime;
            if (temperatureSliderTimer <= 0f)
            {
                SetTemperatureSliderVisible(false);
            }
        }
    }

    private void OnDestroy()
    {
        if (environment == null) return;
        environment.OnTimeChanged -= UpdateTime;
        environment.OnWeatherChanged -= UpdateWeather;
        environment.OnTemperatureChanged -= UpdateTemperature;
        environment.OnIndoorTemperatureChanged -= UpdateIndoorTemperature;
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
        if (IsTimeSliderVisible())
        {
            SetTimeSliderVisible(false);
        }
        else
        {
            ShowTimeSlider();
        }
    }

    public void ShowTimeSlider()
    {
        SetWeatherPanelVisible(false);
        SetTemperatureSliderVisible(false);
        if (timeSlider != null && environment != null)
        {
            timeSlider.SetValueWithoutNotify(environment.SimulatedMinutes);
        }
        SetTimeSliderVisible(true);
        timeSliderTimer = timeSliderHideDelay;
    }

    public void ToggleWeatherPanel()
    {
        if (IsWeatherPanelVisible())
        {
            SetWeatherPanelVisible(false);
        }
        else
        {
            ShowWeatherPanel();
        }
    }

    public void ShowWeatherPanel()
    {
        SetTimeSliderVisible(false);
        SetTemperatureSliderVisible(false);
        SetWeatherPanelVisible(true);
        weatherPanelTimer = weatherPanelHideDelay;
    }

    public void ToggleTemperatureSlider()
    {
        if (IsTemperatureSliderVisible())
        {
            SetTemperatureSliderVisible(false);
        }
        else
        {
            ShowTemperatureSlider();
        }
    }

    public void ShowTemperatureSlider()
    {
        SetTimeSliderVisible(false);
        SetWeatherPanelVisible(false);
        if (temperatureSlider != null && environment != null)
        {
            temperatureSlider.SetValueWithoutNotify(environment.Temperature);
        }
        SetTemperatureSliderVisible(true);
        temperatureSliderTimer = temperatureSliderHideDelay;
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
        weatherPanelTimer = weatherPanelHideDelay;
        if (environment != null) environment.SetWeather(condition);
    }

    private void SetupWeatherPanel()
    {
        if (weatherPanel != null)
        {
            EventTrigger trigger = weatherPanel.GetComponent<EventTrigger>();
            if (trigger == null) trigger = weatherPanel.AddComponent<EventTrigger>();

            AddTriggerEvent(trigger, EventTriggerType.PointerEnter, _ =>
            {
                isPointerOverWeatherPanel = true;
                weatherPanelTimer = weatherPanelHideDelay;
            });
            AddTriggerEvent(trigger, EventTriggerType.PointerExit, _ =>
            {
                isPointerOverWeatherPanel = false;
                weatherPanelTimer = weatherPanelHideDelay;
            });
        }

        SetWeatherPanelVisible(false);
    }

    private bool IsWeatherPanelVisible()
    {
        return weatherPanel != null && weatherPanel.activeSelf;
    }

    private void SetWeatherPanelVisible(bool visible)
    {
        if (weatherPanel != null) weatherPanel.SetActive(visible);
        if (!visible)
        {
            isPointerOverWeatherPanel = false;
        }
    }

    private void SetupTimeSlider()
    {
        if (timeSlider != null)
        {
            EventTrigger trigger = timeSlider.GetComponent<EventTrigger>();
            if (trigger == null) trigger = timeSlider.gameObject.AddComponent<EventTrigger>();

            AddTriggerEvent(trigger, EventTriggerType.PointerDown, _ =>
            {
                isDraggingTimeSlider = true;
                timeSliderTimer = timeSliderHideDelay;
            });
            AddTriggerEvent(trigger, EventTriggerType.PointerUp, _ =>
            {
                isDraggingTimeSlider = false;
                timeSliderTimer = timeSliderHideDelay;
            });
            AddTriggerEvent(trigger, EventTriggerType.PointerEnter, _ =>
            {
                isPointerOverTimeSlider = true;
                timeSliderTimer = timeSliderHideDelay;
            });
            AddTriggerEvent(trigger, EventTriggerType.PointerExit, _ =>
            {
                isPointerOverTimeSlider = false;
                timeSliderTimer = timeSliderHideDelay;
            });
        }

        SetTimeSliderVisible(false);
    }

    private static void AddTriggerEvent(EventTrigger trigger, EventTriggerType type, UnityEngine.Events.UnityAction<BaseEventData> callback)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = type };
        entry.callback.AddListener(callback);
        trigger.triggers.Add(entry);
    }

    public void OnTimeSliderChanged(float value)
    {
        timeSliderTimer = timeSliderHideDelay;
        if (environment != null)
        {
            environment.SetTimeMinutes(Mathf.RoundToInt(value));
        }
    }

    private void SetupTemperatureSlider()
    {
        if (temperatureSlider != null)
        {
            EventTrigger trigger = temperatureSlider.GetComponent<EventTrigger>();
            if (trigger == null) trigger = temperatureSlider.gameObject.AddComponent<EventTrigger>();

            AddTriggerEvent(trigger, EventTriggerType.PointerDown, _ =>
            {
                isDraggingTemperatureSlider = true;
                temperatureSliderTimer = temperatureSliderHideDelay;
            });
            AddTriggerEvent(trigger, EventTriggerType.PointerUp, _ =>
            {
                isDraggingTemperatureSlider = false;
                temperatureSliderTimer = temperatureSliderHideDelay;
            });
            AddTriggerEvent(trigger, EventTriggerType.PointerEnter, _ =>
            {
                isPointerOverTemperatureSlider = true;
                temperatureSliderTimer = temperatureSliderHideDelay;
            });
            AddTriggerEvent(trigger, EventTriggerType.PointerExit, _ =>
            {
                isPointerOverTemperatureSlider = false;
                temperatureSliderTimer = temperatureSliderHideDelay;
            });
        }

        SetTemperatureSliderVisible(false);
    }

    public void OnTemperatureSliderChanged(float value)
    {
        temperatureSliderTimer = temperatureSliderHideDelay;
        if (environment != null)
        {
            environment.SetTemperature(value);
        }
    }

    private bool IsTemperatureSliderVisible()
    {
        return temperatureSlider != null && temperatureSlider.gameObject.activeSelf;
    }

    private void SetTemperatureSliderVisible(bool visible)
    {
        if (temperatureSlider != null) temperatureSlider.gameObject.SetActive(visible);
        if (!visible)
        {
            isDraggingTemperatureSlider = false;
            isPointerOverTemperatureSlider = false;
        }
    }

    private bool IsTimeSliderVisible()
    {
        return timeSlider != null && timeSlider.gameObject.activeSelf;
    }

    private void SetTimeSliderVisible(bool visible)
    {
        if (timeSlider != null) timeSlider.gameObject.SetActive(visible);
        if (!visible)
        {
            isDraggingTimeSlider = false;
            isPointerOverTimeSlider = false;
        }
    }

    private void UpdateTime()
    {
        if (timeText != null)
        {
            timeText.text = environment.GetFormattedTime();
        }
        if (timeSlider != null && IsTimeSliderVisible() && !isDraggingTimeSlider)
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
        if (temperatureSlider != null && IsTemperatureSliderVisible() && !isDraggingTemperatureSlider)
        {
            temperatureSlider.SetValueWithoutNotify(environment.Temperature);
        }
    }

    private void UpdateIndoorTemperature()
    {
        if (indoorTemperatureText != null)
        {
            indoorTemperatureText.text = environment.GetFormattedIndoorTemperature();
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

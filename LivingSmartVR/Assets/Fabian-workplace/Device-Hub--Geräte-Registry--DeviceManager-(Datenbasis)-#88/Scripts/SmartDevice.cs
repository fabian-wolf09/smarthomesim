using System;
using UnityEngine;

public enum DeviceType
{
    Light,
    Climate,
    Blinds,
    Camera,
    Lock,
    Sensor,
    Other
}
public class SmartDevice : MonoBehaviour
{
    [Header("Device Info")]
    [Tooltip("Wird automatisch erzeugt, wenn leer (eindeutige ID pro platziertem Gerät)")]
    [SerializeField] private string deviceId;

    [SerializeField] private string deviceName = "Neues Gerät";
    [SerializeField] private string roomName = "Unzugewiesen";
    [SerializeField] private DeviceType deviceType = DeviceType.Other;

    [Header("Device State")]
    [SerializeField] private bool isOn;

    // ---------- Öffentliche Daten (read-only) ----------
    public string DeviceId => deviceId;
    public string DeviceName => deviceName;
    public string RoomName => roomName;
    public DeviceType Type => deviceType;
    public bool IsOn => isOn;

    private DeviceManager manager;

    protected virtual void Awake()
    {
        if (string.IsNullOrWhiteSpace(deviceId))
        {
            deviceId = Guid.NewGuid().ToString();
        }

        if (string.IsNullOrWhiteSpace(deviceName))
        {
            deviceName = gameObject.name;
        }
    }

    protected virtual void Start()
    {
        RegisterWithManager();
    }

    protected virtual void OnDestroy()
    {
        if (manager != null)
        {
            manager.UnregisterDevice(this);
            manager = null;
        }
    }

    /// <summary>
    /// Optional für das Placement-System beim Spawnen eines neuen Geräts.
    /// </summary>
    public void Initialize(string name, string room, DeviceType type)
    {
        if (!string.IsNullOrWhiteSpace(name)) deviceName = name.Trim();
        if (!string.IsNullOrWhiteSpace(room)) roomName = room.Trim();
        deviceType = type;

        if (manager != null)
        {
            manager.NotifyDeviceUpdated(this);
        }
        else
        {
            RegisterWithManager();
        }
    }

    public void SetDeviceName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName)) return;

        string trimmed = newName.Trim();
        if (deviceName == trimmed) return;

        deviceName = trimmed;
        NotifyUpdated();
    }

    public void SetRoom(string newRoom)
    {
        string trimmed = string.IsNullOrWhiteSpace(newRoom) ? "Unzugewiesen" : newRoom.Trim();
        if (roomName == trimmed) return;

        roomName = trimmed;
        NotifyUpdated();
    }

    public void SetDeviceType(DeviceType newType)
    {
        if (deviceType == newType) return;

        deviceType = newType;
        NotifyUpdated();
    }

    public virtual void SetPowerState(bool state)
    {
        if (isOn == state) return;

        isOn = state;
        NotifyUpdated();
    }

    public void TogglePower()
    {
        SetPowerState(!isOn);
    }

    private void RegisterWithManager()
    {
        if (manager != null) return;

        manager = DeviceManager.Instance != null
            ? DeviceManager.Instance
            : FindFirstObjectByType<DeviceManager>();

        if (manager == null)
        {
            Debug.LogWarning($"[SmartDevice] Kein DeviceManager in der Szene gefunden für '{deviceName}'.", this);
            return;
        }

        manager.RegisterDevice(this);
    }

    protected void NotifyUpdated()
    {
        if (manager != null)
        {
            manager.NotifyDeviceUpdated(this);
        }
    }
}

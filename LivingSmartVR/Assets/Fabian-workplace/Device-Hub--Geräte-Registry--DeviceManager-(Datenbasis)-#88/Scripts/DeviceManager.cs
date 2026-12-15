using System;
using System.Collections.Generic;
using UnityEngine;

public class DeviceManager : MonoBehaviour
{
    public static DeviceManager Instance { get; private set; }

    [Header("Debug")]
    [Tooltip("Loggt Hinzufügen, Ändern und Entfernen von Geräten in der Console")]
    [SerializeField] private bool debugLogs = false;

    [Tooltip("Wird zur Laufzeit automatisch befüllt (nur zur Ansicht im Inspector)")]
    [SerializeField] private List<SmartDevice> devices = new List<SmartDevice>();

    // ---------- Events ----------
    /// <summary>Wird ausgelöst, wenn ein neues Gerät registriert wurde.</summary>
    public event Action<SmartDevice> OnDeviceAdded;
    /// <summary>Wird ausgelöst, wenn ein Gerät entfernt/abgemeldet wurde.</summary>
    public event Action<SmartDevice> OnDeviceRemoved;
    /// <summary>Wird ausgelöst, wenn Daten eines Geräts (Name, Raum, Status, ...) geändert wurden.</summary>
    public event Action<SmartDevice> OnDeviceUpdated;

    // ---------- Öffentliche Daten (read-only) ----------
    public IReadOnlyList<SmartDevice> Devices => devices;
    public int DeviceCount => devices.Count;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[DeviceManager] Es gibt mehr als einen DeviceManager in der Szene.");
        }
        Instance = this;

        // Zur Laufzeit melden sich alle SmartDevice-Komponenten selbst an
        devices.Clear();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ---------- Registrierung & Verwaltung ----------
    public bool RegisterDevice(SmartDevice device)
    {
        if (device == null || devices.Contains(device)) return false;

        devices.Add(device);
        if (debugLogs) Debug.Log($"[DeviceManager] Gerät registriert: {device.DeviceName} ({device.RoomName}, {device.Type})");

        OnDeviceAdded?.Invoke(device);
        return true;
    }

    public bool UnregisterDevice(SmartDevice device)
    {
        if (device == null || !devices.Remove(device)) return false;

        if (debugLogs) Debug.Log($"[DeviceManager] Gerät entfernt: {device.DeviceName}");

        OnDeviceRemoved?.Invoke(device);
        return true;
    }

    public void NotifyDeviceUpdated(SmartDevice device)
    {
        if (device == null || !devices.Contains(device)) return;

        if (debugLogs) Debug.Log($"[DeviceManager] Gerät aktualisiert: {device.DeviceName} ({device.RoomName}, An={device.IsOn})");

        OnDeviceUpdated?.Invoke(device);
    }

    /// <summary>
    /// Entfernt ein Gerät aus der Registry und zerstört das zugehörige GameObject in der Szene.
    /// </summary>
    public void DeleteDevice(SmartDevice device)
    {
        if (device == null) return;

        UnregisterDevice(device);
        Destroy(device.gameObject);
    }

    // ---------- Abfragen ----------
    public SmartDevice GetDeviceById(string deviceId)
    {
        if (string.IsNullOrWhiteSpace(deviceId)) return null;

        for (int i = 0; i < devices.Count; i++)
        {
            if (devices[i] != null && devices[i].DeviceId == deviceId)
            {
                return devices[i];
            }
        }
        return null;
    }

    public List<SmartDevice> GetDevicesByRoom(string roomName)
    {
        List<SmartDevice> result = new List<SmartDevice>();
        if (string.IsNullOrWhiteSpace(roomName)) return result;

        for (int i = 0; i < devices.Count; i++)
        {
            if (devices[i] != null && string.Equals(devices[i].RoomName, roomName, StringComparison.OrdinalIgnoreCase))
            {
                result.Add(devices[i]);
            }
        }
        return result;
    }

    public List<SmartDevice> GetDevicesByType(DeviceType type)
    {
        List<SmartDevice> result = new List<SmartDevice>();

        for (int i = 0; i < devices.Count; i++)
        {
            if (devices[i] != null && devices[i].Type == type)
            {
                result.Add(devices[i]);
            }
        }
        return result;
    }
}

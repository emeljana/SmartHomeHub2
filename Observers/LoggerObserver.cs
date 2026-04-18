using SmartHomeHubG.Core;
using SmartHomeHubG.Services;

namespace SmartHomeHubG.Observers;

public class LoggerObserver : IDeviceObserver
{
    public void Update(string deviceName, string message)
    {
        Logger.Instance.Log($"[Observer Log] {deviceName} -> {message}");
    }
}

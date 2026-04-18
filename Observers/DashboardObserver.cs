using SmartHomeHubG.Core;

namespace SmartHomeHubG.Observers;

public class DashboardObserver : IDeviceObserver
{
    public void Update(string deviceName, string message)
    {
        Console.WriteLine($"[Dashboard] {deviceName} -> {message}");
    }
}

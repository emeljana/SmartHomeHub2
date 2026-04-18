using SmartHomeHubG.Core;

namespace SmartHomeHubG.Observers;

public class AuditObserver : IDeviceObserver
{
    public void Update(string deviceName, string message)
    {
        Console.WriteLine($"[Audit] Change recorded for {deviceName}: {message}");
    }
}

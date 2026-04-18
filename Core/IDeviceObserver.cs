namespace SmartHomeHubG.Core;

public interface IDeviceObserver
{
    void Update(string deviceName, string message);
}

namespace SmartHomeHubG.Core;

public interface IDevice
{
    string Name { get; }
    void AddObserver(IDeviceObserver observer);
    void RemoveObserver(IDeviceObserver observer);
    void NotifyObservers(string message);
    string GetStatus();
}

using SmartHomeHubG.Core;

namespace SmartHomeHubG.Devices;

public abstract class SmartDevice : IDevice
{
    private readonly List<IDeviceObserver> _observers = new();

    public string Name { get; }

    protected SmartDevice(string name)
    {
        Name = name;
    }

    public void AddObserver(IDeviceObserver observer) => _observers.Add(observer);

    public void RemoveObserver(IDeviceObserver observer) => _observers.Remove(observer);

    public void NotifyObservers(string message)
    {
        foreach (var observer in _observers)
        {
            observer.Update(Name, message);
        }
    }

    public abstract string GetStatus();
}

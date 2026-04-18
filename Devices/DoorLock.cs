namespace SmartHomeHubG.Devices;

public class DoorLock : SmartDevice
{
    public bool IsLocked { get; private set; } = true;

    public DoorLock(string name) : base(name) { }

    public void Lock()
    {
        IsLocked = true;
        NotifyObservers("Door locked");
    }

    public void Unlock()
    {
        IsLocked = false;
        NotifyObservers("Door unlocked");
    }

    public override string GetStatus() => $"{Name}: {(IsLocked ? "Locked" : "Unlocked")}";
}

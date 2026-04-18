namespace SmartHomeHubG.Devices;

public class Lamp : SmartDevice
{
    public bool IsOn { get; private set; }

    public Lamp(string name) : base(name) { }

    public void TurnOn()
    {
        IsOn = true;
        NotifyObservers("Lamp turned ON");
    }

    public void TurnOff()
    {
        IsOn = false;
        NotifyObservers("Lamp turned OFF");
    }

    public override string GetStatus() => $"{Name}: {(IsOn ? "On" : "Off")}";
}

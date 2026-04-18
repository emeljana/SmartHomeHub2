namespace SmartHomeHubG.Devices;

public class Thermostat : SmartDevice
{
    public int Temperature { get; private set; } = 21;

    public Thermostat(string name) : base(name) { }

    public void SetTemperature(int temperature)
    {
        Temperature = temperature;
        NotifyObservers($"Temperature set to {temperature}°C");
    }

    public override string GetStatus() => $"{Name}: {Temperature}°C";
}

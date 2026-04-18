using SmartHomeHubG.Core;
using SmartHomeHubG.Devices;

namespace SmartHomeHubG.Commands;

public class SetTemperatureCommand : ICommand
{
    private readonly Thermostat _thermostat;
    private readonly int _temperature;

    public SetTemperatureCommand(Thermostat thermostat, int temperature)
    {
        _thermostat = thermostat;
        _temperature = temperature;
    }

    public string Description => $"Set thermostat '{_thermostat.Name}' to {_temperature}°C";

    public int Temperature => _temperature;

    public void Execute() => _thermostat.SetTemperature(_temperature);
}

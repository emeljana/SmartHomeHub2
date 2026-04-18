using SmartHomeHubG.Core;
using SmartHomeHubG.Devices;

namespace SmartHomeHubG.Commands;

public class TurnOnLampCommand : ICommand
{
    private readonly Lamp _lamp;

    public TurnOnLampCommand(Lamp lamp)
    {
        _lamp = lamp;
    }

    public string Description => $"Turn on lamp '{_lamp.Name}'";

    public void Execute() => _lamp.TurnOn();
}

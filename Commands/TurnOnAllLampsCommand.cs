using SmartHomeHubG.Core;
using SmartHomeHubG.Devices;

namespace SmartHomeHubG.Commands;

public class TurnOnAllLampsCommand : ICommand
{
    private readonly IEnumerable<Lamp> _lamps;

    public TurnOnAllLampsCommand(IEnumerable<Lamp> lamps)
    {
        _lamps = lamps;
    }

    public string Description => "Turn on all lamps";

    public void Execute()
    {
        foreach (var lamp in _lamps)
        {
            lamp.TurnOn();
        }
    }
}

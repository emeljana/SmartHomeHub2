using SmartHomeHubG.Commands;
using SmartHomeHubG.Core;
using SmartHomeHubG.Devices;
using SmartHomeHubG.Services;

namespace SmartHomeHubG.Facade;

public class SmartHomeFacade
{
    private readonly List<IDevice> _devices = new();
    private readonly CommandInvoker _invoker = new();
    private IModeStrategy _mode;

    public SmartHomeFacade(IModeStrategy mode)
    {
        _mode = mode;
    }

    public void AddDevice(IDevice device)
    {
        _devices.Add(device);
        Logger.Instance.Log($"Device added: {device.Name}");
    }

    public void SetMode(IModeStrategy mode)
    {
        _mode = mode;
        Logger.Instance.Log($"Mode changed to {_mode.Name}");
        Console.WriteLine($"[Facade] Active mode: {_mode.Name} ({_mode.GetRuleDescription()})");
    }

    public void RunCommand(ICommand command)
    {
        if (!IsAllowed(command))
        {
            Console.WriteLine($"[Facade] Command blocked by {_mode.Name}: {command.Description}");
            return;
        }

        _invoker.AddToQueue(command);
        _invoker.ExecuteQueue();
    }

    public void MorningRoutine()
    {
        Console.WriteLine("\n[Facade] Running MorningRoutine...");

        foreach (var lamp in _devices.OfType<Lamp>())
        {
            RunCommand(new TurnOnLampCommand(lamp));
        }

        var thermostat = _devices.OfType<Thermostat>().FirstOrDefault();
        if (thermostat is not null)
        {
            RunCommand(new SetTemperatureCommand(thermostat, 21));
        }

        var door = _devices.OfType<DoorLock>().FirstOrDefault();
        if (door is not null)
        {
            RunCommand(new LockDoorCommand(door));
        }
    }

    public void ReplayLastFiveCommands() => _invoker.ReplayLastFive();

    public void ShowAllStatuses()
    {
        Console.WriteLine("\n[Facade] Device statuses:");
        foreach (var device in _devices)
        {
            Console.WriteLine($"- {device.GetStatus()}");
        }
    }

    private bool IsAllowed(ICommand command)
    {
        return command switch
        {
            SetTemperatureCommand tempCmd => _mode.CanExecute("SetTemperature", tempCmd.Temperature),
            TurnOnAllLampsCommand => _mode.CanExecute("TurnOnAllLamps"),
            TurnOnLampCommand => _mode.CanExecute("TurnOnLamp"),
            LockDoorCommand => _mode.CanExecute("LockDoor"),
            _ => true
        };
    }
}

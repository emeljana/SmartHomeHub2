using SmartHomeHubG.Core;
using SmartHomeHubG.Devices;

namespace SmartHomeHubG.Commands;

public class LockDoorCommand : ICommand
{
    private readonly DoorLock _doorLock;

    public LockDoorCommand(DoorLock doorLock)
    {
        _doorLock = doorLock;
    }

    public string Description => $"Lock door '{_doorLock.Name}'";

    public void Execute() => _doorLock.Lock();
}

using SmartHomeHubG.Commands;
using SmartHomeHubG.Devices;
using SmartHomeHubG.Facade;
using SmartHomeHubG.Modes;
using SmartHomeHubG.Observers;
using SmartHomeHubG.Services;

namespace SmartHomeHubG;

internal class Program
{
    private static void Main(string[] args)
    {
        var livingRoomLamp = new Lamp("Living Room Lamp");
        var kitchenLamp = new Lamp("Kitchen Lamp");
        var thermostat = new Thermostat("Hall Thermostat");
        var frontDoor = new DoorLock("Front Door");

        var dashboard = new DashboardObserver();
        var loggerObserver = new LoggerObserver();
        var auditObserver = new AuditObserver();

        foreach (var device in new object[] { livingRoomLamp, kitchenLamp, thermostat, frontDoor })
        {
            if (device is SmartDevice smartDevice)
            {
                smartDevice.AddObserver(dashboard);
                smartDevice.AddObserver(loggerObserver);
                smartDevice.AddObserver(auditObserver);
            }
        }

        var hub = new SmartHomeFacade(new NormalMode());
        hub.AddDevice(livingRoomLamp);
        hub.AddDevice(kitchenLamp);
        hub.AddDevice(thermostat);
        hub.AddDevice(frontDoor);

        Console.WriteLine("=== SMART HOME HUB DEMO ===\n");

        Console.WriteLine("1. Normal mode: run single commands");
        hub.RunCommand(new TurnOnLampCommand(livingRoomLamp));
        hub.RunCommand(new SetTemperatureCommand(thermostat, 24));
        hub.RunCommand(new LockDoorCommand(frontDoor));

        Console.WriteLine("\n2. Switch to Eco mode and test rules");
        hub.SetMode(new EcoMode());
        hub.RunCommand(new SetTemperatureCommand(thermostat, 25));
        hub.RunCommand(new TurnOnAllLampsCommand(new[] { livingRoomLamp, kitchenLamp }));
        hub.RunCommand(new SetTemperatureCommand(thermostat, 22));

        Console.WriteLine("\n3. Switch to Party mode and allow batch lamp command");
        hub.SetMode(new PartyMode());
        hub.RunCommand(new TurnOnAllLampsCommand(new[] { livingRoomLamp, kitchenLamp }));

        Console.WriteLine("\n4. Run a routine through the facade");
        hub.MorningRoutine();

        Console.WriteLine("\n5. Replay the last five commands");
        hub.ReplayLastFiveCommands();

        Console.WriteLine("\n6. Show statuses");
        hub.ShowAllStatuses();

        Console.WriteLine("\n7. Prove Singleton");
        var logger1 = Logger.Instance;
        var logger2 = Logger.Instance;
        Console.WriteLine($"Logger instances are same object: {ReferenceEquals(logger1, logger2)}");
    }
}

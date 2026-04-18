using SmartHomeHubG.Core;

namespace SmartHomeHubG.Modes;

public class EcoMode : IModeStrategy
{
    public string Name => "Eco Mode";

    public bool CanExecute(string commandType, object? value = null)
    {
        if (commandType == "TurnOnAllLamps") return false;

        if (commandType == "SetTemperature" && value is int temp)
        {
            return temp <= 22;
        }

        return true;
    }

    public string GetRuleDescription() => "Blocks TurnOnAllLamps and temperatures above 22°C.";
}

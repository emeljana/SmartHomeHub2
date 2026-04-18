using SmartHomeHubG.Core;

namespace SmartHomeHubG.Modes;

public class NormalMode : IModeStrategy
{
    public string Name => "Normal Mode";

    public bool CanExecute(string commandType, object? value = null) => true;

    public string GetRuleDescription() => "All commands are allowed.";
}

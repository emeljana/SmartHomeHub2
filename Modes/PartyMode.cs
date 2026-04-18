using SmartHomeHubG.Core;

namespace SmartHomeHubG.Modes;

public class PartyMode : IModeStrategy
{
    public string Name => "Party Mode";

    public bool CanExecute(string commandType, object? value = null) => true;

    public string GetRuleDescription() => "Allows all commands and is ideal for batch lamp actions.";
}

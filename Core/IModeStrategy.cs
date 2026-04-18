namespace SmartHomeHubG.Core;

public interface IModeStrategy
{
    string Name { get; }
    bool CanExecute(string commandType, object? value = null);
    string GetRuleDescription();
}

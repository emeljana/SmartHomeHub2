namespace SmartHomeHubG.Core;

public interface ICommand
{
    string Description { get; }
    void Execute();
}

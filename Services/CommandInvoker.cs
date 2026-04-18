using SmartHomeHubG.Core;

namespace SmartHomeHubG.Services;

public class CommandInvoker
{
    private readonly Queue<ICommand> _queue = new();
    private readonly List<ICommand> _history = new();

    public void AddToQueue(ICommand command)
    {
        _queue.Enqueue(command);
        Logger.Instance.Log($"Queued command: {command.Description}");
    }

    public void ExecuteQueue()
    {
        while (_queue.Count > 0)
        {
            var command = _queue.Dequeue();
            Logger.Instance.Log($"Executing command: {command.Description}");
            command.Execute();
            _history.Add(command);
        }
    }

    public void ReplayLastFive()
    {
        var commands = _history.TakeLast(5).ToList();
        Logger.Instance.Log($"Replaying {commands.Count} command(s)");

        foreach (var command in commands)
        {
            Logger.Instance.Log($"Replay: {command.Description}");
            command.Execute();
        }
    }
}

namespace SmartHomeHubG.Services;

public sealed class Logger
{
    private static readonly Logger _instance = new();
    public static Logger Instance => _instance;

    private Logger() { }

    public void Log(string message)
    {
        Console.WriteLine($"[Logger] {message}");
    }
}

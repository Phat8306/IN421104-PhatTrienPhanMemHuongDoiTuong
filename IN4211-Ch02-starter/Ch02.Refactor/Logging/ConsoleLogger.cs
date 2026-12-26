namespace EduHub.Ch02.Logging;

/// <summary>Writes application log messages to the console.</summary>
public sealed class ConsoleLogger : IAppLogger
{
    /// <inheritdoc />
    public void Info(string message)
    {
        ArgumentNullException.ThrowIfNull(message);
        Console.WriteLine($"[LOG] {message}");
    }
}

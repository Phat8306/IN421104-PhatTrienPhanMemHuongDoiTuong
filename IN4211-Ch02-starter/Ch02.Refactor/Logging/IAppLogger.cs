namespace EduHub.Ch02.Logging;

/// <summary>Writes application log messages.</summary>
public interface IAppLogger
{
    /// <summary>Writes an informational message.</summary>
    /// <param name="message">The message to log.</param>
    void Info(string message);
}

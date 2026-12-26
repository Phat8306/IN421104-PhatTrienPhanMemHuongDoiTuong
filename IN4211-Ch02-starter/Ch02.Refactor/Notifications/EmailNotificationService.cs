namespace EduHub.Ch02.Notifications;

/// <summary>Sends notifications through the email channel.</summary>
public sealed class EmailNotificationService : INotificationService
{
    /// <inheritdoc />
    public void Send(string to, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(to);
        ArgumentNullException.ThrowIfNull(message);
        Console.WriteLine($"[EMAIL] to {to}: {message}");
    }
}

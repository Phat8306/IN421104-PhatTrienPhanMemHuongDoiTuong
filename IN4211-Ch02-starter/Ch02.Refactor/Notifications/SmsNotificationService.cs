namespace EduHub.Ch02.Notifications;

/// <summary>Sends notifications through the SMS channel.</summary>
public sealed class SmsNotificationService : INotificationService
{
    /// <inheritdoc />
    public void Send(string to, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(to);
        ArgumentNullException.ThrowIfNull(message);
        Console.WriteLine($"[SMS] to {to}: {message}");
    }
}

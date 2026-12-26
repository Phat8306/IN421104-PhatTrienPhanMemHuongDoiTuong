namespace EduHub.Ch02.Notifications;

/// <summary>Sends notifications through the Slack channel.</summary>
public sealed class SlackNotificationService : INotificationService
{
    /// <inheritdoc />
    public void Send(string to, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(to);
        ArgumentNullException.ThrowIfNull(message);
        Console.WriteLine($"[SLACK] to {to}: {message}");
    }
}

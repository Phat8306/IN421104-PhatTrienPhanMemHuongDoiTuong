namespace EduHub.Ch02.Notifications;

/// <summary>Sends a notification to a recipient.</summary>
public interface INotificationService
{
    /// <summary>Sends a message to the specified recipient.</summary>
    /// <param name="to">The notification recipient.</param>
    /// <param name="message">The message to send.</param>
    void Send(string to, string message);
}

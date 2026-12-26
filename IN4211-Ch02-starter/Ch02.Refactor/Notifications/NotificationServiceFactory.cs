namespace EduHub.Ch02.Notifications;

/// <summary>Creates notification service implementations for supported channels.</summary>
public sealed class NotificationServiceFactory : INotificationServiceFactory
{
    /// <inheritdoc />
    public INotificationService Create(NotificationChannel channel) =>
        channel switch
        {
            NotificationChannel.Email => new EmailNotificationService(),
            NotificationChannel.Sms => new SmsNotificationService(),
            NotificationChannel.Slack => new SlackNotificationService(),
            _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "Unsupported notification channel.")
        };
}

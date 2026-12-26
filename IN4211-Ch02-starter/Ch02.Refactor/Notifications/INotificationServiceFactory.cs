namespace EduHub.Ch02.Notifications;

/// <summary>Creates notification services for a delivery channel.</summary>
public interface INotificationServiceFactory
{
    /// <summary>Creates a notification service for the specified channel.</summary>
    /// <param name="channel">The channel to use.</param>
    /// <returns>The corresponding notification service.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The channel is not supported.</exception>
    INotificationService Create(NotificationChannel channel);
}

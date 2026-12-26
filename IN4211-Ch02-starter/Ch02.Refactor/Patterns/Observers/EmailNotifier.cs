using EduHub.Ch02.Domain;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Patterns.Observers;

/// <summary>Emails club members when an event is created.</summary>
public sealed class EmailNotifier : IEventObserver
{
    private readonly IMemberRepository _memberRepository;
    private readonly INotificationService _notifications;

    /// <summary>Creates an email notifier with member and notification dependencies.</summary>
    public EmailNotifier(IMemberRepository memberRepository, INotificationService notifications)
    {
        _memberRepository = memberRepository ?? throw new ArgumentNullException(nameof(memberRepository));
        _notifications = notifications ?? throw new ArgumentNullException(nameof(notifications));
    }

    /// <inheritdoc />
    public void OnEventCreated(Event ev, Club club)
    {
        ArgumentNullException.ThrowIfNull(ev);
        ArgumentNullException.ThrowIfNull(club);

        foreach (var member in _memberRepository.GetByClubId(club.Id))
        {
            _notifications.Send(member.Email, $"New event '{ev.Title}' at {club.Name}");
        }
    }
}

using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

/// <summary>Coordinates event creation, registration, and check-in.</summary>
public sealed class EventService
{
    private readonly IClubRepository _clubRepository;
    private readonly IMemberRepository _memberRepository;
    private readonly IEventRepository _eventRepository;
    private readonly IAppLogger _logger;
    private readonly INotificationService _notifications;

    /// <summary>Creates an event service with its required dependencies.</summary>
    public EventService(
        IClubRepository clubRepository,
        IMemberRepository memberRepository,
        IEventRepository eventRepository,
        IAppLogger logger,
        INotificationService notifications)
    {
        _clubRepository = clubRepository ?? throw new ArgumentNullException(nameof(clubRepository));
        _memberRepository = memberRepository ?? throw new ArgumentNullException(nameof(memberRepository));
        _eventRepository = eventRepository ?? throw new ArgumentNullException(nameof(eventRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _notifications = notifications ?? throw new ArgumentNullException(nameof(notifications));
    }

    /// <summary>Creates an event for a club and notifies its members.</summary>
    public Event CreateEvent(Guid clubId, string title, DateTime date)
    {
        var club = _clubRepository.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found");

        var createdEvent = new Event
        {
            Id = Guid.NewGuid(),
            ClubId = clubId,
            Title = title,
            Date = date
        };
        _eventRepository.Add(createdEvent);
        _logger.Info($"Event created: {title}");

        foreach (var member in _memberRepository.GetByClubId(clubId))
        {
            _notifications.Send(member.Email, $"New event '{title}' at {club.Name}");
        }

        return createdEvent;
    }

    /// <summary>Registers a member for an event.</summary>
    /// <returns><see langword="true"/> if registered, or <see langword="false"/> if already registered.</returns>
    public bool Register(Guid eventId, Guid memberId)
    {
        var existingEvent = _eventRepository.GetById(eventId)
            ?? throw new InvalidOperationException("Event not found");

        return existingEvent.Register(memberId);
    }

    /// <summary>Checks in a registered member for an event.</summary>
    public void CheckIn(Guid eventId, Guid memberId)
    {
        var existingEvent = _eventRepository.GetById(eventId)
            ?? throw new InvalidOperationException("Event not found");

        existingEvent.CheckIn(memberId);
        _logger.Info($"Member {memberId} checked in to event {eventId}");
    }
}

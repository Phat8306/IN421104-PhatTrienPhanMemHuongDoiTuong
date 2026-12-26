using EduHub.Ch02.Domain;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

/// <summary>Coordinates event creation, registration, and check-in.</summary>
public sealed class EventService
{
    private readonly IClubRepository _clubRepository;
    private readonly IEventRepository _eventRepository;
    private readonly List<IEventObserver> _observers = [];

    /// <summary>Creates an event service with its required dependencies.</summary>
    public EventService(
        IClubRepository clubRepository,
        IEventRepository eventRepository)
    {
        _clubRepository = clubRepository ?? throw new ArgumentNullException(nameof(clubRepository));
        _eventRepository = eventRepository ?? throw new ArgumentNullException(nameof(eventRepository));
    }

    /// <summary>Registers an observer to receive event creation notifications.</summary>
    public void Subscribe(IEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        _observers.Add(observer);
    }

    /// <summary>Unregisters an observer.</summary>
    /// <returns><see langword="true"/> if the observer was registered.</returns>
    public bool Unsubscribe(IEventObserver observer)
    {
        ArgumentNullException.ThrowIfNull(observer);
        return _observers.Remove(observer);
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

        foreach (var observer in _observers.ToArray())
        {
            observer.OnEventCreated(createdEvent, club);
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
    }
}

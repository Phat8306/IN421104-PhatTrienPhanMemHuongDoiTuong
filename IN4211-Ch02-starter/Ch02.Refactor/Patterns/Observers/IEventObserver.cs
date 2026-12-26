using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Patterns.Observers;

/// <summary>Receives notifications when an event is created.</summary>
public interface IEventObserver
{
    /// <summary>Handles a newly created event for a club.</summary>
    /// <param name="ev">The event that was created.</param>
    /// <param name="club">The club organizing the event.</param>
    void OnEventCreated(Event ev, Club club);
}

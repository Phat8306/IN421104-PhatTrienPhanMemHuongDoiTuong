using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>Stores and retrieves events.</summary>
public interface IEventRepository
{
    /// <summary>Adds an event to the repository.</summary>
    /// <param name="event">The event to add.</param>
    void Add(Event @event);

    /// <summary>Finds an event by its identifier.</summary>
    /// <param name="id">The event identifier.</param>
    /// <returns>The matching event, or <see langword="null"/> if it was not found.</returns>
    Event? GetById(Guid id);
}

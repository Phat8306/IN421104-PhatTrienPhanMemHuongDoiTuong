using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>Stores events in memory for the lifetime of the application.</summary>
public sealed class InMemoryEventRepository : IEventRepository
{
    private readonly List<Event> _events = [];

    /// <inheritdoc />
    public void Add(Event @event)
    {
        ArgumentNullException.ThrowIfNull(@event);
        _events.Add(@event);
    }

    /// <inheritdoc />
    public Event? GetById(Guid id) => _events.FirstOrDefault(@event => @event.Id == id);
}

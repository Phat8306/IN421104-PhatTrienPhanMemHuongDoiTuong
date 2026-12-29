namespace EduHub.Ch01.Domain;

/// <summary>Sự kiện do câu lạc bộ tổ chức.</summary>
public class Event
{
    private Event(Guid clubId, string title, DateTime date, int capacity, bool isOnline)
    {
        Id = Guid.NewGuid();
        ClubId = clubId;
        Title = title;
        Date = date;
        Capacity = capacity;
        IsOnline = isOnline;
    }

    /// <summary>Gets the event's unique identifier.</summary>
    public Guid Id { get; private set; }

    /// <summary>Gets the identifier of the club organizing the event.</summary>
    public Guid ClubId { get; private set; }

    /// <summary>Gets the event's title.</summary>
    public string Title { get; private set; }

    /// <summary>Gets the event's scheduled date and time.</summary>
    public DateTime Date { get; private set; }

    /// <summary>Gets the event's registration capacity.</summary>
    public int Capacity { get; private set; }

    /// <summary>Gets a value indicating whether the event is online.</summary>
    public bool IsOnline { get; private set; }

    /// <summary>Creates an event after validating its club, title, and capacity.</summary>
    /// <param name="clubId">The identifier of the organizing club.</param>
    /// <param name="title">The event's title.</param>
    /// <param name="date">The event's scheduled date and time.</param>
    /// <param name="capacity">The maximum number of registrations.</param>
    /// <param name="isOnline">Whether the event is online.</param>
    /// <returns>The newly created event.</returns>
    /// <exception cref="ArgumentException">The club identifier or title is invalid.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="capacity"/> is not positive.</exception>
    public static Event Create(Guid clubId, string title, DateTime date, int capacity, bool isOnline = false)
    {
        if (clubId == Guid.Empty)
        {
            throw new ArgumentException("Club identifier cannot be empty.", nameof(clubId));
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty.", nameof(title));
        }

        if (date == default)
        {
            throw new ArgumentException("Date must be specified.", nameof(date));
        }

        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity), "Capacity must be greater than zero.");
        }

        return new Event(clubId, title.Trim(), date, capacity, isOnline);
    }

    /// <summary>Indicates whether another registration can be accepted.</summary>
    /// <param name="registeredCount">The number of registrations already accepted.</param>
    /// <returns><see langword="true"/> if the event has room; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="registeredCount"/> is negative.</exception>
    public bool HasCapacity(int registeredCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(registeredCount);
        return registeredCount < Capacity;
    }
}

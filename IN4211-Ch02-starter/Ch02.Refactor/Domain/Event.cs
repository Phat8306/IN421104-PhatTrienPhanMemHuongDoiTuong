namespace EduHub.Ch02.Domain;

/// <summary>Sự kiện của CLB, kèm danh sách đăng ký và check-in.</summary>
public class Event
{
    public Guid Id { get; set; }
    public Guid ClubId { get; set; }
    public required string Title { get; set; }
    public DateTime Date { get; set; }

    public HashSet<Guid> RegisteredMemberIds { get; } = new();
    public HashSet<Guid> CheckedInMemberIds { get; } = new();

    /// <summary>Registers a member for the event.</summary>
    /// <param name="memberId">The identifier of the member to register.</param>
    /// <returns><see langword="true"/> if newly registered, or <see langword="false"/> if already registered.</returns>
    public bool Register(Guid memberId)
    {
        return RegisteredMemberIds.Add(memberId);
    }

    /// <summary>Checks in a member who has already registered for the event.</summary>
    /// <param name="memberId">The identifier of the member to check in.</param>
    /// <exception cref="InvalidOperationException">Thrown when the member has not registered for the event.</exception>
    public void CheckIn(Guid memberId)
    {
        if (!RegisteredMemberIds.Contains(memberId))
            throw new InvalidOperationException("Member must register before checking in.");

        CheckedInMemberIds.Add(memberId);
    }
}

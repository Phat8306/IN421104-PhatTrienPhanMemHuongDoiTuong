namespace EduHub.Ch01.Domain;

/// <summary>Contains the supported registration status values.</summary>
public static class RegistrationStatus
{
    /// <summary>The registration is awaiting confirmation.</summary>
    public const string Pending = "Pending";

    /// <summary>The registration is confirmed.</summary>
    public const string Confirmed = "Confirmed";

    /// <summary>The registration has been cancelled.</summary>
    public const string Cancelled = "Cancelled";
}

/// <summary>Phiếu đăng ký của Member cho Event (bảng nối M:N).</summary>
public class Registration
{
    private bool _hasCheckIn;

    private Registration(Guid memberId, Guid eventId)
    {
        Id = Guid.NewGuid();
        MemberId = memberId;
        EventId = eventId;
        RegisteredAt = DateTime.UtcNow;
        Status = RegistrationStatus.Pending;
    }

    /// <summary>Gets the registration's unique identifier.</summary>
    public Guid Id { get; private set; }

    /// <summary>Gets the identifier of the registered member.</summary>
    public Guid MemberId { get; private set; }

    /// <summary>Gets the identifier of the event.</summary>
    public Guid EventId { get; private set; }

    /// <summary>Gets the time the registration was created.</summary>
    public DateTime RegisteredAt { get; private set; }

    /// <summary>Gets the current registration status.</summary>
    public string Status { get; private set; }

    /// <summary>Creates a pending registration for a member and event.</summary>
    /// <param name="memberId">The identifier of the member.</param>
    /// <param name="eventId">The identifier of the event.</param>
    /// <returns>The newly created pending registration.</returns>
    /// <exception cref="ArgumentException">Either identifier is empty.</exception>
    public static Registration Create(Guid memberId, Guid eventId)
    {
        if (memberId == Guid.Empty)
        {
            throw new ArgumentException("Member identifier cannot be empty.", nameof(memberId));
        }

        if (eventId == Guid.Empty)
        {
            throw new ArgumentException("Event identifier cannot be empty.", nameof(eventId));
        }

        return new Registration(memberId, eventId);
    }

    /// <summary>Confirms a pending registration.</summary>
    /// <exception cref="InvalidOperationException">The registration is not pending.</exception>
    public void Confirm()
    {
        if (Status != RegistrationStatus.Pending)
        {
            throw new InvalidOperationException("Only a pending registration can be confirmed.");
        }

        Status = RegistrationStatus.Confirmed;
    }

    internal void MarkCheckedIn()
    {
        if (Status != RegistrationStatus.Confirmed)
        {
            throw new InvalidOperationException("Only a confirmed registration can check in.");
        }

        if (_hasCheckIn)
        {
            throw new InvalidOperationException("The registration already has a check-in.");
        }

        _hasCheckIn = true;
    }

    /// <summary>Cancels a pending or confirmed registration.</summary>
    /// <exception cref="InvalidOperationException">The registration is already cancelled.</exception>
    public void Cancel()
    {
        if (Status == RegistrationStatus.Cancelled)
        {
            throw new InvalidOperationException("The registration is already cancelled.");
        }

        Status = RegistrationStatus.Cancelled;
    }
}

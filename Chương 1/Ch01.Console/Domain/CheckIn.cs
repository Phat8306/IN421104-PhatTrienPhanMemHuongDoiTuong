namespace EduHub.Ch01.Domain;

/// <summary>Contains the supported check-in methods.</summary>
public static class CheckInMethods
{
    /// <summary>Check-in was recorded manually.</summary>
    public const string Manual = "Manual";

    /// <summary>Check-in was recorded by scanning a QR code.</summary>
    public const string QrCode = "QrCode";
}

/// <summary>Ghi nhận sự hiện diện thực tế của một Registration (quan hệ 1–1).</summary>
public class CheckIn
{
    private CheckIn(Guid registrationId, string method)
    {
        Id = Guid.NewGuid();
        RegistrationId = registrationId;
        CheckedInAt = DateTime.UtcNow;
        Method = method;
    }

    /// <summary>Gets the check-in's unique identifier.</summary>
    public Guid Id { get; private set; }

    /// <summary>Gets the identifier of the associated registration.</summary>
    public Guid RegistrationId { get; private set; }

    /// <summary>Gets the time the check-in was recorded.</summary>
    public DateTime CheckedInAt { get; private set; }

    /// <summary>Gets the method used to record the check-in.</summary>
    public string Method { get; private set; }

    /// <summary>Creates a check-in for a confirmed registration.</summary>
    /// <param name="registration">The registration being checked in.</param>
    /// <param name="method">The method used to check in.</param>
    /// <returns>The newly created check-in.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="registration"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="method"/> is not supported.</exception>
    /// <exception cref="InvalidOperationException">The registration is not confirmed or already has a check-in.</exception>
    public static CheckIn Create(Registration registration, string method)
    {
        ArgumentNullException.ThrowIfNull(registration);

        if (method != CheckInMethods.Manual && method != CheckInMethods.QrCode)
        {
            throw new ArgumentException("Check-in method is not supported.", nameof(method));
        }

        registration.MarkCheckedIn();
        return new CheckIn(registration.Id, method);
    }

    /// <summary>Returns a human-readable summary of this check-in.</summary>
    /// <returns>A string describing the registration, time, and method.</returns>
    public string Summary() => $"Registration {RegistrationId} checked in at {CheckedInAt:O} via {Method}.";
}

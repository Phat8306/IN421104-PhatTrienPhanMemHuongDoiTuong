namespace EduHub.Ch01.Domain;

/// <summary>Thành viên sinh viên của câu lạc bộ.</summary>
public class Member
{
    private Member(string name, string email, string studentCode)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        StudentCode = studentCode;
        JoinedAt = DateTime.UtcNow;
    }

    /// <summary>Gets the member's unique identifier.</summary>
    public Guid Id { get; private set; }

    /// <summary>Gets the member's name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the member's email address.</summary>
    public string Email { get; private set; }

    /// <summary>Gets the member's student code.</summary>
    public string StudentCode { get; private set; }

    /// <summary>Gets the time the member joined the club.</summary>
    public DateTime JoinedAt { get; private set; }

    /// <summary>Creates a member after validating the supplied details.</summary>
    /// <param name="name">The member's name.</param>
    /// <param name="email">The member's email address.</param>
    /// <param name="studentCode">The member's student code.</param>
    /// <returns>The newly created member.</returns>
    /// <exception cref="ArgumentException">A required value is blank or the email has no at sign.</exception>
    public static Member Create(string name, string email, string studentCode)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new ArgumentException("Email must contain an at sign.", nameof(email));
        }

        if (string.IsNullOrWhiteSpace(studentCode))
        {
            throw new ArgumentException("Student code cannot be empty.", nameof(studentCode));
        }

        return new Member(name.Trim(), email.Trim(), studentCode.Trim());
    }

    /// <summary>Indicates whether the member's join time is not in the future.</summary>
    /// <returns><see langword="true"/> if the member is active; otherwise, <see langword="false"/>.</returns>
    public bool IsActive() => JoinedAt <= DateTime.UtcNow;

    /// <summary>Returns the member's name and student code.</summary>
    /// <returns>A display string for the member.</returns>
    public override string ToString() => $"{Name} ({StudentCode})";
}

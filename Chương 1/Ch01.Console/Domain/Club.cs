namespace EduHub.Ch01.Domain;

/// <summary>Câu lạc bộ sinh viên.</summary>
public class Club
{
    private readonly List<Member> _members = [];

    private Club(string name, string description)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>Gets the club's unique identifier.</summary>
    public Guid Id { get; private set; }

    /// <summary>Gets the club's name.</summary>
    public string Name { get; private set; }

    /// <summary>Gets the club's description.</summary>
    public string Description { get; private set; }

    /// <summary>Gets the time the club was created.</summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>Gets a read-only view of the club's members.</summary>
    public IReadOnlyList<Member> Members => _members.AsReadOnly();

    /// <summary>Creates a club after validating its name and description.</summary>
    /// <param name="name">The club's name.</param>
    /// <param name="description">The club's description.</param>
    /// <returns>The newly created club.</returns>
    /// <exception cref="ArgumentException">The name or description is blank.</exception>
    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.", nameof(name));
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Description cannot be empty.", nameof(description));
        }

        return new Club(name.Trim(), description.Trim());
    }

    /// <summary>Adds a member who is not already in the club.</summary>
    /// <param name="member">The member to add.</param>
    /// <exception cref="ArgumentNullException"><paramref name="member"/> is null.</exception>
    /// <exception cref="InvalidOperationException">The member or student code is already present.</exception>
    public void AddMember(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);

        if (_members.Any(existing =>
                existing.Id == member.Id ||
                string.Equals(existing.StudentCode, member.StudentCode, StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException("The member is already in this club.");
        }

        _members.Add(member);
    }

    /// <summary>Gets the number of members in the club.</summary>
    /// <returns>The current member count.</returns>
    public int MemberCount() => _members.Count;
}

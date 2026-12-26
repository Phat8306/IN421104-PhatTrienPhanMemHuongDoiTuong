namespace EduHub.Ch02.Domain;

/// <summary>Câu lạc bộ. Quy tắc nghiệp vụ nên nằm ở đây, không nằm trong ClubManager.</summary>
public class Club
{
    public const int MaxMembers = 50;
    public const int MaxNameLength = 100;

    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Description { get; set; }

    /// <summary>Creates a club after validating its name.</summary>
    /// <param name="name">The club name.</param>
    /// <param name="description">The club description.</param>
    /// <returns>A new club with a generated identifier.</returns>
    /// <exception cref="ArgumentException">The name is blank or exceeds <see cref="MaxNameLength"/> characters.</exception>
    public static Club Create(string name, string description)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Club name is required");
        if (name.Length > MaxNameLength)
            throw new ArgumentException("Club name too long");

        return new Club
        {
            Id = Guid.NewGuid(),
            Name = name,
            Description = description
        };
    }

    /// <summary>Indicates whether the club can accept another member.</summary>
    /// <param name="currentMemberCount">The current number of club members.</param>
    /// <returns><see langword="true"/> when the member count is below <see cref="MaxMembers"/>.</returns>
    public bool HasRoom(int currentMemberCount)
    {
        return currentMemberCount < MaxMembers;
    }
}

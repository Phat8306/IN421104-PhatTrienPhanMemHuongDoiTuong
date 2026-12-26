using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>Stores clubs in memory for the lifetime of the application.</summary>
public sealed class InMemoryClubRepository : IClubRepository
{
    private readonly List<Club> _clubs = [];

    /// <inheritdoc />
    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        _clubs.Add(club);
    }

    /// <inheritdoc />
    public IReadOnlyList<Club> GetAll() => _clubs.AsReadOnly();

    /// <inheritdoc />
    public Club? GetById(Guid id) => _clubs.FirstOrDefault(club => club.Id == id);
}

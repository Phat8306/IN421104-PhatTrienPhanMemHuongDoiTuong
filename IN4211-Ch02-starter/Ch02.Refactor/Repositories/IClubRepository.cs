using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>Stores and retrieves clubs.</summary>
public interface IClubRepository
{
    /// <summary>Adds a club to the repository.</summary>
    /// <param name="club">The club to add.</param>
    void Add(Club club);

    /// <summary>Gets a read-only list of all stored clubs.</summary>
    /// <returns>The stored clubs.</returns>
    IReadOnlyList<Club> GetAll();

    /// <summary>Finds a club by its identifier.</summary>
    /// <param name="id">The club identifier.</param>
    /// <returns>The matching club, or <see langword="null"/> if it was not found.</returns>
    Club? GetById(Guid id);
}

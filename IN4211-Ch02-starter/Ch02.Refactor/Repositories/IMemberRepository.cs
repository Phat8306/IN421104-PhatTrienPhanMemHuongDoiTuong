using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>Stores and retrieves club members.</summary>
public interface IMemberRepository
{
    /// <summary>Adds a member to the repository.</summary>
    /// <param name="member">The member to add.</param>
    void Add(Member member);

    /// <summary>Gets the members of a club.</summary>
    /// <param name="clubId">The club identifier.</param>
    /// <returns>A read-only list of members in the club.</returns>
    IReadOnlyList<Member> GetByClubId(Guid clubId);
}

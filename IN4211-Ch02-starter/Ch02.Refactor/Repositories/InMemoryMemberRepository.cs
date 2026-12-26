using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Repositories;

/// <summary>Stores members in memory for the lifetime of the application.</summary>
public sealed class InMemoryMemberRepository : IMemberRepository
{
    private readonly List<Member> _members = [];

    /// <inheritdoc />
    public void Add(Member member)
    {
        ArgumentNullException.ThrowIfNull(member);
        _members.Add(member);
    }

    /// <inheritdoc />
    public IReadOnlyList<Member> GetByClubId(Guid clubId) =>
        _members.Where(member => member.ClubId == clubId).ToArray();
}

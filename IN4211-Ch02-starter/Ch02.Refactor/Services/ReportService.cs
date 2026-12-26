using EduHub.Ch02.Repositories;
using EduHub.Ch02.Patterns.Strategies;

namespace EduHub.Ch02.Services;

/// <summary>Aggregates statistics from club data.</summary>
public sealed class ReportService
{
    private readonly IClubRepository _clubRepository;
    private readonly IMemberRepository _memberRepository;

    /// <summary>Creates a report service with its data repositories.</summary>
    public ReportService(IClubRepository clubRepository, IMemberRepository memberRepository)
    {
        _clubRepository = clubRepository ?? throw new ArgumentNullException(nameof(clubRepository));
        _memberRepository = memberRepository ?? throw new ArgumentNullException(nameof(memberRepository));
    }

    /// <summary>Gets each club's member count without formatting the report.</summary>
    public IReadOnlyList<ClubStatistics> GetClubStatistics() =>
        _clubRepository.GetAll()
            .Select(club => new ClubStatistics(
                club.Name,
                _memberRepository.GetByClubId(club.Id).Count))
            .ToArray();

    /// <summary>Aggregates club data and delegates formatting to the selected strategy.</summary>
    /// <param name="strategy">The report formatting strategy.</param>
    public void Generate(IReportStrategy strategy)
    {
        ArgumentNullException.ThrowIfNull(strategy);
        strategy.Render(GetClubStatistics());
    }
}

namespace EduHub.Ch02.Services;

/// <summary>Aggregated club membership statistics.</summary>
/// <param name="ClubName">The name of the club.</param>
/// <param name="MemberCount">The number of members in the club.</param>
public sealed record ClubStatistics(string ClubName, int MemberCount);

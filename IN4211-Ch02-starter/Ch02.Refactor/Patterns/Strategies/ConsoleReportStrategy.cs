using EduHub.Ch02.Services;

namespace EduHub.Ch02.Patterns.Strategies;

/// <summary>Renders club statistics as readable console lines.</summary>
public sealed class ConsoleReportStrategy : IReportStrategy
{
    /// <inheritdoc />
    public string Name => "Console";

    /// <inheritdoc />
    public void Render(IReadOnlyList<ClubStatistics> statistics)
    {
        ArgumentNullException.ThrowIfNull(statistics);

        foreach (var club in statistics)
        {
            Console.WriteLine($"Club: {club.ClubName} | Members: {club.MemberCount}");
        }
    }
}

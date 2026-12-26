using EduHub.Ch02.Services;

namespace EduHub.Ch02.Patterns.Strategies;

/// <summary>Formats aggregated club statistics.</summary>
public interface IReportStrategy
{
    /// <summary>Gets the strategy's display name.</summary>
    string Name { get; }

    /// <summary>Renders the supplied club statistics.</summary>
    /// <param name="statistics">The statistics to render.</param>
    void Render(IReadOnlyList<ClubStatistics> statistics);
}

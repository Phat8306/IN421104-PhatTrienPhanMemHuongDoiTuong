using EduHub.Ch02.Services;

namespace EduHub.Ch02.Patterns.Strategies;

/// <summary>Renders club statistics in CSV format.</summary>
public sealed class CsvReportStrategy : IReportStrategy
{
    /// <inheritdoc />
    public string Name => "CSV";

    /// <inheritdoc />
    public void Render(IReadOnlyList<ClubStatistics> statistics)
    {
        ArgumentNullException.ThrowIfNull(statistics);

        Console.WriteLine("ClubName,MemberCount");
        foreach (var club in statistics)
        {
            Console.WriteLine($"{EscapeCsv(club.ClubName)},{club.MemberCount}");
        }
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }

        return value;
    }
}

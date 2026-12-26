using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Repositories;

/// <summary>Decorator that logs access operations around an <see cref="IClubRepository"/>.</summary>
public sealed class LoggingClubRepository : IClubRepository
{
    private readonly IClubRepository _inner;
    private readonly IAppLogger _logger;

    /// <summary>Creates a logging decorator for the supplied club repository.</summary>
    /// <param name="inner">The underlying repository to delegate operations to.</param>
    /// <param name="logger">The logger used to record repository operations.</param>
    public LoggingClubRepository(IClubRepository inner, IAppLogger logger)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public void Add(Club club)
    {
        ArgumentNullException.ThrowIfNull(club);
        _logger.Info($"[repo] Add club: {club.Name} ({club.Id})");
        _inner.Add(club);
    }

    /// <inheritdoc />
    public IReadOnlyList<Club> GetAll()
    {
        _logger.Info("[repo] GetAll clubs");
        return _inner.GetAll();
    }

    /// <inheritdoc />
    public Club? GetById(Guid id)
    {
        _logger.Info($"[repo] GetById club: {id}");
        return _inner.GetById(id);
    }
}

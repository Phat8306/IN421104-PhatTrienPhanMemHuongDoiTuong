using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Patterns.Observers;

/// <summary>Logs newly created events.</summary>
public sealed class LogNotifier : IEventObserver
{
    private readonly IAppLogger _logger;

    /// <summary>Creates a notifier that writes through the supplied logger.</summary>
    public LogNotifier(IAppLogger logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <inheritdoc />
    public void OnEventCreated(Event ev, Club club)
    {
        ArgumentNullException.ThrowIfNull(ev);
        ArgumentNullException.ThrowIfNull(club);
        _logger.Info($"Event created: {ev.Title}");
    }
}

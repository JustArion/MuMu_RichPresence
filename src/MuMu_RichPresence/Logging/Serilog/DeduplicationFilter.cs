using Serilog.Core;
using Serilog.Events;

namespace Dawn.MuMu.RichPresence.Logging.Serilog;

//                                                              Only deduplicate warnings and errors
public class DeduplicationFilter(TimeSpan window, LogEventLevel deduplicationLevel = LogEventLevel.Warning) : ILogEventFilter
{
    private string? _lastMessage;
    private DateTime _lastLogged = DateTime.MinValue;

    public bool IsEnabled(LogEvent logEvent)
    {
        if (logEvent.Level < deduplicationLevel)
            return true;

        var msg = logEvent.RenderMessage();
        var now = DateTime.UtcNow;
        if (msg == _lastMessage && now - _lastLogged < window)
            return false;
        _lastMessage = msg;
        _lastLogged = now;
        return true;
    }
}

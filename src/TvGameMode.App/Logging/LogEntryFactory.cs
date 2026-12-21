using Serilog.Events;
using Serilog.Formatting.Display;
using TvGameMode.Core.Logging;

namespace TvGameMode.App.Logging;

public static class LogEntryFactory
{
    private static readonly MessageTemplateTextFormatter MessageFormatter = new("{Message:lj}");

    public static LogEntry From(LogEvent logEvent) =>
        new(logEvent.Timestamp, SeverityOf(logEvent), RenderMessage(logEvent));

    private static LogSeverity SeverityOf(LogEvent logEvent) =>
        logEvent.Level switch
        {
            LogEventLevel.Warning => LogSeverity.Warn,
            LogEventLevel.Error or LogEventLevel.Fatal => LogSeverity.Err,
            _ => IsSuccess(logEvent) ? LogSeverity.Ok : LogSeverity.Info,
        };

    private static bool IsSuccess(LogEvent logEvent) =>
        logEvent.Properties.TryGetValue(LogOutcome.PropertyName, out var value)
        && value is ScalarValue { Value: LogOutcome.Success };

    private static string RenderMessage(LogEvent logEvent)
    {
        using var writer = new StringWriter();
        MessageFormatter.Format(logEvent, writer);
        return writer.ToString();
    }
}

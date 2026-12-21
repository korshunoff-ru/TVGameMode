using System.Globalization;
using Serilog.Events;
using Serilog.Formatting;

namespace TvGameMode.App.Logging;

public sealed class LogLineFormatter : ITextFormatter
{
    private const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

    public void Format(LogEvent logEvent, TextWriter output)
    {
        var entry = LogEntryFactory.From(logEvent);
        var date = entry.Timestamp.ToString(DateTimeFormat, CultureInfo.InvariantCulture);
        output.WriteLine($"{date} [{entry.SeverityText}] {entry.Message}");
        if (logEvent.Exception is not null)
            output.WriteLine(logEvent.Exception);
    }
}

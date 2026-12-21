using System.Globalization;

namespace TvGameMode.App.Logging;

public sealed record LogEntry(DateTimeOffset Timestamp, LogSeverity Severity, string Message)
{
    private const string TimeFormat = "HH:mm:ss";

    public string TimeText => Timestamp.ToString(TimeFormat, CultureInfo.InvariantCulture);

    public string SeverityText => Severity.ToString().ToUpperInvariant();

    public override string ToString() => $"[{TimeText}] [{SeverityText}] {Message}";
}

using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using TvGameMode.App.Logging;

namespace TvGameMode.App.Views;

public static class LogLineBuilder
{
    private const double LineSpacing = 6;

    public static Paragraph Build(LogEntry entry) =>
        new Paragraph
        {
            Margin = new Thickness(0, 0, 0, LineSpacing),
            Inlines =
            {
                new Run($"[{entry.TimeText}] ") { Foreground = BrushOf("TextSubtleBrush") },
                new Run($"[{entry.SeverityText}]") { Foreground = SeverityBrush(entry.Severity), FontWeight = FontWeights.SemiBold },
                new Run($" {entry.Message}"),
            },
        };

    private static Brush SeverityBrush(LogSeverity severity) =>
        BrushOf(severity switch
        {
            LogSeverity.Ok => "SuccessBrush",
            LogSeverity.Warn => "WarningBrush",
            LogSeverity.Err => "DangerBrush",
            _ => "LogInfoBrush",
        });

    private static Brush BrushOf(string key) => (Brush)Application.Current.FindResource(key);
}

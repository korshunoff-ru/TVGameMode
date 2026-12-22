using TvGameMode.Core.Steam;

namespace TvGameMode.Platform.Steam;

internal static class StreamingLogParser
{
    private const string StartMarker = "] Streaming started to ";
    private const string EndMarker = "] Restoring default audio device";

    public static StreamSnapshot Parse(IEnumerable<string> lines)
    {
        var snapshot = new StreamSnapshot(null, false);
        foreach (var line in lines)
        {
            var start = line.IndexOf(StartMarker, StringComparison.Ordinal);
            if (start >= 0)
                snapshot = new StreamSnapshot(line[..start], true);
            else if (line.Contains(EndMarker, StringComparison.Ordinal))
                snapshot = snapshot with { IsStreaming = false };
        }

        return snapshot;
    }
}

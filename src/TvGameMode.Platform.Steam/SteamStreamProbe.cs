using TvGameMode.Core.Ports;
using TvGameMode.Core.Steam;

namespace TvGameMode.Platform.Steam;

internal sealed class SteamStreamProbe : ISteamStreamProbe
{
    private const string LogsFolder = "logs";
    private const string CurrentLog = "streaming_log.txt";
    private const string PreviousLog = "streaming_log.previous.txt";

    public Task<StreamSnapshot?> ReadAsync(CancellationToken cancellationToken) => Task.Run(Read, cancellationToken);

    private static StreamSnapshot? Read()
    {
        if (Path.GetDirectoryName(SteamExecutable.Resolve(null)) is not { } root)
            return null;

        var logs = Path.Combine(root, LogsFolder);
        try
        {
            var current = StreamingLogParser.Parse(ReadLines(Path.Combine(logs, CurrentLog)));
            return current.SessionId is not null
                ? current
                : StreamingLogParser.Parse(ReadLines(Path.Combine(logs, PreviousLog)).Concat(ReadLines(Path.Combine(logs, CurrentLog))));
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }

    private static IEnumerable<string> ReadLines(string path)
    {
        if (!File.Exists(path))
            yield break;

        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var reader = new StreamReader(stream);
        while (reader.ReadLine() is { } line)
            yield return line;
    }
}

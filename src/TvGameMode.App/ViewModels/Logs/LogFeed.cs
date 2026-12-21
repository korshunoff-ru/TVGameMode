using System.Collections.ObjectModel;
using TvGameMode.App.Infrastructure;
using TvGameMode.App.Logging;

namespace TvGameMode.App.ViewModels.Logs;

public sealed class LogFeed
{
    private readonly LogBuffer _buffer;
    private readonly IUiContext _ui;

    public LogFeed(LogBuffer buffer, IUiContext ui)
    {
        _buffer = buffer;
        _ui = ui;
        Entries = [.. buffer.Snapshot()];
        buffer.Appended += (_, entry) => _ui.Post(() => Append(entry));
        buffer.Cleared += (_, _) => _ui.Post(Entries.Clear);
    }

    public ObservableCollection<LogEntry> Entries { get; }

    public void Clear() => _buffer.Clear();

    private void Append(LogEntry entry)
    {
        Entries.Add(entry);
        while (Entries.Count > LogBuffer.Capacity)
            Entries.RemoveAt(0);
    }
}

using Serilog.Core;
using Serilog.Events;

namespace TvGameMode.App.Logging;

public sealed class LogBuffer : ILogEventSink
{
    public const int Capacity = 500;

    private readonly object _gate = new();
    private readonly Queue<LogEntry> _entries = new();

    public event EventHandler<LogEntry>? Appended;

    public event EventHandler? Cleared;

    public IReadOnlyList<LogEntry> Snapshot()
    {
        lock (_gate)
            return [.. _entries];
    }

    public void Emit(LogEvent logEvent)
    {
        var entry = LogEntryFactory.From(logEvent);
        lock (_gate)
        {
            _entries.Enqueue(entry);
            while (_entries.Count > Capacity)
                _entries.Dequeue();
        }

        Appended?.Invoke(this, entry);
    }

    public void Clear()
    {
        lock (_gate)
            _entries.Clear();

        Cleared?.Invoke(this, EventArgs.Empty);
    }
}

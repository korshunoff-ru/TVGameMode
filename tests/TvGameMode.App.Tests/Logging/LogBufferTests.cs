using Microsoft.Extensions.Logging;
using Serilog.Extensions.Logging;
using TvGameMode.App.Logging;
using TvGameMode.Core.Logging;

namespace TvGameMode.App.Tests.Logging;

public sealed class LogBufferTests
{
    private readonly LogBuffer _buffer = new();
    private readonly Serilog.ILogger _serilog;
    private readonly Microsoft.Extensions.Logging.ILogger _logger;

    public LogBufferTests()
    {
        _serilog = new Serilog.LoggerConfiguration().WriteTo.Sink(_buffer).CreateLogger();
        _logger = new SerilogLoggerFactory(_serilog).CreateLogger("Tests");
    }

    [Fact]
    public void Buffer_keeps_only_the_latest_entries()
    {
        for (var number = 0; number <= LogBuffer.Capacity; number++)
            _serilog.Information("Line {Number}", number);

        var entries = _buffer.Snapshot();

        entries.Count.ShouldBe(LogBuffer.Capacity);
        entries[0].Message.ShouldBe("Line 1");
        entries[^1].Message.ShouldBe($"Line {LogBuffer.Capacity}");
    }

    [Fact]
    public void Information_without_outcome_is_info()
    {
        _logger.LogInformation("Plain");

        _buffer.Snapshot().Single().Severity.ShouldBe(LogSeverity.Info);
    }

    [Fact]
    public void Information_with_success_outcome_is_ok()
    {
        _logger.LogSuccess("Switched to {Mode}", "tv");

        var entry = _buffer.Snapshot().Single();

        entry.Severity.ShouldBe(LogSeverity.Ok);
        entry.Message.ShouldBe("Switched to tv");
    }

    [Fact]
    public void Warnings_and_errors_map_to_warn_and_err()
    {
        _logger.LogWarning("Careful");
        _logger.LogError("Broken");

        _buffer.Snapshot().Select(entry => entry.Severity).ShouldBe([LogSeverity.Warn, LogSeverity.Err]);
    }

    [Fact]
    public void Appended_event_carries_the_new_entry()
    {
        LogEntry? appended = null;
        _buffer.Appended += (_, entry) => appended = entry;

        _logger.LogInformation("Hello");

        appended!.Message.ShouldBe("Hello");
    }

    [Fact]
    public void Clear_empties_the_buffer_and_raises_the_event()
    {
        var cleared = false;
        _buffer.Cleared += (_, _) => cleared = true;
        _logger.LogInformation("Hello");

        _buffer.Clear();

        _buffer.Snapshot().ShouldBeEmpty();
        cleared.ShouldBeTrue();
    }

    [Fact]
    public void Entry_text_uses_the_log_tab_format()
    {
        var entry = new LogEntry(new DateTimeOffset(2026, 12, 21, 9, 5, 7, TimeSpan.Zero), LogSeverity.Warn, "Careful");

        entry.ToString().ShouldBe("[09:05:07] [WARN] Careful");
    }
}

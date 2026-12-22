using Serilog;
using TvGameMode.App.Logging;
using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;

namespace TvGameMode.App.Tests.Logs;

public sealed class LogsViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();
    private readonly ILogger _logger;

    public LogsViewModelTests() => _logger = new LoggerConfiguration().WriteTo.Sink(_fixture.LogBuffer).CreateLogger();

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public void Entries_follow_the_log_buffer()
    {
        _logger.Information("First");
        _logger.Warning("Second");

        _fixture.Logs.Feed.Entries.Select(entry => entry.Message).ShouldBe(["First", "Second"]);
    }

    [Fact]
    public void Feed_keeps_only_the_last_five_hundred_lines_when_more_are_written()
    {
        for (var number = 0; number < 700; number++)
            _logger.Information("Line {Number}", number);

        var entries = _fixture.Logs.Feed.Entries;

        entries.Count.ShouldBe(LogBuffer.Capacity);
        entries[0].Message.ShouldBe("Line 200");
        entries[^1].Message.ShouldBe("Line 699");
    }

    [Fact]
    public async Task Copy_puts_every_visible_line_on_the_clipboard_in_the_log_format()
    {
        _logger.Information("First");
        _logger.Error("Second");

        var copying = _fixture.Logs.CopyCommand.ExecuteAsync(null);
        _fixture.Time.Advance(TimeSpan.FromSeconds(1.5));
        await copying;

        var lines = _fixture.Clipboard.Text!.Split(Environment.NewLine);
        lines.Length.ShouldBe(2);
        lines[0].ShouldMatch(@"^\[\d{2}:\d{2}:\d{2}\] \[INFO\] First$");
        lines[1].ShouldMatch(@"^\[\d{2}:\d{2}:\d{2}\] \[ERR\] Second$");
    }

    [Fact]
    public async Task Copy_button_confirms_for_a_moment_and_returns_to_its_text()
    {
        var copying = _fixture.Logs.CopyCommand.ExecuteAsync(null);
        _fixture.Logs.CopyText.ShouldBe(Strings.LogCopied);

        _fixture.Time.Advance(TimeSpan.FromSeconds(1.5));
        await copying;

        _fixture.Logs.CopyText.ShouldBe(Strings.LogsCopy);
    }

    [Fact]
    public void Open_folder_opens_the_log_directory()
    {
        _fixture.Logs.OpenFolderCommand.Execute(null);

        _fixture.Folders.Opened.ShouldBe([_fixture.LogDirectory]);
    }

    [Fact]
    public void Clear_empties_the_screen_and_truncates_only_the_current_file()
    {
        Directory.CreateDirectory(_fixture.LogDirectory);
        var archive = WriteLog("tv_game_mode20261220.log", "old line", DateTime.UtcNow.AddDays(-1));
        var current = WriteLog("tv_game_mode20261221.log", "current line", DateTime.UtcNow);
        using var writerHandle = new FileStream(current, FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
        _logger.Information("Visible");

        _fixture.Logs.ClearCommand.Execute(null);

        _fixture.Logs.Feed.Entries.ShouldBeEmpty();
        new FileInfo(current).Length.ShouldBe(0);
        File.ReadAllText(archive).ShouldContain("old line");
    }

    [Fact]
    public void Clear_without_log_files_does_not_fail()
    {
        _logger.Information("Visible");

        _fixture.Logs.ClearCommand.Execute(null);

        _fixture.Logs.Feed.Entries.ShouldBeEmpty();
    }

    [Fact]
    public void New_lines_appear_after_clearing()
    {
        _logger.Information("Before");
        _fixture.Logs.ClearCommand.Execute(null);

        _logger.Information("After");

        _fixture.Logs.Feed.Entries.Select(entry => entry.Message).ShouldBe(["After"]);
    }

    private string WriteLog(string name, string text, DateTime writtenAt)
    {
        var path = Path.Combine(_fixture.LogDirectory, name);
        File.WriteAllText(path, text);
        File.SetLastWriteTimeUtc(path, writtenAt);
        return path;
    }
}

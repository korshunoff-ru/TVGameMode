using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Time.Testing;
using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Modes;
using TvGameMode.Core.Tests.Support;
using TvGameMode.Core.Tests.Support.Fakes;

namespace TvGameMode.Core.Tests.Modes;

public sealed class ModeWatcherTests
{
    private readonly FakeTimeProvider _time = new();
    private readonly FakeDisplayService _displays = new();
    private readonly List<Mode> _detected = [];
    private readonly CapturingLogger _logger = new();
    private readonly FakeSettingsStore _settings = new(SettingsFactory.Configured());

    [Fact]
    public void Display_changes_are_reported_once_after_one_quiet_second()
    {
        using var watcher = CreateWatcher();
        var tv = SettingsFactory.Monitor("tv-monitor").Id;
        _displays.State = new DisplayState([tv], tv, false);

        _displays.RaiseDisplaysChanged();
        _time.Advance(TimeSpan.FromSeconds(0.5));
        _displays.RaiseDisplaysChanged();
        _time.Advance(TimeSpan.FromSeconds(0.9));
        _detected.ShouldBeEmpty();
        _time.Advance(TimeSpan.FromSeconds(0.1));

        _detected.ShouldBe([Mode.Tv]);
    }

    [Fact]
    public void Display_change_is_logged_with_the_detected_mode()
    {
        using var watcher = CreateWatcher();
        var tv = SettingsFactory.Monitor("tv-monitor").Id;
        _displays.State = new DisplayState([tv], tv, false);

        _displays.RaiseDisplaysChanged();
        _time.Advance(TimeSpan.FromSeconds(1));

        _logger.Entries.ShouldBe([(LogLevel.Information, "Detected mode Tv")]);
    }

    [Fact]
    public async Task Screens_chosen_in_the_settings_are_detected_again()
    {
        using var watcher = CreateWatcher();
        var tv = SettingsFactory.Monitor("tv-monitor").Id;
        _displays.State = new DisplayState([tv], tv, false);

        await _settings.UpdateAsync(settings => settings with { LastMode = null }, CancellationToken.None);
        _time.Advance(TimeSpan.FromSeconds(1));

        _detected.ShouldBe([Mode.Tv]);
    }

    [Fact]
    public void Disposed_watcher_stops_reporting()
    {
        var watcher = CreateWatcher();
        watcher.Dispose();

        _displays.RaiseDisplaysChanged();
        _time.Advance(TimeSpan.FromSeconds(2));

        _detected.ShouldBeEmpty();
    }

    private ModeWatcher CreateWatcher()
    {
        var watcher = new ModeWatcher(_displays, _settings, _time, _logger);
        watcher.ModeDetected += (_, mode) => _detected.Add(mode);
        return watcher;
    }

    private sealed class CapturingLogger : ILogger<ModeWatcher>
    {
        public List<(LogLevel Level, string Message)> Entries { get; } = [];

        public IDisposable? BeginScope<TState>(TState state)
            where TState : notnull => null;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter) =>
            Entries.Add((logLevel, formatter(state, exception)));
    }
}

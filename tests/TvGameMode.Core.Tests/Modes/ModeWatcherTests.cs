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
    private readonly List<Mode?> _detected = [];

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
        var watcher = new ModeWatcher(_displays, new FakeSettingsAccessor(SettingsFactory.Configured()), _time);
        watcher.ModeDetected += (_, mode) => _detected.Add(mode);
        return watcher;
    }
}

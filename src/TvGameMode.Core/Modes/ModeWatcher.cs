using Microsoft.Extensions.Logging;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Modes;

public sealed class ModeWatcher : IDisposable
{
    private static readonly TimeSpan DebounceDelay = TimeSpan.FromSeconds(1);

    private readonly IDisplayService _displays;
    private readonly ISettingsAccessor _settings;
    private readonly ILogger<ModeWatcher> _logger;
    private readonly ITimer _timer;

    public ModeWatcher(IDisplayService displays, ISettingsAccessor settings, TimeProvider time, ILogger<ModeWatcher> logger)
    {
        _displays = displays;
        _settings = settings;
        _logger = logger;
        _timer = time.CreateTimer(_ => Publish(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        _displays.DisplaysChanged += OnDisplaysChanged;
    }

    public event EventHandler<Mode?>? ModeDetected;

    public void Dispose()
    {
        _displays.DisplaysChanged -= OnDisplaysChanged;
        _timer.Dispose();
    }

    private void OnDisplaysChanged(object? sender, EventArgs e) =>
        _timer.Change(DebounceDelay, Timeout.InfiniteTimeSpan);

    private void Publish()
    {
        var mode = ModeDetector.Detect(_settings.Current, _displays.GetState());
        _logger.LogInformation("Display layout changed, detected mode {Mode}", mode?.ToString() ?? "unknown");
        ModeDetected?.Invoke(this, mode);
    }
}

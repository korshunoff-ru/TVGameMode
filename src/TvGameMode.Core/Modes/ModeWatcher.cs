using Microsoft.Extensions.Logging;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Modes;

public sealed class ModeWatcher : IDisposable
{
    private static readonly TimeSpan DebounceDelay = TimeSpan.FromSeconds(1);

    private readonly IDisplayService _displays;
    private readonly IObservableSettingsStore _settings;
    private readonly ILogger<ModeWatcher> _logger;
    private readonly ITimer _timer;
    private Mode? _lastDetected;

    public ModeWatcher(IDisplayService displays, IObservableSettingsStore settings, TimeProvider time, ILogger<ModeWatcher> logger)
    {
        _displays = displays;
        _settings = settings;
        _logger = logger;
        _timer = time.CreateTimer(_ => Publish(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        _displays.DisplaysChanged += OnDisplaysChanged;
        _settings.SettingsChanged += OnSettingsChanged;
    }

    public event EventHandler<Mode>? ModeDetected;

    public void Dispose()
    {
        _displays.DisplaysChanged -= OnDisplaysChanged;
        _settings.SettingsChanged -= OnSettingsChanged;
        _timer.Dispose();
    }

    private void OnDisplaysChanged(object? sender, EventArgs e) => Schedule();

    private void OnSettingsChanged(object? sender, AppSettings settings) => Schedule();

    private void Schedule() => _timer.Change(DebounceDelay, Timeout.InfiniteTimeSpan);

    private void Publish()
    {
        var mode = ModeDetector.Detect(_settings.Current, _displays.GetState());
        if (mode != _lastDetected)
            _logger.LogInformation("Detected mode {Mode}", mode);

        _lastDetected = mode;
        ModeDetected?.Invoke(this, mode);
    }
}

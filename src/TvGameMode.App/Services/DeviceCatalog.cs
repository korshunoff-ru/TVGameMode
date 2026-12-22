using System.Runtime.InteropServices;
using Microsoft.Extensions.Logging;
using TvGameMode.App.Infrastructure;
using TvGameMode.Core.Audio;
using TvGameMode.Core.Display;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.App.Services;

public sealed class DeviceCatalog : IDisposable
{
    private readonly IDisplayService _displays;
    private readonly IAudioService _audio;
    private readonly IUiContext _ui;
    private readonly ILogger<DeviceCatalog> _logger;
    private readonly SemaphoreSlim _refreshGate = new(1, 1);

    public DeviceCatalog(IDisplayService displays, IAudioService audio, IUiContext ui, ILogger<DeviceCatalog> logger)
    {
        _displays = displays;
        _audio = audio;
        _ui = ui;
        _logger = logger;
        displays.DisplaysChanged += OnDevicesChanged;
        audio.EndpointsChanged += OnDevicesChanged;
    }

    public event EventHandler? Changed;

    public IReadOnlyList<MonitorInfo> Monitors { get; private set; } = [];

    public IReadOnlyList<AudioEndpoint> Endpoints { get; private set; } = [];

    public MonitorInfo? FindMonitor(MonitorId? id) => Monitors.FirstOrDefault(monitor => monitor.Id == id);

    public async Task RefreshAsync(CancellationToken cancellationToken = default)
    {
        await _refreshGate.WaitAsync(cancellationToken);
        try
        {
            (Monitors, Endpoints) = await Task.Run(ListDevices, cancellationToken);
        }
        finally
        {
            _refreshGate.Release();
        }

        Changed?.Invoke(this, EventArgs.Empty);
    }

    public async Task RefreshQuietlyAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await RefreshAsync(cancellationToken);
        }
        catch (COMException exception)
        {
            _logger.LogWarning("Device list could not be read: {Reason}", exception.Message);
        }
    }

    public void Dispose()
    {
        _displays.DisplaysChanged -= OnDevicesChanged;
        _audio.EndpointsChanged -= OnDevicesChanged;
        _refreshGate.Dispose();
    }

    private (IReadOnlyList<MonitorInfo> Monitors, IReadOnlyList<AudioEndpoint> Endpoints) ListDevices()
    {
        var monitors = _displays.ListMonitors();
        return (monitors, ScreenSound.WithoutForgotten(_audio.ListEndpoints(), monitors));
    }

    private void OnDevicesChanged(object? sender, EventArgs e) => _ui.Post(() => _ = RefreshQuietlyAsync());
}

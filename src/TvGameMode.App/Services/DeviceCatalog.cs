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

    public DeviceCatalog(IDisplayService displays, IAudioService audio, IUiContext ui)
    {
        _displays = displays;
        _audio = audio;
        _ui = ui;
        Monitors = displays.ListMonitors();
        Endpoints = audio.ListEndpoints();
        displays.DisplaysChanged += OnDevicesChanged;
        audio.EndpointsChanged += OnDevicesChanged;
    }

    public event EventHandler? Changed;

    public IReadOnlyList<MonitorInfo> Monitors { get; private set; }

    public IReadOnlyList<AudioEndpoint> Endpoints { get; private set; }

    public MonitorInfo? FindMonitor(MonitorId? id) => Monitors.FirstOrDefault(monitor => monitor.Id == id);

    public void Refresh()
    {
        Monitors = _displays.ListMonitors();
        Endpoints = _audio.ListEndpoints();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose()
    {
        _displays.DisplaysChanged -= OnDevicesChanged;
        _audio.EndpointsChanged -= OnDevicesChanged;
    }

    private void OnDevicesChanged(object? sender, EventArgs e) => _ui.Post(Refresh);
}

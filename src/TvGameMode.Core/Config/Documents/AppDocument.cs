using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config.Documents;

public sealed record AppDocument
{
    public bool Autostart { get; init; } = Defaults.Autostart;

    public bool StartMinimized { get; init; } = Defaults.StartMinimized;

    public bool CloseToTray { get; init; } = Defaults.CloseToTray;

    public bool TrayIcon { get; init; } = Defaults.TrayIcon;

    public bool Notifications { get; init; } = Defaults.Notifications;

    public bool AutoUpdate { get; init; } = Defaults.AutoUpdate;

    public string? Language { get; init; }

    public double HoldTimeSec { get; init; } = Defaults.HoldTime.TotalSeconds;

    public string? Gamepad { get; init; }
}

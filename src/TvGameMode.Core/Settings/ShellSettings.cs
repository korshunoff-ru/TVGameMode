using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Settings;

public sealed record ShellSettings
{
    public bool Autostart { get; init; } = Defaults.Autostart;

    public bool StartMinimized { get; init; } = Defaults.StartMinimized;

    public bool CloseToTray { get; init; } = Defaults.CloseToTray;

    public bool TrayIcon { get; init; } = Defaults.TrayIcon;

    public bool Notifications { get; init; } = Defaults.Notifications;

    public bool AutoUpdate { get; init; } = Defaults.AutoUpdate;

    public string Language { get; init; } = Defaults.Language;

    public TimeSpan HoldTime { get; init; } = Defaults.HoldTime;

    public GamepadSelection Gamepad { get; init; } = GamepadSelection.Any;
}

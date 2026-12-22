using TvGameMode.Core.Config.Documents;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config.Mappers;

internal static class ShellMapper
{
    private const string AnyGamepad = "any";

    public static ShellSettings Read(AppDocument? document)
    {
        if (document is null)
            return new ShellSettings();

        return new ShellSettings
        {
            Autostart = document.Autostart,
            StartMinimized = document.StartMinimized,
            CloseToTray = document.CloseToTray,
            TrayIcon = document.TrayIcon,
            Notifications = document.Notifications,
            AutoUpdate = document.AutoUpdate,
            Language = string.IsNullOrWhiteSpace(document.Language) ? Defaults.Language : document.Language.Trim(),
            HoldTime = DurationMapper.Read(document.HoldTimeSec, Defaults.HoldTime),
            Gamepad = ReadGamepad(document.Gamepad),
        };
    }

    public static AppDocument Write(ShellSettings settings) =>
        new()
        {
            Autostart = settings.Autostart,
            StartMinimized = settings.StartMinimized,
            CloseToTray = settings.CloseToTray,
            TrayIcon = settings.TrayIcon,
            Notifications = settings.Notifications,
            AutoUpdate = settings.AutoUpdate,
            Language = settings.Language,
            HoldTimeSec = DurationMapper.Write(settings.HoldTime),
            Gamepad = settings.Gamepad.DeviceId?.ToString() ?? AnyGamepad,
        };

    private static GamepadSelection ReadGamepad(string? text) =>
        Guid.TryParse(text, out var deviceId) ? new GamepadSelection(deviceId) : GamepadSelection.Any;
}

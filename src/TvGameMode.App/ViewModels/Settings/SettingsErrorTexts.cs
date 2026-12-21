using TvGameMode.App.Resources;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Settings;

public static class SettingsErrorTexts
{
    public static string Of(SettingsIssue issue) =>
        issue.Field switch
        {
            SettingsField.SteamPath => Strings.ErrorSteamPath,
            SettingsField.TvIp => Strings.ErrorTvIp,
            SettingsField.TvMac => Strings.ErrorTvMac,
            SettingsField.AdbConnectPort => Strings.ErrorPort,
            SettingsField.AdbPairPort => issue.Kind == SettingsIssueKind.Missing ? Strings.ErrorPairPortRequired : Strings.ErrorPort,
            SettingsField.AdbPairingCode => Strings.ErrorPairingCode,
            SettingsField.AdbPath => Strings.ErrorAdbPath,
            _ => Strings.ErrorDisplayConflict,
        };
}

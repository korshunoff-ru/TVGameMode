namespace TvGameMode.Core.Validation;

public static class SettingsFieldExtensions
{
    public static SettingsTab? TabOf(this SettingsField field) =>
        field switch
        {
            SettingsField.PcMonitor or SettingsField.TvMonitor or SettingsField.PcAudio or SettingsField.TvAudio
                => SettingsTab.ScreensAndAudio,
            SettingsField.TvIp or SettingsField.TvMac or SettingsField.AdbConnectPort
                or SettingsField.AdbPairPort or SettingsField.AdbPairingCode or SettingsField.AdbPath => SettingsTab.SmartTv,
            SettingsField.SteamPath => SettingsTab.General,
            SettingsField.Combo => null,
            _ => throw new ArgumentOutOfRangeException(nameof(field)),
        };
}

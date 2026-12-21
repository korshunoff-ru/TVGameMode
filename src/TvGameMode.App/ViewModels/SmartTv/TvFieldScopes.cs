using TvGameMode.Core.Domain;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.SmartTv;

public static class TvFieldScopes
{
    public static IReadOnlySet<SettingsField> Address { get; } = new HashSet<SettingsField> { SettingsField.TvIp };

    public static IReadOnlySet<SettingsField> Wake { get; } = new HashSet<SettingsField> { SettingsField.TvIp, SettingsField.TvMac };

    public static IReadOnlySet<SettingsField> Adb { get; } = new HashSet<SettingsField>
    {
        SettingsField.TvIp,
        SettingsField.AdbConnectPort,
        SettingsField.AdbPairPort,
        SettingsField.AdbPairingCode,
        SettingsField.AdbPath,
    };

    public static IReadOnlySet<SettingsField> PairingOf(TvPlatform platform) => platform == TvPlatform.Android ? Adb : Address;
}

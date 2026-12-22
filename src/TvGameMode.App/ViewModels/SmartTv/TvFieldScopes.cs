using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.SmartTv;

public static class TvFieldScopes
{
    public static IReadOnlySet<SettingsField> Address { get; } = Only(SettingsField.TvIp, SettingsField.TvMac);

    public static IReadOnlySet<SettingsField> Connection { get; } =
        Only(SettingsField.TvIp, SettingsField.AdbConnectPort, SettingsField.AdbPath);

    public static IReadOnlySet<SettingsField> Code { get; } = Only(SettingsField.AdbPairPort, SettingsField.AdbPairingCode);

    public static IReadOnlySet<SettingsField> Only(params SettingsField[] fields) => fields.ToHashSet();
}

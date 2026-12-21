using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Validation;

public sealed class AdbPairingRule : ISettingsRule
{
    public IReadOnlyList<SettingsIssue> Check(SettingsDraft draft)
    {
        var tv = draft.Settings.SmartTv;
        if (!tv.IsEnabled || tv.Platform != TvPlatform.AndroidTv)
            return [];

        var input = draft.SmartTvInput;
        var hasCode = !string.IsNullOrWhiteSpace(input.AdbPairingCode);
        return
        [
            .. CheckPort(input.AdbConnectPort, SettingsField.AdbConnectPort, isRequired: true),
            .. CheckPort(input.AdbPairPort, SettingsField.AdbPairPort, isRequired: hasCode),
            .. CheckCode(input.AdbPairingCode),
        ];
    }

    private static IEnumerable<SettingsIssue> CheckPort(string? text, SettingsField field, bool isRequired)
    {
        if (string.IsNullOrWhiteSpace(text))
            return isRequired ? [new SettingsIssue(field, SettingsIssueKind.Missing)] : [];

        return Port.TryParse(text, out _) ? [] : [new SettingsIssue(field, SettingsIssueKind.Invalid)];
    }

    private static IEnumerable<SettingsIssue> CheckCode(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [];

        return PairingCode.TryCreate(text, out _)
            ? []
            : [new SettingsIssue(SettingsField.AdbPairingCode, SettingsIssueKind.Invalid)];
    }
}

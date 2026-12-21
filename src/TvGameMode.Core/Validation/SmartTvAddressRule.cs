using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Validation;

public sealed class SmartTvAddressRule : ISettingsRule
{
    public IReadOnlyList<SettingsIssue> Check(SettingsDraft draft)
    {
        var tv = draft.Settings.SmartTv;
        if (!tv.IsEnabled)
            return [];

        return [.. CheckIp(draft.SmartTvInput.Ip), .. CheckMac(draft.SmartTvInput.Mac, tv.WakeOnLan)];
    }

    private static IEnumerable<SettingsIssue> CheckIp(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [new SettingsIssue(SettingsField.TvIp, SettingsIssueKind.Missing)];

        return IpAddressV4.TryCreate(text, out _)
            ? []
            : [new SettingsIssue(SettingsField.TvIp, SettingsIssueKind.Invalid)];
    }

    private static IEnumerable<SettingsIssue> CheckMac(string? text, bool isRequired)
    {
        if (string.IsNullOrWhiteSpace(text))
            return isRequired ? [new SettingsIssue(SettingsField.TvMac, SettingsIssueKind.Missing)] : [];

        return MacAddress.TryCreate(text, out _)
            ? []
            : [new SettingsIssue(SettingsField.TvMac, SettingsIssueKind.Invalid)];
    }
}

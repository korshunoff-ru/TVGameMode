using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Validation;

public sealed class AdbPathRule(IFileProbe files) : ISettingsRule
{
    public IReadOnlyList<SettingsIssue> Check(SettingsDraft draft)
    {
        var tv = draft.Settings.SmartTv;
        if (!tv.IsEnabled || tv.Platform != TvPlatform.Android || string.IsNullOrWhiteSpace(tv.Adb.Path))
            return [];

        return files.Exists(tv.Adb.Path)
            ? []
            : [new SettingsIssue(SettingsField.AdbPath, SettingsIssueKind.Invalid)];
    }
}

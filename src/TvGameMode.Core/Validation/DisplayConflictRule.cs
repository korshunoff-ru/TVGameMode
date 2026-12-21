namespace TvGameMode.Core.Validation;

public sealed class DisplayConflictRule : ISettingsRule
{
    public IReadOnlyList<SettingsIssue> Check(SettingsDraft draft)
    {
        var displays = draft.Settings.Displays;
        if (displays.Pc is null || displays.Tv is null)
            return [];

        return displays.Pc.Id == displays.Tv.Id
            ? [new SettingsIssue(SettingsField.TvMonitor, SettingsIssueKind.Conflict)]
            : [];
    }
}

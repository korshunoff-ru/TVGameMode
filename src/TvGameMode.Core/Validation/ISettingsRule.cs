namespace TvGameMode.Core.Validation;

public interface ISettingsRule
{
    IReadOnlyList<SettingsIssue> Check(SettingsDraft draft);
}

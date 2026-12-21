namespace TvGameMode.Core.Validation;

public sealed class SettingsValidator(IEnumerable<ISettingsRule> rules)
{
    public IReadOnlyList<SettingsIssue> Validate(SettingsDraft draft) =>
        [.. rules.SelectMany(rule => rule.Check(draft))];
}

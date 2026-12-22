namespace TvGameMode.Core.Validation;

public sealed record SettingsIssue(SettingsField Field, SettingsIssueKind Kind);

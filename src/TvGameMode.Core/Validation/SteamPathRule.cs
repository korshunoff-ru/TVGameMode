using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Validation;

public sealed class SteamPathRule(IFileProbe files) : ISettingsRule
{
    private const string SteamExecutableName = "steam.exe";

    public IReadOnlyList<SettingsIssue> Check(SettingsDraft draft)
    {
        var path = draft.Settings.Steam.Path;
        if (string.IsNullOrWhiteSpace(path))
            return [];

        return IsSteamExecutable(path)
            ? []
            : [new SettingsIssue(SettingsField.SteamPath, SettingsIssueKind.Invalid)];
    }

    private bool IsSteamExecutable(string path) =>
        string.Equals(Path.GetFileName(path), SteamExecutableName, StringComparison.OrdinalIgnoreCase)
        && files.Exists(path);
}

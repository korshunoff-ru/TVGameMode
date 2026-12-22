using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Validation;

public static class SettingsCompleteness
{
    public static IReadOnlyList<SettingsIssue> FindMissing(AppSettings settings)
    {
        List<SettingsField> missing = [];
        var switchesScreens = !settings.SmartTv.IsStreaming;
        AddIf(missing, switchesScreens && settings.Displays.Pc is null, SettingsField.PcMonitor);
        AddIf(missing, switchesScreens && settings.Displays.Tv is null, SettingsField.TvMonitor);
        AddIf(missing, switchesScreens && settings.PcProfile.Audio is null, SettingsField.PcAudio);
        AddIf(missing, switchesScreens && settings.TvProfile.Audio is null, SettingsField.TvAudio);
        AddIf(missing, !settings.Combo.IsAssigned, SettingsField.Combo);
        return [.. missing.Select(field => new SettingsIssue(field, SettingsIssueKind.Missing))];
    }

    public static bool IsComplete(AppSettings settings) => FindMissing(settings).Count == 0;

    private static void AddIf(List<SettingsField> fields, bool condition, SettingsField field)
    {
        if (condition)
            fields.Add(field);
    }
}

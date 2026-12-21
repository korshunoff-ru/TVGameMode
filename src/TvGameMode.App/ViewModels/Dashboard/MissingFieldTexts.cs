using TvGameMode.App.Resources;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Dashboard;

public static class MissingFieldTexts
{
    public static string Of(SettingsField field) =>
        field switch
        {
            SettingsField.PcMonitor => Strings.MissingPcMonitor,
            SettingsField.TvMonitor => Strings.MissingTvMonitor,
            SettingsField.PcAudio => Strings.MissingPcAudio,
            SettingsField.TvAudio => Strings.MissingTvAudio,
            SettingsField.Combo => Strings.MissingCombo,
            _ => field.ToString(),
        };
}

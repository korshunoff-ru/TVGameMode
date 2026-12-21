using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.Settings;

public static class SettingsPageExtensions
{
    public static SettingsPage ToPage(this SettingsTab tab) =>
        tab switch
        {
            SettingsTab.ScreensAndAudio => SettingsPage.ScreensAndAudio,
            SettingsTab.SmartTv => SettingsPage.SmartTv,
            _ => SettingsPage.General,
        };
}

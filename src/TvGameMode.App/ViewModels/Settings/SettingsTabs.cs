using TvGameMode.App.ViewModels.Logs;

namespace TvGameMode.App.ViewModels.Settings;

public sealed record SettingsTabs(ScreensAndAudioViewModel ScreensAndAudio, GeneralSettingsViewModel General, LogsViewModel Logs);

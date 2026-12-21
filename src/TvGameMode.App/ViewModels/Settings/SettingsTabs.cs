using TvGameMode.App.ViewModels.Logs;
using TvGameMode.App.ViewModels.SmartTv;

namespace TvGameMode.App.ViewModels.Settings;

public sealed record SettingsTabs(ScreensAndAudioViewModel ScreensAndAudio, SmartTvViewModel SmartTv, GeneralSettingsViewModel General, LogsViewModel Logs);

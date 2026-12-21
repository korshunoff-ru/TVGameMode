using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Ports;

public interface ISettingsChangeSource
{
    event EventHandler<AppSettings>? SettingsChanged;
}

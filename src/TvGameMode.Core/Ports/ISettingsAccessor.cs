using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Ports;

public interface ISettingsAccessor
{
    AppSettings Current { get; }
}

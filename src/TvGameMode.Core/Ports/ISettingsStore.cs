using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Ports;

public interface ISettingsStore : ISettingsAccessor
{
    Task UpdateAsync(Func<AppSettings, AppSettings> change, CancellationToken cancellationToken);
}

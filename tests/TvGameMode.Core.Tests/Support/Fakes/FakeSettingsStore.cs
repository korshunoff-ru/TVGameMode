using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeSettingsStore(AppSettings initial) : ISettingsStore, ISettingsChangeSource
{
    public event EventHandler<AppSettings>? SettingsChanged;

    public AppSettings Current { get; set; } = initial;

    public int UpdateCount { get; private set; }

    public Task UpdateAsync(Func<AppSettings, AppSettings> change, CancellationToken cancellationToken)
    {
        Current = change(Current);
        UpdateCount++;
        SettingsChanged?.Invoke(this, Current);
        return Task.CompletedTask;
    }
}

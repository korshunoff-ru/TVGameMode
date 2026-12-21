using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Config;

public sealed class PersistentSettingsStore(ConfigStore config) : ISettingsStore, ISettingsChangeSource, IDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);

    public event EventHandler<AppSettings>? SettingsChanged;

    public AppSettings Current { get; private set; } = new();

    public ConfigLoadResult? LastLoad { get; private set; }

    public async Task LoadAsync(CancellationToken cancellationToken)
    {
        var result = await config.LoadAsync(cancellationToken).ConfigureAwait(false);
        Current = result.Settings;
        LastLoad = result;
    }

    public async Task UpdateAsync(Func<AppSettings, AppSettings> change, CancellationToken cancellationToken)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var next = change(Current);
            if (next == Current)
                return;

            await config.SaveAsync(next, cancellationToken).ConfigureAwait(false);
            Current = next;
        }
        finally
        {
            _gate.Release();
        }

        SettingsChanged?.Invoke(this, Current);
    }

    public void Dispose() => _gate.Dispose();
}

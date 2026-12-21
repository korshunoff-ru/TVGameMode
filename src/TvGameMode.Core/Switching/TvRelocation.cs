using TvGameMode.Core.Ports;
using TvGameMode.Core.Settings;

namespace TvGameMode.Core.Switching;

public sealed class TvRelocation(ITvAddressRelocator relocator, ISettingsAccessor settings)
{
    public async Task<AppSettings?> TryRelocateAsync(CancellationToken cancellationToken)
    {
        var isMoved = await relocator.TryRelocateAsync(cancellationToken).ConfigureAwait(false);
        return isMoved ? settings.Current : null;
    }
}

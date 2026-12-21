using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;

namespace TvGameMode.Core.Tests.Support.Fakes;

public sealed class FakeTvAddressRelocator(FakeSettingsAccessor settings, CallLog? log = null) : ITvAddressRelocator
{
    public IpAddressV4? NewAddress { get; set; }

    public int RelocationCount { get; private set; }

    public Task<bool> TryRelocateAsync(CancellationToken cancellationToken)
    {
        log?.Record("tv.relocate");
        RelocationCount++;
        if (NewAddress is not { } address)
            return Task.FromResult(false);

        settings.Current = settings.Current with { SmartTv = settings.Current.SmartTv with { Ip = address } };
        return Task.FromResult(true);
    }
}

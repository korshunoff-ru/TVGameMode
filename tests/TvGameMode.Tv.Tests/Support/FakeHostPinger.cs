using TvGameMode.Core.Domain;
using TvGameMode.Tv.Network.Arp;

namespace TvGameMode.Tv.Tests.Support;

public sealed class FakeHostPinger : IHostPinger
{
    public int PingCount { get; private set; }

    public bool IsAlive { get; set; } = true;

    public Action? OnPing { get; set; }

    public Task<bool> IsAliveAsync(IpAddressV4 ip, CancellationToken cancellationToken)
    {
        PingCount++;
        OnPing?.Invoke();
        return Task.FromResult(IsAlive);
    }
}

using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.Network.Discovery.Mdns;

public sealed class MdnsScanner(IDatagramExchange exchange)
{
    private const int WindowSeconds = 4;

    private static readonly TimeSpan Window = TimeSpan.FromSeconds(WindowSeconds);

    public async Task<IReadOnlyList<DiscoveredTv>> ScanAsync(CancellationToken cancellationToken)
    {
        var found = new Dictionary<string, DiscoveredTv>();
        var query = MdnsQueryBuilder.Create(MdnsServiceInterpreter.ServiceNames);
        await foreach (var datagram in exchange.ExchangeAsync(query, Window, cancellationToken).ConfigureAwait(false))
        {
            if (MdnsServiceInterpreter.Interpret(datagram) is { } tv)
                found.TryAdd(tv.Ip.Value, tv);
        }

        return [.. found.Values];
    }
}

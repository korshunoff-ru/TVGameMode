using System.Runtime.CompilerServices;
using TvGameMode.Core.Domain;
using TvGameMode.Tv.Network.Discovery;

namespace TvGameMode.Tv.Tests.Support;

public sealed class FakeDatagramExchange(params Datagram[] responses) : IDatagramExchange
{
    public List<DatagramProbe> Probes { get; } = [];

    public static Datagram From(string source, byte[] payload) => new(Ips.Parse(source), payload);

    public static Datagram From(string source, string text) => From(source, System.Text.Encoding.UTF8.GetBytes(text));

    public async IAsyncEnumerable<Datagram> ExchangeAsync(
        DatagramProbe probe,
        TimeSpan window,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        Probes.Add(probe);
        foreach (var response in responses)
            yield return response;

        await Task.CompletedTask;
    }
}

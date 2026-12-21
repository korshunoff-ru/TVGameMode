namespace TvGameMode.Tv.Network.Discovery;

public interface IDatagramExchange
{
    IAsyncEnumerable<Datagram> ExchangeAsync(DatagramProbe probe, TimeSpan window, CancellationToken cancellationToken);
}

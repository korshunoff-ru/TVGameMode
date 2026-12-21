using TvGameMode.Core.Tv;
using TvGameMode.Tv.Network.Reachability;

namespace TvGameMode.Tv.Tests.Support;

public sealed class FakeTcpConnector(Func<int, bool> answer) : ITcpConnector
{
    public int Attempts { get; private set; }

    public bool NeverAnswers { get; init; }

    public async Task<bool> CanConnectAsync(TvEndpoint endpoint, CancellationToken cancellationToken)
    {
        Attempts++;
        if (NeverAnswers)
            await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);

        return answer(Attempts);
    }
}

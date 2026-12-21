using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.Tv.AndroidAdb;

public sealed class AdbPairing(AdbConnection connection, Port connectPort, TimeProvider time) : ITvPairing
{
    private const int PairingTimeoutSeconds = 30;

    private static readonly TimeSpan PairingTimeout = TimeSpan.FromSeconds(PairingTimeoutSeconds);

    public async Task<Result<PairingGrant>> PairAsync(PairingRequest request, CancellationToken cancellationToken)
    {
        using var timeout = new CancellationTokenSource(PairingTimeout, time);
        using var linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, timeout.Token);
        try
        {
            return await PairAndConnectAsync(request, linked.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (timeout.IsCancellationRequested && !cancellationToken.IsCancellationRequested)
        {
            return Result.Fail<PairingGrant>(new StepFailure(FailureKind.PairingTimedOut, request.Ip.Value));
        }
    }

    private async Task<Result<PairingGrant>> PairAndConnectAsync(PairingRequest request, CancellationToken cancellationToken)
    {
        var paired = await PairIfCodeGivenAsync(request, cancellationToken).ConfigureAwait(false);
        if (paired.IsFailed)
            return Result.Fail<PairingGrant>(FailureOf(paired));

        var connected = await connection.ConnectAsync(new AdbDevice(request.Ip, connectPort), cancellationToken).ConfigureAwait(false);
        return connected.IsFailed
            ? Result.Fail<PairingGrant>(FailureOf(connected))
            : Result.Ok(new PairingGrant(null));
    }

    private async Task<StepResult> PairIfCodeGivenAsync(PairingRequest request, CancellationToken cancellationToken)
    {
        if (request.Code is not { } code)
            return StepResult.Success;

        if (request.PairPort is not { } pairPort)
            return StepResult.Failed(new StepFailure(FailureKind.AdbPairingFailed, request.Ip.Value));

        return await connection.PairAsync(new AdbDevice(request.Ip, pairPort), code, cancellationToken).ConfigureAwait(false);
    }

    private static StepFailure FailureOf(StepResult result) => result.Failure ?? new StepFailure(FailureKind.Unexpected);
}

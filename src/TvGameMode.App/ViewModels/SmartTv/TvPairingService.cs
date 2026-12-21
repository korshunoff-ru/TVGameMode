using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed class TvPairingService(TvDraft draft, TvControllerResolver resolver, TvReporter reporter)
{
    public async Task<bool> PairAsync(CancellationToken cancellationToken)
    {
        var tv = draft.Tv;
        var issues = draft.Check(TvFieldScopes.PairingOf(tv.Platform));
        if (issues.Count > 0 || tv.Ip is not { } ip)
        {
            reporter.InvalidInput(issues);
            return false;
        }

        reporter.PairingStarted(tv.Platform, ip);
        var result = await resolver.Resolve(draft.Settings).Pairing.PairAsync(RequestFor(tv, ip), cancellationToken);
        return await HandleAsync(tv, ip, result, cancellationToken);
    }

    private async Task<bool> HandleAsync(SmartTvSettings tv, IpAddressV4 ip, Result<PairingGrant> result, CancellationToken cancellationToken)
    {
        if (result.Value is not { } grant)
        {
            reporter.PairingFailed(tv.Platform, result.Failure ?? new StepFailure(FailureKind.Unexpected));
            return false;
        }

        var credential = grant.Credential ?? AdbAuthorization.Granted;
        await draft.StorePairingAsync(new PairingKey(tv.Platform, ip), credential, cancellationToken);
        reporter.PairingSucceeded(tv.Platform, ip);
        return true;
    }

    private PairingRequest RequestFor(SmartTvSettings tv, IpAddressV4 ip)
    {
        if (tv.Platform != TvPlatform.Android)
            return new PairingRequest(ip, null, null);

        var input = draft.Input;
        var pairPort = Port.TryParse(input.AdbPairPort, out var port) ? port : (Port?)null;
        var code = PairingCode.TryCreate(input.AdbPairingCode, out var parsed) ? parsed : (PairingCode?)null;
        return new PairingRequest(ip, pairPort, code);
    }
}

using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Switching;
using TvGameMode.Core.Tv;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed class TvPairingService(TvDraft draft, TvControllerResolver resolver, TvReporter reporter)
{
    public async Task<StepResult?> PairAsync(bool usesCode, CancellationToken cancellationToken)
    {
        var issues = FindIssues(usesCode);
        if (issues.Count > 0 || draft.Tv.Ip is not { } ip)
        {
            reporter.InvalidInput(issues);
            return null;
        }

        reporter.PairingStarted(ip);
        var request = usesCode ? RequestWithCode(ip) : new PairingRequest(ip, null, null);
        var result = await resolver.Resolve(draft.Settings).Pairing.PairAsync(request, cancellationToken);
        return Accept(ip, result);
    }

    public async Task CheckAccessAsync(CancellationToken cancellationToken)
    {
        if (FindIssues(usesCode: false).Count > 0 || draft.Tv.Ip is not { } ip)
            return;

        reporter.AccessCheckStarted(ip);
        var request = new PairingRequest(ip, null, null);
        var result = await resolver.Resolve(draft.Settings).Pairing.PairAsync(request, cancellationToken);
        if (result.Value is { } grant)
            Connect(ip, grant);
        else
            reporter.AccessNotGranted(ip);
    }

    private IReadOnlyList<SettingsIssue> FindIssues(bool usesCode)
    {
        if (usesCode)
            return [.. draft.CheckConnection(), .. draft.CheckCode()];

        draft.ForgetCodeIssues();
        return draft.CheckConnection();
    }

    private StepResult Accept(IpAddressV4 ip, Result<PairingGrant> result)
    {
        if (result.Value is not { } grant)
        {
            var failure = result.Failure ?? new StepFailure(FailureKind.Unexpected);
            reporter.PairingFailed(failure);
            return StepResult.Failed(failure);
        }

        Connect(ip, grant);
        return StepResult.Success;
    }

    private void Connect(IpAddressV4 ip, PairingGrant grant)
    {
        draft.Connect(new PairingKey(ip), grant.Credential ?? AdbAuthorization.Granted);
        reporter.PairingSucceeded(ip);
    }

    private PairingRequest RequestWithCode(IpAddressV4 ip)
    {
        var input = draft.Input;
        var pairPort = Port.TryParse(input.AdbPairPort, out var port) ? port : (Port?)null;
        var code = PairingCode.TryCreate(input.AdbPairingCode, out var parsed) ? parsed : (PairingCode?)null;
        return new PairingRequest(ip, pairPort, code);
    }
}

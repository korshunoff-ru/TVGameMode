using System.Text.Json.Nodes;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;

namespace TvGameMode.Tv.WebOs;

public sealed class WebOsInputSwitcher(WebOsCommandExecutor executor, WebOsTarget target) : ITvInputSwitcher
{
    private const string InputIdKey = "inputId";

    public Task<StepResult> SwitchToHdmiAsync(int hdmiInput, CancellationToken cancellationToken)
    {
        var payload = new JsonObject { [InputIdKey] = $"{WebOsProtocol.HdmiInputPrefix}{hdmiInput}" };
        var command = new WebOsCommand(WebOsProtocol.SwitchInputUri, payload, FailureKind.TvInputSwitchFailed);
        return executor.ExecuteAsync(target, command, cancellationToken);
    }
}

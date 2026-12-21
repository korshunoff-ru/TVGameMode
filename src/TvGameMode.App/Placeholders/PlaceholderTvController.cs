using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.Placeholders;

public sealed class PlaceholderTvController : ITvController, ITvInputSwitcher, ITvPower, ITvWakeUp, ITvPairing
{
    private const int ControlPortNumber = 3001;

    public Port ControlPort { get; } = Port.TryCreate(ControlPortNumber, out var port)
        ? port
        : throw new InvalidOperationException("Placeholder control port is invalid");

    public ITvInputSwitcher Input => this;

    public ITvPower Power => this;

    public ITvWakeUp WakeUp => this;

    public ITvPairing Pairing => this;

    public Task<StepResult> WakeUpAsync(CancellationToken cancellationToken) => Task.FromResult(StepResult.Success);

    public Task<StepResult> SwitchToHdmiAsync(int hdmiInput, CancellationToken cancellationToken) =>
        Task.FromResult(StepResult.Success);

    public Task<StepResult> TurnOffAsync(CancellationToken cancellationToken) => Task.FromResult(StepResult.Success);

    public Task<Result<PairingGrant>> PairAsync(PairingRequest request, CancellationToken cancellationToken) =>
        Task.FromResult(Result.Ok(new PairingGrant(null)));
}

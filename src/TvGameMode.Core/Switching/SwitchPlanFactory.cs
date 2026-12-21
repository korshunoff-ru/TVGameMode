using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Switching;

public sealed class SwitchPlanFactory(IEnumerable<ISwitchStep> steps)
{
    private static readonly SwitchStepId[] TvOrder =
    [
        SwitchStepId.EnsureTvAwake,
        SwitchStepId.RelocateTv,
        SwitchStepId.WakeTv,
        SwitchStepId.SwitchTvInput,
        SwitchStepId.ApplyDisplays,
        SwitchStepId.DisplayDelay,
        SwitchStepId.SwitchAudio,
        SwitchStepId.SetVolume,
        SwitchStepId.StartSteam,
    ];

    private static readonly SwitchStepId[] PcOrder =
    [
        SwitchStepId.CloseBigPicture,
        SwitchStepId.ApplyDisplays,
        SwitchStepId.SwitchAudio,
        SwitchStepId.SetVolume,
        SwitchStepId.TurnOffTv,
    ];

    private readonly Dictionary<SwitchStepId, ISwitchStep> _stepsById = steps.ToDictionary(step => step.Id);

    public IReadOnlyList<ISwitchStep> StepsFor(SwitchContext context)
    {
        var order = context.Target == Mode.Tv ? TvOrder : PcOrder;
        return [.. order.Select(id => _stepsById[id]).Where(step => step.AppliesTo(context))];
    }
}

using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Switching;

public sealed class SwitchPlanFactory(IEnumerable<ISwitchStep> steps)
{
    private static readonly SwitchStepId[] TvPreparation =
    [
        SwitchStepId.EnsureTvAwake,
        SwitchStepId.RelocateTv,
        SwitchStepId.WakeTv,
        SwitchStepId.CaptureTvSource,
        SwitchStepId.ConnectTvDisplay,
    ];

    private static readonly SwitchStepId[] TvPicture =
    [
        SwitchStepId.ApplyDisplays,
        SwitchStepId.DisplayDelay,
        SwitchStepId.SwitchAudio,
        SwitchStepId.SetVolume,
    ];

    private static readonly SwitchStepId[] SteamBeforePicture =
        [.. TvPreparation, SwitchStepId.StartSteam, .. TvPicture, SwitchStepId.SwitchTvInput];

    private static readonly SwitchStepId[] SteamAfterPicture =
        [.. TvPreparation, .. TvPicture, SwitchStepId.StartSteam, SwitchStepId.SwitchTvInput];

    private static readonly SwitchStepId[] StreamingToTv =
    [
        SwitchStepId.EnsureTvAwake,
        SwitchStepId.RelocateTv,
        SwitchStepId.WakeTv,
        SwitchStepId.CaptureTvSource,
        SwitchStepId.StartSteam,
        SwitchStepId.OpenSteamLink,
        SwitchStepId.TurnOffMonitor,
    ];

    private static readonly SwitchStepId[] StreamingToPc =
    [
        SwitchStepId.WakeMonitor,
        SwitchStepId.StopStreaming,
        SwitchStepId.CloseSteamLink,
        SwitchStepId.RestoreTvSource,
        SwitchStepId.CloseBigPicture,
        SwitchStepId.TurnOffTv,
    ];

    private static readonly SwitchStepId[] PcOrder =
    [
        SwitchStepId.CloseBigPicture,
        SwitchStepId.RestoreTvSource,
        SwitchStepId.ApplyDisplays,
        SwitchStepId.SwitchAudio,
        SwitchStepId.SetVolume,
        SwitchStepId.TurnOffTv,
    ];

    private readonly Dictionary<SwitchStepId, ISwitchStep> _stepsById = steps.ToDictionary(step => step.Id);

    public IReadOnlyList<ISwitchStep> StepsFor(SwitchContext context) =>
        [.. OrderFor(context).Select(id => _stepsById[id]).Where(step => step.AppliesTo(context))];

    private static SwitchStepId[] OrderFor(SwitchContext context) =>
        context.Target switch
        {
            Mode.Pc when context.Settings.SmartTv.IsStreaming => StreamingToPc,
            Mode.Pc => PcOrder,
            _ when context.Settings.SmartTv.IsStreaming => StreamingToTv,
            _ when context.Profile.Topology == Topology.Extend => SteamAfterPicture,
            _ => SteamBeforePicture,
        };
}

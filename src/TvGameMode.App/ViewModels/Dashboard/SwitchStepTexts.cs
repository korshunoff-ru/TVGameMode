using TvGameMode.App.Resources;
using TvGameMode.Core.Switching;

namespace TvGameMode.App.ViewModels.Dashboard;

public static class SwitchStepTexts
{
    public static string Of(SwitchStepId step) =>
        step switch
        {
            SwitchStepId.EnsureTvAwake => Strings.StepEnsureTvAwake,
            SwitchStepId.RelocateTv => Strings.StepRelocateTv,
            SwitchStepId.WakeTv => Strings.StepWakeTv,
            SwitchStepId.CaptureTvSource => Strings.StepCaptureTvSource,
            SwitchStepId.ConnectTvDisplay or SwitchStepId.SwitchTvInput => Strings.StepSwitchTvInput,
            SwitchStepId.RestoreTvSource => Strings.StepRestoreTvSource,
            SwitchStepId.CloseBigPicture => Strings.StepCloseBigPicture,
            SwitchStepId.ApplyDisplays => Strings.StepApplyDisplays,
            SwitchStepId.DisplayDelay => Strings.StepDisplayDelay,
            SwitchStepId.SwitchAudio => Strings.StepSwitchAudio,
            SwitchStepId.SetVolume => Strings.StepSetVolume,
            SwitchStepId.StartSteam => Strings.StepStartSteam,
            SwitchStepId.OpenSteamLink => Strings.StepOpenSteamLink,
            SwitchStepId.CloseSteamLink => Strings.StepCloseSteamLink,
            SwitchStepId.StopStreaming => Strings.StepStopStreaming,
            SwitchStepId.TurnOffMonitor => Strings.StepTurnOffMonitor,
            SwitchStepId.WakeMonitor => Strings.StepWakeMonitor,
            _ => Strings.StepTurnOffTv,
        };
}

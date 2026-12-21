using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Results;

namespace TvGameMode.App.ViewModels.SmartTv;

public static class TvFailureTexts
{
    public static ToastMessage Of(StepFailure? failure, ToastKind kind) =>
        failure?.Kind switch
        {
            FailureKind.PairingRejected => new(kind, Strings.ToastPairingRejectedTitle, Strings.ToastPairingRejectedBody),
            FailureKind.PairingTimedOut => new(kind, Strings.ToastPairingTimedOutTitle, Strings.ToastPairingTimedOutBody),
            FailureKind.PairingKeyInvalid => new(kind, Strings.ToastPairingKeyInvalidTitle, Strings.ToastPairingKeyInvalidBody),
            FailureKind.TvUnreachable or FailureKind.TimedOut => new(kind, Strings.ToastTvUnreachableTitle, Strings.ToastTvUnreachableBody),
            FailureKind.TvDirectInputUnsupported => new(kind, Strings.ToastDirectInputUnsupportedTitle, Strings.ToastDirectInputUnsupportedBody),
            FailureKind.AdbNotInstalled => new(kind, Strings.ToastAdbNotInstalledTitle, Strings.ToastAdbNotInstalledBody),
            FailureKind.AdbPairingFailed => new(kind, Strings.ToastAdbFailedTitle, Strings.ToastAdbFailedBody),
            _ => new(kind, Strings.ToastTvFailedTitle, Strings.ToastSeeLogs),
        };
}

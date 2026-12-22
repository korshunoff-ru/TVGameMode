using TvGameMode.Core.Results;

namespace TvGameMode.Tv.AndroidAdb;

public sealed record AdbKeyPress(string KeyCode, FailureKind FailureKind)
{
    public const string WakeUpKeyCode = "KEYCODE_WAKEUP";
    public const string SleepKeyCode = "KEYCODE_SLEEP";
    public const string HomeKeyCode = "KEYCODE_HOME";
    public const string ConfirmKeyCode = "KEYCODE_DPAD_CENTER";
    private const string HdmiKeyCodePrefix = "KEYCODE_TV_INPUT_HDMI_";

    public static AdbKeyPress Hdmi(int input) => new($"{HdmiKeyCodePrefix}{input}", FailureKind.TvInputSwitchFailed);

    public static AdbKeyPress Sleep { get; } = new(SleepKeyCode, FailureKind.TvPowerOffFailed);

    public static AdbKeyPress Home { get; } = new(HomeKeyCode, FailureKind.TvSourceRestoreFailed);

    public static AdbKeyPress Confirm { get; } = new(ConfirmKeyCode, FailureKind.SteamLinkFailed);

    public static AdbKeyPress WakeUp { get; } = new(WakeUpKeyCode, FailureKind.TvUnreachable);
}

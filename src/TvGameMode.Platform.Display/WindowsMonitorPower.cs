using System.Runtime.InteropServices;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Results;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.UI.Input.KeyboardAndMouse;

namespace TvGameMode.Platform.Display;

internal sealed class WindowsMonitorPower : IMonitorPower
{
    private const int PowerOff = 2;
    private const int WakeNudge = 1;

    public Task<StepResult> TurnOffAsync(CancellationToken cancellationToken)
    {
        var posted = PInvoke.PostMessage(HWND.HWND_BROADCAST, PInvoke.WM_SYSCOMMAND, PInvoke.SC_MONITORPOWER, PowerOff);
        return Task.FromResult(posted ? StepResult.Success : Failed());
    }

    public Task<StepResult> TurnOnAsync(CancellationToken cancellationToken)
    {
        ReadOnlySpan<INPUT> moves = [MouseMove(WakeNudge), MouseMove(-WakeNudge)];
        var sent = PInvoke.SendInput(moves, Marshal.SizeOf<INPUT>());
        return Task.FromResult(sent == moves.Length ? StepResult.Success : Failed());
    }

    private static INPUT MouseMove(int offset) =>
        new()
        {
            type = INPUT_TYPE.INPUT_MOUSE,
            Anonymous = new() { mi = new MOUSEINPUT { dx = offset, dwFlags = MOUSE_EVENT_FLAGS.MOUSEEVENTF_MOVE } },
        };

    private static StepResult Failed() =>
        StepResult.Failed(new StepFailure(FailureKind.MonitorPowerFailed));
}

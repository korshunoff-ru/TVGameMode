using TvGameMode.Core.Domain;
using TvGameMode.Core.Tests.Support;

namespace TvGameMode.Core.Tests.Coordination;

public sealed class ResponsivenessTests
{
    private static readonly TimeSpan CallerBudget = TimeSpan.FromSeconds(2);

    private readonly CoordinatorFixture _fixture = new();

    [Fact]
    public async Task Starting_a_switch_returns_control_while_a_native_call_is_still_blocking()
    {
        using var release = new ManualResetEventSlim();
        _fixture.Switch.Display.BlockingSnapshot = release;

        var (call, switchTask) = StartSwitch();
        var returned = await Task.WhenAny(call, Task.Delay(CallerBudget));

        returned.ShouldBe(call);
        switchTask().IsCompleted.ShouldBeFalse();
        release.Set();
        await switchTask();
    }

    [Fact]
    public async Task Switch_state_is_busy_while_the_native_call_blocks_and_idle_afterwards()
    {
        using var release = new ManualResetEventSlim();
        _fixture.Switch.Display.BlockingSnapshot = release;

        var (call, switchTask) = StartSwitch();
        await Task.WhenAny(call, Task.Delay(CallerBudget));

        _fixture.Coordinator.State.IsSwitching.ShouldBeTrue();
        release.Set();
        await switchTask();
        _fixture.Coordinator.State.IsSwitching.ShouldBeFalse();
    }

    private (Task Call, Func<Task> SwitchTask) StartSwitch()
    {
        Task? switchTask = null;
        var call = Task.Run(() =>
        {
            switchTask = _fixture.Coordinator.SwitchAsync(Mode.Tv, CancellationToken.None);
        });
        return (call, () => switchTask ?? throw new InvalidOperationException("The switch call has not returned"));
    }
}

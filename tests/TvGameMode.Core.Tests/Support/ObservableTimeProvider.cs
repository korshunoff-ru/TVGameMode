using Microsoft.Extensions.Time.Testing;

namespace TvGameMode.Core.Tests.Support;

public sealed class ObservableTimeProvider : FakeTimeProvider
{
    private const int MaxYields = 5_000;

    private int _createdTimers;

    public int CreatedTimers => Volatile.Read(ref _createdTimers);

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var timer = base.CreateTimer(callback, state, dueTime, period);
        Interlocked.Increment(ref _createdTimers);
        return timer;
    }

    public async Task AdvanceWhenTimerCreatedAsync(int timerCount, TimeSpan amount)
    {
        await WaitForTimersAsync(timerCount);
        Advance(amount);
    }

    public async Task AdvanceUntilCompletedAsync(Task task, TimeSpan step)
    {
        for (var attempt = 0; attempt < MaxYields && !task.IsCompleted; attempt++)
        {
            await Task.Delay(1);
            Advance(step);
        }
    }

    public async Task WaitForTimersAsync(int timerCount)
    {
        for (var attempt = 0; attempt < MaxYields && CreatedTimers < timerCount; attempt++)
            await Task.Delay(1);

        CreatedTimers.ShouldBeGreaterThanOrEqualTo(timerCount);
    }
}

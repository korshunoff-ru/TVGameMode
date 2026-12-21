using Microsoft.Extensions.Time.Testing;

namespace TvGameMode.Core.Tests.Support;

public sealed class ObservableTimeProvider : FakeTimeProvider
{
    private const int MaxYields = 10_000;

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

    public async Task WaitForTimersAsync(int timerCount)
    {
        for (var attempt = 0; attempt < MaxYields && CreatedTimers < timerCount; attempt++)
            await Task.Yield();

        CreatedTimers.ShouldBeGreaterThanOrEqualTo(timerCount);
    }
}

using System.Collections.Concurrent;
using Microsoft.Extensions.Time.Testing;

namespace TvGameMode.Tv.Tests.Support;

public sealed class DrivenTimeProvider : FakeTimeProvider
{
    private const int MaxSpins = 1_000_000;

    private readonly ConcurrentQueue<TimeSpan> _dueTimes = new();

    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
    {
        var timer = base.CreateTimer(callback, state, dueTime, period);
        _dueTimes.Enqueue(dueTime);
        return timer;
    }

    public async Task<T> DriveAsync<T>(Task<T> task, params TimeSpan[] advanceOnDelays)
    {
        await DriveAsync((Task)task, advanceOnDelays);
        return await task;
    }

    public async Task DriveAsync(Task task, params TimeSpan[] advanceOnDelays)
    {
        for (var spin = 0; spin < MaxSpins && !task.IsCompleted; spin++)
        {
            if (_dueTimes.TryDequeue(out var due) && advanceOnDelays.Contains(due))
                Advance(due);
            else
                await Task.Yield();
        }

        task.IsCompleted.ShouldBeTrue();
    }
}

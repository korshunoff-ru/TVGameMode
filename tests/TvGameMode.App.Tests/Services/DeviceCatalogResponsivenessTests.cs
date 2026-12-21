using TvGameMode.App.Tests.Support;

namespace TvGameMode.App.Tests.Services;

public sealed class DeviceCatalogResponsivenessTests : IDisposable
{
    private static readonly TimeSpan CallerBudget = TimeSpan.FromSeconds(2);

    private readonly ShellFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    [Fact]
    public async Task Refresh_returns_control_while_the_display_query_is_still_blocking()
    {
        using var release = new ManualResetEventSlim();
        _fixture.Coordinator.Switch.Display.BlockingList = release;

        Task? refresh = null;
        var call = Task.Run(() =>
        {
            refresh = _fixture.Catalog.RefreshAsync();
        });
        var returned = await Task.WhenAny(call, Task.Delay(CallerBudget));

        returned.ShouldBe(call);
        refresh!.IsCompleted.ShouldBeFalse();
        release.Set();
        await refresh;
    }

    [Fact]
    public async Task Finished_refresh_publishes_the_new_devices_once()
    {
        var changes = 0;
        _fixture.Catalog.Changed += (_, _) => changes++;

        await _fixture.Catalog.RefreshAsync();

        changes.ShouldBe(1);
    }

    [Fact]
    public async Task Display_change_event_refreshes_the_list_in_the_background()
    {
        var refreshed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        _fixture.Catalog.Changed += (_, _) => refreshed.TrySetResult();

        _fixture.Coordinator.Switch.Display.RaiseDisplaysChanged();

        var finished = await Task.WhenAny(refreshed.Task, Task.Delay(CallerBudget));
        finished.ShouldBe(refreshed.Task);
    }
}

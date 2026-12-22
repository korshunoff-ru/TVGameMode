using TvGameMode.App.Hosting;
using TvGameMode.App.Tests.Support;

namespace TvGameMode.App.Tests.Hosting;

public sealed class AutoUpdateServiceTests : IDisposable
{
    private readonly ShellFixture _fixture = new();
    private readonly AutoUpdateService _service;

    public AutoUpdateServiceTests() =>
        _service = new AutoUpdateService(_fixture.Updates, _fixture.Coordinator.Store, _fixture.Coordinator.Coordinator, _fixture.Time);

    public void Dispose()
    {
        _service.Dispose();
        _fixture.Dispose();
    }

    [Fact]
    public async Task Updates_are_checked_at_startup_and_then_once_a_day()
    {
        var timers = _fixture.Time.CreatedTimers;
        await _service.StartAsync(CancellationToken.None);
        await _fixture.Time.WaitForTimersAsync(timers + 1);
        _fixture.Releases.Requests.ShouldBe(1);

        _fixture.Time.Advance(TimeSpan.FromDays(1));
        await _fixture.Time.WaitForTimersAsync(timers + 2);

        _fixture.Releases.Requests.ShouldBe(2);
    }

    [Fact]
    public async Task Nothing_is_checked_when_the_user_turned_it_off()
    {
        _fixture.AppPage.AutoUpdate = false;
        var timers = _fixture.Time.CreatedTimers;

        await _service.StartAsync(CancellationToken.None);
        await _fixture.Time.WaitForTimersAsync(timers + 1);

        _fixture.Releases.Requests.ShouldBe(0);
    }
}

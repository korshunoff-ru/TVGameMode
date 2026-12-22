using Microsoft.Extensions.Logging.Abstractions;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tests.Support.Fakes;
using TvGameMode.Core.Updates;

namespace TvGameMode.Core.Tests.Updates;

public sealed class UpdateServiceTests
{
    private readonly FakeReleaseFeed _feed = new();
    private readonly FakeUpdatePackages _packages = new();

    [Fact]
    public async Task Newer_release_is_downloaded_and_waits_for_the_next_start()
    {
        _feed.Offer("1.0.0", "1.2.0", "1.1.0");

        var state = await CheckAsync("1.0.0");

        state.ShouldBe(new UpdateState(UpdateStage.Ready, ReleaseVersion.Parse("1.2.0")));
        _packages.Downloaded.ShouldHaveSingleItem().Version.ToString().ShouldBe("1.2.0");
    }

    [Fact]
    public async Task Same_version_is_the_latest_one()
    {
        _feed.Offer("1.0.0");

        (await CheckAsync("1.0.0")).Stage.ShouldBe(UpdateStage.UpToDate);
        _packages.Downloaded.ShouldBeEmpty();
    }

    [Fact]
    public async Task Prerelease_is_not_offered_to_a_stable_version()
    {
        _feed.Offer("1.1.0-beta.1");

        (await CheckAsync("1.0.0")).Stage.ShouldBe(UpdateStage.UpToDate);
    }

    [Fact]
    public async Task Prerelease_is_offered_to_a_prerelease()
    {
        _feed.Offer("0.1.0-alpha.3");

        (await CheckAsync("0.1.0-alpha.2")).Stage.ShouldBe(UpdateStage.Ready);
    }

    [Fact]
    public async Task Package_that_is_already_downloaded_is_not_downloaded_again()
    {
        _feed.Offer("1.1.0");
        _packages.Ready = ReleaseVersion.Parse("1.1.0");

        (await CheckAsync("1.0.0")).Stage.ShouldBe(UpdateStage.Ready);
        _packages.Downloaded.ShouldBeEmpty();
    }

    [Fact]
    public async Task No_network_is_reported_as_a_failed_check()
    {
        _feed.Outcome = Result.Fail<IReadOnlyList<Release>>(new StepFailure(FailureKind.UpdateFeedUnavailable));

        (await CheckAsync("1.0.0")).Stage.ShouldBe(UpdateStage.Failed);
    }

    [Fact]
    public async Task Damaged_package_is_not_ready()
    {
        _feed.Offer("1.1.0");
        _packages.Result = StepResult.Failed(new StepFailure(FailureKind.UpdateDamaged));

        (await CheckAsync("1.0.0")).Stage.ShouldBe(UpdateStage.Failed);
    }

    [Fact]
    public async Task Build_that_cannot_replace_itself_does_not_ask_the_feed()
    {
        (await CheckAsync("1.0.0", canUpdate: false)).Stage.ShouldBe(UpdateStage.Idle);
        _feed.Requests.ShouldBe(0);
    }

    private async Task<UpdateState> CheckAsync(string installed, bool canUpdate = true)
    {
        var app = new InstalledApp(ReleaseVersion.Parse(installed)!, "app.exe", canUpdate);
        using var service = new UpdateService(app, _feed, _packages, NullLogger<UpdateService>.Instance);
        await service.CheckAsync(CancellationToken.None);
        return service.State;
    }
}

using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.App.ViewModels.Settings;

namespace TvGameMode.App.Tests.Settings;

public sealed class AboutViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    private AboutViewModel About => _fixture.AppPage.About;

    [Fact]
    public async Task Check_reports_the_latest_version_in_the_row()
    {
        About.UpdateStatus.ShouldBeNull();

        await About.CheckUpdatesCommand.ExecuteAsync(null);

        About.UpdateStatus.ShouldBe(new RowStatus(Strings.UpdateLatest, RowTone.Success));
        _fixture.Toasts.Toasts.ShouldBeEmpty();
    }

    [Fact]
    public async Task Check_works_when_automatic_updates_are_off()
    {
        _fixture.AppPage.AutoUpdate = false;
        _fixture.Releases.Offer("2.0.0");

        await About.CheckUpdatesCommand.ExecuteAsync(null);

        About.UpdateStatus!.Text.ShouldContain("2.0.0");
        _fixture.Coordinator.Store.Current.App.AutoUpdate.ShouldBeFalse();
    }
}

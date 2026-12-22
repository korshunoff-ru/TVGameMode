using NSubstitute;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Shell;
using TvGameMode.Core.Results;

namespace TvGameMode.App.Tests.Shell;

public sealed class HeaderUpdateViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public void Dispose() => _fixture.Dispose();

    private HeaderUpdateViewModel Update => _fixture.Header.Update;

    [Fact]
    public async Task Latest_version_offers_nothing()
    {
        await _fixture.Updates.FindAsync(CancellationToken.None);

        Update.IsOffered.ShouldBeFalse();
    }

    [Fact]
    public async Task Offered_version_is_downloaded_and_the_app_restarts()
    {
        await OfferAsync();
        Update.OfferText.ShouldContain("2.0.0");
        _fixture.Handover.TryHandOverAsync(Arg.Any<IReadOnlyList<string>>()).Returns(true);

        await Update.InstallCommand.ExecuteAsync(null);

        _fixture.Packages.Downloaded.ShouldHaveSingleItem();
        await _fixture.Lifecycle.Received(1).ExitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Failed_download_keeps_the_app_running_and_is_reported()
    {
        await OfferAsync();
        _fixture.Packages.Result = StepResult.Failed(new StepFailure(FailureKind.UpdateDownloadFailed));

        await Update.InstallCommand.ExecuteAsync(null);

        _fixture.Toasts.Toasts.ShouldHaveSingleItem();
        await _fixture.Lifecycle.DidNotReceive().ExitAsync(Arg.Any<CancellationToken>());
    }

    private Task OfferAsync()
    {
        _fixture.Releases.Offer("2.0.0");
        return _fixture.Updates.FindAsync(CancellationToken.None);
    }
}

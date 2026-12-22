using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.Core.Results;

namespace TvGameMode.App.Tests.SmartTv;

public sealed class AdbToolsViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public AdbToolsViewModelTests()
    {
        _fixture.Pages.OpenSettings(null);
    }

    public void Dispose() => _fixture.Dispose();

    private ViewModels.SmartTv.AdbToolsViewModel Tools => _fixture.TvConnection.AdbTools;

    [Fact]
    public void Missing_adb_offers_the_download()
    {
        Tools.IsMissing.ShouldBeTrue();
    }

    [Fact]
    public void Installed_adb_hides_the_download_offer()
    {
        _fixture.Toolchain.IsDefaultInstalled = true;
        _fixture.TvConnection.Pairing.AdbPath = string.Empty;

        Tools.IsMissing.ShouldBeFalse();
    }

    [Fact]
    public void Existing_custom_adb_executable_hides_the_download_offer()
    {
        _fixture.Files.Add(@"C:\Tools\adb.exe");
        _fixture.Toolchain.InstalledPaths.Add(@"C:\Tools\adb.exe");

        _fixture.TvConnection.Pairing.AdbPath = @"C:\Tools\adb.exe";

        Tools.IsMissing.ShouldBeFalse();
    }

    [Fact]
    public async Task Successful_download_installs_adb()
    {
        await Tools.DownloadCommand.ExecuteAsync(null);

        _fixture.Toolchain.InstallCount.ShouldBe(1);
        Tools.IsMissing.ShouldBeFalse();
        Tools.FailureText.ShouldBeNull();
    }

    [Fact]
    public async Task Failed_download_keeps_the_offer_and_shows_an_error()
    {
        _fixture.Toolchain.InstallResult = StepResult.Failed(new StepFailure(FailureKind.AdbNotInstalled));

        await Tools.DownloadCommand.ExecuteAsync(null);

        Tools.IsMissing.ShouldBeTrue();
        Tools.FailureText.ShouldBe(Strings.ToastAdbDownloadFailedBody);
    }

    [Fact]
    public async Task Download_can_be_retried_after_a_failure()
    {
        _fixture.Toolchain.InstallResult = StepResult.Failed(new StepFailure(FailureKind.AdbNotInstalled));
        await Tools.DownloadCommand.ExecuteAsync(null);
        _fixture.Toolchain.InstallResult = StepResult.Success;

        await Tools.DownloadCommand.ExecuteAsync(null);

        Tools.IsMissing.ShouldBeFalse();
    }

    [Fact]
    public void License_link_opens_the_page_of_the_toolchain()
    {
        Tools.OpenLicenseCommand.Execute(null);

        _fixture.Links.Opened.ShouldBe([_fixture.Toolchain.LicenseAddress]);
    }
}

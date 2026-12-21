using TvGameMode.App.Resources;
using TvGameMode.App.Tests.Support;
using TvGameMode.App.ViewModels.Toasts;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Results;

namespace TvGameMode.App.Tests.SmartTv;

public sealed class AdbToolsViewModelTests : IDisposable
{
    private readonly ShellFixture _fixture = new();

    public AdbToolsViewModelTests()
    {
        _fixture.Pages.OpenSettings(null);
        _fixture.SmartTv.Platform = TvPlatform.Android;
    }

    public void Dispose() => _fixture.Dispose();

    private ViewModels.SmartTv.AdbToolsViewModel Tools => _fixture.SmartTv.AdbTools;

    [Fact]
    public void Missing_adb_on_the_android_platform_offers_the_download()
    {
        Tools.IsMissing.ShouldBeTrue();
        Tools.LicenseText.ShouldContain("https://example.test/license");
    }

    [Fact]
    public void Other_platforms_never_ask_for_adb()
    {
        _fixture.SmartTv.Platform = TvPlatform.Webos;

        Tools.IsMissing.ShouldBeFalse();
    }

    [Fact]
    public void Installed_adb_hides_the_download_offer()
    {
        _fixture.Toolchain.IsDefaultInstalled = true;
        _fixture.SmartTv.Pairing.AdbPath = string.Empty;

        Tools.IsMissing.ShouldBeFalse();
    }

    [Fact]
    public void Existing_custom_adb_executable_hides_the_download_offer()
    {
        _fixture.Toolchain.InstalledPaths.Add(@"C:\Tools\adb.exe");

        _fixture.SmartTv.Pairing.AdbPath = @"C:\Tools\adb.exe";

        Tools.IsMissing.ShouldBeFalse();
    }

    [Fact]
    public async Task Successful_download_installs_adb_and_reports_success()
    {
        await Tools.DownloadCommand.ExecuteAsync(null);

        _fixture.Toolchain.InstallCount.ShouldBe(1);
        Tools.IsMissing.ShouldBeFalse();
        _fixture.Toasts.Toasts.Last().Kind.ShouldBe(ToastKind.Success);
        _fixture.Toasts.Toasts.Last().Title.ShouldBe(Strings.ToastAdbInstalledTitle);
    }

    [Fact]
    public async Task Failed_download_keeps_the_offer_and_shows_an_error()
    {
        _fixture.Toolchain.InstallResult = StepResult.Failed(new StepFailure(FailureKind.AdbNotInstalled));

        await Tools.DownloadCommand.ExecuteAsync(null);

        Tools.IsMissing.ShouldBeTrue();
        _fixture.Toasts.Toasts.Last().Kind.ShouldBe(ToastKind.Error);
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
}

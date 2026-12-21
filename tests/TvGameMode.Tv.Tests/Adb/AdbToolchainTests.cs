using TvGameMode.Tv.AndroidAdb;
using TvGameMode.Tv.AndroidAdb.PlatformTools;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Adb;

public sealed class AdbToolchainTests
{
    private static readonly AdbPaths Paths = new(@"C:\data");

    [Fact]
    public void Downloaded_copy_is_checked_when_no_custom_path_is_set()
    {
        var toolchain = new AdbToolchain(Installer(), Paths, new StubFileProbe(true));

        toolchain.IsInstalled(null).ShouldBeTrue();
        toolchain.IsInstalled("  ").ShouldBeTrue();
    }

    [Fact]
    public void Missing_downloaded_copy_is_reported_as_not_installed()
    {
        new AdbToolchain(Installer(), Paths, new StubFileProbe(false)).IsInstalled(null).ShouldBeFalse();
    }

    [Fact]
    public void Custom_path_is_checked_instead_of_the_downloaded_copy()
    {
        var probe = new PathProbe(@"C:\Tools\adb.exe");
        var toolchain = new AdbToolchain(Installer(), Paths, probe);

        toolchain.IsInstalled(@"C:\Tools\adb.exe").ShouldBeTrue();
        toolchain.IsInstalled(@"C:\Other\adb.exe").ShouldBeFalse();
        toolchain.IsInstalled(null).ShouldBeFalse();
    }

    [Fact]
    public void License_address_points_to_the_platform_tools_page()
    {
        new AdbToolchain(Installer(), Paths, new StubFileProbe(true)).LicenseAddress.ToString().ShouldBe(PlatformToolsSource.LicenseUrl);
    }

    private static PlatformToolsInstaller Installer() => new(new OfflineDownloader(), Paths);

    private sealed class OfflineDownloader : IPackageDownloader
    {
        public Task<bool> DownloadAsync(Uri source, Stream destination, CancellationToken cancellationToken) => Task.FromResult(false);
    }

    private sealed class PathProbe(string existing) : TvGameMode.Core.Ports.IFileProbe
    {
        public bool Exists(string path) => path == existing;
    }
}

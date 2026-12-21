using System.IO.Compression;
using TvGameMode.Core.Results;
using TvGameMode.Tv.AndroidAdb;
using TvGameMode.Tv.AndroidAdb.PlatformTools;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Adb;

public sealed class PlatformToolsInstallerTests
{
    [Fact]
    public async Task Archive_from_google_is_extracted_so_that_adb_is_where_the_locator_expects_it()
    {
        using var directory = new TempDirectory();
        var paths = new AdbPaths(directory.Path);
        var downloader = new StubDownloader(CreateArchive());

        var result = await new PlatformToolsInstaller(downloader, paths).InstallAsync(CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        File.Exists(paths.Executable).ShouldBeTrue();
        downloader.RequestedSource?.Host.ShouldBe("dl.google.com");
        downloader.RequestedSource?.Scheme.ShouldBe("https");
    }

    [Fact]
    public async Task Failed_download_reports_missing_adb()
    {
        using var directory = new TempDirectory();

        var result = await new PlatformToolsInstaller(new StubDownloader(null), new AdbPaths(directory.Path)).InstallAsync(CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.AdbNotInstalled);
    }

    [Fact]
    public async Task Corrupt_archive_reports_missing_adb()
    {
        using var directory = new TempDirectory();
        var downloader = new StubDownloader([1, 2, 3, 4]);

        var result = await new PlatformToolsInstaller(downloader, new AdbPaths(directory.Path)).InstallAsync(CancellationToken.None);

        result.Failure?.Kind.ShouldBe(FailureKind.AdbNotInstalled);
    }

    private static byte[] CreateArchive()
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            using var entry = archive.CreateEntry("platform-tools/adb.exe").Open();
            entry.WriteByte(0x4D);
        }

        return stream.ToArray();
    }

    private sealed class StubDownloader(byte[]? content) : IPackageDownloader
    {
        public Uri? RequestedSource { get; private set; }

        public async Task<bool> DownloadAsync(Uri source, Stream destination, CancellationToken cancellationToken)
        {
            RequestedSource = source;
            if (content is null)
                return false;

            await destination.WriteAsync(content, cancellationToken);
            return true;
        }
    }
}

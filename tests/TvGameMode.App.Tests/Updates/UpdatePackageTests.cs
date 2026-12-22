using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using TvGameMode.Core.Results;
using TvGameMode.Core.Tests.Support.Fakes;
using TvGameMode.Core.Updates;
using TvGameMode.Platform.Shell.Updates;

namespace TvGameMode.App.Tests.Updates;

public sealed class UpdatePackageTests : IDisposable
{
    private const string NewVersion = "1.1.0";

    private readonly string _folder = Path.Combine(Path.GetTempPath(), "TvGameModeTests", Guid.NewGuid().ToString("N"));
    private readonly StubHttpHandler _http = new();
    private readonly UpdatePaths _paths;
    private readonly string _target;

    public UpdatePackageTests()
    {
        _paths = new UpdatePaths(Path.Combine(_folder, "updates"));
        _target = Path.Combine(_folder, "app", "TvGameMode.App.exe");
        Directory.CreateDirectory(Path.GetDirectoryName(_target)!);
        File.WriteAllText(_target, "old");
    }

    public void Dispose()
    {
        _http.Dispose();
        Directory.Delete(_folder, recursive: true);
    }

    [Fact]
    public async Task Verified_package_is_staged_and_replaces_the_old_version()
    {
        Publish(PackageOf("new"));
        (await DownloadAsync()).IsSuccess.ShouldBeTrue();

        var staged = CreateStager("1.0.0").Stage();
        new UpdateInstaller(_paths).Install(staged!, _target);

        File.ReadAllText(_target).ShouldBe("new");
    }

    [Fact]
    public async Task Damaged_package_is_deleted_and_never_staged()
    {
        Publish(PackageOf("new"), checksum: new string('0', SHA256.HashSizeInBytes * 2));

        var result = await DownloadAsync();

        result.Failure!.Kind.ShouldBe(FailureKind.UpdateDamaged);
        File.Exists(_paths.Partial).ShouldBeFalse();
        CreateStager("1.0.0").Stage().ShouldBeNull();
    }

    [Fact]
    public async Task Package_changed_after_the_download_is_not_staged()
    {
        Publish(PackageOf("new"));
        await DownloadAsync();
        await File.AppendAllTextAsync(_paths.PackageOf(NewVersion), "tampered");

        CreateStager("1.0.0").Stage().ShouldBeNull();
    }

    [Fact]
    public async Task Package_is_offered_only_once_so_a_failed_update_does_not_repeat()
    {
        Publish(PackageOf("new"));
        await DownloadAsync();
        CreateStager("1.0.0").Stage().ShouldNotBeNull();

        CreateStager("1.0.0").Stage().ShouldBeNull();
    }

    [Fact]
    public async Task Version_that_is_already_installed_is_not_staged()
    {
        Publish(PackageOf("new"));
        await DownloadAsync();

        CreateStager(NewVersion).Stage().ShouldBeNull();
    }

    [Fact]
    public async Task Missing_file_is_a_failed_download()
    {
        (await DownloadAsync()).Failure!.Kind.ShouldBe(FailureKind.UpdateDownloadFailed);
    }

    [Fact]
    public async Task Failed_copy_brings_the_previous_files_back()
    {
        Publish(PackageOf("new", "z-library.dll"));
        await DownloadAsync();
        var staged = CreateStager("1.0.0").Stage()!;
        var locked = Path.Combine(Path.GetDirectoryName(_target)!, "z-library.dll");
        await File.WriteAllTextAsync(locked, "old library");

        using (new FileStream(locked, FileMode.Open, FileAccess.Read, FileShare.Read))
            Should.Throw<IOException>(() => new UpdateInstaller(_paths).Install(staged, _target));

        File.ReadAllText(_target).ShouldBe("old");
    }

    private Task<StepResult> DownloadAsync()
    {
        var http = new UpdateHttpClient(new HttpClient(_http), TimeProvider.System);
        return new UpdatePackages(http, _paths).DownloadAsync(FakeReleaseFeed.ReleaseOf(NewVersion), CancellationToken.None);
    }

    private UpdateStager CreateStager(string installed) =>
        new(_paths, new InstalledApp(ReleaseVersion.Parse(installed)!, _target, CanUpdate: true));

    private void Publish(byte[] package, string? checksum = null)
    {
        _http.Files[$"/{NewVersion}.zip"] = package;
        _http.Files[$"/{NewVersion}.zip.sha256"] = Encoding.ASCII.GetBytes($"{checksum ?? Convert.ToHexString(SHA256.HashData(package)).ToLowerInvariant()}  package.zip");
    }

    private static byte[] PackageOf(string content, string? library = null)
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create))
        {
            Write(archive, "TvGameMode.App.exe", content);
            if (library is not null)
                Write(archive, library, content);
        }

        return stream.ToArray();
    }

    private static void Write(ZipArchive archive, string name, string content)
    {
        using var writer = new StreamWriter(archive.CreateEntry(name).Open());
        writer.Write(content);
    }
}

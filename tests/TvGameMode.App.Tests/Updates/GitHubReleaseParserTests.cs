using TvGameMode.Platform.Shell.Updates;

namespace TvGameMode.App.Tests.Updates;

public sealed class GitHubReleaseParserTests
{
    [Fact]
    public void Release_with_a_package_and_its_checksum_is_read()
    {
        var json = $"[{ReleaseJson("v0.2.0", "TvGameMode-0.2.0-portable-win-x64.zip", "TvGameMode-0.2.0-portable-win-x64.zip.sha256")}]";

        var release = GitHubReleaseParser.Parse(json).ShouldHaveSingleItem();

        release.Version.ToString().ShouldBe("0.2.0");
        release.Package.AbsolutePath.ShouldEndWith(".zip");
        release.Checksum.AbsolutePath.ShouldEndWith(".sha256");
    }

    [Fact]
    public void Release_without_a_checksum_or_a_version_is_skipped()
    {
        var json = $"[{ReleaseJson("v0.2.0", "TvGameMode-0.2.0-portable-win-x64.zip")},{ReleaseJson("nightly")}]";

        GitHubReleaseParser.Parse(json).ShouldBeEmpty();
    }

    [Fact]
    public void Draft_is_skipped()
    {
        var json = $"[{ReleaseJson("v0.2.0", "a-portable-win-x64.zip", "a-portable-win-x64.zip.sha256").Replace("false", "true", StringComparison.Ordinal)}]";

        GitHubReleaseParser.Parse(json).ShouldBeEmpty();
    }

    private static string ReleaseJson(string tag, params string[] assets)
    {
        var list = string.Join(',', assets.Select(name => $$"""{"name":"{{name}}","browser_download_url":"https://example.test/{{name}}"}"""));
        return $$"""{"tag_name":"{{tag}}","draft":false,"assets":[{{list}}]}""";
    }
}

using TvGameMode.Platform.Shell.Updates;

namespace TvGameMode.App.Tests.Updates;

public sealed class GitHubReleaseParserTests
{
    [Fact]
    public void Release_page_gives_the_version_and_the_download_addresses()
    {
        var release = GitHubReleaseParser.Parse(Feed("https://github.com/owner/app/releases/tag/v0.2.0-alpha.1")).ShouldHaveSingleItem();

        release.Version.ToString().ShouldBe("0.2.0-alpha.1");
        release.Package.AbsoluteUri.ShouldBe("https://github.com/owner/app/releases/download/v0.2.0-alpha.1/TvGameMode-0.2.0-alpha.1-portable-win-x64.zip");
        release.Checksum.AbsoluteUri.ShouldBe(release.Package.AbsoluteUri + ".sha256");
    }

    [Theory]
    [InlineData("https://github.com/owner/app/releases/tag/nightly")]
    [InlineData("https://github.com/owner/app/commits")]
    [InlineData("http://github.com/owner/app/releases/tag/v0.2.0")]
    public void Entry_that_is_not_a_secure_versioned_release_is_skipped(string address) =>
        GitHubReleaseParser.Parse(Feed(address)).ShouldBeEmpty();

    private static string Feed(string address) =>
        $"""<feed xmlns="http://www.w3.org/2005/Atom"><entry><link rel="alternate" href="{address}"/></entry></feed>""";
}

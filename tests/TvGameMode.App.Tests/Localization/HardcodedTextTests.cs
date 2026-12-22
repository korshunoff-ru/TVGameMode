using System.Text.RegularExpressions;
using TvGameMode.App.Tests.Support;

namespace TvGameMode.App.Tests.Localization;

public sealed partial class HardcodedTextTests
{
    private static readonly string[] SourceExtensions = [".cs", ".xaml"];
    private static readonly string[] IgnoredDirectories = [$"{System.IO.Path.DirectorySeparatorChar}obj{System.IO.Path.DirectorySeparatorChar}", $"{System.IO.Path.DirectorySeparatorChar}bin{System.IO.Path.DirectorySeparatorChar}"];

    [Fact]
    public void Source_code_contains_no_cyrillic_text_outside_the_resource_files()
    {
        var offenders = Directory.EnumerateFiles(RepositoryFiles.Path("src"), "*", SearchOption.AllDirectories)
            .Where(path => SourceExtensions.Contains(System.IO.Path.GetExtension(path)))
            .Where(path => !IgnoredDirectories.Any(path.Contains))
            .Where(path => CyrillicPattern().IsMatch(File.ReadAllText(path)))
            .Select(path => System.IO.Path.GetRelativePath(RepositoryFiles.Root, path))
            .Order()
            .ToList();

        offenders.ShouldBeEmpty();
    }

    [GeneratedRegex(@"[Ѐ-ӿ]")]
    private static partial Regex CyrillicPattern();
}

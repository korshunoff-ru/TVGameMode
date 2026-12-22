using System.Text.RegularExpressions;
using System.Xml.Linq;
using TvGameMode.App.Tests.Support;

namespace TvGameMode.App.Tests.Localization;

public sealed partial class TranslationCompletenessTests
{
    private const string NeutralFileName = "Strings.resx";
    private const string TranslationPattern = "Strings.*.resx";

    private static readonly string ResourcesDirectory = RepositoryFiles.Path("src", "TvGameMode.App", "Resources");

    public static TheoryData<string> Translations()
    {
        var data = new TheoryData<string>();
        foreach (var path in Directory.GetFiles(ResourcesDirectory, TranslationPattern))
            data.Add(System.IO.Path.GetFileName(path));

        return data;
    }

    [Theory]
    [MemberData(nameof(Translations))]
    public void Translation_has_every_key_of_the_neutral_file(string fileName)
    {
        var missing = Read(NeutralFileName).Keys.Except(Read(fileName).Keys).Order().ToList();

        missing.ShouldBeEmpty();
    }

    [Theory]
    [MemberData(nameof(Translations))]
    public void Translation_has_no_keys_missing_from_the_neutral_file(string fileName)
    {
        var extra = Read(fileName).Keys.Except(Read(NeutralFileName).Keys).Order().ToList();

        extra.ShouldBeEmpty();
    }

    [Theory]
    [MemberData(nameof(Translations))]
    public void Translation_keeps_the_placeholders_of_the_neutral_text(string fileName)
    {
        var neutral = Read(NeutralFileName);
        var translated = Read(fileName);

        var broken = neutral.Keys.Where(key => translated.ContainsKey(key) && Placeholders(neutral[key]) != Placeholders(translated[key])).Order().ToList();

        broken.ShouldBeEmpty();
    }

    [Fact]
    public void No_text_is_empty_in_the_neutral_file()
    {
        Read(NeutralFileName).Where(pair => string.IsNullOrEmpty(pair.Value)).Select(pair => pair.Key).ShouldBeEmpty();
    }

    private static Dictionary<string, string> Read(string fileName) =>
        XDocument.Load(System.IO.Path.Combine(ResourcesDirectory, fileName))
            .Root!.Elements("data")
            .ToDictionary(item => (string)item.Attribute("name")!, item => (string?)item.Element("value") ?? string.Empty);

    private static string Placeholders(string text) =>
        string.Join(',', PlaceholderPattern().Matches(text).Select(match => match.Value).Order());

    [GeneratedRegex(@"\{\d+\}")]
    private static partial Regex PlaceholderPattern();
}

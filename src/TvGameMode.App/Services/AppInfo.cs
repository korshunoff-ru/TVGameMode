using System.Reflection;

namespace TvGameMode.App.Services;

public sealed class AppInfo
{
    private const char BuildMetadataSeparator = '+';

    public static Uri ProjectAddress { get; } = new("https://github.com/korshunoff-ru/TVGameMode");

    public string Version { get; } = Format(
        Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion);

    public static string Format(string? informationalVersion) =>
        string.IsNullOrWhiteSpace(informationalVersion)
            ? string.Empty
            : $"v{informationalVersion.Split(BuildMetadataSeparator)[0]}";
}

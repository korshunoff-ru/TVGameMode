using System.Reflection;

namespace TvGameMode.App.Services;

public sealed class AppInfo
{
    private const char BuildMetadataSeparator = '+';

    public string VersionText { get; } = Format(
        Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion);

    public static string Format(string? informationalVersion) =>
        string.IsNullOrWhiteSpace(informationalVersion)
            ? string.Empty
            : $"v{informationalVersion.Split(BuildMetadataSeparator)[0]}";
}

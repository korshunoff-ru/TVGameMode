using System.Reflection;

namespace TvGameMode.App.Services;

public sealed class AppInfo
{
    public string VersionText { get; } = FormatVersion(Assembly.GetExecutingAssembly().GetName().Version);

    private static string FormatVersion(Version? version) =>
        version is null ? string.Empty : $"v{version.Major}.{version.Minor}";
}

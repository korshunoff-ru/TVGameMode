using TvGameMode.Core.Updates;

namespace TvGameMode.App.Services;

public static class InstalledAppFactory
{
    private static readonly ReleaseVersion UnknownVersion = new(new Version(), string.Empty);

    public static InstalledApp Create(AppInfo app)
    {
        var version = ReleaseVersion.Parse(app.Version);
        var executable = Environment.ProcessPath ?? string.Empty;
        return new InstalledApp(version ?? UnknownVersion, executable, version is not null && IsPortable(executable));
    }

    private static bool IsPortable(string executable) =>
        executable.Length > 0 && !File.Exists(Path.Combine(AppContext.BaseDirectory, $"{typeof(InstalledAppFactory).Assembly.GetName().Name}.dll"));
}

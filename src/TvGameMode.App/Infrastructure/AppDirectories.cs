using Microsoft.Extensions.Configuration;

namespace TvGameMode.App.Infrastructure;

public sealed record AppDirectories(string Data, string Logs)
{
    public const string DataKey = "DataDirectory";
    public const string LogsKey = "LogDirectory";

    private const string ApplicationFolderName = "TVGameMode";
    private const string LogsFolderName = "logs";

    public static AppDirectories From(IConfiguration configuration) =>
        new(
            configuration[DataKey] ?? DefaultData(),
            configuration[LogsKey] ?? DefaultLogs());

    private static string DefaultData() =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ApplicationFolderName);

    private static string DefaultLogs() =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), ApplicationFolderName, LogsFolderName);
}

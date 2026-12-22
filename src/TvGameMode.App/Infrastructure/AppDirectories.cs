using Microsoft.Extensions.Configuration;

namespace TvGameMode.App.Infrastructure;

public sealed record AppDirectories(string Data, string Logs, string Updates)
{
    public const string DataKey = "DataDirectory";
    public const string LogsKey = "LogDirectory";
    public const string UpdatesKey = "UpdateDirectory";

    private const string ApplicationFolderName = "TVGameMode";
    private const string LogsFolderName = "logs";
    private const string UpdatesFolderName = "updates";

    public static AppDirectories From(IConfiguration configuration) =>
        new(
            configuration[DataKey] ?? DefaultData(),
            configuration[LogsKey] ?? LocalFolder(LogsFolderName),
            configuration[UpdatesKey] ?? LocalFolder(UpdatesFolderName));

    private static string DefaultData() =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), ApplicationFolderName);

    private static string LocalFolder(string name) =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), ApplicationFolderName, name);
}

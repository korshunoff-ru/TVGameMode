namespace TvGameMode.App.Tests.Support;

internal static class RepositoryFiles
{
    private const string SolutionFileName = "TvGameMode.sln";

    public static string Root { get; } = FindRoot();

    public static string Path(params string[] segments) => System.IO.Path.Combine([Root, .. segments]);

    private static string FindRoot()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(System.IO.Path.Combine(directory.FullName, SolutionFileName)))
            directory = directory.Parent;

        return directory?.FullName ?? throw new InvalidOperationException("The repository root was not found");
    }
}

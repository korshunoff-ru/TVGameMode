using TvGameMode.Sandbox.Commands;

namespace TvGameMode.Sandbox.Cli;

public static class HelpText
{
    public static string Overview { get; } = string.Join(
        Environment.NewLine,
        "TV Game Mode sandbox: manual checks of platform adapters.",
        "Usage: sandbox <group> <command> [arguments]",
        string.Empty,
        DisplayCommands.Usage,
        AudioCommands.Usage,
        GamepadCommands.Usage,
        SteamCommands.Usage,
        TvCommands.Usage,
        ShellCommands.Usage,
        SecretCommands.Usage,
        InstanceCommands.Usage,
        string.Empty,
        "Run 'sandbox --help' to see this text.");
}

using TvGameMode.Core.Notifications;
using TvGameMode.Core.Ports;
using TvGameMode.Sandbox.Cli;

namespace TvGameMode.Sandbox.Commands;

public sealed class ShellCommands : ICommandGroup
{
    public const string Usage = """
        shell autostart status
        shell autostart on [--minimized]
        shell autostart off
        shell notify <topic> [--kind info|success|warning|error] [--detail <text>]
        """;

    private readonly IAutostartService _autostart;
    private readonly INotificationService _notifications;
    private readonly SandboxConsole _console;
    private readonly SubcommandTable _table;

    public ShellCommands(IAutostartService autostart, INotificationService notifications, SandboxConsole console)
    {
        _autostart = autostart;
        _notifications = notifications;
        _console = console;
        _table = new SubcommandTable(console, Usage)
            .Add("autostart", AutostartAsync)
            .Add("notify", NotifyAsync);
    }

    public Task<int> RunAsync(ArgumentList arguments, CancellationToken cancellationToken) =>
        _table.RunAsync(arguments, cancellationToken);

    private Task<int> AutostartAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        var action = arguments.RequiredPositional(0, "status|on|off");
        return Task.FromResult(action switch
        {
            "status" => ReportStatus(),
            "on" => _console.Report(_autostart.Configure(true, arguments.HasFlag("minimized"))),
            "off" => _console.Report(_autostart.Configure(false, false)),
            _ => throw new UsageException($"Unknown autostart action '{action}'"),
        });
    }

    private async Task<int> NotifyAsync(ArgumentList arguments, CancellationToken cancellationToken)
    {
        var topic = Enum.Parse<NotificationTopic>(arguments.RequiredPositional(0, "topic"), ignoreCase: true);
        var kind = arguments.OptionEnum("kind", NotificationKind.Info);
        var notification = new Notification(kind, topic, arguments.Option("detail"));
        return _console.Report(await _notifications.ShowAsync(notification, cancellationToken));
    }

    private int ReportStatus()
    {
        _console.Line($"autostart enabled: {_autostart.IsEnabled}");
        return ExitCodes.Success;
    }
}

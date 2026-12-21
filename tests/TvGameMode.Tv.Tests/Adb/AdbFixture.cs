using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tv;
using TvGameMode.Tv.AndroidAdb;
using TvGameMode.Tv.Tests.Support;

namespace TvGameMode.Tv.Tests.Adb;

public sealed class AdbFixture(bool isAdbInstalled = true, bool neverFinishes = false)
{
    public const string DataDirectory = @"C:\data";
    public const string Code = "482913";

    public FakeProcessRunner Runner { get; } = new() { NeverFinishes = neverFinishes };

    public ListLogger<AdbCommandRunner> Logger { get; } = new();

    public DrivenTimeProvider Time { get; } = new();

    public static AdbPaths Paths { get; } = new(DataDirectory);

    public static PairingRequest PairingRequest(string? code, int? pairPort) =>
        new(Ips.Tv, pairPort is { } number ? Ips.ParsePort(number) : null, code is null ? null : PairingCodeOf(code));

    public ITvController CreateController(int connectPort = 5555, string? adbPath = null)
    {
        var commands = new AdbCommandFactory(Paths, new StubFileProbe(isAdbInstalled));
        var connection = new AdbConnection(new AdbCommandRunner(Runner, commands, Logger));
        var settings = new SmartTvSettings
        {
            Platform = TvPlatform.Android,
            Ip = Ips.Tv,
            Adb = new AdbSettings { ConnectPort = Ips.ParsePort(connectPort), Path = adbPath },
        };
        return new AdbControllerFactory(connection, Time).Create(new TvConnection(settings, default(Secret?)));
    }

    public IReadOnlyList<string> CommandLines() => [.. Runner.Commands.Select(command => string.Join(' ', command.Arguments.Select(argument => argument.Value)))];

    private static PairingCode PairingCodeOf(string code) =>
        PairingCode.TryCreate(code, out var parsed) ? parsed : throw new ArgumentException(code, nameof(code));
}

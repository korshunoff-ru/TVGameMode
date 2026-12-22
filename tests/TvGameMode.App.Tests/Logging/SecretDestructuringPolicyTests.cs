using Serilog;
using TvGameMode.App.Logging;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Security;

namespace TvGameMode.App.Tests.Logging;

public sealed class SecretDestructuringPolicyTests
{
    private const string SecretText = "super-secret-client-key";
    private const string MaskedText = "******";
    private const string CodeDigits = "123456";

    private readonly LogBuffer _buffer = new();
    private readonly ILogger _logger;

    public SecretDestructuringPolicyTests() =>
        _logger = new LoggerConfiguration()
            .Destructure.With<SecretDestructuringPolicy>()
            .WriteTo.Sink(_buffer)
            .CreateLogger();

    [Fact]
    public void Secret_logged_as_a_plain_value_is_masked()
    {
        _logger.Information("Key is {Key}", new Secret(SecretText));

        Logged().ShouldNotContain(SecretText);
        Logged().ShouldContain(MaskedText);
    }

    [Fact]
    public void Secret_logged_with_destructuring_is_masked()
    {
        _logger.Information("Key is {@Key}", new Secret(SecretText));

        Logged().ShouldNotContain(SecretText);
        Logged().ShouldContain(MaskedText);
    }

    [Fact]
    public void Secret_inside_a_logged_object_is_masked()
    {
        _logger.Information("Pairing {@Pairing}", new PairingInfo("android", new Secret(SecretText)));

        Logged().ShouldNotContain(SecretText);
        Logged().ShouldContain("android");
    }

    [Fact]
    public void Pairing_code_is_masked_when_destructured()
    {
        PairingCode.TryCreate(CodeDigits, out var code).ShouldBeTrue();

        _logger.Information("Code {@Code}", code);

        Logged().ShouldNotContain(CodeDigits);
        Logged().ShouldContain(MaskedText);
    }

    private string Logged() => string.Join('\n', _buffer.Snapshot().Select(entry => entry.Message));

    private sealed record PairingInfo(string Platform, Secret Key);
}

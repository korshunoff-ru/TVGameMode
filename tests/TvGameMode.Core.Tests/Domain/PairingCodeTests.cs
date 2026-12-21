using TvGameMode.Core.Domain;

namespace TvGameMode.Core.Tests.Domain;

public sealed class PairingCodeTests
{
    private const string ArabicIndicDigits = "١٢٣٤٥٦";

    [Fact]
    public void Code_of_exactly_six_digits_is_accepted()
    {
        var isCreated = PairingCode.TryCreate("012345", out var code);

        isCreated.ShouldBeTrue();
        code.Digits.ShouldBe("012345");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("12345")]
    [InlineData("1234567")]
    [InlineData("12345a")]
    [InlineData("12 456")]
    [InlineData(ArabicIndicDigits)]
    public void Code_that_is_not_six_digits_is_rejected(string? candidate) =>
        PairingCode.TryCreate(candidate, out _).ShouldBeFalse();

    [Fact]
    public void Code_text_is_masked()
    {
        PairingCode.TryCreate("123456", out var code);

        code.ToString().ShouldBe("******");
    }
}

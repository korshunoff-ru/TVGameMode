namespace TvGameMode.Tv.AndroidAdb.Process;

public sealed record ProcessCommand(
    string FileName,
    IReadOnlyList<ProcessArgument> Arguments,
    IReadOnlyDictionary<string, string> Environment)
{
    public string Describe() => string.Join(' ', Arguments.Select(argument => argument.Displayed).Prepend(FileName));

    public string Mask(string text) =>
        Arguments.Where(argument => argument.IsSecret)
            .Aggregate(text, (masked, argument) => masked.Replace(argument.Value, argument.Displayed, StringComparison.Ordinal));
}

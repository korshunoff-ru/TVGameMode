namespace TvGameMode.Sandbox.Cli;

internal sealed class ArgumentListBuilder
{
    private const string OptionPrefix = "--";

    private readonly List<string> _positionals = [];
    private readonly Dictionary<string, string> _options = new(StringComparer.OrdinalIgnoreCase);

    public int Add(IReadOnlyList<string> tokens, int index)
    {
        var token = tokens[index];
        if (!IsOption(token))
        {
            _positionals.Add(token);
            return 1;
        }

        var hasValue = index + 1 < tokens.Count && !IsOption(tokens[index + 1]);
        _options[token[OptionPrefix.Length..]] = hasValue ? tokens[index + 1] : string.Empty;
        return hasValue ? 2 : 1;
    }

    public ArgumentList Build() => new(_positionals, _options);

    private static bool IsOption(string token) => token.StartsWith(OptionPrefix, StringComparison.Ordinal);
}

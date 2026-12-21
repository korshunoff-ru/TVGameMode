namespace TvGameMode.Sandbox.Cli;

public sealed record ArgumentList(IReadOnlyList<string> Positionals, IReadOnlyDictionary<string, string> Options)
{
    public static ArgumentList Parse(IReadOnlyList<string> tokens)
    {
        var builder = new ArgumentListBuilder();
        var index = 0;
        while (index < tokens.Count)
            index += builder.Add(tokens, index);

        return builder.Build();
    }

    public string? Positional(int index) => index < Positionals.Count ? Positionals[index] : null;

    public string RequiredPositional(int index, string name) =>
        Positional(index) ?? throw new UsageException($"Missing <{name}>");

    public string? Option(string name) => Options.GetValueOrDefault(name) is { Length: > 0 } value ? value : null;

    public string RequiredOption(string name) => Option(name) ?? throw new UsageException($"Missing --{name}");

    public bool HasFlag(string name) => Options.ContainsKey(name);

    public TEnum RequiredEnum<TEnum>(string name)
        where TEnum : struct, Enum => ParseEnum<TEnum>(name, RequiredOption(name));

    public TEnum OptionEnum<TEnum>(string name, TEnum fallback)
        where TEnum : struct, Enum => Option(name) is { } text ? ParseEnum<TEnum>(name, text) : fallback;

    public ArgumentList WithoutFirstPositional() => this with { Positionals = [.. Positionals.Skip(1)] };

    private static TEnum ParseEnum<TEnum>(string name, string text)
        where TEnum : struct, Enum =>
        Enum.TryParse<TEnum>(text, ignoreCase: true, out var value) && Enum.IsDefined(value)
            ? value
            : throw new UsageException($"Invalid --{name} value '{text}'");
}

using System.Globalization;

namespace TvGameMode.App.Hosting;

public sealed record UpdateArguments(string TargetExecutable, int ParentProcessId, IReadOnlyList<string> Rest)
{
    private const string TargetPrefix = "--update-target=";
    private const string ParentPrefix = "--update-parent=";

    public static UpdateArguments? Parse(IReadOnlyList<string> arguments)
    {
        var target = Find(arguments, TargetPrefix);
        if (target is null || !int.TryParse(Find(arguments, ParentPrefix), CultureInfo.InvariantCulture, out var parent))
            return null;

        return new UpdateArguments(target, parent, [.. arguments.Where(argument => !IsOwn(argument))]);
    }

    public IReadOnlyList<string> Format() =>
        [$"{TargetPrefix}{TargetExecutable}", string.Create(CultureInfo.InvariantCulture, $"{ParentPrefix}{ParentProcessId}"), .. Rest];

    private static string? Find(IReadOnlyList<string> arguments, string prefix) =>
        arguments.FirstOrDefault(argument => argument.StartsWith(prefix, StringComparison.Ordinal))?[prefix.Length..];

    private static bool IsOwn(string argument) =>
        argument.StartsWith(TargetPrefix, StringComparison.Ordinal) || argument.StartsWith(ParentPrefix, StringComparison.Ordinal);
}

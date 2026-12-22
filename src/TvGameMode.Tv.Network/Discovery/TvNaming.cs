namespace TvGameMode.Tv.Network.Discovery;

public static class TvNaming
{
    private static readonly string[] GenericNames = ["TV", "Android TV", "Google TV", "Smart TV"];

    public static bool IsGeneric(string? name) =>
        string.IsNullOrWhiteSpace(name) || GenericNames.Contains(name.Trim(), StringComparer.OrdinalIgnoreCase);

    public static string? Choose(string? friendlyName, string? manufacturer, string? model)
    {
        if (!IsGeneric(friendlyName) || string.IsNullOrWhiteSpace(model))
            return friendlyName;

        return string.IsNullOrWhiteSpace(manufacturer) || model.StartsWith(manufacturer, StringComparison.OrdinalIgnoreCase)
            ? model
            : $"{manufacturer} {model}";
    }
}

namespace TvGameMode.Core.Setup;

public static class SetupSteps
{
    private static readonly IReadOnlyList<SetupStep> Hdmi = [SetupStep.Method, SetupStep.Screens, SetupStep.Combo, SetupStep.Connection];
    private static readonly IReadOnlyList<SetupStep> SteamLink = [SetupStep.Method, SetupStep.Connection, SetupStep.Combo];

    public static IReadOnlyList<SetupStep> For(bool usesSteamLink) => usesSteamLink ? SteamLink : Hdmi;
}

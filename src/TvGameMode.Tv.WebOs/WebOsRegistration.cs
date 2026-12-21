namespace TvGameMode.Tv.WebOs;

public sealed record WebOsRegistration(WebOsRegistrationStatus Status, string? ClientKey = null)
{
    public static WebOsRegistration Closed { get; } = new(WebOsRegistrationStatus.Closed);

    public static WebOsRegistration Rejected { get; } = new(WebOsRegistrationStatus.Rejected);

    public static WebOsRegistration PromptShown { get; } = new(WebOsRegistrationStatus.PromptShown);

    public static WebOsRegistration Registered(string? clientKey) => new(WebOsRegistrationStatus.Registered, clientKey);
}

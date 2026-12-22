namespace TvGameMode.App.ViewModels.Dashboard;

public sealed record HomeMessage(string Title, string Text, HomeMessageTone Tone = HomeMessageTone.Neutral);

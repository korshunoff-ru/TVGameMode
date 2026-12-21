namespace TvGameMode.App.ViewModels.Dashboard;

public sealed record ProfileCardContent(
    string Subtitle,
    FieldText Screen,
    FieldText Video,
    FieldText Audio,
    FieldText Volume,
    double VolumeFraction,
    FieldText? Power,
    FieldText Steam);

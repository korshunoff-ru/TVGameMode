using System.Globalization;
using TvGameMode.App.Resources;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Settings;

namespace TvGameMode.App.ViewModels.Dashboard;

public static class PromiseFormatter
{
    private const string ClauseSeparator = ", ";

    public static string Of(AppSettings settings, Mode? activeMode) =>
        activeMode switch
        {
            Mode.Pc => Sentence(ToTv(settings)),
            Mode.Tv => Sentence(ToPc(settings)),
            _ => Strings.HomeUnknownHint,
        };

    private static string Sentence(IEnumerable<string> clauses) =>
        string.Format(CultureInfo.CurrentCulture, Strings.PromiseSentence, string.Join(ClauseSeparator, clauses));

    private static IEnumerable<string> ToTv(AppSettings settings)
    {
        if (settings.SmartTv.IsStreaming)
        {
            yield return Strings.PromiseSteamLink;
            yield break;
        }

        yield return PictureAndSound(settings);
        if (settings.Steam.BigPicture)
            yield return Strings.PromiseBigPicture;
    }

    private static IEnumerable<string> ToPc(AppSettings settings)
    {
        yield return settings.SmartTv.IsStreaming
            ? Strings.PromiseStreamStops
            : Format(Strings.PromiseReturn, settings.Displays.Pc?.Name, settings.PcProfile.Audio?.Name);

        if (settings.Steam.CloseBigPictureOnPc)
            yield return Strings.PromiseBigPictureCloses;

        if (settings.SmartTv is { IsControllable: true, TurnOffOnPc: true })
            yield return Strings.PromiseTvTurnsOff;
    }

    private static string PictureAndSound(AppSettings settings)
    {
        var display = settings.Displays.Tv?.Name;
        var audio = settings.TvProfile.Audio?.Name;
        if (settings.TvProfile.Topology is Topology.Extend or Topology.Clone)
            return Format(Strings.PromiseBothScreens, display, audio);

        return IsSameDevice(display, audio)
            ? Format(Strings.PromisePictureAndSound, display, audio)
            : Format(Strings.PromisePictureSoundElsewhere, display, audio);
    }

    private static bool IsSameDevice(string? display, string? audio) =>
        !string.IsNullOrEmpty(display) && audio?.Contains(display, StringComparison.OrdinalIgnoreCase) == true;

    private static string Format(string text, string? display, string? audio) =>
        string.Format(CultureInfo.CurrentCulture, text, display, audio);
}

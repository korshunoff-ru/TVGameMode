using System.Globalization;
using System.Reflection;
using System.Resources;
using TvGameMode.Core.Notifications;

namespace TvGameMode.Platform.Shell.Notifications;

internal static class ToastTexts
{
    private const string ResourceBaseName = "TvGameMode.Platform.Shell.Resources.Strings";
    private const string TitleKey = "Toast.Title";
    private const string TopicKeyPrefix = "Toast.";

    private static readonly ResourceManager Resources = new(ResourceBaseName, Assembly.GetExecutingAssembly());

    public static string Title => Resources.GetString(TitleKey, CultureInfo.CurrentUICulture) ?? string.Empty;

    public static string Body(NotificationTopic topic) =>
        Resources.GetString(TopicKeyPrefix + topic, CultureInfo.CurrentUICulture) ?? topic.ToString();
}

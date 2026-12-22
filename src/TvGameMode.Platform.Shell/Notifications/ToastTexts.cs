using System.Globalization;
using System.Reflection;
using System.Resources;
using TvGameMode.Core.Notifications;

namespace TvGameMode.Platform.Shell.Notifications;

internal sealed class ToastTexts
{
    private const string ResourceBaseName = "TvGameMode.Platform.Shell.Resources.Strings";
    private const string TitleKey = "Toast.Title";
    private const string TopicKeyPrefix = "Toast.";

    private readonly ResourceManager _resources = new(ResourceBaseName, Assembly.GetExecutingAssembly());

    public string Title(CultureInfo culture) => _resources.GetString(TitleKey, culture) ?? string.Empty;

    public string Body(NotificationTopic topic, CultureInfo culture) =>
        _resources.GetString(TopicKeyPrefix + topic, culture) ?? topic.ToString();
}

namespace TvGameMode.Core.Notifications;

public sealed record Notification(NotificationKind Kind, NotificationTopic Topic, string? Detail = null);

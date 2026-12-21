namespace TvGameMode.App.ViewModels.Toasts;

public sealed record ToastMessage(ToastKind Kind, string Title, string? Body = null, ToastAction? Action = null);

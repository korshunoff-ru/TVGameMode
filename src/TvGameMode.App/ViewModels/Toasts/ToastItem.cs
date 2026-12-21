namespace TvGameMode.App.ViewModels.Toasts;

public sealed class ToastItem(ToastMessage message)
{
    public ToastKind Kind => message.Kind;

    public string Title => message.Title;

    public string? Body => message.Body;

    public bool HasBody => !string.IsNullOrEmpty(message.Body);
}

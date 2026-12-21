using System.Windows;
using TvGameMode.App.ViewModels.Gallery;
using TvGameMode.App.ViewModels.Toasts;

namespace TvGameMode.App.Views;

public partial class ControlGalleryWindow : Window
{
    public ControlGalleryWindow(GalleryViewModel viewModel, ToastCenter toastCenter)
    {
        InitializeComponent();
        DataContext = viewModel;
        Toasts.ItemsSource = toastCenter.Toasts;
    }
}

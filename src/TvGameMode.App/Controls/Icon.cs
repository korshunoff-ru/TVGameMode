using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace TvGameMode.App.Controls;

public sealed class Icon : Control
{
    private const double DefaultStrokeThickness = 2;

    public static readonly DependencyProperty DataProperty = DependencyProperty.Register(
        nameof(Data),
        typeof(Geometry),
        typeof(Icon));

    public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register(
        nameof(StrokeThickness),
        typeof(double),
        typeof(Icon),
        new PropertyMetadata(DefaultStrokeThickness));

    public Geometry? Data
    {
        get => (Geometry?)GetValue(DataProperty);
        set => SetValue(DataProperty, value);
    }

    public double StrokeThickness
    {
        get => (double)GetValue(StrokeThicknessProperty);
        set => SetValue(StrokeThicknessProperty, value);
    }
}

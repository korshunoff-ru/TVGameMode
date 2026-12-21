using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using CommunityToolkit.Mvvm.Input;

namespace TvGameMode.App.Controls;

public sealed class Stepper : Control
{
    private const int RoundingDigits = 4;
    private const string DefaultFormat = "0.0";

    public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
        nameof(Value),
        typeof(double),
        typeof(Stepper),
        new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnRangeChanged, (source, value) => Clamp((Stepper)source, (double)value)));

    public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
        nameof(Minimum),
        typeof(double),
        typeof(Stepper),
        new PropertyMetadata(0.0, OnRangeChanged));

    public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
        nameof(Maximum),
        typeof(double),
        typeof(Stepper),
        new PropertyMetadata(1.0, OnRangeChanged));

    public static readonly DependencyProperty StepProperty = DependencyProperty.Register(
        nameof(Step),
        typeof(double),
        typeof(Stepper),
        new PropertyMetadata(1.0));

    public static readonly DependencyProperty FormatProperty = DependencyProperty.Register(
        nameof(Format),
        typeof(string),
        typeof(Stepper),
        new PropertyMetadata(DefaultFormat, OnRangeChanged));

    public static readonly DependencyProperty UnitProperty = DependencyProperty.Register(
        nameof(Unit),
        typeof(string),
        typeof(Stepper),
        new PropertyMetadata(string.Empty, OnRangeChanged));

    private static readonly DependencyPropertyKey DisplayTextPropertyKey = DependencyProperty.RegisterReadOnly(
        nameof(DisplayText),
        typeof(string),
        typeof(Stepper),
        new PropertyMetadata(string.Empty));

    public static readonly DependencyProperty DisplayTextProperty = DisplayTextPropertyKey.DependencyProperty;

    public Stepper()
    {
        IncreaseCommand = new RelayCommand(() => Move(1), () => Value < Maximum);
        DecreaseCommand = new RelayCommand(() => Move(-1), () => Value > Minimum);
        Refresh();
    }

    public RelayCommand IncreaseCommand { get; }

    public RelayCommand DecreaseCommand { get; }

    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public double Minimum
    {
        get => (double)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    public double Maximum
    {
        get => (double)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public double Step
    {
        get => (double)GetValue(StepProperty);
        set => SetValue(StepProperty, value);
    }

    public string Format
    {
        get => (string)GetValue(FormatProperty);
        set => SetValue(FormatProperty, value);
    }

    public string Unit
    {
        get => (string)GetValue(UnitProperty);
        set => SetValue(UnitProperty, value);
    }

    public string DisplayText => (string)GetValue(DisplayTextProperty);

    private static double Clamp(Stepper stepper, double value) =>
        Math.Clamp(value, stepper.Minimum, Math.Max(stepper.Minimum, stepper.Maximum));

    private static void OnRangeChanged(DependencyObject source, DependencyPropertyChangedEventArgs e)
    {
        var stepper = (Stepper)source;
        stepper.CoerceValue(ValueProperty);
        stepper.Refresh();
    }

    private void Move(int direction) => Value = Math.Round(Value + (direction * Step), RoundingDigits);

    private void Refresh()
    {
        var number = Value.ToString(Format, CultureInfo.CurrentCulture);
        SetValue(DisplayTextPropertyKey, string.IsNullOrEmpty(Unit) ? number : $"{number} {Unit}");
        IncreaseCommand.NotifyCanExecuteChanged();
        DecreaseCommand.NotifyCanExecuteChanged();
    }
}

using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace TvGameMode.App.Localization;

public sealed class WpfBindingRefresher : IBindingRefresher
{
    public void RefreshAll()
    {
        foreach (var window in Application.Current.Windows.Cast<Window>())
            Refresh(window);
    }

    private static void Refresh(DependencyObject element)
    {
        RefreshBindingsOf(element);
        foreach (var child in ChildrenOf(element))
            Refresh(child);
    }

    private static void RefreshBindingsOf(DependencyObject element)
    {
        var values = element.GetLocalValueEnumerator();
        while (values.MoveNext())
        {
            if (values.Current.Value is BindingExpressionBase expression)
                expression.UpdateTarget();
        }
    }

    private static IEnumerable<DependencyObject> ChildrenOf(DependencyObject element)
    {
        var visual = Enumerable.Range(0, element is Visual or System.Windows.Media.Media3D.Visual3D ? VisualTreeHelper.GetChildrenCount(element) : 0)
            .Select(index => VisualTreeHelper.GetChild(element, index));
        var logical = LogicalTreeHelper.GetChildren(element).OfType<DependencyObject>();
        return visual.Concat(logical).Distinct();
    }
}

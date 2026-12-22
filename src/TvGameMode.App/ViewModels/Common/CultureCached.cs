using TvGameMode.App.Localization;

namespace TvGameMode.App.ViewModels.Common;

public sealed class CultureCached<T>(Func<T> factory)
{
    private string? _cultureName;
    private T? _value;

    public T Value
    {
        get
        {
            var current = UiLanguage.Culture.Name;
            if (_cultureName != current)
            {
                _value = factory();
                _cultureName = current;
            }

            return _value!;
        }
    }
}

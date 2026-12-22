using System.Globalization;
using TvGameMode.App.Resources;
using TvGameMode.App.ViewModels.Common;
using TvGameMode.Core.Tv;

namespace TvGameMode.App.ViewModels.SmartTv;

public static class HdmiOptionFactory
{
    private const int FirstHdmiInput = 1;
    private const int DefaultHdmiInputCount = 4;

    public static IReadOnlyList<DeviceOption> Create(TvInputSnapshot snapshot, int selectedInput)
    {
        var inputs = snapshot.AvailableHdmi ?? [.. Enumerable.Range(FirstHdmiInput, DefaultHdmiInputCount)];
        return [.. inputs.Append(selectedInput).Distinct().Order().Select(input => OptionOf(input, input == snapshot.ActiveHdmi))];
    }

    private static DeviceOption OptionOf(int input, bool isActive) =>
        new(
            input.ToString(CultureInfo.InvariantCulture),
            string.Format(CultureInfo.CurrentCulture, Strings.HdmiInputName, input),
            isActive ? Strings.TvHdmiActive : null,
            DeviceIcon.Hdmi,
            isActive ? DeviceStatus.Online : DeviceStatus.None);
}

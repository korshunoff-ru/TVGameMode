using System.Globalization;

namespace TvGameMode.Core.Ports;

public interface ICultureSource
{
    CultureInfo Culture { get; }
}

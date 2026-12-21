using System.Text.Json;
using System.Text.Json.Nodes;
using TvGameMode.Core.Domain;
using TvGameMode.Tv.Network.Http;

namespace TvGameMode.Tv.Tizen;

public sealed class DeviceInfoInputCapability(ITextHttpClient http, TizenModelRules rules) : ITizenInputCapability
{
    public async Task<bool> SupportsDirectSelectionAsync(IpAddressV4 ip, CancellationToken cancellationToken)
    {
        var info = await http.GetAsync(TizenProtocol.DeviceInfoAddress(ip), cancellationToken).ConfigureAwait(false);
        var model = info is null ? null : ModelNameFrom(info);
        return model is null || !rules.IsCycleOnly(model);
    }

    private static string? ModelNameFrom(string info)
    {
        try
        {
            return JsonNode.Parse(info)?["device"]?["modelName"]?.GetValue<string>();
        }
        catch (JsonException)
        {
            return null;
        }
    }
}

using TvGameMode.App.ViewModels.Settings;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Ports;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tv;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed class TvDraft(SettingsDraftSession session, SettingsValidator validator, IObservableSettingsStore store)
{
    public event EventHandler? Changed
    {
        add => session.Changed += value;
        remove => session.Changed -= value;
    }

    public SmartTvSettings Tv => session.Current.SmartTv;

    public SmartTvInput Input => session.Input;

    public AppSettings Settings => session.Current with { Pairings = store.Current.Pairings };

    public bool IsPaired => Tv.Ip is { } ip && store.Current.Pairings.ContainsKey(new PairingKey(Tv.Platform, ip));

    public string? ErrorOf(SettingsField field) => session.ErrorOf(field);

    public IReadOnlyList<SettingsIssue> Check(IReadOnlySet<SettingsField> scope, bool requireMac = false)
    {
        var settings = requireMac ? session.Current with { SmartTv = Tv with { WakeOnLan = true } } : session.Current;
        var found = validator.Validate(new SettingsDraft(settings, session.Input)).Where(issue => scope.Contains(issue.Field)).ToList();
        session.ReplaceIssues(scope, found);
        return found;
    }

    public Task StorePairingAsync(PairingKey key, Secret credential, CancellationToken cancellationToken) =>
        store.UpdateAsync(settings => settings with { Pairings = settings.Pairings.SetItem(key, credential) }, cancellationToken);

    public void Edit(Func<SmartTvSettings, SmartTvSettings> change) =>
        session.Update(settings => settings with { SmartTv = change(settings.SmartTv) });

    public void SetIp(string text)
    {
        session.ClearIssue(SettingsField.TvIp);
        var ip = IpAddressV4.TryCreate(text, out var parsed) ? parsed : (IpAddressV4?)null;
        session.Update(
            settings => settings with { SmartTv = DetachIfMoved(settings.SmartTv, ip) },
            input => input with { Ip = text });
    }

    public void SetMac(string text)
    {
        session.ClearIssue(SettingsField.TvMac);
        var mac = MacAddress.TryCreate(text, out var parsed) ? parsed : (MacAddress?)null;
        session.Update(
            settings => settings with { SmartTv = settings.SmartTv with { Mac = mac } },
            input => input with { Mac = text });
    }

    public void SetAdbConnectPort(string text)
    {
        session.ClearIssue(SettingsField.AdbConnectPort);
        session.Update(
            settings => settings with { SmartTv = WithConnectPort(settings.SmartTv, text) },
            input => input with { AdbConnectPort = text });
    }

    public void SetAdbPath(string text)
    {
        session.ClearIssue(SettingsField.AdbPath);
        var path = string.IsNullOrWhiteSpace(text) ? Defaults.AdbPath : text.Trim();
        Edit(tv => tv with { Adb = tv.Adb with { Path = path } });
    }

    public void SetAdbPairPort(string text)
    {
        session.ClearIssue(SettingsField.AdbPairPort);
        session.UpdateInput(input => input with { AdbPairPort = text });
    }

    public void SetAdbPairingCode(string text)
    {
        session.ClearIssue(SettingsField.AdbPairingCode);
        session.UpdateInput(input => input with { AdbPairingCode = text });
    }

    public void ClearAdbPairingInput() =>
        session.UpdateInput(input => input with { AdbPairPort = null, AdbPairingCode = null });

    public void Select(DiscoveredTv found, MacAddress? mac)
    {
        session.ClearIssue(SettingsField.TvIp);
        session.ClearIssue(SettingsField.TvMac);
        session.Update(
            settings => settings with { SmartTv = Selected(settings.SmartTv, found, mac) },
            input => input with { Ip = found.Ip.Value, Mac = mac?.Value ?? string.Empty });
    }

    private static SmartTvSettings DetachIfMoved(SmartTvSettings tv, IpAddressV4? ip) =>
        tv.Ip == ip ? tv : tv with { Ip = ip, Name = null, Uuid = null };

    private static SmartTvSettings WithConnectPort(SmartTvSettings tv, string text) =>
        Port.TryParse(text, out var port) ? tv with { Adb = tv.Adb with { ConnectPort = port } } : tv;

    private static SmartTvSettings Selected(SmartTvSettings tv, DiscoveredTv found, MacAddress? mac) =>
        tv with { Name = found.Name, Ip = found.Ip, Platform = found.Platform, Uuid = found.Uuid, Mac = mac };
}

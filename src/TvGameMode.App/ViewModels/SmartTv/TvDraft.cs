using TvGameMode.App.ViewModels.Settings;
using TvGameMode.Core.Domain;
using TvGameMode.Core.Security;
using TvGameMode.Core.Settings;
using TvGameMode.Core.Tv;
using TvGameMode.Core.Validation;

namespace TvGameMode.App.ViewModels.SmartTv;

public sealed class TvDraft(SettingsSession session)
{
    public event EventHandler? Changed
    {
        add => session.Changed += value;
        remove => session.Changed -= value;
    }

    public SmartTvSettings Tv => session.Current.SmartTv;

    public SmartTvInput Input => session.Input;

    public AppSettings Settings => session.Current;

    public bool IsConnected => session.Current.IsTvConnected;

    public string? ErrorOf(SettingsField field) => session.ErrorOf(field);

    public void Edit(Func<SmartTvSettings, SmartTvSettings> change) =>
        session.Update(settings => settings with { SmartTv = change(settings.SmartTv) });

    public IReadOnlyList<SettingsIssue> CheckAddress(bool requireMac) =>
        session.Check(CandidateOf(Tv with { WakeOnLan = requireMac }), TvFieldScopes.Address);

    public IReadOnlyList<SettingsIssue> CheckConnection() => session.Check(CandidateOf(Tv), TvFieldScopes.Connection);

    public IReadOnlyList<SettingsIssue> CheckCode()
    {
        var found = session.Check(CandidateOf(Tv), TvFieldScopes.Code);
        List<SettingsIssue> issues = [.. MissingCodeFields().Concat(found).DistinctBy(issue => issue.Field)];
        session.ReplaceIssues(TvFieldScopes.Code, issues);
        return issues;
    }

    public void ForgetCodeIssues() => session.ReplaceIssues(TvFieldScopes.Code, []);

    public void SetIp(string text)
    {
        session.UpdateInput(input => input with { Ip = text });
        if (IsValid(SettingsField.TvIp) && IpAddressV4.TryCreate(text, out var ip))
            Edit(tv => tv.Ip == ip ? tv : tv with { Ip = ip, Name = null, Uuid = null });
    }

    public void SetMac(string text)
    {
        session.UpdateInput(input => input with { Mac = text });
        if (!IsValid(SettingsField.TvMac))
            return;

        var mac = MacAddress.TryCreate(text, out var parsed) ? parsed : (MacAddress?)null;
        Edit(tv => tv with { Mac = mac });
    }

    public void SetAdbConnectPort(string text)
    {
        session.UpdateInput(input => input with { AdbConnectPort = text });
        if (IsValid(SettingsField.AdbConnectPort) && Port.TryParse(text, out var port))
            Edit(tv => tv with { Adb = tv.Adb with { ConnectPort = port } });
    }

    public void SetAdbPath(string text)
    {
        var path = string.IsNullOrWhiteSpace(text) ? Defaults.AdbPath : text.Trim();
        var candidate = CandidateOf(Tv with { Adb = Tv.Adb with { Path = path } });
        if (session.Check(candidate, TvFieldScopes.Only(SettingsField.AdbPath)).Count == 0)
            Edit(tv => tv with { Adb = tv.Adb with { Path = path } });
    }

    public void SetAdbPairPort(string text) => session.UpdateInput(input => input with { AdbPairPort = text });

    public void SetAdbPairingCode(string text) => session.UpdateInput(input => input with { AdbPairingCode = text });

    public void ClearAdbPairingInput() =>
        session.UpdateInput(input => input with { AdbPairPort = null, AdbPairingCode = null });

    public void Select(DiscoveredTv found, MacAddress? mac)
    {
        Edit(tv => tv with { Name = found.Name, Ip = found.Ip, Uuid = found.Uuid, Mac = mac });
        session.UpdateInput(input => input with { Ip = found.Ip.Value, Mac = mac?.Value });
        session.ReplaceIssues(TvFieldScopes.Address, []);
    }

    public void Connect(PairingKey key, Secret credential) =>
        session.Update(settings => settings with
        {
            SmartTv = settings.SmartTv with { IsEnabled = true },
            Pairings = settings.Pairings.SetItem(key, credential),
        });

    public void Disconnect(PairingKey key) =>
        session.Update(settings => settings with
        {
            SmartTv = settings.SmartTv with { IsEnabled = false, TurnOffOnPc = false },
            Pairings = settings.Pairings.Remove(key),
        });

    private bool IsValid(SettingsField field) =>
        session.Check(CandidateOf(Tv with { WakeOnLan = false }), TvFieldScopes.Only(field)).Count == 0;

    private AppSettings CandidateOf(SmartTvSettings tv) =>
        session.Current with { SmartTv = tv with { IsEnabled = true } };

    private IEnumerable<SettingsIssue> MissingCodeFields()
    {
        if (string.IsNullOrWhiteSpace(Input.AdbPairingCode))
            yield return new SettingsIssue(SettingsField.AdbPairingCode, SettingsIssueKind.Missing);

        if (string.IsNullOrWhiteSpace(Input.AdbPairPort))
            yield return new SettingsIssue(SettingsField.AdbPairPort, SettingsIssueKind.Missing);
    }
}

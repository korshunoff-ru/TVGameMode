# CLAUDE.md — TV Game Mode

A Windows utility: a gamepad button combination switches the PC between **PC** and **TV** modes (displays, audio, Steam Big Picture, Smart TV control over the network).

## Sources of truth

| Document | Purpose |
| :--- | :--- |
| `docs/tv_game_mode.md` | The specification. The only source of requirements. |
| `docs/tv_game_mode.html` | Interactive UI mockup: look and behaviour. Do not port logic from its JS: it is a simulation. |
| `docs/ROADMAP.md` | The order of work. The agent takes tasks only from there. |

If the code and the spec disagree, the spec is right. If the spec is ambiguous, do not guess: write the question into the "Open questions" section of `docs/ROADMAP.md` and stop working on that task.

---

## Stack

C# 14 · .NET 10 LTS · WPF · CommunityToolkit.Mvvm · Microsoft.Extensions.Hosting (DI, configuration, logging) · SDL3 (`ppy.SDL3-CS`) · NAudio.Wasapi · CsWin32 · H.NotifyIcon.Wpf · Serilog · xUnit + Shouldly + NSubstitute · Inno Setup.

New NuGet packages are added only after the license (MIT/Apache/BSD) and maintenance activity have been checked. Every addition is justified in the commit description.

## Solution structure

```
TvGameMode.sln
Directory.Build.props          shared settings, analyzers, TreatWarningsAsErrors
Directory.Packages.props       central package version management
.editorconfig
src/
  TvGameMode.Core/                 net10.0 — domain, pipeline, rules, port interfaces. No Windows API.
  TvGameMode.App/                  net10.0-windows — WPF, ViewModels, tray, DI composition
  TvGameMode.Platform.Display/     CCD API
  TvGameMode.Platform.Audio/       Core Audio + IPolicyConfig
  TvGameMode.Platform.Gamepad/     SDL3
  TvGameMode.Platform.Steam/       process, registry, URI
  TvGameMode.Platform.Shell/       autostart, single instance, notifications, DPAPI
  TvGameMode.Tv.Network/           WoL, reachability check, SSDP/mDNS, ARP
  TvGameMode.Tv.WebOs/
  TvGameMode.Tv.Tizen/
  TvGameMode.Tv.AndroidAdb/
tests/
  TvGameMode.Core.Tests/
  TvGameMode.Tv.Tests/
  TvGameMode.App.Tests/            ViewModels
tools/
  TvGameMode.Sandbox/              console utility for manually checking adapters on real hardware
```

**Dependency direction:** `App → Core ← Platform.* / Tv.*`. `Core` depends on nothing. Adapters implement interfaces (ports) from `Core` and know nothing about each other. Only `App` (the composition root) wires everything together.

## Commands

```bash
dotnet build -c Release                     # 0 errors, 0 warnings
dotnet test                                 # all tests green
dotnet format --verify-no-changes           # formatting matches .editorconfig
dotnet run --project tools/TvGameMode.Sandbox -- display list   # manual adapter check
```

---

## How to write code

### The main rule: code without comments

Code explains itself through names, small methods and types. **Comments are forbidden**, including XML doc, `// TODO`, commented-out code and `#region`.

If you want to write a comment, that is a signal to refactor:

| You want to write | Do this instead |
| :--- | :--- |
| `// wait until Windows brings up HDMI audio` | `await WaitForAudioEndpointAsync(...)` |
| `// 9 is the WoL port` | `private const int WakeOnLanPort = 9;` |
| `// check that everything is configured` | `if (!settings.IsComplete)` |
| `// step 3: apply displays` | a separate class `ApplyDisplayStep` |
| `// TODO` | a task in `docs/ROADMAP.md` |

The reasons behind the design (for example, why Big Picture is closed before the displays are switched) are described in the spec. The code keeps only **what** is done, expressed through names.

### Principles

* **SRP.** A class has one reason to change. `SwitchPipeline` arranges the steps and knows nothing about CCD. `CcdDisplayConfigurator` applies a configuration and knows nothing about profiles.
* **OCP.** A new TV platform means new implementations of `ITvInputSwitcher` / `ITvPower` / `ITvPairing` and a registration in `ITvControllerFactory`. Existing classes do not change: no `switch (platform)` in business logic.
* **LSP.** Any implementation of a port is interchangeable and honours its contract (timeouts, cancellation, result type).
* **ISP.** Narrow interfaces: `ITvPower`, `ITvInputSwitcher`, `ITvPairing`, not one `ITvEverything`.
* **DIP.** `Core` depends only on abstractions. Concrete classes are created only in the `App` DI container.
* **DRY.** One piece of knowledge lives in one place: defaults in one class, UI texts in `.resx`, timeouts in `TimeoutPolicy`. Similar shape is not yet duplication: generalize after the third repetition.
* **KISS / YAGNI.** Do not build what is not in the spec or the task. No "just in case" factories, plugins or settings.
* **Law of Demeter.** No chains like `a.B.C.Do()`: ask the nearest object for what you need.
* **Composition over inheritance.** Inheritance is allowed only from framework base classes (`ObservableObject`, `Window`).
* **CQS.** A method either changes state or returns data.
* **Fail fast.** Argument checks and guard clauses go at the start of the method, followed by the main path without nesting.

### Size limits

| Metric | Limit |
| :--- | :--- |
| Lines per method | ≤ 20 |
| Lines per class | ≤ 200 |
| Method parameters | ≤ 3, otherwise a parameter object (`record`) |
| Block nesting | ≤ 2 |
| Types per file | 1 (the file name matches the type name) |

### Naming

* Names are full and domain-specific: `displayDelay`, not `dd`, `tmp` or `data`. Allowed abbreviations: `Id`, `Ip`, `Mac`, `Hdmi`, `Hdr`, `Adb`, `Ui`.
* Classes are nouns (`AudioEndpointWatcher`), methods are verbs (`ApplyAsync`, `TryParse`). Boolean members start with `Is`/`Has`/`Can`/`Should`.
* Asynchronous methods end with `Async`. Interfaces start with `I`, private fields with `_camelCase`, constants are `PascalCase`.
* Domain concept names match the spec: `Mode.Pc`/`Mode.Tv`, `Topology`, `Combo`, `HoldTime`, `DisplayDelay`, `BootWait`.
* Code and identifiers are in English. User-facing texts live only in `Resources/Strings.resx` (neutral English) and its satellites `Resources/Strings.<culture>.resx` (for example `Strings.ru.resx`).

### C#

* `<Nullable>enable</Nullable>`, `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`, `<AnalysisLevel>latest-recommended</AnalysisLevel>`.
* File-scoped namespaces, primary constructors, `required`/`init` properties, collection expressions `[...]`.
* Classes are `sealed` by default. Models and messages are `record` / `readonly record struct`. State is immutable: changes are made with `with`.
* Pattern matching and `switch` expressions instead of `if/else` chains over a type or an enum.
* `var` when the type is obvious from the right-hand side.
* No mutable static state and no hand-written singletons: DI defines object lifetimes.
* Time and delays come only through `TimeProvider` (`FakeTimeProvider` in tests). `DateTime.Now`, `Thread.Sleep` and `Task.Delay` without a provider are forbidden.
* Asynchrony goes all the way: `.Result`, `.Wait()` and `async void` are forbidden (except WPF event handlers). Every asynchronous method takes a `CancellationToken` as the last parameter. Libraries use `ConfigureAwait(false)`.
* Resources are released through `using` / `await using`. Classes with native resources implement `IDisposable`, handles are wrapped in `SafeHandle`.
* Magic numbers and strings are forbidden: use named constants or `TimeoutPolicy` / `Defaults`.

### Errors

* Expected failures (the TV did not respond, no audio device, pairing rejected) are returned as values: `StepResult` / `Result<T>` with a typed reason. Exceptions are for programming errors and invariant violations only.
* Empty `catch` and `catch (Exception)` without a rethrow are forbidden. Exception: a pipeline step boundary and the global handler in `App`, where the error is logged and turned into `StepResult.Failed`.
* Logs are structured: `logger.LogWarning("Audio endpoint {EndpointName} not found after {Attempts} attempts", ...)`. Levels match the spec: `INFO`, `OK` (Information with a success flag), `WARN`, `ERR`.
* **Secrets (client-key, token, ADB code) never reach the log.** The `Secret` type is used for them; its `ToString()` returns `******`.

### MVVM and UI

* A ViewModel does not reference WPF types (`Window`, `Brush`, `Visibility`, `Dispatcher`), so it can be tested in `net10.0`.
* Code-behind may contain only view code (animations, focus). Logic lives in the ViewModel, commands are made with `[RelayCommand]`.
* Every control from the design (segmented control, dropdown, stepper, toggle, toast) is a separate reusable `Control` with a style in `Themes/`. Colors and sizes come only from `Themes/Tokens.xaml` resources and match §2 of the spec.
* The settings draft is an immutable copy of `AppSettings`. "Save" validates and commits it, "Cancel" discards it.

### Interop

* P/Invoke signatures are generated by CsWin32 (`NativeMethods.txt`). A manual `[DllImport]` is allowed only for what is missing from the metadata (`IPolicyConfig`).
* Interop exists only inside `Platform.*`. Domain types are exposed outward, not `DISPLAYCONFIG_PATH_INFO`.

### Style example

```csharp
namespace TvGameMode.Core.Switching.Steps;

public sealed class SwitchAudioStep(IAudioService audio, TimeProvider time) : ISwitchStep
{
    private const int MaxAttempts = 3;
    private static readonly TimeSpan RetryInterval = TimeSpan.FromSeconds(1);

    public async Task<StepResult> ExecuteAsync(SwitchContext context, CancellationToken cancellationToken)
    {
        var target = context.Profile.Audio;
        var endpoint = await WaitForEndpointAsync(target.EndpointId, cancellationToken);

        if (endpoint is null)
            return StepResult.Warning(StepFailure.AudioEndpointMissing(target.DisplayName));

        await audio.SetDefaultAsync(endpoint, context.AudioRoles, cancellationToken);
        return await ApplyVolumeAsync(endpoint, context.Profile.Volume, cancellationToken);
    }

    private async Task<AudioEndpoint?> WaitForEndpointAsync(AudioEndpointId id, CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            if (audio.FindActive(id) is { } endpoint)
                return endpoint;

            await Task.Delay(RetryInterval, time, cancellationToken);
        }

        return null;
    }

    private async Task<StepResult> ApplyVolumeAsync(AudioEndpoint endpoint, VolumeSetting volume, CancellationToken cancellationToken) =>
        volume switch
        {
            VolumeSetting.Unchanged => StepResult.Success,
            VolumeSetting.Level level => await audio.SetVolumeAsync(endpoint, level, cancellationToken),
            _ => throw new ArgumentOutOfRangeException(nameof(volume)),
        };
}
```

---

## Tests

* `Core` is covered by unit tests on port fakes. Every row of the edge case table (§6 of the spec) has at least one test.
* A test name is a phrase about behaviour: `Switching_to_tv_skips_hdmi_when_tv_does_not_respond`.
* The Arrange / Act / Assert structure is separated by blank lines, without comments.
* One behaviour scenario per test. No `Thread.Sleep`: time is controlled through `FakeTimeProvider`.
* Hardware adapters (`Platform.*`) are not covered by unit tests. They are checked manually through `tools/TvGameMode.Sandbox`, and the check scenario is written into the task description in `docs/ROADMAP.md`.
* TV protocol clients (`Tv.*`) are tested on recorded messages (fake WebSocket/UDP), without a real TV.

## How the agent works

1. Take the **first unfinished task** whose dependencies are all closed (`docs/ROADMAP.md`). Tasks marked `∥` can be done in parallel.
2. Read the spec sections named in the task and the matching mockup screen.
3. For `Core`, write the tests first, then the implementation.
4. Before finishing, run `build`, `test` and `format --verify-no-changes`. All three must pass cleanly.
5. Mark the task `[x]` in `docs/ROADMAP.md`. If new work appears, add a task at the end of the right stage instead of doing it silently.
6. One commit per task in Conventional Commits format: `feat(core): switch pipeline with critical display step`.
7. Do not change the spec or the mockup without an explicit request from the user.

## Definition of Done

* The task requirements are met, the "Done when" criteria are confirmed.
* The build has no warnings, tests are green, formatting is clean.
* No comments, magic numbers or commented-out code. Size limits are respected.
* UI texts are in `.resx`, secrets are not logged.
* The task is marked in `docs/ROADMAP.md`.

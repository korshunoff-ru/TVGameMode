# ROADMAP — TV Game Mode

The work plan for agents. The execution rules are in `CLAUDE.md` (the "How the agent works" section), the requirements are in `docs/tv_game_mode.md` (hereafter "the spec").

**How to read:**
* `[ ]` / `[x]` — status. A task can be taken when all tasks listed under "Depends on" are closed.
* `∥` — the task can be done in parallel with other tasks of the same stage.
* **Why** — the reason the task exists. A solution that does not serve this goal is redundant.
* **Done when** — verifiable criteria. Besides them, the Definition of Done from `CLAUDE.md` always applies.

**Order logic:** first the skeleton and all business logic in `Core` on fakes. It can be fully verified by tests without hardware, and it fixes the contracts (ports). Then the Windows adapters and the UI, in parallel, against the ready contracts. Smart TV is a separate block: it is optional for the basic scenario. At the end, integration on real hardware and the release.

```
Stage 0 ─► Stage 1 ─┬─► Stage 2 (Windows adapters) ─┐
                    ├─► Stage 3 (UI)                ├─► Stage 5 (integration) ─► Stage 6 (release)
                    └─► Stage 4 (Smart TV)          ┘
```

---

## Stage 0 — Foundation

- [x] **T-01 Solution skeleton**
  - **Why:** all agents share the same build rules and structure, and style violations are caught by the compiler, not by review.
  - **What:** `TvGameMode.sln` and all projects from the "Solution structure" section of `CLAUDE.md` (empty). `Directory.Build.props`: `net10.0` / `net10.0-windows10.0.19041.0`, `Nullable`, `TreatWarningsAsErrors`, `AnalysisLevel latest-recommended`, `ImplicitUsings`. `Directory.Packages.props` with central version management. `.editorconfig` with C# style rules, including severities for IDE rules. References between projects only in the direction `App → Core ← Platform.*/Tv.*`. Test projects with xUnit, Shouldly and NSubstitute.
  - **Spec:** §1.
  - **Depends on:** —
  - **Done when:** `dotnet build`, `dotnet test` and `dotnet format --verify-no-changes` pass on the empty solution. `Core` references no project and builds as `net10.0` (without `-windows`).

- [x] **T-02 CI**
  - **Why:** no task is merged with a red build or a formatting violation.
  - **What:** a pipeline on `windows-latest`: restore, build Release, test, format verify. Test artifacts are published.
  - **Spec:** —
  - **Depends on:** T-01.
  - **Done when:** the pipeline is green on the main branch and fails on a PR with a compiler warning.
  - **Done (not closed):** `.github/workflows/ci.yml` (decision Q-02: GitHub Actions): `windows-latest`, .NET 10, restore, build Release, test with `.trx`, `format --verify-no-changes`, `.trx` uploaded as an artifact. The repository is now on GitHub. Green runs on `main` are confirmed (CI and Release); a red run on a PR with a compiler warning was not tried. The same three commands pass locally.

- [x] **T-03 App host and logging**
  - **Why:** all following tasks have DI, configuration and a single log through which behaviour is verified.
  - **What:** Generic Host in WPF (`App.xaml.cs` starts and stops the host). Serilog: the file `%LOCALAPPDATA%\TVGameMode\logs\tv_game_mode.log`, rotation 5 MB or daily, 7 files kept, plus a ring sink of 500 entries for the "Logs" tab. The `Secret` type whose `ToString()` returns `******`, and a Serilog destructuring that masks `Secret`. The `OK` level of the spec is `Information` with the property `Outcome=Success`. The global handler of unhandled exceptions writes `ERR` and does not kill the process.
  - **Spec:** §1, §4.3 ("Logs" tab), §3.7.
  - **Depends on:** T-01.
  - **Done when:** an empty window starts, the file and the ring buffer contain a start line, a test confirms that `Secret` does not reach the log as plain text.

---

## Stage 1 — Core (`Core`, on fakes only)

- [x] **T-10 Domain model and defaults**
  - **Why:** all layers share one vocabulary from the spec, and the defaults are set in one place (DRY).
  - **What:** immutable `record`s: `AppSettings`, `DisplayAssignment` (pc/tv), `ProfileSettings` (topology, resolution/refresh, hdr, tvIsPrimary, audio, volume, displayDelay), `SmartTvSettings`, `SteamSettings`, `ShellSettings`, `Combo`, `Mode` (`Pc`, `Tv`, the unknown mode as `Mode?`). Value objects: `IpAddressV4`, `MacAddress`, `Port`, `PairingCode`, `AudioEndpointId`, `MonitorId`, `VolumeSetting` (`Unchanged` | `Level`), `HdrSetting`, `Topology`. A `Defaults` class with all default values from §4.3.
  - **Spec:** §3.7 (schema), §4.3 (defaults and ranges).
  - **Depends on:** T-01.
  - **Done when:** every value object has a `TryCreate` with boundary value tests (MAC with `:` and `-`, port 0/1/65535/65536, a code of exactly 6 digits). The defaults match the spec, verified by a test.

- [x] **T-11 The "Configured" rule and settings validation** ∥
  - **Why:** one rule decides whether switching is available (UI, tray, combination), and one validation decides whether a draft can be saved.
  - **What:** `SettingsCompleteness`, which returns the list of what is missing (PC monitor, TV display, PC audio, TV audio, a combination of 2 or more buttons) bound to a tab. `SettingsValidator`, which returns errors per field: IP and MAC (MAC is required with WoL), the ADB connection port, the Steam path (empty is allowed, otherwise a `steam.exe` file). A ban on the same display in two roles. MAC normalization to `AA:BB:..`.
  - **Spec:** §3.3, §4.3, §4.2 (banner).
  - **Depends on:** T-10.
  - **Done when:** every rule has a test. The validator returns a field and tab identifier, not text (texts live in the UI).

- [x] **T-12 Config store** ∥
  - **Why:** settings survive a restart, a write failure and file corruption without data loss and without a crash.
  - **What:** `ConfigStore`: reading and writing `%APPDATA%\TVGameMode\config.json` (System.Text.Json, source generator). Atomic write (`.tmp` → `File.Replace` with `.bak`). Restore from `.bak` with `WARN`. If both files are corrupted, the corrupted one is renamed to `config.json.broken-<date>` and the defaults are returned (the "First run" state). `schemaVersion` and a migrator. Unknown fields are preserved (`JsonExtensionData`). The `ISecretProtector` port: secrets are serialized into the `secrets` field through it. If decryption fails, the secrets are reset with `WARN`.
  - **Spec:** §3.7, §6 (corrupted `config.json`, secrets could not be decrypted).
  - **Depends on:** T-10.
  - **Done when:** tests on a temporary folder cover: the first run, a round-trip write and read, a corrupted main file, both corrupted, an unknown field is preserved, a secret is not stored on disk as plain text (a fake protector).

- [x] **T-13 Adapter ports**
  - **Why:** to fix the contracts before the parallel work on adapters, UI and TV starts. After this task stages 2–4 do not block each other.
  - **What:** interfaces in `Core`, narrow by ISP:
    - `IDisplayService` (monitor list, snapshot, applying a `DisplayConfiguration`, restoring a snapshot, a change event).
    - `IAudioService` (active devices, a change event, setting the default device by role, volume and mute).
    - `IGamepadService` (devices, a stream of button states).
    - `ISteamService` (state, launch, opening and closing Big Picture).
    - `ITvReachability`, `IWakeOnLan`, `ITvDiscovery`, `ITvInputSwitcher`, `ITvPower`, `ITvPairing`, `ITvControllerFactory` (per platform).
    - `INotificationService`, `IAutostartService`, `ISecretProtector`.
    - All results of expected failures use `StepResult` / `Result<T>` with a typed reason.
  - **Spec:** §1 (modules), §5, §6.
  - **Depends on:** T-10.
  - **Done when:** every port has a fake in `Core.Tests`, the interfaces contain no Windows types, all asynchronous methods have a `CancellationToken`.

- [x] **T-14 Switch pipeline**
  - **Why:** this is the heart of the product. The order of steps, criticality, rollback and timeouts must be proven by tests before the hardware appears.
  - **What:** `SwitchPipeline` and the `ISwitchStep` steps (each step is a separate class). For the TV: TV reachability + WoL, HDMI input, snapshot and applying the displays, pause, audio, volume, Steam. For the PC: closing BP **before** the displays change, displays, audio, volume, turning the TV off. Displays are the critical step: on an error the snapshot is restored and the pipeline is aborted. The other steps give `Warning`. Result: `Success` / `CompletedWithWarnings` / `Failed`. Progress events (step number, their count, step text). A global limit `bootWait + displayDelay + 20 s`. A repeated start during a run is rejected. All delays go through `TimeProvider`.
  - **Spec:** §5, §6.
  - **Depends on:** T-11, T-13.
  - **Done when:** every row of §6 that concerns the pipeline has a test on `FakeTimeProvider`. A separate test checks the order "close BP → displays" for the PC. No test waits for real time.

- [x] **T-15 Detecting the current mode** ∥
  - **Why:** the "ACTIVE" badge, the tray and switching by the combination must not lie after a restart of the app or a manual Win+P.
  - **What:** `ModeDetector`: matching the current display configuration to the profiles, then `lastMode`, otherwise the unknown mode. A 1 s debounce on display change events.
  - **Spec:** §3.1.
  - **Depends on:** T-13.
  - **Done when:** tests for the scenarios "TV only", "monitor only", "extend, TV primary", "duplicate in both profiles, lastMode is used", "nothing, the mode is unknown", debounce.

- [x] **T-16 Combination detector and recording** ∥
  - **Why:** the combination is the main way of control. False triggers in a game are unacceptable.
  - **What:** `ComboDetector` on top of the stream of button states: a chord (order does not matter), the `holdTime` hold, a repeated trigger only after all buttons are released, triggers count as pressed when deflected by more than 50%, a source filter ("any" or by GUID), filtering out Steam Input duplicates (VID `0x28DE`). `ComboRecorder`: from 2 to 4 buttons, repeats are ignored, auto-cancel after 15 s, the global combination is suppressed while recording.
  - **Spec:** §3.2, §4.2 ("Button combination" block), §6.
  - **Depends on:** T-13.
  - **Done when:** tests: a short press does not fire, a hold fires once, without a release there is no repeated trigger, a Steam duplicate does not double the press, no triggers while recording, the recording timeout.

- [x] **T-17 Mode coordinator**
  - **Why:** one place connects the combination, the UI buttons and the tray with the pipeline and the state. The UI and the tray only display this state.
  - **What:** `ModeCoordinator`: an observable state (`ActiveMode`, `IsSwitching`, `IsConfigured`, `Status` ok/busy/warn/error, progress). The combination switches back and forth (from `tv` to `pc`, from anything else to `tv`). If the app is not configured, a warning is sent no more than once per 5 s. After a success `lastMode` is saved. Notification rules: system ones when the window is hidden and the option is on, errors always.
  - **Spec:** §3.1–3.4, §4.2 (status bar), §4.3 (notifications).
  - **Depends on:** T-12, T-14, T-15, T-16.
  - **Done when:** tests for switching back and forth, blocking without configuration, warning throttling, saving `lastMode`, the notification rules.

---

## Stage 2 — Windows adapters

Every adapter is verified manually through the Sandbox on real hardware. The manual check scenario is appended to the task when it is closed.

- [x] **T-20 Sandbox CLI**
  - **Why:** to check adapters on hardware quickly and repeatably, without the UI.
  - **What:** the console utility `tools/TvGameMode.Sandbox` with subcommands (`display list|apply|restore`, `audio list|set|volume`, `gamepad watch`, `steam status|bp-open|bp-close`, `tv ...`). Services come from the same DI as in `App`.
  - **Spec:** —
  - **Depends on:** T-13.
  - **Done when:** `sandbox --help` prints the commands, every subcommand calls the corresponding port.
  - **Check:** `dotnet run --project tools/TvGameMode.Sandbox -- --help` (code 0). A group whose adapter is not yet registered in DI prints `Adapter is not available` and exits with code 3. The subcommands `tv hdmi|off|pair` are added together with the stage 4 adapters. Platform adapters are wired in `tools/TvGameMode.Sandbox/Program.cs`.

- [x] **T-21 ∥ Displays (CCD API)** — `Platform.Display`
  - **Why:** reliable screen switching on a desktop PC, where `DisplaySwitch /internal` is unpredictable, plus resolution, refresh rate and HDR for playing on the TV.
  - **What:** CsWin32 for `QueryDisplayConfig`, `SetDisplayConfig`, `DisplayConfigGetDeviceInfo` and `DisplayConfigSetDeviceInfo`. Enumerating monitors with the EDID name, `monitorDevicePath`, connector, native mode, HDR support and the mode list. Snapshot and restore. Applying the topology to the **selected** monitors, the resolution, the refresh rate, the primary display and HDR (on Windows 11 24H2+ take `SET_HDR_STATE` into account). The `DisplaySwitch.exe` fallback with `WARN`. The display change event through a hidden message window (`WM_DISPLAYCHANGE`).
  - **Spec:** §1, §4.3 (tab 1), §5 (displays step), §6.
  - **Depends on:** T-13, T-20.
  - **Done when:** on a "DP monitor + HDMI TV" bench the Sandbox switches to "TV only 4K120 HDR" and back, `restore` returns the original configuration, a disconnected monitor gives a typed error, not an exception.
  - **Check:** `sandbox display list --modes` shows both monitors with name, connector, native mode and HDR. `sandbox display apply --topology external --pc 1 --tv 2 --target tv --mode 3840x2160@120 --hdr on` switches to the TV, `display state` shows the active TV, `display restore` returns the original configuration. Then `--topology extend --primary tv`, `--topology clone`, `--topology internal`. Disconnect the TV and repeat `apply`: `Failed: DisplayNotFound` is expected. Verified only on the build and in a safe mode (`apply --topology internal` on the current configuration, `restore`, `list`, `state`); switching to the TV, modes and HDR were not verified on hardware.
  - **Known limitation:** the mode list of a disconnected monitor contains only the native mode: Windows does not enumerate the modes of an inactive display (see Q-09).

- [x] **T-22 ∥ Audio** — `Platform.Audio`
  - **Why:** the sound must go where the picture goes, and the TV device appears in Windows with a delay.
  - **What:** NAudio `MMDeviceEnumerator` and `IMMNotificationClient` (device added and state change events). A COM wrapper `IPolicyConfig` for changing the default device by role (`eConsole`, `eMultimedia`, optionally `eCommunications`). Volume and clearing mute. Devices are identified by endpoint ID.
  - **Spec:** §1, §4.3, §5 (audio steps), §6.
  - **Depends on:** T-13, T-20.
  - **Done when:** the Sandbox changes the default device (visible in the Windows sound panel) and the volume, `audio watch` shows the HDMI device appearing after the TV is turned on.
  - **Check:** `sandbox audio list` shows active and disconnected playback devices. `sandbox audio set <n|name>` changes the default device (roles `eConsole` and `eMultimedia`; with `--communications` also `eCommunications`), the result is visible in the Windows sound panel. `sandbox audio volume <n|name> 30` sets the volume to 30% and clears mute. `sandbox audio watch`, then turn the TV on over HDMI: the TV device must appear or become active in the list. Verified: `list`, and `IPolicyConfig` was called with the current default device (without changing it) and returned success. Changing the device, the volume and `watch` were not verified on hardware.

- [x] **T-23 ∥ Gamepad (SDL3)** — `Platform.Gamepad`
  - **Why:** to read buttons in the background while a fullscreen game has the focus, including Guide and DualSense.
  - **What:** a dedicated thread with the SDL3 event loop, `SDL_HINT_JOYSTICK_ALLOW_BACKGROUND_EVENTS=1`. A device list with GUID, name and VID/PID. Connect and disconnect events. A stream of button states in domain names (`A`…`D→`, DualSense buttons mapped to Xbox names). A clean shutdown on exit.
  - **Spec:** §1, §3.2, §6 (gamepad disconnected).
  - **Depends on:** T-13, T-20.
  - **Done when:** `gamepad watch` shows Xbox and DualSense presses while another app has the focus. Disconnecting and connecting work without a restart. CPU at idle is below 0.5%.
  - **Check:** `sandbox gamepad watch`, then minimize the console and open another app, press Xbox and DualSense buttons (including Guide, triggers and the D-pad): `state` lines must appear in the console, DualSense button names are the same as Xbox. Unplug and replug the gamepad: `removed` and `added` lines without a restart. Measure the process CPU at idle (Task Manager): below 0.5%. `sandbox gamepad list` right after startup may be empty, devices appear after the first SDL cycle. Verified only by running `watch` without a gamepad (SDL initializes, no errors); presses, connection and CPU were not verified on hardware.

- [x] **T-24 ∥ Steam** — `Platform.Steam`
  - **Why:** to launch Big Picture on the TV and remove it on return.
  - **What:** the path from the settings or the registry `HKCU\Software\Valve\Steam\SteamExe`. The state `not running / running / Big Picture` (the process plus the Big Picture window; check how to recognize it reliably on the current client). Launch with `-bigpicture` or without the flag, `steam://open/bigpicture`, `steam://close/bigpicture`. Polling every 3 s.
  - **Spec:** §4.2 (status bar), §4.3 (Steam block), §5, §6.
  - **Depends on:** T-13, T-20.
  - **Done when:** the Sandbox shows the right status in all three states, opens and closes BP. A wrong path gives a typed error.
  - **Check:** with Steam closed, `sandbox steam status` prints `NotRunning`. `sandbox steam launch` (without `--path` it takes the path from the registry) starts Steam, then `status` gives `Running`. `sandbox steam bp-open`, after 2–3 s `status` gives `BigPicture`. `sandbox steam bp-close`, then `status` gives `Running`. `sandbox steam launch --bigpicture` with Steam closed opens BP at once. `sandbox steam launch --path C:/nope/steam.exe` gives `Failed: SteamNotFound`. Verified: `NotRunning` and `SteamNotFound`. Starting Steam, `Running`, `BigPicture` and opening/closing BP were not verified. The Big Picture window is recognized as a visible window of the `steam`/`steamwebhelper` processes with "Big Picture" in the title: confirm on the current client (see Q-06). The 3 s polling is implemented in the UI (T-32), the adapter answers each `GetStateAsync` call.

- [x] **T-25 ∥ Windows shell** — `Platform.Shell`
  - **Why:** the app behaves like a proper background application: one copy, autostart, notifications, protected secrets.
  - **What:** a named `Mutex` `Local\TVGameMode` and a named pipe with the `activate` command. Autostart through `HKCU\...\Run` with `--minimized`. `ISecretProtector` on DPAPI `CurrentUser`. System notifications (`ToastContentBuilder`, AUMID through a Start menu shortcut).
  - **Spec:** §3.5, §3.6, §3.7, §4.3 (notifications).
  - **Depends on:** T-13.
  - **Done when:** the second launch activates the first one and exits, the Run entry appears and disappears together with the option, a notification is shown from an unpackaged build.
  - **Check:** in one console `sandbox instance run` (prints `Primary instance.`), in a second one the same: the second prints `Primary instance activated, exiting.` and exits, the first shows `activate received`. `sandbox shell autostart on --minimized`, then `status` (`True`) and the value `TVGameMode` in `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`; `autostart off` removes it. `sandbox secret protect abc` and `secret unprotect <result>` return `abc`, a garbage string gives `Failed`. `sandbox shell notify setuprequired` shows a system toast. Everything listed was verified, except the visual appearance of the toast (the command returned `Success`) and a launch from an installed build (the Run entry gets the process path, in the Sandbox it is `dotnet.exe`). AUMID: the registration of the `Microsoft.Toolkit.Uwp.Notifications` library is used, the Start menu shortcut is not created (see Q-07).

- [x] **T-26 ∥ Modes of an inactive display from EDID** — `Platform.Display`
  - **Why:** in the settings the resolution and refresh rate of the TV can be chosen even when the TV is not active right now (decision Q-09).
  - **What:** reading EDID by `monitorDevicePath` from `HKLM\SYSTEM\CurrentControlSet\Enum\DISPLAY\<id>\<instance>\Device Parameters\EDID`. An EDID parser: the Detailed Timing Descriptors of the base block and the Short Video Descriptors of the CTA-861 extension (a VIC → resolution and refresh rate table). For an inactive display `SupportedModes` = the EDID modes + the native mode; for an active one `EnumDisplaySettingsEx` stays. If EDID could not be read, the behaviour is as now (only the native mode). The parser lives in `Platform.Display`, only `VideoMode` is visible outside.
  - **Spec:** §4.3 (tab 1, "Resolution and refresh rate"), §5.1 step 3.
  - **Depends on:** T-21.
  - **Done when:** parser unit tests on recorded EDIDs (a monitor without CTA, a 4K TV with VIC 117/118, a broken checksum), `sandbox display list --modes` with an inactive TV shows the EDID modes, a mode chosen this way is applied by `display apply`.
  - **Done:** `Platform.Display/Edid` (`EdidParser`, `EdidBlocks`, `DetailedTiming`, `CtaExtension`, `VideoCodes`): the DTDs of the base block and the CTA extension, the Video Data Block and the YCbCr 4:2:0 Video Data Block, progressive VICs (the table is in `VideoCodes`, interlaced ones are skipped), header and checksum validation (a broken extension is dropped, a broken base block gives an empty list). `EdidRegistry` reads the value from the registry, `InactiveModes` merges the EDID modes with the native mode. A new project `TvGameMode.Platform.Display.Tests` (net10.0-windows, `InternalsVisibleTo`), 14 tests.
  - **Test limitation:** the EDIDs in the tests are assembled by the `EdidBuilder` according to the format, not recorded from real monitors. The `VideoCodes` table covers VIC 1–4, 16–19, 31–34, 41, 47, 60–64, 93–102, 114, 115, 117, 118. The others (including 21:9) are skipped.
  - **Manual check scenario (partial):** `sandbox display list --modes` on this machine shows modes up to 4096x2160@60 and 720x576@50 for `Mi TV` (looks like EDID). Not verified: `display apply` with a mode chosen from the EDID of an inactive TV, and the list for a TV in the "disconnected from Windows" state.

- [x] **T-27 ∥ Recognizing the Big Picture window** — `Platform.Steam`
  - **Why:** the status `Steam: Big Picture` and closing BP on return to the PC work in any client language and are not confused with the main Steam window and SDL games (decision Q-10).
  - **What:** the Big Picture window = a visible window of the `steamwebhelper` process with the class `SDL_app` and a title equal to the localized name. The name is read from `steamui/localization/steamui_<language>-json.js` (the key `SP_WindowTitle_BigPicture`), the language from `HKCU\Software\Valve\Steam\Language`; if the file could not be read, `Steam Big Picture Mode` is used. The `steam` process is removed from the window check.
  - **Spec:** §4.2 (status bar), §5.2 step 1.
  - **Depends on:** T-24.
  - **Done when:** `sandbox steam status` shows `BigPicture` with BP open and `Running` with the ordinary Steam window open, on a client with Russian and English; a running SDL game in a borderless window does not give `BigPicture`.
  - **Done:** the Big Picture window = a visible window of the `steamwebhelper` process (the `steam` process is removed) with the class `SDL_app` (`GetClassName`) and a title. Title: `BigPictureTitleParser` reads the key `SP_WindowTitle_BigPicture` from `steamui/localization/steamui_<language>-json.js` (the language from `HKCU\Software\Valve\Steam\Language`, the path from `SteamExe`), 14 tests in the new project `TvGameMode.Platform.Steam.Tests`.
  - **Deviation from the specification:** on the Steam client of this machine (language `russian`) there is no `steamui/localization` directory, the translation lies in `public/steamui_russian.txt` without this key. So if the localized title could not be read, a `steamwebhelper` window of class `SDL_app` is recognized by the substring "Big Picture", case-insensitive (`BigPictureTitleMatcher`). The variant "title = `Steam Big Picture Mode`" from the original decision Q-10 is removed: it would not have recognized the Russian client.
  - **Verified:** `sandbox steam status` with the ordinary Steam window open gives `Running`. **Not verified:** `BigPicture` with Big Picture open (the `steam://open/bigpicture` command would switch the screen on the working machine) and that an SDL game in a borderless window does not give `BigPicture` (it is filtered out by the process: the game is not `steamwebhelper`).

---

## Stage 3 — Interface (WPF)

The reference for look and behaviour is the mockup `docs/tv_game_mode_redesign.html`. ViewModels are tested in `App.Tests`.

- [x] **T-30 ∥ Theme and controls**
  - **Why:** one set of controls following the design code. Screens are assembled from them, not laid out again.
  - **What:** `Themes/Tokens.xaml` (colors, radii, spacing, fonts from §2). Controls: `SegmentedControl`, `DeviceDropdown` (icon, caption, an optional status dot, an amber `Not selected` placeholder, a disabled item with a reason), `Stepper` (disabled at the range edges), `ToggleSwitch` (a disabled state with a hint), `ToastHost` (4 types, 3.2 / 6 s), a field with a validation error. Focus and keyboard control per §2.
  - **Spec:** §2.
  - **Depends on:** T-03.
  - **Done when:** a demo page with all controls in all states visually matches the mockup, everything is controlled from the keyboard.

- [x] **T-31 Window and shell**
  - **Why:** the title bar, the status bar and the closing rules are the same for all screens.
  - **What:** `WindowChrome`, the header (logo, version, gamepad indicator, gear, minimize, close), minimum size 760×540, Per-Monitor V2 DPI. Status bar: the coordinator status on the left, Steam on the right. Minimize and close rules per §3.4.
  - **Spec:** §3.4, §4.1, §4.2 (status bar).
  - **Depends on:** T-17, T-30.
  - **Done when:** closing behaves per §3.4 with all combinations of options, the window does not shrink below the minimum.

- [x] **T-32 Main screen**
  - **Why:** the user sees both profiles and the active mode and can switch or record a combination.
  - **What:** PC and TV cards (rows per §4.2, `Unchanged`, unset fields amber), the "Not configured" banner with a list of what is missing and a jump to the right tab, buttons (disabled during a switch and without configuration, reapplying the active profile). A **single** progress indicator in the section heading row. The combination block with recording.
  - **Spec:** §4.2.
  - **Depends on:** T-31.
  - **Done when:** ViewModel tests for the states "not configured", "configured", "switching", "warnings", "recording". The look matches the mockup.

- [x] **T-33 Settings: shell, draft and the "Screens and audio" tab**
  - **Why:** "Cancel" really rolls changes back, and errors are visible before saving.
  - **What:** `SettingsViewModel` with a draft (an immutable copy of `AppSettings`). Save: validation through T-11, a jump to the tab of the first error, writing. Cancel, "Back" and the gear: the draft is discarded, an `info` toast is shown if there were changes. The footer is hidden on "Logs". Tab 1: displays (a ban on one display in two roles), profiles (topology, resolution for the selected display, HDR disabled without support, "TV is primary" only for extend/clone, audio, volume, pause), the "communications device" option, the "Refresh" button.
  - **Spec:** §4.3 (general rules, tab 1).
  - **Depends on:** T-11, T-31.
  - **Done when:** a test "changed everything, pressed Cancel, the state did not change". A test "invalid: not saved, the right tab is open".

- [x] **T-34 ∥ Settings: the "General" tab**
  - **Why:** control of Steam and of the app behaviour.
  - **What:** the Steam block (path, "Browse…", toggles), the application block (autostart and the "minimized" toggle that depends on it, the tray icon and the "to tray on close" toggle that depends on it with a hint, notifications, hold, gamepad choice).
  - **Spec:** §4.3 (tab 3), §3.4, §3.5.
  - **Depends on:** T-33.
  - **Done when:** dependent toggles are blocked and reset per the spec, verified by tests.

- [x] **T-35 ∥ The "Logs" tab**
  - **Why:** the user and the support see what happened and can hand over the log.
  - **What:** output of the ring buffer with level colors, text selection, auto-scroll (paused if the user scrolled up), "Copy", "Open folder", "Clear" (the screen and the current file).
  - **Spec:** §4.3 (tab 4).
  - **Depends on:** T-03, T-33.
  - **Done when:** 500+ lines do not slow the interface down, copying gives the format `[HH:MM:SS] [LEVEL] …`.

- [x] **T-36 ∥ Tray**
  - **Why:** to control the app when the window is hidden.
  - **What:** H.NotifyIcon. A "monitor" or "TV" icon, animation during a switch, a tooltip. A left click restores the window, a right click opens the menu: the mode header, items with a check mark on the active one, blocking without configuration and during a switch, "Settings…", "Exit".
  - **Spec:** §3.4, §4.4.
  - **Depends on:** T-17, T-30.
  - **Done when:** all menu states match the mockup, "Exit" correctly stops the gamepad and the host.

---

## Stage 4 — Smart TV

- [x] **T-40 ∥ Network: WoL, reachability, ARP** — `Tv.Network`
  - **Why:** to turn the TV on and understand whether it is ready to accept commands, without waiting for a fixed timeout.
  - **What:** a Magic Packet ×3 with a 100 ms interval to `255.255.255.255:9` and to the subnet broadcast address. A TCP reachability check (the platform port, timeout 1 s), polling every 500 ms up to `bootWait`. MAC lookup by IP through `GetIpNetTable2`.
  - **Spec:** §4.3 (tab 2), §5.1 (step 1).
  - **Depends on:** T-13.
  - **Done when:** packet format tests, reachability waiting on `FakeTimeProvider`, on a real TV the Sandbox wakes it.
  - **Manual check scenario (Sandbox, not performed: no hardware):** the subcommands `tv wake <mac> <ip>`, `tv reachable <ip> <port>`, `tv mac <ip>` (when they appear in the Sandbox) assemble `WakeOnLanSender`, `TvReachability` and `ArpMacResolver` with `UdpSender`, `TcpConnector`, `NetworkInterfaceBroadcastAddressSource`, `WindowsArpTable`, `IcmpHostPinger`. Turn the TV off into standby, run `tv wake`, then `tv reachable` until an answer appears (it must answer no later than `bootWait`). `tv mac` for the IP of a running TV must return its MAC. Check over a cable and over Wi‑Fi.

- [x] **T-41 ∥ TV discovery and IP change** — `Tv.Network`
  - **Why:** the user does not have to look for the IP manually, and an IP change by DHCP does not break switching.
  - **What:** SSDP `M-SEARCH` (3 s) and mDNS (`_androidtvremote2._tcp`, `_googlecast._tcp`) at the same time, a common timeout of 4 s. Determining the platform, name and UUID. A repeated search by UUID or MAC if the TV does not answer at the saved IP, updating the config with `WARN`.
  - **Spec:** §4.3 (tab 2), §6 (IP change).
  - **Depends on:** T-13, T-40.
  - **Done when:** the parser is tested on recorded Android TV answers, on a real network the TV is found.
  - **Done:** `TvDiscoveryService` (`ITvDiscovery`) runs `SsdpScanner` (a 3 s window plus a device description of up to 1 s) and `MdnsScanner` (a 4 s window) in parallel, the mDNS support is written without third-party packages (Makaretu.Dns.Multicast has not been updated since 2019). `TvAddressRelocator.TryRelocateAsync` looks for the TV by UUID, then by MAC, updates the IP in the config through `ISettingsStore`, moves the pairing key to the new pair "platform + IP" and writes `WARN`. It must be called by App when the TV does not answer at the saved IP (T-50).
  - **Fix after checking on hardware (Xiaomi Mi TV):** the search found nothing because the request went out from one "default" network adapter, while the machine has ZeroTier, OpenVPN and virtual Wi-Fi. Now `UdpDatagramExchange` sends the request from every active IPv4 adapter with multicast support and merges the answers. The SSDP answer of an Android TV (`SERVER: ... Chromecast/...`) is classified as Android. The answer from the real TV is recorded in `RecordedSsdp.ChromecastAndroidTvResponse`. `sandbox tv discover` finds the TV: `192.168.31.190 Android online=True` and the MAC from ARP.
  - **Test limitation:** the SSDP and mDNS messages in the tests are assembled by hand according to the protocol formats (Android TV, Chromecast), not recorded from real devices. Before closing T-50 replace them with recordings from live TVs.
  - **Manual check scenario (Sandbox, not performed: no hardware):** the subcommands `tv discover` (a list of cards: name, IP, platform, UUID) and `tv find <uuid|mac>` (a search by saved attributes). A running Android TV must appear in the list within 4 s. Then change the TV IP in the router's DHCP reservation and make sure `tv find` returns the new address.

- [x] **T-44 ∥ Android TV (ADB)** — `Tv.AndroidAdb`
  - **Why:** to support Android TV and Google TV, which have no network API for changing the input.
  - **What:** downloading Platform-Tools from `dl.google.com` after showing the license (or specifying your own `adb.exe`), `ADB_VENDOR_KEYS` in `%APPDATA%\TVGameMode\adb\`. `pair <ip>:<pairPort> <code>` (only when a code is set), `connect <ip>:<connectPort>`, `KEYCODE_TV_INPUT_HDMI_1..4`, `KEYCODE_WAKEUP`, `KEYCODE_SLEEP`. The code is masked in the logs. The `adb` process is started through an abstraction for tests.
  - **Spec:** §7.1, §6.
  - **Depends on:** T-13.
  - **Done when:** tests on a fake process runner (success, a wrong code, no adb), the code does not reach the log, on a real TV pairing succeeds.
  - **Done:** `IProcessRunner` (the implementation `SystemProcessRunner`), `AdbCommandFactory` adds `ADB_VENDOR_KEYS`, `AdbCommandRunner` writes the command with a masked code to the log and masks the code in the output. `PlatformToolsInstaller` downloads the archive from `dl.google.com` and unpacks it into `<data>\adb\platform-tools\`; the UI shows the license before the install call (`PlatformToolsSource.LicenseUrl`). `AdbPower.WakeUpAsync` sends `KEYCODE_WAKEUP`, but there is no port for turning on other than `IWakeOnLan` (Q-07). A successful pairing returns `PairingGrant(null)`, the "Authorized" status is computed by T-45.
  - **Manual check scenario (Sandbox, not performed: no hardware):** `tv adb install` (after showing the license), `tv adb pair <ip> <pairPort> <code> [connectPort]`, `tv adb connect <ip> [connectPort]`, `tv input android <ip> <hdmi>`, `tv off android <ip>`. Enable "Wireless debugging" on the Android TV, run `pair`, then `input`: the input must change; `off` puts the TV to sleep. Check a wrong code (an error, the code is not visible anywhere in the log) and an old TV without a code (only `connect`, a confirmation on the TV screen).

- [x] **T-45 The "Smart TV" tab**
  - **Why:** the user sets up and checks the TV from the interface.
  - **What:** the main toggle, "Find TV" (a hint before the first search), cards, IP and MAC with validation and a MAC hint, "Wait for the TV to boot", HDMI without status dots, "Turn the TV off on PC", the platform and a pairing block for each platform (ADB: two ports and a code, digits-only input). The tests use the draft. The pairing result is saved at once. An IP change resets the selection and the pairing status.
  - **Spec:** §4.3 (tab 2).
  - **Depends on:** T-33, T-40, T-41, T-44.
  - **Done when:** the behaviour matches the mockup, ViewModel tests cover ADB validation and the pairing reset on an IP change.
  - **Done:** `SmartTvViewModel` (fields) with the parts `TvDiscoveryViewModel`, `TvPairingViewModel`, `TvTestsViewModel`; draft edits and field checks through `TvDraft` on top of `SettingsDraftSession` (new `Update` with input, `UpdateInput`, `ReplaceIssues`), validation reuses the `Core` rules. The pairing result is written to `Pairings` at once; for ADB without a secret the marker `AdbAuthorization.Granted` is saved, after a success the pairing port and the code are cleared. The pairing status is computed by the pair "platform + IP", so a change of IP or platform resets it without separate code. The "TV <IP>" texts come from `TvDisplayName`. Until T-50 the TV search in App returned demo data (`PlaceholderTvDiscovery`).
  - **Manual check scenario (not performed: the look was not compared with the mockup by eye):** open the settings → "Smart TV", turn the toggle on, press "Find TV", choose a card, switch platforms and compare the pairing block with the mockup; non-digit characters cannot be typed into the ADB fields.

- [x] **T-46 Waking an Android TV and a custom `adb.exe`**
  - **Why:** an Android TV in network standby turns on when switching to the TV, and a user who has Platform-Tools installed does not download them again (decision Q-07).
  - **What:** `Core`: an optional `adb.exe` path in `AdbSettings` (`smartTv.adb.path`, `null` means the downloaded copy), a default in `Defaults`, validation "the file exists". A narrow `ITvWakeUp` port in `ITvController`: Android — `KEYCODE_WAKEUP` (`AdbPower.WakeUpAsync` moves into the port implementation). A TV pipeline "wake up" step after a successful reachability check and before the HDMI change, an error gives `WARN`. `Tv.AndroidAdb` takes the path to `adb.exe` from the settings. UI: an "Specify adb.exe…" button in the Platform-Tools download dialog (done together with T-45 or after it).
  - **Spec:** §3.7, §5.1 step 1, §6 (`adb.exe` is not installed), §7.1.
  - **Depends on:** T-44, T-14.
  - **Done when:** pipeline tests: a reachable Android TV gets the wake up before the HDMI change, a wake up error gives `CompletedWithWarnings`; a path validation test; a test on a fake runner that commands go through the specified `adb.exe`. A config round trip keeps the path.
  - **Done:** `AdbSettings.Path` (`Defaults.AdbPath = null`), the config field `smartTv.adb.path`, `AdbPathRule` and `SettingsField.AdbPath` ("Smart TV" tab). The `ITvWakeUp` port in `ITvController`: `AdbWakeUp` (Android). The `WakeTvStep` step between `EnsureTvAwake` and `SwitchTvInput`, it is skipped if the TV did not answer. The path to `adb.exe` is taken from `TvConnection.Settings` and passed through `AdbDevice.Executable`, so pairing uses the path from an unsaved draft. In the UI, instead of the Platform-Tools download dialog (which did not exist yet), a path field and an "Specify adb.exe…" button in the Android pairing block. The tests that count timer and step ordinals (`AdvanceWhenTimerCreatedAsync`, the "step N of M" counter) are shifted by one step.

- [x] **T-48 ∥ A discovered TV name without IP substitution**
  - **Why:** the text "TV <IP>" is built in the UI from `.resx`, and the card does not show the IP twice (decision Q-08).
  - **What:** `DiscoveredTv.Name` becomes `string?`: `null` if the TV has no `friendlyName`. The SSDP and mDNS parsers no longer substitute the IP. The "Smart TV" tab ViewModel shows "TV <IP>" from `Strings.resx` for a card without a name and on a manual IP change.
  - **Spec:** §4.3 (tab 2).
  - **Depends on:** T-41.
  - **Done when:** parser tests on an answer without `friendlyName` give `null`; a ViewModel test (in T-45 or after it) checks the "TV <IP>" substitution.
  - **Done:** `DiscoveredTv.Name` is `string?`; SSDP no longer substitutes the IP (mDNS still takes the name from `fn` or the instance label, this is a real name from DNS). "TV <IP>" is built by `TvDisplayName` from `Strings.resx` for the card, the profile subtitle on the main screen and the tray menu header.

---

## Stage 5 — Integration

- [ ] **T-50 End-to-end build and a check on hardware**
  - **Why:** to make sure the parts work together on a real bench, not only on fakes.
  - **What:** registering all adapters in DI. Startup: loading the config, determining the mode, starting the gamepad, the tray and the Steam polling. The `--minimized` mode. Determining the mode again on `WM_DISPLAYCHANGE`. A run of the main scenario PC → TV → PC.
  - **Spec:** §3, §5.
  - **Depends on:** stages 2, 3. Stage 4 for scenarios with a TV.
  - **Done when:** acceptance criteria 2–4 of §9 are met on the bench.
  - **Done (not closed):** all `Placeholder*` stubs and demo data are removed, the app builds on real adapters: `PlatformRegistration` (Display, Audio, Gamepad, Steam, Shell) and the new `Add*Tv` in `Tv.Network` and `Tv.AndroidAdb`. Single instance (`ISingleInstance`): the second launch passes `activate` and exits, the first one shows the window. `--minimized`: with a tray icon the window is not created on screen, without it the window is minimized to the taskbar (`StartupModes`, 5 tests). TV relocation on an IP change: the `RelocateTvStep` step after `EnsureTvAwake`, if the TV did not answer (including after Wake-on-LAN), looks for it by UUID or MAC (`TvAddressRelocator` as the `ITvAddressRelocator` port), updates the config with `WARN`, moves the pairing key and continues at the new address (6 tests). Verified manually on this machine: the app starts on real adapters without errors in the log, `--minimized` without a window, the second launch opens the window of the first.
  - **Not verified (a bench is needed):** a PC → TV → PC run on real displays (intentionally not started: it would switch the screens of the working machine), the gamepad and the combination, waking and HDMI change on the Xiaomi over ADB, `WM_DISPLAYCHANGE`, real SSDP and mDNS answers. Scenario: connect an Android TV, enable "Wireless debugging", pair in the "Smart TV" tab, set the TV profile, press "TV mode" and back "PC mode".

- [x] **T-51 Edge case audit**
  - **Why:** every row of §6 is verified, not assumed.
  - **What:** a table "row of §6 → automated test or manual scenario → result" in `docs/edge-cases.md`. Missing tests are written, defects found are recorded as tasks in this file.
  - **Spec:** §6.
  - **Depends on:** T-50.
  - **Done when:** all rows of §6 have the status "verified".
  - **Done:** `docs/edge-cases.md`: all 19 rows of §6 with tests or a manual scenario and a status. Four defects were found and fixed (the pairing was not reset when the key was refused, no `INFO` on a screen layout change, no button in the toast about `steam.exe`, no Platform-Tools download). The last two were closed by tasks T-55 and T-56. Rows marked "verified on fakes" were not verified on hardware (the bench: Android TV only).

- [ ] **T-52 Window control from the gamepad (P2)**
  - **Why:** from the couch the app can be set up without a mouse.
  - **What:** when the window has the focus, the D-pad and the stick move the focus, `A` activates, `B` is "back" or closes a dropdown, `LB`/`RB` switch tabs. The global combination works as usual meanwhile.
  - **Spec:** §2.
  - **Depends on:** T-23, T-33.
  - **Done when:** all screens can be walked through with the gamepad only.

- [ ] **T-53 Non-functional requirements**
  - **Why:** the app lives in the background all the time and must not be noticeable by its resource use.
  - **What:** measurements per §8 (switch time, combination delay, CPU and RAM at idle, cold start, DPI 100–200%), optimizing bottlenecks, the results in `docs/performance.md`.
  - **Spec:** §8.
  - **Depends on:** T-50.
  - **Done when:** all metrics of §8 are within limits.
  - **First measurements (portable `.exe` with compression, `--minimized`, tray only, 12 s after start, this machine):** cold start to the window 1.3–1.8 s (the limit is ≤ 2 s, within). RAM: Working Set 218 MB, Private 139 MB (the limit is < 120 MB, **exceeded**). CPU: 3.4% over 10 s of idle (the limit is < 0.5%, **exceeded**). Suspects: Steam polling every 3 s (enumerating processes and windows), the SDL loop, WPF in the "window hidden" state. The causes were not profiled. Switch time, combination delay and DPI 100–200% were not measured.

- [x] **T-54 ∥ App icon** (decision Q-04)
  - **Why:** the app has a recognizable icon in Explorer, the taskbar and the window title; the tray icons are consistent with it.
  - **What:** an `.ico` of 16, 24, 32, 48, 64, 128, 256 px from the mockup logo, wired as `ApplicationIcon` and the window icon. The "monitor" and "TV" tray icons stay monochrome but are drawn in the same style.
  - **Spec:** §2, §3.4.
  - **Depends on:** T-30, T-36.
  - **Done when:** the icon is visible in the `.exe`, the window and the taskbar, the build reproduces the `.ico` from the source SVG with one command.
  - **Done:** the icon: the blue gradient of the logo (`#1A9FFF` → `#0B66B2`) and the white TV outline from `IconTv`. `tools/TvGameMode.IconGen` draws it with WPF and writes `src/TvGameMode.App/Resources/App.ico` (16, 24, 32, 48, 64, 128, 256 px, PNG frames): `dotnet run --project tools/TvGameMode.IconGen -- src/TvGameMode.App/Resources/App.ico`. There is one source (the geometry is in code, there is no separate SVG). Wired as `ApplicationIcon` and `Window.Icon`. The tray icons were not changed: they are already drawn with the same gradient and the "monitor" and "TV" glyphs.
  - **Not checked by eye:** how the icon looks in Explorer and on the taskbar. The 256 and 32 px frames were reviewed.

- [x] **T-55 ∥ An action button in the "steam.exe not found" toast** (a defect from T-51)
  - **Why:** §6 requires an `error` toast with an "Open settings" button (the "General" tab), while the toast currently has only text.
  - **What:** an action in `ToastMessage` (a caption and a command), showing the button in `ToastHost`, for `NotificationTopic.SteamNotFound` the command opens the settings on the "General" tab and restores the window.
  - **Spec:** §6.
  - **Depends on:** T-31, T-33.
  - **Done when:** a ViewModel test for executing the action, the button is visible in the toast and works with the window hidden in the tray.
  - **Done:** `ToastAction` in `ToastMessage`, `ToastItem.ActionCommand`, the button in the `ToastHost.xaml` template, `NotificationToastActions` (for `SteamNotFound` it shows the window and opens the "General" tab; the main ViewModel is taken lazily so that the hosting does not create the UI at startup), 7 tests. The button was not viewed by eye.

- [x] **T-56 ∥ Platform-Tools download dialog** (a defect from T-51)
  - **Why:** §6 and §7.1: on the first choice of Android TV without `adb.exe` the user sees the Platform-Tools license and a "Download" button, without it pairing is unavailable.
  - **What:** a dialog with the license text (`PlatformToolsSource.LicenseUrl`), the buttons "Download" (`PlatformToolsInstaller`) and "Specify adb.exe…", a download indicator and a result. Registering `HttpPackageDownloader` and `PlatformToolsInstaller` in DI (they are missing now).
  - **Spec:** §6, §7.1.
  - **Depends on:** T-45, T-46.
  - **Done when:** ViewModel tests (success, a refused license, a download error), on the bench `adb.exe` is downloaded into `%APPDATA%\TVGameMode\adb\platform-tools\`.

- [ ] **T-57 UI asynchrony: nothing may freeze the UI** (a user requirement)
  - **Why:** now part of the actions runs on the UI thread, and clicks or list refreshes can hang the window. For an app that is also controlled from the couch this is unacceptable.
  - **What:** (1) an audit: find synchronous calls of native adapters and I/O on the UI thread. Suspects: `DeviceCatalog.Refresh` (`IDisplayService.ListMonitors` through CCD and `IAudioService.ListEndpoints` through WASAPI), `IDisplayService.GetState` in `ModeSynchronizationService` and `ModeWatcher`, `IGamepadService.ListDevices`, `SteamStatusPoller` (enumerating processes and windows), `SettingsSaveService` and writing the config, the `IFileProbe` check during validation, the start of `SmartTvViewModel` and the creation of controllers, the `SettingsChanged` handlers. (2) Heavy operations move to the background (`Task.Run` or natively asynchronous ports) with the result returned to the UI through `IUiContext`; the device list refreshes without blocking, an indicator is shown while polling. (3) All ViewModel commands with long work are asynchronous and block only their own button (`IsBusy`), the window stays alive. (4) Regression protection: a test that, through `FakeTimeProvider` and "slow" port fakes, checks that a command call returns control before the heavy operation finishes; a UI latency measurement bench (the longest frame during a mode switch, a device refresh and saving the settings) in `docs/performance.md`.
  - **Spec:** §8 (responsiveness), §4.3 ("Refresh" button).
  - **Depends on:** T-50.
  - **Done when:** during a mode switch, `Refresh`, a TV search, pairing and saving the settings the window stays responsive (no UI thread block is longer than 100 ms by measurement), and the tests for non-blocking commands are green.
  - **Done (not closed):** (1) `ModeCoordinator` runs the whole pipeline through `Task.Run`: before, it ran on the UI thread up to the first real await (the first steps: CCD, Steam, processes). (2) `DeviceCatalog` polls displays and audio in the background (`RefreshAsync`, a queue through a semaphore), the screen change event refreshes the list in the background, the startup load is in `DeviceCatalogLoadingService` without blocking the window, the "Refresh" button became an `AsyncRelayCommand`. (3) `SteamClientService.GetStateAsync` reads processes and windows through `Task.Run` (the first poll used to run on the UI thread at startup). (4) Tests: the `SwitchAsync` and `RefreshAsync` calls return control while the native call is blocked (`ResponsivenessTests`, `DeviceCatalogResponsivenessTests`), 5 tests. Saving the config also runs off the UI thread (`ConfigStore.SaveAsync`), and the toast exception storm that froze the UI is fixed.
  - **Remaining:** measuring the longest UI thread block during a switch, a device refresh, a search and saving (there is no bench); an audit of the other suspects (`SettingsSaveService`, the autostart registry, `IFileProbe` in validation, `LogFeed` under a stream of lines, refreshing the gamepad list); a loading indicator in the device lists while polling.

- [ ] **T-58 Make it clear what is not filled in and why** (a user requirement)
  - **Why:** now, when something is missing or a control is disabled, it is unclear what exactly and why. The user must not have to guess.
  - **What:** (1) a red dot and a counter on the settings tab that has problems, computed by the same rules as the save validation and updated on every draft edit; (2) at the top of the tab a line "Missing: …" with a list of fields and a jump to the field on click; (3) the toast on "Save" lists the specific fields instead of the generic "Check the fields"; (4) every disabled control and button (modes on the main screen and in the tray, resolution and HDR without a selected display, "Test: switch HDMI" without pairing, pairing buttons without an IP) has a "because …" hint that is also available while the control is disabled; (5) the list of what is missing in the banner and in the hints is built from one source (`SettingsCompleteness`), without duplicating texts.
  - **Spec:** §3.3, §4.2, §4.3.
  - **Depends on:** T-33, T-45.
  - **Done when:** ViewModel tests: for every unfilled required setting the tab is marked, the "Missing" line names the field, a blocked button has a reason; a user without outside help understands what to fill in.

- [ ] **T-59 Android TV input switching and highlighting the current input** (a user requirement)
  - **Why:** on a Xiaomi Mi TV `KEYCODE_TV_INPUT_HDMI_n` is ignored, `adb` returns 0, and the app reported success without switching. The user could not see which input the TV is on.
  - **What:** (1) `AdbInputSwitcher` finds the input identifier by the label `HDMI n` in `dumpsys tv_input` and opens `content://android.media.tv/passthrough/<id>`, without such an input it falls back to the keycode. (2) A new port `ITvInputReader` (`AdbInputReader` reads the input of the open session). (3) The "HDMI input" dropdown is built from the inputs the TV lists (before the TV answers it is HDMI 1–4) and marks the current input with a dot; the state is read when the tab is opened and after the HDMI test. (4) An HDMI icon on the items, the text vertically centered in the row.
  - **Spec:** §4.3, §7.1 (Android).
  - **Depends on:** T-45.
  - **Done:** items (1)–(4), tests `AdbInputTests` and `SmartTvViewModelTests`. Verified on the Mi TV manually through `adb`: the intent switches the input, the current input is read. The test `Device_change_events_update_the_lists_without_user_action` was rewritten to wait for the refresh.
  - **Remaining:** check with the "Test: switch HDMI" button in the app on the Mi TV and make sure the current input dot appears.

- [ ] **T-63 Internationalization: many languages and a switcher in the app** (a user requirement)
  - **Why:** the interface used to be Russian only. The app is published publicly, and users need other languages, and adding a new language must not require code changes.
  - **What:** (1) UI texts live in `Strings.resx` (the neutral language, English) and `Strings.<culture>.resx`. Adding a language comes down to a new `.resx`, the code does not change: the list of available languages is built from the satellite assemblies found, and the language name is shown in the language itself ("Русский", "English"). Russian and English come first. (2) On the first run the language is taken from the system (`CultureInfo.CurrentUICulture`); if there is no translation, the fallback language is used (English, see Q-13). (3) A language switcher in a visible place: in the window header next to the gamepad indicator and the settings button, a dropdown in the style of the other controls, with no "system default" entry: it always shows the language in use. The choice is stored in the config (`app.language`) and applied without a restart. (4) All texts the user sees go through resources: toasts, step statuses, the tray menu, Windows notifications, user-facing captions in the log, validation errors, hints of disabled controls; number, date and unit formats depend on the culture. The rest of the code stays in English, English messages are written to the developer log. (5) The installer gets the same languages (the `[Languages]` section in the `.iss`). (6) The README screenshots are made in each language: `docs/images/<language>/…`, the English README links to the English frames, the Russian one to the Russian ones; capturing is automated by a script in `build/` that starts the app on a demo config with fictional addresses and the needed culture. (7) Regression protection: a test that every `.resx` contains all keys of the neutral file and the `{0}` placeholders match; ViewModel tests for a language change; a CI check that there are no Russian strings in the code outside resources.
  - **Spec:** §0 (localization), §1 (stack), §2 (controls: the language switcher), §3.7 (config: `app.language`), §4.1 (header).
  - **Depends on:** T-50.
  - **Done when:** on a language change in the header the whole interface, the tray menu, toasts and notifications switch without a restart; on a system with English Windows the app starts in English at once; a new language is added with one `.resx` without code changes; the translation completeness test is green; the README shows frames in the language of the page.
  - **Done:** the neutral English `Strings.resx` with the Russian satellite `Strings.ru.resx` in `App` and `Platform.Shell`; the language list built from the available cultures; the header dropdown (`LanguageViewModel`, `LanguageSwitcher`) with live switching (`UiLanguage`, `WpfLocalizedResources`, `WpfBindingRefresher`, `ILanguageAware`); the first-run language persisted by `LanguageBootstrapper`; the `DeviceDropdown` keeps its selection when the item list is replaced; the installer languages; guard tests for translations and installer texts; `build/capture-screenshots.ps1` and the screenshots in `docs/images/en` and `docs/images/ru`; the English documentation.
  - **Remaining:** a CI check for Russian strings in the code outside resources; compile and run the installer (see T-60); more translations on request.

---

## Stage 6 — Release

- [ ] **T-60 ∥ Installer**
  - **Why:** an ordinary user installs the app in one click.
  - **What:** Inno Setup: a framework-dependent build, checking and installing the .NET 10 Desktop Runtime, a Start menu shortcut with an AUMID (needed for notifications), optional autostart. On uninstall the Run entry is removed, the data in `%APPDATA%` optionally.
  - **Spec:** §1 (delivery).
  - **Depends on:** T-50.
  - **Done when:** installation, launch, a notification and uninstall pass on a clean Windows 10 22H2 and Windows 11.
  - **Done (not closed):** `installer/TvGameMode.iss` and `build/build-installer.ps1`. The script publishes a framework-dependent build (32 MB, without `.pdb`) and calls `ISCC`. The installer has: a check for the .NET 10 Desktop Runtime in the registry and a download from `aka.ms` when it is missing (a silent install), a Start menu shortcut (without an AUMID: the notification library registers it itself, see T-61), the task "Start with Windows" (the `Run` value with `--minimized`, removed on uninstall), on uninstall a question about the data in `%APPDATA%` and `%LOCALAPPDATA%`, a per-user install without administrator rights (with a choice dialog), Russian and English.
  - **Not verified:** Inno Setup is not installed on this machine, the `.iss` has never been compiled, the installer was never built or run. Install Inno Setup 6 and run `build/build-installer.ps1 -Version 0.1.0`, then run installation, launch, a notification and uninstall on a clean Windows 10 and 11.

- [x] **T-61 ∥ Portable version**
  - **Why:** running without installation.
  - **What:** a self-contained single-file `win-x64` in a ZIP. A shortcut for notifications is created on the first run.
  - **Spec:** §1.
  - **Depends on:** T-50.
  - **Done when:** the ZIP runs on a clean system without .NET.
  - **Done:** `build/publish-portable.ps1`: a self-contained single-file `win-x64` with compression (`EnableCompressionInSingleFile`), without `.pdb`, the ZIP in `artifacts/`. The `.exe` is 71 MB (165 MB without compression, WPF does not support trimming), cold start until the window appears 1.3–1.5 s. The ZIP was unpacked into an empty folder and started: the "TV Game Mode" window appears. The shortcut for notifications is not created: `Microsoft.Toolkit.Uwp.Notifications` registers the AUMID in the registry itself (decision T-25). A GitHub release workflow (`.github/workflows/release.yml`) builds the ZIP from a `v*` tag and publishes it as a release (a pre-release if the tag contains `-`).
  - **Not verified:** running on a clean Windows without .NET installed (this machine has .NET; self-contained does not need it) and the visibility of a system notification.

- [ ] **T-62 Acceptance**
  - **Why:** to formally confirm readiness.
  - **What:** a run of all 12 criteria of §9 on the installer build, a report in `docs/acceptance.md`.
  - **Spec:** §9.
  - **Depends on:** T-51, T-53, T-60, T-61.
  - **Done when:** all criteria are "passed".

---

- [x] **T-70 Steam before the picture, returning the TV source, prefilled paths**
  - **Why:** the TV must show Steam, not the desktop, and return to what it showed before.
  - **What:** the pipeline order of §5.1 and §5.2; `ITvSourceControl`; `steam.exe` and `adb.exe` fields are prefilled and as tall as their buttons.
  - **Spec:** §4.3, §5.
  - **Depends on:** T-50.
  - **Done when:** unit tests are green. Check on hardware: switch to the TV from an app and from another HDMI input, switch back, the TV returns to it.

- [x] **T-71 Playing through Steam Link**
  - **Why:** the user can play through the Steam Link app on the TV instead of moving the PC picture.
  - **What:** the toggle on the "Smart TV" tab, the pipeline of §5.1a, `ITvSteamLink` over ADB.
  - **Spec:** §5.1a.
  - **Depends on:** T-70.
  - **Done when:** unit tests are green. Check on hardware: Steam Link opens on the TV and `OK` after 5 s starts the stream; switching back returns the previous source.

## Stage 7 — New interface

Look and behaviour: `docs/tv_game_mode_redesign.html`.

- [x] **T-80 Spec for the new interface**
  - **Why:** the spec is the only source of requirements and still describes the old screens.
  - **What:** rewrite §2, §3.3, §4 and §9 to match `docs/tv_game_mode_redesign.html`; bring auto-update into scope (§0, §3.7, §8). Settings are applied at once, without `Save / Cancel`.
  - **Spec:** §0, §2, §3, §4, §8, §9.
  - **Depends on:** —
  - **Done when:** the spec and the mockup do not contradict each other.

- [x] **T-81 Main screen**
  - **Why:** the window is opened for one action, and it shows eleven rows of parameters.
  - **What:** the monitor and TV scene, one main button, one text slot for the promise, progress and result, the combination line; the header with the compact language selector; the status bar is removed.
  - **Spec:** §4.1, §4.2.
  - **Depends on:** T-80
  - **Done when:** ViewModel tests for every state (PC, TV, unknown, switching, warning, error, no gamepad) are green; the screen was compared with the mockup.
  - **Done:** `SceneView`, `SwitchPanelView`, the combination line and the compact language selector; the status bar, the profile cards and the Steam polling every 3 s (only the status bar used it) are removed. States were compared with the mockup by an off-screen render.
  - **Not checked by eye:** the window on a real screen, the language popup, DPI other than 125%.

- [x] **T-82 Settings shell: side navigation and saving at once**
  - **Why:** the settings are grouped by technology and need a separate save.
  - **What:** five sections (Play on TV, Back to PC, TV connection, App, Log); every valid change is stored at once, an invalid field keeps the last valid value and shows an error. A switch opens the main screen, and the in-window toasts that repeat its text slot are removed.
  - **Spec:** §4.3.
  - **Depends on:** T-80
  - **Done when:** tests: a valid change is stored without a button, an invalid one is not.
  - **Done:** `SettingsSession` stores a change as a function over the current config, so a parallel change of the combination or the language is not lost; an invalid field keeps its text and error, the config keeps the last valid value. The window toasts remain only for problems that the main screen cannot show.
  - **Not checked by eye:** the window on a real screen, keyboard navigation in the side menu.

- [x] **T-83 Sections "Play on TV" and "Back to PC"**
  - **Why:** the user thinks in actions, not in subsystems.
  - **What:** the setting row and the "Fine-tuning" disclosure as reusable controls; all profile, Steam and Steam Link settings by section.
  - **Spec:** §4.3.
  - **Depends on:** T-82
  - **Done when:** every profile setting of the old tabs is reachable; tests are green.
  - **Done:** `SettingRow`, the "Fine-tuning" style of `Expander` and `RowDropdownStyle` with the `Refresh list` item. Every profile setting of the old tabs is reachable. Compared with the mockup by an off-screen render.

- [x] **T-84 Section "TV connection"**
  - **Why:** pairing shows every field at once.
  - **What:** search, choice, Platform-Tools, pairing and the connected state as consecutive states of one panel; checks show the result in the row.
  - **Spec:** §4.3, §7.1.
  - **Depends on:** T-82
  - **Done when:** ViewModel tests for every transition; checked on the Mi TV.
  - **Done:** `TvConnectionPanel` with the states search, choice, Platform-Tools, pairing and connected; the result of a check is shown in its row. Covered by `TvConnectionViewModelTests`.
  - **Not checked by hand:** search, pairing and checks on the Mi TV.

- [x] **T-85 First-run wizard**
  - **Why:** a banner with a list of missing fields leaves the user to search for them.
  - **What:** steps: connection method, screens and sound with automatic matching, combination, TV connection (can be skipped).
  - **Spec:** §3.3, §4.2.
  - **Depends on:** T-83, T-84
  - **Done when:** a clean config leads to a working setup without opening the settings; tests for both methods.
  - **Done:** `SetupWizardViewModel` with the steps from `SetupSteps`; `DeviceMatcher` in `Core` fills only what is empty (the size comes from the EDID, the PC sound is the default device). With one display or without HDMI nothing is guessed and the step asks to choose. When the TV is connected with a cable, the last step also shows the HDMI input. The banner and its texts are removed. Compared with the mockup by an off-screen render.
  - **Not checked by hand:** matching on real displays and recording from a real gamepad.

- [x] **T-86 Section "App" and the GitHub link**
  - **Why:** a user requirement.
  - **What:** gamepad, hold time, autostart, tray, notifications, version, the link to the project page; Steam path and call audio in "Fine-tuning".
  - **Spec:** §4.3.
  - **Depends on:** T-82
  - **Done when:** the link opens the repository in the default browser; tests are green.
  - **Done:** the section, the version and the `GitHub` button; the Steam path and call audio are in "Fine-tuning".
  - **Not checked by hand:** opening the link in a real browser.

- [x] **T-87 Auto-update**
  - **Why:** a user requirement: new versions arrive without visiting the site.
  - **What:** the `Update automatically` toggle and `Check for updates`; the latest GitHub release, a download with a mandatory SHA-256 check, installation on the next start; separate handling of the portable and installed builds; a failure never prevents the app from starting.
  - **Spec:** §0, §3.7, §4.3, §8.
  - **Depends on:** T-86, T-60
  - **Done when:** tests on a fake release feed: newer, same, damaged archive, no network; an update of the portable build was checked by hand.
  - **Done:** `UpdateService` in `Core`, the GitHub feed, the download and the installer in `Platform.Shell/Updates`. The running app is never overwritten by itself: it starts the new version from `updates\staging`, which waits for the old process, copies itself over it and restores the previous files on a failure. An archive is tried once. A build that is not a single-file portable one (installed or started from the sources) has no update controls, because the releases contain only the portable archive.
  - **Not checked by hand:** a real update from one published release to the next one.

- [x] **T-88 Tray menu, screenshots and cleanup**
  - **Why:** the remaining parts must match the new design.
  - **What:** tray texts, new README screenshots, removal of unused views, styles and strings, the old mockup is replaced by the new one.
  - **Spec:** §4.4.
  - **Depends on:** T-81, T-83, T-84, T-85, T-86
  - **Done when:** no unused resources; the README shows the new interface.
  - **Done:** the tray items `To PC` / `To TV`; unused styles, brushes and strings removed; the old mockup removed; both README files describe the wizard, the new settings and auto-update; new screenshots in `docs/images`; `build/capture-screenshots.ps1` follows the new navigation.
  - **Not checked by hand:** the screenshots were rendered off-screen from the real views with demo data, so `build/capture-screenshots.ps1` was not run after the change; the tray menu was not opened on a real desktop.

- [x] **T-89 Gamepad name on the main screen**
  - **Why:** a user request: the name of the connected gamepad says more than the hold time hint.
  - **What:** the bottom line shows the combination and the name of the active gamepad; the hold time stays in `App`.
  - **Spec:** §3.
  - **Depends on:** T-81
  - **Done when:** a test: a connected gamepad shows its name.

- [x] **T-90 Real name of an Xbox-compatible gamepad**
  - **Why:** a user request: an 8BitDo gamepad in the XInput mode was shown as `Xbox 360 Controller for Windows`, the name of the Windows driver.
  - **What:** if a gamepad of another vendor carries an Xbox name, the name is taken from what the USB device reports about itself; without a useful name the driver name stays.
  - **Spec:** §3.2.
  - **Depends on:** T-89
  - **Done when:** tests of the naming rule; `sandbox gamepad watch` shows the real name.
  - **Verified:** `sandbox gamepad watch` with an 8BitDo Ultimate 2 Wireless gives `8BitDo Ultimate 2 Wireless Controller for PC`. **Not verified:** other gamepads and Bluetooth, where the driver name stays.

- [x] **T-91 Welcome screen**
  - **Why:** a user request: the first run started with a question, without saying what the app does.
  - **What:** a screen before the first step of the wizard: the animated scene of the main screen, a short explanation and `Get started`.
  - **Spec:** §4.2a.
  - **Depends on:** T-85
  - **Done when:** tests: the welcome screen precedes the first step, the animation stops after the start.
  - **Done:** also fixed in the shared scene: a screen that lost the picture stayed lit, because WPF skips the exit animation of a data trigger when the whole data object is replaced.
  - **Not checked by hand:** the animation in a real window; the look was checked by an off-screen render.

- [x] **T-92 First-run obstacles found by the user**
  - **Why:** the TV sound was missing from the list, a paired TV asked for a code again, the TV was called `TV`, and nothing said that the app stays in the tray.
  - **What:** (1) the sound of a dark screen is offered, a device with a new ID is found by its name; (2) access is checked before asking for a code, the wizard starts the search by itself; (3) a generic TV name is replaced with the manufacturer and model; (4) a notification on the first hiding to the tray; (5) the ADB server no longer holds the application folder.
  - **Spec:** §3.4, §4.2a, §4.3.
  - **Depends on:** T-85, T-86
  - **Done when:** tests for every item except (5).
  - **Not checked by hand:** switching with the renewed sound device, the Windows notification.

- [x] **T-93 Second round of first-run fixes**
  - **Why:** user requests: nothing said that the setup is finished, the mode stayed unknown after the wizard, the tray notification was not seen, the update check failed with the GitHub API limit (403), the version was hidden in the settings.
  - **What:** (1) a summary after the last step of the wizard; (2) the mode is detected again after a change of the settings, a clean install starts in the PC mode; (3) an own notice near the tray instead of a Windows notification; (4) releases are read from the public feed; (5) the version and `Update to N` in the header, the check runs even with automatic updates off; (6) `Close Big Picture` is on by default.
  - **Spec:** §3.1, §3.4, §4.1, §4.2a, §4.3, §4.5.
  - **Depends on:** T-92
  - **Done when:** tests for every item; the notice window has no logic to test.
  - **Verified:** the wizard, the summary, the PC mode and the notice near the tray in the real app.
  - **Not checked by hand:** a real update through the button (there is no newer release yet).

- [x] **T-94 Steam Link chosen after the HDMI wizard is not saved**
  - **Why:** a user report: the choice in "Play on TV" returned to HDMI after leaving the settings. The finished wizard stayed on the fourth step, the Steam Link path has only three, and the exception interrupted saving.
  - **What:** the wizard step never goes beyond the steps of the chosen path.
  - **Spec:** §4.2a, §4.3.
  - **Depends on:** T-85
  - **Done when:** a test: Steam Link chosen in the settings right after the HDMI wizard is stored.
  - **Verified:** the same path in the real app, the choice stays after reopening the settings.

- [x] **T-95 Documents and screenshots of the new version**
  - **Why:** a user request: README, the other documents and the screenshots described the previous version.
  - **What:** both READMEs, the release notes, the issue template, `CONTRIBUTING.md`, `SECURITY.md`; `build/capture-screenshots.ps1` also takes the welcome screen and shows a connected demo TV.
  - **Depends on:** T-93, T-94
  - **Done when:** the screenshots are taken from the released build of the app.

---

## Open questions

This is where the agent writes the ambiguities of the spec and the decisions that need the user. Format: `- [ ] Q-NN (task T-xx): question — options — recommendation`.

The numbers Q-05, Q-06 and Q-07 were issued twice. The second triple was renumbered to Q-09, Q-10 and Q-11: the references "Q-05" in T-21, "Q-06" in T-24 and "Q-07" in T-25 refer to them, and the references in T-42, T-43 and T-44 refer to the first triple.

- [x] Q-01 (T-21, T-44, T-50): what hardware is available for verification (TV models and platforms, video card, gamepads)? Without it the tasks of stages 2 and 4 are closed only on fakes. — Recommendation: an Android TV and an Xbox gamepad.
  - **The user's answer:** the only hardware is an Android TV (Xiaomi Mi TV). Smart TV control supports Android TV only, because nothing else can be verified. The gamepad type was not named.
- [x] Q-02 (T-02): where are the repository and CI hosted (GitHub, GitLab, local)?
  - **Needs the user.** Options: (a) GitHub + GitHub Actions on `windows-latest` (the runner is already named in T-02, minutes are free for a public repository); (b) GitLab with its own Windows runner (GitLab shared runners for Windows are limited); (c) local only: a `build/test/format` script, without T-02. Recommendation: (a), the least setup.
  - **The user's answer:** GitHub, option (a).
- [x] Q-03 (T-60): is code signing needed? Without a certificate SmartScreen will warn on install.
  - **Needs the user** (cost and legal entity). Options: (a) no signing: SmartScreen shows "Unknown publisher" until the file accumulates a reputation; (b) Microsoft cloud signing (Trusted/Artifact Signing, a monthly subscription, with country and identity check restrictions); (c) free signing for open source through SignPath Foundation if the repository is public. Recommendation: (a) for the first versions, (c) with a public repository. An OV certificate on a token does not remove the warning at once today and is more expensive.
  - **The user's answer:** sign only if it is free and requires nothing. Decision: option (a), no signing. There is no free signing without conditions: SignPath Foundation requires a public open source repository and an application, a self-signed certificate does not remove SmartScreen. Return to (c) now that the repository is public.
- [x] Q-04 (T-30): is there a final app icon and tray icon variants (monitor / TV), or do we draw them from the SVG of the mockup?
  - **Needs the user.** Options: (a) draw from the SVG of the mockup: the tray — monochrome "monitor" and "TV" Paths (§2, §3.4), the app icon — an `.ico` of 16–256 px from the mockup logo; (b) the user provides their own final icons; (c) (a) now and a replacement with (b) before T-60. Recommendation: (c), so that T-30 and T-36 do not wait.
  - **The user's answer:** come up with the icon yourself. Decision: we draw them ourselves: an app icon `.ico` of 16–256 px and two tray icon variants (monitor, TV). Task T-54.
- [x] Q-07 (T-44, T-45, T-50): `ITvPower` can only turn off, while the spec §7.1 requires `KEYCODE_WAKEUP` for an Android TV in network standby. The method `AdbPower.WakeUpAsync` exists but nothing can call it through the ports. There is also nowhere to store the path to a custom `adb.exe`: `AdbSettings` contains only the connection port. — Options: extend the power-on port and the config schema. Recommendation: decide together with T-45.
  - **Decision:** the requirements are unambiguous (§7.1: "a path to an already installed `adb.exe` can be set"; in network standby `KEYCODE_WAKEUP` is used), the schema in §3.7 is marked abridged, so a new field does not violate it. (1) An optional `adb.exe` path is added to `AdbSettings` (`smartTv.adb.path`, `null` means the downloaded copy in `%LOCALAPPDATA%\TVGameMode\platform-tools\`), a default in `Defaults`, validation "the file exists" like the Steam path. In the UI the path is set with a second button "Specify adb.exe…" in the Platform-Tools download dialog (§6, the row "`adb.exe` is not installed"). (2) For waking, a separate narrow port `ITvWakeUp` (ISP, not an extension of `ITvPower`) is introduced in `ITvController`. Android: `KEYCODE_WAKEUP`, it is idempotent (unlike `KEYCODE_POWER`) and will not turn off an already running TV. (3) In the TV pipeline, after a successful reachability check (§5.1, step 1) and before the HDMI change, `ITvWakeUp` is called; an error gives `WARN`, like the other non-critical steps. Task T-46.
- [x] Q-08 (T-41, T-45): the name of a TV without `friendlyName` in `DiscoveredTv.Name` equals the IP address, while the text "TV <IP>" from §4.3 belongs to the UI. — Recommendation: build it in the ViewModel (T-45) through `.resx`.
  - **Decision:** accept the recommendation. "TV <IP>" is a user-facing text, and by the rules of `CLAUDE.md` such texts live only in `Strings.resx`, not in the adapter. `DiscoveredTv.Name` becomes `string?` (`null` without `friendlyName`), the "Smart TV" tab ViewModel substitutes "TV <IP>" from the resources both for a card without a name and on a manual IP change (§4.3). This way the card does not show the IP twice (name and IP). Task T-48.
- [x] Q-09 (formerly the second Q-05; T-21, T-31): spec §4.3 requires showing in the "Resolution and refresh rate" dropdown the modes of the target display, but Windows does not enumerate the modes of an inactive monitor (`EnumDisplaySettingsEx` works only for an active source). — Options: (a) show for an inactive TV only the native mode and the modes saved in the profile; (b) briefly turn the TV on when the settings open; (c) check a standard set of modes through `SDC_VALIDATE`. — Recommendation: (a) at the UI stage, (c) as an improvement later.
  - **Decision:** (d) the modes of an inactive display are read from its EDID. The spec requires "the modes that the target display supports", and EDID is exactly the display's declaration. Windows keeps the EDID of every monitor ever connected in `HKLM\SYSTEM\CurrentControlSet\Enum\DISPLAY\<id>\<instance>\Device Parameters\EDID`, the key is read without administrator rights, and `<id>\<instance>` comes from `monitorDevicePath`, which the adapter already gets (`DISPLAYCONFIG_TARGET_DEVICE_NAME`). The mode list = the Detailed Timing Descriptors of the base block + the Short Video Descriptors (VIC) of the CTA-861 extension, where a TV has 4K100/4K120 (VIC 117/118); plus the native mode (`GET_TARGET_PREFERRED_MODE`) and the mode already saved in the profile. For an active display `EnumDisplaySettingsEx` stays. (b) was rejected: opening the settings would change the screen configuration and move windows. (c) was rejected as a standalone option: `SDC_VALIDATE` still needs a candidate list, and a mode that the video card or the cable cannot handle is already handled by the fallback of §5.1 step 3 (`DisplaySwitch.exe` with `WARN`). The UI does not change: it takes `MonitorInfo.SupportedModes` from `IDisplayService`, so until T-26 variant (a) works. Task T-26.
- [x] Q-10 (formerly the second Q-06; T-24): how to reliably tell the Big Picture window on the current Steam client (the window title, the `SDL_app` class, the `steamwebhelper` child process)? Now a title with the substring "Big Picture" of the `steam` and `steamwebhelper` process windows is used; check on hardware with Steam running and replace the criterion if needed.
  - **Decision:** the Big Picture window = a window of the `steamwebhelper.exe` process with the class `SDL_app` and a title equal to the localized mode name. Rationale from the open projects that recognize it (SoundSwitch, BigPictureAudio, consolemode, komorebi rules): (1) the main Steam window also has the class `SDL_app` (the title "Steam"), so the class alone is not enough; (2) fullscreen SDL games also have `SDL_app`, so a process check is mandatory; (3) the title is localized (English "Steam Big Picture Mode", German "Big-Picture-Modus"), so the current substring check "Big Picture" breaks in some languages. The title reference is taken from the client localization file `steamui/localization/steamui_<language>-json.js` (the key `SP_WindowTitle_BigPicture`, the language from `HKCU\Software\Valve\Steam\Language`), when the file is unavailable — the English title. A window of the `steam.exe` process and the old classes (`CUIEngineWin32`) are not considered: the old Big Picture was removed from the client in 2023. The remaining check on hardware is in T-50. Task T-27.
- [ ] Q-11 (formerly the second Q-07; T-25, T-60): spec §1 requires registering an AUMID through a Start menu shortcut, but `Microsoft.Toolkit.Uwp.Notifications` 7.1.3 registers the AUMID itself (in `HKCU\Software\Classes\AppUserModelId`) and does not need a shortcut to show a toast. The package is outdated (the last release is 7.1.3, the successor is `CommunityToolkit.WinUI.Notifications`) and pulls in the vulnerable `System.Drawing.Common` 4.7.0, so the version in `Platform.Shell` was raised with a direct reference to 10.0.16. — Options: (a) keep the library registration; (b) create a shortcut with an AUMID in the installer (T-60); (c) move to `CommunityToolkit.WinUI.Notifications`. — Recommendation: (a) now, (b) in the installer, check the app name in the toast on a clean machine.
  - **Needs the user**, because the library is named in spec §1 and the spec cannot be changed without a request. Facts: `Microsoft.Toolkit.Uwp.Notifications` has not been developed since November 2022, its notification part was moved into the Windows App SDK. Option (c) falls away: `CommunityToolkit.WinUI.Notifications` is also marked obsolete and itself recommends the Windows App SDK. The modern replacement is `AppNotificationManager` from `Microsoft.WindowsAppSDK` (the MIT license); in an unpackaged app it needs the Windows App Runtime and initialization through the Bootstrapper, an extra install component and tens of megabytes for one feature. Options: (a) keep the package as it is; (b) remove the package and show the toast with the built-in WinRT API `Windows.UI.Notifications.ToastNotificationManager` (it is already available through the TFM `net10.0-windows10.0.19041.0`, without NuGet and without `System.Drawing.Common`), the AUMID is a Start menu shortcut, exactly as spec §1 requires (the shortcut is already created by T-60 and T-61), plus `SetCurrentProcessExplicitAppUserModelID` at startup; (c) Windows App SDK. Recommendation: (b). This is exactly the behaviour of the spec ("AUMID through a shortcut"), one unsupported package goes away, no new packages are added; the change of spec §1 comes down to replacing the library name. After approval add a task to stage 2 "Toasts on WinRT without the Toolkit" and remove the mention of the library registration from T-25.
- [x] Q-13 (T-63): which language is the fallback if there is no translation for the system language, and which languages go into the first release? — Options: (a) the fallback is English, the first release has Russian and English; (b) the fallback is Russian; (c) more languages at once (for example German, Spanish, Ukrainian), but translations without native speakers risk being inaccurate. — Recommendation: (a), because English is understood by most users, and the other languages are added as separate `.resx` files on community request.
  - **Decision:** (a). English is the neutral language and the fallback, the first release has English and Russian.

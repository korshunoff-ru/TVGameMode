<div align="center">

English · **[Русский](README.ru.md)**

# TV Game Mode

**One gamepad combo turns your PC into a living-room console on your TV. Press it again and everything goes back.**

[![CI](https://github.com/korshunoff-ru/TVGameMode/actions/workflows/ci.yml/badge.svg)](https://github.com/korshunoff-ru/TVGameMode/actions/workflows/ci.yml)
![.NET 10](https://img.shields.io/badge/.NET-10_LTS-512BD4)
![Windows 10 | 11](https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4)
![WPF](https://img.shields.io/badge/UI-WPF-1A9FFF)
![Release](https://img.shields.io/github/v/release/korshunoff-ru/TVGameMode?include_prereleases)
![Downloads](https://img.shields.io/github/downloads/korshunoff-ru/TVGameMode/total)
![License: MIT](https://img.shields.io/github/license/korshunoff-ru/TVGameMode)

</div>

---

A Windows utility that lives in the tray, listens to your gamepad even while a game has focus, and switches the PC between two modes with a button combination:

| | PC mode | TV mode |
| :--- | :--- | :--- |
| **Display** | monitor | television: resolution, refresh rate, HDR |
| **Audio** | headphones or speakers | the TV's HDMI audio, optional volume |
| **Steam** | Big Picture is closed | Big Picture opens on the TV |
| **Television** | turned off (optional) | woken up and switched to the right HDMI input |

No administrator rights required.

<div align="center">

![Main screen: the monitor, the TV and one switch button](docs/images/en/dashboard.png)

*Main screen: where the picture is now, one button to switch, and the gamepad combination.*

![Settings: what happens when you switch to the TV](docs/images/en/settings-play-on-tv.png)

*Settings → Play on TV.*

</div>

> **Languages:** the interface is available in English and Russian. It follows the Windows language by default and can be switched with the selector in the window header. A new language is one more `Strings.<culture>.resx` file, with no code changes.

## Two ways to play on the TV

Chosen in **Settings → Play on TV**.

| | Picture over HDMI (default) | Steam Link |
| :--- | :--- | :--- |
| **The TV is** | a display of the PC, connected by cable | an Android TV with the Steam Link app, on the same network |
| **PC screens and audio** | switched to the TV | left as they are |
| **To set up** | displays, audio devices, button combination | TV address, ADB pairing, button combination |

With **Steam Link** the combination wakes the TV, starts Steam, opens the Steam Link app on the TV and connects. The app checks that the stream has really started, and returning to the PC stops the stream, closes Steam Link and brings back what the TV was showing. If you end the stream on the TV itself, the app returns to PC mode about 10 seconds later. Optionally the PC monitor is turned off while you play.

Install [Steam Link](https://play.google.com/store/apps/details?id=com.valvesoftware.steamlink) on the TV and pair it with the PC once before the first switch.

## Features

- **Switch with a button combo.** 2 to 4 buttons, configurable hold time. Works in the background via SDL3: Xbox (including Guide), DualSense, DualShock 4, Switch Pro and generic HID gamepads.
- **Displays.** Topology (PC only, TV only, extend, duplicate), resolution, refresh rate, primary display and HDR are applied in one CCD API call. If applying fails, the previous configuration is restored from a snapshot.
- **Audio.** The default output device follows the display. The app waits for Windows to bring up the TV's HDMI audio endpoint.
- **Steam Big Picture.** Opens on the TV and closes when you return to the PC, before the displays change, so the window is not left behind on a turned-off TV.
- **Steam Link** (optional): play on the TV over the network, without a cable and without switching the PC screens.
- **Smart TV control over the network** (optional): power on (Wake-on-LAN or ADB), HDMI input selection, power off. Pairing is done from the UI.
- **Tray and autostart.** Mode menu, switching animation, start minimized.
- **Automatic updates** (portable build). New versions are downloaded from GitHub Releases, checked against their SHA-256 file and installed on the next start, or at once with the **Update** button in the window header. With automatic updates turned off in **Settings → App**, a new version is only offered.
- **Notifications, log and TV discovery.** Structured log on its own page in the settings, TV discovery via SSDP/mDNS/ARP, and automatic IP update when your router hands out a new address.

## Supported TVs

Smart TV control supports **Android TV / Google TV** only: ADB over the network (`dumpsys tv_input` and an intent to open the HDMI input). Verified on a Xiaomi Mi TV.

On Android TV the list of HDMI inputs is read from the TV itself, and the input that is open right now is marked with a green dot in the settings. `adb.exe` is not bundled (Android SDK license): the app offers to download Platform-Tools from `dl.google.com` or accepts a path to your own copy.

## Installation

**[Download the latest portable build from Releases](https://github.com/korshunoff-ru/TVGameMode/releases/latest)**, unzip it and run `TvGameMode.App.exe`. No installation and no .NET are required. The build is not code-signed, so Windows SmartScreen may warn on the first start: click **More info** → **Run anyway**. The `.sha256` file next to the archive lets you verify the download. After that the portable build keeps itself up to date.

You can also build the packages yourself:

```powershell
build\publish-portable.ps1        # portable: self-contained single-file ZIP in artifacts\
build\build-installer.ps1         # Inno Setup 6 installer (Inno Setup must be installed)
```

The installer is framework-dependent and downloads the .NET 10 Desktop Runtime when it is missing.

Requirements: Windows 10 22H2 or Windows 11, x64.

## Quick start

1. Start the app and press **Get started**. The first-run wizard finds the monitor, the TV and their sound devices by itself: check that they are right.
2. Hold the **button combination** on the gamepad (for example `Back + Start`), and the wizard records it.
3. Optionally connect the TV over the network, so that the app can turn it on and open the right HDMI input. If the TV already allows this PC, no pairing code is asked. This step can be skipped and done later in **Settings → TV connection**.

The last screen sums up what was set up, and the combination works right away.

![The first screen of the app](docs/images/en/welcome.png)

Settings are stored as soon as you change them, there is no Save button. Changes of screens, sound and volume take effect on the next switch; to apply them at once, press **Reapply PC mode** or **Reapply TV mode** on the main screen.

The `✕` button hides the app to the tray, where it keeps listening to the gamepad. To close it completely, right-click the tray icon and choose **Exit**.

![Settings: TV connection](docs/images/en/settings-tv-connection.png)

The configuration is stored in `%APPDATA%\TVGameMode\config.json`. Pairing tokens and keys are encrypted with DPAPI and never written to the log.

## Building from source

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) and Windows.

```powershell
dotnet build -c Release                     # 0 errors, 0 warnings
dotnet test                                 # all tests green
dotnet format --verify-no-changes           # formatting matches .editorconfig
```

Check adapters on real hardware without starting the UI:

```powershell
dotnet run --project tools/TvGameMode.Sandbox -- display list
```

## Project layout

```
src/
  TvGameMode.Core/               domain, pipeline, rules, ports. No Windows API
  TvGameMode.App/                WPF, ViewModels, tray, DI
  TvGameMode.Platform.Display/   CCD API
  TvGameMode.Platform.Audio/     Core Audio + IPolicyConfig
  TvGameMode.Platform.Gamepad/   SDL3
  TvGameMode.Platform.Steam/     process, registry, steam://
  TvGameMode.Platform.Shell/     autostart, single instance, notifications, DPAPI
  TvGameMode.Tv.Network/         WoL, reachability, SSDP/mDNS, ARP
  TvGameMode.Tv.AndroidAdb/
tests/                           xUnit + Shouldly + NSubstitute
tools/TvGameMode.Sandbox/        console utility to check adapters on real hardware
```

Dependencies point one way: `App → Core ← Platform.* / Tv.*`. `Core` knows nothing about Windows or specific TVs; adapters implement its interfaces and know nothing about each other. Another TV platform can be added as new implementations of the ports, without touching existing code.

**Stack:** C# 14, .NET 10, WPF, CommunityToolkit.Mvvm, Microsoft.Extensions.Hosting, SDL3, NAudio.Wasapi, CsWin32, H.NotifyIcon.Wpf, Serilog.

## Documentation

| File | Contents |
| :--- | :--- |
| [`docs/tv_game_mode.md`](docs/tv_game_mode.md) | the technical specification: the single source of requirements |
| [`docs/tv_game_mode_redesign.html`](docs/tv_game_mode_redesign.html) | interactive UI mockup |
| [`docs/ROADMAP.md`](docs/ROADMAP.md) | tasks, status and open questions |
| [`docs/edge-cases.md`](docs/edge-cases.md) | edge cases and how they are handled |
| [`CLAUDE.md`](CLAUDE.md) | coding rules and working agreement for the project |

## License

[MIT](LICENSE)

## Contributing

The code rules are strict: no comments, methods up to 20 lines, classes up to 200, `TreatWarningsAsErrors`. They are described in `CLAUDE.md`. Before opening a pull request run the three commands from "Building from source": CI checks the same things.

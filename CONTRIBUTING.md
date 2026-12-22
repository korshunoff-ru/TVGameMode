# Contributing

Thanks for helping. The rules for code are strict and are described in [`CLAUDE.md`](CLAUDE.md): no comments, methods up to 20 lines, classes up to 200, warnings are errors. Requirements live in [`docs/tv_game_mode.md`](docs/tv_game_mode.md), planned work in [`docs/ROADMAP.md`](docs/ROADMAP.md).

## Before a pull request

```bash
dotnet build -c Release
dotnet test
dotnet format --verify-no-changes
```

CI runs the same three commands. Commit messages follow Conventional Commits, for example `fix(tv): keep the HDMI input after a reconnect`.

## Adding a language

1. Copy `src/TvGameMode.App/Resources/Strings.resx` to `Strings.<culture>.resx` (for example `Strings.de.resx`) and translate the values. Keep every key and every `{0}` placeholder.
2. Do the same for `src/TvGameMode.Platform.Shell/Resources/Strings.resx` (the system toast texts).
3. Run `dotnet test`: the guard tests check that no key is missing and that placeholders match.

The language then appears in the header selector by itself, named in its own language.

## Reporting TV problems

webOS and Tizen are implemented but not verified on real TVs. If something fails, open a bug report with the TV model, firmware and the log (Settings → Logs → Copy).

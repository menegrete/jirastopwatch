## Summary

[![CodeQL](https://github.com/menegrete/jirastopwatch/actions/workflows/codeql.yml/badge.svg)](https://github.com/menegrete/jirastopwatch/actions/workflows/codeql.yml)
[![Build](https://github.com/menegrete/jirastopwatch/actions/workflows/build.yml/badge.svg)](https://github.com/menegrete/jirastopwatch/actions/workflows/build.yml)

A desktop tool for Windows and Linux for recording time spent on different Jira tasks.

![main window screenshot](docs/img/main-window.png)

## Features

- Track time against several Jira issues at once, switch between them with a click or a keyboard shortcut
- Post worklogs straight to Jira, with an optional comment and control over how the remaining estimate is updated
- A floating always-on-top mini timer view, and a taskbar-docked widget (Windows only), for keeping the active timer visible without the full window
- Light and dark themes
- Optional auto-update, so you're always on the latest release

| Light | Dark |
|---|---|
| ![light theme](docs/img/main-window.png) | ![dark theme](docs/img/dark-theme.png) |

| Mini timer view |
|---|
| ![mini timer view](docs/img/mini-timer.png) |

## Installation

1. Go to the [Releases page][releases] and download the latest version.
2. Choose the asset for your OS. Each comes in two flavors:
   - **Self-contained** — no dependencies, just larger to download.
   - **Framework-dependent** (smaller) — requires the .NET 10 runtime to be installed.

   | OS | Self-contained | Framework-dependent |
   |---|---|---|
   | Windows | `JiraStopWatch-vX.Y.Z-self-contained.exe` | `JiraStopWatch-vX.Y.Z-framework-dependent.zip`; needs the [.NET 10 Desktop Runtime][dotnet-10-runtime], which Windows prompts you to install if it's missing |
   | Linux (x64) | `JiraStopWatch-vX.Y.Z-linux-x64-self-contained.tar.gz` | `JiraStopWatch-vX.Y.Z-linux-x64-framework-dependent.tar.gz`; needs the [.NET 10 Runtime][dotnet-10-runtime] |

   Each asset has a matching `.sha256` file for verifying the download.
3. Run it — no installer, it's portable:
   - Windows: run the `.exe`, or unzip the framework-dependent build and run `StopWatch.exe`.
   - Linux: extract with `tar -xzf <file>.tar.gz` and run `./StopWatch`.

Avoid unzipping into `Program Files` (or another folder your user account can't write to) — the app updates itself in place, and without write access, auto-update will silently fail to apply new versions.

In corporate environments with restrictive security policies (SmartScreen, Defender, Entra ID / Conditional Access), the self-contained executable may be blocked since it isn't digitally signed — in that case, try the framework-dependent build instead.

### Beta builds

Release candidates are published as GitHub *pre-releases* (versions like `3.8.0-rc.1`) from `rc*` branches. They show up on the [Releases page][releases] but are not marked as the latest release, so stable users are unaffected. Betas are for testing and may be unstable; the assets are the same as in a stable release.

To receive betas through auto-update, turn on **Subscribe to beta releases** in Settings (off by default, and only available while automatic update checks are on). The app then offers the highest version published, stable or beta, but only if it is newer than the one you run. Turning the option off later does not downgrade you: you stay on your version until a newer stable release is out, or reinstall a stable one by hand.

## Getting started

- [Basic setup](docs/basic-setup.md) - connecting to Jira
- [Basic usage](docs/usage.md) - tracking time and posting worklogs
- [Keyboard shortcuts](docs/keyboard-shortcuts.md)
- [Advanced settings](docs/advanced-settings.md)

## Fork history

Jira StopWatch was originally created by Carsten Gehling and later maintained by [Dan Tulloh](https://github.com/tulleuchen) and [Y. Meyer-Norwood](https://github.com/norwd) at [jirastopwatch/jirastopwatch](https://github.com/jirastopwatch/jirastopwatch) - see the [full list of contributors](https://jirastopwatch.com/contributors). This repository forked from that project and is now maintained independently. Since forking, it has diverged substantially:

- Migrated the UI from WinForms to [Avalonia](https://avaloniaui.net/), targeting `.NET 10`, so the same code base runs on Windows and Linux
- Added a dark theme alongside the original light theme
- Added a floating, always-on-top mini timer view
- Added a taskbar-docked widget as an alternative minimize destination
- Added optional auto-update
- Fully automated releases, changelog, and versioning via [semantic-release](https://semantic-release.gitbook.io/), driven by [Conventional Commits](https://www.conventionalcommits.org/)
- A number of smaller UX additions: copying an issue's (or its parent's) key, showing parent issue info on subtasks, a configurable max-issues limit, and more

See [CHANGELOG.md](CHANGELOG.md) for the detailed, version-by-version history since the fork.

## Building and releasing

Jira StopWatch targets `net10.0`. Releases are fully automated: every push to `main` that changes `source/StopWatch/**`, `source/StopWatch.Core/**` or `source/StopWatch.Plugin.Abstractions/**` and passes tests is versioned, changelogged and published as a GitHub Release by CI, with no manual steps. Pushes to an `rc*` branch (one at a time) publish `X.Y.Z-rc.N` pre-releases the same way, without committing anything back to the branch. Each release attaches four artifacts, a self-contained and a framework-dependent single-file build for each OS (see [Installation](#installation)).

To reproduce any build locally:

```
dotnet publish source/StopWatch/StopWatch.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
dotnet publish source/StopWatch/StopWatch.csproj -c Release -r win-x64 --no-self-contained -p:PublishSingleFile=true
dotnet publish source/StopWatch/StopWatch.csproj -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true
dotnet publish source/StopWatch/StopWatch.csproj -c Release -r linux-x64 --no-self-contained -p:PublishSingleFile=true
```

`node scripts/publish-release-artifacts.js <version>` runs all four and writes the release files, `.sha256` included, to `release-artifacts/`.

## Linux and macOS

Linux is supported and tested on Linux Mint with X11. The Jira API token is stored in the system keyring through libsecret (GNOME Keyring, KWallet), so `libsecret-1` must be installed. The taskbar-docked widget is Windows-only.

macOS is not supported: no builds are published for it, and it has not been tested.

## License

Apache License version 2.0 - please read the [license file][LICENSE].

## Feedback

Bug reports, feature requests, and questions are welcome - please use [this repository's Issues][issues].

## Externals

The application depends on [RestSharp] for all communication with Jira.

All icons on buttons were downloaded from [Icons8].

<!-- LINKS -->

[RestSharp]: https://github.com/restsharp/RestSharp
[Icons8]: https://icons8.com
[LICENSE]: LICENSE.md
[dotnet-10-runtime]: https://dotnet.microsoft.com/download/dotnet/10.0
[issues]: https://github.com/menegrete/jirastopwatch/issues
[releases]: https://github.com/menegrete/jirastopwatch/releases

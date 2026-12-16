# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project's version numbers are the ones in
`source/StopWatch/Properties/AssemblyInfo.cs`
(`AssemblyVersion`/`AssemblyFileVersion`/`AssemblyInformationalVersion`).

Entries for versions released before this file existed are not
reconstructed here — see `git log` and the archived proposals under
`openspec/changes/archive/` for that history.

## [4.2.0](https://github.com/menegrete/jirastopwatch/compare/v4.1.0...v4.2.0) (2026-12-16)

### Added

* save several Jira connections and switch between them ([c6fa1af](https://github.com/menegrete/jirastopwatch/commit/c6fa1af6581e9fa1be61db217ef4f023af340e5a))

### Fixed

* place the connection selector before the connection status ([f928346](https://github.com/menegrete/jirastopwatch/commit/f92834627a7fb693b220c078ec6014579e37948c))

## [4.1.0](https://github.com/menegrete/jirastopwatch/compare/v4.0.2...v4.1.0) (2026-12-15)

### Added

* choose whether copying an issue copies its key or its URL ([8fa3b60](https://github.com/menegrete/jirastopwatch/commit/8fa3b6074efb568690c7cc6a692473b26c2a3ee7)), closes [#73](https://github.com/menegrete/jirastopwatch/issues/73)

## [4.0.2](https://github.com/menegrete/jirastopwatch/compare/v4.0.1...v4.0.2) (2026-12-15)

### Fixed

* align the taskbar widget's elapsed time with the key and summary text ([5b61b08](https://github.com/menegrete/jirastopwatch/commit/5b61b083aeaba8210f950e473fa3a83205fd1e47))

## [4.0.1](https://github.com/menegrete/jirastopwatch/compare/v4.0.0...v4.0.1) (2026-12-11)

### Fixed

* align the mini timer's elapsed time with the key and summary text ([53b9a19](https://github.com/menegrete/jirastopwatch/commit/53b9a1973a8692d10f250328efe13505234e9345))
* apply the elapsed-time nudge only on Windows ([2295f6a](https://github.com/menegrete/jirastopwatch/commit/2295f6a7765608bab4d0f86b679d9a3917f4a8ea))
* centre the elapsed time in the main window and mini timer ([7709910](https://github.com/menegrete/jirastopwatch/commit/770991047ad0c5379491324ad2cfba50e02c0b06))

## [4.0.0](https://github.com/menegrete/jirastopwatch/compare/v3.16.0...v4.0.0) (2026-11-27)

### ⚠ BREAKING CHANGES

* the plugin contract is now 2.0. IPluginHost exposes an
Avalonia Window and Dispatcher instead of the WPF ones, so plugins built
against contract 1.x no longer load and are reported as incompatible.
To migrate a plugin, reference StopWatch.Plugin.Abstractions 2.0, add
Avalonia with ExcludeAssets="runtime" so the host's copy is used, port
its windows to Avalonia and declare "contractVersion": "2.0" in
plugin.json. See docs/plugins.md.

### Added

* auto-update and release artifacts for Linux ([c024a29](https://github.com/menegrete/jirastopwatch/commit/c024a29ac92aaca791eb069a62cf682c4887fe9d))
* migrate the UI from WPF and WinForms to Avalonia ([61f32d2](https://github.com/menegrete/jirastopwatch/commit/61f32d28d5860fda7c744f04d6d239c47729d2cd))
* run on Linux, with the Jira token in the system keyring ([9307539](https://github.com/menegrete/jirastopwatch/commit/9307539df0f23238bbf1b94e54130136a6dee765))
* split the settings window into tabs ([27f468c](https://github.com/menegrete/jirastopwatch/commit/27f468ce2b28d91f865de71d67e74850ca8e4ab2))

### Fixed

* commit an edited issue key before Tab moves focus ([1d3c7aa](https://github.com/menegrete/jirastopwatch/commit/1d3c7aa97d7fe8c43747db28f8ae251312ad7eee))
* keep the tray icon on Linux when minimizing to the tray ([6b901ae](https://github.com/menegrete/jirastopwatch/commit/6b901ae60e2f8585a0145b3e5ab8aab0fd759728))
* point the unhandled-error dialog to GitHub issues ([7b5673b](https://github.com/menegrete/jirastopwatch/commit/7b5673bb96d24a4ae4ce9a852e1afb531d054c5c))
* show the tray icon when minimizing to the tray ([3251cc7](https://github.com/menegrete/jirastopwatch/commit/3251cc76628df304f56452c173ee835760aeb1fb))

## [3.16.0](https://github.com/menegrete/jirastopwatch/compare/v3.15.1...v3.16.0) (2026-11-26)

### Added

* show each issue's Jira status as an icon in the main window and mini view ([7fad2d0](https://github.com/menegrete/jirastopwatch/commit/7fad2d0dc1689c548dab0d8986a455ceb5edaa65))

## [3.15.1](https://github.com/menegrete/jirastopwatch/compare/v3.15.0...v3.15.1) (2026-11-25)

### Fixed

* restore debug logging lost in the WPF migration ([b76c7fb](https://github.com/menegrete/jirastopwatch/commit/b76c7fbd9afef08e5e461dafc54df9567421ac37))

## [3.15.0](https://github.com/menegrete/jirastopwatch/compare/v3.14.0...v3.15.0) (2026-10-14)

### Added

* resize the mini view width by dragging its side edges ([94c4e9c](https://github.com/menegrete/jirastopwatch/commit/94c4e9c1c9b40f8fdbc9b79f584cced12493620e)), closes [#61](https://github.com/menegrete/jirastopwatch/issues/61)

## [3.14.0](https://github.com/menegrete/jirastopwatch/compare/v3.13.1...v3.14.0) (2026-10-14)

### Added

* confirm before removing a row with time pending to load ([fd8efd4](https://github.com/menegrete/jirastopwatch/commit/fd8efd4f1079eaa6abf7e04766c3175f1aa4dbd1)), closes [#55](https://github.com/menegrete/jirastopwatch/issues/55)

## [3.13.1](https://github.com/menegrete/jirastopwatch/compare/v3.13.0...v3.13.1) (2026-10-13)

### Fixed

* refresh issue key in mini view rows after manual edit ([d6619b1](https://github.com/menegrete/jirastopwatch/commit/d6619b1305fffbb65b4edd0c8add0bbcab347ad9)), closes [#54](https://github.com/menegrete/jirastopwatch/issues/54)

## [3.13.0](https://github.com/menegrete/jirastopwatch/compare/v3.12.0...v3.13.0) (2026-10-13)

### Added

* keep paused timers with pending time in the mini view ([795ed7a](https://github.com/menegrete/jirastopwatch/commit/795ed7aacf04f077350b2fa1705ecc474618f2ba))

## [3.12.0](https://github.com/menegrete/jirastopwatch/compare/v3.11.0...v3.12.0) (2026-10-06)

### Added

* choose the subtask issue type from plugins and expose it on PluginSubtask ([0c2c684](https://github.com/menegrete/jirastopwatch/commit/0c2c68490a149f1adea129944d1876c26bc152bd))

## [3.11.0](https://github.com/menegrete/jirastopwatch/compare/v3.10.0...v3.11.0) (2026-10-05)

### Added

* add time-load pipeline with InsteadOf and After events for plugins ([e12822b](https://github.com/menegrete/jirastopwatch/commit/e12822b471f99d6372713ae776eac8783fcfc64d))
* reduce the timer by the time a partial load wrote, and drop SplitTime's retry ledger ([bc395cd](https://github.com/menegrete/jirastopwatch/commit/bc395cd12c9a232c748405f9c6417f9f0f29e69c))

## [3.10.0](https://github.com/menegrete/jirastopwatch/compare/v3.9.0...v3.10.0) (2026-10-05)

### Added

* add Jira search, subtask creation and typed worklog results ([3cfada5](https://github.com/menegrete/jirastopwatch/commit/3cfada5809728a4f42cfeaa5becaf220e327952b))

## [3.9.0](https://github.com/menegrete/jirastopwatch/compare/v3.8.0...v3.9.0) (2026-10-03)

### Added

* add plugin host (contract, loader, commands, samples) ([6119c16](https://github.com/menegrete/jirastopwatch/commit/6119c16cfdc1a0f64b377f0835432ca0e16e1201)), closes [#35](https://github.com/menegrete/jirastopwatch/issues/35)

## [3.8.0](https://github.com/menegrete/jirastopwatch/compare/v3.7.0...v3.8.0) (2026-10-02)

### Added

* **update:** opt-in setting to receive beta releases ([#39](https://github.com/menegrete/jirastopwatch/issues/39)) ([92e7389](https://github.com/menegrete/jirastopwatch/commit/92e7389ba0eaaba31c2d272241c3cef07163f4a2))

## [3.7.0](https://github.com/menegrete/jirastopwatch/compare/v3.6.0...v3.7.0) (2026-09-23)

### Added

* link to release notes from the update-ready notice ([f792d61](https://github.com/menegrete/jirastopwatch/commit/f792d61405a8bafab7daaf62864001ec13b028ab))

## [3.6.0](https://github.com/menegrete/jirastopwatch/compare/v3.5.0...v3.6.0) (2026-09-22)

### Added

* allow choosing how elapsed time is displayed in the Main Window ([cedb919](https://github.com/menegrete/jirastopwatch/commit/cedb919d420b4b7322442e8297dc8a25a7ab6ac5))

## [3.5.0](https://github.com/menegrete/jirastopwatch/compare/v3.4.0...v3.5.0) (2026-09-22)

### Added

* remember main window position and maximized state between runs ([b52fb78](https://github.com/menegrete/jirastopwatch/commit/b52fb78a1ccab89f40b0679ad90b9752b98758e0)), closes [#29](https://github.com/menegrete/jirastopwatch/issues/29)

## [3.4.0](https://github.com/menegrete/jirastopwatch/compare/v3.3.0...v3.4.0) (2026-09-21)

### Added

* recheck for releases hourly while running; hide mini view button under Taskbar Widget ([abeb713](https://github.com/menegrete/jirastopwatch/commit/abeb7136af84db933265a10def61da4911f96514))

## [3.3.0](https://github.com/menegrete/jirastopwatch/compare/v3.2.0...v3.3.0) (2026-09-21)

### Added

* move issues up/down in the list ([fafbf1c](https://github.com/menegrete/jirastopwatch/commit/fafbf1ce1fd1c0e1c975e6df84a335ab324916bb)), closes [#16](https://github.com/menegrete/jirastopwatch/issues/16) [#26](https://github.com/menegrete/jirastopwatch/issues/26)

### Fixed

* refresh the active issue's time when returning from the mini view ([01517d9](https://github.com/menegrete/jirastopwatch/commit/01517d9a1c2cae963408bbdd875d4f5c7e61d573)), closes [#26](https://github.com/menegrete/jirastopwatch/issues/26)

## [3.2.0](https://github.com/menegrete/jirastopwatch/compare/v3.1.2...v3.2.0) (2026-09-19)

### Added

* add taskbar widget as a minimize destination ([3dc4fe0](https://github.com/menegrete/jirastopwatch/commit/3dc4fe041a5f840d698c2edc4a2ce973b41250a7)), closes [#14](https://github.com/menegrete/jirastopwatch/issues/14)

## [3.1.2](https://github.com/menegrete/jirastopwatch/compare/v3.1.1...v3.1.2) (2026-09-18)

### Fixed

* trim the trailing separator that broke the apply helper's quoting ([#22](https://github.com/menegrete/jirastopwatch/issues/22)) ([de9f138](https://github.com/menegrete/jirastopwatch/commit/de9f1381b2dbe4738079622093ef5c5f49cdc80d))

## [3.1.1](https://github.com/menegrete/jirastopwatch/compare/v3.1.0...v3.1.1) (2026-09-18)

### Fixed

* retry the auto-update swap when the new file is briefly locked ([#21](https://github.com/menegrete/jirastopwatch/issues/21)) ([ed77e39](https://github.com/menegrete/jirastopwatch/commit/ed77e393e2c8dc56c258453227712df674ab5e99))

## [3.1.0](https://github.com/menegrete/jirastopwatch/compare/v3.0.0...v3.1.0) (2026-09-18)

### Added

* check for, download and install app updates automatically ([#20](https://github.com/menegrete/jirastopwatch/issues/20)) ([df7c9a6](https://github.com/menegrete/jirastopwatch/commit/df7c9a6dda16fd395cc94e235187c8055976176b))

## [3.0.0](https://github.com/menegrete/jirastopwatch/compare/v2.5.0...v3.0.0) (2026-09-18)

### ⚠ BREAKING CHANGES

* minimizing the main window no longer falls back to a
plain taskbar minimize. It now goes to the mini view by default, or to
the tray if that combo option is selected in Settings.

Co-Authored-By: Claude Sonnet 5 <noreply@anthropic.com>

### Added

* minimize main window to the mini view by default ([211f252](https://github.com/menegrete/jirastopwatch/commit/211f252a54aeaa4fba4bc9fdc8b98cd2424a9f4a)), closes [#15](https://github.com/menegrete/jirastopwatch/issues/15)

## [2.5.0](https://github.com/menegrete/jirastopwatch/compare/v2.4.0...v2.5.0) (2026-09-18)

### Added

* copy issue key and open-in-browser buttons in the mini view ([18532f6](https://github.com/menegrete/jirastopwatch/commit/18532f6dbb282b1206e193b3e1b2509d378910b6))

### Fixed

* hide the main window's copy-key icon until the issue resolves ([7876a61](https://github.com/menegrete/jirastopwatch/commit/7876a61de9128a688353ca1135be6f6de107205e))
* refresh mini view row's Summary so the open button reacts once resolved ([9b2c18d](https://github.com/menegrete/jirastopwatch/commit/9b2c18dcaf57dba5f0c5243e138229b09dba4932))
* repair the release-duplicated CHANGELOG.md and pin its line endings ([5aa2f84](https://github.com/menegrete/jirastopwatch/commit/5aa2f849fb584194060c41688839d66c1e659ffb))

## [Unreleased]

### Added

- The mini timer view now lists every running timer as its own row (key, summary, time and its own pause/resume control), instead of showing only one timer with a "+1" indicator when others are running. With a single timer running it looks exactly as before.
- The mini view now grows away from whichever screen edge it is anchored to when it needs more rows, instead of always growing downward.
- Double-clicking the mini view's background now also returns to the full window, in addition to the existing button.
- New setting, "Max. simultaneous timers", enabled when "Allow running multiple timers simultaneously" is on (default 3). Once that many timers are running, starting another one has no effect until one of them is paused — from either the main window or the mini view.
- Hovering over a row's key in the mini view now reveals a button to copy that key and a button to open the issue in the browser, matching what the main window already offers for its own rows.

### Changed

- In the mini view, the control to return to the full window is now a single button that floats over the whole pill instead of one column per row, so it stays in the same place no matter how many timers are shown.

### Fixed

- Returning from the mini view to the full window no longer leaves it off-screen when the monitor it was on got disconnected while the mini view was up — it now falls back to a visible position on the main screen, the same protection the mini view's own position already had.
- In the main window, hovering a row no longer shows the copy-key icon when that row's issue hasn't resolved against Jira yet (an empty row, or a key just typed/pasted) — it now follows the same "resolved issue required" rule as opening in the browser.

## [2.4.0](https://github.com/menegrete/jirastopwatch/compare/v2.3.1...v2.4.0) (2026-09-17)

### Added

* automate versioning, changelog and GitHub Releases via semantic-release ([d6dde74](https://github.com/menegrete/jirastopwatch/commit/d6dde74d4effaf432bd905b8478d565b6d1e6570))

### Fixed

* add package-lock.json so the release job's npm ci succeeds ([df100ca](https://github.com/menegrete/jirastopwatch/commit/df100ca1ad5bd119b5b1ac3e31739f0c4500ecd3)), closes [#12](https://github.com/menegrete/jirastopwatch/issues/12)

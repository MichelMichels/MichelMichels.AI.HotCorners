# MichelMichels.AI.HotCorners

A GNOME-style hot corner for Windows. Move the mouse into the top-left corner of the primary screen and Task View (Win + Tab) opens. Hit the corner again to close it.

## Features

- Fires once when the cursor enters the corner and re-arms after it moves away, so it doesn't flicker.
- Doesn't fire while a mouse button is held down, f.e. while dragging a window.
- Optionally ignores the corner when a fullscreen app (game, video, presentation) is active.
- Tray icon to enable or pause the hot corner (double-click toggles), switch the options and start the app with Windows.
- Updates itself from the GitHub releases.

## Install

Download `MichelMichels.AI.HotCorners-win-Setup.exe` from the [latest release](https://github.com/MichelMichels/MichelMichels.AI.HotCorners/releases/latest) and run it. It installs for the current user, without admin rights, and installs the .NET 10 Desktop Runtime if it's missing. Uninstall it from Settings > Apps.

The installer isn't code-signed yet, so Windows SmartScreen warns the first time. Choose "More info" and "Run anyway".

## Build and run

Requires the .NET 10 SDK.

```powershell
dotnet run --project src/MichelMichels.AI.HotCorners
```

Settings are stored in `%AppData%\MichelMichels.AI.HotCorners\settings.json`. "Start with Windows" adds an entry to `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`.

Updates only work in the installed app; a build started from the repository skips them.

## Release

The installer is built with [Velopack](https://velopack.io). Push a version tag and the release workflow builds, packs and publishes the release on GitHub:

```powershell
git tag v1.1.0
git push origin v1.1.0
```

Installed apps find the new version within six hours, or right away through "Check for updates" in the tray menu.

## Known limitations

- Windows blocks simulated input to elevated (administrator) windows. When such a window has the focus, the hot corner does nothing unless the app itself runs elevated.
- Only the top-left corner of the primary screen is a hot corner.

## License

[MIT](LICENSE)

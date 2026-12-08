# MichelMichels.AI.HotCorners

A GNOME-style hot corner for Windows. Move the mouse into the top-left corner of the primary screen and Task View (Win + Tab) opens. Hit the corner again to close it.

## Features

- Fires once when the cursor enters the corner and re-arms after it moves away, so it doesn't flicker.
- Doesn't fire while a mouse button is held down, f.e. while dragging a window.
- Optionally ignores the corner when a fullscreen app (game, video, presentation) is active.
- Tray icon to enable or pause the hot corner (double-click toggles), switch the options and start the app with Windows.

## Build and run

Requires the .NET 10 SDK.

```powershell
dotnet run --project src/MichelMichels.AI.HotCorners
```

Settings are stored in `%AppData%\MichelMichels.AI.HotCorners\settings.json`. "Start with Windows" adds an entry to `HKCU\Software\Microsoft\Windows\CurrentVersion\Run`.

## Known limitations

- Windows blocks simulated input to elevated (administrator) windows. When such a window has the focus, the hot corner does nothing unless the app itself runs elevated.
- Only the top-left corner of the primary screen is a hot corner.

## License

[MIT](LICENSE)

using System.ComponentModel;
using System.IO;
using MichelMichels.AI.HotCorners.Corners;
using MichelMichels.AI.HotCorners.Input;
using MichelMichels.AI.HotCorners.Settings;
using Microsoft.Win32;

namespace MichelMichels.AI.HotCorners.Tray;

/// <summary>
/// Runs the app without a window: a tray icon to control it and the hot corner in the background.
/// </summary>
public sealed class TrayApplicationContext : ApplicationContext
{
    private const string AppName = "Hot Corners";

    private readonly HotCornerSettingsStore settingsStore = new();
    private readonly HotCornerSettings settings;
    private readonly LowLevelMouseHook mouseHook = new();
    private readonly TopLeftHotCorner hotCorner = new();
    private readonly SynchronizationContext synchronizationContext;
    private readonly NotifyIcon notifyIcon = new();
    private readonly ITrayMenu trayMenu = new FluentTrayMenu();
    private Icon? currentIcon;

    public TrayApplicationContext()
    {
        synchronizationContext = SynchronizationContext.Current ?? new WindowsFormsSynchronizationContext();
        settings = settingsStore.Load();

        notifyIcon.MouseClick += OnNotifyIconClicked;
        notifyIcon.MouseDoubleClick += OnNotifyIconDoubleClicked;

        UpdateScreens();
        SystemEvents.DisplaySettingsChanged += OnDisplaySettingsChanged;
        mouseHook.MouseMoved += OnMouseMoved;
        hotCorner.Triggered += OnHotCornerTriggered;

        ApplyEnabledState();
        notifyIcon.Visible = true;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            SystemEvents.DisplaySettingsChanged -= OnDisplaySettingsChanged;
            mouseHook.Dispose();
            notifyIcon.Visible = false;
            notifyIcon.Dispose();
            trayMenu.Dispose();
            currentIcon?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void ApplyEnabledState()
    {
        if (settings.IsEnabled)
            InstallMouseHook();
        else
            mouseHook.Uninstall();

        Icon? previousIcon = currentIcon;
        currentIcon = TrayIconRenderer.Create(settings.IsEnabled, SystemInformation.SmallIconSize);
        notifyIcon.Icon = currentIcon;
        previousIcon?.Dispose();

        notifyIcon.Text = settings.IsEnabled ? $"{AppName}: active" : $"{AppName}: paused";
    }

    private void InstallMouseHook()
    {
        try
        {
            mouseHook.Install();
        }
        catch (Win32Exception exception)
        {
            settings.IsEnabled = false;
            notifyIcon.ShowBalloonTip(5000, AppName, $"Could not watch the mouse: {exception.Message}", ToolTipIcon.Error);
        }
    }

    private void UpdateScreens()
    {
        Screen primaryScreen = Screen.PrimaryScreen ?? Screen.AllScreens[0];
        IEnumerable<Rectangle> otherScreens = Screen.AllScreens
            .Where(screen => !screen.Primary)
            .Select(screen => screen.Bounds);

        hotCorner.UpdateScreens(primaryScreen.Bounds, otherScreens);
    }

    private void SaveSettings()
    {
        try
        {
            settingsStore.Save(settings);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            notifyIcon.ShowBalloonTip(5000, AppName, $"Could not save the settings: {exception.Message}", ToolTipIcon.Warning);
        }
    }

    private void OnMouseMoved(object? sender, MouseMovedEventArgs e)
    {
        // Runs inside the hook callback: keep this cheap, Windows drops hooks that respond too slowly.
        hotCorner.HandleMouseMove(e.Position, e.IsButtonPressed);
    }

    private void OnHotCornerTriggered(object? sender, EventArgs e)
    {
        // Leave the hook callback first; sending input from within it is not allowed to block the mouse.
        synchronizationContext.Post(_ => ToggleTaskView(), null);
    }

    private void ToggleTaskView()
    {
        // Win + Tab also closes Task View. Task View is fullscreen itself, so skip the fullscreen check when it is open.
        bool isTaskViewOpen = TaskViewWindowDetector.IsTaskViewInForeground();
        if (!isTaskViewOpen && settings.IgnoreWhenFullscreen && FullscreenWindowDetector.IsFullscreenWindowOnMonitorAt(hotCorner.CornerPoint))
            return;

        try
        {
            TaskViewShortcut.Send();
        }
        catch (Win32Exception)
        {
            // SendInput is blocked when an elevated window has the focus (UIPI). Nothing to do but skip this time.
        }
    }

    private void OnDisplaySettingsChanged(object? sender, EventArgs e)
    {
        UpdateScreens();
    }

    private void OnNotifyIconClicked(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Right)
            trayMenu.Show(CreateMenuItems());
    }

    private void OnNotifyIconDoubleClicked(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
            ToggleEnabled();
    }

    private List<TrayMenuItem> CreateMenuItems()
    {
        // Built on every open, so the check marks always show the current state.
        // Glyphs are Segoe Fluent Icons characters.
        return
        [
            new TrayMenuItem("Enabled", ToggleEnabled) { IsChecked = settings.IsEnabled },
            new TrayMenuItem("Ignore fullscreen apps", ToggleIgnoreFullscreen) { IsChecked = settings.IgnoreWhenFullscreen },
            new TrayMenuItem("Start with Windows", ToggleStartWithWindows) { IsChecked = WindowsStartupRegistration.IsRegistered() },
            TrayMenuItem.Separator,
            new TrayMenuItem("Exit", ExitThread) { Glyph = "\uE8BB" },
        ];
    }

    private void ToggleEnabled()
    {
        settings.IsEnabled = !settings.IsEnabled;
        ApplyEnabledState();
        SaveSettings();
    }

    private void ToggleIgnoreFullscreen()
    {
        settings.IgnoreWhenFullscreen = !settings.IgnoreWhenFullscreen;
        SaveSettings();
    }

    private void ToggleStartWithWindows()
    {
        if (WindowsStartupRegistration.IsRegistered())
            WindowsStartupRegistration.Unregister();
        else
            WindowsStartupRegistration.Register();
    }
}

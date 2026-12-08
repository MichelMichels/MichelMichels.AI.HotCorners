using System.ComponentModel;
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
    private readonly NotifyIcon notifyIcon;
    private readonly ToolStripMenuItem enabledMenuItem;
    private readonly ToolStripMenuItem ignoreFullscreenMenuItem;
    private readonly ToolStripMenuItem startWithWindowsMenuItem;
    private Icon? currentIcon;

    public TrayApplicationContext()
    {
        synchronizationContext = SynchronizationContext.Current ?? new WindowsFormsSynchronizationContext();
        settings = settingsStore.Load();

        enabledMenuItem = new ToolStripMenuItem("Enabled", null, OnEnabledClicked);
        ignoreFullscreenMenuItem = new ToolStripMenuItem("Ignore fullscreen apps", null, OnIgnoreFullscreenClicked);
        startWithWindowsMenuItem = new ToolStripMenuItem("Start with Windows", null, OnStartWithWindowsClicked);

        ContextMenuStrip menu = new();
        menu.Items.Add(new ToolStripMenuItem(AppName) { Enabled = false });
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(enabledMenuItem);
        menu.Items.Add(ignoreFullscreenMenuItem);
        menu.Items.Add(startWithWindowsMenuItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(new ToolStripMenuItem("Exit", null, OnExitClicked));
        menu.Opening += OnMenuOpening;

        notifyIcon = new NotifyIcon { ContextMenuStrip = menu };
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
            notifyIcon.ContextMenuStrip?.Dispose();
            notifyIcon.Dispose();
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

    private void OnMenuOpening(object? sender, CancelEventArgs e)
    {
        enabledMenuItem.Checked = settings.IsEnabled;
        ignoreFullscreenMenuItem.Checked = settings.IgnoreWhenFullscreen;
        startWithWindowsMenuItem.Checked = WindowsStartupRegistration.IsRegistered();
    }

    private void OnNotifyIconDoubleClicked(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
            ToggleEnabled();
    }

    private void OnEnabledClicked(object? sender, EventArgs e)
    {
        ToggleEnabled();
    }

    private void ToggleEnabled()
    {
        settings.IsEnabled = !settings.IsEnabled;
        ApplyEnabledState();
        SaveSettings();
    }

    private void OnIgnoreFullscreenClicked(object? sender, EventArgs e)
    {
        settings.IgnoreWhenFullscreen = !settings.IgnoreWhenFullscreen;
        SaveSettings();
    }

    private void OnStartWithWindowsClicked(object? sender, EventArgs e)
    {
        if (WindowsStartupRegistration.IsRegistered())
            WindowsStartupRegistration.Unregister();
        else
            WindowsStartupRegistration.Register();
    }

    private void OnExitClicked(object? sender, EventArgs e)
    {
        ExitThread();
    }
}

using MichelMichels.AI.HotCorners.Interop;

namespace MichelMichels.AI.HotCorners.Corners;

/// <summary>
/// Tells whether Task View is open. Task View is a fullscreen Explorer window, so the fullscreen check
/// must not mistake it for a game or a video.
/// </summary>
public static class TaskViewWindowDetector
{
    // The window title is translated ("Task View", "Taakweergave", ...), the class name is not.
    private const string TaskViewClassName = "XamlExplorerHostIslandWindow";
    private const string ExplorerProcessName = "explorer";

    public static bool IsTaskViewInForeground()
    {
        nint window = NativeMethods.GetForegroundWindow();
        if (window == 0)
            return false;

        return WindowInfo.GetClassName(window) == TaskViewClassName
            && string.Equals(WindowInfo.GetProcessName(window), ExplorerProcessName, StringComparison.OrdinalIgnoreCase);
    }
}

using System.Runtime.InteropServices;
using System.Text;
using MichelMichels.AI.HotCorners.Interop;

namespace MichelMichels.AI.HotCorners.Corners;

/// <summary>
/// Tells whether a fullscreen application (f.e. a game, a video or a presentation) covers a monitor.
/// </summary>
public static class FullscreenWindowDetector
{
    private static readonly string[] DesktopWindowClassNames = ["Progman", "WorkerW"];

    public static bool IsFullscreenWindowOnMonitorAt(Point point)
    {
        nint window = NativeMethods.GetForegroundWindow();
        if (window == 0 || window == NativeMethods.GetShellWindow() || window == NativeMethods.GetDesktopWindow())
            return false;

        if (DesktopWindowClassNames.Contains(GetClassName(window)))
            return false;

        nint monitor = NativeMethods.MonitorFromPoint(new NativeMethods.POINT { X = point.X, Y = point.Y }, NativeMethods.MONITOR_DEFAULTTONEAREST);
        if (NativeMethods.MonitorFromWindow(window, NativeMethods.MONITOR_DEFAULTTONEAREST) != monitor)
            return false;

        NativeMethods.MONITORINFO monitorInfo = new() { cbSize = (uint)Marshal.SizeOf<NativeMethods.MONITORINFO>() };
        if (!NativeMethods.GetMonitorInfo(monitor, ref monitorInfo) || !NativeMethods.GetWindowRect(window, out NativeMethods.RECT windowRect))
            return false;

        NativeMethods.RECT monitorRect = monitorInfo.rcMonitor;
        return windowRect.Left <= monitorRect.Left
            && windowRect.Top <= monitorRect.Top
            && windowRect.Right >= monitorRect.Right
            && windowRect.Bottom >= monitorRect.Bottom;
    }

    private static string GetClassName(nint window)
    {
        StringBuilder className = new(256);
        NativeMethods.GetClassName(window, className, className.Capacity);
        return className.ToString();
    }
}

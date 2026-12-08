using System.Diagnostics;
using System.Text;

namespace MichelMichels.AI.HotCorners.Interop;

internal static class WindowInfo
{
    public static string GetClassName(nint window)
    {
        StringBuilder className = new(256);
        NativeMethods.GetClassName(window, className, className.Capacity);
        return className.ToString();
    }

    public static string GetProcessName(nint window)
    {
        NativeMethods.GetWindowThreadProcessId(window, out uint processId);
        if (processId == 0)
            return string.Empty;

        try
        {
            using Process process = Process.GetProcessById((int)processId);
            return process.ProcessName;
        }
        catch (ArgumentException)
        {
            // The process exited in the meantime.
            return string.Empty;
        }
    }
}

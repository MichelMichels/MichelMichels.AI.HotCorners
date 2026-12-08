using System.ComponentModel;
using System.Runtime.InteropServices;
using MichelMichels.AI.HotCorners.Interop;

namespace MichelMichels.AI.HotCorners.Input;

/// <summary>
/// Global (system-wide) mouse hook. Must be installed on a thread that runs a message loop,
/// because Windows delivers the callbacks through that thread's message queue.
/// </summary>
public sealed class LowLevelMouseHook : IDisposable
{
    // Keep a reference to the delegate so the garbage collector does not collect it while Windows still calls it.
    private readonly NativeMethods.LowLevelMouseProc callback;
    private nint hookHandle;
    private int pressedButtonCount;

    public LowLevelMouseHook()
    {
        callback = HandleHookCallback;
    }

    /// <summary>
    /// Raised for every mouse move. Handlers run inside the hook callback and must return quickly.
    /// </summary>
    public event EventHandler<MouseMovedEventArgs>? MouseMoved;

    public bool IsInstalled => hookHandle != 0;

    public void Install()
    {
        if (IsInstalled)
            return;

        hookHandle = NativeMethods.SetWindowsHookEx(NativeMethods.WH_MOUSE_LL, callback, NativeMethods.GetModuleHandle(null), 0);
        if (hookHandle == 0)
            throw new Win32Exception(Marshal.GetLastWin32Error());

        pressedButtonCount = 0;
    }

    public void Uninstall()
    {
        if (!IsInstalled)
            return;

        NativeMethods.UnhookWindowsHookEx(hookHandle);
        hookHandle = 0;
    }

    public void Dispose()
    {
        Uninstall();
    }

    private nint HandleHookCallback(int nCode, nint wParam, nint lParam)
    {
        if (nCode >= 0)
        {
            int message = (int)wParam;
            switch (message)
            {
                case NativeMethods.WM_LBUTTONDOWN:
                case NativeMethods.WM_RBUTTONDOWN:
                case NativeMethods.WM_MBUTTONDOWN:
                    pressedButtonCount++;
                    break;

                case NativeMethods.WM_LBUTTONUP:
                case NativeMethods.WM_RBUTTONUP:
                case NativeMethods.WM_MBUTTONUP:
                    pressedButtonCount = Math.Max(0, pressedButtonCount - 1);
                    break;

                case NativeMethods.WM_MOUSEMOVE:
                    NativeMethods.MSLLHOOKSTRUCT data = Marshal.PtrToStructure<NativeMethods.MSLLHOOKSTRUCT>(lParam);
                    MouseMoved?.Invoke(this, new MouseMovedEventArgs(new Point(data.pt.X, data.pt.Y), pressedButtonCount > 0));
                    break;
            }
        }

        return NativeMethods.CallNextHookEx(hookHandle, nCode, wParam, lParam);
    }
}
